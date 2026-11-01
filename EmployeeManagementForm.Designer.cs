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
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            textBox9 = new TextBox();
            textBox10 = new TextBox();
            addEmployee = new Button();
            promote = new Button();
            delete = new Button();
            update = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(33, 32);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 0;
            label1.Text = "FullName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(33, 58);
            label2.Name = "label2";
            label2.Size = new Size(28, 15);
            label2.TabIndex = 1;
            label2.Text = "Age";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(33, 85);
            label3.Name = "label3";
            label3.Size = new Size(45, 15);
            label3.TabIndex = 2;
            label3.Text = "Gender";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(33, 114);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 3;
            label4.Text = "Birthday";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(33, 143);
            label5.Name = "label5";
            label5.Size = new Size(79, 15);
            label5.TabIndex = 4;
            label5.Text = "Marital Status";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(33, 172);
            label6.Name = "label6";
            label6.Size = new Size(87, 15);
            label6.TabIndex = 5;
            label6.Text = "Account Name";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(34, 201);
            label7.Name = "label7";
            label7.Size = new Size(57, 15);
            label7.TabIndex = 6;
            label7.Text = "Password";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(34, 230);
            label8.Name = "label8";
            label8.Size = new Size(50, 15);
            label8.TabIndex = 7;
            label8.Text = "Position";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(34, 259);
            label9.Name = "label9";
            label9.Size = new Size(36, 15);
            label9.TabIndex = 8;
            label9.Text = "Email";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(33, 288);
            label10.Name = "label10";
            label10.Size = new Size(38, 15);
            label10.TabIndex = 23;
            label10.Text = "Salary";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(149, 24);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(206, 23);
            textBox1.TabIndex = 9;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(149, 50);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(206, 23);
            textBox2.TabIndex = 10;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(149, 77);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(206, 23);
            textBox3.TabIndex = 11;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(149, 106);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(206, 23);
            textBox4.TabIndex = 12;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(149, 135);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(206, 23);
            textBox5.TabIndex = 13;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(149, 164);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(206, 23);
            textBox6.TabIndex = 14;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(149, 193);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(206, 23);
            textBox7.TabIndex = 15;
            textBox7.UseSystemPasswordChar = true;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(149, 222);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(206, 23);
            textBox8.TabIndex = 16;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(149, 251);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(206, 23);
            textBox9.TabIndex = 17;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(149, 280);
            textBox10.Name = "textBox10";
            textBox10.PlaceholderText = "e.g. 25000.00";
            textBox10.Size = new Size(206, 23);
            textBox10.TabIndex = 24;
            // 
            // addEmployee
            // 
            addEmployee.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addEmployee.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addEmployee.Location = new Point(232, 320);
            addEmployee.Name = "addEmployee";
            addEmployee.Size = new Size(123, 44);
            addEmployee.TabIndex = 18;
            addEmployee.Text = "Add Employee";
            addEmployee.UseVisualStyleBackColor = true;
            addEmployee.Click += addEmployee_Click;
            // 
            // promote
            // 
            promote.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            promote.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            promote.Location = new Point(1037, 775);
            promote.Name = "promote";
            promote.Size = new Size(123, 44);
            promote.TabIndex = 19;
            promote.Text = "Promote";
            promote.UseVisualStyleBackColor = true;
            promote.Click += promote_Click;
            // 
            // delete
            // 
            delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            delete.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            delete.Location = new Point(1182, 775);
            delete.Name = "delete";
            delete.Size = new Size(123, 44);
            delete.TabIndex = 20;
            delete.Text = "Delete";
            delete.UseVisualStyleBackColor = true;
            delete.Click += delete_Click;
            // 
            // update
            // 
            update.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            update.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            update.Location = new Point(1324, 775);
            update.Name = "update";
            update.Size = new Size(123, 44);
            update.TabIndex = 21;
            update.Text = "Update";
            update.UseVisualStyleBackColor = true;
            update.Click += update_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(435, 58);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1012, 715);
            dataGridView1.TabIndex = 22;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            // 
            // EmployeeManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1477, 831);
            Controls.Add(dataGridView1);
            Controls.Add(update);
            Controls.Add(delete);
            Controls.Add(promote);
            Controls.Add(addEmployee);
            Controls.Add(textBox10);
            Controls.Add(textBox9);
            Controls.Add(textBox8);
            Controls.Add(textBox7);
            Controls.Add(textBox6);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "EmployeeManagementForm";
            Text = "EmployeeManagementForm";
            Load += EmployeeManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private TextBox textBox7;
        private TextBox textBox8;
        private TextBox textBox9;
        private TextBox textBox10;
        private Button addEmployee;
        private Button promote;
        private Button delete;
        private Button update;
        private DataGridView dataGridView1;
    }
}