namespace ProjectV2
{
    partial class frmStaffDashboard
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStaffDashboard));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            tlpLeft = new TableLayoutPanel();
            pnlMainMenu = new Panel();
            btnCustomer = new Button();
            btnDashBoard = new Button();
            btnProfile = new Button();
            btnLogOut = new Button();
            pnlLeftTop = new Panel();
            staff = new Label();
            pictureBox1 = new PictureBox();
            tlpRight = new TableLayoutPanel();
            pnlGdv = new Panel();
            dgvDashBoard = new DataGridView();
            sku = new DataGridViewTextBoxColumn();
            productDetails = new DataGridViewTextBoxColumn();
            CATEGORY = new DataGridViewTextBoxColumn();
            stock = new DataGridViewTextBoxColumn();
            price = new DataGridViewTextBoxColumn();
            pnlDashBoardRightBottom = new Panel();
            lblAddedToCurt = new Label();
            btnViewCart = new Button();
            btnConfirm = new Button();
            pnlDashBoardRightTop = new Panel();
            pnlCustomerIdDetails = new Panel();
            lblCustomerIdShow = new Label();
            lblID = new Label();
            lblCustomerName = new Label();
            pnlCustomerIdInput = new Panel();
            btnCustomerId = new Button();
            lblCustomerId = new Label();
            pnlCustomerIdTxt = new Panel();
            txtCustomerId = new TextBox();
            btnAddToCart = new Button();
            lblProductQuantity = new Label();
            txtProductQuantity = new TextBox();
            lblProductSq = new Label();
            txtProductSq = new TextBox();
            panel1 = new Panel();
            btnRefresh = new Button();
            pnlSearchProduct = new Panel();
            btnSearchProduct = new Button();
            txtSearchProduct = new TextBox();
            lblDashBoard = new Label();
            timerAddedToCart = new System.Windows.Forms.Timer(components);
            tlpLeft.SuspendLayout();
            pnlMainMenu.SuspendLayout();
            pnlLeftTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tlpRight.SuspendLayout();
            pnlGdv.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDashBoard).BeginInit();
            pnlDashBoardRightBottom.SuspendLayout();
            pnlDashBoardRightTop.SuspendLayout();
            pnlCustomerIdDetails.SuspendLayout();
            pnlCustomerIdInput.SuspendLayout();
            pnlCustomerIdTxt.SuspendLayout();
            panel1.SuspendLayout();
            pnlSearchProduct.SuspendLayout();
            SuspendLayout();
            // 
            // tlpLeft
            // 
            tlpLeft.ColumnCount = 2;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 77F));
            tlpLeft.Controls.Add(pnlMainMenu, 0, 0);
            tlpLeft.Controls.Add(tlpRight, 1, 0);
            tlpLeft.Dock = DockStyle.Fill;
            tlpLeft.Location = new Point(0, 0);
            tlpLeft.Name = "tlpLeft";
            tlpLeft.RowCount = 1;
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLeft.Size = new Size(1348, 721);
            tlpLeft.TabIndex = 0;
            // 
            // pnlMainMenu
            // 
            pnlMainMenu.BackColor = Color.FromArgb(42, 47, 47);
            pnlMainMenu.Controls.Add(btnCustomer);
            pnlMainMenu.Controls.Add(btnDashBoard);
            pnlMainMenu.Controls.Add(btnProfile);
            pnlMainMenu.Controls.Add(btnLogOut);
            pnlMainMenu.Controls.Add(pnlLeftTop);
            pnlMainMenu.Dock = DockStyle.Fill;
            pnlMainMenu.ForeColor = SystemColors.ButtonFace;
            pnlMainMenu.Location = new Point(3, 3);
            pnlMainMenu.Name = "pnlMainMenu";
            pnlMainMenu.Size = new Size(304, 715);
            pnlMainMenu.TabIndex = 2;
            // 
            // btnCustomer
            // 
            btnCustomer.BackColor = Color.FromArgb(42, 47, 47);
            btnCustomer.FlatAppearance.BorderColor = Color.FromArgb(42, 47, 47);
            btnCustomer.FlatAppearance.BorderSize = 0;
            btnCustomer.FlatStyle = FlatStyle.Flat;
            btnCustomer.Font = new Font("Segoe UI", 12F);
            btnCustomer.Image = (Image)resources.GetObject("btnCustomer.Image");
            btnCustomer.ImageAlign = ContentAlignment.MiddleLeft;
            btnCustomer.Location = new Point(24, 265);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(277, 37);
            btnCustomer.TabIndex = 17;
            btnCustomer.Text = "       CUSTOMER";
            btnCustomer.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomer.UseVisualStyleBackColor = false;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnDashBoard
            // 
            btnDashBoard.BackColor = Color.FromArgb(42, 47, 47);
            btnDashBoard.FlatAppearance.BorderColor = Color.FromArgb(42, 47, 47);
            btnDashBoard.FlatAppearance.BorderSize = 0;
            btnDashBoard.FlatStyle = FlatStyle.Flat;
            btnDashBoard.Font = new Font("Segoe UI", 12F);
            btnDashBoard.Image = (Image)resources.GetObject("btnDashBoard.Image");
            btnDashBoard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashBoard.Location = new Point(24, 222);
            btnDashBoard.Name = "btnDashBoard";
            btnDashBoard.Size = new Size(277, 37);
            btnDashBoard.TabIndex = 15;
            btnDashBoard.Text = "       DASH BOARD";
            btnDashBoard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashBoard.UseVisualStyleBackColor = false;
            // 
            // btnProfile
            // 
            btnProfile.BackColor = Color.FromArgb(42, 47, 47);
            btnProfile.FlatAppearance.BorderColor = Color.FromArgb(42, 47, 47);
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Segoe UI", 12F);
            btnProfile.Image = (Image)resources.GetObject("btnProfile.Image");
            btnProfile.ImageAlign = ContentAlignment.MiddleLeft;
            btnProfile.Location = new Point(24, 179);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(277, 37);
            btnProfile.TabIndex = 9;
            btnProfile.Text = "       PROFILE";
            btnProfile.TextAlign = ContentAlignment.MiddleLeft;
            btnProfile.UseVisualStyleBackColor = false;
            btnProfile.Click += btnProfile_Click;
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.FromArgb(42, 47, 47);
            btnLogOut.Cursor = Cursors.Hand;
            btnLogOut.FlatAppearance.BorderColor = Color.FromArgb(42, 47, 47);
            btnLogOut.FlatAppearance.BorderSize = 0;
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Segoe UI", 12F);
            btnLogOut.Image = (Image)resources.GetObject("btnLogOut.Image");
            btnLogOut.Location = new Point(44, 640);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(210, 47);
            btnLogOut.TabIndex = 8;
            btnLogOut.Text = "   LOG OUT";
            btnLogOut.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // pnlLeftTop
            // 
            pnlLeftTop.Controls.Add(staff);
            pnlLeftTop.Controls.Add(pictureBox1);
            pnlLeftTop.Dock = DockStyle.Top;
            pnlLeftTop.Location = new Point(0, 0);
            pnlLeftTop.Name = "pnlLeftTop";
            pnlLeftTop.Size = new Size(304, 154);
            pnlLeftTop.TabIndex = 0;
            // 
            // staff
            // 
            staff.AutoSize = true;
            staff.Font = new Font("Dubai", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            staff.ForeColor = Color.White;
            staff.Location = new Point(109, 62);
            staff.Name = "staff";
            staff.Size = new Size(123, 57);
            staff.TabIndex = 1;
            staff.Text = "STAFF";
            staff.UseMnemonic = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(60, 65);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(49, 51);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // tlpRight
            // 
            tlpRight.ColumnCount = 1;
            tlpRight.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRight.Controls.Add(pnlGdv, 0, 1);
            tlpRight.Controls.Add(pnlDashBoardRightBottom, 0, 2);
            tlpRight.Controls.Add(pnlDashBoardRightTop, 0, 0);
            tlpRight.Dock = DockStyle.Fill;
            tlpRight.Location = new Point(313, 3);
            tlpRight.Name = "tlpRight";
            tlpRight.RowCount = 3;
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
            tlpRight.RowStyles.Add(new RowStyle(SizeType.Percent, 12F));
            tlpRight.Size = new Size(1032, 715);
            tlpRight.TabIndex = 1;
            // 
            // pnlGdv
            // 
            pnlGdv.Controls.Add(dgvDashBoard);
            pnlGdv.Dock = DockStyle.Fill;
            pnlGdv.Location = new Point(3, 246);
            pnlGdv.Name = "pnlGdv";
            pnlGdv.Size = new Size(1026, 380);
            pnlGdv.TabIndex = 0;
            // 
            // dgvDashBoard
            // 
            dgvDashBoard.AllowUserToAddRows = false;
            dgvDashBoard.AllowUserToDeleteRows = false;
            dgvDashBoard.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDashBoard.Columns.AddRange(new DataGridViewColumn[] { sku, productDetails, CATEGORY, stock, price });
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(64, 0, 64);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ControlDarkDark;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvDashBoard.DefaultCellStyle = dataGridViewCellStyle1;
            dgvDashBoard.Dock = DockStyle.Fill;
            dgvDashBoard.Location = new Point(0, 0);
            dgvDashBoard.Name = "dgvDashBoard";
            dgvDashBoard.ReadOnly = true;
            dgvDashBoard.RowHeadersVisible = false;
            dgvDashBoard.RowHeadersWidth = 51;
            dgvDashBoard.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDashBoard.Size = new Size(1026, 380);
            dgvDashBoard.TabIndex = 2;
            dgvDashBoard.Click += dgvDashBoard_Click;
            // 
            // sku
            // 
            sku.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            sku.DataPropertyName = "ProductID";
            sku.HeaderText = "SKU";
            sku.MinimumWidth = 6;
            sku.Name = "sku";
            sku.ReadOnly = true;
            sku.Width = 125;
            // 
            // productDetails
            // 
            productDetails.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            productDetails.DataPropertyName = "ProductName";
            productDetails.HeaderText = "PRODUCT DETAILS";
            productDetails.MinimumWidth = 6;
            productDetails.Name = "productDetails";
            productDetails.ReadOnly = true;
            // 
            // CATEGORY
            // 
            CATEGORY.DataPropertyName = "Category";
            CATEGORY.HeaderText = "CATEGORY";
            CATEGORY.MinimumWidth = 6;
            CATEGORY.Name = "CATEGORY";
            CATEGORY.ReadOnly = true;
            CATEGORY.Width = 125;
            // 
            // stock
            // 
            stock.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            stock.DataPropertyName = "StockQuantity";
            stock.HeaderText = "STOCK";
            stock.MinimumWidth = 6;
            stock.Name = "stock";
            stock.ReadOnly = true;
            stock.Width = 82;
            // 
            // price
            // 
            price.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            price.DataPropertyName = "Price";
            price.HeaderText = "PRICE";
            price.MinimumWidth = 6;
            price.Name = "price";
            price.ReadOnly = true;
            price.Width = 150;
            // 
            // pnlDashBoardRightBottom
            // 
            pnlDashBoardRightBottom.Controls.Add(lblAddedToCurt);
            pnlDashBoardRightBottom.Controls.Add(btnViewCart);
            pnlDashBoardRightBottom.Controls.Add(btnConfirm);
            pnlDashBoardRightBottom.Dock = DockStyle.Fill;
            pnlDashBoardRightBottom.Location = new Point(3, 632);
            pnlDashBoardRightBottom.Name = "pnlDashBoardRightBottom";
            pnlDashBoardRightBottom.Size = new Size(1026, 80);
            pnlDashBoardRightBottom.TabIndex = 2;
            // 
            // lblAddedToCurt
            // 
            lblAddedToCurt.AutoSize = true;
            lblAddedToCurt.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAddedToCurt.ForeColor = Color.FromArgb(42, 47, 47);
            lblAddedToCurt.Location = new Point(55, 30);
            lblAddedToCurt.Name = "lblAddedToCurt";
            lblAddedToCurt.Size = new Size(163, 25);
            lblAddedToCurt.TabIndex = 2;
            lblAddedToCurt.Text = "Added To Curt";
            // 
            // btnViewCart
            // 
            btnViewCart.BackColor = Color.FromArgb(42, 47, 47);
            btnViewCart.FlatAppearance.BorderSize = 0;
            btnViewCart.FlatStyle = FlatStyle.Flat;
            btnViewCart.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnViewCart.ForeColor = Color.White;
            btnViewCart.Location = new Point(647, 16);
            btnViewCart.Name = "btnViewCart";
            btnViewCart.RightToLeft = RightToLeft.Yes;
            btnViewCart.Size = new Size(190, 47);
            btnViewCart.TabIndex = 1;
            btnViewCart.Text = "VIEW CART";
            btnViewCart.UseVisualStyleBackColor = false;
            btnViewCart.Click += btnViewCart_Click;
            btnViewCart.MouseEnter += btnViewCart_MouseEnter;
            btnViewCart.MouseLeave += btnViewCart_MouseLeave;
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(42, 47, 47);
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(858, 16);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(142, 47);
            btnConfirm.TabIndex = 0;
            btnConfirm.Text = "CONFIRM";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            btnConfirm.MouseEnter += btnConfirm_MouseEnter;
            btnConfirm.MouseLeave += btnConfirm_MouseLeave;
            // 
            // pnlDashBoardRightTop
            // 
            pnlDashBoardRightTop.Controls.Add(pnlCustomerIdDetails);
            pnlDashBoardRightTop.Controls.Add(pnlCustomerIdInput);
            pnlDashBoardRightTop.Controls.Add(btnAddToCart);
            pnlDashBoardRightTop.Controls.Add(lblProductQuantity);
            pnlDashBoardRightTop.Controls.Add(txtProductQuantity);
            pnlDashBoardRightTop.Controls.Add(lblProductSq);
            pnlDashBoardRightTop.Controls.Add(txtProductSq);
            pnlDashBoardRightTop.Controls.Add(panel1);
            pnlDashBoardRightTop.Dock = DockStyle.Fill;
            pnlDashBoardRightTop.Location = new Point(3, 3);
            pnlDashBoardRightTop.Name = "pnlDashBoardRightTop";
            pnlDashBoardRightTop.Size = new Size(1026, 237);
            pnlDashBoardRightTop.TabIndex = 1;
            // 
            // pnlCustomerIdDetails
            // 
            pnlCustomerIdDetails.Controls.Add(lblCustomerIdShow);
            pnlCustomerIdDetails.Controls.Add(lblID);
            pnlCustomerIdDetails.Controls.Add(lblCustomerName);
            pnlCustomerIdDetails.Location = new Point(0, 92);
            pnlCustomerIdDetails.Name = "pnlCustomerIdDetails";
            pnlCustomerIdDetails.Size = new Size(422, 101);
            pnlCustomerIdDetails.TabIndex = 12;
            pnlCustomerIdDetails.Visible = false;
            // 
            // lblCustomerIdShow
            // 
            lblCustomerIdShow.AutoSize = true;
            lblCustomerIdShow.Location = new Point(109, 59);
            lblCustomerIdShow.Name = "lblCustomerIdShow";
            lblCustomerIdShow.Size = new Size(0, 20);
            lblCustomerIdShow.TabIndex = 15;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(63, 59);
            lblID.Name = "lblID";
            lblID.Size = new Size(43, 20);
            lblID.TabIndex = 14;
            lblID.Text = "ID  :  ";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblCustomerName.ForeColor = Color.FromArgb(42, 47, 47);
            lblCustomerName.Location = new Point(55, 13);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(266, 40);
            lblCustomerName.TabIndex = 13;
            lblCustomerName.Text = "CUSTOMER NAME";
            // 
            // pnlCustomerIdInput
            // 
            pnlCustomerIdInput.Controls.Add(btnCustomerId);
            pnlCustomerIdInput.Controls.Add(lblCustomerId);
            pnlCustomerIdInput.Controls.Add(pnlCustomerIdTxt);
            pnlCustomerIdInput.Location = new Point(0, 92);
            pnlCustomerIdInput.Name = "pnlCustomerIdInput";
            pnlCustomerIdInput.Size = new Size(424, 101);
            pnlCustomerIdInput.TabIndex = 8;
            // 
            // btnCustomerId
            // 
            btnCustomerId.FlatAppearance.BorderSize = 0;
            btnCustomerId.FlatStyle = FlatStyle.Flat;
            btnCustomerId.Image = (Image)resources.GetObject("btnCustomerId.Image");
            btnCustomerId.Location = new Point(204, 51);
            btnCustomerId.Name = "btnCustomerId";
            btnCustomerId.Size = new Size(20, 20);
            btnCustomerId.TabIndex = 11;
            btnCustomerId.UseVisualStyleBackColor = true;
            btnCustomerId.Click += btnCustomerId_Click;
            // 
            // lblCustomerId
            // 
            lblCustomerId.AutoSize = true;
            lblCustomerId.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCustomerId.ForeColor = Color.FromArgb(55, 0, 0);
            lblCustomerId.Location = new Point(79, 18);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Size = new Size(145, 23);
            lblCustomerId.TabIndex = 11;
            lblCustomerId.Text = "Search Customer";
            // 
            // pnlCustomerIdTxt
            // 
            pnlCustomerIdTxt.Controls.Add(txtCustomerId);
            pnlCustomerIdTxt.Location = new Point(79, 51);
            pnlCustomerIdTxt.Name = "pnlCustomerIdTxt";
            pnlCustomerIdTxt.Size = new Size(145, 20);
            pnlCustomerIdTxt.TabIndex = 0;
            // 
            // txtCustomerId
            // 
            txtCustomerId.BackColor = Color.White;
            txtCustomerId.BorderStyle = BorderStyle.None;
            txtCustomerId.ForeColor = Color.Silver;
            txtCustomerId.Location = new Point(0, 0);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.Size = new Size(142, 20);
            txtCustomerId.TabIndex = 10;
            txtCustomerId.Text = "  ID";
            txtCustomerId.Enter += txtCustomerId_Enter;
            txtCustomerId.Leave += txtCustomerId_Leave;
            // 
            // btnAddToCart
            // 
            btnAddToCart.BackColor = Color.FromArgb(55, 0, 0);
            btnAddToCart.FlatAppearance.BorderSize = 0;
            btnAddToCart.FlatStyle = FlatStyle.Flat;
            btnAddToCart.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddToCart.ForeColor = Color.White;
            btnAddToCart.Location = new Point(897, 116);
            btnAddToCart.Name = "btnAddToCart";
            btnAddToCart.Size = new Size(103, 47);
            btnAddToCart.TabIndex = 7;
            btnAddToCart.Text = "ADD TO CART";
            btnAddToCart.UseVisualStyleBackColor = false;
            btnAddToCart.Click += btnAddToCart_Click;
            btnAddToCart.MouseEnter += btnAddToCart_MouseEnter;
            btnAddToCart.MouseLeave += btnAddToCart_MouseLeave;
            // 
            // lblProductQuantity
            // 
            lblProductQuantity.AutoSize = true;
            lblProductQuantity.BackColor = SystemColors.Control;
            lblProductQuantity.ForeColor = Color.FromArgb(55, 0, 0);
            lblProductQuantity.Location = new Point(731, 116);
            lblProductQuantity.Name = "lblProductQuantity";
            lblProductQuantity.Size = new Size(120, 20);
            lblProductQuantity.TabIndex = 6;
            lblProductQuantity.Text = "Product Quantity";
            // 
            // txtProductQuantity
            // 
            txtProductQuantity.BackColor = Color.White;
            txtProductQuantity.BorderStyle = BorderStyle.None;
            txtProductQuantity.ForeColor = Color.Silver;
            txtProductQuantity.Location = new Point(738, 143);
            txtProductQuantity.Name = "txtProductQuantity";
            txtProductQuantity.Size = new Size(117, 20);
            txtProductQuantity.TabIndex = 5;
            txtProductQuantity.Text = " Quantity";
            txtProductQuantity.Enter += txtProductQuantity_Enter;
            txtProductQuantity.Leave += txtProductQuantity_Leave;
            // 
            // lblProductSq
            // 
            lblProductSq.AutoSize = true;
            lblProductSq.ForeColor = Color.FromArgb(55, 0, 0);
            lblProductSq.Location = new Point(495, 116);
            lblProductSq.Name = "lblProductSq";
            lblProductSq.Size = new Size(91, 20);
            lblProductSq.TabIndex = 3;
            lblProductSq.Text = "Product SKU";
            // 
            // txtProductSq
            // 
            txtProductSq.BackColor = Color.White;
            txtProductSq.BorderStyle = BorderStyle.None;
            txtProductSq.ForeColor = Color.Silver;
            txtProductSq.Location = new Point(499, 143);
            txtProductSq.Name = "txtProductSq";
            txtProductSq.ReadOnly = true;
            txtProductSq.Size = new Size(197, 20);
            txtProductSq.TabIndex = 2;
            txtProductSq.Text = " SKU";
            txtProductSq.Enter += txtProductSq_Enter;
            txtProductSq.Leave += txtProductSq_Leave;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlDark;
            panel1.Controls.Add(btnRefresh);
            panel1.Controls.Add(pnlSearchProduct);
            panel1.Controls.Add(lblDashBoard);
            panel1.Location = new Point(0, 192);
            panel1.Name = "panel1";
            panel1.Size = new Size(1026, 32);
            panel1.TabIndex = 0;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = SystemColors.Control;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Image = (Image)resources.GetObject("btnRefresh.Image");
            btnRefresh.Location = new Point(967, 0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(40, 32);
            btnRefresh.TabIndex = 13;
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // pnlSearchProduct
            // 
            pnlSearchProduct.BackColor = SystemColors.Control;
            pnlSearchProduct.Controls.Add(btnSearchProduct);
            pnlSearchProduct.Controls.Add(txtSearchProduct);
            pnlSearchProduct.Location = new Point(678, 0);
            pnlSearchProduct.Name = "pnlSearchProduct";
            pnlSearchProduct.Size = new Size(265, 32);
            pnlSearchProduct.TabIndex = 2;
            // 
            // btnSearchProduct
            // 
            btnSearchProduct.BackColor = SystemColors.ControlDark;
            btnSearchProduct.FlatAppearance.BorderSize = 0;
            btnSearchProduct.FlatStyle = FlatStyle.Flat;
            btnSearchProduct.Image = (Image)resources.GetObject("btnSearchProduct.Image");
            btnSearchProduct.Location = new Point(225, 0);
            btnSearchProduct.Name = "btnSearchProduct";
            btnSearchProduct.Size = new Size(31, 32);
            btnSearchProduct.TabIndex = 2;
            btnSearchProduct.UseVisualStyleBackColor = false;
            btnSearchProduct.Click += btnSearchProduct_Click;
            // 
            // txtSearchProduct
            // 
            txtSearchProduct.BackColor = SystemColors.Control;
            txtSearchProduct.BorderStyle = BorderStyle.None;
            txtSearchProduct.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchProduct.ForeColor = Color.Silver;
            txtSearchProduct.Location = new Point(15, 6);
            txtSearchProduct.Name = "txtSearchProduct";
            txtSearchProduct.Size = new Size(204, 19);
            txtSearchProduct.TabIndex = 1;
            txtSearchProduct.Text = "Search product by SKU";
            txtSearchProduct.TextChanged += txtSearchProduct_TextChanged;
            txtSearchProduct.Enter += txtSearchProduct_Enter;
            txtSearchProduct.Leave += txtSearchProduct_Leave;
            // 
            // lblDashBoard
            // 
            lblDashBoard.AutoSize = true;
            lblDashBoard.Font = new Font("Microsoft YaHei", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashBoard.Location = new Point(98, 4);
            lblDashBoard.Name = "lblDashBoard";
            lblDashBoard.Size = new Size(120, 25);
            lblDashBoard.TabIndex = 0;
            lblDashBoard.Text = "Product List";
            // 
            // timerAddedToCart
            // 
            timerAddedToCart.Interval = 2000;
            timerAddedToCart.Tick += timerAddedToCart_Tick;
            // 
            // frmStaffDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 721);
            Controls.Add(tlpLeft);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmStaffDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            Load += frmStaffDashboard_Load;
            tlpLeft.ResumeLayout(false);
            pnlMainMenu.ResumeLayout(false);
            pnlLeftTop.ResumeLayout(false);
            pnlLeftTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tlpRight.ResumeLayout(false);
            pnlGdv.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDashBoard).EndInit();
            pnlDashBoardRightBottom.ResumeLayout(false);
            pnlDashBoardRightBottom.PerformLayout();
            pnlDashBoardRightTop.ResumeLayout(false);
            pnlDashBoardRightTop.PerformLayout();
            pnlCustomerIdDetails.ResumeLayout(false);
            pnlCustomerIdDetails.PerformLayout();
            pnlCustomerIdInput.ResumeLayout(false);
            pnlCustomerIdInput.PerformLayout();
            pnlCustomerIdTxt.ResumeLayout(false);
            pnlCustomerIdTxt.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlSearchProduct.ResumeLayout(false);
            pnlSearchProduct.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpLeft;
        private TableLayoutPanel tlpRight;
        private Panel pnlMainMenu;
        private Button btnDashBoard;
        private Button btnProfile;
        private Button btnLogOut;
        private Panel pnlLeftTop;
        private Label staff;
        private PictureBox pictureBox1;
        private Panel pnlGdv;
        private Panel pnlDashBoardRightTop;
        private Label lblDashBoard;
        private Panel panel1;
        private TextBox txtSearchProduct;
        private Panel pnlSearchProduct;
        private Button btnSearchProduct;
        private Panel pnlDashBoardRightBottom;
        private Button btnConfirm;
        private Button btnViewCart;
        private TextBox txtProductSq;
        private Label lblProductQuantity;
        private TextBox txtProductQuantity;
        private Label lblProductSq;
        private Button btnAddToCart;
        private Label lblAddedToCurt;
        private System.Windows.Forms.Timer timerAddedToCart;
        private Button btnCustomer;
        private Panel pnlCustomerIdInput;
        private Label lblCustomerId;
        private Panel pnlCustomerIdTxt;
        private Button btnCustomerId;
        private TextBox txtCustomerId;
        private Panel pnlCustomerIdDetails;
        private Label lblCustomerIdDetails;
        private Label lblCustomerName;
        private Label lblCustomerIdShow;
        private Label lblID;
        private DataGridView dgvDashBoard;
        private DataGridViewTextBoxColumn sku;
        private DataGridViewTextBoxColumn productDetails;
        private DataGridViewTextBoxColumn CATEGORY;
        private DataGridViewTextBoxColumn stock;
        private DataGridViewTextBoxColumn price;
        private Button btnRefresh;
    }
}