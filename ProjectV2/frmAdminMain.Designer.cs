namespace ProjectV2
{
    partial class frmAdminMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAdminMain));
            pnlSidebar = new Panel();
            label1 = new Label();
            btnLogout = new Button();
            btnInventoryView = new Button();
            btnManageUsers = new Button();
            btnDashboard = new Button();
            pnlContent = new Panel();
            pnlSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.DimGray;
            pnlSidebar.Controls.Add(label1);
            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnInventoryView);
            pnlSidebar.Controls.Add(btnManageUsers);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Dock = DockStyle.Left;
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Margin = new Padding(5, 5, 5, 5);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(294, 702);
            pnlSidebar.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 14.26415F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Image = (Image)resources.GetObject("label1.Image");
            label1.ImageAlign = ContentAlignment.MiddleLeft;
            label1.Location = new Point(16, 35);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(202, 29);
            label1.TabIndex = 5;
            label1.Text = "      Admin Panel";
            // 
            // btnLogout
            // 
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Microsoft Sans Serif", 12.22642F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ImageAlign = ContentAlignment.MiddleLeft;
            btnLogout.Location = new Point(0, 626);
            btnLogout.Margin = new Padding(5, 5, 5, 5);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(294, 76);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // btnInventoryView
            // 
            btnInventoryView.FlatStyle = FlatStyle.Flat;
            btnInventoryView.Font = new Font("Microsoft Sans Serif", 12.22642F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnInventoryView.Image = (Image)resources.GetObject("btnInventoryView.Image");
            btnInventoryView.ImageAlign = ContentAlignment.MiddleLeft;
            btnInventoryView.Location = new Point(0, 254);
            btnInventoryView.Margin = new Padding(5, 5, 5, 5);
            btnInventoryView.Name = "btnInventoryView";
            btnInventoryView.Size = new Size(294, 76);
            btnInventoryView.TabIndex = 3;
            btnInventoryView.Text = "Inventory View";
            btnInventoryView.UseVisualStyleBackColor = true;
            btnInventoryView.Click += btnInventory_Click;
            // 
            // btnManageUsers
            // 
            btnManageUsers.FlatStyle = FlatStyle.Flat;
            btnManageUsers.Font = new Font("Microsoft Sans Serif", 12.22642F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnManageUsers.Image = (Image)resources.GetObject("btnManageUsers.Image");
            btnManageUsers.ImageAlign = ContentAlignment.MiddleLeft;
            btnManageUsers.Location = new Point(0, 180);
            btnManageUsers.Margin = new Padding(5, 5, 5, 5);
            btnManageUsers.Name = "btnManageUsers";
            btnManageUsers.Size = new Size(294, 76);
            btnManageUsers.TabIndex = 1;
            btnManageUsers.Text = "Manage Users";
            btnManageUsers.UseVisualStyleBackColor = true;
            btnManageUsers.Click += button1_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Microsoft Sans Serif", 12.22642F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.Image = (Image)resources.GetObject("btnDashboard.Image");
            btnDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Location = new Point(0, 104);
            btnDashboard.Margin = new Padding(5, 5, 5, 5);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(294, 76);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pnlContent
            // 
            pnlContent.BackColor = Color.WhiteSmoke;
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(294, 0);
            pnlContent.Margin = new Padding(5, 5, 5, 5);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1055, 702);
            pnlContent.TabIndex = 1;
            // 
            // frmAdminMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1349, 702);
            Controls.Add(pnlContent);
            Controls.Add(pnlSidebar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5, 5, 5, 5);
            Name = "frmAdminMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmMain";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Panel pnlContent;
        private System.Windows.Forms.Button btnManageUsers;
        private System.Windows.Forms.Button btnSalesReports;
        private System.Windows.Forms.Button btnInventoryView;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label label1;
    }
}

