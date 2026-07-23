using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ProjectV2
{
    public partial class UC_ManageUsers : UserControl
    {
        private DataAccess Da { get; set; }

        public UC_ManageUsers()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.PopulateGridView();
        }

       
        private void PopulateGridView(string sql = "SELECT * FROM Users WHERE IsActive = 1")
        {
            var dt = this.Da.ExecuteQueryTable(sql);
            this.dgvUsers.AutoGenerateColumns = false;
            this.dgvUsers.DataSource = dt;

            
        }

        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!IsValid()) return;

                
                string sql = $"INSERT INTO Users (FullName, Password, Role, IsActive) VALUES ('{txtFullName.Text}', '{txtPassword.Text}', '{cmbRole.Text}', 1)";

                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("User Added Successfully!");
                    this.PopulateGridView();
                    this.ClearInputs();
                }
                else
                {
                    MessageBox.Show("Failed to add user.");
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

      
        private void btnEdit_Click(object sender, EventArgs e)
        {
          
            if (string.IsNullOrEmpty(lblUserID.Text) && this.dgvUsers.SelectedRows.Count > 0)
            {
                lblUserID.Text = this.dgvUsers.SelectedRows[0].Cells[0].Value.ToString(); 
                txtFullName.Text = this.dgvUsers.SelectedRows[0].Cells[1].Value.ToString(); 
                
                cmbRole.Text = this.dgvUsers.SelectedRows[0].Cells[3].Value.ToString(); 

                MessageBox.Show("Data Loaded. Edit the fields and click 'Edit Selected' again to save.");
                return;
            }

            
            try
            {
                if (!IsValid()) return;

                string sql = $"UPDATE Users SET FullName = '{txtFullName.Text}', Password = '{txtPassword.Text}', Role = '{cmbRole.Text}' WHERE UserID = {lblUserID.Text}";

                int count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("User Updated Successfully!");
                    this.PopulateGridView();
                    this.ClearInputs();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvUsers.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a user first.");
                    return;
                }

                string id = this.dgvUsers.SelectedRows[0].Cells[0].Value.ToString();

                if (MessageBox.Show("Are you sure?", "Deactivate", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string sql = $"UPDATE Users SET IsActive = 0 WHERE UserID = {id}";
                    this.Da.ExecuteDMLQuery(sql);
                    this.PopulateGridView();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

      
        private void ClearInputs()
        {
            txtFullName.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
            lblUserID.Text = "Auto";
            btnAdd.Text = "Add New User";
        }

        
        private bool IsValid()
        {
            if (string.IsNullOrEmpty(txtFullName.Text) || string.IsNullOrEmpty(txtPassword.Text) || string.IsNullOrEmpty(cmbRole.Text))
            {
                MessageBox.Show("Please fill all fields first.");
                return false;
            }
            return true;
        }

        private void txtSearchUser_TextChanged(object sender, EventArgs e)
        {
            string sql = $"SELECT * FROM Users WHERE FullName LIKE '%{txtSearchUser.Text}%' AND IsActive = 1";
            this.PopulateGridView(sql);
        }
    }
}