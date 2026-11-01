namespace ApexPay
{
    partial class AdminHomepage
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AdminHomepage));
            sidebarPanel = new Panel();
            btnLogout = new Button();
            label1 = new Label();
            btnSession = new Button();
            btnLeave = new Button();
            btnPayroll = new Button();
            btnEmployee = new Button();
            picLogo = new PictureBox();
            btnHome = new Button();
            panel1 = new Panel();
            label2 = new Label();
            lblDate = new Label();
            lblTime = new Label();
            label3 = new Label();
            sidebarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.Linen;
            sidebarPanel.Controls.Add(btnLogout);
            sidebarPanel.Controls.Add(label1);
            sidebarPanel.Controls.Add(btnSession);
            sidebarPanel.Controls.Add(btnLeave);
            sidebarPanel.Controls.Add(btnPayroll);
            sidebarPanel.Controls.Add(btnEmployee);
            sidebarPanel.Controls.Add(picLogo);
            sidebarPanel.Controls.Add(btnHome);
            sidebarPanel.Location = new Point(17, 20);
            sidebarPanel.Margin = new Padding(4, 5, 4, 5);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(299, 1597);
            sidebarPanel.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Red;
            btnLogout.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ControlLightLight;
            btnLogout.Location = new Point(31, 1453);
            btnLogout.Margin = new Padding(4, 5, 4, 5);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(236, 105);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(7, 208);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(314, 25);
            label1.TabIndex = 7;
            label1.Text = "Employee and Payroll Management";
            label1.Click += label1_Click;
            // 
            // btnSession
            // 
            btnSession.BackColor = Color.Navy;
            btnSession.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSession.ForeColor = Color.White;
            btnSession.Location = new Point(31, 978);
            btnSession.Margin = new Padding(4, 5, 4, 5);
            btnSession.Name = "btnSession";
            btnSession.Size = new Size(236, 105);
            btnSession.TabIndex = 6;
            btnSession.Text = "Session";
            btnSession.UseVisualStyleBackColor = false;
            btnSession.Click += btnSession_Click;
            // 
            // btnLeave
            // 
            btnLeave.BackColor = Color.Navy;
            btnLeave.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLeave.ForeColor = Color.White;
            btnLeave.Location = new Point(31, 838);
            btnLeave.Margin = new Padding(4, 5, 4, 5);
            btnLeave.Name = "btnLeave";
            btnLeave.Size = new Size(236, 105);
            btnLeave.TabIndex = 5;
            btnLeave.Text = "Leave";
            btnLeave.UseVisualStyleBackColor = false;
            btnLeave.Click += btnLeave_Click;
            // 
            // btnPayroll
            // 
            btnPayroll.BackColor = Color.Navy;
            btnPayroll.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPayroll.ForeColor = Color.White;
            btnPayroll.Image = (Image)resources.GetObject("btnPayroll.Image");
            btnPayroll.ImageAlign = ContentAlignment.MiddleLeft;
            btnPayroll.Location = new Point(31, 693);
            btnPayroll.Margin = new Padding(4, 5, 4, 5);
            btnPayroll.Name = "btnPayroll";
            btnPayroll.Size = new Size(236, 105);
            btnPayroll.TabIndex = 4;
            btnPayroll.Text = "Payroll";
            btnPayroll.UseVisualStyleBackColor = false;
            btnPayroll.Click += btnPayroll_Click;
            // 
            // btnEmployee
            // 
            btnEmployee.BackColor = Color.Navy;
            btnEmployee.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnEmployee.ForeColor = Color.White;
            btnEmployee.Image = (Image)resources.GetObject("btnEmployee.Image");
            btnEmployee.ImageAlign = ContentAlignment.MiddleLeft;
            btnEmployee.Location = new Point(31, 547);
            btnEmployee.Margin = new Padding(4, 5, 4, 5);
            btnEmployee.Name = "btnEmployee";
            btnEmployee.Size = new Size(236, 105);
            btnEmployee.TabIndex = 3;
            btnEmployee.Text = "Employee";
            btnEmployee.UseVisualStyleBackColor = false;
            btnEmployee.Click += btnEmployee_Click;
            // 
            // picLogo
            // 
            picLogo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            picLogo.BackColor = Color.Linen;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(31, 27);
            picLogo.Margin = new Padding(4, 5, 4, 5);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(236, 207);
            picLogo.SizeMode = PictureBoxSizeMode.CenterImage;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.Navy;
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.Image = (Image)resources.GetObject("btnHome.Image");
            btnHome.ImageAlign = ContentAlignment.MiddleLeft;
            btnHome.Location = new Point(31, 400);
            btnHome.Margin = new Padding(4, 5, 4, 5);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(236, 105);
            btnHome.TabIndex = 2;
            btnHome.Text = "Homepage";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(353, 212);
            panel1.Margin = new Padding(4, 5, 4, 5);
            panel1.Name = "panel1";
            panel1.Size = new Size(2274, 1405);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 21F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(353, 78);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(339, 48);
            label2.TabIndex = 2;
            label2.Text = "Welcome, Admin!";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(2214, 78);
            lblDate.Margin = new Padding(4, 0, 4, 0);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(76, 31);
            lblDate.TabIndex = 3;
            lblDate.Text = "label3";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTime.Location = new Point(2496, 78);
            lblTime.Margin = new Padding(4, 0, 4, 0);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(76, 31);
            lblTime.TabIndex = 4;
            lblTime.Text = "label4";
            lblTime.Click += lblTime_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(353, 144);
            label3.Name = "label3";
            label3.Size = new Size(613, 27);
            label3.TabIndex = 5;
            label3.Text = "Manage employees, process payroll, and track activities easily.";
            label3.Click += label3_Click;
            // 
            // AdminHomepage
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1284, 782);
            Controls.Add(label3);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(sidebarPanel);
            Margin = new Padding(4, 5, 4, 5);
            Name = "AdminHomepage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApexPay";
            WindowState = FormWindowState.Maximized;
            Load += AdminHomepage_Load_1;
            sidebarPanel.ResumeLayout(false);
            sidebarPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel sidebarPanel;
        private PictureBox picLogo;
        private Button btnHome;
        private Button btnEmployee;
        private Button btnPayroll;
        private Button btnLeave;
        private Button btnSession;
        private Button btnLogout;
        private Label label1;
        private Panel panel1;
        private Label label2;
        private Label lblDate;
        private Label lblTime;
        private Label label3;
    }
}