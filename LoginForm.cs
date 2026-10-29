using System;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        //napindot ko lang yung mga textbox
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }


        //admin login button for admin accounts
        private void adminButton_Click(object sender, EventArgs e)
        {
            string user = textBox1.Text.Trim();
            string pass = textBox2.Text;
            string error;

            bool ok = AuthenticationHelper.TryAdminLogin(user, pass, out error);

            if (!ok)
            {
                ok = AuthenticationHelper.TryEmployeeLogin(user, pass, out error);

                if (ok && Session.Role != "Admin")
                {
                    MessageBox.Show("This account does not have admin access.",
                        "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Session.Clear();
                    textBox1.Clear();
                    textBox2.Clear();
                    textBox1.Focus();
                    return;
                }
            }

            if (!ok)
            {
                MessageBox.Show(error, "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
                return;
            }

            Hide();
            using (var adminForm = new EmployeeManagementForm())
            {
                adminForm.ShowDialog();
            }

            Session.Clear();
            textBox1.Clear();
            textBox2.Clear();
            Show();
            textBox1.Focus();
        }

        //account button for employee accounts
        private void employeeButton_Click(object sender, EventArgs e)
        {
            string user = textBox1.Text.Trim();
            string pass = textBox2.Text;
            string error;

            if (!AuthenticationHelper.TryEmployeeLogin(user, pass, out error))
            {
                MessageBox.Show(error, "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
                return;
            }

            if (Session.Role == "Admin")
            {
                MessageBox.Show("This account is an admin. Please use the Admin Login button.",
                    "Use Admin Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Session.Clear();
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
                return;
            }

            Hide();
            using (var empForm = new EmployeeDashboard())
            {
                empForm.ShowDialog();
            }

            Session.Clear();
            textBox1.Clear();
            textBox2.Clear();
            Show();
            textBox1.Focus();
        }
    }
}
