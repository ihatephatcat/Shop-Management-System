using System;
using System.Data;
using System.Windows.Forms;

namespace ProjectV2
{
    public partial class UC_Dashboard : UserControl
    {
        private DataAccess Da { get; set; }

        public UC_Dashboard()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            this.LoadDashboardData();
        }

        private void LoadDashboardData()
        {
            try
            {
                
                string gridQuery = "SELECT TOP 20 * FROM View_DashboardActivity ORDER BY Date DESC";

                var dt = this.Da.ExecuteQueryTable(gridQuery);

                
                dgvActivity.AutoGenerateColumns = false;

                

                if (dgvActivity.Columns.Contains("SKU ID"))
                    dgvActivity.Columns["SKU ID"].DataPropertyName = "ProductID";

                if (dgvActivity.Columns.Contains("Quantity"))
                    dgvActivity.Columns["Quantity"].DataPropertyName = "Quantity";

                if (dgvActivity.Columns.Contains("Product Name"))
                    dgvActivity.Columns["Product Name"].DataPropertyName = "ProductName";

                if (dgvActivity.Columns.Contains("Staff"))
                    dgvActivity.Columns["Staff"].DataPropertyName = "StaffName"; 

                if (dgvActivity.Columns.Contains("Price"))
                    dgvActivity.Columns["Price"].DataPropertyName = "UnitPrice";

                if (dgvActivity.Columns.Contains("Total Amount"))
                    dgvActivity.Columns["Total Amount"].DataPropertyName = "Subtotal";

                this.dgvActivity.DataSource = dt;

                
                UpdateCards();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void UpdateCards()
        {
            try
            {
                
                string today = DateTime.Now.ToString("yyyy-MM-dd");
                string revQuery = $"SELECT ISNULL(SUM(TotalAmount), 0) FROM Sales WHERE CAST(Date AS DATE) = '{today}'";
                var dtRev = this.Da.ExecuteQueryTable(revQuery);

                if (dtRev.Rows.Count > 0 && lblRevenue != null)
                {
                    lblRevenue.Text = "$" + Convert.ToDouble(dtRev.Rows[0][0]).ToString("N2");
                }

                
                string stockQuery = "SELECT COUNT(*) FROM Products WHERE StockQuantity < 10 AND IsActive = 1";
                var dtStock = this.Da.ExecuteQueryTable(stockQuery);

                if (dtStock.Rows.Count > 0 && lblCritical != null)
                {
                    lblCritical.Text = dtStock.Rows[0][0].ToString() + " items";
                }
            }
            catch { }
        }
    }
}