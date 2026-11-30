using System;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class AdminHomepage : Form
    {
        private bool isLoggingOut = false;
        private System.Windows.Forms.Timer clockTimer;

        public AdminHomepage()
        {
            InitializeComponent();
            Load += AdminHomepage_Load;
            FormClosing += AdminHomepage_FormClosing;
            button1.Click += button1_Click;
        }

        private void AdminHomepage_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Admin")
            {
                MessageBox.Show("Access denied. Admins only.", "Access denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            label2.Text = "Welcome, " + Session.DisplayName + "!";

            UpdateClock();
            clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, ev) => UpdateClock();
            clockTimer.Start();



        }

        private void UpdateClock()
        {
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy");
            lblTime.Text = DateTime.Now.ToString("h:mm:ss tt");
        }


        // Event handler for logout button click
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
             "Do you want to log out?",
             "Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                return;
            }

            isLoggingOut = true;
            DoLogout();
        }

        // Handle the form closing event to confirm logout
        private void AdminHomepage_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Always stop the timer, no matter how the form closes
            if (clockTimer != null) clockTimer.Stop();

            // If the user is closing the form (not logging out), confirm logout
            if (isLoggingOut)
                return;

            DialogResult result = MessageBox.Show(
                  "Are you sure you want to close this window? You will be logged out as well.",
                      "Confirm Logout",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Question);

            // If the user chooses "No", cancel the form closing
            if (result == DialogResult.No)
            {
                e.Cancel = true;   // keep the form open
                return;
            }

            // If the user chooses "Yes", proceed with logout
            isLoggingOut = true;
            DoLogout();
        }

        // Perform the logout action
        private void DoLogout()
        {
            Session.Clear();
            Close();
        }

        // Clear the panel of any existing forms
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


        private void btnHome_Click(object sender, EventArgs e)
        {
            ClearPanel();

            AdminHomepageForm dashboardForm = new AdminHomepageForm();
            dashboardForm.TopLevel = false;
            dashboardForm.FormBorderStyle = FormBorderStyle.None;
            dashboardForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(dashboardForm);
            dashboardForm.Show();
        }


        // Event handler for employee dashboard form load
        public void btnEmployee_Click(object sender, EventArgs e)

        {
            ClearPanel();

            EmployeeManagementForm empForm = new EmployeeManagementForm();
            empForm.TopLevel = false;
            empForm.FormBorderStyle = FormBorderStyle.None;
            empForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(empForm);
            empForm.Show();
        }


        public void btnPayroll_Click(object sender, EventArgs e)

        {
            ClearPanel();

            PayrollForm payrollForm = new PayrollForm();
            payrollForm.TopLevel = false;
            payrollForm.FormBorderStyle = FormBorderStyle.None;
            payrollForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(payrollForm);
            payrollForm.Show();
        }


        public void btnLeave_Click(object sender, EventArgs e)

        {
            ClearPanel();

            LeaveApprovalForm leaveForm = new LeaveApprovalForm();
            leaveForm.TopLevel = false;
            leaveForm.FormBorderStyle = FormBorderStyle.None;
            leaveForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(leaveForm);
            leaveForm.Show();
        }


        private void btnSession_Click(object sender, EventArgs e)

        {
            panel1.Controls.Clear();
            MessageBox.Show("Session module coming soon.", "Coming soon",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ClearPanel();

            AdminAttendance attendanceForm = new AdminAttendance();
            attendanceForm.TopLevel = false;
            attendanceForm.FormBorderStyle = FormBorderStyle.None;
            attendanceForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(attendanceForm);
            attendanceForm.Show();
        }



        //napindot ko lang yung picturebox at yung dalawang label 
        private void picLogo_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }

        private void lblTime_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            ClearPanel();

            AdminAttendance attendanceForm = new AdminAttendance();
            attendanceForm.TopLevel = false;
            attendanceForm.FormBorderStyle = FormBorderStyle.None;
            attendanceForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(attendanceForm);
            attendanceForm.Show();
        }

        private void Overtime_Click(object sender, EventArgs e)
        {
            ClearPanel();

            OvertimeForm otForm = new OvertimeForm();
            otForm.TopLevel = false;
            otForm.FormBorderStyle = FormBorderStyle.None;
            otForm.Dock = DockStyle.Fill;
            panel1.Controls.Add(otForm);
            otForm.Show();
        }
    }
}