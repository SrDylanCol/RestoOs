using System;
using System.Collections.Generic;
using System.Linq;
using RestoOS.Models;

namespace RestoOS.Data
{
    /// <summary>
    /// Comandas de cocina (tablas Comanda, Estacion y DetallePedido).
    /// El POS las crea con <see cref="Enviar"/> (sp_EnviarComandas agrupa las líneas no enviadas por estación)
    /// y el KDS las lee con <see cref="Pendientes"/> y las mueve con <see cref="Avanzar"/> / <see cref="Retroceder"/>.
    /// </summary>
    public static class ComandaStore
    {
        /// <summary>Minutos que una comanda "Listo" sigue visible en el KDS si nadie la marca como entregada.</summary>
        public const int ListoVisibleMinutes = 60;

        /// <summary>Horas hacia atrás que se buscan comandas sin terminar (cubre turnos que pasan de medianoche).</summary>
        public const int PendientesHoras = 18;

        /// <summary>Comanda creada al enviar un pedido a cocina.</summary>
        public class ComandaCreada
        {
            public int ComandaId { get; set; }
            public string Estacion { get; set; }
        }

        /// <summary>Resultado de "Enviar a cocina" desde el POS.</summary>
        public class ResultadoEnvio
        {
            public List<ComandaCreada> Comandas { get; } = new List<ComandaCreada>();
            /// <summary>Platos que no se enviaron porque su categoría no tiene estación de cocina.</summary>
            public List<string> SinEstacion { get; } = new List<string>();
        }

        /// <summary>Crea una comanda por estación con las líneas no enviadas del pedido (sp_EnviarComandas).</summary>
        public static List<ComandaCreada> Enviar(int pedidoId)
        {
            return Db.Query("EXEC dbo.sp_EnviarComandas @PedidoId = @p",
                rd => new ComandaCreada { ComandaId = Db.Int(rd, "ComandaId"), Estacion = Db.Str(rd, "Estacion") },
                "@p", pedidoId);
        }

        /// <summary>Platos no enviados del pedido cuya categoría no tiene estación (no llegarían a ningún KDS).</summary>
        public static List<string> LineasSinEstacion(int pedidoId)
        {
            return Db.Query(@"SELECT CONCAT(N'x', d.Cantidad, N' ', d.NombreProducto, N' (', c.Nombre, N')') AS Linea
                              FROM dbo.DetallePedido d
                              JOIN dbo.Producto pr ON pr.Id = d.ProductoId
                              JOIN dbo.Categoria c ON c.Id = pr.CategoriaId
                              WHERE d.PedidoId = @p AND d.ComandaId IS NULL AND c.EstacionId IS NULL
                              ORDER BY d.Id",
                rd => Db.Str(rd, "Linea"), "@p", pedidoId);
        }

        /// <summary>Estaciones de cocina (Parrilla, Fría, Barra...). Las usan el filtro del KDS y el diálogo de categorías.</summary>
        public static List<(int Id, string Nombre)> Estaciones()
        {
            return Db.Query("SELECT Id, Nombre FROM dbo.Estacion ORDER BY Id",
                rd => (Db.Int(rd, "Id"), Db.Str(rd, "Nombre")));
        }

        /// <summary>
        /// Comandas que la cocina debe ver: las que no están listas (de las últimas <see cref="PendientesHoras"/> horas)
        /// y las listas desde hace menos de <see cref="ListoVisibleMinutes"/> minutos. Los pedidos anulados no aparecen.
        /// </summary>
        /// <param name="estacion">Nombre de la estación, o null para todas.</param>
        public static List<KdsOrder> Pendientes(string estacion = null)
        {
            var orders = Db.Query(@"SELECT c.Id, c.PedidoId, e.Nombre AS Estacion, c.Estado, c.FechaCreacion, c.FechaListo,
                                           p.Origen, p.Estado AS PedidoEstado, p.CodigoExterno,
                                           m.Nombre AS Mesa, pl.Nombre AS Plataforma, cl.Nombre AS Cliente
                                    FROM dbo.Comanda c
                                    JOIN dbo.Estacion e         ON e.Id = c.EstacionId
                                    JOIN dbo.Pedido p           ON p.Id = c.PedidoId
                                    LEFT JOIN dbo.Mesa m        ON m.Id = p.MesaId
                                    LEFT JOIN dbo.Plataforma pl ON pl.Id = p.PlataformaId
                                    LEFT JOIN dbo.Cliente cl    ON cl.Id = p.ClienteId
                                    WHERE p.Estado <> N'Anulado'
                                      AND ((c.Estado <> N'Listo' AND c.FechaCreacion >= DATEADD(HOUR, -@horas, SYSDATETIME()))
                                           OR (c.Estado = N'Listo' AND c.FechaListo >= DATEADD(MINUTE, -@min, SYSDATETIME())))
                                      AND (@est IS NULL OR e.Nombre = @est)
                                    ORDER BY c.FechaCreacion, c.Id",
                rd => new KdsOrder(Titulo(Db.Str(rd, "Mesa"), Db.Str(rd, "Plataforma"), Db.Str(rd, "CodigoExterno"),
                                          Db.Str(rd, "Origen"), Db.Str(rd, "Cliente")),
                                   Db.Str(rd, "Estacion"), Db.Date(rd, "FechaCreacion"))
                {
                    Id = Db.Int(rd, "Id"),
                    PedidoId = Db.Int(rd, "PedidoId"),
                    PedidoEstado = Db.Str(rd, "PedidoEstado") ?? "Abierto",
                    Status = ToStatus(Db.Str(rd, "Estado")),
                    ReadyAt = rd.IsDBNull(rd.GetOrdinal("FechaListo")) ? (DateTime?)null : Db.Date(rd, "FechaListo")
                },
                "@horas", PendientesHoras, "@min", ListoVisibleMinutes, "@est", string.IsNullOrWhiteSpace(estacion) ? null : estacion);

            if (orders.Count == 0) return orders;

            // Líneas de todas las comandas en una sola consulta (sin N+1). Los Id son enteros: el IN es seguro.
            var byId = orders.ToDictionary(o => o.Id);
            string ids = string.Join(",", byId.Keys);
            foreach (var line in Db.Query("SELECT ComandaId, NombreProducto, Cantidad, Notas FROM dbo.DetallePedido " +
                                          "WHERE ComandaId IN (" + ids + ") ORDER BY Id",
                         rd => new
                         {
                             ComandaId = Db.Int(rd, "ComandaId"),
                             Item = new KdsItem("x" + Db.Int(rd, "Cantidad") + " " + Db.Str(rd, "NombreProducto"), Db.Str(rd, "Notas"))
                         }))
            {
                if (byId.TryGetValue(line.ComandaId, out var order)) order.Items.Add(line.Item);
            }
            return orders;
        }

        /// <summary>Nuevo → Preparacion → Listo (guarda la hora en que quedó lista). Devuelve el estado resultante.</summary>
        public static KdsStatus Avanzar(int comandaId)
        {
            return CambiarEstado(@"UPDATE dbo.Comanda
                                      SET Estado     = CASE Estado
                                                           WHEN N'Nuevo'       THEN N'Preparacion'
                                                           WHEN N'Preparacion' THEN N'Listo'
                                                           ELSE Estado
                                                       END,
                                          FechaListo = CASE Estado
                                                           WHEN N'Preparacion' THEN SYSDATETIME()
                                                           ELSE FechaListo
                                                       END
                                   OUTPUT inserted.Estado
                                    WHERE Id = @id", comandaId);
        }

        /// <summary>Listo → Preparacion → Nuevo (al salir de "Listo" se borra la hora). Devuelve el estado resultante.</summary>
        public static KdsStatus Retroceder(int comandaId)
        {
            return CambiarEstado(@"UPDATE dbo.Comanda
                                      SET Estado     = CASE Estado
                                                           WHEN N'Listo'       THEN N'Preparacion'
                                                           WHEN N'Preparacion' THEN N'Nuevo'
                                                           ELSE Estado
                                                       END,
                                          FechaListo = CASE Estado
                                                           WHEN N'Listo' THEN NULL
                                                           ELSE FechaListo
                                                       END
                                   OUTPUT inserted.Estado
                                    WHERE Id = @id", comandaId);
        }

        private static KdsStatus CambiarEstado(string sql, int comandaId)
        {
            object estado = Db.Scalar(sql, "@id", comandaId);
            if (estado == null) throw new InvalidOperationException("La comanda ya no existe.");
            return ToStatus(Convert.ToString(estado));
        }

        /// <summary>Estado de la tabla Comanda → enum del KDS.</summary>
        public static KdsStatus ToStatus(string estado) =>
            estado == "Preparacion" ? KdsStatus.Preparacion :
            estado == "Listo" ? KdsStatus.Listo : KdsStatus.Nuevo;

        /// <summary>Título de la tarjeta: mesa, plataforma con su código, domicilio con el cliente o el origen.</summary>
        public static string Titulo(string mesa, string plataforma, string codigoExterno, string origen, string cliente)
        {
            if (!string.IsNullOrWhiteSpace(mesa)) return mesa;
            if (!string.IsNullOrWhiteSpace(plataforma))
                return plataforma + (string.IsNullOrWhiteSpace(codigoExterno) ? string.Empty : " " + codigoExterno);
            if (origen == "Domicilio")
                return "Domicilio" + (string.IsNullOrWhiteSpace(cliente) ? string.Empty : " · " + cliente);
            return string.IsNullOrWhiteSpace(origen) ? "Pedido" : origen;
        }
    }
}
