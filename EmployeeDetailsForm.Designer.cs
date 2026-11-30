namespace ApexPay
{
    partial class EmployeeDetailsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.labelFirstName = new System.Windows.Forms.Label();
            this.labelMiddleName = new System.Windows.Forms.Label();
            this.labelLastName = new System.Windows.Forms.Label();
            this.labelAge = new System.Windows.Forms.Label();
            this.labelGender = new System.Windows.Forms.Label();
            this.labelBirthday = new System.Windows.Forms.Label();
            this.labelMaritalStatus = new System.Windows.Forms.Label();
            this.labelAccountName = new System.Windows.Forms.Label();
            this.labelPassword = new System.Windows.Forms.Label();
            this.labelPosition = new System.Windows.Forms.Label();
            this.labelEmail = new System.Windows.Forms.Label();
            this.labelSalary = new System.Windows.Forms.Label();

            this.firstName = new System.Windows.Forms.TextBox();
            this.middleName = new System.Windows.Forms.TextBox();
            this.lastName = new System.Windows.Forms.TextBox();
            this.age = new System.Windows.Forms.TextBox();
            this.gender = new System.Windows.Forms.ComboBox();
            this.birthday = new System.Windows.Forms.DateTimePicker();
            this.maritalStatus = new System.Windows.Forms.ComboBox();
            this.accountName = new System.Windows.Forms.TextBox();
            this.password = new System.Windows.Forms.TextBox();
            this.position = new System.Windows.Forms.TextBox();
            this.email = new System.Windows.Forms.TextBox();
            this.salary = new System.Windows.Forms.TextBox();

            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.SuspendLayout();

            ConfigureLabel(this.labelFirstName, "First Name", 24, 22);
            ConfigureLabel(this.labelMiddleName, "Middle Initial", 24, 58);
            ConfigureLabel(this.labelLastName, "Last Name", 24, 94);
            ConfigureLabel(this.labelAge, "Age", 24, 130);
            ConfigureLabel(this.labelGender, "Gender", 24, 166);
            ConfigureLabel(this.labelBirthday, "Birthday", 24, 202);
            ConfigureLabel(this.labelMaritalStatus, "Marital Status", 24, 238);
            ConfigureLabel(this.labelAccountName, "Account Name", 24, 274);
            ConfigureLabel(this.labelPassword, "Password", 24, 310);
            ConfigureLabel(this.labelPosition, "Position", 24, 346);
            ConfigureLabel(this.labelEmail, "Email", 24, 382);
            ConfigureLabel(this.labelSalary, "Salary", 24, 418);

            ConfigureTextBox(this.firstName, 150, 22);
            ConfigureTextBox(this.middleName, 150, 58);
            ConfigureTextBox(this.lastName, 150, 94);
            ConfigureTextBox(this.age, 150, 130);
            ConfigureTextBox(this.accountName, 150, 274);
            ConfigureTextBox(this.password, 150, 310);
            ConfigureTextBox(this.position, 150, 346);
            ConfigureTextBox(this.email, 150, 382);
            ConfigureTextBox(this.salary, 150, 418);

            this.gender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.gender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            this.gender.Location = new System.Drawing.Point(150, 166);
            this.gender.Name = "gender";
            this.gender.Size = new System.Drawing.Size(280, 23);
            this.gender.TabIndex = 4;

            this.birthday.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.birthday.CustomFormat = "yyyy-MM-dd";
            this.birthday.Location = new System.Drawing.Point(150, 202);
            this.birthday.Name = "birthday";
            this.birthday.Size = new System.Drawing.Size(280, 23);
            this.birthday.TabIndex = 5;

            this.maritalStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.maritalStatus.Items.AddRange(new object[]
            {
                "Single", "Married", "Divorced", "Widowed"
            });
            this.maritalStatus.Location = new System.Drawing.Point(150, 238);
            this.maritalStatus.Name = "maritalStatus";
            this.maritalStatus.Size = new System.Drawing.Size(280, 23);
            this.maritalStatus.TabIndex = 6;

            this.password.UseSystemPasswordChar = true;

            this.btnSave.Location = new System.Drawing.Point(250, 470);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(85, 32);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnCancel.Location = new System.Drawing.Point(345, 470);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(85, 32);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;

            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(454, 525);

            this.Controls.Add(this.labelFirstName);
            this.Controls.Add(this.labelMiddleName);
            this.Controls.Add(this.labelLastName);
            this.Controls.Add(this.labelAge);
            this.Controls.Add(this.labelGender);
            this.Controls.Add(this.labelBirthday);
            this.Controls.Add(this.labelMaritalStatus);
            this.Controls.Add(this.labelAccountName);
            this.Controls.Add(this.labelPassword);
            this.Controls.Add(this.labelPosition);
            this.Controls.Add(this.labelEmail);
            this.Controls.Add(this.labelSalary);

            this.Controls.Add(this.firstName);
            this.Controls.Add(this.middleName);
            this.Controls.Add(this.lastName);
            this.Controls.Add(this.age);
            this.Controls.Add(this.gender);
            this.Controls.Add(this.birthday);
            this.Controls.Add(this.maritalStatus);
            this.Controls.Add(this.accountName);
            this.Controls.Add(this.password);
            this.Controls.Add(this.position);
            this.Controls.Add(this.email);
            this.Controls.Add(this.salary);

            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EmployeeDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Employee Details";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void ConfigureLabel(System.Windows.Forms.Label label, string text, int x, int y)
        {
            label.AutoSize = true;
            label.Location = new System.Drawing.Point(x, y + 4);
            label.Name = "label" + text.Replace(" ", "");
            label.Size = new System.Drawing.Size(80, 15);
            label.Text = text;
        }

        private void ConfigureTextBox(System.Windows.Forms.TextBox textBox, int x, int y)
        {
            textBox.Location = new System.Drawing.Point(x, y);
            textBox.Size = new System.Drawing.Size(280, 23);
        }

        private System.Windows.Forms.Label labelFirstName;
        private System.Windows.Forms.Label labelMiddleName;
        private System.Windows.Forms.Label labelLastName;
        private System.Windows.Forms.Label labelAge;
        private System.Windows.Forms.Label labelGender;
        private System.Windows.Forms.Label labelBirthday;
        private System.Windows.Forms.Label labelMaritalStatus;
        private System.Windows.Forms.Label labelAccountName;
        private System.Windows.Forms.Label labelPassword;
        private System.Windows.Forms.Label labelPosition;
        private System.Windows.Forms.Label labelEmail;
        private System.Windows.Forms.Label labelSalary;

        private System.Windows.Forms.TextBox firstName;
        private System.Windows.Forms.TextBox middleName;
        private System.Windows.Forms.TextBox lastName;
        private System.Windows.Forms.TextBox age;
        private System.Windows.Forms.ComboBox gender;
        private System.Windows.Forms.DateTimePicker birthday;
        private System.Windows.Forms.ComboBox maritalStatus;
        private System.Windows.Forms.TextBox accountName;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.TextBox position;
        private System.Windows.Forms.TextBox email;
        private System.Windows.Forms.TextBox salary;

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}