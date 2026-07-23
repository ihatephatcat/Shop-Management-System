using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjectV2
{
    public partial class frmStaffInvoice : Form
    {
        private DataAccess da;
        private frmLogin Login { get; set; }
        private string Id { get; set; }


        public frmStaffInvoice()
        {
            InitializeComponent();
            this.da = new DataAccess();

            this.DisplayGridView();

            this.dgvCart.ClearSelection();

            if (TotalPrice() > 0)
                this.lblPrice.Text = TotalPrice().ToString() + " TK";
            else
                this.lblPrice.Text = "0 TK";
        }
        public frmStaffInvoice(frmLogin login, string id, string customerID) : this()
        {
            this.Login = login;
            this.Id = id;

            if (customerID != null)
            {
                try
                {
                    var ds = this.da.GetDataTable("select * from CustomerInfo Where ID = '" + customerID + "';");

                    this.lblIDInfo.Text = ds.Tables[0].Rows[0][0].ToString().Trim();
                    this.lblNameInfo.Text = ds.Tables[0].Rows[0][1].ToString().Trim();
                    this.lblMobileNoInfo.Text = ds.Tables[0].Rows[0][2].ToString().Trim();
                }
                catch
                {
                    MessageBox.Show("Try again");
                }
            }
            else
            {
                this.lblIDInfo.Text = null;
                this.lblNameInfo.Text = null;
                this.lblMobileNoInfo.Text = null;
            }

            this.lblDateInfo.Text = DateTime.Today.ToString("dd-MMM-yyyy");
            this.lblTimeInfo.Text = DateTime.Now.ToString("hh:mm tt");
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
                MessageBox.Show(this, "Empty Cart!");
                return 0.0;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            try
            {
                this.da.ModifyDataTable("DELETE FROM Cart;");
            }
            catch
            {
                MessageBox.Show("Try again");
            }
            this.Close();
            new frmStaffDashboard(Login, Id).Show();
        }

        private void frmStaffInvoice_Load(object sender, EventArgs e)
        {
            dgvCart.ReadOnly = true;

            dgvCart.DefaultCellStyle.SelectionBackColor = dgvCart.DefaultCellStyle.BackColor;
            dgvCart.DefaultCellStyle.SelectionForeColor = dgvCart.DefaultCellStyle.ForeColor;

            dgvCart.EnableHeadersVisualStyles = false;
            dgvCart.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            dgvCart.ColumnHeadersDefaultCellStyle.Font = new Font(dgvCart.Font, FontStyle.Underline);

            dgvCart.ClearSelection();
        }
    }
}
