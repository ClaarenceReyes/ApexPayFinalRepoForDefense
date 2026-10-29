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
                    dataGridView1.Columns["id"].Visible = false;
            }
            catch (DataAccessException ex)
            {
                ShowDatabaseError(ex, "Load failed");
            }
        }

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

            bool passwordIsEmpty = string.IsNullOrWhiteSpace(password);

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

            DateTime birthday;
            if (!DateTime.TryParseExact(birthdayText, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out birthday))
            {
                MessageBox.Show("Birthday must be a valid date in yyyy-MM-dd format.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (birthday.Date > DateTime.Today)
            {
                MessageBox.Show("Birthday cannot be in the future.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!passwordIsEmpty && password.Length < 8)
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

            record.Name = name;
            record.Age = age;
            record.Gender = gender;
            record.Birthday = birthday.Date;
            record.MaritalStatus = maritalstatus;
            record.AccountName = accountname;
            record.Position = position;
            record.Email = email;

            return true;
        }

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
                MessageBox.Show("Cannot reach the database.\n\n" + ex.InnerException.Message,
                    title, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show(ex.InnerException.Message, title,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }




        //napindot ko sorry
        private void label6_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}