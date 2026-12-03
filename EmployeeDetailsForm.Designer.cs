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
            labelFirstName = new Label();
            labelMiddleName = new Label();
            labelLastName = new Label();
            labelAge = new Label();
            labelGender = new Label();
            labelBirthday = new Label();
            labelMaritalStatus = new Label();
            labelAccountName = new Label();
            labelPassword = new Label();
            labelPosition = new Label();
            labelEmail = new Label();
            labelSalary = new Label();
            firstName = new TextBox();
            middleName = new TextBox();
            lastName = new TextBox();
            age = new TextBox();
            gender = new ComboBox();
            birthday = new DateTimePicker();
            maritalStatus = new ComboBox();
            accountName = new TextBox();
            password = new TextBox();
            showPassword = new CheckBox();
            position = new TextBox();
            email = new TextBox();
            salary = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // labelFirstName
            // 
            labelFirstName.AutoSize = true;
            labelFirstName.Location = new Point(24, 30);
            labelFirstName.Name = "labelFirstName";
            labelFirstName.Size = new Size(64, 15);
            labelFirstName.TabIndex = 0;
            labelFirstName.Text = "First Name";
            // 
            // labelMiddleName
            // 
            labelMiddleName.AutoSize = true;
            labelMiddleName.Location = new Point(400, 30);
            labelMiddleName.Name = "labelMiddleName";
            labelMiddleName.Size = new Size(79, 15);
            labelMiddleName.TabIndex = 1;
            labelMiddleName.Text = "Middle Name";
            // 
            // labelLastName
            // 
            labelLastName.AutoSize = true;
            labelLastName.Location = new Point(24, 100);
            labelLastName.Name = "labelLastName";
            labelLastName.Size = new Size(63, 15);
            labelLastName.TabIndex = 2;
            labelLastName.Text = "Last Name";
            // 
            // labelAge
            // 
            labelAge.AutoSize = true;
            labelAge.Location = new Point(400, 100);
            labelAge.Name = "labelAge";
            labelAge.Size = new Size(28, 15);
            labelAge.TabIndex = 3;
            labelAge.Text = "Age";
            // 
            // labelGender
            // 
            labelGender.AutoSize = true;
            labelGender.Location = new Point(24, 170);
            labelGender.Name = "labelGender";
            labelGender.Size = new Size(45, 15);
            labelGender.TabIndex = 4;
            labelGender.Text = "Gender";
            // 
            // labelBirthday
            // 
            labelBirthday.AutoSize = true;
            labelBirthday.Location = new Point(400, 170);
            labelBirthday.Name = "labelBirthday";
            labelBirthday.Size = new Size(51, 15);
            labelBirthday.TabIndex = 5;
            labelBirthday.Text = "Birthday";
            // 
            // labelMaritalStatus
            // 
            labelMaritalStatus.AutoSize = true;
            labelMaritalStatus.Location = new Point(24, 240);
            labelMaritalStatus.Name = "labelMaritalStatus";
            labelMaritalStatus.Size = new Size(79, 15);
            labelMaritalStatus.TabIndex = 6;
            labelMaritalStatus.Text = "Marital Status";
            // 
            // labelAccountName
            // 
            labelAccountName.AutoSize = true;
            labelAccountName.Location = new Point(400, 240);
            labelAccountName.Name = "labelAccountName";
            labelAccountName.Size = new Size(87, 15);
            labelAccountName.TabIndex = 7;
            labelAccountName.Text = "Account Name";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Location = new Point(24, 310);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(57, 15);
            labelPassword.TabIndex = 8;
            labelPassword.Text = "Password";
            // 
            // labelPosition
            // 
            labelPosition.AutoSize = true;
            labelPosition.Location = new Point(400, 310);
            labelPosition.Name = "labelPosition";
            labelPosition.Size = new Size(50, 15);
            labelPosition.TabIndex = 9;
            labelPosition.Text = "Position";
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(24, 380);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(36, 15);
            labelEmail.TabIndex = 10;
            labelEmail.Text = "Email";
            // 
            // labelSalary
            // 
            labelSalary.AutoSize = true;
            labelSalary.Location = new Point(400, 380);
            labelSalary.Name = "labelSalary";
            labelSalary.Size = new Size(38, 15);
            labelSalary.TabIndex = 11;
            labelSalary.Text = "Salary";
            // 
            // firstName
            // 
            firstName.Location = new Point(24, 52);
            firstName.Name = "firstName";
            firstName.Size = new Size(330, 23);
            firstName.TabIndex = 0;
            // 
            // middleName
            // 
            middleName.Location = new Point(400, 52);
            middleName.Name = "middleName";
            middleName.Size = new Size(350, 23);
            middleName.TabIndex = 1;
            // 
            // lastName
            // 
            lastName.Location = new Point(24, 122);
            lastName.Name = "lastName";
            lastName.Size = new Size(330, 23);
            lastName.TabIndex = 2;
            // 
            // age
            // 
            age.Location = new Point(400, 122);
            age.Name = "age";
            age.Size = new Size(350, 23);
            age.TabIndex = 3;
            // 
            // gender
            // 
            gender.DropDownStyle = ComboBoxStyle.DropDownList;
            gender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            gender.Location = new Point(24, 192);
            gender.Name = "gender";
            gender.Size = new Size(330, 23);
            gender.TabIndex = 4;
            // 
            // birthday
            // 
            birthday.CustomFormat = "yyyy-MM-dd";
            birthday.Format = DateTimePickerFormat.Custom;
            birthday.Location = new Point(400, 192);
            birthday.Name = "birthday";
            birthday.Size = new Size(350, 23);
            birthday.TabIndex = 5;
            // 
            // maritalStatus
            // 
            maritalStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            maritalStatus.Items.AddRange(new object[] { "Single", "Married", "Divorced", "Widowed" });
            maritalStatus.Location = new Point(24, 262);
            maritalStatus.Name = "maritalStatus";
            maritalStatus.Size = new Size(330, 23);
            maritalStatus.TabIndex = 6;
            // 
            // accountName
            // 
            accountName.Location = new Point(400, 262);
            accountName.Name = "accountName";
            accountName.Size = new Size(350, 23);
            accountName.TabIndex = 7;
            // 
            // password
            // 
            password.Location = new Point(24, 332);
            password.Name = "password";
            password.Size = new Size(330, 23);
            password.TabIndex = 8;
            password.UseSystemPasswordChar = true;
            // 
            // showPassword
            // 
            showPassword.AutoSize = true;
            showPassword.Location = new Point(24, 358);
            showPassword.Name = "showPassword";
            showPassword.Size = new Size(103, 19);
            showPassword.TabIndex = 9;
            showPassword.Text = "Show password";
            showPassword.UseVisualStyleBackColor = true;
            showPassword.CheckedChanged += showPassword_CheckedChanged;
            // 
            // position
            // 
            position.Location = new Point(400, 332);
            position.Name = "position";
            position.Size = new Size(350, 23);
            position.TabIndex = 10;
            // 
            // email
            // 
            email.Location = new Point(24, 402);
            email.Name = "email";
            email.Size = new Size(330, 23);
            email.TabIndex = 11;
            // 
            // salary
            // 
            salary.Location = new Point(400, 402);
            salary.Name = "salary";
            salary.Size = new Size(350, 23);
            salary.TabIndex = 12;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(570, 470);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(85, 32);
            btnSave.TabIndex = 13;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(665, 470);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(85, 32);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // EmployeeDetailsForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            CancelButton = btnCancel;
            ClientSize = new Size(780, 530);
            Controls.Add(labelFirstName);
            Controls.Add(labelMiddleName);
            Controls.Add(labelLastName);
            Controls.Add(labelAge);
            Controls.Add(labelGender);
            Controls.Add(labelBirthday);
            Controls.Add(labelMaritalStatus);
            Controls.Add(labelAccountName);
            Controls.Add(labelPassword);
            Controls.Add(labelPosition);
            Controls.Add(labelEmail);
            Controls.Add(labelSalary);
            Controls.Add(firstName);
            Controls.Add(middleName);
            Controls.Add(lastName);
            Controls.Add(age);
            Controls.Add(gender);
            Controls.Add(birthday);
            Controls.Add(maritalStatus);
            Controls.Add(accountName);
            Controls.Add(password);
            Controls.Add(showPassword);
            Controls.Add(position);
            Controls.Add(email);
            Controls.Add(salary);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "EmployeeDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Employee Details";
            Load += EmployeeDetailsForm_Load;
            ResumeLayout(false);
            PerformLayout();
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
        private System.Windows.Forms.CheckBox showPassword;
        private System.Windows.Forms.TextBox position;
        private System.Windows.Forms.TextBox email;
        private System.Windows.Forms.TextBox salary;

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}