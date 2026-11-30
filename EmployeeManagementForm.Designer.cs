namespace ApexPay
{
    partial class EmployeeManagementForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            firstName = new TextBox();
            label11 = new Label();
            middleName = new TextBox();
            label12 = new Label();
            lastName = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            cmbGender = new ComboBox();
            label4 = new Label();
            dtpBirthday = new DateTimePicker();
            label5 = new Label();
            cmbMaritalStatus = new ComboBox();
            label6 = new Label();
            textBox6 = new TextBox();
            label7 = new Label();
            textBox7 = new TextBox();
            label8 = new Label();
            textBox8 = new TextBox();
            label9 = new Label();
            textBox9 = new TextBox();
            label10 = new Label();
            textBox10 = new TextBox();
            addEmployee = new Button();
            promote = new Button();
            update = new Button();
            delete = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 30);
            label1.Name = "label1";
            label1.Size = new Size(64, 15);
            label1.TabIndex = 0;
            label1.Text = "First Name";
            // 
            // firstName
            // 
            firstName.Location = new Point(130, 30);
            firstName.Name = "firstName";
            firstName.Size = new Size(200, 23);
            firstName.TabIndex = 1;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(20, 60);
            label11.Name = "label11";
            label11.Size = new Size(76, 15);
            label11.TabIndex = 2;
            label11.Text = "Middle Initial";
            // 
            // middleName
            // 
            middleName.Location = new Point(130, 60);
            middleName.Name = "middleName";
            middleName.Size = new Size(200, 23);
            middleName.TabIndex = 3;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(20, 90);
            label12.Name = "label12";
            label12.Size = new Size(63, 15);
            label12.TabIndex = 4;
            label12.Text = "Last Name";
            // 
            // lastName
            // 
            lastName.Location = new Point(130, 90);
            lastName.Name = "lastName";
            lastName.Size = new Size(200, 23);
            lastName.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 120);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 6;
            label2.Text = "Age";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(130, 120);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 23);
            textBox2.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(20, 150);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 8;
            label3.Text = "Gender";
            // 
            // cmbGender
            // 
            cmbGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGender.Items.AddRange(new object[] { "Male", "Female", "Other" });
            cmbGender.Location = new Point(130, 150);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(200, 23);
            cmbGender.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(20, 180);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 10;
            label4.Text = "Birthday";
            // 
            // dtpBirthday
            // 
            dtpBirthday.CustomFormat = "yyyy-MM-dd";
            dtpBirthday.Format = DateTimePickerFormat.Custom;
            dtpBirthday.Location = new Point(130, 180);
            dtpBirthday.Name = "dtpBirthday";
            dtpBirthday.Size = new Size(200, 23);
            dtpBirthday.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(20, 210);
            label5.Name = "label5";
            label5.Size = new Size(79, 15);
            label5.TabIndex = 12;
            label5.Text = "Marital Status";
            // 
            // cmbMaritalStatus
            // 
            cmbMaritalStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMaritalStatus.Items.AddRange(new object[] { "Single", "Married", "Divorced", "Widowed" });
            cmbMaritalStatus.Location = new Point(130, 210);
            cmbMaritalStatus.Name = "cmbMaritalStatus";
            cmbMaritalStatus.Size = new Size(200, 23);
            cmbMaritalStatus.TabIndex = 13;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(20, 240);
            label6.Name = "label6";
            label6.Size = new Size(87, 15);
            label6.TabIndex = 14;
            label6.Text = "Account Name";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(130, 240);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(200, 23);
            textBox6.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(20, 270);
            label7.Name = "label7";
            label7.Size = new Size(57, 15);
            label7.TabIndex = 16;
            label7.Text = "Password";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(130, 270);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(200, 23);
            textBox7.TabIndex = 17;
            textBox7.UseSystemPasswordChar = true;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(20, 300);
            label8.Name = "label8";
            label8.Size = new Size(50, 15);
            label8.TabIndex = 18;
            label8.Text = "Position";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(130, 300);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(200, 23);
            textBox8.TabIndex = 19;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(20, 330);
            label9.Name = "label9";
            label9.Size = new Size(36, 15);
            label9.TabIndex = 20;
            label9.Text = "Email";
            // 
            // textBox9
            // 
            textBox9.Location = new Point(130, 330);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(200, 23);
            textBox9.TabIndex = 21;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(20, 360);
            label10.Name = "label10";
            label10.Size = new Size(38, 15);
            label10.TabIndex = 22;
            label10.Text = "Salary";
            // 
            // textBox10
            // 
            textBox10.Location = new Point(130, 360);
            textBox10.Name = "textBox10";
            textBox10.PlaceholderText = "e.g. 25000.00";
            textBox10.Size = new Size(200, 23);
            textBox10.TabIndex = 23;
            // 
            // addEmployee
            // 
            addEmployee.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addEmployee.BackColor = Color.Navy;
            addEmployee.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            addEmployee.ForeColor = Color.White;
            addEmployee.Location = new Point(360, 620);
            addEmployee.Name = "addEmployee";
            addEmployee.Size = new Size(150, 55);
            addEmployee.TabIndex = 25;
            addEmployee.Text = "Add Employee";
            addEmployee.UseVisualStyleBackColor = false;
            addEmployee.Click += addEmployee_Click;
            // 
            // promote
            // 
            promote.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            promote.BackColor = Color.Navy;
            promote.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            promote.ForeColor = Color.White;
            promote.Location = new Point(530, 620);
            promote.Name = "promote";
            promote.Size = new Size(150, 55);
            promote.TabIndex = 26;
            promote.Text = "Promote";
            promote.UseVisualStyleBackColor = false;
            promote.Click += promote_Click;
            // 
            // update
            // 
            update.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            update.BackColor = Color.Chartreuse;
            update.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            update.Location = new Point(700, 620);
            update.Name = "update";
            update.Size = new Size(150, 55);
            update.TabIndex = 27;
            update.Text = "Update";
            update.UseVisualStyleBackColor = false;
            update.Click += update_Click;
            // 
            // delete
            // 
            delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            delete.BackColor = Color.Red;
            delete.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            delete.ForeColor = Color.White;
            delete.Location = new Point(870, 620);
            delete.Name = "delete";
            delete.Size = new Size(150, 55);
            delete.TabIndex = 28;
            delete.Text = "Drop";
            delete.UseVisualStyleBackColor = false;
            delete.Click += delete_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.ColumnHeadersHeight = 34;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.Location = new Point(24, 30);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1352, 550);
            dataGridView1.TabIndex = 24;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            // 
            // EmployeeManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1400, 700);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(firstName);
            Controls.Add(label11);
            Controls.Add(middleName);
            Controls.Add(label12);
            Controls.Add(lastName);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(cmbGender);
            Controls.Add(label4);
            Controls.Add(dtpBirthday);
            Controls.Add(label5);
            Controls.Add(cmbMaritalStatus);
            Controls.Add(label6);
            Controls.Add(textBox6);
            Controls.Add(label7);
            Controls.Add(textBox7);
            Controls.Add(label8);
            Controls.Add(textBox8);
            Controls.Add(label9);
            Controls.Add(textBox9);
            Controls.Add(label10);
            Controls.Add(textBox10);
            Controls.Add(addEmployee);
            Controls.Add(promote);
            Controls.Add(update);
            Controls.Add(delete);
            Name = "EmployeeManagementForm";
            Text = "Employee Management";
            Load += EmployeeManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox firstName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox middleName;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox lastName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cmbGender;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpBirthday;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbMaritalStatus;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox textBox9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox textBox10;

        private System.Windows.Forms.Button addEmployee;
        private System.Windows.Forms.Button promote;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Button delete;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}