using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeAttendance : Form
    {
        public EmployeeAttendance()
        {
            InitializeComponent();
            requestCorrection.Click += RequestCorrection_Click;
            dataGridView1.SelectionChanged += (_, _) => requestCorrection.Enabled = dataGridView1.CurrentRow != null;
            Load += EmployeeAttendance_Load;
            update.Click += Update_Click;
            delete.Click += Delete_Click;
        }

        private void EmployeeAttendance_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Employee")
            {
                MessageBox.Show(
                    "Access denied. Employees only.",
                    "Access denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
                return;
            }

            LoadAttendance();
        }

        private void LoadAttendance()
        {
            try
            {
                dataGridView1.DataSource =
                    AttendanceDatabaseHelper.GetAttendanceByEmployee(
                        Session.EmployeeId);

                if (dataGridView1.Columns.Contains("id"))
                    dataGridView1.Columns["id"].Visible = false;

                bool clockedIn =
                    AttendanceDatabaseHelper.IsClockedIn(
                        Session.EmployeeId);

                update.Enabled = !clockedIn;
                delete.Enabled = clockedIn;
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Attendance error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void Update_Click(object sender, EventArgs e)
        {
            try
            {
                int rows = AttendanceDatabaseHelper.ClockIn(
                    Session.EmployeeId,
                    DateTime.Now);

                if (rows == 0)
                {
                    MessageBox.Show(
                        "You have already clocked in or completed attendance today.",
                        "Attendance",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Clock-in recorded.",
                        "Attendance",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LoadAttendance();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Clock-in failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void RequestCorrection_Click(object? sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Select an attendance record first.", "No attendance selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            long attendanceId = Convert.ToInt64(dataGridView1.CurrentRow.Cells["id"].Value);
            object timeInValue = dataGridView1.CurrentRow.Cells["time_in"].Value;
            DateTime? timeIn = timeInValue == DBNull.Value ? null : Convert.ToDateTime(timeInValue);
            object timeOutValue = dataGridView1.CurrentRow.Cells["time_out"].Value;
            DateTime? timeOut = timeOutValue == DBNull.Value ? null : Convert.ToDateTime(timeOutValue);
            using (var requestForm = new AttendancePunchCorrectionRequestForm(Session.EmployeeId, attendanceId, timeIn, timeOut))
            {
                if (requestForm.ShowDialog(this) == DialogResult.OK)
                    LoadAttendance();
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            try
            {
                int rows = AttendanceDatabaseHelper.ClockOut(
                    Session.EmployeeId,
                    DateTime.Now);

                if (rows == 0)
                {
                    MessageBox.Show(
                        "There is no valid open clock-in to close. If your attendance record is incomplete, submit a punch correction request.",
                        "Attendance",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Clock-out recorded.",
                        "Attendance",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LoadAttendance();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Clock-out failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }


        }
    }
}
