using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeManagementForm : Form
    {
        private EmployeeRecord? selectedEmployee;

        public EmployeeManagementForm()
        {
            InitializeComponent();
        }

        private void EmployeeManagementForm_Load(object sender, EventArgs e)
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

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadData();
        }

        private void LoadData()
        {
            selectedEmployee = null;

            try
            {
                dataGridView1.DataSource = DatabaseAccessHelper.GetEmployees();

                if (dataGridView1.Columns.Contains("id"))
                {
                    dataGridView1.Columns["id"].Visible = true;
                    dataGridView1.Columns["id"].HeaderText = "Employee ID";
                }

                if (dataGridView1.Columns.Contains("first_name"))
                    dataGridView1.Columns["first_name"].Visible = false;

                if (dataGridView1.Columns.Contains("middle_initial"))
                    dataGridView1.Columns["middle_initial"].Visible = false;

                if (dataGridView1.Columns.Contains("last_name"))
                    dataGridView1.Columns["last_name"].Visible = false;

                dataGridView1.CellFormatting -= DataGridView1_CellFormatting;
                dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            }
            catch (DataAccessException ex)
            {
                string details = ex.InnerException?.Message ?? ex.Message;

                MessageBox.Show(
                    "Could not load employees:" +
                    Environment.NewLine + Environment.NewLine +
                    details,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void DataGridView1_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                !dataGridView1.Columns.Contains("id") ||
                e.ColumnIndex != dataGridView1.Columns["id"].Index ||
                e.Value is not int employeeId)
            {
                return;
            }

            e.Value = "EMP-" + employeeId.ToString("D3");
            e.FormattingApplied = true;
        }

        private void dataGridView1_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow gridRow = dataGridView1.Rows[e.RowIndex];

            if (gridRow.DataBoundItem is not DataRowView rowView)
            {
                MessageBox.Show(
                    "Could not read the selected employee.",
                    "Selection error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DataRow row = rowView.Row;

            if (!int.TryParse(Convert.ToString(row["id"]), out int id) ||
                !int.TryParse(Convert.ToString(row["age"]), out int age) ||
                !decimal.TryParse(Convert.ToString(row["salary"]), out decimal salary) ||
                !DateTime.TryParse(Convert.ToString(row["birthday"]), out DateTime birthday))
            {
                MessageBox.Show(
                    "The selected employee has incomplete or invalid data.",
                    "Selection error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                selectedEmployee = null;
                return;
            }

            selectedEmployee = new EmployeeRecord
            {
                Id = id,
                FirstName = Convert.ToString(row["first_name"]) ?? "",
                MiddleInitial = Convert.ToString(row["middle_initial"]) ?? "",
                LastName = Convert.ToString(row["last_name"]) ?? "",
                Age = age,
                Gender = Convert.ToString(row["gender"]) ?? "",
                Birthday = birthday,
                MaritalStatus = Convert.ToString(row["maritalstatus"]) ?? "",
                AccountName = Convert.ToString(row["accountname"]) ?? "",
                Position = Convert.ToString(row["position"]) ?? "",
                Email = Convert.ToString(row["email"]) ?? "",
                Salary = salary
            };
        }

        private void addEmployee_Click(object sender, EventArgs e)
        {
            using (var dialog = new EmployeeDetailsForm { RequirePassword = true })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                EmployeeRecord record = dialog.GetEmployeeRecord();
                string password = dialog.PasswordValue.Trim();

                try
                {
                    DatabaseAccessHelper.InsertEmployee(record, password);

                    MessageBox.Show(
                        "Employee added successfully.",
                        "Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadData();
                }
                catch (DataAccessException ex)
                {
                    ShowDatabaseError(ex, "Save failed");
                }
            }
        }

        private void update_Click(object sender, EventArgs e)
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show(
                    "Double-click an employee row first, then click Update.",
                    "No employee selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            using (var dialog = new EmployeeDetailsForm())
            {
                FillDialogFromEmployee(dialog, selectedEmployee);

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                EmployeeRecord record = dialog.GetEmployeeRecord();
                record.Id = selectedEmployee.Id;
                string newPassword = dialog.PasswordValue.Trim();

                try
                {
                    int rows = DatabaseAccessHelper.UpdateEmployee(
                        record,
                        string.IsNullOrWhiteSpace(newPassword) ? null : newPassword);

                    if (rows == 0)
                    {
                        MessageBox.Show(
                            "That employee no longer exists.",
                            "Update failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show(
                            "Employee updated successfully.",
                            "Updated",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }

                    LoadData();
                }
                catch (DataAccessException ex)
                {
                    ShowDatabaseError(ex, "Update failed");
                }
            }
        }

        private static void FillDialogFromEmployee(
            EmployeeDetailsForm dialog,
            EmployeeRecord employee)
        {
            dialog.FirstNameValue = employee.FirstName;
            dialog.MiddleNameValue = employee.MiddleInitial;
            dialog.LastNameValue = employee.LastName;
            dialog.AgeValue = employee.Age.ToString();
            dialog.GenderValue = employee.Gender;
            dialog.BirthdayValue = employee.Birthday;
            dialog.MaritalStatusValue = employee.MaritalStatus;
            dialog.AccountNameValue = employee.AccountName;
            dialog.PositionValue = employee.Position;
            dialog.EmailValue = employee.Email;
            dialog.SalaryValue = employee.Salary.ToString();
            dialog.PasswordValue = "";
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show(
                    "Double-click an employee row first, then click Drop.",
                    "No employee selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string employeeName =
                (selectedEmployee.FirstName + " " + selectedEmployee.LastName).Trim();

            if (MessageBox.Show(
                    "Drop " + employeeName + "? This cannot be undone.",
                    "Confirm drop",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                int rows = DatabaseAccessHelper.DeleteEmployee(selectedEmployee.Id);

                if (rows == 0)
                {
                    MessageBox.Show(
                        "That employee no longer exists.",
                        "Drop failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        "Employee dropped.",
                        "Complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LoadData();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError(ex, "Drop failed");
            }
        }

        private void promote_Click(object sender, EventArgs e)
        {
            if (selectedEmployee == null)
            {
                MessageBox.Show(
                    "Double-click an employee row first, then click Promote.",
                    "No employee selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int employeeId = selectedEmployee.Id;

            if (employeeId == Session.EmployeeId && Session.EmployeeId != 0)
            {
                MessageBox.Show(
                    "You cannot change your own admin status.",
                    "Action denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool newAdminStatus = !DatabaseAccessHelper.IsAdmin(employeeId);
                string confirmation = newAdminStatus
                    ? "Promote this employee to admin?"
                    : "Demote this employee from admin?";

                if (MessageBox.Show(
                        confirmation,
                        "Confirm Action",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                int rows = DatabaseAccessHelper.SetAdminStatus(
                    employeeId,
                    newAdminStatus);

                if (rows == 0)
                {
                    MessageBox.Show(
                        "That employee no longer exists.",
                        "Action failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        newAdminStatus
                            ? "Employee promoted to admin."
                            : "Employee demoted from admin.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                LoadData();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError(ex, "Could not change admin status");
            }
        }

        private static void ShowDatabaseError(DataAccessException ex, string title)
        {
            if (ex.IsUniqueViolation)
            {
                MessageBox.Show(
                    "An employee with that account name or email already exists.",
                    title,
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string details = ex.InnerException?.Message ?? ex.Message;

            MessageBox.Show(
                details,
                title,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}