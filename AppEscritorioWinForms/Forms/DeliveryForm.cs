using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using RestoOS.Data;
using RestoOS.Models;
using RestoOS.UI;
using RestoOS.Utils;

namespace RestoOS.Forms
{
    /// <summary>
    /// Delivery (migración de DeliveryView.xaml de WPF): cola de domicilios propios cobrados en el POS y de pedidos
    /// de Rappi / Uber Eats / DiDi Food cargados a mano con platos de la carta. Lee y guarda en SQL Server
    /// (<see cref="DeliveryStore"/>) y se refresca solo para ver lo que cargan otras cajas.
    /// </summary>
    public partial class DeliveryForm : Form
    {
        private List<PedidoDelivery> _all = new List<PedidoDelivery>();
        private string _lastSnapshot = string.Empty;
        private bool _refreshing;
        private bool _pendingForce;

        public DeliveryForm()
        {
            InitializeComponent();
            if (UiHelpers.IsDesignTime) return;

            cmbPlataforma.SelectedIndex = 0;
            cmbEstado.SelectedIndex = 0;
            grid.Rows.Clear();
            refreshTimer.Start();
            HandleDestroyed += (s, e) => { try { refreshTimer?.Stop(); } catch { } };
            Reload();
        }

        // ===================== Carga =====================

        /// <summary>Vuelve a leer los pedidos (la usa ShellForm al entrar a Delivery).</summary>
        public void Reload() => _ = ReloadAsync(true);

        private async Task ReloadAsync(bool force)
        {
            if (IsDisposed || Disposing) return;
            if (_refreshing) { if (force) _pendingForce = true; return; }
            if (!force && !Visible) return;

            _refreshing = true;
            try
            {
                var fresh = await Task.Run(() => DeliveryStore.Load(DateTime.Today.AddDays(-1)));
                if (IsDisposed || Disposing) return;
                SetSync(true);

                string snapshot = string.Join(";", fresh.Select(p => p.PedidoId + "|" + p.Estado + "|" + p.EstadoPedido + "|" + p.Total + "|" +
                                                                   p.Cliente + "|" + p.Id + "|" + p.Plataforma + "|" + p.Detalle));
                if (!force && snapshot == _lastSnapshot) return;
                _lastSnapshot = snapshot;
                _all = fresh;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                if (IsDisposed || Disposing) return;
                SetSync(false);
                if (force && Visible) Db.ShowError("cargar los pedidos de delivery", ex);
            }
            finally
            {
                _refreshing = false;
                if (_pendingForce && !IsDisposed && !Disposing)
                {
                    _pendingForce = false;
                    _ = ReloadAsync(true);
                }
            }
        }

        private void SetSync(bool ok)
        {
            if (lblSync == null || lblSync.IsDisposed) return;
            lblSync.Text = ok ? "Actualizado " + DateTime.Now.ToString("HH:mm:ss") : "Sin conexión";
            lblSync.ColorOverride = ok ? Color.Empty : Theme.Error;
        }

        private void RefreshTimer_Tick(object sender, EventArgs e) => _ = ReloadAsync(false);

        private void BtnRefresh_Click(object sender, EventArgs e) => Reload();

        // ===================== Tabla =====================

        private void ApplyFilter()
        {
            if (IsDisposed || Disposing) return;
            string plat = cmbPlataforma.SelectedItem?.ToString() ?? "Todas";
            string est = cmbEstado.SelectedItem?.ToString() ?? "Todos";
            string text = txtSearch.Text.Trim().ToLowerInvariant();

            // Conserva la fila seleccionada y el scroll al refrescar.
            int? selectedId = grid.CurrentRow?.Tag is PedidoDelivery sel ? sel.PedidoId : (int?)null;
            int firstRow = grid.FirstDisplayedScrollingRowIndex;

            grid.Rows.Clear();
            foreach (var p in _all.Where(p => (plat == "Todas" || p.Plataforma == plat)
                                              && (est == "Todos" || p.Estado == est)
                                              && (text.Length == 0 || p.Cliente.ToLowerInvariant().Contains(text)
                                                  || p.Detalle.ToLowerInvariant().Contains(text) || p.Id.ToLowerInvariant().Contains(text)))
                                  .OrderByDescending(p => p.Fecha))
            {
                string total = p.TotalText + (p.EstadoPedido == "Abierto" ? " (sin cobrar)" : string.Empty);
                int i = grid.Rows.Add(p.HoraText, p.Plataforma, p.Id, p.Cliente, p.Detalle, total, p.Estado, null, null, p.AccionAvanzar);
                var row = grid.Rows[i];
                row.Tag = p;
                row.Cells[colPlataforma.Index].Style.ForeColor = p.PlataformaColor;
                row.Cells[colEstado.Index].Style.ForeColor = p.EstadoColor;
                row.Cells[colTotal.Index].Style.ForeColor = Theme.Primary;
                row.Cells[colTotal.Index].Style.Font = Theme.GetFont(9.75F, FontStyle.Bold);
            }

            if (grid.Rows.Count == 0) return;
            try
            {
                if (firstRow >= 0) grid.FirstDisplayedScrollingRowIndex = Math.Min(firstRow, grid.Rows.Count - 1);
                var again = selectedId.HasValue ? grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as PedidoDelivery)?.PedidoId == selectedId) : null;
                grid.ClearSelection();
                if (again != null)
                {
                    again.Selected = true;
                    grid.CurrentCell = again.Cells[colHora.Index];
                }
            }
            catch { /* la tabla cambió de tamaño mientras se restauraba el scroll */ }
        }

        private void Filter_Changed(object sender, EventArgs e)
        {
            if (!UiHelpers.IsDesignTime) ApplyFilter();
        }

        // ===================== Acciones =====================

        private void BtnNew_Click(object sender, EventArgs e)
        {
            using (var dlg = new DeliveryDialogForm(null))
                if (dlg.ShowDialog(TopLevelControl ?? this) == DialogResult.OK) Reload();
        }

        private void Grid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !(grid.Rows[e.RowIndex].Tag is PedidoDelivery p)) return;

            if (e.ColumnIndex == colEditar.Index)
            {
                using (var dlg = new DeliveryDialogForm(p))
                    if (dlg.ShowDialog(TopLevelControl ?? this) == DialogResult.OK) Reload();
            }
            else if (e.ColumnIndex == colDelete.Index)
            {
                if (p.EstadoPedido != "Abierto")
                {
                    MessageBox.Show("El pedido " + p.Id + " ya se cobró. Para anularlo usa Reportes (pide el PIN de un administrador).",
                        "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                if (MessageBox.Show("¿Anular el pedido " + p.Id + " de " + p.Cliente + "?", "RestoOS", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                try
                {
                    DeliveryStore.Anular(p.PedidoId);
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(ex.Message, "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    Db.ShowError("anular el pedido", ex);
                }
                Reload();
            }
            else if (e.ColumnIndex == colAvanzar.Index && p.AccionAvanzar.Length > 0)
            {
                int i = Array.IndexOf(PedidoDelivery.Estados, p.Estado);
                if (i < 0 || i >= PedidoDelivery.Estados.Length - 1) return;
                try
                {
                    DeliveryStore.CambiarEstado(p.PedidoId, PedidoDelivery.Estados[i + 1]);
                    p.Avanzar();
                    BeginInvoke(new Action(ApplyFilter));
                }
                catch (Exception ex)
                {
                    Db.ShowError("cambiar el estado del pedido", ex);
                }
                Reload();
            }
        }

        private void sidebar_Load(object sender, EventArgs e)
        {

        }
    }
}
