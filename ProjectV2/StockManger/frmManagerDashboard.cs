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
    public partial class frmManagerDashboard : Form
    {
        private DataAccess Da { get; set; }

        public frmManagerDashboard()
        {
            InitializeComponent();

            this.lblManager.Text = UserSession.UserName;
            this.Da = new DataAccess();
            this.LoadDashboardStats();
            this.LoadRecentActivity();
        }


        private void LoadRecentActivity()
        {
            try
            {
                
                var sql = "select top 20 ProductID , ProductName, ActivityType, Quantity, ActivityDate from ActivityLog order by ActivityDate desc;";
                var ds = this.Da.ExecuteQuery(sql);

                this.dgvRecentAcitivity.AutoGenerateColumns = false; 
                this.dgvRecentAcitivity.DataSource = ds.Tables[0];
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error loading activity: " + exc.Message);
            }
        }
        private void LoadDashboardStats()
        {
            try
            {
                
                var sqlCount = "select count(*) from Products where IsActive = 1;";
                var dtCount = this.Da.ExecuteQueryTable(sqlCount);

               
                this.lblProductCount.Text = dtCount.Rows[0][0].ToString();


                
                var sqlValue = "select sum(Price * StockQuantity) from Products where IsActive = 1;";
                var dtValue = this.Da.ExecuteQueryTable(sqlValue);

                if (dtValue.Rows.Count > 0 && !DBNull.Value.Equals(dtValue.Rows[0][0]))
                {
                    double value = Convert.ToDouble(dtValue.Rows[0][0]);
                    this.lblInventoryValueCount.Text = value.ToString() + "$";
                }
                else
                {
                    this.lblInventoryValueCount.Text = "0$";
                }


                var sqlLow = "select count(*) from Products where StockQuantity <= 20 and IsActive = 1;";
                var dtLow = this.Da.ExecuteQueryTable(sqlLow);

                
                this.lblLowStockCount.Text = dtLow.Rows[0][0].ToString();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error loading stats: " + exc.Message);
            }
        }

        private void btnAllProduct_Click(object sender, EventArgs e)
        {
            frmManagerProduct productScreen = new frmManagerProduct();
            productScreen.Show();
            this.Hide();
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            frmManagerLowStock lowStock = new frmManagerLowStock();
            lowStock.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            frmLogin loginScreen = new frmLogin();
            loginScreen.Show();
            this.Hide();
        }
    }
}