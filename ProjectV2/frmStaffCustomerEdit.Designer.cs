namespace ProjectV2
{
    partial class frmStaffCustomerEdit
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
            pnlUpdateCustomerInfoLabel = new Panel();
            lblUpdateCustomerInfo = new Label();
            btnUpdate = new Button();
            btnClear = new Button();
            label1 = new Label();
            lblCustomerName = new Label();
            txtCustomerName = new TextBox();
            pnlAddCustomer.SuspendLayout();
            pnlUpdateCustomerInfoLabel.SuspendLayout();
            SuspendLayout();
            // 
            // pnlAddCustomer
            // 
            pnlAddCustomer.BackColor = Color.FromArgb(42, 47, 47);
            pnlAddCustomer.Controls.Add(btnClose);
            pnlAddCustomer.Controls.Add(txtMobileNumber);
            pnlAddCustomer.Controls.Add(pnlUpdateCustomerInfoLabel);
            pnlAddCustomer.Controls.Add(btnUpdate);
            pnlAddCustomer.Controls.Add(btnClear);
            pnlAddCustomer.Controls.Add(label1);
            pnlAddCustomer.Controls.Add(lblCustomerName);
            pnlAddCustomer.Controls.Add(txtCustomerName);
            pnlAddCustomer.Dock = DockStyle.Fill;
            pnlAddCustomer.Location = new Point(0, 0);
            pnlAddCustomer.Name = "pnlAddCustomer";
            pnlAddCustomer.Size = new Size(455, 537);
            pnlAddCustomer.TabIndex = 1;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.Wheat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClose.ForeColor = Color.Maroon;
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
            txtMobileNumber.BackColor = Color.FromArgb(64, 64, 64);
            txtMobileNumber.BorderStyle = BorderStyle.None;
            txtMobileNumber.ForeColor = Color.White;
            txtMobileNumber.Location = new Point(117, 286);
            txtMobileNumber.Name = "txtMobileNumber";
            txtMobileNumber.Size = new Size(223, 20);
            txtMobileNumber.TabIndex = 20;
            txtMobileNumber.Text = "01";
            // 
            // pnlUpdateCustomerInfoLabel
            // 
            pnlUpdateCustomerInfoLabel.BackColor = SystemColors.Control;
            pnlUpdateCustomerInfoLabel.Controls.Add(lblUpdateCustomerInfo);
            pnlUpdateCustomerInfoLabel.Location = new Point(4, 86);
            pnlUpdateCustomerInfoLabel.Name = "pnlUpdateCustomerInfoLabel";
            pnlUpdateCustomerInfoLabel.Size = new Size(448, 53);
            pnlUpdateCustomerInfoLabel.TabIndex = 19;
            // 
            // lblUpdateCustomerInfo
            // 
            lblUpdateCustomerInfo.AutoEllipsis = true;
            lblUpdateCustomerInfo.AutoSize = true;
            lblUpdateCustomerInfo.BackColor = SystemColors.Control;
            lblUpdateCustomerInfo.Font = new Font("Segoe Print", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUpdateCustomerInfo.ForeColor = Color.FromArgb(42, 47, 47);
            lblUpdateCustomerInfo.Location = new Point(65, 6);
            lblUpdateCustomerInfo.Name = "lblUpdateCustomerInfo";
            lblUpdateCustomerInfo.Size = new Size(331, 40);
            lblUpdateCustomerInfo.TabIndex = 20;
            lblUpdateCustomerInfo.Text = "UPDATE CUSTOMER INFO";
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.Control;
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.Black;
            btnUpdate.Location = new Point(117, 363);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(96, 52);
            btnUpdate.TabIndex = 18;
            btnUpdate.Text = "UPDATE";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.Control;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.Black;
            btnClear.Location = new Point(244, 363);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(96, 52);
            btnClear.TabIndex = 17;
            btnClear.Text = "CLEAR";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // label1
            // 
            label1.AutoEllipsis = true;
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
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
            lblCustomerName.ForeColor = Color.White;
            lblCustomerName.Location = new Point(117, 190);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Size = new Size(115, 17);
            lblCustomerName.TabIndex = 14;
            lblCustomerName.Text = "Customer Name";
            // 
            // txtCustomerName
            // 
            txtCustomerName.BackColor = Color.FromArgb(64, 64, 64);
            txtCustomerName.BorderStyle = BorderStyle.None;
            txtCustomerName.ForeColor = Color.White;
            txtCustomerName.Location = new Point(117, 213);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.Size = new Size(223, 20);
            txtCustomerName.TabIndex = 10;
            txtCustomerName.Leave += txtCustomerName_Leave;
            // 
            // frmStaffCustomerEdit
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(455, 537);
            Controls.Add(pnlAddCustomer);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmStaffCustomerEdit";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmStaffCustomerEdit";
            pnlAddCustomer.ResumeLayout(false);
            pnlAddCustomer.PerformLayout();
            pnlUpdateCustomerInfoLabel.ResumeLayout(false);
            pnlUpdateCustomerInfoLabel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlAddCustomer;
        private Button btnClose;
        private TextBox txtMobileNumber;
        private Panel pnlUpdateCustomerInfoLabel;
        private Label lblUpdateCustomerInfo;
        private Button btnUpdate;
        private Button btnClear;
        private Label label1;
        private Label lblCustomerName;
        private TextBox txtCustomerName;
    }
}