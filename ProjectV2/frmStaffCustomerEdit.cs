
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
    public partial class frmStaffCustomerEdit : Form
    {
        private DataAccess da;
        private string customerId;
        private frmLogin Login {  get; set; }
        private string ID {  get; set; }
        
        public frmStaffCustomerEdit()
        {
            InitializeComponent();
            this.da = new DataAccess();
        }
        public frmStaffCustomerEdit(frmLogin login, string id, string customerId, string customerName, string mobileNumber) : this()
        {
            this.Login = login;
            this.ID = id;
            this.customerId = customerId;
            this.txtCustomerName.Text = customerName;
            this.txtMobileNumber.Text = mobileNumber;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtCustomerName.Clear();
            this.txtMobileNumber.Text = "01";
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
            new frmStaffCustomers(Login, ID).Show();
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            DialogResult shouldUpdate = MessageBox.Show("Are you sure to Upgrade?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Hand);

            if (shouldUpdate == DialogResult.No)
                return;

            var query = @"update CustomerInfo 
                        set CustomerName = '" + this.txtCustomerName.Text + @"', 
                        MobileNumber = '" + this.txtMobileNumber.Text + @"' 
                        where ID = '" + this.customerId + "';";
            try
            {
                this.da.ModifyDataTable(query);
                MessageBox.Show("Updated");
            }
            catch
            {
                MessageBox.Show("Try again");
            }
        }
        private void txtCustomerName_Leave(object sender, EventArgs e)
        {
            this.txtMobileNumber.Focus();
        }
    }
}
