using ProjectV2;
using System;
using System.Windows.Forms;


namespace ProjectV2
{
    public partial class frmAdminMain : Form
    {
        public frmAdminMain()
        {
            InitializeComponent();
            UC_Dashboard dashboardPage = new UC_Dashboard();
            AddUserControl(dashboardPage);
        }


        private void AddUserControl(UserControl userControl)
        {
            userControl.Dock = DockStyle.Fill;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(userControl);
            userControl.BringToFront();
        }


        private void btnDashboard_Click(object sender, EventArgs e)
        {
            UC_Dashboard dashboardPage = new UC_Dashboard();
            AddUserControl(dashboardPage);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            UC_ManageUsers userPage = new UC_ManageUsers();
            AddUserControl(userPage);
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            UC_InventoryView uc = new UC_InventoryView();
            AddUserControl(uc);
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            
            this.Hide();

            
            frmLogin login = new frmLogin();
            login.ShowDialog();

            
            this.Close();
        }
    }
}