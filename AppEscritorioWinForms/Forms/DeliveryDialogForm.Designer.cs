namespace RestoOS.Forms
{
    partial class DeliveryDialogForm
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
            this.btnSave = new RestoOS.UI.RButton();
            this.btnCancel = new RestoOS.UI.RButton();
            this.swEnviarCocina = new RestoOS.UI.RSwitch();
            this.cmbEstado = new RestoOS.UI.RComboBox();
            this.lblEstado = new RestoOS.UI.RLabel();
            this.lblTotalValor = new RestoOS.UI.RLabel();
            this.lblTotal = new RestoOS.UI.RLabel();
            this.gridItems = new RestoOS.UI.RDataGridView();
            this.colPlato = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCant = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuitar = new System.Windows.Forms.DataGridViewButtonColumn();
            this.btnAddItem = new RestoOS.UI.RButton();
            this.txtCantidad = new RestoOS.UI.RTextBox();
            this.cmbProducto = new RestoOS.UI.RComboBox();
            this.lblPlatos = new RestoOS.UI.RLabel();
            this.txtDireccion = new RestoOS.UI.RTextBox();
            this.lblDireccion = new RestoOS.UI.RLabel();
            this.txtTelefono = new RestoOS.UI.RTextBox();
            this.lblTelefono = new RestoOS.UI.RLabel();
            this.txtCliente = new RestoOS.UI.RTextBox();
            this.lblCliente = new RestoOS.UI.RLabel();
            this.txtId = new RestoOS.UI.RTextBox();
            this.lblId = new RestoOS.UI.RLabel();
            this.cmbPlataforma = new RestoOS.UI.RComboBox();
            this.lblPlataforma = new RestoOS.UI.RLabel();
            this.lblTitle = new RestoOS.UI.RLabel();
            this.root.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridItems)).BeginInit();
            this.SuspendLayout();
            // 
            // root
            // 
            this.root.Controls.Add(this.btnSave);
            this.root.Controls.Add(this.btnCancel);
            this.root.Controls.Add(this.swEnviarCocina);
            this.root.Controls.Add(this.cmbEstado);
            this.root.Controls.Add(this.lblEstado);
            this.root.Controls.Add(this.lblTotalValor);
            this.root.Controls.Add(this.lblTotal);
            this.root.Controls.Add(this.gridItems);
            this.root.Controls.Add(this.btnAddItem);
            this.root.Controls.Add(this.txtCantidad);
            this.root.Controls.Add(this.cmbProducto);
            this.root.Controls.Add(this.lblPlatos);
            this.root.Controls.Add(this.txtDireccion);
            this.root.Controls.Add(this.lblDireccion);
            this.root.Controls.Add(this.txtTelefono);
            this.root.Controls.Add(this.lblTelefono);
            this.root.Controls.Add(this.txtCliente);
            this.root.Controls.Add(this.lblCliente);
            this.root.Controls.Add(this.txtId);
            this.root.Controls.Add(this.lblId);
            this.root.Controls.Add(this.cmbPlataforma);
            this.root.Controls.Add(this.lblPlataforma);
            this.root.Controls.Add(this.lblTitle);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Location = new System.Drawing.Point(0, 0);
            this.root.Name = "root";
            this.root.Size = new System.Drawing.Size(480, 712);
            this.root.Surface = RestoOS.UI.SurfaceLevel.Surface;
            this.root.TabIndex = 0;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(348, 652);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 40);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Guardar";
            this.btnSave.Variant = RestoOS.UI.ButtonVariant.Primary;
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(228, 652);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(110, 40);
            this.btnCancel.TabIndex = 14;
            this.btnCancel.Text = "Cancelar";
            this.btnCancel.Variant = RestoOS.UI.ButtonVariant.Secondary;
            // 
            // swEnviarCocina
            // 
            this.swEnviarCocina.Checked = true;
            this.swEnviarCocina.Location = new System.Drawing.Point(22, 608);
            this.swEnviarCocina.Name = "swEnviarCocina";
            this.swEnviarCocina.Size = new System.Drawing.Size(436, 28);
            this.swEnviarCocina.TabIndex = 12;
            this.swEnviarCocina.Text = "Enviar a cocina (KDS) al guardar";
            // 
            // cmbEstado
            // 
            this.cmbEstado.Items.AddRange(new object[] {
            "Nuevo",
            "En preparación",
            "Listo para rider",
            "Entregado"});
            this.cmbEstado.Location = new System.Drawing.Point(246, 560);
            this.cmbEstado.Name = "cmbEstado";
            this.cmbEstado.Size = new System.Drawing.Size(212, 32);
            this.cmbEstado.TabIndex = 11;
            // 
            // lblEstado
            // 
            this.lblEstado.Location = new System.Drawing.Point(246, 538);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(212, 20);
            this.lblEstado.TabIndex = 68;
            this.lblEstado.Text = "Estado";
            this.lblEstado.TextStyle = RestoOS.UI.TextStyle.Muted;
            // 
            // lblTotalValor
            // 
            this.lblTotalValor.Location = new System.Drawing.Point(22, 558);
            this.lblTotalValor.Name = "lblTotalValor";
            this.lblTotalValor.Size = new System.Drawing.Size(212, 34);
            this.lblTotalValor.TabIndex = 67;
            this.lblTotalValor.Text = "$ 0";
            this.lblTotalValor.TextStyle = RestoOS.UI.TextStyle.Heading;
            // 
            // lblTotal
            // 
            this.lblTotal.Location = new System.Drawing.Point(22, 538);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(212, 20);
            this.lblTotal.TabIndex = 66;
            this.lblTotal.Text = "Total (precio delivery)";
            this.lblTotal.TextStyle = RestoOS.UI.TextStyle.Muted;
            // 
            // gridItems
            // 
            this.gridItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPlato,
            this.colCant,
            this.colSubtotal,
            this.colQuitar});
            this.gridItems.Location = new System.Drawing.Point(22, 376);
            this.gridItems.Name = "gridItems";
            this.gridItems.Size = new System.Drawing.Size(436, 150);
            this.gridItems.TabIndex = 10;
            this.gridItems.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridItems_CellClick);
            // 
            // colPlato
            // 
            this.colPlato.FillWeight = 200F;
            this.colPlato.HeaderText = "Plato";
            this.colPlato.Name = "colPlato";
            // 
            // colCant
            // 
            this.colCant.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colCant.HeaderText = "Cant.";
            this.colCant.Name = "colCant";
            this.colCant.Width = 56;
            // 
            // colSubtotal
            // 
            this.colSubtotal.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.Width = 96;
            // 
            // colQuitar
            // 
            this.colQuitar.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.colQuitar.HeaderText = "";
            this.colQuitar.Name = "colQuitar";
            this.colQuitar.Text = "×";
            this.colQuitar.UseColumnTextForButtonValue = true;
            this.colQuitar.Width = 46;
            // 
            // btnAddItem
            // 
            this.btnAddItem.Location = new System.Drawing.Point(358, 326);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(100, 40);
            this.btnAddItem.TabIndex = 9;
            this.btnAddItem.Text = "+ Agregar";
            this.btnAddItem.Variant = RestoOS.UI.ButtonVariant.Secondary;
            this.btnAddItem.Click += new System.EventHandler(this.BtnAddItem_Click);
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(290, 326);
            this.txtCantidad.MaxLength = 3;
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.PlaceholderText = "1";
            this.txtCantidad.Size = new System.Drawing.Size(60, 40);
            this.txtCantidad.TabIndex = 8;
            this.txtCantidad.Text = "1";
            // 
            // cmbProducto
            // 
            this.cmbProducto.Location = new System.Drawing.Point(22, 330);
            this.cmbProducto.Name = "cmbProducto";
            this.cmbProducto.Size = new System.Drawing.Size(260, 32);
            this.cmbProducto.TabIndex = 7;
            // 
            // lblPlatos
            // 
            this.lblPlatos.Location = new System.Drawing.Point(22, 304);
            this.lblPlatos.Name = "lblPlatos";
            this.lblPlatos.Size = new System.Drawing.Size(436, 20);
            this.lblPlatos.TabIndex = 65;
            this.lblPlatos.Text = "Platos de la carta *";
            this.lblPlatos.TextStyle = RestoOS.UI.TextStyle.Muted;
            // 
            // txtDireccion
            // 
            this.txtDireccion.Location = new System.Drawing.Point(22, 250);
            this.txtDireccion.Name = "txtDireccion";
            this.txtDireccion.PlaceholderText = "Dirección de entrega";
            this.txtDireccion.Size = new System.Drawing.Size(436, 40);
            this.txtDireccion.TabIndex = 6;
            // 
            // lblDireccion
            // 
            this.lblDireccion.Location = new System.Drawing.Point(22, 228);
            this.lblDireccion.Name = "lblDireccion";
            this.lblDireccion.Size = new System.Drawing.Size(436, 20);
            this.lblDireccion.TabIndex = 64;
            this.lblDireccion.Text = "Dirección";
            this.lblDireccion.TextStyle = RestoOS.UI.TextStyle.Muted;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(246, 174);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.PlaceholderText = "300 000 0000";
            this.txtTelefono.Size = new System.Drawing.Size(212, 40);
            this.txtTelefono.TabIndex = 5;
            // 
            // lblTelefono
            // 
            this.lblTelefono.Location = new System.Drawing.Point(246, 152);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(212, 20);
            this.lblTelefono.TabIndex = 63;
            this.lblTelefono.Text = "Teléfono";
            this.lblTelefono.TextStyle = RestoOS.UI.TextStyle.Muted;
            // 
            // txtCliente
            // 
            this.txtCliente.Location = new System.Drawing.Point(22, 174);
            this.txtCliente.Name = "txtCliente";
            this.txtCliente.PlaceholderText = "Nombre del cliente";
            this.txtCliente.Size = new System.Drawing.Size(212, 40);
            this.txtCliente.TabIndex = 4;
            // 
            // lblCliente
            // 
            this.lblCliente.Location = new System.Drawing.Point(22, 152);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(212, 20);
            this.lblCliente.TabIndex = 62;
            this.lblCliente.Text = "Cliente *";
            this.lblCliente.TextStyle = RestoOS.UI.TextStyle.Muted;
            // 
            // txtId
            // 
            this.txtId.Location = new System.Drawing.Point(246, 98);
            this.txtId.Name = "txtId";
            this.txtId.PlaceholderText = "#R-0000";
            this.txtId.Size = new System.Drawing.Size(212, 40);
            this.txtId.TabIndex = 1;
            // 
            // lblId
            // 
            this.lblId.Location = new System.Drawing.Point(246, 76);
            this.lblId.Name = "lblId";
            this.lblId.Size = new System.Drawing.Size(212, 20);
            this.lblId.TabIndex = 61;
            this.lblId.Text = "Código en la plataforma *";
            this.lblId.TextStyle = RestoOS.UI.TextStyle.Muted;
            // 
            // cmbPlataforma
            // 
            this.cmbPlataforma.Items.AddRange(new object[] {
            "Rappi",
            "Uber Eats",
            "DiDi Food"});
            this.cmbPlataforma.Location = new System.Drawing.Point(22, 98);
            this.cmbPlataforma.Name = "cmbPlataforma";
            this.cmbPlataforma.Size = new System.Drawing.Size(212, 32);
            this.cmbPlataforma.TabIndex = 0;
            // 
            // lblPlataforma
            // 
            this.lblPlataforma.Location = new System.Drawing.Point(22, 76);
            this.lblPlataforma.Name = "lblPlataforma";
            this.lblPlataforma.Size = new System.Drawing.Size(212, 20);
            this.lblPlataforma.TabIndex = 60;
            this.lblPlataforma.Text = "Plataforma";
            this.lblPlataforma.TextStyle = RestoOS.UI.TextStyle.Muted;
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(22, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(436, 36);
            this.lblTitle.TabIndex = 50;
            this.lblTitle.Text = "Nuevo pedido";
            this.lblTitle.TextStyle = RestoOS.UI.TextStyle.Display;
            // 
            // DeliveryDialogForm
            // 
            this.AcceptButton = this.btnSave;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnCancel;
            this.ClientSize = new System.Drawing.Size(480, 712);
            this.Name = "DeliveryDialogForm";
            this.Text = "Nuevo pedido";
            this.Controls.Add(this.root);
            this.root.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridItems)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private RestoOS.UI.RPanel root;
        private RestoOS.UI.RButton btnSave;
        private RestoOS.UI.RButton btnCancel;
        private RestoOS.UI.RSwitch swEnviarCocina;
        private RestoOS.UI.RComboBox cmbEstado;
        private RestoOS.UI.RLabel lblEstado;
        private RestoOS.UI.RLabel lblTotalValor;
        private RestoOS.UI.RLabel lblTotal;
        private RestoOS.UI.RDataGridView gridItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlato;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCant;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.DataGridViewButtonColumn colQuitar;
        private RestoOS.UI.RButton btnAddItem;
        private RestoOS.UI.RTextBox txtCantidad;
        private RestoOS.UI.RComboBox cmbProducto;
        private RestoOS.UI.RLabel lblPlatos;
        private RestoOS.UI.RTextBox txtDireccion;
        private RestoOS.UI.RLabel lblDireccion;
        private RestoOS.UI.RTextBox txtTelefono;
        private RestoOS.UI.RLabel lblTelefono;
        private RestoOS.UI.RTextBox txtCliente;
        private RestoOS.UI.RLabel lblCliente;
        private RestoOS.UI.RTextBox txtId;
        private RestoOS.UI.RLabel lblId;
        private RestoOS.UI.RComboBox cmbPlataforma;
        private RestoOS.UI.RLabel lblPlataforma;
        private RestoOS.UI.RLabel lblTitle;
    }
}
