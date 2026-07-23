
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjectV2
{
    public partial class frmStaffCart : Form
    {
        private DataAccess da;
        private frmLogin Login { get; set; }
        private frmStaffDashboard Dashboard { get; set; }
        private string ID { get; set; }
        private string CustomerID { get; set; }


        public frmStaffCart()
        {
            InitializeComponent();
            da = new DataAccess();
            this.DisplayGridView();

            if (TotalPrice() > 0)
                this.lblPrice.Text = TotalPrice().ToString() + " TK";
            else
                this.lblPrice.Text = "0 TK";
        }
        public frmStaffCart(frmLogin login, frmStaffDashboard frmDB, string id, string customerId) : this()
        {
            this.Login = login;
            this.ID = id;
            this.CustomerID = customerId;
            this.Dashboard = frmDB;
        }

        private void DisplayGridView(string query = "Select * from Cart;")
        {
            var ds = this.da.GetDataTable(query);
            this.dgvCart.DataSource = ds.Tables[0];
        }
        private double TotalPrice()
        {
            try
            {
                var ds = this.da.GetDataTable("SELECT SUM(Price * Quantity) AS TotalPrice FROM Cart;");
                double total = Convert.ToDouble(ds.Tables[0].Rows[0][0].ToString());

                return total;
            }
            catch
            {
                //MessageBox.Show(this, "Empty Cart!");
                return 0.0;
            }
        }


        private void frmStaffCart_Load(object sender, EventArgs e)
        {
            this.dgvCart.ClearSelection();
        }
        private void dgvCart_Click(object sender, EventArgs e)
        {
            this.lblProductSkuQuantity.Text = dgvCart.CurrentRow.Cells[0].Value.ToString();
            this.lblProductSkuRemove.Text = dgvCart.CurrentRow.Cells[0].Value.ToString();
            this.txtQuantity.Text = dgvCart.CurrentRow.Cells[2].Value.ToString();
        }


        private void btnOkay_Click(object sender, EventArgs e)
        {
            if (this.lblProductSkuQuantity.Text == "PRODUCT SKU")
            {
                MessageBox.Show("please Select a Row First!");
                this.txtQuantity.Clear();
                return;
            }

            int quantity;
            if (!int.TryParse(this.txtQuantity.Text, out quantity))
            {
                MessageBox.Show("please Enter a valid integer quantity!");
                this.txtQuantity.Clear();
                return;
            }

            if (quantity < 1)
            {
                MessageBox.Show("please Enter a valid integer quantity!");
                this.txtQuantity.Clear();
                return;
            }

            try
            {
                int id = Convert.ToInt32(this.lblProductSkuQuantity.Text.Trim());
                DataSet ds = this.da.GetDataTable("Select * from Products where ProductID = " + id + ";");

                int currentProductStock = Convert.ToInt32(ds.Tables[0].Rows[0][4].ToString());
                int cartQuantity = Convert.ToInt32(dgvCart.CurrentRow.Cells[2].Value.ToString());

                if (quantity > currentProductStock)
                {
                    MessageBox.Show("Insufficient Stock! Your current Stock of " + ds.Tables[0].Rows[0][1].ToString().ToUpper() + " is " + currentProductStock);
                    return;
                }

                int stock;

                if (quantity < cartQuantity)
                    stock = currentProductStock + (cartQuantity - quantity);
                else
                    stock = currentProductStock + (quantity - cartQuantity);

                this.da.ModifyDataTable("update Products set StockQuantity = " + stock + " where ProductID = " + id + ";");

                this.da.ModifyDataTable("update Cart set Quantity = " + quantity + " where ProductID = " + id + ";");
                this.DisplayGridView();

                this.lblPrice.Text = TotalPrice().ToString() + " TK";
                this.lblProductSkuQuantity.Text = "PRODUCT SKU";
                this.txtQuantity.Text = null;
                this.dgvCart.ClearSelection();
            }
            catch
            {
                MessageBox.Show("Try again");
            }
        }
        private void btmRemove_Click(object sender, EventArgs e)
        {
            if (this.lblProductSkuRemove.Text == "PRODUCT SKU")
            {
                MessageBox.Show("please Select a Product First!");
                return;
            }

            DialogResult shouldDelete = MessageBox.Show(@"Are you sure to remove "
                                                        + dgvCart.CurrentRow.Cells[1].Value.ToString().ToUpper() +
                                                        @" from your Customer List?", "Alert", MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (shouldDelete == DialogResult.No)
                return;

            try
            {
                int id = Convert.ToInt32(this.lblProductSkuRemove.Text.Trim());

                DataSet ds = this.da.GetDataTable("Select * from Products where ProductID = " + id + ";");

                int quantity = Convert.ToInt32(this.dgvCart.CurrentRow.Cells[2].Value.ToString()) + Convert.ToInt32(ds.Tables[0].Rows[0][4].ToString());

                this.da.ModifyDataTable("update Products set StockQuantity = " + quantity + " where ProductID = " + id + ";");

                this.da.ModifyDataTable("DELETE FROM Cart where ProductID = " + id + ";");
                this.DisplayGridView();

                this.lblPrice.Text = TotalPrice().ToString() + " TK";
                this.lblProductSkuRemove.Text = "PRODUCT SKU";
                this.txtQuantity.Text = null;
                this.dgvCart.ClearSelection();
            }
            catch
            {
                MessageBox.Show("Try Again!");
            }
        }
        private void btnConfirm_Click(object sender, EventArgs e)
        {


            this.Close();
            new frmStaffInvoice(Login, ID, CustomerID).Show();

            var ds = this.da.GetDataTable("select * from Cart;");

            int rowCount = Convert.ToInt32(ds.Tables[0].Rows.Count.ToString());

            int i = 0;
            while (i < rowCount)
            {

                //int prodID = Convert.ToInt32(ds.Tables[0].Rows[i][0].ToString().Trim());
                int prodID = Convert.ToInt32(ds.Tables[0].Rows[i][0].ToString().Trim());
                string prodName = ds.Tables[0].Rows[i][1].ToString().Trim();
                int qty = Convert.ToInt32(ds.Tables[0].Rows[i][2].ToString().Trim());

                this.InsertActivityLog(prodID, prodName, qty, "Sold");
                i++;
            }

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void InsertActivityLog(int prodID, string prodName, int qty, string activityType)
        {
            try
            {

                string currentDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                var sql = @"INSERT INTO ActivityLog (ProductID, ProductName, ActivityType, Quantity, ActivityDate) 
                      VALUES (" + prodID + ", '" + prodName + "', '" + activityType + "', " + qty + ", '" + currentDate + "');";

                this.da.ModifyDataTable(sql);
            }
            catch (Exception exc)
            {
                MessageBox.Show("Logging Error: " + exc.Message);
            }
        }

    }
}
