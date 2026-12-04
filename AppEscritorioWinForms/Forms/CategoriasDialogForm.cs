using System;
using System.Linq;
using System.Windows.Forms;
using RestoOS.Data;
using RestoOS.Models;
using RestoOS.UI;

namespace RestoOS.Forms
{
    /// <summary>
    /// Agregar, ordenar y eliminar categorías de la carta y elegir la estación de cocina de cada una
    /// (los cambios se aplican sobre la carta abierta; el Menú digital los publica al cerrar).
    /// </summary>
    public partial class CategoriasDialogForm : RDialogForm
    {
        private const string SinCocina = "(Sin cocina)";

        /// <summary>Opción del combo de estaciones (Id null = la categoría no se envía al KDS).</summary>
        private sealed class EstacionItem
        {
            public int? Id { get; set; }
            public string Nombre { get; set; }
            public override string ToString() => Nombre;
        }

        private readonly MenuData _data;
        private bool _syncingStation;

        public CategoriasDialogForm() : this(new MenuData()) { }

        public CategoriasDialogForm(MenuData data)
        {
            InitializeComponent();
            _data = data;
            if (UiHelpers.IsDesignTime) return;
            LoadEstaciones();
            Render(0);
        }

        private void LoadEstaciones()
        {
            cmbEstacion.Items.Clear();
            cmbEstacion.Items.Add(new EstacionItem { Id = null, Nombre = SinCocina });
            try
            {
                foreach (var (id, nombre) in ComandaStore.Estaciones())
                    cmbEstacion.Items.Add(new EstacionItem { Id = id, Nombre = nombre });
            }
            catch (Exception ex)
            {
                Db.ShowError("cargar las estaciones de cocina", ex);
            }
        }

        private EstacionItem FindEstacion(int? id) =>
            cmbEstacion.Items.OfType<EstacionItem>().FirstOrDefault(x => x.Id == id) ?? cmbEstacion.Items.OfType<EstacionItem>().FirstOrDefault();

        private string EstacionText(Category c) => c.EstacionId.HasValue ? (FindEstacion(c.EstacionId)?.Nombre ?? c.EstacionNombre ?? "?") : SinCocina;

        /// <summary>El combo muestra la estación de la fila seleccionada.</summary>
        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            if (UiHelpers.IsDesignTime) return;
            var c = grid.CurrentRow?.Tag as Category;
            _syncingStation = true;
            cmbEstacion.Enabled = c != null;
            cmbEstacion.SelectedItem = c == null ? null : FindEstacion(c.EstacionId);
            _syncingStation = false;
        }

        /// <summary>Cambiar el combo asigna esa estación a la categoría seleccionada.</summary>
        private void CmbEstacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_syncingStation || UiHelpers.IsDesignTime) return;
            if (!(grid.CurrentRow?.Tag is Category c) || !(cmbEstacion.SelectedItem is EstacionItem est)) return;
            c.EstacionId = est.Id;
            c.EstacionNombre = est.Id.HasValue ? est.Nombre : null;
            grid.CurrentRow.Cells[colEstacion.Index].Value = EstacionText(c);
        }

        private void Render(int select)
        {
            grid.Rows.Clear();
            foreach (var c in _data.Categories)
            {
                int i = grid.Rows.Add(c.Name, EstacionText(c), _data.Items.Count(x => x.CategoryId == c.Id));
                grid.Rows[i].Tag = c;
            }
            if (grid.Rows.Count > 0)
            {
                select = Math.Max(0, Math.Min(select, grid.Rows.Count - 1));
                grid.ClearSelection();
                grid.Rows[select].Selected = true;
                grid.CurrentCell = grid.Rows[select].Cells[0];
            }
            Grid_SelectionChanged(grid, EventArgs.Empty);
        }

        private int SelectedIndex => grid.CurrentRow?.Index ?? -1;

        private void Renumber()
        {
            for (int i = 0; i < _data.Categories.Count; i++) _data.Categories[i].Position = i;
        }

        private void Move(int delta)
        {
            int i = SelectedIndex, j = i + delta;
            if (i < 0 || j < 0 || j >= _data.Categories.Count) return;
            var c = _data.Categories[i];
            _data.Categories.RemoveAt(i);
            _data.Categories.Insert(j, c);
            Renumber();
            Render(j);
        }

        private void BtnSubir_Click(object sender, EventArgs e) => Move(-1);
        private void BtnBajar_Click(object sender, EventArgs e) => Move(1);

        private void BtnQuitar_Click(object sender, EventArgs e)
        {
            int i = SelectedIndex;
            if (i < 0) return;
            var c = _data.Categories[i];
            int platos = _data.Items.Count(x => x.CategoryId == c.Id);
            if (platos > 0)
            {
                MessageBox.Show("\"" + c.Name + "\" tiene " + platos + " plato(s). Muévelos a otra categoría o elimínalos primero.",
                    "Categorías", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (_data.Categories.Count == 1) return;
            _data.Categories.RemoveAt(i);
            Renumber();
            Render(i);
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            string name = txtNueva.Text.Trim();
            if (name.Length == 0) { txtNueva.Focus(); return; }
            if (_data.Categories.Any(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ya existe esa categoría.", "Categorías", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // Una categoría nueva va por defecto a la primera estación (Parrilla) para que sus platos lleguen al KDS;
            // se puede cambiar con el combo, que queda mostrando la nueva categoría.
            var primera = cmbEstacion.Items.OfType<EstacionItem>().FirstOrDefault(x => x.Id.HasValue);
            _data.Categories.Add(new Category
            {
                Name = name,
                Position = _data.Categories.Count,
                EstacionId = primera?.Id,
                EstacionNombre = primera?.Nombre
            });
            txtNueva.Clear();
            Render(_data.Categories.Count - 1);
            txtNueva.Focus();
        }
    }
}
