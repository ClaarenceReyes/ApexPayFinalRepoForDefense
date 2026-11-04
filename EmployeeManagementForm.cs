using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeManagementForm : Form
    {

        private int? edit = null;

        public EmployeeManagementForm()
        {
            InitializeComponent();
        }

        
        private void EmployeeManagementForm_Load(object sender, EventArgs e)
        {
            
            //method to check if the user is an admin before showing all emplyee information
            if (Session.Role != "Admin")
            {
                MessageBox.Show("Access denied. Admins only.", "Access denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            // Configure DataGridView properties to make it read-only and prevent user edits
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Load employee data into the DataGridView
            LoadData();
        }

        // method to load employee data from the database and display it in the DataGridView
        private void LoadData()
        {
            try
            {
                dataGridView1.DataSource =
                    DatabaseAccessHelper.GetEmployees();

                if (dataGridView1.Columns.Contains("id"))
                    dataGridView1.Columns["id"].Visible = false;

                if (dataGridView1.Columns.Contains("admin_access"))
                {
                    dataGridView1.Columns["admin_access"].HeaderText =
                        "Admin Access";

                    dataGridView1.Columns["admin_access"].DefaultCellStyle.Alignment =
                        DataGridViewContentAlignment.MiddleCenter;
                }
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError(ex, "Load failed");
            }
        }

        // Method to read and validate user inputs from the form, returning an EmployeeRecord and password if valid
        private bool TryReadInputs(bool passwordOptional,
                                   out EmployeeRecord record,
                                   out string password)
        {
            record = new EmployeeRecord();
            password = "";

            string name = textBox1.Text.Trim();
            string ageText = textBox2.Text.Trim();
            string gender = textBox3.Text.Trim();
            string birthdayText = textBox4.Text.Trim();
            string maritalstatus = textBox5.Text.Trim();
            string accountname = textBox6.Text.Trim();
            string position = textBox8.Text.Trim();
            string email = textBox9.Text.Trim();
            password = textBox7.Text.Trim();
            string salaryText = textBox10.Text.Trim();

            bool passwordIsEmpty = string.IsNullOrWhiteSpace(password);

            // Validate that all required fields are filled in, and that password is provided if not optional
            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(ageText) ||
                string.IsNullOrWhiteSpace(gender) ||
                string.IsNullOrWhiteSpace(birthdayText) ||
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

            int age;
            // Validate that age is a whole number and within a reasonable range
            if (!int.TryParse(ageText, out age))
            {
                MessageBox.Show("Age must be a whole number.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            // Validate that age is within a reasonable range (0-120)
            if (age < 0 || age > 120)
            {
                MessageBox.Show("Age must be between 0 and 120.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate that birthday is a valid date in the format "yyyy-MM-dd"
            DateTime birthday;
            if (!DateTime.TryParseExact(birthdayText, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out birthday))
            {
                MessageBox.Show("Birthday must be a valid date in yyyy-MM-dd format.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate that birthday is not in the future
            if (birthday.Date > DateTime.Today)
            {
                MessageBox.Show("Birthday cannot be in the future.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate that password is at least 8 characters long if provided
            if (!passwordIsEmpty && password.Length < 8)
            {
                MessageBox.Show("Password must be at least 8 characters.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate that email is in a valid format using a regular expression
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Please enter a valid email address.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate that salary is a valid decimal number and not negative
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

            // Assign validated values to the EmployeeRecord
            record.Name = name;
            record.Age = age;
            record.Gender = gender;
            record.Birthday = birthday.Date;
            record.MaritalStatus = maritalstatus;
            record.AccountName = accountname;
            record.Position = position;
            record.Email = email;
            record.Salary = salary;
            return true;
        }

        // add an employee to the database when the "Add Employee" button is clicked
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

        // update an existing employee in the database when the "Update" button is clicked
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

        // delete an existing employee from the database when the "Delete" button is clicked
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

        // promote or demote an employee's admin status when the "Promote" button is clicked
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
                {
                    MessageBox.Show("That employee no longer exists.", "Action failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show(
                        newAdminStatus ? "Employee promoted to admin." : "Employee demoted from admin.",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadData();
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show("Cannot change admin status: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Event handler for double-clicking a cell in the DataGridView to populate the input fields with the selected employee's data
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            if (row.Cells["id"].Value == null) return;

            edit = Convert.ToInt32(row.Cells["id"].Value);

            textBox1.Text = row.Cells["name"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["age"].Value?.ToString() ?? "";
            textBox3.Text = row.Cells["gender"].Value?.ToString() ?? "";
            textBox4.Text = row.Cells["birthday"].Value is DateTime dt
                ? dt.ToString("yyyy-MM-dd")
                : "";
            textBox5.Text = row.Cells["maritalstatus"].Value?.ToString() ?? "";
            textBox6.Text = row.Cells["accountname"].Value?.ToString() ?? "";
            textBox7.Text = "";
            textBox8.Text = row.Cells["position"].Value?.ToString() ?? "";
            textBox9.Text = row.Cells["email"].Value?.ToString() ?? "";
            textBox10.Text = row.Cells["salary"].Value?.ToString() ?? "0";
            textBox7.Focus();
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            textBox7.Clear();
            textBox8.Clear();
            textBox9.Clear();
            textBox1.Focus();
            textBox10.Clear();
        }

        // Method to show database errors in a user-friendly way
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




        //napindot ko sorry
        private void label6_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}