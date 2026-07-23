using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ProjectV2
{
    public partial class frmLogin : Form
    {
        private DataAccess da;
        public frmLogin()
        {
            InitializeComponent();
            da = new DataAccess();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {

            string query = "select * from Users where UserID = '" + txtUserID.Text + "' and Password = '" + txtPassword.Text + "'";
            SqlCommand com = new SqlCommand(query, da.Sqlcon);

            SqlDataAdapter sda = new SqlDataAdapter(com);

            DataSet ds = new DataSet();
            sda.Fill(ds);


            if (ds.Tables[0].Rows.Count == 1)
            {
                this.Hide();


                string loggedInName = ds.Tables[0].Rows[0]["FullName"].ToString();

                UserSession.UserName = loggedInName;

                if (ds.Tables[0].Rows[0][3].ToString() == "StockManager")
                {
                    new frmManagerDashboard().Show();
                    this.txtPassword.Clear();
                }
                else if (ds.Tables[0].Rows[0][3].ToString() == "Admin")
                {
                    new frmAdminMain().Show();
                    this.txtPassword.Clear();
                }
                else
                {
                    string id = this.txtUserID.Text.Trim();
                    new frmStaffProfile(this, id).Show();
                    this.txtPassword.Clear();
                }
            }
            else
            {
                MessageBox.Show("Invalid User!");
            }

            da.Sqlcon.Close();
        }

        private void txtUserID_TextChanged(object sender, EventArgs e)
        {

        }

    }
    }