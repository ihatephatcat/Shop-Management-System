namespace ProjectV2
{
    partial class UC_InventoryView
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UC_InventoryView));
            panel1 = new Panel();
            cmbCategory = new ComboBox();
            label2 = new Label();
            txtSearch = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            panel5 = new Panel();
            label8 = new Label();
            lblLowStock = new Label();
            label7 = new Label();
            panel4 = new Panel();
            label6 = new Label();
            lblTotalValue = new Label();
            label5 = new Label();
            panel3 = new Panel();
            label4 = new Label();
            lblTotalItems = new Label();
            label3 = new Label();
            dvgInventory = new DataGridView();
            ProductID = new DataGridViewTextBoxColumn();
            productName = new DataGridViewTextBoxColumn();
            Category = new DataGridViewTextBoxColumn();
            price = new DataGridViewTextBoxColumn();
            StockQuantity = new DataGridViewTextBoxColumn();
            IsActive = new DataGridViewTextBoxColumn();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dvgInventory).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(cmbCategory);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(5, 5, 5, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1367, 124);
            panel1.TabIndex = 0;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(851, 35);
            cmbCategory.Margin = new Padding(3, 4, 3, 4);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(153, 28);
            cmbCategory.TabIndex = 3;
            cmbCategory.SelectedIndexChanged += cmbCategory_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 8.150944F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(617, 40);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(64, 17);
            label2.TabIndex = 2;
            label2.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(695, 35);
            txtSearch.Margin = new Padding(5, 5, 5, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(132, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 14.26415F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 29);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(215, 29);
            label1.TabIndex = 0;
            label1.Text = "Product Inventory";
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel3);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 124);
            panel2.Margin = new Padding(5, 5, 5, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1367, 185);
            panel2.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.BackColor = Color.White;
            panel5.Controls.Add(label8);
            panel5.Controls.Add(lblLowStock);
            panel5.Controls.Add(label7);
            panel5.Location = new Point(709, 9);
            panel5.Margin = new Padding(5, 5, 5, 5);
            panel5.Name = "panel5";
            panel5.Size = new Size(326, 148);
            panel5.TabIndex = 2;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 48.22641F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label8.Image = (Image)resources.GetObject("label8.Image");
            label8.Location = new Point(226, 26);
            label8.Margin = new Padding(5, 0, 5, 0);
            label8.Name = "label8";
            label8.Size = new Size(83, 92);
            label8.TabIndex = 3;
            label8.Text = "  ";
            // 
            // lblLowStock
            // 
            lblLowStock.AutoSize = true;
            lblLowStock.Font = new Font("Microsoft Sans Serif", 12.22642F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLowStock.ForeColor = Color.Red;
            lblLowStock.Location = new Point(24, 100);
            lblLowStock.Margin = new Padding(5, 0, 5, 0);
            lblLowStock.Name = "lblLowStock";
            lblLowStock.Size = new Size(113, 25);
            lblLowStock.TabIndex = 1;
            lblLowStock.Text = "0 Needed";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.White;
            label7.Font = new Font("Microsoft Sans Serif", 14.26415F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(17, 15);
            label7.Margin = new Padding(5, 0, 5, 0);
            label7.Name = "label7";
            label7.Size = new Size(214, 29);
            label7.TabIndex = 0;
            label7.Text = "Low Stock Alerts ";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(label6);
            panel4.Controls.Add(lblTotalValue);
            panel4.Controls.Add(label5);
            panel4.Location = new Point(362, 9);
            panel4.Margin = new Padding(5, 5, 5, 5);
            panel4.Name = "panel4";
            panel4.Size = new Size(337, 148);
            panel4.TabIndex = 1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 48.22641F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Image = (Image)resources.GetObject("label6.Image");
            label6.Location = new Point(242, 26);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.Size = new Size(83, 92);
            label6.TabIndex = 3;
            label6.Text = "  ";
            // 
            // lblTotalValue
            // 
            lblTotalValue.AutoSize = true;
            lblTotalValue.Font = new Font("Microsoft Sans Serif", 12.22642F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalValue.ForeColor = Color.Green;
            lblTotalValue.Location = new Point(24, 100);
            lblTotalValue.Margin = new Padding(5, 0, 5, 0);
            lblTotalValue.Name = "lblTotalValue";
            lblTotalValue.Size = new Size(71, 25);
            lblTotalValue.TabIndex = 1;
            lblTotalValue.Text = "$0.00";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.White;
            label5.Font = new Font("Microsoft Sans Serif", 14.26415F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(17, 15);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(218, 29);
            label5.TabIndex = 0;
            label5.Text = "Total Stock Value";
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.Controls.Add(label4);
            panel3.Controls.Add(lblTotalItems);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(38, 9);
            panel3.Margin = new Padding(5, 5, 5, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(315, 148);
            panel3.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 48.22641F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Image = (Image)resources.GetObject("label4.Image");
            label4.Location = new Point(226, 15);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(83, 92);
            label4.TabIndex = 2;
            label4.Text = "  ";
            // 
            // lblTotalItems
            // 
            lblTotalItems.AutoSize = true;
            lblTotalItems.Font = new Font("Microsoft Sans Serif", 12.22642F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotalItems.ForeColor = Color.Blue;
            lblTotalItems.Location = new Point(24, 100);
            lblTotalItems.Margin = new Padding(5, 0, 5, 0);
            lblTotalItems.Name = "lblTotalItems";
            lblTotalItems.Size = new Size(88, 25);
            lblTotalItems.TabIndex = 1;
            lblTotalItems.Text = "0 items";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.White;
            label3.Font = new Font("Microsoft Sans Serif", 14.26415F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(17, 15);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(183, 29);
            label3.TabIndex = 0;
            label3.Text = "Total Products";
            // 
            // dvgInventory
            // 
            dvgInventory.BackgroundColor = Color.White;
            dvgInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgInventory.Columns.AddRange(new DataGridViewColumn[] { ProductID, productName, Category, price, StockQuantity, IsActive });
            dvgInventory.Dock = DockStyle.Fill;
            dvgInventory.Location = new Point(0, 309);
            dvgInventory.Margin = new Padding(5, 5, 5, 5);
            dvgInventory.Name = "dvgInventory";
            dvgInventory.RowHeadersWidth = 45;
            dvgInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dvgInventory.Size = new Size(1367, 460);
            dvgInventory.TabIndex = 2;
            // 
            // ProductID
            // 
            ProductID.DataPropertyName = "ProductID";
            ProductID.HeaderText = "Product ID";
            ProductID.MinimumWidth = 6;
            ProductID.Name = "ProductID";
            ProductID.Width = 110;
            // 
            // productName
            // 
            productName.DataPropertyName = "ProductName";
            productName.HeaderText = "Product Name";
            productName.MinimumWidth = 6;
            productName.Name = "productName";
            productName.Width = 110;
            // 
            // Category
            // 
            Category.DataPropertyName = "Category";
            Category.HeaderText = "Category";
            Category.MinimumWidth = 6;
            Category.Name = "Category";
            Category.Width = 110;
            // 
            // price
            // 
            price.DataPropertyName = "Price";
            price.HeaderText = "Price";
            price.MinimumWidth = 6;
            price.Name = "price";
            price.Width = 110;
            // 
            // StockQuantity
            // 
            StockQuantity.DataPropertyName = "StockQuantity";
            StockQuantity.HeaderText = "Stock Quantity";
            StockQuantity.MinimumWidth = 6;
            StockQuantity.Name = "StockQuantity";
            StockQuantity.Width = 110;
            // 
            // IsActive
            // 
            IsActive.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            IsActive.DataPropertyName = "IsActive";
            IsActive.HeaderText = "Is Active";
            IsActive.MinimumWidth = 6;
            IsActive.Name = "IsActive";
            // 
            // UC_InventoryView
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(dvgInventory);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(5, 5, 5, 5);
            Name = "UC_InventoryView";
            Size = new Size(1367, 769);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dvgInventory).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label lblLowStock;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblTotalValue;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblTotalItems;
        private System.Windows.Forms.DataGridView dvgInventory;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label6;
        private DataGridViewTextBoxColumn ProductID;
        private DataGridViewTextBoxColumn productName;
        private DataGridViewTextBoxColumn Category;
        private DataGridViewTextBoxColumn price;
        private DataGridViewTextBoxColumn StockQuantity;
        private DataGridViewTextBoxColumn IsActive;
        private ComboBox cmbCategory;
    }
}
