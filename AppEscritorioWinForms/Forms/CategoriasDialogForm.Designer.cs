namespace RestoOS.Forms
{
    partial class CategoriasDialogForm
    {
        /// <summary>Variable del diseñador requerida.</summary>
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador

        private void InitializeComponent()
        {
            this.root = new RestoOS.UI.RPanel();
            this.btnListo = new RestoOS.UI.RButton();
            this.btnAgregar = new RestoOS.UI.RButton();
            this.txtNueva = new RestoOS.UI.RTextBox();
            this.btnQuitar = new RestoOS.UI.RButton();
            this.btnBajar = new RestoOS.UI.RButton();
            this.btnSubir = new RestoOS.UI.RButton();
            this.grid = new RestoOS.UI.RDataGridView();
            this.colNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEstacion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPlatos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmbEstacion = new RestoOS.UI.RComboBox();
            this.lblEstacion = new RestoOS.UI.RLabel();
            this.lblSub = new RestoOS.UI.RLabel();
            this.lblTitle = new RestoOS.UI.RLabel();
            this.root.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            // 
            // root
            // 
            this.root.Controls.Add(this.btnListo);
            this.root.Controls.Add(this.btnAgregar);
            this.root.Controls.Add(this.txtNueva);
            this.root.Controls.Add(this.cmbEstacion);
            this.root.Controls.Add(this.lblEstacion);
            this.root.Controls.Add(this.btnQuitar);
            this.root.Controls.Add(this.btnBajar);
            this.root.Controls.Add(this.btnSubir);
            this.root.Controls.Add(this.grid);
            this.root.Controls.Add(this.lblSub);
            this.root.Controls.Add(this.lblTitle);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Location = new System.Drawing.Point(0, 0);
            this.root.Name = "root";
            this.root.Size = new System.Drawing.Size(540, 520);
            this.root.Surface = RestoOS.UI.SurfaceLevel.Surface;
            this.root.TabIndex = 0;
            // 
            // btnListo
            // 
            this.btnListo.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnListo.Location = new System.Drawing.Point(408, 460);
            this.btnListo.Name = "btnListo";
            this.btnListo.Size = new System.Drawing.Size(110, 40);
            this.btnListo.TabIndex = 7;
            this.btnListo.Text = "Listo";
            // 
            // btnAgregar
            // 
            this.btnAgregar.Location = new System.Drawing.Point(436, 400);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(82, 40);
            this.btnAgregar.TabIndex = 6;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.Variant = RestoOS.UI.ButtonVariant.Primary;
            this.btnAgregar.Click += new System.EventHandler(this.BtnAgregar_Click);
            // 
            // txtNueva
            // 
            this.txtNueva.Location = new System.Drawing.Point(22, 400);
            this.txtNueva.Name = "txtNueva";
            this.txtNueva.PlaceholderText = "Nueva categoría";
            this.txtNueva.Size = new System.Drawing.Size(406, 40);
            this.txtNueva.TabIndex = 5;
            // 
            // cmbEstacion
            // 
            this.cmbEstacion.Location = new System.Drawing.Point(22, 352);
            this.cmbEstacion.Name = "cmbEstacion";
            this.cmbEstacion.Size = new System.Drawing.Size(400, 32);
            this.cmbEstacion.TabIndex = 4;
            this.cmbEstacion.SelectedIndexChanged += new System.EventHandler(this.CmbEstacion_SelectedIndexChanged);
            // 
            // lblEstacion
            // 
            this.lblEstacion.Location = new System.Drawing.Point(22, 330);
            this.lblEstacion.Name = "lblEstacion";
            this.lblEstacion.Size = new System.Drawing.Size(400, 20);
            this.lblEstacion.TabIndex = 52;
            this.lblEstacion.Text = "Estación de cocina (KDS) de la categoría seleccionada";
            this.lblEstacion.TextStyle = RestoOS.UI.TextStyle.Muted;
            // 
            // btnQuitar
            // 
            this.btnQuitar.Compact = true;
            this.btnQuitar.Location = new System.Drawing.Point(436, 172);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.Size = new System.Drawing.Size(82, 36);
            this.btnQuitar.TabIndex = 3;
            this.btnQuitar.Text = "Eliminar";
            this.btnQuitar.Variant = RestoOS.UI.ButtonVariant.Danger;
            this.btnQuitar.Click += new System.EventHandler(this.BtnQuitar_Click);
            // 
            // btnBajar
            // 
            this.btnBajar.Compact = true;
            this.btnBajar.Location = new System.Drawing.Point(436, 130);
            this.btnBajar.Name = "btnBajar";
            this.btnBajar.Size = new System.Drawing.Size(82, 36);
            this.btnBajar.TabIndex = 2;
            this.btnBajar.Text = "▼  Bajar";
            this.btnBajar.Variant = RestoOS.UI.ButtonVariant.Secondary;
            this.btnBajar.Click += new System.EventHandler(this.BtnBajar_Click);
            // 
            // btnSubir
            // 
            this.btnSubir.Compact = true;
            this.btnSubir.Location = new System.Drawing.Point(436, 88);
            this.btnSubir.Name = "btnSubir";
            this.btnSubir.Size = new System.Drawing.Size(82, 36);
            this.btnSubir.TabIndex = 1;
            this.btnSubir.Text = "▲  Subir";
            this.btnSubir.Variant = RestoOS.UI.ButtonVariant.Secondary;
            this.btnSubir.Click += new System.EventHandler(this.BtnSubir_Click);
            // 
            // grid
            // 
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colNombre,
            this.colEstacion,
            this.colPlatos});
            this.grid.Location = new System.Drawing.Point(22, 88);
            this.grid.Name = "grid";
            this.grid.Size = new System.Drawing.Size(400, 232);
            this.grid.SelectionChanged += new System.EventHandler(this.Grid_SelectionChanged);
            this.grid.TabIndex = 0;
            // 
            // colNombre
            // 
            this.colNombre.FillWeight = 200F;
            this.colNombre.HeaderText = "Categoría";
            this.colNombre.Name = "colNombre";
            // 
            // colEstacion
            // 
            this.colEstacion.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colEstacion.HeaderText = "Estación";
            this.colEstacion.Name = "colEstacion";
            this.colEstacion.Width = 110;
            // 
            // colPlatos
            // 
            this.colPlatos.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colPlatos.HeaderText = "Platos";
            this.colPlatos.Name = "colPlatos";
            this.colPlatos.Width = 70;
            // 
            // lblSub
            // 
            this.lblSub.Location = new System.Drawing.Point(22, 58);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(496, 20);
            this.lblSub.TabIndex = 51;
            this.lblSub.Text = "Ordena, agrega o elimina las categorías y elige a qué estación de cocina van.";
            this.lblSub.TextStyle = RestoOS.UI.TextStyle.Muted;
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(22, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(496, 36);
            this.lblTitle.TabIndex = 50;
            this.lblTitle.Text = "Categorías";
            this.lblTitle.TextStyle = RestoOS.UI.TextStyle.Display;
            // 
            // CategoriasDialogForm
            // 
            this.AcceptButton = this.btnAgregar;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnListo;
            this.ClientSize = new System.Drawing.Size(540, 520);
            this.Name = "CategoriasDialogForm";
            this.Text = "Categorías";
            this.Controls.Add(this.root);
            this.root.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private RestoOS.UI.RPanel root;
        private RestoOS.UI.RButton btnListo;
        private RestoOS.UI.RButton btnAgregar;
        private RestoOS.UI.RTextBox txtNueva;
        private RestoOS.UI.RButton btnQuitar;
        private RestoOS.UI.RButton btnBajar;
        private RestoOS.UI.RButton btnSubir;
        private RestoOS.UI.RDataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstacion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlatos;
        private RestoOS.UI.RComboBox cmbEstacion;
        private RestoOS.UI.RLabel lblEstacion;
        private RestoOS.UI.RLabel lblSub;
        private RestoOS.UI.RLabel lblTitle;
    }
}
