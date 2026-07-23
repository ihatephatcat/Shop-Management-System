using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectV2
{
    public partial class UC_InventoryView : UserControl
    {
        private DataAccess Da { get; set; }

        public UC_InventoryView()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            this.LoadCategories();
            this.PopulateGrid();
        }

        private void LoadCategories()
        {
            
            string query = "SELECT DISTINCT Category FROM Products WHERE IsActive = 1";
            var dt = this.Da.ExecuteQueryTable(query);

            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("All Categories");

            foreach (DataRow row in dt.Rows)
            {
                cmbCategory.Items.Add(row["Category"].ToString());
            }
            cmbCategory.SelectedIndex = 0;
        }

        private void PopulateGrid()
        {
            try
            {
                string query = @"
                    SELECT 
                        ProductID, 
                        ProductName, 
                        Category, 
                        Price, 
                        StockQuantity, 
                        CASE WHEN IsActive = 1 THEN 'Available' ELSE 'Unavailable' END as StatusText
                    FROM Products 
                    WHERE IsActive = 1";

                
                if (!string.IsNullOrEmpty(txtSearch.Text))
                {
                    query += " AND ProductName LIKE '%" + txtSearch.Text + "%'";
                }

               
                if (cmbCategory.SelectedIndex > 0)
                {
                    query += " AND Category = '" + cmbCategory.Text + "'";
                }

                var dt = this.Da.ExecuteQueryTable(query);

                this.dvgInventory.AutoGenerateColumns = false;

                
                if (this.dvgInventory.Columns.Contains("ID"))
                    this.dvgInventory.Columns["ID"].DataPropertyName = "ProductID";

                if (this.dvgInventory.Columns.Contains("productName"))
                    this.dvgInventory.Columns["productName"].DataPropertyName = "ProductName";

                if (this.dvgInventory.Columns.Contains("Category"))
                    this.dvgInventory.Columns["Category"].DataPropertyName = "Category";

                if (this.dvgInventory.Columns.Contains("price"))
                    this.dvgInventory.Columns["price"].DataPropertyName = "Price";

                if (this.dvgInventory.Columns.Contains("InStock"))
                    this.dvgInventory.Columns["InStock"].DataPropertyName = "StockQuantity";
                else if (this.dvgInventory.Columns.Contains("StockQuantity"))
                    this.dvgInventory.Columns["StockQuantity"].DataPropertyName = "StockQuantity";

                if (this.dvgInventory.Columns.Contains("Status"))
                    this.dvgInventory.Columns["Status"].DataPropertyName = "StatusText";

                this.dvgInventory.DataSource = dt;

                
                this.CalculateDashboardStats(dt);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void CalculateDashboardStats(DataTable dt)
        {
           
            lblTotalItems.Text = dt.Rows.Count.ToString() + " items";

           
            decimal totalValue = 0;
            int lowStockCount = 0;

            foreach (DataRow row in dt.Rows)
            {
                decimal price = Convert.ToDecimal(row["Price"]);
                int quantity = Convert.ToInt32(row["StockQuantity"]);

                totalValue += price * quantity;

                
                if (quantity < 20)
                {
                    lowStockCount++;
                }
            }

            
            lblTotalValue.Text = "$" + totalValue.ToString("N2");
            lblLowStock.Text = lowStockCount.ToString() + " Needed";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            this.PopulateGrid();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.PopulateGrid();
        }

        
    }
}