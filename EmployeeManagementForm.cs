using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeManagementForm : Form
    {
        private int? edit = null;
        private DateTime? originalBirthday = null;

        public EmployeeManagementForm()
        {
            InitializeComponent();
            HideEmployeeInputs();
        }

        private void HideEmployeeInputs()
        {
            Control[] inputControls =
            {
                label1, firstName,
                label11, middleName,
                label12, lastName,
                label2, textBox2,
                label3, cmbGender,
                label4, dtpBirthday,
                label5, cmbMaritalStatus,
                label6, textBox6,
                label7, textBox7,
                label8, textBox8,
                label9, textBox9,
                label10, textBox10
            };

            foreach (Control control in inputControls)
                control.Visible = false;
        }

        private void EmployeeManagementForm_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Admin")
            {
                MessageBox.Show("Access denied. Admins only.", "Access denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            try
            {
                dataGridView1.DataSource = DatabaseAccessHelper.GetEmployees();

                if (dataGridView1.Columns.Contains("id"))
                {
                    dataGridView1.Columns["id"].Visible = true;
                    dataGridView1.Columns["id"].HeaderText = "Employee ID";

                    dataGridView1.CellFormatting -= DataGridView1_CellFormatting;
                    dataGridView1.CellFormatting += DataGridView1_CellFormatting;
                }

                if (dataGridView1.Columns.Contains("first_name"))
                    dataGridView1.Columns["first_name"].Visible = false;

                if (dataGridView1.Columns.Contains("middle_initial"))
                    dataGridView1.Columns["middle_initial"].Visible = false;

                if (dataGridView1.Columns.Contains("last_name"))
                    dataGridView1.Columns["last_name"].Visible = false;
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError(ex, "Load failed");
            }
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns.Contains("id") &&
                e.ColumnIndex == dataGridView1.Columns["id"].Index &&
                e.Value is int)
            {
                e.Value = "EMP-" + Convert.ToInt32(e.Value).ToString("D3");
                e.FormattingApplied = true;
            }
        }

        private bool TryReadInputs(bool passwordOptional, out EmployeeRecord record, out string password)
        {
            record = new EmployeeRecord();
            password = textBox7.Text.Trim();

            string firstNameText = firstName.Text.Trim();
            string middleInitialText = middleName.Text.Trim();
            string lastNameText = lastName.Text.Trim();
            string ageText = textBox2.Text.Trim();
            string gender = cmbGender.SelectedItem?.ToString() ?? "";
            string maritalStatus = cmbMaritalStatus.SelectedItem?.ToString() ?? "";
            string position = textBox8.Text.Trim();
            string accountName = textBox6.Text.Trim();
            string email = textBox9.Text.Trim();
            string salaryText = textBox10.Text.Trim();

            if (string.IsNullOrWhiteSpace(firstNameText) ||
                string.IsNullOrWhiteSpace(lastNameText) ||
                string.IsNullOrWhiteSpace(ageText) ||
                string.IsNullOrWhiteSpace(gender) ||
                string.IsNullOrWhiteSpace(maritalStatus) ||
                string.IsNullOrWhiteSpace(accountName) ||
                string.IsNullOrWhiteSpace(position) ||
                string.IsNullOrWhiteSpace(email) ||
                (!passwordOptional && string.IsNullOrWhiteSpace(password)))
            {
                MessageBox.Show("Complete info please", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(ageText, out int parsedAge) || parsedAge < 0 || parsedAge > 120)
            {
                MessageBox.Show("Age must be a whole number between 0 and 120.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(password) && password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(salaryText, out decimal parsedSalary) || parsedSalary < 0)
            {
                MessageBox.Show("Salary must be a valid, non-negative number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            DateTime selectedBirthday = dtpBirthday.Value.Date;
            if (originalBirthday.HasValue && selectedBirthday == originalBirthday.Value.Date)
            {
                record.Birthday = originalBirthday.Value;
            }
            else
            {
                if (selectedBirthday > DateTime.Today)
                {
                    MessageBox.Show("Birthday cannot be in the future.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                record.Birthday = selectedBirthday;
            }

            record.FirstName = firstNameText;
            record.MiddleInitial = middleInitialText;
            record.LastName = lastNameText;
            record.Age = parsedAge;
            record.Gender = gender;
            record.MaritalStatus = maritalStatus;
            record.AccountName = accountName;
            record.Position = position;
            record.Email = email;
            record.Salary = parsedSalary;

            return true;
        }

        private void addEmployee_Click(object sender, EventArgs e)
        {
            using (var dialog = new EmployeeDetailsForm { RequirePassword = true })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                CopyDialogToInputs(dialog);
            }

            SaveNewEmployee();
        }

        private void SaveNewEmployee()
        {
            if (!TryReadInputs(false, out EmployeeRecord record, out string password))
                return;

            try
            {
                DatabaseAccessHelper.InsertEmployee(record, password);
                MessageBox.Show("Successful", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                LoadData();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError(ex, "Save failed");
            }
        }

        private void update_Click(object sender, EventArgs e)
        {
            if (edit == null)
            {
                MessageBox.Show("Double-click a row first, then click Update.",
                    "No row selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var dialog = new EmployeeDetailsForm())
            {
                CopyInputsToDialog(dialog);

                if (dialog.ShowDialog(this) != DialogResult.OK)
                    return;

                CopyDialogToInputs(dialog);
            }

            UpdateEmployee();
        }

        private void UpdateEmployee()
        {
            if (edit == null)
                return;

            if (!TryReadInputs(true, out EmployeeRecord record, out string password))
                return;

            record.Id = edit.Value;

            try
            {
                string passwordToSend = string.IsNullOrWhiteSpace(password) ? null : password;
                int rows = DatabaseAccessHelper.UpdateEmployee(record, passwordToSend);

                if (rows == 0)
                    MessageBox.Show("That employee no longer exists.", "Update failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Updated successfully!", "Updated",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                edit = null;
                ClearInputs();
                LoadData();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError(ex, "Update failed");
            }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            if (edit == null)
            {
                MessageBox.Show("Double-click a row first, then click Drop.",
                    "No row selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string employeeName = (firstName.Text + " " + lastName.Text).Trim();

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
                int rows = DatabaseAccessHelper.DeleteEmployee(edit.Value);

                if (rows == 0)
                    MessageBox.Show("That employee no longer exists.", "Drop failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Dropped.", "Complete",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                edit = null;
                ClearInputs();
                LoadData();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError(ex, "Drop failed");
            }
        }

        private void promote_Click(object sender, EventArgs e)
        {
            if (edit == null)
            {
                MessageBox.Show("Double-click a row first, then click Promote.",
                    "No row selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int employeeId = edit.Value;

            if (employeeId == Session.EmployeeId && Session.EmployeeId != 0)
            {
                MessageBox.Show("You cannot change your own admin status.",
                    "Action denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool newAdminStatus = !DatabaseAccessHelper.IsAdmin(employeeId);
                string message = newAdminStatus
                    ? "Promote this employee to admin?"
                    : "Demote this employee from admin?";

                if (MessageBox.Show(message, "Confirm Action",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }

                int rows = DatabaseAccessHelper.SetAdminStatus(employeeId, newAdminStatus);

                if (rows == 0)
                    MessageBox.Show("That employee no longer exists.", "Action failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show(
                        newAdminStatus ? "Employee promoted to admin." : "Employee demoted from admin.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadData();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Cannot change admin status: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (row.Cells["id"].Value == null)
                return;

            edit = Convert.ToInt32(row.Cells["id"].Value);

            firstName.Text = row.Cells["first_name"].Value?.ToString() ?? "";
            middleName.Text = row.Cells["middle_initial"].Value?.ToString() ?? "";
            lastName.Text = row.Cells["last_name"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["age"].Value?.ToString() ?? "";

            cmbGender.SelectedItem = row.Cells["gender"].Value?.ToString() ?? "";
            cmbMaritalStatus.SelectedItem = row.Cells["maritalstatus"].Value?.ToString() ?? "";
            textBox8.Text = row.Cells["position"].Value?.ToString() ?? "";

            if (row.Cells["birthday"].Value is DateTime date)
            {
                dtpBirthday.Value = date;
                originalBirthday = date;
            }

            textBox6.Text = row.Cells["accountname"].Value?.ToString() ?? "";
            textBox7.Text = "";
            textBox9.Text = row.Cells["email"].Value?.ToString() ?? "";
            textBox10.Text = row.Cells["salary"].Value?.ToString() ?? "0";
        }

        private void CopyInputsToDialog(EmployeeDetailsForm dialog)
        {
            dialog.FirstNameValue = firstName.Text;
            dialog.MiddleNameValue = middleName.Text;
            dialog.LastNameValue = lastName.Text;
            dialog.AgeValue = textBox2.Text;
            dialog.GenderValue = cmbGender.SelectedItem?.ToString() ?? "";
            dialog.BirthdayValue = dtpBirthday.Value;
            dialog.MaritalStatusValue = cmbMaritalStatus.SelectedItem?.ToString() ?? "";
            dialog.AccountNameValue = textBox6.Text;
            dialog.PositionValue = textBox8.Text;
            dialog.EmailValue = textBox9.Text;
            dialog.SalaryValue = textBox10.Text;
            dialog.PasswordValue = "";
        }

        private void CopyDialogToInputs(EmployeeDetailsForm dialog)
        {
            firstName.Text = dialog.FirstNameValue;
            middleName.Text = dialog.MiddleNameValue;
            lastName.Text = dialog.LastNameValue;
            textBox2.Text = dialog.AgeValue;
            cmbGender.SelectedItem = dialog.GenderValue;
            dtpBirthday.Value = dialog.BirthdayValue;
            cmbMaritalStatus.SelectedItem = dialog.MaritalStatusValue;
            textBox6.Text = dialog.AccountNameValue;
            textBox7.Text = dialog.PasswordValue;
            textBox8.Text = dialog.PositionValue;
            textBox9.Text = dialog.EmailValue;
            textBox10.Text = dialog.SalaryValue;
        }

        private static void ShowDatabaseError(DataAccessException ex, string title)
        {
            if (ex.IsUniqueViolation)
            {
                MessageBox.Show("An employee with that account name or email already exists.",
                    title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ex.IsConnectionError)
            {
                string detail = ex.InnerException == null
                    ? "(no details available)"
                    : ex.InnerException.Message;

                MessageBox.Show("Cannot reach the database.\n\n" + detail,
                    title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string message = ex.InnerException == null
                ? ex.Message
                : ex.InnerException.Message;

            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ClearInputs()
        {
            firstName.Clear();
            middleName.Clear();
            lastName.Clear();
            textBox2.Clear();
            cmbGender.SelectedIndex = -1;
            cmbMaritalStatus.SelectedIndex = -1;
            originalBirthday = null;
            dtpBirthday.Value = DateTime.Today;
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();
        }

        private void label6_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}