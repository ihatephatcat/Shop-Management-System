namespace ProjectV2
{
    partial class frmStaffCustomerAddCustomer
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
            pnlAddCustomer = new Panel();
            btnClose = new Button();
            txtMobileNumber = new TextBox();
            pnlAddNewCustomerLabel = new Panel();
            btnAddNewCustomer = new Label();
            btnAdd = new Button();
            btnClear = new Button();
            label1 = new Label();
            lblCustomerName = new Label();
            txtCustomerName = new TextBox();
            pnlAddCustomer.SuspendLayout();
            pnlAddNewCustomerLabel.SuspendLayout();
            SuspendLayout();
            // 
            // pnlAddCustomer
            // 
            pnlAddCustomer.Controls.Add(btnClose);
            pnlAddCustomer.Controls.Add(txtMobileNumber);
            pnlAddCustomer.Controls.Add(pnlAddNewCustomerLabel);
            pnlAddCustomer.Controls.Add(btnAdd);
            pnlAddCustomer.Controls.Add(btnClear);
            pnlAddCustomer.Controls.Add(label1);
            pnlAddCustomer.Controls.Add(lblCustomerName);
            pnlAddCustomer.Controls.Add(txtCustomerName);
            pnlAddCustomer.Dock = DockStyle.Fill;
            pnlAddCustomer.Location = new Point(0, 0);
            pnlAddCustomer.Name = "pnlAddCustomer";
            pnlAddCustomer.Size = new Size(455, 537);
            pnlAddCustomer.TabIndex = 0;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(55, 0, 0);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(117, 434);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(223, 37);
            btnClose.TabIndex = 21;
            btnClose.Text = "CLOSE";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // txtMobileNumber
            // 
            txtMobileNumber.BackColor = SystemColors.Window;
            txtMobileNumber.Location = new Point(117, 286);
            txtMobileNumber.Name = "txtMobileNumber";
            txtMobileNumber.Size = new Size(223, 27);
            txtMobileNumber.TabIndex = 20;
            txtMobileNumber.Text = "01";
            // 
            // pnlAddNewCustomerLabel
            // 
            pnlAddNewCustomerLabel.BackColor = Color.FromArgb(42, 47, 47);
            pnlAddNewCustomerLabel.Controls.Add(btnAddNewCustomer);
            pnlAddNewCustomerLabel.Location = new Point(4, 86);
            pnlAddNewCustomerLabel.Name = "pnlAddNewCustomerLabel";
            pnlAddNewCustomerLabel.Size = new Size(448, 53);
            pnlAddNewCustomerLabel.TabIndex = 19;
            // 
            // btnAddNewCustomer
            // 
            btnAddNewCustomer.AutoEllipsis = true;
            btnAddNewCustomer.AutoSize = true;
            btnAddNewCustomer.Font = new Font("Segoe Print", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddNewCustomer.ForeColor = SystemColors.Control;
            btnAddNewCustomer.Location = new Point(88, 6);
            btnAddNewCustomer.Name = "btnAddNewCustomer";
            btnAddNewCustomer.Size = new Size(284, 40);
            btnAddNewCustomer.TabIndex = 20;
            btnAddNewCustomer.Text = "ADD NEW CUSTOMER";
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(42, 47, 47);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(117, 363);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(96, 52);
            btnAdd.TabIndex = 18;
            btnAdd.Text = "ADD";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            btnAdd.MouseEnter += btnAdd_MouseEnter;
            btnAdd.MouseLeave += btnAdd_MouseLeave;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(42, 47, 47);
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(244, 363);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(96, 52);
            btnClear.TabIndex = 17;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            btnClear.MouseEnter += btnClear_MouseEnter;
            btnClear.MouseLeave += btnClear_MouseLeave;
            // 
            // label1
            // 
            label1.AutoEllipsis = true;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(117, 266);
            label1.Name = "label1";
            label1.Size = new Size(112, 17);
            label1.TabIndex = 15;
            label1.Text = "Mobile Number";
            // 
            // lblCustomerName
            // 
            lblCustomerName.AutoEllipsis = true;
            lblCustomerName.AutoSize = true;
            lblCustomerName.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCustomerName.Location = new Point(117, 190);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(115, 17);
            lblCustomerName.TabIndex = 14;
            lblCustomerName.Text = "Customer Name";
            // 
            // txtCustomerName
            // 
            txtCustomerName.BackColor = SystemColors.Window;
            txtCustomerName.Location = new Point(117, 213);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(223, 27);
            txtCustomerName.TabIndex = 10;
            txtCustomerName.Leave += txtCustomerName_Leave;
            // 
            // frmStaffCustomerAddCustomer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(455, 537);
            Controls.Add(pnlAddCustomer);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmStaffCustomerAddCustomer";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmStaffCustomerAddCustomer";
            pnlAddCustomer.ResumeLayout(false);
            pnlAddCustomer.PerformLayout();
            pnlAddNewCustomerLabel.ResumeLayout(false);
            pnlAddNewCustomerLabel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlAddCustomer;
        private TextBox txtCustomerName;
        private Label label1;
        private Label lblCustomerName;
        private Button btnAdd;
        private Button btnClear;
        private Panel pnlAddNewCustomerLabel;
        private Label btnAddNewCustomer;
        private TextBox txtMobileNumber;
        private Button btnClose;
    }
}