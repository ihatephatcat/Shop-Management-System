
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
    public partial class frmStaffCustomerAddCustomer : Form
    {
        private DataAccess da;
        private frmLogin Login { get; set; }
        private string ID { get; set; }
        public frmStaffCustomerAddCustomer()
        {
            InitializeComponent();
            this.da = new DataAccess();
        }

        public frmStaffCustomerAddCustomer(frmLogin login, string id) : this()
        {
            this.Login = login;
            this.ID = id;
        }

        private string AutoIdGenerate()
        {
            try
            {
                DataSet ds = this.da.GetDataTable("select max(Id) from CustomerInfo");

                var oldId = ds.Tables[0].Rows[0][0].ToString();
                var split = oldId.Split("-");
                var tempId = Convert.ToInt32(split[1]);
                var newId = split[0] + "-" + (++tempId).ToString("d4");
                return newId;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Exception Detected!");
                return null;
            }
        }

        private void btnClear_MouseEnter(object sender, EventArgs e)
        {
            btnClear.BackColor = Color.Silver;
            btnClear.ForeColor = Color.Black;
        }
        private void btnClear_MouseLeave(object sender, EventArgs e)
        {
            btnClear.BackColor = Color.FromArgb(42, 47, 47);
            btnClear.ForeColor = Color.White;
        }
        private void btnAdd_MouseEnter(object sender, EventArgs e)
        {
            btnAdd.BackColor = Color.Silver;
            btnAdd.ForeColor = Color.Black;
        }
        private void btnAdd_MouseLeave(object sender, EventArgs e)
        {
            btnAdd.BackColor = Color.FromArgb(42, 47, 47);
            btnAdd.ForeColor = Color.White;
        }
        private void txtCustomerName_Leave(object sender, EventArgs e)
        {
            this.txtMobileNumber.Focus();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (this.txtCustomerName.Text == null || this.txtMobileNumber.Text == "01" || this.txtMobileNumber.Text == null)
            {
                MessageBox.Show("Empty CUSTOMER NAME or MOBILE NUMBER!");
            }
            else
            {
                bool isInt = int.TryParse(this.txtMobileNumber.Text, out int value);
                if (isInt == false || this.txtMobileNumber.Text.Length != 11)
                {
                    MessageBox.Show("Invalid MOBILE NUMBER", "Alert");

                }
                else
                {
                    try
                    {
                        string query = "insert into CustomerInfo values('" + AutoIdGenerate() + "', '" + this.txtCustomerName.Text + "', '" + this.txtMobileNumber.Text + "', '" + DateTime.Today.ToString("dd-MMM-yyyy") + "');";
                        this.da.ModifyDataTable(query);

                        this.Close();
                        new frmStaffCustomers(Login, ID).Show();
                    }

                    catch (Exception ex)
                    {
                        MessageBox.Show("Exception Detected!");
                    }
                }
            }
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

    }
}
