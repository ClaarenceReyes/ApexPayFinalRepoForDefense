namespace ApexPay
{
    partial class EmployeeHomepage
    {
        private System.ComponentModel.IContainer components = null;
        private TableLayoutPanel mainLayout = null!;
        private Panel headerPanel = null!;
        private Button btnRefresh = null!;
        private Label lblStatusMessage = null!;
        private TableLayoutPanel summaryLayout = null!;
        private Panel attendanceCard = null!;
        private Panel leaveCard = null!;
        private Panel overtimeCard = null!;
        private Panel payslipCard = null!;
        private Label lblAttendanceTitle = null!;
        private Label lblLeaveTitle = null!;
        private Label lblOvertimeTitle = null!;
        private Label lblPayslipTitle = null!;
        private Label lblAttendanceSummary = null!;
        private Label lblLeaveSummary = null!;
        private Label lblOvertimeSummary = null!;
        private Label lblPayslipSummary = null!;
        private Label lblActionsHeading = null!;
        private FlowLayoutPanel actionsPanel = null!;
        private Button btnAttendance = null!;
        private Button btnLeave = null!;
        private Button btnOvertime = null!;
        private Button btnPayslips = null!;
        private Button btnAccountSettings = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            mainLayout = new TableLayoutPanel();
            headerPanel = new Panel();
            btnRefresh = new Button();
            lblStatusMessage = new Label();
            summaryLayout = new TableLayoutPanel();
            attendanceCard = new Panel();
            lblAttendanceTitle = new Label();
            lblAttendanceSummary = new Label();
            leaveCard = new Panel();
            lblLeaveTitle = new Label();
            lblLeaveSummary = new Label();
            overtimeCard = new Panel();
            lblOvertimeTitle = new Label();
            lblOvertimeSummary = new Label();
            payslipCard = new Panel();
            lblPayslipTitle = new Label();
            lblPayslipSummary = new Label();
            lblActionsHeading = new Label();
            actionsPanel = new FlowLayoutPanel();
            btnAttendance = new Button();
            btnLeave = new Button();
            btnOvertime = new Button();
            btnPayslips = new Button();
            btnAccountSettings = new Button();
            mainLayout.SuspendLayout();
            headerPanel.SuspendLayout();
            summaryLayout.SuspendLayout();
            attendanceCard.SuspendLayout();
            leaveCard.SuspendLayout();
            overtimeCard.SuspendLayout();
            payslipCard.SuspendLayout();
            actionsPanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainLayout
            // 
            mainLayout.ColumnCount = 1;
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            mainLayout.Controls.Add(summaryLayout, 0, 1);
            mainLayout.Controls.Add(lblActionsHeading, 0, 2);
            mainLayout.Controls.Add(actionsPanel, 0, 3);
            mainLayout.Controls.Add(headerPanel, 0, 0);
            mainLayout.Dock = DockStyle.Fill;
            mainLayout.Location = new Point(0, 0);
            mainLayout.Name = "mainLayout";
            mainLayout.Padding = new Padding(24);
            mainLayout.RowCount = 4;
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 115F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
            mainLayout.Size = new Size(985, 650);
            mainLayout.TabIndex = 0;
            // 
            // headerPanel
            // 
            headerPanel.Controls.Add(btnRefresh);
            headerPanel.Controls.Add(lblStatusMessage);
            headerPanel.Dock = DockStyle.Fill;
            headerPanel.Location = new Point(27, 27);
            headerPanel.Name = "headerPanel";
            headerPanel.Size = new Size(931, 109);
            headerPanel.TabIndex = 0;
            headerPanel.Paint += headerPanel_Paint;
            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.Location = new Point(1571, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 36);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            // 
            // lblStatusMessage
            // 
            lblStatusMessage.AutoSize = true;
            lblStatusMessage.ForeColor = Color.Firebrick;
            lblStatusMessage.Location = new Point(7, 79);
            lblStatusMessage.Name = "lblStatusMessage";
            lblStatusMessage.Size = new Size(0, 15);
            lblStatusMessage.TabIndex = 3;
            // 
            // summaryLayout
            // 
            summaryLayout.ColumnCount = 2;
            summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            summaryLayout.Controls.Add(attendanceCard, 0, 0);
            summaryLayout.Controls.Add(leaveCard, 1, 0);
            summaryLayout.Controls.Add(overtimeCard, 0, 1);
            summaryLayout.Controls.Add(payslipCard, 1, 1);
            summaryLayout.Dock = DockStyle.Fill;
            summaryLayout.Location = new Point(27, 142);
            summaryLayout.Name = "summaryLayout";
            summaryLayout.Padding = new Padding(0, 0, 8, 8);
            summaryLayout.RowCount = 2;
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            summaryLayout.Size = new Size(931, 387);
            summaryLayout.TabIndex = 1;
            // 
            // attendanceCard
            // 
            attendanceCard.BackColor = Color.White;
            attendanceCard.BorderStyle = BorderStyle.FixedSingle;
            attendanceCard.Controls.Add(lblAttendanceTitle);
            attendanceCard.Controls.Add(lblAttendanceSummary);
            attendanceCard.Dock = DockStyle.Fill;
            attendanceCard.Location = new Point(0, 0);
            attendanceCard.Margin = new Padding(0, 0, 14, 14);
            attendanceCard.Name = "attendanceCard";
            attendanceCard.Padding = new Padding(14);
            attendanceCard.Size = new Size(447, 175);
            attendanceCard.TabIndex = 0;
            // 
            // lblAttendanceTitle
            // 
            lblAttendanceTitle.AutoSize = true;
            lblAttendanceTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAttendanceTitle.ForeColor = Color.Navy;
            lblAttendanceTitle.Location = new Point(28, 26);
            lblAttendanceTitle.Name = "lblAttendanceTitle";
            lblAttendanceTitle.Size = new Size(161, 19);
            lblAttendanceTitle.TabIndex = 0;
            lblAttendanceTitle.Text = "TODAY'S ATTENDANCE";
            // 
            // lblAttendanceSummary
            // 
            lblAttendanceSummary.Font = new Font("Segoe UI", 11F);
            lblAttendanceSummary.ForeColor = Color.FromArgb(45, 45, 45);
            lblAttendanceSummary.Location = new Point(14, 42);
            lblAttendanceSummary.Name = "lblAttendanceSummary";
            lblAttendanceSummary.Size = new Size(320, 82);
            lblAttendanceSummary.TabIndex = 1;
            // 
            // leaveCard
            // 
            leaveCard.BackColor = Color.White;
            leaveCard.BorderStyle = BorderStyle.FixedSingle;
            leaveCard.Controls.Add(lblLeaveTitle);
            leaveCard.Controls.Add(lblLeaveSummary);
            leaveCard.Dock = DockStyle.Fill;
            leaveCard.Location = new Point(461, 0);
            leaveCard.Margin = new Padding(0, 0, 14, 14);
            leaveCard.Name = "leaveCard";
            leaveCard.Padding = new Padding(14);
            leaveCard.Size = new Size(448, 175);
            leaveCard.TabIndex = 1;
            // 
            // lblLeaveTitle
            // 
            lblLeaveTitle.AutoSize = true;
            lblLeaveTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLeaveTitle.ForeColor = Color.Navy;
            lblLeaveTitle.Location = new Point(28, 26);
            lblLeaveTitle.Name = "lblLeaveTitle";
            lblLeaveTitle.Size = new Size(120, 19);
            lblLeaveTitle.TabIndex = 0;
            lblLeaveTitle.Text = "LEAVE REQUESTS";
            // 
            // lblLeaveSummary
            // 
            lblLeaveSummary.Font = new Font("Segoe UI", 11F);
            lblLeaveSummary.ForeColor = Color.FromArgb(45, 45, 45);
            lblLeaveSummary.Location = new Point(14, 42);
            lblLeaveSummary.Name = "lblLeaveSummary";
            lblLeaveSummary.Size = new Size(320, 82);
            lblLeaveSummary.TabIndex = 1;
            // 
            // overtimeCard
            // 
            overtimeCard.BackColor = Color.White;
            overtimeCard.BorderStyle = BorderStyle.FixedSingle;
            overtimeCard.Controls.Add(lblOvertimeTitle);
            overtimeCard.Controls.Add(lblOvertimeSummary);
            overtimeCard.Dock = DockStyle.Fill;
            overtimeCard.Location = new Point(0, 189);
            overtimeCard.Margin = new Padding(0, 0, 14, 14);
            overtimeCard.Name = "overtimeCard";
            overtimeCard.Padding = new Padding(14);
            overtimeCard.Size = new Size(447, 176);
            overtimeCard.TabIndex = 2;
            // 
            // lblOvertimeTitle
            // 
            lblOvertimeTitle.AutoSize = true;
            lblOvertimeTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblOvertimeTitle.ForeColor = Color.Navy;
            lblOvertimeTitle.Location = new Point(28, 26);
            lblOvertimeTitle.Name = "lblOvertimeTitle";
            lblOvertimeTitle.Size = new Size(149, 19);
            lblOvertimeTitle.TabIndex = 0;
            lblOvertimeTitle.Text = "OVERTIME REQUESTS";
            // 
            // lblOvertimeSummary
            // 
            lblOvertimeSummary.Font = new Font("Segoe UI", 11F);
            lblOvertimeSummary.ForeColor = Color.FromArgb(45, 45, 45);
            lblOvertimeSummary.Location = new Point(14, 42);
            lblOvertimeSummary.Name = "lblOvertimeSummary";
            lblOvertimeSummary.Size = new Size(320, 82);
            lblOvertimeSummary.TabIndex = 1;
            // 
            // payslipCard
            // 
            payslipCard.BackColor = Color.White;
            payslipCard.BorderStyle = BorderStyle.FixedSingle;
            payslipCard.Controls.Add(lblPayslipTitle);
            payslipCard.Controls.Add(lblPayslipSummary);
            payslipCard.Dock = DockStyle.Fill;
            payslipCard.Location = new Point(461, 189);
            payslipCard.Margin = new Padding(0, 0, 14, 14);
            payslipCard.Name = "payslipCard";
            payslipCard.Padding = new Padding(14);
            payslipCard.Size = new Size(448, 176);
            payslipCard.TabIndex = 3;
            // 
            // lblPayslipTitle
            // 
            lblPayslipTitle.AutoSize = true;
            lblPayslipTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblPayslipTitle.ForeColor = Color.Navy;
            lblPayslipTitle.Location = new Point(28, 26);
            lblPayslipTitle.Name = "lblPayslipTitle";
            lblPayslipTitle.Size = new Size(114, 19);
            lblPayslipTitle.TabIndex = 0;
            lblPayslipTitle.Text = "LATEST PAYSLIP";
            // 
            // lblPayslipSummary
            // 
            lblPayslipSummary.Font = new Font("Segoe UI", 11F);
            lblPayslipSummary.ForeColor = Color.FromArgb(45, 45, 45);
            lblPayslipSummary.Location = new Point(14, 42);
            lblPayslipSummary.Name = "lblPayslipSummary";
            lblPayslipSummary.Size = new Size(320, 82);
            lblPayslipSummary.TabIndex = 1;
            // 
            // lblActionsHeading
            // 
            lblActionsHeading.AutoSize = true;
            lblActionsHeading.Dock = DockStyle.Fill;
            lblActionsHeading.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblActionsHeading.ForeColor = Color.Navy;
            lblActionsHeading.Location = new Point(27, 532);
            lblActionsHeading.Name = "lblActionsHeading";
            lblActionsHeading.Size = new Size(931, 34);
            lblActionsHeading.TabIndex = 2;
            lblActionsHeading.Text = "Quick actions";
            lblActionsHeading.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // actionsPanel
            // 
            actionsPanel.Controls.Add(btnAttendance);
            actionsPanel.Controls.Add(btnLeave);
            actionsPanel.Controls.Add(btnOvertime);
            actionsPanel.Controls.Add(btnPayslips);
            actionsPanel.Controls.Add(btnAccountSettings);
            actionsPanel.Dock = DockStyle.Fill;
            actionsPanel.Location = new Point(27, 569);
            actionsPanel.Name = "actionsPanel";
            actionsPanel.Size = new Size(931, 54);
            actionsPanel.TabIndex = 3;
            // 
            // btnAttendance
            // 
            btnAttendance.BackColor = Color.Navy;
            btnAttendance.FlatStyle = FlatStyle.Flat;
            btnAttendance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAttendance.ForeColor = Color.White;
            btnAttendance.Location = new Point(0, 0);
            btnAttendance.Margin = new Padding(0, 0, 8, 4);
            btnAttendance.Name = "btnAttendance";
            btnAttendance.Size = new Size(150, 40);
            btnAttendance.TabIndex = 0;
            btnAttendance.Text = "Attendance";
            btnAttendance.UseVisualStyleBackColor = false;
            // 
            // btnLeave
            // 
            btnLeave.BackColor = Color.Navy;
            btnLeave.FlatStyle = FlatStyle.Flat;
            btnLeave.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLeave.ForeColor = Color.White;
            btnLeave.Location = new Point(158, 0);
            btnLeave.Margin = new Padding(0, 0, 8, 4);
            btnLeave.Name = "btnLeave";
            btnLeave.Size = new Size(150, 40);
            btnLeave.TabIndex = 1;
            btnLeave.Text = "Leave Request";
            btnLeave.UseVisualStyleBackColor = false;
            // 
            // btnOvertime
            // 
            btnOvertime.BackColor = Color.Navy;
            btnOvertime.FlatStyle = FlatStyle.Flat;
            btnOvertime.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOvertime.ForeColor = Color.White;
            btnOvertime.Location = new Point(316, 0);
            btnOvertime.Margin = new Padding(0, 0, 8, 4);
            btnOvertime.Name = "btnOvertime";
            btnOvertime.Size = new Size(150, 40);
            btnOvertime.TabIndex = 2;
            btnOvertime.Text = "Overtime";
            btnOvertime.UseVisualStyleBackColor = false;
            // 
            // btnPayslips
            // 
            btnPayslips.BackColor = Color.Navy;
            btnPayslips.FlatStyle = FlatStyle.Flat;
            btnPayslips.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPayslips.ForeColor = Color.White;
            btnPayslips.Location = new Point(474, 0);
            btnPayslips.Margin = new Padding(0, 0, 8, 4);
            btnPayslips.Name = "btnPayslips";
            btnPayslips.Size = new Size(150, 40);
            btnPayslips.TabIndex = 3;
            btnPayslips.Text = "My Payslips";
            btnPayslips.UseVisualStyleBackColor = false;
            // 
            // btnAccountSettings
            // 
            btnAccountSettings.BackColor = Color.Navy;
            btnAccountSettings.FlatStyle = FlatStyle.Flat;
            btnAccountSettings.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAccountSettings.ForeColor = Color.White;
            btnAccountSettings.Location = new Point(632, 0);
            btnAccountSettings.Margin = new Padding(0, 0, 8, 4);
            btnAccountSettings.Name = "btnAccountSettings";
            btnAccountSettings.Size = new Size(150, 40);
            btnAccountSettings.TabIndex = 4;
            btnAccountSettings.Text = "Account Settings";
            btnAccountSettings.UseVisualStyleBackColor = false;
            // 
            // EmployeeHomepage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(985, 650);
            Controls.Add(mainLayout);
            Name = "EmployeeHomepage";
            Text = "Employee Home";
            mainLayout.ResumeLayout(false);
            mainLayout.PerformLayout();
            headerPanel.ResumeLayout(false);
            headerPanel.PerformLayout();
            summaryLayout.ResumeLayout(false);
            attendanceCard.ResumeLayout(false);
            attendanceCard.PerformLayout();
            leaveCard.ResumeLayout(false);
            leaveCard.PerformLayout();
            overtimeCard.ResumeLayout(false);
            overtimeCard.PerformLayout();
            payslipCard.ResumeLayout(false);
            payslipCard.PerformLayout();
            actionsPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

    }
}
