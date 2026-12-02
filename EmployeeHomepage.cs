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
            Load += EmployeeHomepage_Load;
            btnRefresh.Click += btnRefresh_Click;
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

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            RefreshOverview();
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
