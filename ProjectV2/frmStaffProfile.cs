
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProjectV2
{
    public partial class frmStaffProfile : Form
    {
        private DataAccess da;
        private frmLogin Login { get; set; }
        private string ID { get; set; }

        DataSet ds;
        public frmStaffProfile()
        {
            InitializeComponent();
            this.da = new DataAccess();

        btnProfile.BackColor = Color.White;
            btnProfile.ForeColor = Color.Black;
        }

        

        public frmStaffProfile(frmLogin login, string id) : this()
        {
            this.Login = login;
            this.ID = id;

            try
            {
                ds = this.da.GetDataTable("Select * from Users where UserID = '" + id + "';");

                this.lblName.Text = ds.Tables[0].Rows[0][1].ToString().ToUpper();
                this.lblUserIDInfo.Text = ds.Tables[0].Rows[0][0].ToString();
                this.lblPasswordInfo.Text = "#######";
            }
            catch
            {
                MessageBox.Show(this, "Try Again!");
            }
        }

        private void btnLogOut_Click(object sender, EventArgs e)
        {
            try
            {
                this.Hide();
                this.Login.Show();
            }
            catch
            {
                this.Close();
                new frmLogin().Show();
            }
        }
        private void btnDashBoard_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmStaffDashboard(Login,ID).Show();
        }
        private void btnCustomer_Click(object sender, EventArgs e)
        {
            this.Hide();
            new frmStaffCustomers(Login,ID).Show();
        }

        private void cbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (this.cbShowPassword.Checked)
                this.lblPasswordInfo.Text = ds.Tables[0].Rows[0][2].ToString();
            else
                this.lblPasswordInfo.Text = "#######";
        }
    }

}
