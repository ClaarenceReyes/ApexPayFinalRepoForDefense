using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeHomepage : Form
    {
        public event EventHandler? ViewAttendanceRequested;
        public event EventHandler? ViewLeaveRequested;
        public event EventHandler? ViewOvertimeRequested;
        public event EventHandler? ViewPayslipsRequested;
        public event EventHandler? AccountSettingsRequested;

        public EmployeeHomepage()
        {
            InitializeComponent();
            ConfigureDashboardAppearance();
            Load += EmployeeHomepage_Load;
            btnAttendance.Click += btnAttendance_Click;
            btnLeave.Click += btnLeave_Click;
            btnOvertime.Click += btnOvertime_Click;
            btnPayslips.Click += btnPayslips_Click;
            btnAccountSettings.Click += btnAccountSettings_Click;
        }

        private void EmployeeHomepage_Load(object? sender, EventArgs e)
        {
            RefreshOverview();
        }

        private void ConfigureDashboardAppearance()
        {
            Color pageBackground = Color.FromArgb(244, 247, 251);
            Color navy = Color.FromArgb(30, 58, 95);
            Color secondaryText = Color.FromArgb(96, 108, 124);
            BackColor = pageBackground;
            mainLayout.BackColor = pageBackground;
            mainLayout.Padding = new Padding(28);
            mainLayout.RowStyles[0].SizeType = SizeType.Absolute;
            mainLayout.RowStyles[0].Height = 112F;
            mainLayout.RowStyles[1].SizeType = SizeType.Percent;
            mainLayout.RowStyles[1].Height = 100F;
            mainLayout.RowStyles[2].SizeType = SizeType.Absolute;
            mainLayout.RowStyles[2].Height = 42F;
            mainLayout.RowStyles[3].SizeType = SizeType.Absolute;
            mainLayout.RowStyles[3].Height = 58F;

            headerPanel.BackColor = pageBackground;
            var subtitle = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 10F),
                ForeColor = secondaryText,
                Location = new Point(2, 56),
                Text = "Your attendance, requests, and latest pay at a glance."
            };
            headerPanel.Controls.Add(subtitle);

            lblStatusMessage.Location = new Point(2, 82);
            lblStatusMessage.Font = new Font("Segoe UI", 9F);

            (Panel Card, Label Title, Label Summary)[] cards =
            {
                (attendanceCard, lblAttendanceTitle, lblAttendanceSummary),
                (leaveCard, lblLeaveTitle, lblLeaveSummary),
                (overtimeCard, lblOvertimeTitle, lblOvertimeSummary),
                (payslipCard, lblPayslipTitle, lblPayslipSummary)
            };
            foreach ((Panel card, Label title, Label summary) in cards)
            {
                card.BackColor = Color.White;
                card.BorderStyle = BorderStyle.FixedSingle;
                card.Padding = new Padding(20);
                title.Location = new Point(20, 18);
                title.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                title.ForeColor = navy;
                summary.Location = new Point(20, 50);
                summary.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
                summary.Font = new Font("Segoe UI", 12F);
                summary.ForeColor = Color.FromArgb(55, 65, 81);
                summary.Width = Math.Max(200, card.ClientSize.Width - 40);
                card.SizeChanged += (_, _) =>
                    summary.Width = Math.Max(200, card.ClientSize.Width - 40);
            }

            lblActionsHeading.ForeColor = navy;
            lblActionsHeading.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            foreach (Button button in new[] { btnAttendance, btnLeave, btnOvertime, btnPayslips, btnAccountSettings })
            {
                button.BackColor = navy;
                button.ForeColor = Color.White;
                button.FlatStyle = FlatStyle.Flat;
                button.FlatAppearance.BorderSize = 0;
                button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                button.Size = new Size(158, 42);
                button.Margin = new Padding(0, 0, 10, 4);
                button.UseVisualStyleBackColor = false;
            }
        }

        private void btnAttendance_Click(object? sender, EventArgs e)
        {
            ViewAttendanceRequested?.Invoke(this, e);
        }

        private void btnLeave_Click(object? sender, EventArgs e)
        {
            ViewLeaveRequested?.Invoke(this, e);
        }

        private void btnOvertime_Click(object? sender, EventArgs e)
        {
            ViewOvertimeRequested?.Invoke(this, e);
        }

        private void btnPayslips_Click(object? sender, EventArgs e)
        {
            ViewPayslipsRequested?.Invoke(this, e);
        }

        private void btnAccountSettings_Click(object? sender, EventArgs e)
        {
            AccountSettingsRequested?.Invoke(this, e);
        }

        private void RefreshOverview()
        {
            if (Session.Role != "Employee")
            {
                lblStatusMessage.ForeColor = System.Drawing.Color.Firebrick;
                lblStatusMessage.Text = "Access denied. Sign in with an employee account to view this page.";
                return;
            }

            lblStatusMessage.ForeColor = System.Drawing.Color.DimGray;
            lblStatusMessage.Text = "Loading your latest information...";
            lblAttendanceSummary.Text = "Loading...";
            lblLeaveSummary.Text = "Loading...";
            lblOvertimeSummary.Text = "Loading...";
            lblPayslipSummary.Text = "Loading...";

            try
            {
                DataTable attendance = AttendanceDatabaseHelper.GetAttendanceByEmployee(Session.EmployeeId);
                DataRow? todayRecord = null;
                DataRow? openRecord = null;
                foreach (DataRow row in attendance.Rows)
                {
                    if (openRecord == null && row["time_out"] == DBNull.Value)
                        openRecord = row;
                    if (ReadDatabaseDate(row["attendance_date"]) == DateTime.Today)
                        todayRecord = row;
                }

                if (openRecord != null && openRecord["time_in"] == DBNull.Value)
                {
                    lblAttendanceSummary.Text = "Your open attendance record is missing a clock-in.\nSubmit a punch correction request.";
                }
                else if (openRecord != null)
                {
                    lblAttendanceSummary.Text = "Shift started " + ReadDatabaseDate(openRecord["attendance_date"]).ToString("MMM d") +
                        " at " + Convert.ToDateTime(openRecord["time_in"]).ToString("h:mm tt") + ".\nYou are currently clocked in.";
                }
                else if (todayRecord == null)
                {
                    lblAttendanceSummary.Text = "You have not clocked in today.\nUse Attendance to clock in.";
                }
                else
                {
                    lblAttendanceSummary.Text = "Clocked in: " +
                        Convert.ToDateTime(todayRecord["time_in"]).ToString("h:mm tt") +
                        "\nClocked out: " + Convert.ToDateTime(todayRecord["time_out"]).ToString("h:mm tt");
                }

                DataTable leaveRequests = LeaveRequestDatabaseHelper.GetRequestsByEmployee(Session.EmployeeId);
                int pendingLeave = CountWithStatus(leaveRequests, "status", "Pending");
                lblLeaveSummary.Text = pendingLeave == 0
                    ? "No leave requests are waiting for review.\nYou have " + leaveRequests.Rows.Count + " total request(s)."
                    : pendingLeave + " leave request(s) waiting for review.\nYou have " + leaveRequests.Rows.Count + " total request(s).";

                DataTable overtimeRequests = OvertimeDatabaseHelper.GetOvertimeByEmployee(Session.EmployeeId);
                int pendingOvertime = CountWithStatus(overtimeRequests, "status", "Pending");
                lblOvertimeSummary.Text = pendingOvertime == 0
                    ? "No overtime requests are waiting for review.\nYou have " + overtimeRequests.Rows.Count + " total request(s)."
                    : pendingOvertime + " overtime request(s) waiting for review.\nYou have " + overtimeRequests.Rows.Count + " total request(s).";

                DataTable paychecks = PayrollHelper.GetPaychecksByEmployee(Session.EmployeeId);
                if (paychecks.Rows.Count == 0)
                {
                    lblPayslipSummary.Text = "No payslips are available yet.\nCheck again after payroll is issued.";
                }
                else
                {
                    DataRow latest = paychecks.Rows[0];
                    string amount = Convert.ToDecimal(latest["net_pay"]).ToString("₱#,##0.00");
                    lblPayslipSummary.Text = Convert.ToString(latest["pay_period"]) +
                        "\nNet pay: " + amount + "\nStatus: " + latest["status"];
                }

                lblStatusMessage.Text = "";
            }
            catch (DataAccessException ex)
            {
                lblStatusMessage.ForeColor = System.Drawing.Color.Firebrick;
                lblStatusMessage.Text = "Could not refresh your overview: " + ex.Message;
            }
        }

        private static DateTime ReadDatabaseDate(object value)
        {
            return value is DateOnly dateOnly
                ? dateOnly.ToDateTime(TimeOnly.MinValue)
                : Convert.ToDateTime(value).Date;
        }

        private static int CountWithStatus(DataTable table, string columnName, string status)
        {
            int count = 0;
            foreach (DataRow row in table.Rows)
            {
                if (string.Equals(Convert.ToString(row[columnName]), status, StringComparison.OrdinalIgnoreCase))
                    count++;
            }

            return count;
        }

        private void headerPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
