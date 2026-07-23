
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace ProjectV2
{
    public partial class frmStaffDashboard : Form
    {
        private DataAccess da;
        private frmLogin Login { get; set; }
        private string ID { get; set; }
        private string CustomerID { get; set; }

        public frmStaffDashboard()
        {
            InitializeComponent();
            this.da = new DataAccess();

            this.DisplayGridView();

            btnDashBoard.BackColor = Color.White;
            btnDashBoard.ForeColor = Color.Black;

            this.pnlCustomerIdDetails.Visible = false;
            this.lblAddedToCurt.Visible = false;
            this.pnlCustomerIdDetails.Visible = false;

            //this.ModifyDataTable("DELETE FROM Cart;");
        }
        public frmStaffDashboard(frmLogin login, string id) : this()
        {
            this.Login = login;
            this.ID = id;
        }
        public frmStaffDashboard(frmLogin login, string id, string customerId, string customerName) : this()
        {
            this.Login = login;
            this.ID = id;
            pnlCustomerIdDetails.Visible = true;
            this.lblCustomerName.Text = customerName;
            this.lblCustomerIdShow.Text = customerId;
            this.CustomerID = customerId;
        }

        private void DisplayGridView(string query = "Select * from Products;")
        {
            var ds = this.da.GetDataTable(query);
            this.dgvDashBoard.DataSource = ds.Tables[0];
        }

        private void txtSearchProduct_Enter(object sender, EventArgs e)
        {
            if (txtSearchProduct.Text == "Search product by SQ")
            {
                txtSearchProduct.Text = "";
                txtSearchProduct.ForeColor = Color.Black;
            }
        }
        private void txtSearchProduct_Leave(object sender, EventArgs e)
        {
            if (txtSearchProduct.Text == "")
            {
                txtSearchProduct.Text = "Search product by SQ";
                txtSearchProduct.ForeColor = Color.Silver;
            }
        }
        private void btnConfirm_MouseEnter(object sender, EventArgs e)
        {
            btnConfirm.BackColor = Color.Silver;
            btnConfirm.ForeColor = Color.Black;
        }
        private void btnConfirm_MouseLeave(object sender, EventArgs e)
        {
            btnConfirm.BackColor = Color.FromArgb(42, 47, 47);
            btnConfirm.ForeColor = Color.White;
        }
        private void btnViewCart_MouseEnter(object sender, EventArgs e)
        {
            btnViewCart.BackColor = Color.Silver;
            btnViewCart.ForeColor = Color.Black;
        }
        private void btnViewCart_MouseLeave(object sender, EventArgs e)
        {
            btnViewCart.BackColor = Color.FromArgb(42, 47, 47);
            btnViewCart.ForeColor = Color.White;
        }
        private void btnAddToCart_MouseEnter(object sender, EventArgs e)
        {
            btnAddToCart.BackColor = Color.Silver;
            btnAddToCart.ForeColor = Color.Black;
        }
        private void btnAddToCart_MouseLeave(object sender, EventArgs e)
        {
            btnAddToCart.BackColor = Color.FromArgb(55, 0, 0);
            btnAddToCart.ForeColor = Color.White;
        }
        private void txtProductSq_Enter(object sender, EventArgs e)
        {
            if (txtProductSq.Text != null)
            {
                txtProductSq.Text = null;
                txtProductSq.ForeColor = Color.Black;
            }
        }
        private void txtProductSq_Leave(object sender, EventArgs e)
        {
            if (txtProductSq.Text == null)
            {
                this.txtProductSq.Text = " SQ";
                this.txtProductSq.ForeColor = Color.Silver;
            }
        }
        private void txtProductQuantity_Enter(object sender, EventArgs e)
        {
            if (txtProductQuantity.Text != null)
            {
                txtProductQuantity.Text = null;
                txtProductQuantity.ForeColor = Color.Black;
                txtProductSq.ForeColor = Color.Black;
            }
        }
        private void txtProductQuantity_Leave(object sender, EventArgs e)
        {
            if (txtProductQuantity.Text == null)
            {
                txtProductQuantity.Text = " Quantity";
                txtProductQuantity.ForeColor = Color.Silver;
            }
        }
        private void txtCustomerId_Enter(object sender, EventArgs e)
        {
            if (txtCustomerId.Text == "  ID")
            {
                txtCustomerId.Text = "";
                txtCustomerId.ForeColor = Color.Black;
            }
        }
        private void txtCustomerId_Leave(object sender, EventArgs e)
        {
            if (txtCustomerId.Text == "")
            {
                txtCustomerId.Text = "  ID";
                txtCustomerId.ForeColor = Color.Silver;
            }
        }
        private void timerAddedToCart_Tick(object sender, EventArgs e)
        {
            timerAddedToCart.Stop();
            lblAddedToCurt.Visible = false;
        }


        private void btnAddToCart_Click(object sender, EventArgs e)
        {
            if (pnlCustomerIdDetails.Visible != true)
            {
                DialogResult addID = MessageBox.Show("CUSTOMER ID is empty! Do you want to Add Customer ID ? ", "Alert",
                                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);

                if (addID == DialogResult.Yes)
                {
                    this.txtCustomerId.Focus();
                    return;
                }
            }

            if (txtProductSq.Text == " SQ" || txtProductQuantity.Text == " Quantity" || txtProductSq.Text == null || txtProductQuantity.Text == null)
            {
                MessageBox.Show("PRODUCT SQ or PRODUCT QUANTITY is empty!");
                return;
            }

            int stockTxtBox;
            if (!int.TryParse(this.txtProductQuantity.Text, out stockTxtBox))
            {
                MessageBox.Show("please Enter a valid integer quantity!");
                this.txtProductQuantity.Clear();
                this.txtProductQuantity.Focus();
                return;
            }

            int stockCurrentProduct = Convert.ToInt32(this.dgvDashBoard.CurrentRow.Cells[4].Value.ToString());

            if (stockTxtBox > stockCurrentProduct)
            {
                MessageBox.Show("Excedding Stock", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.txtProductQuantity.Clear();
                return;
            }
            else if (0 > stockTxtBox)
            {
                MessageBox.Show("Invalid Quantity", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtProductQuantity.Clear();
                return;
            }

            try
            {
                int purchasedQuantity = stockCurrentProduct - stockTxtBox;
                var query = "update Products set StockQuantity = " + purchasedQuantity + " where ProductID = " + Convert.ToInt32(this.txtProductSq.Text.Trim()) + ";";
                this.da.ModifyDataTable(query);
                this.DisplayGridView();


                DataSet ds = this.da.GetDataTable("select * from Products Where ProductID = " + Convert.ToInt32(this.txtProductSq.Text.Trim()) + ";");

                int id = Convert.ToInt32(ds.Tables[0].Rows[0][0].ToString().Trim());
                string name = ds.Tables[0].Rows[0][1].ToString().Trim();
                int stock = Convert.ToInt32(this.txtProductQuantity.Text.Trim());
                var price = Convert.ToDecimal(ds.Tables[0].Rows[0][3].ToString().Trim());

                DataSet dsCart = this.da.GetDataTable("select * from Cart Where ProductID = " + id + ";");

                //MessageBox.Show(dsCart.Tables[0].Rows.Count.ToString());

                if (dsCart.Tables[0].Rows.Count != 0)
                {
                    int totalQuantity = stock + Convert.ToInt32(dsCart.Tables[0].Rows[0][2].ToString().Trim());
                    this.da.ModifyDataTable("update Cart set Quantity = " + totalQuantity + " where ProductID = " + id + ";");
                }
                else
                { this.da.ModifyDataTable("INSERT INTO Cart VALUES (" + id + ", '" + name + "', " + stock + ", " + price + ");"); }

                this.dgvDashBoard.ClearSelection();

                this.txtProductSq.Text = " SKU";
                this.txtProductQuantity.Text = " Quantity";
                this.txtProductSq.ForeColor = Color.Silver;
                this.txtProductQuantity.ForeColor = Color.Silver;

                lblAddedToCurt.Visible = true;
                timerAddedToCart.Stop(); // reset if clicked again
                timerAddedToCart.Start();
            }


            catch
            {
                MessageBox.Show("Try again!!");
            }
        }
        private void btnCustomerId_Click(object sender, EventArgs e)
        {
            if (txtCustomerId.Text == null)
            {
                MessageBox.Show("Enter Id First");
            }

            else if (txtCustomerId.Text != null)
            {
                try
                {
                    var query = "select * from CustomerInfo Where ID = '" + this.txtCustomerId.Text + "';";
                    var ds = this.da.GetDataTable(query);

                    this.lblCustomerIdShow.Text = ds.Tables[0].Rows[0][0].ToString();
                    this.lblCustomerName.Text = ds.Tables[0].Rows[0][1].ToString();
                    this.pnlCustomerIdDetails.Visible = true;
                }
                catch
                {
                    DialogResult createAccount = MessageBox.Show("ID not found! What to create a NEW CUSTOMER ACCOUNT?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (createAccount != DialogResult.Yes)
                        return;

                    else
                    {
                        this.Close();
                        new frmStaffCustomerAddCustomer(Login, ID).Show();
                    }
                }
            }

            else
            {
                pnlCustomerIdDetails.Visible = true;
                lblCustomerName.Text = txtCustomerId.Text;
            }
        }
        private void btnLogOut_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
                this.Login.Show();
                //Application.Exit();
            }
            catch
            {
                this.Close();
                new frmLogin().Show();
            }
        }
        private void btnProfile_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmStaffProfile(Login, ID).Show();
        }
        private void btnCustomer_Click(object sender, EventArgs e)
        {

            this.Hide();
            new frmStaffCustomers(Login, ID).Show();
        }
        private void dgvDashBoard_Click(object sender, EventArgs e)
        {
            this.txtProductSq.Text = this.dgvDashBoard.CurrentRow.Cells[0].Value.ToString();
            this.txtProductSq.ForeColor = Color.Black;
            this.txtProductQuantity.ForeColor = Color.Silver;
            this.txtProductQuantity.Text = " Quantity";
        }

        private void frmStaffDashboard_Load(object sender, EventArgs e)
        {
            this.dgvDashBoard.ClearSelection();
            this.dgvDashBoard.Columns["IsActive"].Visible = false;
        }

        private void btnViewCart_Click(object sender, EventArgs e)
        {
            new frmStaffCart(Login, this, ID, CustomerID).Show();
        }
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            this.Close();
            new frmStaffInvoice(Login, ID, this.lblCustomerId.Text.Trim()).Show();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            this.DisplayGridView();
        }

        private void txtSearchProduct_TextChanged(object sender, EventArgs e)
        {
            string query;


            query = "select* from Products where ProductID like '" + this.txtSearchProduct.Text + "%';";


            try
            {
                this.DisplayGridView(query);
            }
            catch
            {
                MessageBox.Show("Try again");
            }
        }

        private void btnSearchProduct_Click(object sender, EventArgs e)
        {
            this.txtSearchProduct.Focus();
        }
    }
}
