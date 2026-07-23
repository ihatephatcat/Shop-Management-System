
using Microsoft.Data.SqlClient;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjectV2
{
    public partial class frmStaffCustomers : Form
    {
        private DataAccess da;
        private frmLogin Login {  get; set; }
        private string ID { get; set; }
        private DataSet ds;

        public frmStaffCustomers()
        {
            InitializeComponent();
            this.da = new DataAccess();

            btnCustomer.BackColor = Color.White;
            btnCustomer.ForeColor = Color.Black;

            this.DisplayGridView();
        }
        public frmStaffCustomers(frmLogin login, string id) : this()
        {
            this.Login = login;
            this.ID = id;
        }


        private void DisplayGridView(string query = "Select * from CustomerInfo;")
        {
            var ds = this.da.GetDataTable(query);
            this.dgvCustomer.DataSource = ds.Tables[0];
        }

        private void frmStaffCustomers_Load(object sender, EventArgs e)
        {
            this.dgvCustomer.ClearSelection();
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmStaffProfile(Login,ID).Show();
        }
        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmStaffDashboard(Login, ID).Show();
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Login.Show();
        }
        private void btnAddNewCustomer_Click(object sender, EventArgs e)
        {
            this.Close();
            new frmStaffCustomerAddCustomer(Login, ID).Show();
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (this.dgvCustomer.SelectedRows.Count < 1)
                MessageBox.Show("Select a Row Frist!");

            var id = this.dgvCustomer.CurrentRow.Cells[0].Value.ToString();
            var title = this.dgvCustomer.CurrentRow.Cells[1].Value.ToString();

            DialogResult shouldDelete = MessageBox.Show("Are you sure to delete " + title.ToUpper() + " from your Customer List?", @"
                                                         Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (shouldDelete == DialogResult.No)
                return;

            try
            {
                this.da.ModifyDataTable("delete from CustomerInfo Where ID = '" + id + "';");
                this.DisplayGridView();
            }
            catch
            {
                MessageBox.Show("Try again");
            }
        }


        private void txtSearchCustomer_TextChanged(object sender, EventArgs e)
        {
            string query;

            if (this.cmbSearchBy.Text == "ID")
            {
                query = "select* from CustomerInfo where ID like '" + this.txtSearchCustomer.Text + "%';";
            }

            else if (this.cmbSearchBy.Text == "Mobile Number")
            {
                query = "select* from CustomerInfo where MobileNumber like '" + this.txtSearchCustomer.Text + "%';";
            }

            else
            {
                query = "select* from CustomerInfo where CustomerName like '" + this.txtSearchCustomer.Text + "%';";
            }

            try
            {
                this.DisplayGridView(query);
            }
            catch
            {
                MessageBox.Show("Try again");
            }
        }
        private void txtSearchCustomer_Enter(object sender, EventArgs e)
        {
            if (this.txtSearchCustomer.Text == "Search Customer")
            {
                this.txtSearchCustomer.Text = null;
                this.txtSearchCustomer.ForeColor = Color.Black;
            }
        }


        private void btnEdit_Click(object sender, EventArgs e)
        {
            var customerId = this.dgvCustomer.CurrentRow.Cells[0].Value.ToString();
            var customerName = this.dgvCustomer.CurrentRow.Cells[1].Value.ToString();
            var mobileNumber = this.dgvCustomer.CurrentRow.Cells[2].Value.ToString();

            this.Hide();
            new frmStaffCustomerEdit(Login, ID, customerId, customerName, mobileNumber).Show();
        }

        private void cmbSearchBy_Click(object sender, EventArgs e)
        {
            this.lblSelectCategory.Visible = false;
        }

        private void dgvCustomer_DoubleClick(object sender, EventArgs e)
        {
            string id = this.dgvCustomer.CurrentRow.Cells[0].Value.ToString().Trim();
            string name = this.dgvCustomer.CurrentRow.Cells[1].Value.ToString().Trim();
            this.Close();
            new frmStaffDashboard(Login, ID, id, name).Show();
        }
    }
}
