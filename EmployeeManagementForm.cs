using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeManagementForm : Form
    {
        private int? edit = null;

        // Variables to track original values when editing
        private DateTime? originalBirthday = null;
        private string originalPosition = null;
        private string originalGender = null;
        private string originalMaritalStatus = null;

        public EmployeeManagementForm()
        {
            InitializeComponent();
        }

        // Check if the user is an admin before showing employee information
        private void EmployeeManagementForm_Load(object sender, EventArgs e)
        {
            if (Session.Role != "Admin")
            {
                MessageBox.Show("Access denied. Admins only.", "Access denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            // Configure DataGridView properties
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            LoadData();
        }

        // Load employee data from the database and display it
        private void LoadData()
        {
            try
            {
                dataGridView1.DataSource = DatabaseAccessHelper.GetEmployees();

                if (dataGridView1.Columns.Contains("id"))
                {
                    dataGridView1.Columns["id"].Visible = true;
                    dataGridView1.Columns["id"].HeaderText = "Employee ID";

                    // Prevent adding the event multiple times
                    dataGridView1.CellFormatting -= DataGridView1_CellFormatting;
                    dataGridView1.CellFormatting += DataGridView1_CellFormatting;
                }

                // Hide the split names so the grid looks clean
                if (dataGridView1.Columns.Contains("first_name")) dataGridView1.Columns["first_name"].Visible = false;
                if (dataGridView1.Columns.Contains("middle_initial")) dataGridView1.Columns["middle_initial"].Visible = false;
                if (dataGridView1.Columns.Contains("last_name")) dataGridView1.Columns["last_name"].Visible = false;
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError(ex, "Load failed");
            }
        }

        // Format Employee ID to EMP-001
        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["id"].Index && e.Value is int)
            {
                e.Value = "EMP-" + Convert.ToInt32(e.Value).ToString("D3");
                e.FormattingApplied = true;
            }
        }

        // Read and validate user inputs
        private bool TryReadInputs(bool passwordOptional, out EmployeeRecord record, out string password)
        {
            record = new EmployeeRecord();
            password = "";

            string firstNameText = firstName.Text.Trim();
            string middleInitialText = middleName.Text.Trim();
            string lastNameText = lastName.Text.Trim();
            string ageText = textBox2.Text.Trim();

            // Read ComboBox and TextBox values
            string gender = cmbGender.SelectedItem?.ToString() ?? "";
            string maritalstatus = cmbMaritalStatus.SelectedItem?.ToString() ?? "";
            string position = textBox8.Text.Trim();

            string accountname = textBox6.Text.Trim();
            string email = textBox9.Text.Trim();
            password = textBox7.Text.Trim();
            string salaryText = textBox10.Text.Trim();

            bool passwordIsEmpty = string.IsNullOrWhiteSpace(password);

            // Required fields validation
            if (string.IsNullOrWhiteSpace(firstNameText) ||
                string.IsNullOrWhiteSpace(lastNameText) ||
                string.IsNullOrWhiteSpace(ageText) ||
                string.IsNullOrWhiteSpace(gender) ||
                string.IsNullOrWhiteSpace(maritalstatus) ||
                string.IsNullOrWhiteSpace(accountname) ||
                string.IsNullOrWhiteSpace(position) ||
                string.IsNullOrWhiteSpace(email) ||
                (!passwordOptional && passwordIsEmpty))
            {
                MessageBox.Show("Complete info please", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Age
            int age;
            if (!int.TryParse(ageText, out age))
            {
                MessageBox.Show("Age must be a whole number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (age < 0 || age > 120)
            {
                MessageBox.Show("Age must be between 0 and 120.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Password Length
            if (!passwordIsEmpty && password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Email format
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate Salary
            decimal salary;
            if (!decimal.TryParse(salaryText, out salary))
            {
                MessageBox.Show("Salary must be a valid number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (salary < 0)
            {
                MessageBox.Show("Salary cannot be negative.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // --- BIRTHDAY LOGIC ---
            DateTime selectedBirthday = dtpBirthday.Value.Date;
            if (originalBirthday != null && selectedBirthday == originalBirthday.Value.Date)
            {
                record.Birthday = originalBirthday.Value; // Keep old
            }
            else
            {
                if (selectedBirthday > DateTime.Today)
                {
                    MessageBox.Show("Birthday cannot be in the future.", "Validation",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                record.Birthday = selectedBirthday; // Use new
            }

            // Assign validated values to the record
            record.FirstName = firstNameText;
            record.MiddleInitial = middleInitialText;
            record.LastName = lastNameText;
            record.Age = age;
            record.Gender = gender;
            record.MaritalStatus = maritalstatus;
            record.AccountName = accountname;
            record.Position = position;
            record.Email = email;
            record.Salary = salary;

            return true;
        }

        // Add Employee
        private void addEmployee_Click(object sender, EventArgs e)
        {
            EmployeeRecord record;
            string password;

            if (!TryReadInputs(false, out record, out password))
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

        // Update Employee
        private void update_Click(object sender, EventArgs e)
        {
            if (edit == null)
            {
                MessageBox.Show("Double-click a row first, then click Update.",
                    "No row selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idToUpdate = edit.Value;

            EmployeeRecord record;
            string password;
            if (!TryReadInputs(true, out record, out password))
                return;

            record.Id = idToUpdate;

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

        // Delete Employee
        private void delete_Click(object sender, EventArgs e)
        {
            if (edit == null)
            {
                MessageBox.Show("Double-click a row first, then click Delete.",
                    "No row selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idToDelete = edit.Value;

            DialogResult answer = MessageBox.Show(
                "Delete this employee? This cannot be undone.",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (answer != DialogResult.Yes) return;

            try
            {
                int rows = DatabaseAccessHelper.DeleteEmployee(idToDelete);

                if (rows == 0)
                    MessageBox.Show("That employee no longer exists.", "Delete failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                else
                    MessageBox.Show("Deleted.", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                edit = null;
                ClearInputs();
                LoadData();
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError(ex, "Delete failed");
            }
        }

        // Promote/Demote Employee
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
                bool currentlyAdmin = DatabaseAccessHelper.IsAdmin(employeeId);
                bool newAdminStatus = !currentlyAdmin;

                string message = newAdminStatus
                    ? "Promote this employee to admin?"
                    : "Demote this employee from admin?";

                if (MessageBox.Show(message, "Confirm Action",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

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

        // Double-click a row to edit
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (row.Cells["id"].Value == null) return;

            edit = Convert.ToInt32(row.Cells["id"].Value);

            firstName.Text = row.Cells["first_name"].Value?.ToString() ?? "";
            middleName.Text = row.Cells["middle_initial"].Value?.ToString() ?? "";
            lastName.Text = row.Cells["last_name"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["age"].Value?.ToString() ?? "";

            // Capture original values to protect them during Update
            originalGender = row.Cells["gender"].Value?.ToString() ?? "";
            originalMaritalStatus = row.Cells["maritalstatus"].Value?.ToString() ?? "";
            originalPosition = row.Cells["position"].Value?.ToString() ?? "";

            cmbGender.SelectedItem = originalGender;
            cmbMaritalStatus.SelectedItem = originalMaritalStatus;
            textBox8.Text = originalPosition;

            if (row.Cells["birthday"].Value is DateTime dt)
            {
                dtpBirthday.Value = dt;
                originalBirthday = dt; // <-- Save the original date
            }

            textBox6.Text = row.Cells["accountname"].Value?.ToString() ?? "";
            textBox7.Text = "";
            textBox9.Text = row.Cells["email"].Value?.ToString() ?? "";
            textBox10.Text = row.Cells["salary"].Value?.ToString() ?? "0";

            textBox7.Focus();
        }

        // Show Database Errors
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
            string message = ex.InnerException == null ? ex.Message : ex.InnerException.Message;
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Clear Inputs
        private void ClearInputs()
        {
            firstName.Clear();
            middleName.Clear();
            lastName.Clear();
            textBox2.Clear();

            cmbGender.SelectedIndex = -1;
            cmbMaritalStatus.SelectedIndex = -1;

            originalBirthday = null;
            originalPosition = null;
            originalGender = null;
            originalMaritalStatus = null;

            dtpBirthday.Value = DateTime.Today;

            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox10.Clear();

            firstName.Focus();
        }

        // Empty handlers from designer
        private void label6_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}