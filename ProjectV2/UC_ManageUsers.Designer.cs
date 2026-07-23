namespace ProjectV2
{
    partial class UC_ManageUsers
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            lblUserID = new Label();
            txtID = new TextBox();
            cmbRole = new ComboBox();
            label5 = new Label();
            txtPassword = new TextBox();
            label4 = new Label();
            label3 = new Label();
            txtFullName = new TextBox();
            label2 = new Label();
            txtSearchUser = new TextBox();
            btnAdd = new Button();
            label1 = new Label();
            btnDelete = new Button();
            btnEdit = new Button();
            dgvUsers = new DataGridView();
            userId = new DataGridViewTextBoxColumn();
            FullName = new DataGridViewTextBoxColumn();
            Password = new DataGridViewTextBoxColumn();
            Role = new DataGridViewTextBoxColumn();
            IsActive = new DataGridViewTextBoxColumn();
            panel2 = new Panel();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(lblUserID);
            panel1.Controls.Add(txtID);
            panel1.Controls.Add(cmbRole);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtFullName);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtSearchUser);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnEdit);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(5, 5, 5, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(1367, 241);
            panel1.TabIndex = 0;
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Font = new Font("Segoe UI", 8.830189F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUserID.Location = new Point(255, 194);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(65, 20);
            lblUserID.TabIndex = 12;
            lblUserID.Text = "User ID:";
            // 
            // txtID
            // 
            txtID.Location = new Point(346, 191);
            txtID.Margin = new Padding(3, 4, 3, 4);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(156, 27);
            txtID.TabIndex = 11;
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Admin", "StockManager", "Staff" });
            cmbRole.Location = new Point(346, 145);
            cmbRole.Margin = new Padding(3, 4, 3, 4);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(156, 28);
            cmbRole.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 8.830189F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(255, 145);
            label5.Name = "label5";
            label5.Size = new Size(44, 20);
            label5.TabIndex = 9;
            label5.Text = "Role:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(346, 102);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(156, 27);
            txtPassword.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 8.830189F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(255, 98);
            label4.Name = "label4";
            label4.Size = new Size(80, 20);
            label4.TabIndex = 7;
            label4.Text = "Password:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 8.830189F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(254, 60);
            label3.Name = "label3";
            label3.Size = new Size(84, 20);
            label3.TabIndex = 6;
            label3.Text = "Full Name:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(346, 60);
            txtFullName.Margin = new Padding(3, 4, 3, 4);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(156, 27);
            txtFullName.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 8.150944F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(255, 22);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(64, 17);
            label2.TabIndex = 4;
            label2.Text = "Search:";
            // 
            // txtSearchUser
            // 
            txtSearchUser.Location = new Point(346, 13);
            txtSearchUser.Margin = new Padding(5, 5, 5, 5);
            txtSearchUser.Name = "txtSearchUser";
            txtSearchUser.Size = new Size(156, 27);
            txtSearchUser.TabIndex = 3;
            txtSearchUser.TextChanged += txtSearchUser_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.CornflowerBlue;
            btnAdd.Location = new Point(579, 145);
            btnAdd.Margin = new Padding(5, 5, 5, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(120, 35);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Add New User";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.26415F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(26, 24);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(163, 32);
            label1.TabIndex = 0;
            label1.Text = "System Users";
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.IndianRed;
            btnDelete.Location = new Point(879, 145);
            btnDelete.Margin = new Padding(5, 5, 5, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(101, 35);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Deactivate";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.Orange;
            btnEdit.Location = new Point(731, 145);
            btnEdit.Margin = new Padding(5, 5, 5, 5);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(118, 35);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Edit Selected";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.BackgroundColor = Color.WhiteSmoke;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Columns.AddRange(new DataGridViewColumn[] { userId, FullName, Password, Role, IsActive });
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Location = new Point(0, 241);
            dgvUsers.Margin = new Padding(5, 5, 5, 5);
            dgvUsers.Name = "dgvUsers";
            dgvUsers.RowHeadersVisible = false;
            dgvUsers.RowHeadersWidth = 45;
            dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsers.Size = new Size(1367, 528);
            dgvUsers.TabIndex = 1;
            // 
            // userId
            // 
            userId.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            userId.DataPropertyName = "UserID";
            userId.HeaderText = "User ID ";
            userId.MinimumWidth = 6;
            userId.Name = "userId";
            // 
            // FullName
            // 
            FullName.DataPropertyName = "FullName";
            FullName.HeaderText = "Full Name";
            FullName.MinimumWidth = 6;
            FullName.Name = "FullName";
            FullName.Width = 110;
            // 
            // Password
            // 
            Password.DataPropertyName = "Password";
            Password.HeaderText = "Password";
            Password.MinimumWidth = 6;
            Password.Name = "Password";
            Password.Width = 110;
            // 
            // Role
            // 
            Role.DataPropertyName = "Role";
            Role.HeaderText = "Role";
            Role.MinimumWidth = 6;
            Role.Name = "Role";
            Role.Width = 110;
            // 
            // IsActive
            // 
            IsActive.DataPropertyName = "IsActive";
            IsActive.HeaderText = "IsActive";
            IsActive.MinimumWidth = 6;
            IsActive.Name = "IsActive";
            IsActive.Width = 110;
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Dock = DockStyle.Bottom;
            panel2.Location = new Point(0, 754);
            panel2.Margin = new Padding(5, 5, 5, 5);
            panel2.Name = "panel2";
            panel2.Size = new Size(1367, 15);
            panel2.TabIndex = 2;
            // 
            // UC_ManageUsers
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(panel2);
            Controls.Add(dgvUsers);
            Controls.Add(panel1);
            Margin = new Padding(5, 5, 5, 5);
            Name = "UC_ManageUsers";
            Size = new Size(1367, 769);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSearchUser;
        private Label label3;
        private TextBox txtFullName;
        private Label label4;
        private ComboBox cmbRole;
        private Label label5;
        private TextBox txtPassword;
        private Label lblUserID;
        private TextBox txtID;
        private DataGridViewTextBoxColumn userId;
        private DataGridViewTextBoxColumn FullName;
        private DataGridViewTextBoxColumn Password;
        private DataGridViewTextBoxColumn Role;
        private DataGridViewTextBoxColumn IsActive;
    }
}
