namespace ProjectV2
{
    partial class frmManagerProduct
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManagerProduct));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            pnlSidebar = new Panel();
            lblManager = new Label();
            btnLogout = new Button();
            btnLowStock = new Button();
            btnAllProduct = new Button();
            btnDashboard = new Button();
            pnlHeader = new Panel();
            btnAddNew = new Button();
            cmbFilterCategory = new ComboBox();
            lblFilter = new Label();
            txtSearch = new TextBox();
            lblSearch = new Label();
            pnlDetail = new Panel();
            grpProductDetails = new GroupBox();
            btnDelete = new Button();
            btnClear = new Button();
            btnSave = new Button();
            txtStock = new TextBox();
            lblQuantity = new Label();
            txtPrice = new TextBox();
            lblPrice = new Label();
            cmbCategory = new ComboBox();
            lblCategory = new Label();
            txtName = new TextBox();
            lblName = new Label();
            txtID = new TextBox();
            lblSku = new Label();
            pnlGrid = new Panel();
            dgvProducts = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colProductName = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colPrice = new DataGridViewTextBoxColumn();
            colStock = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlSidebar.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlDetail.SuspendLayout();
            grpProductDetails.SuspendLayout();
            pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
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
            pnlSidebar.TabIndex = 1;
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
            btnAllProduct.BackColor = Color.LightGray;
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
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.WhiteSmoke;
            pnlHeader.Controls.Add(btnAddNew);
            pnlHeader.Controls.Add(cmbFilterCategory);
            pnlHeader.Controls.Add(lblFilter);
            pnlHeader.Controls.Add(txtSearch);
            pnlHeader.Controls.Add(lblSearch);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(223, 0);
            pnlHeader.Margin = new Padding(3, 4, 3, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1125, 100);
            pnlHeader.TabIndex = 2;
            // 
            // btnAddNew
            // 
            btnAddNew.BackColor = Color.SeaGreen;
            btnAddNew.FlatAppearance.BorderSize = 0;
            btnAddNew.FlatStyle = FlatStyle.Flat;
            btnAddNew.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddNew.ForeColor = Color.White;
            btnAddNew.Location = new Point(961, 29);
            btnAddNew.Margin = new Padding(3, 4, 3, 4);
            btnAddNew.Name = "btnAddNew";
            btnAddNew.Size = new Size(134, 49);
            btnAddNew.TabIndex = 4;
            btnAddNew.Text = "+ Add New";
            btnAddNew.UseVisualStyleBackColor = false;
            btnAddNew.Click += btnAddNew_Click;
            // 
            // cmbFilterCategory
            // 
            cmbFilterCategory.Font = new Font("Segoe UI", 10F);
            cmbFilterCategory.FormattingEnabled = true;
            cmbFilterCategory.Items.AddRange(new object[] { "Pant", "Shirt", "Hoodie" });
            cmbFilterCategory.Location = new Point(544, 35);
            cmbFilterCategory.Margin = new Padding(3, 4, 3, 4);
            cmbFilterCategory.Name = "cmbFilterCategory";
            cmbFilterCategory.Size = new Size(176, 31);
            cmbFilterCategory.TabIndex = 3;
            cmbFilterCategory.SelectedIndexChanged += cmbFilterCategory_SelectedIndexChanged;
            // 
            // lblFilter
            // 
            lblFilter.AutoSize = true;
            lblFilter.Font = new Font("Segoe UI", 10F);
            lblFilter.Location = new Point(463, 39);
            lblFilter.Name = "lblFilter";
            lblFilter.Size = new Size(83, 23);
            lblFilter.TabIndex = 2;
            lblFilter.Text = "Category:";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.Location = new Point(100, 35);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(288, 30);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 10F);
            lblSearch.Location = new Point(28, 39);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(65, 23);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";
            // 
            // pnlDetail
            // 
            pnlDetail.BackColor = Color.WhiteSmoke;
            pnlDetail.Controls.Add(grpProductDetails);
            pnlDetail.Dock = DockStyle.Bottom;
            pnlDetail.Location = new Point(223, 626);
            pnlDetail.Margin = new Padding(3, 4, 3, 4);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(10, 12, 10, 12);
            pnlDetail.Size = new Size(1125, 275);
            pnlDetail.TabIndex = 3;
            // 
            // grpProductDetails
            // 
            grpProductDetails.BackColor = Color.White;
            grpProductDetails.Controls.Add(btnDelete);
            grpProductDetails.Controls.Add(btnClear);
            grpProductDetails.Controls.Add(btnSave);
            grpProductDetails.Controls.Add(txtStock);
            grpProductDetails.Controls.Add(lblQuantity);
            grpProductDetails.Controls.Add(txtPrice);
            grpProductDetails.Controls.Add(lblPrice);
            grpProductDetails.Controls.Add(cmbCategory);
            grpProductDetails.Controls.Add(lblCategory);
            grpProductDetails.Controls.Add(txtName);
            grpProductDetails.Controls.Add(lblName);
            grpProductDetails.Controls.Add(txtID);
            grpProductDetails.Controls.Add(lblSku);
            grpProductDetails.Dock = DockStyle.Fill;
            grpProductDetails.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            grpProductDetails.Location = new Point(10, 12);
            grpProductDetails.Margin = new Padding(3, 4, 3, 4);
            grpProductDetails.Name = "grpProductDetails";
            grpProductDetails.Padding = new Padding(3, 4, 3, 4);
            grpProductDetails.Size = new Size(1105, 251);
            grpProductDetails.TabIndex = 0;
            grpProductDetails.TabStop = false;
            grpProductDetails.Text = "Manage Product Details";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(483, 176);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(134, 49);
            btnDelete.TabIndex = 15;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gray;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(314, 175);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(120, 50);
            btnClear.TabIndex = 14;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.SeaGreen;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(666, 175);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 50);
            btnSave.TabIndex = 12;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtStock
            // 
            txtStock.Font = new Font("Segoe UI", 10F);
            txtStock.Location = new Point(836, 112);
            txtStock.Margin = new Padding(3, 4, 3, 4);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(161, 30);
            txtStock.TabIndex = 9;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 10F);
            lblQuantity.Location = new Point(736, 118);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(80, 23);
            lblQuantity.TabIndex = 8;
            lblQuantity.Text = "Quantity:";
            // 
            // txtPrice
            // 
            txtPrice.Font = new Font("Segoe UI", 10F);
            txtPrice.Location = new Point(125, 115);
            txtPrice.Margin = new Padding(3, 4, 3, 4);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(161, 30);
            txtPrice.TabIndex = 7;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 10F);
            lblPrice.Location = new Point(54, 125);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(51, 23);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "Price:";
            // 
            // cmbCategory
            // 
            cmbCategory.Font = new Font("Segoe UI", 10F);
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Items.AddRange(new object[] { "Pant", "Shirt", "Hoodie" });
            cmbCategory.Location = new Point(423, 115);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(262, 31);
            cmbCategory.TabIndex = 5;
            // 
            // lblCategory
            // 
            lblCategory.AutoSize = true;
            lblCategory.Font = new Font("Segoe UI", 10F);
            lblCategory.Location = new Point(321, 119);
            lblCategory.Name = "lblCategory";
            lblCategory.Size = new Size(83, 23);
            lblCategory.TabIndex = 4;
            lblCategory.Text = "Category:";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(423, 50);
            txtName.Margin = new Padding(3, 4, 3, 4);
            txtName.Name = "txtName";
            txtName.Size = new Size(574, 30);
            txtName.TabIndex = 3;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F);
            lblName.Location = new Point(344, 54);
            lblName.Name = "lblName";
            lblName.Size = new Size(60, 23);
            lblName.TabIndex = 2;
            lblName.Text = "Name:";
            // 
            // txtID
            // 
            txtID.Font = new Font("Segoe UI", 10F);
            txtID.Location = new Point(125, 50);
            txtID.Margin = new Padding(3, 4, 3, 4);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(161, 30);
            txtID.TabIndex = 1;
            // 
            // lblSku
            // 
            lblSku.AutoSize = true;
            lblSku.Font = new Font("Segoe UI", 10F);
            lblSku.Location = new Point(33, 54);
            lblSku.Name = "lblSku";
            lblSku.Size = new Size(41, 23);
            lblSku.TabIndex = 0;
            lblSku.Text = "SKU";
            // 
            // pnlGrid
            // 
            pnlGrid.Controls.Add(dgvProducts);
            pnlGrid.Dock = DockStyle.Fill;
            pnlGrid.Location = new Point(223, 100);
            pnlGrid.Margin = new Padding(3, 4, 3, 4);
            pnlGrid.Name = "pnlGrid";
            pnlGrid.Padding = new Padding(20, 25, 20, 25);
            pnlGrid.Size = new Size(1125, 526);
            pnlGrid.TabIndex = 4;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.WhiteSmoke;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProducts.ColumnHeadersHeight = 40;
            dgvProducts.Columns.AddRange(new DataGridViewColumn[] { colID, colProductName, colCategory, colPrice, colStock, colStatus });
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.Location = new Point(20, 25);
            dgvProducts.Margin = new Padding(3, 4, 3, 4);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowHeadersWidth = 51;
            dgvProducts.RowTemplate.Height = 35;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(1085, 476);
            dgvProducts.TabIndex = 0;
            dgvProducts.CellContentClick += dgvProducts_CellContentClick;
            // 
            // colID
            // 
            colID.DataPropertyName = "ProductID";
            colID.HeaderText = "SKU";
            colID.MinimumWidth = 6;
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // colProductName
            // 
            colProductName.DataPropertyName = "ProductName";
            colProductName.HeaderText = "Product Name";
            colProductName.MinimumWidth = 6;
            colProductName.Name = "colProductName";
            colProductName.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.DataPropertyName = "Category";
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colPrice
            // 
            colPrice.DataPropertyName = "Price";
            colPrice.HeaderText = "Price";
            colPrice.MinimumWidth = 6;
            colPrice.Name = "colPrice";
            colPrice.ReadOnly = true;
            // 
            // colStock
            // 
            colStock.DataPropertyName = "StockQuantity";
            colStock.HeaderText = "Stock";
            colStock.MinimumWidth = 6;
            colStock.Name = "colStock";
            colStock.ReadOnly = true;
            // 
            // colStatus
            // 
            colStatus.DataPropertyName = "isActive";
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            // 
            // frmManagerProduct
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 901);
            Controls.Add(pnlGrid);
            Controls.Add(pnlDetail);
            Controls.Add(pnlHeader);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "frmManagerProduct";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Manage Products";
            pnlSidebar.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlDetail.ResumeLayout(false);
            grpProductDetails.ResumeLayout(false);
            grpProductDetails.PerformLayout();
            pnlGrid.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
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
        private System.Windows.Forms.Button btnAddNew;
        private System.Windows.Forms.ComboBox cmbFilterCategory;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Panel pnlDetail;
        private System.Windows.Forms.GroupBox grpProductDetails;
        private System.Windows.Forms.Label lblSku;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.TextBox txtStock;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridViewTextBoxColumn ProductName;
        private Button button1;
        private Button btnDelete;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colProductName;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colPrice;
        private DataGridViewTextBoxColumn colStock;
        private DataGridViewTextBoxColumn colStatus;
    }
}