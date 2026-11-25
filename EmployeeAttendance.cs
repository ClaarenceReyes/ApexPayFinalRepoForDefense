using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeAttendance : Form
    {
        public EmployeeAttendance()
        {
            InitializeComponent();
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

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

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
                        "You must clock in before clocking out.",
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
