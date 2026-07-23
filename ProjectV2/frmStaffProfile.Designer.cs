namespace ProjectV2
{
    partial class frmStaffProfile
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStaffProfile));
            tlpLeft = new TableLayoutPanel();
            pnlMainMenu = new Panel();
            btnCustomer = new Button();
            btnDashBoard = new Button();
            btnProfile = new Button();
            btnLogOut = new Button();
            pnlLeftTop = new Panel();
            staff = new Label();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            cbShowPassword = new CheckBox();
            lblPasswordInfo = new Label();
            lblPassword = new Label();
            lblUserIDInfo = new Label();
            label7 = new Label();
            lblUserID = new Label();
            lblName = new Label();
            timerAddedToCart = new System.Windows.Forms.Timer(components);
            tlpLeft.SuspendLayout();
            pnlMainMenu.SuspendLayout();
            pnlLeftTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // tlpLeft
            // 
            tlpLeft.ColumnCount = 2;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 23F));
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 77F));
            tlpLeft.Controls.Add(pnlMainMenu, 0, 0);
            tlpLeft.Controls.Add(panel1, 1, 0);
            tlpLeft.Dock = DockStyle.Fill;
            tlpLeft.Location = new Point(0, 0);
            tlpLeft.Name = "tlpLeft";
            tlpLeft.RowCount = 1;
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLeft.Size = new Size(1348, 721);
            tlpLeft.TabIndex = 0;
            // 
            // pnlMainMenu
            // 
            pnlMainMenu.BackColor = Color.FromArgb(42, 47, 47);
            pnlMainMenu.Controls.Add(btnCustomer);
            pnlMainMenu.Controls.Add(btnDashBoard);
            pnlMainMenu.Controls.Add(btnProfile);
            pnlMainMenu.Controls.Add(btnLogOut);
            pnlMainMenu.Controls.Add(pnlLeftTop);
            pnlMainMenu.Dock = DockStyle.Fill;
            pnlMainMenu.ForeColor = SystemColors.ButtonFace;
            pnlMainMenu.Location = new Point(3, 3);
            pnlMainMenu.Name = "pnlMainMenu";
            pnlMainMenu.Size = new Size(304, 715);
            pnlMainMenu.TabIndex = 2;
            // 
            // btnCustomer
            // 
            btnCustomer.BackColor = Color.FromArgb(42, 47, 47);
            btnCustomer.FlatAppearance.BorderColor = Color.FromArgb(42, 47, 47);
            btnCustomer.FlatAppearance.BorderSize = 0;
            btnCustomer.FlatStyle = FlatStyle.Flat;
            btnCustomer.Font = new Font("Segoe UI", 12F);
            btnCustomer.Image = (Image)resources.GetObject("btnCustomer.Image");
            btnCustomer.ImageAlign = ContentAlignment.MiddleLeft;
            btnCustomer.Location = new Point(26, 263);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(277, 37);
            btnCustomer.TabIndex = 17;
            btnCustomer.Text = "       CUSTOMER";
            btnCustomer.TextAlign = ContentAlignment.MiddleLeft;
            btnCustomer.UseVisualStyleBackColor = false;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnDashBoard
            // 
            btnDashBoard.BackColor = Color.FromArgb(42, 47, 47);
            btnDashBoard.FlatAppearance.BorderColor = Color.FromArgb(42, 47, 47);
            btnDashBoard.FlatAppearance.BorderSize = 0;
            btnDashBoard.FlatStyle = FlatStyle.Flat;
            btnDashBoard.Font = new Font("Segoe UI", 12F);
            btnDashBoard.Image = (Image)resources.GetObject("btnDashBoard.Image");
            btnDashBoard.ImageAlign = ContentAlignment.MiddleLeft;
            btnDashBoard.Location = new Point(26, 221);
            btnDashBoard.Name = "btnDashBoard";
            btnDashBoard.Size = new Size(277, 37);
            btnDashBoard.TabIndex = 15;
            btnDashBoard.Text = "       DASH BOARD";
            btnDashBoard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashBoard.UseVisualStyleBackColor = false;
            btnDashBoard.Click += btnDashBoard_Click;
            // 
            // btnProfile
            // 
            btnProfile.BackColor = Color.FromArgb(42, 47, 47);
            btnProfile.FlatAppearance.BorderColor = Color.FromArgb(42, 47, 47);
            btnProfile.FlatAppearance.BorderSize = 0;
            btnProfile.FlatStyle = FlatStyle.Flat;
            btnProfile.Font = new Font("Segoe UI", 12F);
            btnProfile.Image = (Image)resources.GetObject("btnProfile.Image");
            btnProfile.ImageAlign = ContentAlignment.MiddleLeft;
            btnProfile.Location = new Point(26, 179);
            btnProfile.Name = "btnProfile";
            btnProfile.Size = new Size(274, 37);
            btnProfile.TabIndex = 9;
            btnProfile.Text = "       PROFILE";
            btnProfile.TextAlign = ContentAlignment.MiddleLeft;
            btnProfile.UseVisualStyleBackColor = false;
            // 
            // btnLogOut
            // 
            btnLogOut.BackColor = Color.FromArgb(42, 47, 47);
            btnLogOut.Cursor = Cursors.Hand;
            btnLogOut.FlatAppearance.BorderColor = Color.FromArgb(42, 47, 47);
            btnLogOut.FlatAppearance.BorderSize = 0;
            btnLogOut.FlatStyle = FlatStyle.Flat;
            btnLogOut.Font = new Font("Segoe UI", 12F);
            btnLogOut.Image = (Image)resources.GetObject("btnLogOut.Image");
            btnLogOut.Location = new Point(44, 640);
            btnLogOut.Name = "btnLogOut";
            btnLogOut.Size = new Size(210, 47);
            btnLogOut.TabIndex = 8;
            btnLogOut.Text = "   LOG OUT";
            btnLogOut.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnLogOut.UseVisualStyleBackColor = false;
            btnLogOut.Click += btnLogOut_Click;
            // 
            // pnlLeftTop
            // 
            pnlLeftTop.Controls.Add(staff);
            pnlLeftTop.Controls.Add(pictureBox1);
            pnlLeftTop.Dock = DockStyle.Top;
            pnlLeftTop.Location = new Point(0, 0);
            pnlLeftTop.Name = "pnlLeftTop";
            pnlLeftTop.Size = new Size(304, 154);
            pnlLeftTop.TabIndex = 0;
            // 
            // staff
            // 
            staff.AutoSize = true;
            staff.Font = new Font("Dubai", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            staff.ForeColor = Color.White;
            staff.Location = new Point(109, 62);
            staff.Name = "staff";
            staff.Size = new Size(123, 57);
            staff.TabIndex = 1;
            staff.Text = "STAFF";
            staff.UseMnemonic = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(60, 65);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(49, 51);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(cbShowPassword);
            panel1.Controls.Add(lblPasswordInfo);
            panel1.Controls.Add(lblPassword);
            panel1.Controls.Add(lblUserIDInfo);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(lblUserID);
            panel1.Controls.Add(lblName);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(313, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1032, 715);
            panel1.TabIndex = 3;
            // 
            // cbShowPassword
            // 
            cbShowPassword.AutoSize = true;
            cbShowPassword.Location = new Point(677, 410);
            cbShowPassword.Name = "cbShowPassword";
            cbShowPassword.Size = new Size(18, 17);
            cbShowPassword.TabIndex = 18;
            cbShowPassword.UseVisualStyleBackColor = true;
            cbShowPassword.CheckedChanged += cbShowPassword_CheckedChanged;
            // 
            // lblPasswordInfo
            // 
            lblPasswordInfo.AutoSize = true;
            lblPasswordInfo.Font = new Font("Segoe UI", 12F);
            lblPasswordInfo.Location = new Point(507, 401);
            lblPasswordInfo.Name = "lblPasswordInfo";
            lblPasswordInfo.Size = new Size(57, 28);
            lblPasswordInfo.TabIndex = 17;
            lblPasswordInfo.Text = "INFO";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 12F);
            lblPassword.Location = new Point(299, 401);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(146, 28);
            lblPassword.TabIndex = 16;
            lblPassword.Text = "PASSWORD     :";
            // 
            // lblUserIDInfo
            // 
            lblUserIDInfo.AutoSize = true;
            lblUserIDInfo.Font = new Font("Segoe UI", 12F);
            lblUserIDInfo.Location = new Point(507, 339);
            lblUserIDInfo.Name = "lblUserIDInfo";
            lblUserIDInfo.Size = new Size(57, 28);
            lblUserIDInfo.TabIndex = 15;
            lblUserIDInfo.Text = "INFO";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Italic);
            label7.Location = new Point(191, 244);
            label7.Name = "label7";
            label7.Size = new Size(69, 28);
            label7.TabIndex = 11;
            label7.Text = "STAFF";
            // 
            // lblUserID
            // 
            lblUserID.AutoSize = true;
            lblUserID.Font = new Font("Segoe UI", 12F);
            lblUserID.Location = new Point(299, 339);
            lblUserID.Name = "lblUserID";
            lblUserID.Size = new Size(117, 28);
            lblUserID.TabIndex = 5;
            lblUserID.Text = "USER ID      :";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Showcard Gothic", 36F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(280, 205);
            lblName.Name = "lblName";
            lblName.Size = new Size(372, 74);
            lblName.TabIndex = 4;
            lblName.Text = "STAFF NAME";
            // 
            // timerAddedToCart
            // 
            timerAddedToCart.Interval = 2000;
            // 
            // frmStaffProfile
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1348, 721);
            Controls.Add(tlpLeft);
            FormBorderStyle = FormBorderStyle.None;
            Name = "frmStaffProfile";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form2";
            tlpLeft.ResumeLayout(false);
            pnlMainMenu.ResumeLayout(false);
            pnlLeftTop.ResumeLayout(false);
            pnlLeftTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpLeft;
        private Panel pnlMainMenu;
        private Button btnDashBoard;
        private Button btnProfile;
        private Button btnLogOut;
        private Panel pnlLeftTop;
        private Label staff;
        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timerAddedToCart;
        private Button btnCustomer;
        private Panel panel1;
        private Label lblPasswordInfo;
        private Label lblPassword;
        private Label lblUserIDInfo;
        private Label label7;
        private Label lblUserID;
        private Label lblName;
        private CheckBox cbShowPassword;
    }
}