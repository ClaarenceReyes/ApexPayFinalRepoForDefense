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
            Overtime = new Button();
            button1 = new Button();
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
            btnPayslips = new Button();
            sidebarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // sidebarPanel
            // 
            sidebarPanel.BackColor = Color.Linen;
            sidebarPanel.Controls.Add(btnPayslips);
            sidebarPanel.Controls.Add(Overtime);
            sidebarPanel.Controls.Add(button1);
            sidebarPanel.Controls.Add(btnLogout);
            sidebarPanel.Controls.Add(label1);
            sidebarPanel.Controls.Add(btnSession);
            sidebarPanel.Controls.Add(btnLeave);
            sidebarPanel.Controls.Add(btnPayroll);
            sidebarPanel.Controls.Add(btnEmployee);
            sidebarPanel.Controls.Add(picLogo);
            sidebarPanel.Controls.Add(btnHome);
            sidebarPanel.Location = new Point(12, 12);
            sidebarPanel.Name = "sidebarPanel";
            sidebarPanel.Size = new Size(209, 985);
            sidebarPanel.TabIndex = 0;
            // 
            // Overtime
            // 
            Overtime.BackColor = Color.Navy;
            Overtime.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Overtime.ForeColor = Color.White;
            Overtime.Location = new Point(22, 671);
            Overtime.Name = "Overtime";
            Overtime.Size = new Size(165, 63);
            Overtime.TabIndex = 11;
            Overtime.Text = "Overtime";
            Overtime.UseVisualStyleBackColor = false;
            Overtime.Click += Overtime_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Navy;
            button1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(22, 586);
            button1.Name = "button1";
            button1.Size = new Size(165, 63);
            button1.TabIndex = 10;
            button1.Text = "Attendance";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.Red;
            btnLogout.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLogout.ForeColor = SystemColors.ControlLightLight;
            btnLogout.Location = new Point(22, 919);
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
            label1.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(27, 149);
            label1.Name = "label1";
            label1.Size = new Size(149, 38);
            label1.TabIndex = 7;
            label1.Text = "Employee and\r\nPayroll Management";
            label1.Click += label1_Click;
            // 
            // btnSession
            // 
            btnSession.BackColor = Color.Navy;
            btnSession.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSession.ForeColor = Color.White;
            btnSession.Location = new Point(22, 496);
            btnSession.Margin = new Padding(2);
            btnSession.Name = "btnSession";
            btnSession.Size = new Size(165, 63);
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
            btnLeave.Location = new Point(22, 756);
            btnLeave.Name = "btnLeave";
            btnLeave.Size = new Size(165, 63);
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
            btnPayroll.Location = new Point(22, 323);
            btnPayroll.Margin = new Padding(2);
            btnPayroll.Name = "btnPayroll";
            btnPayroll.Size = new Size(165, 63);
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
            btnEmployee.ImageAlign = ContentAlignment.MiddleLeft;
            btnEmployee.Location = new Point(22, 409);
            btnEmployee.Name = "btnEmployee";
            btnEmployee.Size = new Size(165, 63);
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
            picLogo.Location = new Point(22, 16);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(165, 151);
            picLogo.SizeMode = PictureBoxSizeMode.CenterImage;
            picLogo.TabIndex = 1;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click;
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.Navy;
            btnHome.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnHome.ForeColor = Color.White;
            btnHome.ImageAlign = ContentAlignment.MiddleLeft;
            btnHome.Location = new Point(22, 240);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(165, 63);
            btnHome.TabIndex = 2;
            btnHome.Text = "Homepage";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // panel1
            // 
            panel1.Location = new Point(247, 127);
            panel1.Name = "panel1";
            panel1.Size = new Size(1592, 843);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(246, 46);
            label2.Name = "label2";
            label2.Size = new Size(278, 40);
            label2.TabIndex = 2;
            label2.Text = "Welcome, Admin!";
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDate.Location = new Point(1513, 47);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(50, 20);
            lblDate.TabIndex = 3;
            lblDate.Text = "label3";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTime.Location = new Point(1747, 47);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(50, 20);
            lblTime.TabIndex = 4;
            lblTime.Text = "label4";
            lblTime.Click += lblTime_Click;
            // 
            // btnPayslips
            // 
            btnPayslips.BackColor = Color.Navy;
            btnPayslips.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPayslips.ForeColor = Color.White;
            btnPayslips.ImageAlign = ContentAlignment.MiddleLeft;
            btnPayslips.Location = new Point(22, 838);
            btnPayslips.Name = "btnPayslips";
            btnPayslips.Size = new Size(165, 63);
            btnPayslips.TabIndex = 12;
            btnPayslips.Text = "My Payslips";
            btnPayslips.UseVisualStyleBackColor = false;
            // 
            // AdminHomepage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1867, 1009);
            Controls.Add(lblTime);
            Controls.Add(lblDate);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(sidebarPanel);
            Name = "AdminHomepage";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApexPay";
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
        private Button button1;
        private Button Overtime;
        private Button btnPayslips;
    }
}