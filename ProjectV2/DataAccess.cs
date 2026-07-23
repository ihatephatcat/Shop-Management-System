using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectV2
{
    public class DataAccess
    {
        private SqlConnection sqlcon;
        public SqlConnection Sqlcon
        {
            get { return this.sqlcon; }
            set { this.sqlcon = value; }
        }

        private SqlCommand sqlcom;
        public SqlCommand Sqlcom
        {
            get { return this.sqlcom; }
            set { this.sqlcom = value; }
        }

        private SqlDataAdapter sda;
        public SqlDataAdapter Sda
        {
            get { return this.sda; }
            set { this.sda = value; }
        }

        private DataSet ds;
        public DataSet Ds
        {
            get { return this.ds; }
            set { this.ds = value; }
        }

      

        public DataAccess()
        {
            this.Sqlcon = new SqlConnection(@"Data Source=PHATCATS_LAPTOP\SQLEXPRESS;Initial Catalog=ShopManagementDB;Integrated Security=True;Encrypt=False;Trust Server Certificate=True");
            Sqlcon.Open();
        }

        private void QueryText(string query)
        {
            this.Sqlcom = new SqlCommand(query, this.Sqlcon);
        }

        public DataSet ExecuteQuery(string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            this.Sda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sda.Fill(this.Ds);
            return Ds;
        }

        public DataTable ExecuteQueryTable(string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            this.Sda = new SqlDataAdapter(this.Sqlcom);
            this.Ds = new DataSet();
            this.Sda.Fill(this.Ds);
            return Ds.Tables[0];
        }

        public int ExecuteDMLQuery(string sql)
        {
            this.Sqlcom = new SqlCommand(sql, this.Sqlcon);
            int u = this.Sqlcom.ExecuteNonQuery();
            return u;
        }
        public void InsertActivityLog(string prodID, int qty, string activityType)
        {
            try
            {
                
                string currentDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                
                var sqlLog = @"insert into ActivityLog (ProductID, ProductName, ActivityType, Quantity, ActivityDate)
                       select ProductID, ProductName, '" + activityType + "', " + qty + ", '" + currentDate + @"'
                       from Products
                       where ProductID = " + prodID;

                
                this.ExecuteDMLQuery(sqlLog);
            }
            catch (Exception exc)
            {
                
                 MessageBox.Show("Logging Error: " + exc.Message);
            }
        }
        public DataSet GetDataTable(string query = "Select * from Products;")
        {
            //SqlConnection con = new SqlConnection("Data Source=Sadib\\SQLEXPRESS;Initial Catalog=ShopManagementDB;Integrated " +
            //                            "Security=True;Encrypt=False;Trust Server Certificate=True");
            //con.Open();

            SqlCommand cmd = new SqlCommand(query, Sqlcon);
            SqlDataAdapter adpt = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            adpt.Fill(ds);

            return ds;
        }
        public int ModifyDataTable(string query)
        {
            //SqlConnection con = new SqlConnection("Data Source=Sadib\\SQLEXPRESS;Initial Catalog=ShopManagementDB;Integrated " +
            //                           "Security=True;Encrypt=False;Trust Server Certificate=True");
            //con.Open();

            SqlCommand cmd = new SqlCommand(query, Sqlcon);
            int count = cmd.ExecuteNonQuery();

            return count;
        }
    }
}
