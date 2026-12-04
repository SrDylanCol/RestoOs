using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;
using RestoOS.Data;
using RestoOS.UI;
using RestoOS.Utils;

namespace RestoOS.Forms
{
    /// <summary>
    /// Configuración (migración de ConfiguracionView.xaml de WPF). Solo Admin.
    /// Guarda los datos del negocio y el impuesto en SQL Server (tabla Configuracion),
    /// crea respaldos completos de la base y programa el respaldo diario (ver Data/BackupService.cs).
    /// </summary>
    public partial class SettingsForm : Form
    {
        /// <summary>Se guardaron nombre/dirección (el Shell actualiza la sucursal del sidebar).</summary>
        public event EventHandler RestaurantSaved;

        private static readonly int[] TaxValues = { 0, 8, 19, 27 };
        private static string BackupRoot => BackupService.FolderOf(BackupService.LoadConfig());

        /// <summary>Tablas que se cuentan en "Datos guardados".</summary>
        private static readonly (string Table, string Label)[] DataTables =
        {
            ("Producto", "Platos"), ("Mesa", "Mesas"), ("Insumo", "Insumos"), ("Pedido", "Pedidos"),
            ("Venta", "Ventas"), ("Reserva", "Reservas"), ("Cliente", "Clientes"), ("Usuario", "Usuarios")
        };

        public SettingsForm()
        {
            InitializeComponent();
            if (UiHelpers.IsDesignTime) return;
            LoadData();
        }

        public void LoadData()
        {
            var info = LocalSettings.LoadRestaurant();
            txtName.Text = info.Name;
            txtAddress.Text = info.Address;
            txtPhone.Text = info.Phone;
            txtCurrency.Text = info.CurrencySymbol;
            txtLogo.Text = info.LogoPath;

            int tax = Array.IndexOf(TaxValues, LocalSettings.LoadTaxPercent());
            cmbTax.SelectedIndex = tax >= 0 ? tax : 1;

            LoadBackupStatus();

            var sb = new StringBuilder();
            sb.AppendLine("SQL Server: " + Db.ServerName + " · base " + Db.DatabaseName);
            try
            {
                var counts = new List<string>();
                foreach (var (table, label) in DataTables)
                    counts.Add(label + ": " + Db.Scalar("SELECT COUNT(*) FROM dbo." + table));
                sb.AppendLine(string.Join(" · ", counts));
            }
            catch (Exception ex)
            {
                sb.AppendLine("No se pudo leer la base: " + ex.Message);
            }
            sb.Append("Conexión: " + (File.Exists(Db.ConnectionFile) ? Db.ConnectionFile : "LocalDB por defecto (crea " + Db.ConnectionFile + " para cambiarla)"));
            lblDataInfo.Text = sb.ToString();
        }

        private void BtnBrowse_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog { Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp|Todos|*.*" })
                if (dlg.ShowDialog(TopLevelControl ?? this) == DialogResult.OK) txtLogo.Text = dlg.FileName;
        }

        private void BtnSaveRestaurant_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (name.Length == 0)
            {
                MessageBox.Show("El nombre del restaurante es requerido.", "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtName.Focus();
                return;
            }
            try
            {
                LocalSettings.SaveRestaurant(new LocalSettings.RestaurantInfo
                {
                    Name = name,
                    Address = txtAddress.Text.Trim(),
                    Phone = txtPhone.Text.Trim(),
                    CurrencySymbol = txtCurrency.Text.Trim(),
                    LogoPath = txtLogo.Text.Trim()
                });
                RestaurantSaved?.Invoke(this, EventArgs.Empty);
                LoadData();
                MessageBox.Show("Datos guardados.", "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Db.ShowError("guardar los datos del restaurante", ex);
            }
        }

        private void BtnSaveTax_Click(object sender, EventArgs e)
        {
            int value = TaxValues[Math.Max(0, cmbTax.SelectedIndex)];
            try
            {
                LocalSettings.SaveTaxPercent(value);
                LoadData();
                MessageBox.Show("Impuesto por defecto: " + cmbTax.SelectedItem + ".", "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Db.ShowError("guardar el impuesto", ex);
            }
        }

        // ===================== Respaldo =====================

        /// <summary>Último respaldo, alerta si pasaron demasiados días y estado del respaldo diario.</summary>
        private void LoadBackupStatus()
        {
            var cfg = BackupService.LoadConfig();
            BackupStatus status;
            try { status = BackupService.GetStatus(); }
            catch (Exception ex)
            {
                lblBackupInfo.Text = "No se pudo leer el estado de los respaldos: " + ex.Message;
                lblBackupAlert.Visible = false;
                return;
            }

            lblBackupInfo.Text = status.LastBackupDate.HasValue
                ? "Último respaldo: " + status.LastBackupDate.Value.ToString("dd/MM/yyyy HH:mm") +
                  (string.IsNullOrEmpty(status.LastFileName) ? string.Empty : " (" + status.LastFileName + ")") +
                  " · " + status.LocalCount + " archivo(s) en la carpeta de respaldos."
                : "Sin respaldos aún.";

            lblBackupAlert.Visible = status.IsOverdue;
            if (status.IsOverdue)
            {
                lblBackupAlert.Text = status.LastBackupDate.HasValue
                    ? "⚠ Hace " + status.DaysSinceLast + " días que no se realiza un respaldo."
                    : "⚠ Todavía no hay ningún respaldo de la base.";
                lblBackupAlert.ColorOverride = status.LastBackupDate.HasValue ? Theme.Secondary : Theme.Error;
            }

            swAutoBackup.Checked = cfg.Enabled && status.TaskInstalled;
            txtBackupTime.Text = cfg.DailyTime;
            txtRetention.Text = cfg.RetentionCount.ToString();

            bool local = status.IsLocalServer;
            swAutoBackup.Enabled = txtBackupTime.Enabled = txtRetention.Enabled = btnSaveSchedule.Enabled = local;
            if (!local)
                lblScheduleInfo.Text = "Esta PC es cliente. Configura el respaldo automático en la PC servidor (" + Db.ServerName + ").";
            else if (status.TaskInstalled)
                lblScheduleInfo.Text = "Respaldo diario activo a las " + cfg.DailyTime + " (tarea " + BackupService.TaskName +
                                       "), se conservan los últimos " + cfg.RetentionCount + ". Registro: " + BackupService.LogFile;
            else
                lblScheduleInfo.Text = cfg.Enabled
                    ? "⚠ El respaldo diario estaba activado pero la tarea de Windows no existe: pulsa \"Guardar programación\"."
                    : "Respaldo diario sin programar.";
        }

        /// <summary>Respaldo completo ahora mismo (aplica la misma retención que el automático).</summary>
        private void BtnBackup_Click(object sender, EventArgs e)
        {
            BackupResult result;
            Cursor = Cursors.WaitCursor;
            try { result = BackupService.RunBackup(); }
            finally { Cursor = Cursors.Default; }

            if (!result.Ok)
            {
                MessageBox.Show("No se pudo crear el respaldo.\n\n" + result.Error, "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Error);
                LoadBackupStatus();
                return;
            }
            LoadData();
            MessageBox.Show("Respaldo creado en:\n" + (result.InServerFolder ? "la carpeta de respaldos de SQL Server:\n" : string.Empty) + result.Path +
                            (result.Purged.Count > 0 ? "\n\nSe borraron " + result.Purged.Count + " respaldo(s) antiguo(s)." : string.Empty),
                "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnSaveSchedule_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtRetention.Text.Trim(), out int retention))
            {
                MessageBox.Show("Escribe cuántos respaldos conservar (por ejemplo 14).", "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtRetention.Focus();
                return;
            }
            Cursor = Cursors.WaitCursor;
            (bool Ok, string Message) result;
            try { result = BackupService.SaveSchedule(swAutoBackup.Checked, txtBackupTime.Text, retention); }
            finally { Cursor = Cursors.Default; }

            LoadBackupStatus();
            MessageBox.Show(result.Message, "RestoOS", MessageBoxButtons.OK, result.Ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
        }

        private void BtnOpenFolder_Click(object sender, EventArgs e)
        {
            try
            {
                Directory.CreateDirectory(BackupRoot);
                Process.Start("explorer.exe", BackupRoot);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo abrir la carpeta: " + ex.Message, "RestoOS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRefreshData_Click(object sender, EventArgs e) => LoadData();
    }
}
