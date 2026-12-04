using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using RestoOS.Data;
using RestoOS.Models;
using RestoOS.UI;

namespace RestoOS.Forms
{
    /// <summary>
    /// Crear o editar un pedido de delivery con platos de la carta (precio delivery).
    /// Guarda directo en la base (<see cref="DeliveryStore"/>): si algo falla, el diálogo sigue abierto con los datos.
    /// </summary>
    public partial class DeliveryDialogForm : RDialogForm
    {
        private sealed class PlataformaItem
        {
            public int Id { get; set; }
            public string Nombre { get; set; }
            public override string ToString() => Nombre;
        }

        private sealed class ProductoItem
        {
            public MenuItem Item { get; set; }
            public decimal Precio => Item.PriceDelivery > 0 ? Item.PriceDelivery : Item.PriceSalon;
            public override string ToString() => Item.Name + "  ·  " + Fmt.Money(Precio);
        }

        private readonly PedidoDelivery _original;
        private readonly List<DeliveryItem> _items = new List<DeliveryItem>();
        private bool _platosEditables = true;

        /// <summary>Id del pedido guardado.</summary>
        public int PedidoId { get; private set; }

        public DeliveryDialogForm() : this(null) { }

        public DeliveryDialogForm(PedidoDelivery p)
        {
            InitializeComponent();
            _original = p;
            if (UiHelpers.IsDesignTime) return;

            LoadProductos();
            bool kds = LocalSettings.IsModuleEnabled("kds");

            if (p == null)
            {
                Text = lblTitle.Text = "Nuevo pedido";
                LoadPlataformas(null);
                cmbEstado.SelectedIndex = 0;
                swEnviarCocina.Visible = kds;
                swEnviarCocina.Checked = kds;
                RenderItems();
                return;
            }

            Text = lblTitle.Text = p.EsDomicilio ? "Domicilio propio" : "Editar pedido";
            if (p.EsDomicilio)
            {
                cmbPlataforma.Items.Clear();
                cmbPlataforma.Items.Add(PedidoDelivery.DomicilioPropio);
                cmbPlataforma.SelectedIndex = 0;
                cmbPlataforma.Enabled = false;
                txtId.Text = p.Id;
                txtId.Enabled = false;
                lblDireccion.Text = "Dirección *";
            }
            else
            {
                LoadPlataformas(p.PlataformaId);
                txtId.Text = p.Id;
            }
            txtCliente.Text = p.Cliente;
            txtTelefono.Text = p.Telefono;
            txtDireccion.Text = p.Direccion;
            int e = cmbEstado.Items.IndexOf(p.Estado);
            cmbEstado.SelectedIndex = e >= 0 ? e : 0;

            foreach (var item in p.Items)
                _items.Add(new DeliveryItem { ProductoId = item.ProductoId, Nombre = item.Nombre, Cantidad = item.Cantidad, PrecioUnitario = item.PrecioUnitario, Notas = item.Notas });

            _platosEditables = p.PlatosEditables;
            if (!_platosEditables)
            {
                cmbProducto.Enabled = txtCantidad.Enabled = btnAddItem.Enabled = false;
                lblPlatos.Text = p.EstadoPedido == "Abierto"
                    ? "Platos (ya están en cocina: no se pueden cambiar)"
                    : "Platos (pedido cobrado: no se pueden cambiar)";
            }

            bool abierto = p.EstadoPedido == "Abierto";
            swEnviarCocina.Visible = kds && abierto;
            swEnviarCocina.Checked = false;
            swEnviarCocina.Text = "Enviar a cocina lo pendiente al guardar";
            RenderItems();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (_original == null) txtId.Focus();
            else txtCliente.Focus();
        }

        // ===================== Carga =====================

        private void LoadPlataformas(int? selectedId)
        {
            cmbPlataforma.Items.Clear();
            try
            {
                foreach (var (id, nombre) in DeliveryStore.Plataformas())
                    cmbPlataforma.Items.Add(new PlataformaItem { Id = id, Nombre = nombre });
            }
            catch (Exception ex)
            {
                Db.ShowError("cargar las plataformas", ex);
            }
            var selected = cmbPlataforma.Items.OfType<PlataformaItem>().FirstOrDefault(x => x.Id == selectedId);
            if (selected != null) cmbPlataforma.SelectedItem = selected;
            else if (cmbPlataforma.Items.Count > 0) cmbPlataforma.SelectedIndex = 0;
        }

        /// <summary>Platos disponibles de la carta (los pausados o agotados no se ofrecen).</summary>
        private void LoadProductos()
        {
            cmbProducto.Items.Clear();
            var menu = MenuStore.Current;
            foreach (var cat in menu.Categories)
                foreach (var item in menu.Items.Where(i => i.CategoryId == cat.Id && i.DbId > 0 && i.IsAvailable && i.Stock != 0)
                                               .OrderBy(i => i.Position))
                    cmbProducto.Items.Add(new ProductoItem { Item = item });
            if (cmbProducto.Items.Count > 0) cmbProducto.SelectedIndex = 0;
        }

        // ===================== Platos =====================

        private void RenderItems()
        {
            gridItems.Rows.Clear();
            foreach (var item in _items)
            {
                int i = gridItems.Rows.Add(item.Nombre + (string.IsNullOrWhiteSpace(item.Notas) ? string.Empty : " (" + item.Notas + ")"),
                                           item.Cantidad, item.SubtotalText);
                gridItems.Rows[i].Tag = item;
            }
            colQuitar.Visible = _platosEditables;
            lblTotalValor.Text = Fmt.Money(_items.Sum(x => x.Subtotal));
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            if (!(cmbProducto.SelectedItem is ProductoItem prod)) return;
            if (!int.TryParse(txtCantidad.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int cant) || cant < 1 || cant > 999)
            {
                MessageBox.Show("Cantidad inválida (1 a 999).", "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCantidad.Focus();
                return;
            }
            var existing = _items.FirstOrDefault(x => x.ProductoId == prod.Item.DbId && x.PrecioUnitario == prod.Precio && string.IsNullOrEmpty(x.Notas));
            if (existing != null) existing.Cantidad = Math.Min(999, existing.Cantidad + cant);
            else _items.Add(new DeliveryItem { ProductoId = prod.Item.DbId, Nombre = prod.Item.Name, Cantidad = cant, PrecioUnitario = prod.Precio });
            txtCantidad.Text = "1";
            RenderItems();
        }

        private void GridItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (!_platosEditables || e.RowIndex < 0 || e.ColumnIndex != colQuitar.Index) return;
            if (gridItems.Rows[e.RowIndex].Tag is DeliveryItem item)
            {
                _items.Remove(item);
                BeginInvoke(new Action(RenderItems));
            }
        }

        // ===================== Guardar =====================

        private void BtnSave_Click(object sender, EventArgs e)
        {
            string cliente = txtCliente.Text.Trim();
            if (cliente.Length == 0)
            {
                MessageBox.Show("Cliente requerido.", "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtCliente.Focus();
                return;
            }
            if (_items.Count == 0)
            {
                MessageBox.Show("Agrega al menos un plato de la carta.", "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmbProducto.Focus();
                return;
            }
            bool esDomicilio = _original != null && _original.EsDomicilio;
            if (esDomicilio && txtDireccion.Text.Trim().Length == 0)
            {
                MessageBox.Show("Un domicilio propio necesita dirección.", "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtDireccion.Focus();
                return;
            }
            var plataforma = cmbPlataforma.SelectedItem as PlataformaItem;
            if (!esDomicilio && plataforma == null)
            {
                MessageBox.Show("Elige la plataforma.", "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string codigo = txtId.Text.Trim();
            if (!esDomicilio && codigo.Length == 0) codigo = "#N-" + DateTime.Now.ToString("HHmmss");
            string estado = cmbEstado.SelectedItem?.ToString() ?? "Nuevo";
            bool enviar = swEnviarCocina.Visible && swEnviarCocina.Checked;

            Cursor = Cursors.WaitCursor;
            try
            {
                if (_original == null)
                {
                    var dto = new DeliveryStore.NuevoPedidoDelivery
                    {
                        PlataformaId = plataforma.Id,
                        CodigoExterno = codigo,
                        Cliente = cliente,
                        Telefono = txtTelefono.Text.Trim(),
                        Direccion = txtDireccion.Text.Trim(),
                        Estado = estado
                    };
                    dto.Items.AddRange(_items);
                    PedidoId = DeliveryStore.CrearPedidoPlataforma(dto, enviar);
                }
                else
                {
                    var p = new PedidoDelivery(_original.Fecha, esDomicilio ? PedidoDelivery.DomicilioPropio : plataforma.Nombre,
                                               esDomicilio ? _original.Id : codigo, cliente, _original.Detalle, _original.Total, estado)
                    {
                        PedidoId = _original.PedidoId,
                        Origen = _original.Origen,
                        PlataformaId = esDomicilio ? (int?)null : plataforma.Id,
                        Telefono = txtTelefono.Text.Trim(),
                        Direccion = txtDireccion.Text.Trim(),
                        EstadoPedido = _original.EstadoPedido,
                        EnviadoACocina = _original.EnviadoACocina
                    };
                    p.Items.AddRange(_items);
                    DeliveryStore.ActualizarPedido(p, enviar);
                    PedidoId = p.PedidoId;
                }
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            catch (Exception ex)
            {
                Db.ShowError("guardar el pedido", ex);
                return;
            }
            finally { Cursor = Cursors.Default; }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
