using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class AdminHomepageForm : Form
    {
        private System.Windows.Forms.Timer clockTimer;

        public AdminHomepageForm()
        {
            InitializeComponent();
        }

        private void AdminHomepageForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome back, " + Session.DisplayName + "!";

            UpdateClock();
            clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 1000;
            clockTimer.Tick += (s, ev) => UpdateClock();
            clockTimer.Start();

            LoadDashboardStats();

            // Make the cards act like clickable buttons
            card1.Cursor = Cursors.Hand;
            card2.Cursor = Cursors.Hand;
            card3.Cursor = Cursors.Hand;

            card1.Click += (s, ev) => GoToModule("Employee");
            card2.Click += (s, ev) => GoToModule("Leave");
            card3.Click += (s, ev) => GoToModule("Payroll");
        }

        private void UpdateClock()
        {
            lblDate.Text = DateTime.Now.ToString("dddd, MMMM d, yyyy");
            lblTime.Text = DateTime.Now.ToString("h:mm:ss tt");
        }

        private void LoadDashboardStats()
        {
            try
            {
                // Load everything first so the dashboard isn't left with partial totals.
                DataTable employees = DatabaseAccessHelper.GetEmployees();
                DataTable leaves = LeaveRequestDatabaseHelper.GetAllRequests();
                DataTable paychecks = PayrollHelper.GetAllPaychecks();

                int pendingLeaves = 0;
                foreach (DataRow row in leaves.Rows)
                {
                    if (row["status"].ToString() == "Pending")
                        pendingLeaves++;
                }

                decimal totalPayroll = 0m;
                foreach (DataRow row in paychecks.Rows)
                {
                    totalPayroll += Convert.ToDecimal(row["net_pay"]);
                }

                // Update the visible statistics after all database calls succeed.
                lblTotalEmployees.Text = employees.Rows.Count.ToString();
                lblPendingLeaves.Text = pendingLeaves.ToString();
                lblPayslipsIssued.Text = paychecks.Rows.Count.ToString();
                lblTotalPayroll.Text = "₱" + totalPayroll.ToString("#,##0.00");
            }
            catch (DataAccessException ex)
            {
                lblTotalEmployees.Text = "Unavailable";
                lblPendingLeaves.Text = "Unavailable";
                lblPayslipsIssued.Text = "Unavailable";
                lblTotalPayroll.Text = "Unavailable";

                string details = ex.InnerException?.Message ?? ex.Message;

                MessageBox.Show(
                    "Dashboard statistics could not be loaded. Check the database connection and try again."
                        + Environment.NewLine + Environment.NewLine + details,
                    "Dashboard database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // This handles what happens when a card is clicked
        private void GoToModule(string moduleName)
        {
            // Find the parent AdminHomepage
            if (this.ParentForm is AdminHomepage adminHome)
            {
                // Try to trigger the button clicks on the sidebar
                if (moduleName == "Employee") adminHome.btnEmployee_Click(null, null);
                if (moduleName == "Leave") adminHome.btnLeave_Click(null, null);
                if (moduleName == "Payroll") adminHome.btnPayroll_Click(null, null);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (clockTimer != null) clockTimer.Stop();
            base.OnFormClosed(e);
        }
    }
}