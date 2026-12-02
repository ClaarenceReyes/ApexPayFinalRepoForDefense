namespace ApexPay
{
    partial class EmployeeDashboard
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmployeeDashboard));
            sidebarPanel = new Panel();
            button1 = new Button();
            btnLogout = new Button();
            label1 = new Label();
            btnPayslip = new Button();
            btnLeave = new Button();
            btnHome = new Button();
            picLogo = new PictureBox();
            panel1 = new Panel();
            label2 = new Label();
            lblDate = new Label();
            lblTime = new Label();
            btnOvertime = new Button();
            btnAccountSettings = new Button();
            sidebarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.Linen;
            sidebarPanel.Controls.Add(btnAccountSettings);
            sidebarPanel.Controls.Add(btnOvertime);
            sidebarPanel.Controls.Add(button1);
            sidebarPanel.Controls.Add(btnLogout);
            sidebarPanel.Controls.Add(label1);
            sidebarPanel.Controls.Add(btnPayslip);
            sidebarPanel.Controls.Add(btnLeave);
            sidebarPanel.Controls.Add(btnHome);
            sidebarPanel.Controls.Add(picLogo);
            sidebarPanel.Dock = DockStyle.Left;
            sidebarPanel.Location = new Point(0, 0);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(209, 982);
            sidebarPanel.TabIndex = 0;
            // 
            // button1
            // 
            button1.BackColor = Color.Navy;
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(22, 501);
            button1.Name = "button1";
            button1.Size = new Size(165, 63);
            button1.TabIndex = 9;
            button1.Text = "Attendance";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnLogout
            // 
            btnLogout.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnLogout.BackColor = Color.Red;
            btnLogout.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ControlLightLight;
            btnLogout.Location = new Point(22, 859);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(165, 63);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(5, 125);
            label1.Name = "label1";
            label1.Size = new Size(201, 15);
            label1.TabIndex = 7;
            label1.Text = "Employee and Payroll Management";
            // 
            // btnPayslip
            // 
            btnPayslip.BackColor = Color.Navy;
            btnPayslip.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPayslip.ForeColor = Color.White;
            btnPayslip.Location = new Point(22, 416);
            btnPayslip.Name = "btnPayslip";
            btnPayslip.Size = new Size(165, 63);
            btnPayslip.TabIndex = 4;
            btnPayslip.Text = "Payslip";
            btnPayslip.UseVisualStyleBackColor = false;
            btnPayslip.Click += btnPayslip_Click;
            // 
            // btnLeave
            // 
            btnLeave.BackColor = Color.Navy;
            btnLeave.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLeave.ForeColor = Color.White;
            btnLeave.Location = new Point(22, 326);
            btnLeave.Name = "btnLeave";
            btnLeave.Size = new Size(165, 63);
            btnLeave.TabIndex = 5;
            btnLeave.Text = "Leave Request";
            btnLeave.UseVisualStyleBackColor = false;
            btnLeave.Click += btnLeave_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.Navy;
            btnHome.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.Location = new Point(22, 240);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(165, 63);
            btnHome.TabIndex = 2;
            btnHome.Text = "Homepage";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Linen;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(22, 16);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(165, 124);
            picLogo.SizeMode = PictureBoxSizeMode.CenterImage;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            // 
            // panel1
            // 
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(209, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1626, 982);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(261, 47);
            label2.Name = "label2";
            label2.Size = new Size(130, 31);
            label2.TabIndex = 2;
            label2.Text = "Welcome!";
            // 
            // lblDate
            // 
            lblDate.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(1528, 47);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(50, 20);
            lblDate.TabIndex = 3;
            lblDate.Text = "label3";
            // 
            // lblTime
            // 
            lblTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTime.Location = new Point(1731, 47);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(50, 20);
            lblTime.TabIndex = 4;
            lblTime.Text = "label4";
            // 
            // btnOvertime
            // 
            btnOvertime.BackColor = Color.Navy;
            btnOvertime.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOvertime.ForeColor = Color.White;
            btnOvertime.Location = new Point(22, 589);
            btnOvertime.Name = "btnOvertime";
            btnOvertime.Size = new Size(165, 63);
            btnOvertime.TabIndex = 10;
            btnOvertime.Text = "Overtime";
            btnOvertime.UseVisualStyleBackColor = false;
            btnOvertime.Click += btnOvertime_Click;
            // 
            // btnAccountSettings
            // 
            btnAccountSettings.BackColor = Color.Navy;
            btnAccountSettings.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAccountSettings.ForeColor = Color.White;
            btnAccountSettings.Location = new Point(22, 675);
            btnAccountSettings.Name = "btnAccountSettings";
            btnAccountSettings.Size = new Size(165, 63);
            btnAccountSettings.TabIndex = 11;
            btnAccountSettings.Text = "Account Settings";
            btnAccountSettings.UseVisualStyleBackColor = false;
            btnAccountSettings.Click += btnAccountSettings_Click;
            // 
            // EmployeeDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1835, 982);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(sidebarPanel);
            Name = "EmployeeDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApexPay — Employee";
            WindowState = FormWindowState.Maximized;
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
        private Button btnLeave;
        private Button btnPayslip;
        private Button btnLogout;
        private Label label1;
        private Panel panel1;
        private Label label2;
        private Label lblDate;
        private Label lblTime;
        private Button button1;
        private Button btnOvertime;
        private Button btnAccountSettings;
    }
}