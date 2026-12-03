using System;
using System.Drawing;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeDashboard : Form
    {
        // Flag to indicate if the user is logging out
        private bool isLoggingOut = false;

        // Timer for updating the clock
        private System.Windows.Forms.Timer clockTimer;
        private DateTime lastSessionHeartbeat = DateTime.Now;

        
        public EmployeeDashboard()
        {
            InitializeComponent();
            ConfigureClockLayout();
            Load += EmployeeDashboard_Load;
            FormClosing += EmployeeDashboard_FormClosing;
            button1.Click += button1_Click;
        }

        private void ShowEmployeeHome()
        {
            RecordModuleActivity("Employee homepage");
            ClearPanel();

            EmployeeHomepage homeForm = new EmployeeHomepage
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };
            homeForm.ViewAttendanceRequested += button1_Click;
            homeForm.ViewLeaveRequested += btnLeave_Click;
            homeForm.ViewOvertimeRequested += btnOvertime_Click;
            homeForm.ViewPayslipsRequested += btnPayslip_Click;
            homeForm.AccountSettingsRequested += btnAccountSettings_Click;

            panel1.Controls.Add(homeForm);
            homeForm.Show();
        }

        private void ConfigureClockLayout()
        {
            var clockPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = Color.Transparent,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };

            lblTime.Anchor = AnchorStyles.None;
            lblTime.Margin = Padding.Empty;
            lblDate.Anchor = AnchorStyles.None;
            lblDate.Margin = new Padding(0, 0, 12, 0);
            clockPanel.Controls.Add(lblTime);
            clockPanel.Controls.Add(lblDate);
            clockPanel.Location = new Point(Math.Max(0, ClientSize.Width - clockPanel.Width - 24), 42);
            Controls.Add(clockPanel);
            clockPanel.BringToFront();
        }

        // ----- LOAD -----

        // Event handler for form load
        private void EmployeeDashboard_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Employee")
            {
                MessageBox.Show("Access denied. Employees only.", "Access denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            label2.Text = "Welcome, " + Session.DisplayName + "!";
            UpdateClock();
            ShowEmployeeHome();
            clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, ev) => UpdateClock();
            clockTimer.Start();
        }

        // ----- CLOCK -----
        private void UpdateClock()
        {
            DateTime now = DateTime.Now;
            lblDate.Text = now.ToString("dddd, MMMM d, yyyy");
            lblTime.Text = now.ToString("h:mm:ss tt");

            if (now - lastSessionHeartbeat >= TimeSpan.FromMinutes(1))
            {
                lastSessionHeartbeat = now;
                try
                {
                    SessionAuditDatabaseHelper.TouchCurrentSession();
                }
                catch (DataAccessException ex)
                {
                    MessageBox.Show("Could not refresh the login session activity time: " +
                        (ex.InnerException?.Message ?? ex.Message), "Session tracking warning",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // ----- LOGOUT -----

        // Event handler for logout button click
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Do you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
                return;

            isLoggingOut = true;
            DoLogout();
        }


        // Event handler for form closing
        private void EmployeeDashboard_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isLoggingOut)
            {
                if (clockTimer != null) clockTimer.Stop();
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to close this window? You will be logged out as well.",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
                return;
            }

            isLoggingOut = true;
            if (clockTimer != null) clockTimer.Stop();
            DoLogout();
        }

        private void DoLogout()
        {
            try
            {
                SessionAuditDatabaseHelper.EndCurrentSession("User logged out");
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("The login session could not be closed in the audit history: " +
                    (ex.InnerException?.Message ?? ex.Message), "Session tracking warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Session.Clear();
            }
            Close();
        }


        // ----- PANEL HELPERS -----


        // Method to clear the panel of any existing forms
        private void ClearPanel()
        {
            foreach (Control c in panel1.Controls)
            {
                Form oldForm = c as Form;
                if (oldForm != null)
                {
                    oldForm.Dispose();
                }
            }
            panel1.Controls.Clear();
        }

        // ----- SIDEBAR BUTTONS -----

        // Event handler for home button click
        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowEmployeeHome();
        }

        // Event handler for employee dashboard form load
        private void btnLeave_Click(object sender, EventArgs e)
        {
            RecordModuleActivity("Leave requests");
            ClearPanel();

            LeaveRequestForm leaveForm = new LeaveRequestForm();
            leaveForm.TopLevel = false;
            leaveForm.FormBorderStyle = FormBorderStyle.None;
            leaveForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(leaveForm);
            leaveForm.Show();
        }

        // Event handler for employee dashboard form load
        private void btnPayslip_Click(object sender, EventArgs e)
        {
            RecordModuleActivity("My payslips");
            ClearPanel();

            PayslipForm payslipForm = new PayslipForm();
            payslipForm.TopLevel = false;
            payslipForm.FormBorderStyle = FormBorderStyle.None;
            payslipForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(payslipForm);
            payslipForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RecordModuleActivity("Attendance");
            ClearPanel();

            EmployeeAttendance attendanceForm = new EmployeeAttendance();
            attendanceForm.TopLevel = false;
            attendanceForm.FormBorderStyle = FormBorderStyle.None;
            attendanceForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(attendanceForm);
            attendanceForm.Show();
        }

        // Event handler for employee dashboard form load
        private void btnOvertime_Click(object sender, EventArgs e)
        {
            RecordModuleActivity("Overtime requests");
            ClearPanel();
            EmployeeOvertimeForm overtimeForm = new EmployeeOvertimeForm();
            overtimeForm.TopLevel = false;
            overtimeForm.FormBorderStyle = FormBorderStyle.None;
            overtimeForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(overtimeForm);
            overtimeForm.Show();
        }

        private void btnAccountSettings_Click(object sender, EventArgs e)
        {
            RecordModuleActivity("Account settings");
            using (var accountSettings = new AccountSettingsForm())
                accountSettings.ShowDialog(this);
        }

        private static void RecordModuleActivity(string moduleName)
        {
            try
            {
                SessionAuditDatabaseHelper.RecordActivity("Module opened", moduleName);
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Could not record this session activity: " +
                    (ex.InnerException?.Message ?? ex.Message), "Session tracking warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

    }
}
