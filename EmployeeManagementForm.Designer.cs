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
            label1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            label1.ForeColor = Color.Navy;
            label1.Location = new Point(25, 70);
            label1.Name = "label1";
            label1.Size = new Size(90, 22);
            label1.TabIndex = 0;
            label1.Text = "FullName";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            label2.ForeColor = Color.Navy;
            label2.Location = new Point(25, 104);
            label2.Name = "label2";
            label2.Size = new Size(42, 22);
            label2.TabIndex = 1;
            label2.Text = "Age";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            label3.ForeColor = Color.Navy;
            label3.Location = new Point(25, 135);
            label3.Name = "label3";
            label3.Size = new Size(71, 22);
            label3.TabIndex = 2;
            label3.Text = "Gender";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            label4.ForeColor = Color.Navy;
            label4.Location = new Point(25, 175);
            label4.Name = "label4";
            label4.Size = new Size(81, 22);
            label4.TabIndex = 3;
            label4.Text = "Birthday";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            label5.ForeColor = Color.Navy;
            label5.Location = new Point(25, 210);
            label5.Name = "label5";
            label5.Size = new Size(128, 22);
            label5.TabIndex = 4;
            label5.Text = "Marital Status";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            label6.ForeColor = Color.Navy;
            label6.Location = new Point(25, 245);
            label6.Name = "label6";
            label6.Size = new Size(130, 22);
            label6.TabIndex = 5;
            label6.Text = "Account Name";
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            label7.ForeColor = Color.Navy;
            label7.Location = new Point(25, 280);
            label7.Name = "label7";
            label7.Size = new Size(90, 22);
            label7.TabIndex = 6;
            label7.Text = "Password";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            label8.ForeColor = Color.Navy;
            label8.Location = new Point(25, 315);
            label8.Name = "label8";
            label8.Size = new Size(76, 22);
            label8.TabIndex = 7;
            label8.Text = "Position";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = Color.Navy;
            label9.Location = new Point(25, 350);
            label9.Name = "label9";
            label9.Size = new Size(58, 22);
            label9.TabIndex = 8;
            label9.Text = "Email";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Navy;
            label10.Location = new Point(25, 385);
            label10.Name = "label10";
            label10.Size = new Size(63, 22);
            label10.TabIndex = 23;
            label10.Text = "Salary";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            textBox1.Location = new Point(165, 61);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(206, 29);
            textBox1.TabIndex = 9;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            textBox2.Location = new Point(165, 97);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(206, 29);
            textBox2.TabIndex = 10;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            textBox3.Location = new Point(165, 132);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(206, 29);
            textBox3.TabIndex = 11;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            textBox4.Location = new Point(165, 168);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(206, 29);
            textBox4.TabIndex = 12;
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            textBox5.Location = new Point(166, 203);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(206, 29);
            textBox5.TabIndex = 13;
            // 
            // textBox6
            // 
            textBox6.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            textBox6.Location = new Point(166, 238);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(206, 29);
            textBox6.TabIndex = 14;
            // 
            // textBox7
            // 
            textBox7.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            textBox7.Location = new Point(166, 273);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(206, 29);
            textBox7.TabIndex = 15;
            textBox7.UseSystemPasswordChar = true;
            // 
            // textBox8
            // 
            textBox8.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            textBox8.Location = new Point(166, 312);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(206, 29);
            textBox8.TabIndex = 16;
            // 
            // textBox9
            // 
            textBox9.Font = new Font("Times New Roman", 14.25F, FontStyle.Bold);
            textBox9.Location = new Point(166, 347);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(206, 29);
            textBox9.TabIndex = 17;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(166, 384);
            textBox10.Name = "textBox10";
            textBox10.PlaceholderText = "e.g. 25000.00";
            textBox10.Size = new Size(206, 23);
            textBox10.TabIndex = 24;
            // 
            // addEmployee
            // 
            addEmployee.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addEmployee.BackColor = Color.Navy;
            addEmployee.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            addEmployee.ForeColor = Color.White;
            addEmployee.Location = new Point(249, 426);
            addEmployee.Name = "addEmployee";
            addEmployee.Size = new Size(123, 66);
            addEmployee.TabIndex = 18;
            addEmployee.Text = "Add Employee";
            addEmployee.UseVisualStyleBackColor = false;
            addEmployee.Click += addEmployee_Click;
            // 
            // promote
            // 
            promote.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            promote.BackColor = Color.Navy;
            promote.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            promote.ForeColor = Color.White;
            promote.Location = new Point(1374, 774);
            promote.Name = "promote";
            promote.Size = new Size(135, 55);
            promote.TabIndex = 19;
            promote.Text = "Promote";
            promote.UseVisualStyleBackColor = false;
            promote.Click += promote_Click;
            // 
            // delete
            // 
            delete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            delete.Location = new Point(1644, 775);
            delete.Name = "delete";
            delete.Size = new Size(123, 55);
            delete.TabIndex = 20;
            delete.Text = "Delete";
            delete.UseVisualStyleBackColor = false;
            delete.Click += delete_Click;
            // 
            // update
            // 
            update.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            update.BackColor = Color.Navy;
            update.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            update.ForeColor = Color.White;
            update.Location = new Point(1515, 775);
            update.Name = "update";
            update.Size = new Size(123, 55);
            update.TabIndex = 21;
            update.Text = "Update";
            update.UseVisualStyleBackColor = false;
            update.Click += update_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(435, 58);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(1331, 698);
            dataGridView1.TabIndex = 22;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellDoubleClick += dataGridView1_CellDoubleClick;
            // 
            // EmployeeManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Beige;
            ClientSize = new Size(1796, 842);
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