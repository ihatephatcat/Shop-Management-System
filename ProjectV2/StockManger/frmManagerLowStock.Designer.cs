namespace ProjectV2
{
    partial class frmManagerLowStock
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManagerLowStock));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            lblManager = new Label();
            btnLogout = new Button();
            btnLowStock = new Button();
            btnAllProduct = new Button();
            btnDashboard = new Button();
            pnlHeader = new Panel();
            txtRestockQty = new TextBox();
            lblQuantity = new Label();
            btnRestock = new Button();
            lblHeaderTitle = new Label();
            picWarning = new PictureBox();
            pnlContent = new Panel();
            dgvLowStock = new DataGridView();
            colSku = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colCurrentStock = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picWarning).BeginInit();
            pnlContent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLowStock).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = SystemColors.ControlDarkDark;
            pnlSidebar.Controls.Add(lblManager);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnLowStock);
            pnlSidebar.Controls.Add(btnAllProduct);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(3, 4, 3, 4);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(223, 901);
            pnlSidebar.TabIndex = 3;
            // 
            // lblManager
            // 
            lblManager.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManager.Image = (Image)resources.GetObject("lblManager.Image");
            lblManager.ImageAlign = ContentAlignment.MiddleLeft;
            lblManager.Location = new Point(12, 41);
            lblManager.Name = "lblManager";
            lblManager.Size = new Size(195, 62);
            lblManager.TabIndex = 4;
            lblManager.Text = "Manager";
            lblManager.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = SystemColors.ControlDarkDark;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = Color.Black;
            btnLogout.Image = (Image)resources.GetObject("btnLogout.Image");
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(18, 814);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(189, 61);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnLowStock
            // 
            btnLowStock.BackColor = SystemColors.ControlDarkDark;
            btnLowStock.FlatAppearance.BorderSize = 0;
            btnLowStock.FlatStyle = FlatStyle.Flat;
            btnLowStock.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLowStock.ForeColor = Color.Black;
            btnLowStock.Image = (Image)resources.GetObject("btnLowStock.Image");
            btnLowStock.ImageAlign = ContentAlignment.MiddleLeft;
            btnLowStock.Location = new Point(1, 281);
            btnLowStock.Margin = new Padding(3, 4, 3, 4);
            btnLowStock.Name = "btnLowStock";
            btnLowStock.Padding = new Padding(10, 0, 0, 0);
            btnLowStock.Size = new Size(223, 61);
            btnLowStock.TabIndex = 2;
            btnLowStock.Text = "Low Stock";
            btnLowStock.TextAlign = ContentAlignment.MiddleLeft;
            btnLowStock.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLowStock.UseVisualStyleBackColor = false;
            // 
            // btnAllProduct
            // 
            btnAllProduct.BackColor = SystemColors.ControlDarkDark;
            btnAllProduct.FlatAppearance.BorderSize = 0;
            btnAllProduct.FlatStyle = FlatStyle.Flat;
            btnAllProduct.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAllProduct.ForeColor = Color.Black;
            btnAllProduct.Image = (Image)resources.GetObject("btnAllProduct.Image");
            btnAllProduct.ImageAlign = ContentAlignment.MiddleLeft;
            btnAllProduct.Location = new Point(1, 212);
            btnAllProduct.Margin = new Padding(3, 4, 3, 4);
            btnAllProduct.Name = "btnAllProduct";
            btnAllProduct.Padding = new Padding(10, 0, 0, 0);
            btnAllProduct.Size = new Size(223, 61);
            btnAllProduct.TabIndex = 1;
            btnAllProduct.Text = "All Product";
            btnAllProduct.TextAlign = ContentAlignment.MiddleLeft;
            btnAllProduct.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAllProduct.UseVisualStyleBackColor = false;
            btnAllProduct.Click += btnAllProduct_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.Transparent;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.Black;
            btnDashboard.Image = (Image)resources.GetObject("btnDashboard.Image");
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(1, 144);
            btnDashboard.Margin = new Padding(3, 4, 3, 4);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(10, 0, 0, 0);
            btnDashboard.Size = new Size(222, 61);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.MistyRose;
            pnlHeader.Controls.Add(txtRestockQty);
            pnlHeader.Controls.Add(lblQuantity);
            pnlHeader.Controls.Add(btnRestock);
            pnlHeader.Controls.Add(lblHeaderTitle);
            pnlHeader.Controls.Add(picWarning);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(223, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1125, 125);
            pnlHeader.TabIndex = 4;
            // 
            // txtRestockQty
            // 
            txtRestockQty.Font = new Font("Segoe UI", 10F);
            txtRestockQty.Location = new Point(720, 47);
            txtRestockQty.Margin = new Padding(3, 4, 3, 4);
            txtRestockQty.Name = "txtRestockQty";
            txtRestockQty.Size = new Size(161, 30);
            txtRestockQty.TabIndex = 11;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 10F);
            lblQuantity.Location = new Point(620, 53);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 23);
            lblQuantity.TabIndex = 10;
            lblQuantity.Text = "Quantity:";
            // 
            // btnRestock
            // 
            btnRestock.BackColor = Color.SeaGreen;
            btnRestock.FlatAppearance.BorderSize = 0;
            btnRestock.FlatStyle = FlatStyle.Flat;
            btnRestock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRestock.ForeColor = Color.White;
            btnRestock.Location = new Point(958, 38);
            btnRestock.Margin = new Padding(3, 4, 3, 4);
            btnRestock.Name = "btnRestock";
            btnRestock.Size = new Size(134, 49);
            btnRestock.TabIndex = 5;
            btnRestock.Text = "Restock";
            btnRestock.UseVisualStyleBackColor = false;
            btnRestock.Click += btnRestock_Click;
            // 
            // lblHeaderTitle
            // 
            lblHeaderTitle.AutoSize = true;
            lblHeaderTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeaderTitle.ForeColor = Color.DarkRed;
            lblHeaderTitle.Location = new Point(100, 38);
            lblHeaderTitle.Name = "lblHeaderTitle";
            lblHeaderTitle.Size = new Size(475, 41);
            lblHeaderTitle.TabIndex = 1;
            lblHeaderTitle.Text = "Critical Stock Alerts: X items low";
            // 
            // picWarning
            // 
            picWarning.Image = (Image)resources.GetObject("picWarning.Image");
            picWarning.Location = new Point(30, 31);
            picWarning.Margin = new Padding(3, 4, 3, 4);
            picWarning.Name = "picWarning";
            picWarning.Size = new Size(50, 62);
            picWarning.SizeMode = PictureBoxSizeMode.Zoom;
            picWarning.TabIndex = 0;
            picWarning.TabStop = false;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(dgvLowStock);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(223, 125);
            pnlContent.Margin = new Padding(3, 4, 3, 4);
            pnlContent.Name = "pnlContent";
            pnlContent.Padding = new Padding(20, 25, 20, 25);
            pnlContent.Size = new Size(1125, 776);
            pnlContent.TabIndex = 5;
            // 
            // dgvLowStock
            // 
            dgvLowStock.AllowUserToAddRows = false;
            dgvLowStock.AllowUserToDeleteRows = false;
            dgvLowStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLowStock.BackgroundColor = Color.White;
            dgvLowStock.ColumnHeadersHeight = 40;
            dgvLowStock.Columns.AddRange(new DataGridViewColumn[] { colSku, colName, colCurrentStock, colStatus });
            dgvLowStock.Location = new Point(20, 25);
            dgvLowStock.Margin = new Padding(3, 4, 3, 4);
            dgvLowStock.Name = "dgvLowStock";
            dgvLowStock.ReadOnly = true;
            dgvLowStock.RowHeadersVisible = false;
            dgvLowStock.RowHeadersWidth = 51;
            dgvLowStock.RowTemplate.Height = 40;
            dgvLowStock.Size = new Size(1103, 624);
            dgvLowStock.TabIndex = 0;
            dgvLowStock.CellClick += dgvLowStock_CellClick;
            // 
            // colSku
            // 
            colSku.DataPropertyName = "ProductID";
            colSku.HeaderText = "SKU";
            colSku.MinimumWidth = 6;
            colSku.Name = "colSku";
            colSku.ReadOnly = true;
            // 
            // colName
            // 
            colName.DataPropertyName = "ProductName";
            colName.HeaderText = "Product Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colCurrentStock
            // 
            colCurrentStock.DataPropertyName = "StockQuantity";
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.Red;
            colCurrentStock.DefaultCellStyle = dataGridViewCellStyle1;
            colCurrentStock.HeaderText = "Current Stock";
            colCurrentStock.MinimumWidth = 6;
            colCurrentStock.Name = "colCurrentStock";
            colCurrentStock.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "StatusText";
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // frmManagerLowStock
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 901);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "frmManagerLowStock";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Low Stock Alerts";
            pnlSidebar.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picWarning).EndInit();
            pnlContent.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLowStock).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblManager;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Button btnLowStock;
        private System.Windows.Forms.Button btnAllProduct;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblHeaderTitle;
        private System.Windows.Forms.PictureBox picWarning;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.DataGridView dgvLowStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSku;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurrentStock;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private Button btnAddNew;
        private TextBox txtStock;
        private Label lblQuantity;
        private TextBox txtRestockQty;
        private Button btnRestock;
    }
}