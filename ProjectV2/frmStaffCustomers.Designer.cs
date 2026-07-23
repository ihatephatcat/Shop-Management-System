
namespace ProjectV2
{
    partial class frmStaffCustomers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStaffCustomers));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            pnlMainMenu = new Panel();
            btnCustomer = new Button();
            btnDashBoard = new Button();
            btnProfile = new Button();
            btnLogOut = new Button();
            pnlLeftTop = new Panel();
            staff = new Label();
            pictureBox1 = new PictureBox();
            btnAddNewCustomer = new Button();
            btnRemove = new Button();
            panel2 = new Panel();
            pblSearchBy = new Panel();
            lblSelectCategory = new Label();
            cmbSearchBy = new ComboBox();
            pnlSearchProduct = new Panel();
            btnSearchProduct = new Button();
            txtSearchCustomer = new TextBox();
            lblCustomerList = new Label();
            panel3 = new Panel();
            dgvCustomer = new DataGridView();
            id = new DataGridViewTextBoxColumn();
            customerName = new DataGridViewTextBoxColumn();
            mobileNumber = new DataGridViewTextBoxColumn();
            DateOfMembership = new DataGridViewTextBoxColumn();
            btnEdit = new Button();
            pnlRight = new Panel();
            pnlMainMenu.SuspendLayout();
            pnlLeftTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel2.SuspendLayout();
            pblSearchBy.SuspendLayout();
            pnlSearchProduct.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).BeginInit();
            pnlRight.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMainMenu
            // 
            pnlMainMenu.BackColor = Color.FromArgb(42, 47, 47);
            pnlMainMenu.Controls.Add(btnCustomer);
            pnlMainMenu.Controls.Add(btnDashBoard);
            pnlMainMenu.Controls.Add(btnProfile);
            pnlMainMenu.Controls.Add(btnLogOut);
            pnlMainMenu.Controls.Add(pnlLeftTop);
            pnlMainMenu.Dock = DockStyle.Left;
            pnlMainMenu.ForeColor = SystemColors.ButtonFace;
            pnlMainMenu.Location = new Point(0, 0);
            pnlMainMenu.Name = "pnlMainMenu";
            pnlMainMenu.Size = new Size(304, 721);
            pnlMainMenu.TabIndex = 3;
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
            btnDashBoard.Click += btnDashBoard_Click;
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
            btnProfile.Size = new Size(274, 37);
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
            btnLogOut.Location = new Point(44, 642);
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
            // btnAddNewCustomer
            // 
            btnAddNewCustomer.BackColor = Color.FromArgb(42, 47, 47);
            btnAddNewCustomer.FlatAppearance.BorderSize = 0;
            btnAddNewCustomer.FlatStyle = FlatStyle.Flat;
            btnAddNewCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddNewCustomer.ForeColor = Color.White;
            btnAddNewCustomer.Location = new Point(732, 616);
            btnAddNewCustomer.Name = "btnAddNewCustomer";
            btnAddNewCustomer.Size = new Size(244, 47);
            btnAddNewCustomer.TabIndex = 2;
            btnAddNewCustomer.Text = "ADD NEW CUSTOMER";
            btnAddNewCustomer.UseVisualStyleBackColor = false;
            btnAddNewCustomer.Click += btnAddNewCustomer_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.DarkRed;
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(55, 616);
            btnRemove.Name = "btnRemove";
            btnRemove.RightToLeft = RightToLeft.Yes;
            btnRemove.Size = new Size(144, 47);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "REMOVE";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlDark;
            panel2.Controls.Add(pblSearchBy);
            panel2.Controls.Add(pnlSearchProduct);
            panel2.Controls.Add(lblCustomerList);
            panel2.Location = new Point(3, 28);
            panel2.Name = "panel2";
            panel2.Size = new Size(1026, 32);
            panel2.TabIndex = 4;
            // 
            // pblSearchBy
            // 
            pblSearchBy.BackColor = SystemColors.Control;
            pblSearchBy.Controls.Add(lblSelectCategory);
            pblSearchBy.Controls.Add(cmbSearchBy);
            pblSearchBy.Location = new Point(493, 0);
            pblSearchBy.Name = "pblSearchBy";
            pblSearchBy.Size = new Size(167, 32);
            pblSearchBy.TabIndex = 4;
            // 
            // lblSelectCategory
            // 
            lblSelectCategory.AutoSize = true;
            lblSelectCategory.ForeColor = SystemColors.ControlDark;
            lblSelectCategory.Location = new Point(9, 6);
            lblSelectCategory.Name = "lblSelectCategory";
            lblSelectCategory.Size = new Size(113, 20);
            lblSelectCategory.TabIndex = 7;
            lblSelectCategory.Text = "Select Category";
            // 
            // cmbSearchBy
            // 
            cmbSearchBy.BackColor = SystemColors.Control;
            cmbSearchBy.DropDownHeight = 110;
            cmbSearchBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchBy.FlatStyle = FlatStyle.Flat;
            cmbSearchBy.FormattingEnabled = true;
            cmbSearchBy.IntegralHeight = false;
            cmbSearchBy.Items.AddRange(new object[] { "Name", "Mobile Number", "ID" });
            cmbSearchBy.Location = new Point(9, 2);
            cmbSearchBy.Name = "cmbSearchBy";
            cmbSearchBy.Size = new Size(155, 28);
            cmbSearchBy.TabIndex = 3;
            cmbSearchBy.Click += cmbSearchBy_Click;
            // 
            // pnlSearchProduct
            // 
            pnlSearchProduct.BackColor = SystemColors.Control;
            pnlSearchProduct.Controls.Add(btnSearchProduct);
            pnlSearchProduct.Controls.Add(txtSearchCustomer);
            pnlSearchProduct.Location = new Point(695, 0);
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
            // 
            // txtSearchCustomer
            // 
            txtSearchCustomer.BackColor = SystemColors.Control;
            txtSearchCustomer.BorderStyle = BorderStyle.None;
            txtSearchCustomer.Font = new Font("Century Gothic", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearchCustomer.ForeColor = Color.Silver;
            txtSearchCustomer.Location = new Point(15, 6);
            txtSearchCustomer.Name = "txtSearchCustomer";
            txtSearchCustomer.Size = new Size(204, 19);
            txtSearchCustomer.TabIndex = 1;
            txtSearchCustomer.Text = "Search Customer";
            txtSearchCustomer.TextChanged += txtSearchCustomer_TextChanged;
            txtSearchCustomer.Enter += txtSearchCustomer_Enter;
            // 
            // lblCustomerList
            // 
            lblCustomerList.AutoSize = true;
            lblCustomerList.Font = new Font("Microsoft YaHei", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCustomerList.Location = new Point(98, 4);
            lblCustomerList.Name = "lblCustomerList";
            lblCustomerList.Size = new Size(160, 25);
            lblCustomerList.TabIndex = 0;
            lblCustomerList.Text = "CUSTOMER LIST";
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvCustomer);
            panel3.Location = new Point(13, 91);
            panel3.Name = "panel3";
            panel3.Size = new Size(1019, 491);
            panel3.TabIndex = 5;
            // 
            // dgvCustomer
            // 
            dgvCustomer.AllowUserToAddRows = false;
            dgvCustomer.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(64, 0, 64);
            dgvCustomer.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvCustomer.BorderStyle = BorderStyle.None;
            dgvCustomer.CellBorderStyle = DataGridViewCellBorderStyle.Sunken;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(64, 0, 64);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.Control;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvCustomer.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvCustomer.ColumnHeadersHeight = 35;
            dgvCustomer.Columns.AddRange(new DataGridViewColumn[] { id, customerName, mobileNumber, DateOfMembership });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle3.BackColor = SystemColors.Window;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(64, 0, 64);
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.ControlDarkDark;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.Control;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvCustomer.DefaultCellStyle = dataGridViewCellStyle3;
            dgvCustomer.Dock = DockStyle.Fill;
            dgvCustomer.Location = new Point(0, 0);
            dgvCustomer.Name = "dgvCustomer";
            dgvCustomer.ReadOnly = true;
            dgvCustomer.RowHeadersVisible = false;
            dgvCustomer.RowHeadersWidth = 51;
            dgvCustomer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomer.Size = new Size(1019, 491);
            dgvCustomer.TabIndex = 2;
            dgvCustomer.DoubleClick += dgvCustomer_DoubleClick;
            // 
            // id
            // 
            id.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            id.DataPropertyName = "ID";
            id.FillWeight = 200F;
            id.HeaderText = "ID";
            id.MinimumWidth = 6;
            id.Name = "id";
            id.ReadOnly = true;
            id.Width = 125;
            // 
            // customerName
            // 
            customerName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            customerName.DataPropertyName = "CustomerName";
            customerName.HeaderText = "CUSTOMER NAME";
            customerName.MinimumWidth = 6;
            customerName.Name = "customerName";
            customerName.ReadOnly = true;
            // 
            // mobileNumber
            // 
            mobileNumber.DataPropertyName = "MobileNumber";
            mobileNumber.HeaderText = "MOBILE NUMBER";
            mobileNumber.MinimumWidth = 6;
            mobileNumber.Name = "mobileNumber";
            mobileNumber.ReadOnly = true;
            mobileNumber.Width = 220;
            // 
            // DateOfMembership
            // 
            DateOfMembership.DataPropertyName = "DateOfMembership";
            DateOfMembership.HeaderText = "MEMBERSHIP STARTED";
            DateOfMembership.MinimumWidth = 6;
            DateOfMembership.Name = "DateOfMembership";
            DateOfMembership.ReadOnly = true;
            DateOfMembership.Width = 200;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.FromArgb(42, 47, 47);
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(557, 616);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(144, 47);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "EDIT";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // pnlRight
            // 
            pnlRight.BorderStyle = BorderStyle.Fixed3D;
            pnlRight.Controls.Add(btnEdit);
            pnlRight.Controls.Add(panel3);
            pnlRight.Controls.Add(panel2);
            pnlRight.Controls.Add(btnRemove);
            pnlRight.Controls.Add(btnAddNewCustomer);
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Location = new Point(304, 0);
            pnlRight.Name = "pnlRight";
            pnlRight.Size = new Size(1044, 721);
            pnlRight.TabIndex = 4;
            // 
            // frmStaffCustomers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 721);
            Controls.Add(pnlRight);
            Controls.Add(pnlMainMenu);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmStaffCustomers";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmStaffCustomers";
            Load += frmStaffCustomers_Load;
            pnlMainMenu.ResumeLayout(false);
            pnlLeftTop.ResumeLayout(false);
            pnlLeftTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pblSearchBy.ResumeLayout(false);
            pblSearchBy.PerformLayout();
            pnlSearchProduct.ResumeLayout(false);
            pnlSearchProduct.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).EndInit();
            pnlRight.ResumeLayout(false);
            ResumeLayout(false);
        }

        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        #endregion

        private Panel pnlMainMenu;
        private Button btnCustomer;
        private Button btnDashBoard;
        private Button btnProfile;
        private Button btnLogOut;
        private Panel pnlLeftTop;
        private Label staff;
        private PictureBox pictureBox1;
        private Button btnAddNewCustomer;
        private Button btnRemove;
        private Panel panel2;
        private Panel pblSearchBy;
        private Label lblSelectCategory;
        private ComboBox cmbSearchBy;
        private Panel pnlSearchProduct;
        private Button btnSearchProduct;
        private TextBox txtSearchCustomer;
        private Label lblCustomerList;
        private Panel panel3;
        private DataGridView dgvCustomer;
        private DataGridViewTextBoxColumn id;
        private DataGridViewTextBoxColumn customerName;
        private DataGridViewTextBoxColumn mobileNumber;
        private DataGridViewTextBoxColumn DateOfMembership;
        private Button btnEdit;
        private Panel pnlRight;
    }
}