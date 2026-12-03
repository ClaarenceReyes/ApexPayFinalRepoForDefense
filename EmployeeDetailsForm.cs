using System;
using System.Text.RegularExpressions;
using System.ComponentModel;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeDetailsForm : Form
    {
        [System.ComponentModel.DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool RequirePassword { get; set; }


        [System.ComponentModel.DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string FirstNameValue
        {
            get => firstName.Text;
            set => firstName.Text = value ?? "";
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MiddleNameValue
        {
            get => middleName.Text;
            set => middleName.Text = value ?? "";
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LastNameValue
        {
            get => lastName.Text;
            set => lastName.Text = value ?? "";
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AgeValue
        {
            get => age.Text;
            set => age.Text = value ?? "";
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string GenderValue
        {
            get => gender.SelectedItem?.ToString() ?? "";
            set => gender.SelectedItem = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime BirthdayValue
        {
            get => birthday.Value;
            set
            {
                if (value >= birthday.MinDate && value <= birthday.MaxDate)
                    birthday.Value = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string MaritalStatusValue
        {
            get => maritalStatus.SelectedItem?.ToString() ?? "";
            set => maritalStatus.SelectedItem = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string AccountNameValue
        {
            get => accountName.Text;
            set => accountName.Text = value ?? "";
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PasswordValue
        {
            get => password.Text;
            set => password.Text = value ?? "";
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string PositionValue
        {
            get => position.Text;
            set => position.Text = value ?? "";
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string EmailValue
        {
            get => email.Text;
            set => email.Text = value ?? "";
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SalaryValue
        {
            get => salary.Text;
            set => salary.Text = value ?? "";
        }

        public EmployeeDetailsForm()
        {
            InitializeComponent();
        }

        internal EmployeeRecord GetEmployeeRecord()
        {
            return new EmployeeRecord
            {
                FirstName = FirstNameValue.Trim(),
                MiddleInitial = MiddleNameValue.Trim(),
                LastName = LastNameValue.Trim(),
                Age = int.Parse(AgeValue.Trim()),
                Gender = GenderValue,
                Birthday = BirthdayValue.Date,
                MaritalStatus = MaritalStatusValue,
                AccountName = AccountNameValue.Trim(),
                Position = PositionValue.Trim(),
                Email = EmailValue.Trim(),
                Salary = decimal.Parse(SalaryValue.Trim())
            };
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(firstName.Text) ||
                string.IsNullOrWhiteSpace(lastName.Text) ||
                string.IsNullOrWhiteSpace(age.Text) ||
                gender.SelectedIndex < 0 ||
                maritalStatus.SelectedIndex < 0 ||
                string.IsNullOrWhiteSpace(accountName.Text) ||
                string.IsNullOrWhiteSpace(position.Text) ||
                string.IsNullOrWhiteSpace(email.Text) ||
                string.IsNullOrWhiteSpace(salary.Text) ||
                (RequirePassword && string.IsNullOrWhiteSpace(password.Text)))
            {
                MessageBox.Show(
                    "Complete all required fields.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(age.Text.Trim(), out int parsedAge) ||
                parsedAge < 0 || parsedAge > 120)
            {
                MessageBox.Show(
                    "Age must be a whole number between 0 and 120.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(password.Text) &&
                password.Text.Trim().Length < 8)
            {
                MessageBox.Show(
                    "Password must be at least 8 characters.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!Regex.IsMatch(email.Text.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(salary.Text.Trim(), out decimal parsedSalary) ||
                parsedSalary < 0)
            {
                MessageBox.Show(
                    "Salary must be a valid, non-negative number.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (birthday.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "Birthday cannot be in the future.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void EmployeeDetailsForm_Load(object sender, EventArgs e)
        {

        }

        private void showPassword_CheckedChanged(object sender, EventArgs e)
        {
            password.UseSystemPasswordChar = !showPassword.Checked;
        }
    }
}