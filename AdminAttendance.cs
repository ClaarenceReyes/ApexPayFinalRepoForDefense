using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class AdminAttendance : Form
    {
        private readonly ComboBox employeeSelector = new ComboBox();

        public AdminAttendance()
        {
            InitializeComponent();
            Load += AdminAttendance_Load;
            update.Click += Update_Click;
            delete.Click += Delete_Click;
        }

        private void AdminAttendance_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Admin")
            {
                MessageBox.Show(
                    "Access denied. Admins only.",
                    "Access denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
                return;
            }

            employeeSelector.Location = new Point(12, 620);
            employeeSelector.Size = new Size(250, 25);
            employeeSelector.DropDownStyle = ComboBoxStyle.DropDownList;
            employeeSelector.Enabled = false;
            Controls.Add(employeeSelector);

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Don't make another database request if employee loading already failed.
            if (LoadEmployees())
                LoadAttendance();
        }

        private bool LoadEmployees()
        {
            try
            {
                DataTable employees = DatabaseAccessHelper.GetEmployees();
                employees.Columns.Add("DisplayName", typeof(string));

                foreach (DataRow row in employees.Rows)
                {
                    int id = Convert.ToInt32(row["id"]);
                    row["DisplayName"] = "EMP-" + id.ToString("D3") + " - " + row["name"];
                }

                employeeSelector.DataSource = employees;
                employeeSelector.DisplayMember = "DisplayName";
                employeeSelector.ValueMember = "id";

                if (Session.EmployeeId != 0)
                {
                    employeeSelector.SelectedValue = Session.EmployeeId;
                }
                else
                {
                    MessageBox.Show(
                        "The bootstrap admin has no attendance record. Please use a promoted admin account.",
                        "Notice",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    update.Enabled = false;
                    delete.Enabled = false;
                }

                return true;
            }
            catch (DataAccessException ex)
            {
                update.Enabled = false;
                delete.Enabled = false;
                ShowDatabaseError("Could not load employees.", ex);
                return false;
            }
        }

        private void LoadAttendance()
        {
            try
            {
                dataGridView1.DataSource =
                    AttendanceDatabaseHelper.GetAllAttendance(Session.EmployeeId);

                if (dataGridView1.Columns.Contains("id"))
                    dataGridView1.Columns["id"].Visible = false;

                if (dataGridView1.Columns.Contains("employee_id"))
                {
                    dataGridView1.Columns["employee_id"].HeaderText = "Employee ID";
                    dataGridView1.Columns["employee_id"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }

                dataGridView1.CellFormatting -= DataGridView1_CellFormatting;
                dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not load attendance records.", ex);
            }
        }

        private void DataGridView1_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                !dataGridView1.Columns.Contains("employee_id") ||
                e.ColumnIndex != dataGridView1.Columns["employee_id"].Index ||
                e.Value is not int employeeId)
            {
                return;
            }

            e.Value = "EMP-" + employeeId.ToString("D3");
            e.FormattingApplied = true;
        }

        private void Update_Click(object sender, EventArgs e)
        {
            if (Session.EmployeeId == 0)
            {
                MessageBox.Show(
                    "The bootstrap admin cannot record attendance. Use a promoted admin account.",
                    "Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                int rows = AttendanceDatabaseHelper.ClockIn(
                    Session.EmployeeId,
                    DateTime.Now);

                if (rows == 0)
                {
                    MessageBox.Show(
                        "You have already clocked in today, or completed your shift.",
                        "Notice",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Clock-in recorded.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LoadAttendance();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not record clock-in.", ex);
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (Session.EmployeeId == 0)
            {
                MessageBox.Show(
                    "The bootstrap admin cannot record attendance. Use a promoted admin account.",
                    "Notice",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            try
            {
                int rows = AttendanceDatabaseHelper.ClockOut(
                    Session.EmployeeId,
                    DateTime.Now);

                if (rows == 0)
                {
                    MessageBox.Show(
                        "You must clock in before clocking out.",
                        "Notice",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Clock-out recorded.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LoadAttendance();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError("Could not record clock-out.", ex);
            }
        }

        private static void ShowDatabaseError(string message, DataAccessException ex)
        {
            string details = ex.InnerException == null
                ? ex.Message
                : ex.InnerException.Message;

            MessageBox.Show(
                message + Environment.NewLine + Environment.NewLine + details,
                "Database error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}