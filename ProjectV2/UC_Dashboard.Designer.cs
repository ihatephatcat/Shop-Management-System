namespace ProjectV2
{
    partial class UC_Dashboard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_Dashboard));
            panel1 = new Panel();
            label2 = new Label();
            panel5 = new Panel();
            panel4 = new Panel();
            lblCritical = new Label();
            label4 = new Label();
            panel3 = new Panel();
            lblRevenue = new Label();
            label3 = new Label();
            label1 = new Label();
            dgvActivity = new DataGridView();
            panel2 = new Panel();
            ProductID = new DataGridViewTextBoxColumn();
            quantity = new DataGridViewTextBoxColumn();
            productName = new DataGridViewTextBoxColumn();
            Staff = new DataGridViewTextBoxColumn();
            price = new DataGridViewTextBoxColumn();
            totalAmount = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel5.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivity).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label2);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1196, 70);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.26415F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(21, 17);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(119, 30);
            label2.TabIndex = 1;
            label2.Text = "Dashboard";
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(panel4);
            panel5.Controls.Add(lblCritical);
            panel5.Controls.Add(label4);
            panel5.Location = new Point(466, 102);
            panel5.Margin = new Padding(4);
            panel5.Name = "panel5";
            panel5.Size = new Size(350, 144);
            panel5.TabIndex = 5;
            // 
            // panel4
            // 
            panel4.BackColor = Color.Red;
            panel4.Dock = DockStyle.Left;
            panel4.ForeColor = SystemColors.ControlText;
            panel4.Location = new Point(0, 0);
            panel4.Margin = new Padding(4);
            panel4.Name = "panel4";
            panel4.Size = new Size(11, 144);
            panel4.TabIndex = 2;
            // 
            // lblCritical
            // 
            lblCritical.AutoSize = true;
            lblCritical.Font = new Font("Microsoft Sans Serif", 16.30189F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblCritical.ForeColor = Color.Red;
            lblCritical.Location = new Point(35, 88);
            lblCritical.Margin = new Padding(4, 0, 4, 0);
            lblCritical.Name = "lblCritical";
            lblCritical.Size = new Size(103, 29);
            lblCritical.TabIndex = 1;
            lblCritical.Text = "0 items";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 14.26415F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Black;
            label4.Image = (Image)resources.GetObject("label4.Image");
            label4.ImageAlign = ContentAlignment.MiddleLeft;
            label4.Location = new Point(35, 26);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(194, 25);
            label4.TabIndex = 0;
            label4.Text = "      Critical Stock";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(lblRevenue);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(27, 102);
            panel3.Margin = new Padding(4);
            panel3.Name = "panel3";
            panel3.Size = new Size(350, 144);
            panel3.TabIndex = 3;
            // 
            // lblRevenue
            // 
            lblRevenue.AutoSize = true;
            lblRevenue.Font = new Font("Microsoft Sans Serif", 16.30189F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRevenue.ForeColor = Color.SeaGreen;
            lblRevenue.Location = new Point(38, 88);
            lblRevenue.Margin = new Padding(4, 0, 4, 0);
            lblRevenue.Name = "lblRevenue";
            lblRevenue.Size = new Size(81, 29);
            lblRevenue.TabIndex = 1;
            lblRevenue.Text = "$0.00";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 14.26415F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Black;
            label3.Image = (Image)resources.GetObject("label3.Image");
            label3.ImageAlign = ContentAlignment.MiddleLeft;
            label3.Location = new Point(38, 26);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(229, 25);
            label3.TabIndex = 0;
            label3.Text = "     Today's Revenue";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12.22642F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 287);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(167, 25);
            label1.TabIndex = 6;
            label1.Text = "Live Sales Activity";
            // 
            // dgvActivity
            // 
            dgvActivity.BackgroundColor = Color.White;
            dgvActivity.ColumnHeadersHeight = 40;
            dgvActivity.Columns.AddRange(new DataGridViewColumn[] { ProductID, quantity, productName, Staff, price, totalAmount });
            dgvActivity.Location = new Point(0, 316);
            dgvActivity.Margin = new Padding(4);
            dgvActivity.Name = "dgvActivity";
            dgvActivity.RowHeadersWidth = 45;
            dgvActivity.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvActivity.Size = new Size(929, 338);
            dgvActivity.TabIndex = 7;
            // 
            // panel2
            // 
            panel2.BackColor = Color.Green;
            panel2.Location = new Point(27, 102);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(11, 144);
            panel2.TabIndex = 2;
            // 
            // ProductID
            // 
            ProductID.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ProductID.DataPropertyName = "ProductID";
            ProductID.HeaderText = "SKU ID";
            ProductID.MinimumWidth = 6;
            ProductID.Name = "ProductID";
            // 
            // quantity
            // 
            quantity.DataPropertyName = "Quantity";
            quantity.HeaderText = "Quantity";
            quantity.MinimumWidth = 6;
            quantity.Name = "quantity";
            quantity.Width = 110;
            // 
            // productName
            // 
            productName.DataPropertyName = "ProductName";
            productName.HeaderText = "Product Name";
            productName.MinimumWidth = 6;
            productName.Name = "productName";
            productName.Width = 110;
            // 
            // Staff
            // 
            Staff.DataPropertyName = "StaffName";
            Staff.HeaderText = "Staff";
            Staff.MinimumWidth = 6;
            Staff.Name = "Staff";
            Staff.Width = 110;
            // 
            // price
            // 
            price.DataPropertyName = "UnitPrice";
            price.HeaderText = "Price";
            price.MinimumWidth = 6;
            price.Name = "price";
            price.Width = 110;
            // 
            // totalAmount
            // 
            totalAmount.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            totalAmount.DataPropertyName = "Subtotal";
            totalAmount.HeaderText = "Total Amount";
            totalAmount.MinimumWidth = 6;
            totalAmount.Name = "totalAmount";
            // 
            // UC_Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(panel2);
            Controls.Add(dgvActivity);
            Controls.Add(label1);
            Controls.Add(panel5);
            Controls.Add(panel3);
            Controls.Add(panel1);
            Margin = new Padding(4);
            Name = "UC_Dashboard";
            Size = new Size(1196, 654);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvActivity).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblCritical;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblRevenue;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvActivity;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridViewTextBoxColumn quantity;
        private DataGridViewTextBoxColumn productName;
        private DataGridViewTextBoxColumn Staff;
        private DataGridViewTextBoxColumn price;
        private DataGridViewTextBoxColumn totalAmount;
    }
}
