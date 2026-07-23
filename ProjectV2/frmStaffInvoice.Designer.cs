namespace ProjectV2
{
    partial class frmStaffInvoice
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            label1 = new Label();
            lblName = new Label();
            lblMobileNumber = new Label();
            lblID = new Label();
            lblProductInfo = new Label();
            panel1 = new Panel();
            dgvCart = new DataGridView();
            lblPrice = new Label();
            lblTotalPrice = new Label();
            btnClose = new Button();
            lblDate = new Label();
            lblTime = new Label();
            lblNameInfo = new Label();
            lblIDInfo = new Label();
            lblMobileNoInfo = new Label();
            lblDateInfo = new Label();
            lblTimeInfo = new Label();
            productID = new DataGridViewTextBoxColumn();
            ProductName = new DataGridViewTextBoxColumn();
            quantity = new DataGridViewTextBoxColumn();
            price = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Stencil", 28.2F, FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(0, 64, 64);
            label1.Location = new Point(81, 66);
            label1.Name = "label1";
            label1.Size = new Size(207, 56);
            label1.TabIndex = 0;
            label1.Text = "INVOICE";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(57, 143);
            lblName.Name = "lblName";
            lblName.Size = new Size(62, 20);
            lblName.TabIndex = 1;
            lblName.Text = "NAME : ";
            // 
            // lblMobileNumber
            // 
            lblMobileNumber.AutoSize = true;
            lblMobileNumber.Location = new Point(59, 207);
            lblMobileNumber.Name = "lblMobileNumber";
            lblMobileNumber.Size = new Size(98, 20);
            lblMobileNumber.TabIndex = 2;
            lblMobileNumber.Text = "MOBILE NO : ";
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(57, 175);
            lblID.Name = "lblID";
            lblID.Size = new Size(31, 20);
            lblID.TabIndex = 3;
            lblID.Text = "ID :";
            // 
            // lblProductInfo
            // 
            lblProductInfo.AutoSize = true;
            lblProductInfo.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            lblProductInfo.Location = new Point(33, 324);
            lblProductInfo.Name = "lblProductInfo";
            lblProductInfo.Size = new Size(112, 20);
            lblProductInfo.TabIndex = 4;
            lblProductInfo.Text = "PRODUCT INFO";
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvCart);
            panel1.Location = new Point(3, 357);
            panel1.Name = "panel1";
            panel1.Size = new Size(369, 274);
            panel1.TabIndex = 5;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.AllowUserToDeleteRows = false;
            dgvCart.AllowUserToResizeColumns = false;
            dgvCart.AllowUserToResizeRows = false;
            dgvCart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCart.BackgroundColor = SystemColors.Control;
            dgvCart.BorderStyle = BorderStyle.None;
            dgvCart.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = Color.Transparent;
            dataGridViewCellStyle1.SelectionForeColor = Color.Transparent;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCart.ColumnHeadersHeight = 29;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { productID, ProductName, quantity, price });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Control;
            dataGridViewCellStyle2.Font = new Font("SimSun", 7.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.Transparent;
            dataGridViewCellStyle2.SelectionForeColor = Color.Transparent;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvCart.DefaultCellStyle = dataGridViewCellStyle2;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.GridColor = SystemColors.Control;
            dgvCart.Location = new Point(0, 0);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowHeadersWidth = 51;
            dgvCart.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            dgvCart.RowTemplate.Height = 30;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.ShowRowErrors = false;
            dgvCart.Size = new Size(369, 274);
            dgvCart.TabIndex = 0;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrice.Location = new Point(292, 650);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(56, 20);
            lblPrice.TabIndex = 6;
            lblPrice.Text = "\"price\"";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Location = new Point(182, 650);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(99, 20);
            lblTotalPrice.TabIndex = 7;
            lblTotalPrice.Text = "TOTAL PRICE :";
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(55, 0, 0);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(329, 12);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(33, 32);
            btnClose.TabIndex = 32;
            btnClose.Text = "X";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(58, 239);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(52, 20);
            lblDate.TabIndex = 33;
            lblDate.Text = "Date : ";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(57, 271);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(53, 20);
            lblTime.TabIndex = 34;
            lblTime.Text = "Time : ";
            // 
            // lblNameInfo
            // 
            lblNameInfo.AutoSize = true;
            lblNameInfo.Location = new Point(125, 143);
            lblNameInfo.Name = "lblNameInfo";
            lblNameInfo.Size = new Size(35, 20);
            lblNameInfo.TabIndex = 35;
            lblNameInfo.Text = "info";
            // 
            // lblIDInfo
            // 
            lblIDInfo.AutoSize = true;
            lblIDInfo.Location = new Point(95, 175);
            lblIDInfo.Name = "lblIDInfo";
            lblIDInfo.Size = new Size(35, 20);
            lblIDInfo.TabIndex = 36;
            lblIDInfo.Text = "info";
            // 
            // lblMobileNoInfo
            // 
            lblMobileNoInfo.AutoSize = true;
            lblMobileNoInfo.Location = new Point(163, 207);
            lblMobileNoInfo.Name = "lblMobileNoInfo";
            lblMobileNoInfo.Size = new Size(35, 20);
            lblMobileNoInfo.TabIndex = 37;
            lblMobileNoInfo.Text = "info";
            // 
            // lblDateInfo
            // 
            lblDateInfo.AutoSize = true;
            lblDateInfo.Location = new Point(116, 239);
            lblDateInfo.Name = "lblDateInfo";
            lblDateInfo.Size = new Size(35, 20);
            lblDateInfo.TabIndex = 38;
            lblDateInfo.Text = "info";
            // 
            // lblTimeInfo
            // 
            lblTimeInfo.AutoSize = true;
            lblTimeInfo.Location = new Point(116, 271);
            lblTimeInfo.Name = "lblTimeInfo";
            lblTimeInfo.Size = new Size(35, 20);
            lblTimeInfo.TabIndex = 39;
            lblTimeInfo.Text = "info";
            // 
            // productID
            // 
            productID.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            productID.DataPropertyName = "ProductID";
            productID.FillWeight = 85.5615F;
            productID.Frozen = true;
            productID.HeaderText = "ID";
            productID.MinimumWidth = 6;
            productID.Name = "productID";
            productID.ReadOnly = true;
            productID.Width = 70;
            // 
            // ProductName
            // 
            ProductName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ProductName.DataPropertyName = "ProductName";
            ProductName.FillWeight = 91.6105042F;
            ProductName.HeaderText = "Products";
            ProductName.MinimumWidth = 6;
            ProductName.Name = "ProductName";
            ProductName.ReadOnly = true;
            // 
            // quantity
            // 
            quantity.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            quantity.DataPropertyName = "Quantity";
            quantity.FillWeight = 148.553619F;
            quantity.HeaderText = "Quantity";
            quantity.MinimumWidth = 6;
            quantity.Name = "quantity";
            quantity.ReadOnly = true;
            quantity.Width = 70;
            // 
            // price
            // 
            price.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            price.DataPropertyName = "Price";
            price.FillWeight = 74.2743759F;
            price.HeaderText = "Price";
            price.MinimumWidth = 6;
            price.Name = "price";
            price.ReadOnly = true;
            price.Width = 70;
            // 
            // frmStaffInvoice
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(374, 799);
            Controls.Add(lblTimeInfo);
            Controls.Add(lblDateInfo);
            Controls.Add(lblMobileNoInfo);
            Controls.Add(lblIDInfo);
            Controls.Add(lblNameInfo);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(btnClose);
            Controls.Add(lblTotalPrice);
            Controls.Add(lblPrice);
            Controls.Add(panel1);
            Controls.Add(lblProductInfo);
            Controls.Add(lblID);
            Controls.Add(lblMobileNumber);
            Controls.Add(lblName);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmStaffInvoice";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmStaffInvoice";
            Load += frmStaffInvoice_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblName;
        private Label lblMobileNumber;
        private Label lblID;
        private Label lblProductInfo;
        private Panel panel1;
        private DataGridView dgvCart;
        private Label lblPrice;
        private Label lblTotalPrice;
        private Button btnClose;
        private Label lblDate;
        private Label lblTime;
        private Label lblNameInfo;
        private Label lblIDInfo;
        private Label lblMobileNoInfo;
        private Label lblDateInfo;
        private Label lblTimeInfo;
        private DataGridViewTextBoxColumn productID;
        private DataGridViewTextBoxColumn ProductName;
        private DataGridViewTextBoxColumn quantity;
        private DataGridViewTextBoxColumn price;
    }
}