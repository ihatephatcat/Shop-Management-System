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
    public partial class frmManagerProduct : Form
    {
        private DataAccess Da { get; set; }

        public frmManagerProduct()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            
            this.lblManager.Text = UserSession.UserName;
            this.dgvProducts.DataBindingComplete += new DataGridViewBindingCompleteEventHandler(this.RemoveSelection);
            this.LoadCategoryFilter();
            this.PopulateGridView();
            this.AutoIdGenerate();
        }

        private void PopulateGridView(string sql = "select * from Products where IsActive = 1;")
        {
            //this.dgvProducts.ClearSelection();
            //this.dgvProducts.CurrentCell = null;
            var ds = this.Da.ExecuteQuery(sql);

            this.dgvProducts.AutoGenerateColumns = false;
            this.dgvProducts.DataSource = ds.Tables[0];
            
        }

        private void ClearAll()
        {
            this.txtID.Clear();
            this.txtName.Clear();
            this.cmbCategory.SelectedIndex = -1;
            this.txtPrice.Clear();
            this.txtStock.Clear();
            this.txtSearch.Clear();

            
            this.cmbFilterCategory.SelectedIndex = -1;
            this.cmbFilterCategory.Text = "";

            this.PopulateGridView();
            this.dgvProducts.ClearSelection();

            
            this.AutoIdGenerate();
        }

        private void LoadCategoryFilter()
        {
            var sql = "select distinct Category from Products;";
            var dt = this.Da.ExecuteQueryTable(sql);

            this.cmbFilterCategory.DataSource = dt;
            this.cmbFilterCategory.DisplayMember = "Category";
            this.cmbFilterCategory.ValueMember = "Category";

            this.cmbFilterCategory.SelectedIndex = -1;
            this.cmbFilterCategory.Text = "";
        }

        private bool IsValidToSave()
        {
            
            if (string.IsNullOrEmpty(this.txtID.Text) || string.IsNullOrEmpty(this.txtName.Text) ||
                string.IsNullOrEmpty(this.txtPrice.Text) || string.IsNullOrEmpty(this.txtStock.Text) ||
                string.IsNullOrEmpty(this.cmbCategory.Text))
            {
                return false;
            }

            
            double price;
            int qty;
            bool isPriceValid = double.TryParse(this.txtPrice.Text, out price);
            bool isQtyValid = int.TryParse(this.txtStock.Text, out qty);

            if (!isPriceValid || price < 0)
            {
                MessageBox.Show("Price must be a valid positive number.");
                return false;
            }

            if (!isQtyValid || qty < 0)
            {
                MessageBox.Show("Stock Quantity must be a valid positive whole number.");
                return false;
            }

            return true;
        }

        private void btnAddNew_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the fields with valid data.");
                    return;
                }

                
                var checkSql = "select * from Products where ProductName = '" + this.txtName.Text + "';";
                var dt = this.Da.ExecuteQueryTable(checkSql);

                
                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("A product with this name already exists. Please choose a different name.", "Duplicate Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                
                var sql = "insert into Products (ProductName, Category, Price, StockQuantity, IsActive) " +
                          "values ('" + this.txtName.Text + "', '" + this.cmbCategory.Text + "', " + this.txtPrice.Text + ", " + this.txtStock.Text + ", 1);";

                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    int initialStock = 0;
                    int.TryParse(this.txtStock.Text, out initialStock);

                    
                    this.Da.InsertActivityLog(this.txtID.Text, initialStock, "New Product");

                    MessageBox.Show("Product has been added");
                }
                else
                {
                    MessageBox.Show("Product hasn't been added");
                }

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void AutoIdGenerate()
        {
            try
            {
                var query = "select max(ProductID) from Products;";
                var dt = this.Da.ExecuteQueryTable(query);

                
                if (dt.Rows.Count == 0 || DBNull.Value.Equals(dt.Rows[0][0]))
                {
                    this.txtID.Text = "1";
                }
                else
                {
                    var oldId = dt.Rows[0][0].ToString();
                    var newId = Convert.ToInt32(oldId) + 1;
                    this.txtID.Text = newId.ToString();
                }
            }
            catch (Exception)
            {
                this.txtID.Text = "1";
            }
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                this.txtID.Text = this.dgvProducts.CurrentRow.Cells[0].Value.ToString();
                this.txtName.Text = this.dgvProducts.CurrentRow.Cells["colProductName"].Value.ToString();
                this.txtPrice.Text = this.dgvProducts.CurrentRow.Cells["colPrice"].Value.ToString();
                this.txtStock.Text = this.dgvProducts.CurrentRow.Cells["colStock"].Value.ToString();
                this.cmbCategory.Text = this.dgvProducts.CurrentRow.Cells["colCategory"].Value.ToString();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvProducts.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to delete.");
                    return;
                }

                var id = this.dgvProducts.CurrentRow.Cells[0].Value.ToString();

                
                DialogResult res = MessageBox.Show("Are you sure you want to delete this product?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (res == DialogResult.No)
                    return;

                
                var sql = "UPDATE Products SET IsActive = 0 WHERE ProductID = " + id;

                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                {
                    MessageBox.Show("Product has been removed from the list");

                    
                    this.PopulateGridView();
                    this.ClearAll();
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {   
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Please fill all the empty fields");
                    return;
                }

                
                var checkSql = "select * from Products where ProductID = " + this.txtID.Text + ";";
                var dt = this.Da.ExecuteQueryTable(checkSql);

                if (dt.Rows.Count != 1)
                {
                    MessageBox.Show("Product not found. Please select a row from the table to update.");
                    return;
                }

                var sql = @"update Products
                    set ProductName = '" + this.txtName.Text + @"',
                        Category = '" + this.cmbCategory.Text + @"',
                        Price = " + this.txtPrice.Text + @",
                        StockQuantity = " + this.txtStock.Text + @"
                    where ProductID = " + this.txtID.Text + ";";

                var count = this.Da.ExecuteDMLQuery(sql);

                if (count == 1)
                    MessageBox.Show("Product has been updated");
                else
                    MessageBox.Show("Product hasn't been updated");

                this.PopulateGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured: " + exc.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from Products where ProductName like '" + this.txtSearch.Text + "%';";
            this.PopulateGridView(sql);
        }

        private void cmbFilterCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.cmbFilterCategory.Text))
            {
                this.PopulateGridView();
                return;
            }

            var sql = "select * from Products where Category = '" + this.cmbFilterCategory.Text + "';";
            this.PopulateGridView(sql);
        }

        private void RemoveSelection(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            this.dgvProducts.ClearSelection();
            this.dgvProducts.CurrentCell = null;
        }
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            frmManagerDashboard dashboard = new frmManagerDashboard();
            dashboard.Show();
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