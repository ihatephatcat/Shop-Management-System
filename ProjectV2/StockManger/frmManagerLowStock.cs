using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectV2
{
    public partial class frmManagerLowStock : Form
    {
        private DataAccess Da { get; set; }
        private string SelectedProductID { get; set; } = "";

        public frmManagerLowStock()
        {
            InitializeComponent();
            this.Da = new DataAccess();


            this.lblManager.Text = UserSession.UserName;

            this.dgvLowStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvLowStock.MultiSelect = false;

            this.PopulateLowStockGrid();
        }

        private void PopulateLowStockGrid()
        {
            try
            {

                var sql = @"select ProductID, ProductName, StockQuantity, 
                            CASE 
                                WHEN StockQuantity < 5 THEN 'CRITICAL'
                                ELSE 'Low'
                            END as StatusText 
                            from Products 
                            where StockQuantity <= 20 and IsActive = 1;";

                var ds = this.Da.ExecuteQuery(sql);

                this.dgvLowStock.AutoGenerateColumns = false;
                this.dgvLowStock.DataSource = ds.Tables[0];
                this.dgvLowStock.ClearSelection();

                int count = ds.Tables[0].Rows.Count;
                this.lblHeaderTitle.Text = "Stock Alerts: " + count + " items need attention";


                this.txtRestockQty.Clear();
                this.SelectedProductID = "";
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void dgvLowStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex < 0) return;


            this.SelectedProductID = this.dgvLowStock.Rows[e.RowIndex].Cells[0].Value.ToString();

            string prodName = this.dgvLowStock.Rows[e.RowIndex].Cells[1].Value.ToString();
            MessageBox.Show("Selected: " + prodName);
        }

        private void btnRestock_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(this.SelectedProductID))
                {
                    MessageBox.Show("Please select a product from the list first.");
                    return;
                }


                int qtyToAdd;
                if (!int.TryParse(this.txtRestockQty.Text, out qtyToAdd) || qtyToAdd <= 0)
                {
                    MessageBox.Show("Please enter a valid quantity (greater than 0).");
                    return;
                }


                var sql = "update Products set StockQuantity = StockQuantity + " + qtyToAdd + " where ProductID = " + this.SelectedProductID;
                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {

                    this.Da.InsertActivityLog(this.SelectedProductID, qtyToAdd, "Restock");


                    MessageBox.Show("Stock updated and logged successfully!");
                    this.PopulateLowStockGrid();
                }
                else
                {
                    MessageBox.Show("Update failed. Product ID might be missing.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }


        private void btnDashboard_Click(object sender, EventArgs e)
        {
            frmManagerDashboard dashboard = new frmManagerDashboard();
            dashboard.Show();
            this.Hide();
        }

        private void btnAllProduct_Click(object sender, EventArgs e)
        {
            frmManagerProduct productPage = new frmManagerProduct();
            productPage.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Hide();
        }
    }
}