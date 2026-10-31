namespace ApexPay
{
    partial class LoginForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            mainPanel = new Panel();
            employeeButton = new Button();
            adminButton = new Button();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            lblTitle = new Label();
            pictureBox1 = new PictureBox();
            mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.Anchor = AnchorStyles.None;
            mainPanel.BackColor = Color.Transparent;
            mainPanel.Controls.Add(employeeButton);
            mainPanel.Controls.Add(adminButton);
            mainPanel.Controls.Add(textBox2);
            mainPanel.Controls.Add(textBox1);
            mainPanel.Controls.Add(lblTitle);
            mainPanel.Controls.Add(pictureBox1);
            mainPanel.Location = new Point(218, 93);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(400, 400);
            mainPanel.TabIndex = 0;
            // 
            // employeeButton
            // 
            employeeButton.BackColor = Color.FromArgb(40, 167, 69);
            employeeButton.FlatAppearance.BorderSize = 0;
            employeeButton.FlatStyle = FlatStyle.Flat;
            employeeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            employeeButton.ForeColor = Color.White;
            employeeButton.Location = new Point(210, 310);
            employeeButton.Name = "employeeButton";
            employeeButton.Size = new Size(140, 40);
            employeeButton.TabIndex = 7;
            employeeButton.Text = "Employee Login";
            employeeButton.UseVisualStyleBackColor = false;
            employeeButton.Click += employeeButton_Click;
            // 
            // adminButton
            // 
            adminButton.BackColor = Color.FromArgb(0, 150, 200);
            adminButton.FlatAppearance.BorderSize = 0;
            adminButton.FlatStyle = FlatStyle.Flat;
            adminButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            adminButton.ForeColor = Color.White;
            adminButton.Location = new Point(50, 310);
            adminButton.Name = "adminButton";
            adminButton.Size = new Size(140, 40);
            adminButton.TabIndex = 6;
            adminButton.Text = "Admin Login";
            adminButton.UseVisualStyleBackColor = false;
            adminButton.Click += adminButton_Click;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 10F);
            textBox2.Location = new Point(50, 261);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Password";
            textBox2.Size = new Size(300, 25);
            textBox2.TabIndex = 5;
            textBox2.UseSystemPasswordChar = true;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 10F);
            textBox1.Location = new Point(50, 220);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Username";
            textBox1.Size = new Size(300, 25);
            textBox1.TabIndex = 3;
            // 
            // lblTitle
            // 
            lblTitle.Anchor = AnchorStyles.Top;
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(130, 130);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(166, 30);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "ApexPay Login";
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(140, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(120, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Linen;
            ClientSize = new Size(837, 587);
            Controls.Add(mainPanel);
            MinimumSize = new Size(700, 500);
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ApexPay — Login";
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Button adminButton;
        private System.Windows.Forms.Button employeeButton;
    }
}