using System;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeDashboard : Form
    {
        // Flag to indicate if the user is logging out
        private bool isLoggingOut = false;

        // Timer for updating the clock
        private System.Windows.Forms.Timer clockTimer;

        
        public EmployeeDashboard()
        {
            InitializeComponent();
            Load += EmployeeDashboard_Load;
            FormClosing += EmployeeDashboard_FormClosing;
            button1.Click += button1_Click;
        }

        private void ShowEmployeeHome()
        {
            ClearPanel();

            EmployeeHomepage homeForm = new EmployeeHomepage
            {
                TopLevel = false,
                FormBorderStyle = FormBorderStyle.None,
                Dock = DockStyle.Fill
            };

            panel1.Controls.Add(homeForm);
            homeForm.Show();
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
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy");
            lblTime.Text = DateTime.Now.ToString("h:mm:ss tt");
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
            if (clockTimer != null) clockTimer.Stop();

            if (isLoggingOut)
                return;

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
            DoLogout();
        }

        private void DoLogout()
        {
            Session.Clear();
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
            ClearPanel();
            EmployeeOvertimeForm overtimeForm = new EmployeeOvertimeForm();
            overtimeForm.TopLevel = false;
            overtimeForm.FormBorderStyle = FormBorderStyle.None;
            overtimeForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(overtimeForm);
            overtimeForm.Show();
        }

    }
}