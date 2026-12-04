namespace RestoOS.Forms
{
    partial class DeliveryForm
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            root = new RestoOS.UI.RPanel();
            layout = new TableLayoutPanel();
            header = new RestoOS.UI.RPanel();
            btnNew = new RestoOS.UI.RButton();
            btnRefresh = new RestoOS.UI.RButton();
            lblSync = new RestoOS.UI.RLabel();
            lblTitle = new RestoOS.UI.RLabel();
            filters = new RestoOS.UI.RPanel();
            cmbEstado = new RestoOS.UI.RComboBox();
            cmbPlataforma = new RestoOS.UI.RComboBox();
            txtSearch = new RestoOS.UI.RTextBox();
            gridCard = new RestoOS.UI.RPanel();
            grid = new RestoOS.UI.RDataGridView();
            colHora = new DataGridViewTextBoxColumn();
            colPlataforma = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            colCliente = new DataGridViewTextBoxColumn();
            colDetalle = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            colEditar = new DataGridViewButtonColumn();
            colDelete = new DataGridViewButtonColumn();
            colAvanzar = new DataGridViewButtonColumn();
            lblFootnote = new RestoOS.UI.RLabel();
            topBar = new RestoOS.Shell.ShellTopBar();
            sidebar = new RestoOS.Shell.ShellSidebar();
            refreshTimer = new System.Windows.Forms.Timer(components);
            root.SuspendLayout();
            layout.SuspendLayout();
            header.SuspendLayout();
            filters.SuspendLayout();
            gridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
            SuspendLayout();
            // 
            // root
            // 
            root.Controls.Add(layout);
            root.Dock = DockStyle.Fill;
            root.Location = new Point(272, 64);
            root.Name = "root";
            root.Padding = new Padding(24);
            root.Size = new Size(1098, 685);
            root.Surface = UI.SurfaceLevel.Surface;
            root.TabIndex = 0;
            // 
            // layout
            // 
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(header, 0, 0);
            layout.Controls.Add(filters, 0, 1);
            layout.Controls.Add(gridCard, 0, 2);
            layout.Controls.Add(lblFootnote, 0, 3);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(24, 24);
            layout.Name = "layout";
            layout.RowCount = 4;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            layout.Size = new Size(1050, 637);
            layout.TabIndex = 0;
            // 
            // header
            // 
            header.Controls.Add(btnNew);
            header.Controls.Add(btnRefresh);
            header.Controls.Add(lblSync);
            header.Controls.Add(lblTitle);
            header.Dock = DockStyle.Fill;
            header.Location = new Point(0, 0);
            header.Margin = new Padding(0);
            header.Name = "header";
            header.Size = new Size(1050, 60);
            header.Surface = UI.SurfaceLevel.Transparent;
            header.TabIndex = 0;
            // 
            // btnNew
            // 
            btnNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNew.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnNew.Location = new Point(914, 10);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(136, 38);
            btnNew.TabIndex = 4;
            btnNew.Text = "+ Nuevo pedido";
            btnNew.Click += BtnNew_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Font = new Font("Segoe UI", 9.75F);
            btnRefresh.Location = new Point(762, 10);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(140, 38);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "↻  Actualizar";
            btnRefresh.Variant = UI.ButtonVariant.Secondary;
            btnRefresh.Click += BtnRefresh_Click;
            // 
            // lblSync
            // 
            lblSync.Location = new Point(176, 12);
            lblSync.Name = "lblSync";
            lblSync.Size = new Size(200, 32);
            lblSync.TabIndex = 2;
            lblSync.Text = "En vivo";
            lblSync.TextAlign = ContentAlignment.MiddleLeft;
            lblSync.TextStyle = UI.TextStyle.Overline;
            // 
            // lblTitle
            // 
            lblTitle.Location = new Point(0, 4);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(170, 48);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Delivery";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.TextStyle = UI.TextStyle.Hero;
            // 
            // filters
            // 
            filters.Controls.Add(cmbEstado);
            filters.Controls.Add(cmbPlataforma);
            filters.Controls.Add(txtSearch);
            filters.Dock = DockStyle.Fill;
            filters.Location = new Point(0, 60);
            filters.Margin = new Padding(0);
            filters.Name = "filters";
            filters.Size = new Size(1050, 56);
            filters.Surface = UI.SurfaceLevel.Transparent;
            filters.TabIndex = 1;
            // 
            // cmbEstado
            // 
            cmbEstado.Items.AddRange(new object[] { "Todos", "Nuevo", "En preparación", "Listo para rider", "Entregado" });
            cmbEstado.Location = new Point(502, 12);
            cmbEstado.Name = "cmbEstado";
            cmbEstado.Size = new Size(190, 32);
            cmbEstado.TabIndex = 2;
            cmbEstado.SelectedIndexChanged += Filter_Changed;
            // 
            // cmbPlataforma
            // 
            cmbPlataforma.Items.AddRange(new object[] { "Todas", "Domicilio propio", "Rappi", "Uber Eats", "DiDi Food" });
            cmbPlataforma.Location = new Point(316, 12);
            cmbPlataforma.Name = "cmbPlataforma";
            cmbPlataforma.Size = new Size(170, 32);
            cmbPlataforma.TabIndex = 1;
            cmbPlataforma.SelectedIndexChanged += Filter_Changed;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(0, 8);
            txtSearch.Name = "txtSearch";
            txtSearch.Padding = new Padding(10, 8, 10, 8);
            txtSearch.PlaceholderText = "Buscar pedido, cliente...";
            txtSearch.Size = new Size(300, 40);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += Filter_Changed;
            // 
            // gridCard
            // 
            gridCard.Controls.Add(grid);
            gridCard.CornerRadius = 14;
            gridCard.Dock = DockStyle.Fill;
            gridCard.Location = new Point(0, 116);
            gridCard.Margin = new Padding(0);
            gridCard.Name = "gridCard";
            gridCard.Padding = new Padding(8);
            gridCard.Size = new Size(1050, 473);
            gridCard.Surface = UI.SurfaceLevel.Lowest;
            gridCard.TabIndex = 2;
            // 
            // grid
            // 
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.FromArgb(12, 15, 16);
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(12, 15, 16);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.25F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(225, 191, 181);
            dataGridViewCellStyle1.Padding = new Padding(6, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(12, 15, 16);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(225, 191, 181);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.Columns.AddRange(new DataGridViewColumn[] { colHora, colPlataforma, colId, colCliente, colDetalle, colTotal, colEstado, colEditar, colDelete, colAvanzar });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(12, 15, 16);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(225, 226, 228);
            dataGridViewCellStyle2.Padding = new Padding(6, 0, 6, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(40, 42, 44);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(225, 226, 228);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            grid.DefaultCellStyle = dataGridViewCellStyle2;
            grid.Dock = DockStyle.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.GridColor = Color.FromArgb(40, 42, 44);
            grid.Location = new Point(8, 8);
            grid.MultiSelect = false;
            grid.Name = "grid";
            grid.ReadOnly = true;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.Size = new Size(1034, 457);
            grid.TabIndex = 0;
            grid.CellClick += Grid_CellClick;
            // 
            // colHora
            // 
            colHora.FillWeight = 55F;
            colHora.HeaderText = "Hora";
            colHora.Name = "colHora";
            colHora.ReadOnly = true;
            // 
            // colPlataforma
            // 
            colPlataforma.FillWeight = 95F;
            colPlataforma.HeaderText = "Plataforma";
            colPlataforma.Name = "colPlataforma";
            colPlataforma.ReadOnly = true;
            // 
            // colId
            // 
            colId.FillWeight = 75F;
            colId.HeaderText = "ID";
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // colCliente
            // 
            colCliente.FillWeight = 110F;
            colCliente.HeaderText = "Cliente";
            colCliente.Name = "colCliente";
            colCliente.ReadOnly = true;
            // 
            // colDetalle
            // 
            colDetalle.FillWeight = 230F;
            colDetalle.HeaderText = "Detalle";
            colDetalle.Name = "colDetalle";
            colDetalle.ReadOnly = true;
            // 
            // colTotal
            // 
            colTotal.FillWeight = 80F;
            colTotal.HeaderText = "Total";
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            // 
            // colEstado
            // 
            colEstado.FillWeight = 115F;
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            // 
            // colEditar
            // 
            colEditar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colEditar.HeaderText = "";
            colEditar.Name = "colEditar";
            colEditar.ReadOnly = true;
            colEditar.Text = "Editar";
            colEditar.UseColumnTextForButtonValue = true;
            colEditar.Width = 76;
            // 
            // colDelete
            // 
            colDelete.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colDelete.HeaderText = "";
            colDelete.Name = "colDelete";
            colDelete.ReadOnly = true;
            colDelete.Text = "×";
            colDelete.UseColumnTextForButtonValue = true;
            colDelete.Width = 46;
            // 
            // colAvanzar
            // 
            colAvanzar.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colAvanzar.HeaderText = "";
            colAvanzar.Name = "colAvanzar";
            colAvanzar.ReadOnly = true;
            colAvanzar.Width = 124;
            // 
            // lblFootnote
            // 
            lblFootnote.Dock = DockStyle.Fill;
            lblFootnote.Location = new Point(0, 597);
            lblFootnote.Margin = new Padding(0, 8, 0, 0);
            lblFootnote.Name = "lblFootnote";
            lblFootnote.Size = new Size(1050, 40);
            lblFootnote.TabIndex = 3;
            lblFootnote.Text = "* Domicilios propios cobrados en el POS y pedidos de Rappi / Uber Eats / DiDi Food cargados a mano con platos de la carta (precio delivery). Se actualiza solo cada 10 s.";
            lblFootnote.TextAlign = ContentAlignment.MiddleLeft;
            lblFootnote.TextStyle = UI.TextStyle.Caption;
            // 
            // topBar
            // 
            topBar.Dock = DockStyle.Top;
            topBar.Location = new Point(272, 0);
            topBar.Name = "topBar";
            topBar.RoleText = "Administrador";
            topBar.RouteText = "Delivery";
            topBar.Size = new Size(1098, 64);
            topBar.TabIndex = 1;
            // 
            // sidebar
            // 
            sidebar.ActiveRoute = "delivery";
            sidebar.Dock = DockStyle.Left;
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Size = new Size(272, 749);
            sidebar.TabIndex = 2;
            sidebar.Load += sidebar_Load;
            // 
            // refreshTimer
            // 
            refreshTimer.Interval = 10000;
            refreshTimer.Tick += RefreshTimer_Tick;
            // 
            // DeliveryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 20, 21);
            ClientSize = new Size(1370, 749);
            Controls.Add(root);
            Controls.Add(topBar);
            Controls.Add(sidebar);
            MinimumSize = new Size(1100, 700);
            Name = "DeliveryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RestoOS - Modular Core";
            root.ResumeLayout(false);
            layout.ResumeLayout(false);
            header.ResumeLayout(false);
            filters.ResumeLayout(false);
            gridCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)grid).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private RestoOS.UI.RPanel root;
        private System.Windows.Forms.TableLayoutPanel layout;
        private RestoOS.UI.RPanel header;
        private RestoOS.UI.RButton btnNew;
        private RestoOS.UI.RButton btnRefresh;
        private RestoOS.UI.RLabel lblSync;
        private RestoOS.UI.RLabel lblTitle;
        private RestoOS.UI.RPanel filters;
        private RestoOS.UI.RComboBox cmbEstado;
        private RestoOS.UI.RComboBox cmbPlataforma;
        private RestoOS.UI.RTextBox txtSearch;
        private RestoOS.UI.RPanel gridCard;
        private RestoOS.UI.RDataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHora;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPlataforma;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEstado;
        private System.Windows.Forms.DataGridViewButtonColumn colEditar;
        private System.Windows.Forms.DataGridViewButtonColumn colDelete;
        private System.Windows.Forms.DataGridViewButtonColumn colAvanzar;
        private RestoOS.UI.RLabel lblFootnote;
        private RestoOS.Shell.ShellTopBar topBar;
        private RestoOS.Shell.ShellSidebar sidebar;
        private System.Windows.Forms.Timer refreshTimer;
    }
}
