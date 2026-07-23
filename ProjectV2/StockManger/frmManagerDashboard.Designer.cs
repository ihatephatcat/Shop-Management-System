namespace ProjectV2
{
    partial class frmManagerDashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManagerDashboard));
            pnlSidebar = new Panel();
            lblManager = new Label();
            btnLogout = new Button();
            btnLowStock = new Button();
            btnAllProduct = new Button();
            btnDashboard = new Button();
            pnlHeader = new Panel();
            pnlLowStock = new Panel();
            picAlertSign = new PictureBox();
            lblLowStockCount = new Label();
            lblLowStock = new Label();
            pnlInventoryValue = new Panel();
            picDollarSack = new PictureBox();
            lblInventoryValueCount = new Label();
            lblInventoryValue = new Label();
            pnlTotalProduct = new Panel();
            picProducts = new PictureBox();
            lblProductCount = new Label();
            lblTotalProducts = new Label();
            pnlBody = new Panel();
            lblRecentActivity = new Label();
            dgvRecentAcitivity = new DataGridView();
            colSku = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colDate = new DataGridViewTextBoxColumn();
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAlertSign).BeginInit();
            pnlInventoryValue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picDollarSack).BeginInit();
            pnlTotalProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picProducts).BeginInit();
            pnlBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentAcitivity).BeginInit();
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
            pnlSidebar.TabIndex = 0;
            // 
            // lblManager
            // 
            lblManager.Font = new Font("Segoe UI Semibold", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblManager.Image = (Image)resources.GetObject("lblManager.Image");
            lblManager.ImageAlign = ContentAlignment.MiddleLeft;
            lblManager.Location = new Point(3, 26);
            lblManager.Name = "lblManager";
            lblManager.Size = new Size(217, 100);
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
            btnLogout.Location = new Point(18, 825);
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
            btnLowStock.Click += btnLowStock_Click;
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
            btnDashboard.Size = new Size(223, 61);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnDashboard.UseVisualStyleBackColor = false;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.LightGray;
            pnlHeader.Controls.Add(pnlLowStock);
            pnlHeader.Controls.Add(pnlInventoryValue);
            pnlHeader.Controls.Add(pnlTotalProduct);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(223, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1125, 226);
            pnlHeader.TabIndex = 1;
            // 
            // pnlLowStock
            // 
            pnlLowStock.BackColor = Color.Silver;
            pnlLowStock.Controls.Add(picAlertSign);
            pnlLowStock.Controls.Add(lblLowStockCount);
            pnlLowStock.Controls.Add(lblLowStock);
            pnlLowStock.Location = new Point(829, 32);
            pnlLowStock.Margin = new Padding(3, 4, 3, 4);
            pnlLowStock.Name = "pnlLowStock";
            pnlLowStock.Size = new Size(218, 151);
            pnlLowStock.TabIndex = 1;
            // 
            // picAlertSign
            // 
            picAlertSign.BackColor = Color.Silver;
            picAlertSign.Image = (Image)resources.GetObject("picAlertSign.Image");
            picAlertSign.InitialImage = null;
            picAlertSign.Location = new Point(54, 66);
            picAlertSign.Margin = new Padding(3, 4, 3, 4);
            picAlertSign.Name = "picAlertSign";
            picAlertSign.Size = new Size(55, 60);
            picAlertSign.SizeMode = PictureBoxSizeMode.Zoom;
            picAlertSign.TabIndex = 8;
            picAlertSign.TabStop = false;
            // 
            // lblLowStockCount
            // 
            lblLowStockCount.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLowStockCount.ForeColor = Color.Crimson;
            lblLowStockCount.Location = new Point(115, 62);
            lblLowStockCount.Name = "lblLowStockCount";
            lblLowStockCount.Size = new Size(73, 72);
            lblLowStockCount.TabIndex = 6;
            lblLowStockCount.Text = "20";
            // 
            // lblLowStock
            // 
            lblLowStock.BackColor = Color.Silver;
            lblLowStock.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLowStock.ForeColor = Color.Crimson;
            lblLowStock.Location = new Point(89, 24);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(126, 39);
            lblLowStock.TabIndex = 2;
            lblLowStock.Text = "Low Stock";
            // 
            // pnlInventoryValue
            // 
            pnlInventoryValue.BackColor = Color.Silver;
            pnlInventoryValue.Controls.Add(picDollarSack);
            pnlInventoryValue.Controls.Add(lblInventoryValueCount);
            pnlInventoryValue.Controls.Add(lblInventoryValue);
            pnlInventoryValue.Location = new Point(492, 32);
            pnlInventoryValue.Margin = new Padding(3, 4, 3, 4);
            pnlInventoryValue.Name = "pnlInventoryValue";
            pnlInventoryValue.Size = new Size(236, 151);
            pnlInventoryValue.TabIndex = 1;
            // 
            // picDollarSack
            // 
            picDollarSack.Image = (Image)resources.GetObject("picDollarSack.Image");
            picDollarSack.InitialImage = null;
            picDollarSack.Location = new Point(2, 62);
            picDollarSack.Margin = new Padding(3, 4, 3, 4);
            picDollarSack.Name = "picDollarSack";
            picDollarSack.Size = new Size(55, 60);
            picDollarSack.SizeMode = PictureBoxSizeMode.Zoom;
            picDollarSack.TabIndex = 7;
            picDollarSack.TabStop = false;
            // 
            // lblInventoryValueCount
            // 
            lblInventoryValueCount.BackColor = Color.Silver;
            lblInventoryValueCount.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInventoryValueCount.Location = new Point(60, 62);
            lblInventoryValueCount.Name = "lblInventoryValueCount";
            lblInventoryValueCount.Size = new Size(176, 72);
            lblInventoryValueCount.TabIndex = 6;
            lblInventoryValueCount.Text = "50000$";
            // 
            // lblInventoryValue
            // 
            lblInventoryValue.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInventoryValue.Location = new Point(52, 24);
            lblInventoryValue.Name = "lblInventoryValue";
            lblInventoryValue.Size = new Size(151, 39);
            lblInventoryValue.TabIndex = 1;
            lblInventoryValue.Text = "Inventory Value";
            // 
            // pnlTotalProduct
            // 
            pnlTotalProduct.BackColor = Color.Silver;
            pnlTotalProduct.Controls.Add(picProducts);
            pnlTotalProduct.Controls.Add(lblProductCount);
            pnlTotalProduct.Controls.Add(lblTotalProducts);
            pnlTotalProduct.Location = new Point(165, 32);
            pnlTotalProduct.Margin = new Padding(3, 4, 3, 4);
            pnlTotalProduct.Name = "pnlTotalProduct";
            pnlTotalProduct.Size = new Size(218, 151);
            pnlTotalProduct.TabIndex = 0;
            // 
            // picProducts
            // 
            picProducts.Image = (Image)resources.GetObject("picProducts.Image");
            picProducts.InitialImage = null;
            picProducts.Location = new Point(19, 62);
            picProducts.Margin = new Padding(3, 4, 3, 4);
            picProducts.Name = "picProducts";
            picProducts.Size = new Size(55, 60);
            picProducts.SizeMode = PictureBoxSizeMode.Zoom;
            picProducts.TabIndex = 6;
            picProducts.TabStop = false;
            // 
            // lblProductCount
            // 
            lblProductCount.Font = new Font("Segoe UI Semibold", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblProductCount.Location = new Point(80, 62);
            lblProductCount.Name = "lblProductCount";
            lblProductCount.Size = new Size(109, 72);
            lblProductCount.TabIndex = 5;
            lblProductCount.Text = "1250";
            // 
            // lblTotalProducts
            // 
            lblTotalProducts.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalProducts.Location = new Point(65, 24);
            lblTotalProducts.Name = "lblTotalProducts";
            lblTotalProducts.Size = new Size(140, 39);
            lblTotalProducts.TabIndex = 0;
            lblTotalProducts.Text = "Total Products";
            // 
            // pnlBody
            // 
            pnlBody.Controls.Add(lblRecentActivity);
            pnlBody.Controls.Add(dgvRecentAcitivity);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(223, 226);
            pnlBody.Margin = new Padding(3, 4, 3, 4);
            pnlBody.Name = "pnlBody";
            pnlBody.Size = new Size(1125, 675);
            pnlBody.TabIndex = 2;
            // 
            // lblRecentActivity
            // 
            lblRecentActivity.Font = new Font("Segoe UI Semibold", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentActivity.Location = new Point(24, 39);
            lblRecentActivity.Name = "lblRecentActivity";
            lblRecentActivity.Size = new Size(178, 50);
            lblRecentActivity.TabIndex = 1;
            lblRecentActivity.Text = "Recent Activity";
            // 
            // dgvRecentAcitivity
            // 
            dgvRecentAcitivity.AllowUserToAddRows = false;
            dgvRecentAcitivity.AllowUserToDeleteRows = false;
            dgvRecentAcitivity.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentAcitivity.BackgroundColor = Color.White;
            dgvRecentAcitivity.ColumnHeadersHeight = 48;
            dgvRecentAcitivity.Columns.AddRange(new DataGridViewColumn[] { colSku, colProductName, colType, colQuantity, colDate });
            dgvRecentAcitivity.Location = new Point(30, 106);
            dgvRecentAcitivity.Margin = new Padding(3, 4, 3, 4);
            dgvRecentAcitivity.Name = "dgvRecentAcitivity";
            dgvRecentAcitivity.ReadOnly = true;
            dgvRecentAcitivity.RowHeadersVisible = false;
            dgvRecentAcitivity.RowHeadersWidth = 400;
            dgvRecentAcitivity.RowTemplate.Height = 24;
            dgvRecentAcitivity.Size = new Size(1092, 565);
            dgvRecentAcitivity.TabIndex = 0;
            // 
            // colSku
            // 
            colSku.DataPropertyName = "ProductID";
            colSku.HeaderText = "SKU";
            colSku.MinimumWidth = 6;
            colSku.Name = "colSku";
            colSku.ReadOnly = true;
            // 
            // colProductName
            // 
            colProductName.DataPropertyName = "ProductName";
            colProductName.HeaderText = "Product Name";
            colProductName.MinimumWidth = 6;
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            // 
            // colType
            // 
            colType.DataPropertyName = "ActivityType";
            colType.HeaderText = "Type";
            colType.MinimumWidth = 6;
            colType.Name = "colType";
            colType.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.DataPropertyName = "Quantity";
            colQuantity.HeaderText = "Quantity";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colDate
            // 
            colDate.DataPropertyName = "ActivityDate";
            colDate.HeaderText = "Date";
            colDate.MinimumWidth = 6;
            colDate.Name = "colDate";
            colDate.ReadOnly = true;
            // 
            // frmManagerDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 901);
            Controls.Add(pnlBody);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmManagerDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Dashboard";
            pnlSidebar.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlLowStock.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picAlertSign).EndInit();
            pnlInventoryValue.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picDollarSack).EndInit();
            pnlTotalProduct.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picProducts).EndInit();
            pnlBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecentAcitivity).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnLowStock;
        private System.Windows.Forms.Button btnAllProduct;
        private System.Windows.Forms.Panel pnlLowStock;
        private System.Windows.Forms.Panel pnlInventoryValue;
        private System.Windows.Forms.Panel pnlTotalProduct;
        private System.Windows.Forms.Panel pnlBody;
        private System.Windows.Forms.DataGridView dgvRecentAcitivity;
        private System.Windows.Forms.Label lblRecentActivity;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblTotalProducts;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Label lblInventoryValue;
        private System.Windows.Forms.Label lblManager;
        private System.Windows.Forms.Label lblLowStockCount;
        private System.Windows.Forms.Label lblInventoryValueCount;
        private System.Windows.Forms.Label lblProductCount;
        private System.Windows.Forms.PictureBox picProducts;
        private System.Windows.Forms.PictureBox picAlertSign;
        private System.Windows.Forms.PictureBox picDollarSack;
        private DataGridViewTextBoxColumn colSku;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colDate;
    }
}