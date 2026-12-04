using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.SqlClient;
using RestoOS.Models;

namespace RestoOS.Data
{
    /// <summary>
    /// Pedidos de delivery en SQL Server (tabla Pedido con Origen "Domicilio" o "Delivery").
    /// Reúne los domicilios propios cobrados en el POS y los pedidos de Rappi / Uber Eats / DiDi Food cargados a mano
    /// con platos de la carta. Respeta las reglas de la tabla: plataforma solo en delivery, domicilio con cliente y
    /// dirección, estados de delivery válidos y un código externo por plataforma.
    /// </summary>
    public static class DeliveryStore
    {
        /// <summary>Datos de un pedido de plataforma nuevo.</summary>
        public class NuevoPedidoDelivery
        {
            public int PlataformaId { get; set; }
            public string CodigoExterno { get; set; }
            public string Cliente { get; set; }
            public string Telefono { get; set; }
            public string Direccion { get; set; }
            public string Estado { get; set; } = "Nuevo";
            public List<DeliveryItem> Items { get; } = new List<DeliveryItem>();
        }

        /// <summary>Plataformas activas (Id y nombre).</summary>
        public static List<(int Id, string Nombre)> Plataformas()
        {
            return Db.Query("SELECT Id, Nombre FROM dbo.Plataforma WHERE Activa = 1 ORDER BY Id",
                rd => (Db.Int(rd, "Id"), Db.Str(rd, "Nombre")));
        }

        /// <summary>
        /// Pedidos de domicilio y delivery abiertos desde <paramref name="desde"/>, más los que todavía no se entregaron
        /// o no se cobraron aunque sean más viejos. Los anulados no aparecen.
        /// </summary>
        public static List<PedidoDelivery> Load(DateTime desde)
        {
            var pedidos = Db.Query(@"SELECT p.Id, p.Origen, p.Estado, p.EstadoDelivery, p.FechaApertura, p.CodigoExterno,
                                            p.PlataformaId, p.DireccionEntrega, pl.Nombre AS Plataforma,
                                            cl.Nombre AS Cliente, cl.Telefono, v.Total AS TotalVenta,
                                            (SELECT SUM(d.Subtotal) FROM dbo.DetallePedido d WHERE d.PedidoId = p.Id) AS TotalLineas,
                                            CASE WHEN EXISTS (SELECT 1 FROM dbo.Comanda c WHERE c.PedidoId = p.Id) THEN 1 ELSE 0 END AS EnCocina
                                     FROM dbo.Pedido p
                                     LEFT JOIN dbo.Plataforma pl ON pl.Id = p.PlataformaId
                                     LEFT JOIN dbo.Cliente cl    ON cl.Id = p.ClienteId
                                     LEFT JOIN dbo.Venta v       ON v.PedidoId = p.Id AND v.Estado = N'Cobrado'
                                     WHERE p.Origen IN (N'Domicilio', N'Delivery')
                                       AND p.Estado <> N'Anulado'
                                       AND (p.FechaApertura >= @desde OR p.Estado = N'Abierto' OR p.EstadoDelivery <> N'Entregado')
                                     ORDER BY p.FechaApertura DESC, p.Id DESC",
                rd =>
                {
                    string origen = Db.Str(rd, "Origen");
                    int id = Db.Int(rd, "Id");
                    decimal total = rd.IsDBNull(rd.GetOrdinal("TotalVenta")) ? Db.Dec(rd, "TotalLineas") : Db.Dec(rd, "TotalVenta");
                    return new PedidoDelivery(Db.Date(rd, "FechaApertura"),
                                              origen == "Domicilio" ? PedidoDelivery.DomicilioPropio : Db.Str(rd, "Plataforma") ?? "Delivery",
                                              Db.Str(rd, "CodigoExterno") ?? "#DOM-" + id,
                                              Db.Str(rd, "Cliente") ?? string.Empty, string.Empty, total,
                                              Db.Str(rd, "EstadoDelivery") ?? "Nuevo")
                    {
                        PedidoId = id,
                        Origen = origen,
                        PlataformaId = Db.IntOrNull(rd, "PlataformaId"),
                        Direccion = Db.Str(rd, "DireccionEntrega") ?? string.Empty,
                        Telefono = Db.Str(rd, "Telefono") ?? string.Empty,
                        EstadoPedido = Db.Str(rd, "Estado") ?? "Abierto",
                        EnviadoACocina = Db.Int(rd, "EnCocina") == 1
                    };
                },
                "@desde", desde);

            if (pedidos.Count == 0) return pedidos;

            // Líneas de todos los pedidos en una sola consulta. Los Id son enteros: el IN es seguro.
            var byId = pedidos.ToDictionary(p => p.PedidoId);
            foreach (var line in Db.Query("SELECT PedidoId, ProductoId, NombreProducto, PrecioUnitario, Cantidad, Notas " +
                                          "FROM dbo.DetallePedido WHERE PedidoId IN (" + string.Join(",", byId.Keys) + ") ORDER BY Id",
                         rd => new
                         {
                             PedidoId = Db.Int(rd, "PedidoId"),
                             Item = new DeliveryItem
                             {
                                 ProductoId = Db.Int(rd, "ProductoId"),
                                 Nombre = Db.Str(rd, "NombreProducto"),
                                 PrecioUnitario = Db.Dec(rd, "PrecioUnitario"),
                                 Cantidad = Db.Int(rd, "Cantidad"),
                                 Notas = Db.Str(rd, "Notas") ?? string.Empty
                             }
                         }))
            {
                if (byId.TryGetValue(line.PedidoId, out var p)) p.Items.Add(line.Item);
            }
            foreach (var p in pedidos)
                p.Detalle = string.Join(", ", p.Items.Select(x => "x" + x.Cantidad + " " + x.Nombre +
                                                                  (string.IsNullOrWhiteSpace(x.Notas) ? string.Empty : " (" + x.Notas + ")")));
            return pedidos;
        }

        /// <summary>Cambia el estado de delivery (Nuevo → En preparación → Listo para rider → Entregado).</summary>
        public static void CambiarEstado(int pedidoId, string nuevoEstado)
        {
            if (Array.IndexOf(PedidoDelivery.Estados, nuevoEstado) < 0)
                throw new ArgumentException("Estado de delivery no válido: " + nuevoEstado);
            int rows = Db.Execute(@"UPDATE dbo.Pedido SET EstadoDelivery = @e
                                    WHERE Id = @id AND Origen IN (N'Domicilio', N'Delivery') AND Estado <> N'Anulado'",
                "@e", nuevoEstado, "@id", pedidoId);
            if (rows == 0) throw new InvalidOperationException("El pedido ya no existe o fue anulado.");
        }

        /// <summary>
        /// Crea un pedido de plataforma con platos de la carta en una sola transacción. Si <paramref name="enviarACocina"/>
        /// es true, también crea las comandas (sp_EnviarComandas) para que aparezca en el KDS. Devuelve el Id del pedido.
        /// </summary>
        public static int CrearPedidoPlataforma(NuevoPedidoDelivery dto, bool enviarACocina)
        {
            if (dto.Items.Count == 0) throw new InvalidOperationException("Agrega al menos un plato al pedido.");
            string codigo = Blank(dto.CodigoExterno);
            if (codigo == null) throw new InvalidOperationException("Escribe el código del pedido en la plataforma (por ejemplo #R-8821).");

            using (var cn = Db.Open())
            using (var tx = cn.BeginTransaction())
            {
                CheckCodigo(cn, tx, dto.PlataformaId, codigo, 0);
                object clienteId = FindOrCreateCliente(cn, tx, dto.Cliente, dto.Telefono, dto.Direccion);

                int pedidoId = Convert.ToInt32(Db.Cmd(cn, tx,
                    @"INSERT INTO dbo.Pedido (Origen, PlataformaId, CodigoExterno, ClienteId, DireccionEntrega, UsuarioId, Estado, EstadoDelivery)
                      OUTPUT inserted.Id
                      VALUES (N'Delivery', @pl, @cod, @cli, @dir, @u, N'Abierto', @e)",
                    "@pl", dto.PlataformaId, "@cod", codigo, "@cli", clienteId, "@dir", Blank(dto.Direccion),
                    "@u", Sesion.UsuarioId > 0 ? (object)Sesion.UsuarioId : null, "@e", ValidEstado(dto.Estado)).ExecuteScalar());

                InsertItems(cn, tx, pedidoId, dto.Items);
                if (enviarACocina) EnviarComandas(cn, tx, pedidoId);
                tx.Commit();
                return pedidoId;
            }
        }

        /// <summary>
        /// Guarda los cambios de un pedido existente: estado, cliente, teléfono y dirección; en pedidos de plataforma
        /// también la plataforma y el código. Los platos solo se reemplazan si el pedido sigue abierto y no se envió a cocina.
        /// </summary>
        public static void ActualizarPedido(PedidoDelivery pedido, bool enviarACocina)
        {
            if (pedido.EsDomicilio && (string.IsNullOrWhiteSpace(pedido.Cliente) || string.IsNullOrWhiteSpace(pedido.Direccion)))
                throw new InvalidOperationException("Un domicilio propio necesita cliente y dirección.");

            using (var cn = Db.Open())
            using (var tx = cn.BeginTransaction())
            {
                var actual = Db.Cmd(cn, tx,
                    @"SELECT Estado, Origen,
                             CASE WHEN EXISTS (SELECT 1 FROM dbo.Comanda WHERE PedidoId = @id) THEN 1 ELSE 0 END AS EnCocina
                      FROM dbo.Pedido WITH (UPDLOCK) WHERE Id = @id", "@id", pedido.PedidoId);
                string estado, origen;
                bool enCocina;
                using (var rd = actual.ExecuteReader())
                {
                    if (!rd.Read()) throw new InvalidOperationException("El pedido ya no existe.");
                    estado = Db.Str(rd, "Estado");
                    origen = Db.Str(rd, "Origen");
                    enCocina = Db.Int(rd, "EnCocina") == 1;
                }
                if (estado == "Anulado") throw new InvalidOperationException("El pedido fue anulado.");

                object clienteId = FindOrCreateCliente(cn, tx, pedido.Cliente, pedido.Telefono, pedido.Direccion);
                if (origen == "Delivery")
                {
                    string codigo = Blank(pedido.Id);
                    if (codigo == null) throw new InvalidOperationException("Escribe el código del pedido en la plataforma.");
                    if (!pedido.PlataformaId.HasValue) throw new InvalidOperationException("Elige la plataforma.");
                    CheckCodigo(cn, tx, pedido.PlataformaId.Value, codigo, pedido.PedidoId);
                    Db.Cmd(cn, tx, @"UPDATE dbo.Pedido
                                        SET PlataformaId = @pl, CodigoExterno = @cod, ClienteId = @cli,
                                            DireccionEntrega = @dir, EstadoDelivery = @e
                                      WHERE Id = @id",
                        "@pl", pedido.PlataformaId.Value, "@cod", codigo, "@cli", clienteId, "@dir", Blank(pedido.Direccion),
                        "@e", ValidEstado(pedido.Estado), "@id", pedido.PedidoId).ExecuteNonQuery();
                }
                else
                {
                    Db.Cmd(cn, tx, "UPDATE dbo.Pedido SET ClienteId = @cli, DireccionEntrega = @dir, EstadoDelivery = @e WHERE Id = @id",
                        "@cli", clienteId, "@dir", pedido.Direccion.Trim(), "@e", ValidEstado(pedido.Estado), "@id", pedido.PedidoId)
                      .ExecuteNonQuery();
                }

                if (estado == "Abierto" && !enCocina)
                {
                    if (pedido.Items.Count == 0) throw new InvalidOperationException("El pedido debe tener al menos un plato.");
                    Db.Cmd(cn, tx, "DELETE FROM dbo.DetallePedido WHERE PedidoId = @id AND ComandaId IS NULL", "@id", pedido.PedidoId)
                      .ExecuteNonQuery();
                    InsertItems(cn, tx, pedido.PedidoId, pedido.Items);
                }
                if (enviarACocina && estado == "Abierto") EnviarComandas(cn, tx, pedido.PedidoId);
                tx.Commit();
            }
        }

        /// <summary>
        /// Anula un pedido que todavía no se cobró. Uno cobrado (por ejemplo un domicilio del POS) se anula desde
        /// Reportes, donde sp_AnularVenta pide el PIN de un administrador y devuelve los insumos.
        /// </summary>
        public static void Anular(int pedidoId)
        {
            object estado = Db.Scalar("SELECT Estado FROM dbo.Pedido WHERE Id = @id", "@id", pedidoId);
            if (estado == null) throw new InvalidOperationException("El pedido ya no existe.");
            if (Convert.ToString(estado) != "Abierto")
                throw new InvalidOperationException("Este pedido ya se cobró: anula la venta desde Reportes (pide el PIN de un administrador).");
            Db.Execute("UPDATE dbo.Pedido SET Estado = N'Anulado', FechaCierre = SYSDATETIME() WHERE Id = @id AND Estado = N'Abierto'",
                "@id", pedidoId);
        }

        // ===================== Internos =====================

        private static void CheckCodigo(SqlConnection cn, SqlTransaction tx, int plataformaId, string codigo, int ownId)
        {
            object dup = Db.Cmd(cn, tx, "SELECT TOP (1) Id FROM dbo.Pedido WHERE PlataformaId = @pl AND CodigoExterno = @cod AND Id <> @id",
                "@pl", plataformaId, "@cod", codigo, "@id", ownId).ExecuteScalar();
            if (dup != null && dup != DBNull.Value)
                throw new InvalidOperationException("Ya hay un pedido con el código " + codigo + " en esa plataforma.");
        }

        /// <summary>Cliente por nombre y teléfono (o uno nuevo). null si no se escribió nombre.</summary>
        private static object FindOrCreateCliente(SqlConnection cn, SqlTransaction tx, string nombre, string telefono, string direccion)
        {
            string n = Blank(nombre);
            if (n == null) return null;
            return Db.Cmd(cn, tx,
                @"DECLARE @id INT = (SELECT TOP (1) Id FROM dbo.Cliente
                                      WHERE Nombre = @n AND ISNULL(Telefono, N'') = ISNULL(@t, N'') ORDER BY Id DESC);
                  IF @id IS NULL
                  BEGIN
                      INSERT INTO dbo.Cliente (Nombre, Telefono, Direccion) VALUES (@n, @t, @d);
                      SET @id = SCOPE_IDENTITY();
                  END
                  ELSE IF @d IS NOT NULL UPDATE dbo.Cliente SET Direccion = @d WHERE Id = @id;
                  SELECT @id;",
                "@n", Cut(n, 100), "@t", Cut(Blank(telefono), 30), "@d", Cut(Blank(direccion), 200)).ExecuteScalar();
        }

        private static void InsertItems(SqlConnection cn, SqlTransaction tx, int pedidoId, IEnumerable<DeliveryItem> items)
        {
            foreach (var item in items.Where(i => i.Cantidad > 0))
            {
                Db.Cmd(cn, tx,
                    @"INSERT INTO dbo.DetallePedido (PedidoId, ProductoId, NombreProducto, PrecioUnitario, Cantidad, Notas)
                      VALUES (@p, @prod, @n, @precio, @cant, @notas)",
                    "@p", pedidoId, "@prod", item.ProductoId, "@n", Cut(item.Nombre, 120), "@precio", item.PrecioUnitario,
                    "@cant", item.Cantidad, "@notas", Cut(Blank(item.Notas), 200)).ExecuteNonQuery();
            }
        }

        /// <summary>sp_EnviarComandas dentro de la misma transacción (su BEGIN/COMMIT interno queda anidado).</summary>
        private static void EnviarComandas(SqlConnection cn, SqlTransaction tx, int pedidoId)
        {
            using (var cmd = Db.Cmd(cn, tx, "EXEC dbo.sp_EnviarComandas @PedidoId = @p", "@p", pedidoId))
            using (var rd = cmd.ExecuteReader())
                while (rd.Read()) { }
        }

        private static string ValidEstado(string estado) =>
            Array.IndexOf(PedidoDelivery.Estados, estado) >= 0 ? estado : "Nuevo";

        private static string Blank(string s) => string.IsNullOrWhiteSpace(s) ? null : s.Trim();

        private static string Cut(string s, int max) => s == null || s.Length <= max ? s : s.Substring(0, max);
    }
}
