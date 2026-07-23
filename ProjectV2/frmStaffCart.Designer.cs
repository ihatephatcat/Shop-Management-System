namespace ProjectV2
{
    partial class frmStaffCart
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
            lblCart = new Label();
            panel1 = new Panel();
            dgvCart = new DataGridView();
            productID = new DataGridViewTextBoxColumn();
            productName = new DataGridViewTextBoxColumn();
            quantity = new DataGridViewTextBoxColumn();
            price = new DataGridViewTextBoxColumn();
            pnlEditQuantity = new Panel();
            txtQuantity = new TextBox();
            lblQuantity = new Label();
            lblProductSkuQuantity = new Label();
            btnOkay = new Button();
            btnClose = new Button();
            panel2 = new Panel();
            lblProductSkuRemove = new Label();
            lblRemove = new Label();
            btmRemove = new Button();
            lblPrice = new Label();
            lblTotalPrice = new Label();
            btnConfirm = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            pnlEditQuantity.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // lblCart
            // 
            lblCart.AutoEllipsis = true;
            lblCart.AutoSize = true;
            lblCart.BackColor = SystemColors.Control;
            lblCart.Font = new Font("Imprint MT Shadow", 50F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCart.ForeColor = Color.FromArgb(42, 47, 47);
            lblCart.Location = new Point(33, 58);
            lblCart.Name = "lblCart";
            lblCart.Size = new Size(294, 99);
            lblCart.TabIndex = 21;
            lblCart.Text = "CART";
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvCart);
            panel1.Location = new Point(12, 235);
            panel1.Name = "panel1";
            panel1.Size = new Size(644, 357);
            panel1.TabIndex = 22;
            // 
            // dgvCart
            // 
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Columns.AddRange(new DataGridViewColumn[] { productID, productName, quantity, price });
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Location = new Point(0, 0);
            dgvCart.Name = "dgvCart";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.ControlDark;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvCart.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvCart.RowHeadersVisible = false;
            dgvCart.RowHeadersWidth = 51;
            dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCart.Size = new Size(644, 357);
            dgvCart.TabIndex = 0;
            dgvCart.Click += dgvCart_Click;
            // 
            // productID
            // 
            productID.DataPropertyName = "ProductID";
            productID.HeaderText = "SKU";
            productID.MinimumWidth = 6;
            productID.Name = "productID";
            productID.Width = 150;
            // 
            // productName
            // 
            productName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            productName.DataPropertyName = "ProductName";
            productName.HeaderText = "PRODUCT DETAILS";
            productName.MinimumWidth = 6;
            productName.Name = "productName";
            // 
            // quantity
            // 
            quantity.DataPropertyName = "Quantity";
            quantity.HeaderText = "QUANTITY";
            quantity.MinimumWidth = 6;
            quantity.Name = "quantity";
            quantity.Width = 90;
            // 
            // price
            // 
            price.DataPropertyName = "Price";
            price.HeaderText = "PRICE";
            price.MinimumWidth = 6;
            price.Name = "price";
            price.Width = 110;
            // 
            // pnlEditQuantity
            // 
            pnlEditQuantity.BackColor = SystemColors.ControlLight;
            pnlEditQuantity.Controls.Add(txtQuantity);
            pnlEditQuantity.Controls.Add(lblQuantity);
            pnlEditQuantity.Controls.Add(lblProductSkuQuantity);
            pnlEditQuantity.Controls.Add(btnOkay);
            pnlEditQuantity.Location = new Point(15, 612);
            pnlEditQuantity.Name = "pnlEditQuantity";
            pnlEditQuantity.Size = new Size(190, 147);
            pnlEditQuantity.TabIndex = 26;
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(99, 57);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(75, 27);
            txtQuantity.TabIndex = 29;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 9F);
            lblQuantity.Location = new Point(17, 60);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(76, 20);
            lblQuantity.TabIndex = 28;
            lblQuantity.Text = "Quantity : ";
            // 
            // lblProductSkuQuantity
            // 
            lblProductSkuQuantity.AutoSize = true;
            lblProductSkuQuantity.Font = new Font("Segoe UI", 13F);
            lblProductSkuQuantity.Location = new Point(17, 16);
            lblProductSkuQuantity.Name = "lblProductSkuQuantity";
            lblProductSkuQuantity.Size = new Size(157, 30);
            lblProductSkuQuantity.TabIndex = 27;
            lblProductSkuQuantity.Text = "PRODUCT SKU";
            // 
            // btnOkay
            // 
            btnOkay.BackColor = Color.FromArgb(42, 47, 47);
            btnOkay.FlatAppearance.BorderSize = 0;
            btnOkay.FlatStyle = FlatStyle.Flat;
            btnOkay.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOkay.ForeColor = Color.White;
            btnOkay.Location = new Point(34, 95);
            btnOkay.Name = "btnOkay";
            btnOkay.Size = new Size(128, 36);
            btnOkay.TabIndex = 26;
            btnOkay.Text = "OKAY";
            btnOkay.UseVisualStyleBackColor = false;
            btnOkay.Click += btnOkay_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(55, 0, 0);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(558, 707);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(90, 52);
            btnClose.TabIndex = 31;
            btnClose.Text = "CLOSE";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ControlLight;
            panel2.Controls.Add(lblProductSkuRemove);
            panel2.Controls.Add(lblRemove);
            panel2.Controls.Add(btmRemove);
            panel2.Location = new Point(216, 612);
            panel2.Name = "panel2";
            panel2.Size = new Size(190, 147);
            panel2.TabIndex = 30;
            // 
            // lblProductSkuRemove
            // 
            lblProductSkuRemove.AutoSize = true;
            lblProductSkuRemove.Font = new Font("Segoe UI", 9F);
            lblProductSkuRemove.Location = new Point(42, 56);
            lblProductSkuRemove.Name = "lblProductSkuRemove";
            lblProductSkuRemove.Size = new Size(106, 20);
            lblProductSkuRemove.TabIndex = 28;
            lblProductSkuRemove.Text = "PRODUCT SKU";
            // 
            // lblRemove
            // 
            lblRemove.AutoSize = true;
            lblRemove.BackColor = SystemColors.ControlLight;
            lblRemove.Font = new Font("Segoe UI", 13F);
            lblRemove.ForeColor = Color.FromArgb(55, 0, 0);
            lblRemove.Location = new Point(48, 16);
            lblRemove.Name = "lblRemove";
            lblRemove.Size = new Size(98, 30);
            lblRemove.TabIndex = 27;
            lblRemove.Text = "REMOVE";
            // 
            // btmRemove
            // 
            btmRemove.BackColor = Color.FromArgb(55, 0, 0);
            btmRemove.FlatAppearance.BorderSize = 0;
            btmRemove.FlatStyle = FlatStyle.Flat;
            btmRemove.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btmRemove.ForeColor = Color.White;
            btmRemove.Location = new Point(34, 95);
            btmRemove.Name = "btmRemove";
            btmRemove.Size = new Size(128, 36);
            btmRemove.TabIndex = 26;
            btmRemove.Text = "REMOVE";
            btmRemove.UseVisualStyleBackColor = false;
            btmRemove.Click += btmRemove_Click;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Font = new Font("Segoe UI", 12F);
            lblPrice.Location = new Point(558, 622);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(71, 28);
            lblPrice.TabIndex = 32;
            lblPrice.Text = "\"price\"";
            // 
            // lblTotalPrice
            // 
            lblTotalPrice.AutoSize = true;
            lblTotalPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalPrice.Location = new Point(424, 623);
            lblTotalPrice.Name = "lblTotalPrice";
            lblTotalPrice.Size = new Size(123, 28);
            lblTotalPrice.TabIndex = 33;
            lblTotalPrice.Text = "Total Price :";
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(42, 47, 47);
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(480, 158);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(168, 55);
            btnConfirm.TabIndex = 30;
            btnConfirm.Text = "CONFIRM";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Click += btnConfirm_Click;
            // 
            // frmStaffCart
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(668, 798);
            Controls.Add(btnConfirm);
            Controls.Add(lblTotalPrice);
            Controls.Add(lblPrice);
            Controls.Add(panel2);
            Controls.Add(btnClose);
            Controls.Add(pnlEditQuantity);
            Controls.Add(panel1);
            Controls.Add(lblCart);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmStaffCart";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmStaffCart";
            Load += frmStaffCart_Load;
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlEditQuantity.ResumeLayout(false);
            pnlEditQuantity.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCart;
        private Panel panel1;
        private DataGridView dgvCart;
        private DataGridViewTextBoxColumn productID;
        private DataGridViewTextBoxColumn productName;
        private DataGridViewTextBoxColumn quantity;
        private DataGridViewTextBoxColumn price;
        private Panel pnlEditQuantity;
        private TextBox txtQuantity;
        private Label lblQuantity;
        private Label lblProductSkuQuantity;
        private Button btnOkay;
        private Button btnClose;
        private Panel panel2;
        private Label lblProductSkuRemove;
        private Label lblRemove;
        private Button btmRemove;
        private Label lblPrice;
        private Label lblTotalPrice;
        private Button btnConfirm;
    }
}