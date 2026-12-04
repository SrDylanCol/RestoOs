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
using RestoOS.Views.Kds;

namespace RestoOS.Forms
{
    /// <summary>
    /// Cocina KDS (migración de KdsView.xaml de WPF): tres columnas Nuevo → En preparación → Listo.
    /// Las columnas y una tarjeta de ejemplo están en el diseñador; las comandas reales se leen de SQL Server
    /// (<see cref="ComandaStore"/>) cada pocos segundos en segundo plano, así la pantalla no se congela y
    /// recibe lo que se envía desde cualquier caja conectada a la misma base.
    /// </summary>
    public partial class KdsForm : Form
    {
        private const string AllStations = "Todas las estaciones";

        private List<KdsOrder> _orders = new List<KdsOrder>();
        /// <summary>Comandas "Listo" que cocina marcó como entregadas (se ocultan en esta pantalla).</summary>
        private readonly HashSet<int> _dismissedIds = new HashSet<int>();
        private string _lastSnapshot = string.Empty;
        private bool _refreshing;
        private bool _pendingForce;
        private bool _loadingStations;

        public KdsForm()
        {
            InitializeComponent();
            if (UiHelpers.IsDesignTime) return;

            LoadStations();
            RefreshAll();   // quita las tarjetas de ejemplo del diseñador mientras llega la primera carga
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
            clockTimer.Start();
            refreshTimer.Start();
            HandleDestroyed += (s, e) =>
            {
                try { clockTimer?.Stop(); } catch { }
                try { refreshTimer?.Stop(); } catch { }
            };
            _ = ReloadAsync(true);
        }

        // ===================== Carga =====================

        private void LoadStations()
        {
            _loadingStations = true;
            cmbStation.Items.Clear();
            cmbStation.Items.Add(AllStations);
            try
            {
                foreach (var (_, nombre) in ComandaStore.Estaciones()) cmbStation.Items.Add(nombre);
            }
            catch { /* sin conexión: queda solo "Todas"; el refresco mostrará "Sin conexión" */ }
            cmbStation.SelectedIndex = 0;
            _loadingStations = false;
        }

        /// <summary>
        /// Lee las comandas en segundo plano. Si nada cambió solo actualiza la hora de sincronización
        /// (no se reconstruyen tarjetas ni se pierde el scroll). La usa también ShellForm al entrar a Cocina.
        /// </summary>
        public async Task ReloadAsync(bool force = false)
        {
            if (IsDisposed || Disposing) return;
            if (_refreshing) { if (force) _pendingForce = true; return; }
            if (!force && !Visible) return;

            _refreshing = true;
            try
            {
                var fresh = await Task.Run(() => ComandaStore.Pendientes());
                if (IsDisposed || Disposing) return;

                _dismissedIds.IntersectWith(fresh.Select(o => o.Id));
                var visible = fresh.Where(o => !_dismissedIds.Contains(o.Id)).ToList();
                SetSync(true);

                string snapshot = BuildSnapshot(visible);
                if (!force && snapshot == _lastSnapshot) return;
                _lastSnapshot = snapshot;
                _orders = visible;
                RefreshAll();
            }
            catch
            {
                // En cocina no se abre un mensaje cada 5 segundos: se avisa en la cabecera y se reintenta en el próximo ciclo.
                if (!IsDisposed && !Disposing) SetSync(false);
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

        private static string BuildSnapshot(IEnumerable<KdsOrder> orders) =>
            string.Join(";", orders.Select(o => o.Id + "|" + o.Status + "|" + o.Items.Count + "|" + o.Mesa + "|" + o.Station));

        private void SetSync(bool ok)
        {
            if (lblSync == null || lblSync.IsDisposed) return;
            lblSync.Text = ok ? "Sync " + DateTime.Now.ToString("HH:mm:ss") : "Sin conexión";
            lblSync.ColorOverride = ok ? Color.Empty : Theme.Error;
        }

        private void RefreshTimer_Tick(object sender, EventArgs e) => _ = ReloadAsync();

        // ===================== Tablero =====================

        private string SelectedStation => cmbStation.SelectedItem?.ToString() ?? AllStations;

        private void RefreshAll()
        {
            if (IsDisposed || Disposing) return;
            string station = SelectedStation;
            var visible = _orders.Where(o => station == AllStations || o.Station == station).ToList();

            Fill(listNuevo, visible.Where(o => o.Status == KdsStatus.Nuevo));
            Fill(listPrep, visible.Where(o => o.Status == KdsStatus.Preparacion));
            Fill(listListo, visible.Where(o => o.Status == KdsStatus.Listo));

            badgeNuevo.Text = visible.Count(o => o.Status == KdsStatus.Nuevo).ToString();
            badgePrep.Text = visible.Count(o => o.Status == KdsStatus.Preparacion).ToString();
            badgeListo.Text = visible.Count(o => o.Status == KdsStatus.Listo).ToString();
            lblPending.Text = visible.Count(o => o.Status != KdsStatus.Listo) + " pendientes";
        }

        /// <summary>Reconstruye una columna conservando su posición de scroll.</summary>
        private void Fill(RFlowPanel list, IEnumerable<KdsOrder> orders)
        {
            int scrollY = -list.AutoScrollPosition.Y;
            bool showStation = SelectedStation == AllStations;

            list.SuspendLayout();
            foreach (Control c in list.Controls.Cast<Control>().ToList()) c.Dispose();
            list.Controls.Clear();
            foreach (var o in orders)
            {
                var card = new KdsOrderCard { Width = CardWidth(list) };
                card.SetOrder(o);
                if (showStation) card.Mesa = o.Mesa + " · " + o.Station;
                card.BackClicked += Card_BackClicked;
                card.ForwardClicked += Card_ForwardClicked;
                list.Controls.Add(card);
            }
            list.ResumeLayout(true);
            if (scrollY > 0) list.AutoScrollPosition = new Point(0, scrollY);
        }

        private static int CardWidth(Control list) => Math.Max(200, list.ClientSize.Width - 4);

        private void Card_BackClicked(object sender, EventArgs e)
        {
            var o = ((KdsOrderCard)sender).Order;
            if (o == null) return;
            try
            {
                o.Status = ComandaStore.Retroceder(o.Id);
                if (o.Status != KdsStatus.Listo) o.ReadyAt = null;
            }
            catch (Exception ex)
            {
                Db.ShowError("cambiar el estado de la comanda", ex);
            }
            AfterCardChange();
        }

        private void Card_ForwardClicked(object sender, EventArgs e)
        {
            var o = ((KdsOrderCard)sender).Order;
            if (o == null) return;
            if (o.Status == KdsStatus.Listo)
            {
                // "Entregado": la tabla Comanda no tiene ese estado; se oculta aquí y deja de listarse a los
                // ComandaStore.ListoVisibleMinutes minutos en las demás pantallas.
                _dismissedIds.Add(o.Id);
                _orders.Remove(o);
                BeginInvoke(new Action(RefreshAll));
                return;
            }
            try
            {
                o.Status = ComandaStore.Avanzar(o.Id);
                if (o.Status == KdsStatus.Listo) o.ReadyAt = DateTime.Now;
            }
            catch (Exception ex)
            {
                Db.ShowError("cambiar el estado de la comanda", ex);
            }
            AfterCardChange();
        }

        /// <summary>Pinta el cambio al instante y vuelve a leer la base para reflejar el estado guardado.</summary>
        private void AfterCardChange()
        {
            // BeginInvoke: la tarjeta que disparó el clic se destruye al reconstruir la columna.
            BeginInvoke(new Action(() =>
            {
                RefreshAll();
                _ = ReloadAsync(true);
            }));
        }

        private void CmbStation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!UiHelpers.IsDesignTime && !_loadingStations) RefreshAll();
        }

        private void List_Resize(object sender, EventArgs e)
        {
            var list = (Control)sender;
            foreach (Control c in list.Controls) c.Width = CardWidth(list);
        }

        private void ClockTimer_Tick(object sender, EventArgs e)
        {
            if (IsDisposed || Disposing || lblClock == null || lblClock.IsDisposed) return;
            lblClock.Text = DateTime.Now.ToString("HH:mm:ss");
            foreach (var list in new Control[] { listNuevo, listPrep, listListo })
                foreach (Control c in list.Controls)
                    if (c is KdsOrderCard card) card.RefreshElapsed();
        }

        private void topBar_Load(object sender, EventArgs e)
        {

        }
    }
}
