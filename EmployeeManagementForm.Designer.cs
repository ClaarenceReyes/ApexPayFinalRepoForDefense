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
            addEmployee = new Button();
            promote = new Button();
            update = new Button();
            delete = new Button();
            dataGridView1 = new DataGridView();
            btnDroppedEmployees = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // addEmployee
            // 
            addEmployee.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            addEmployee.BackColor = Color.Navy;
            addEmployee.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            addEmployee.ForeColor = Color.White;
            addEmployee.Location = new Point(356, 568);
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
            promote.Location = new Point(526, 568);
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
            update.Location = new Point(696, 568);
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
            delete.Location = new Point(866, 568);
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
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 30;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1352, 550);
            dataGridView1.TabIndex = 24;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // btnDroppedEmployees
            // 
            btnDroppedEmployees.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnDroppedEmployees.BackColor = Color.Red;
            btnDroppedEmployees.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            btnDroppedEmployees.ForeColor = Color.White;
            btnDroppedEmployees.Location = new Point(616, 633);
            btnDroppedEmployees.Name = "btnDroppedEmployees";
            btnDroppedEmployees.Size = new Size(150, 55);
            btnDroppedEmployees.TabIndex = 29;
            btnDroppedEmployees.Text = "Dropped Employees";
            btnDroppedEmployees.UseVisualStyleBackColor = false;
            btnDroppedEmployees.Click += btnDroppedEmployees_Click;
            // 
            // EmployeeManagementForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1400, 700);
            Controls.Add(btnDroppedEmployees);
            Controls.Add(addEmployee);
            Controls.Add(promote);
            Controls.Add(update);
            Controls.Add(delete);
            Controls.Add(dataGridView1);
            Name = "EmployeeManagementForm";
            Text = "Employee Management";
            Load += EmployeeManagementForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Button addEmployee;
        private System.Windows.Forms.Button promote;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Button delete;
        private System.Windows.Forms.DataGridView dataGridView1;
        private Button btnDroppedEmployees;
    }
}