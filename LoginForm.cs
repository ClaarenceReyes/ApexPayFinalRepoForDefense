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

            // If login failed, show error message and clear textboxes
            if (!ok)
            {
                MessageBox.Show(error, "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Clear();
                textBox2.Clear();
                textBox1.Focus();
                return;
            }

            // Open AdminHomepage, then close this login form
            Hide();

            var homepage = new AdminHomepage();
            homepage.FormClosed += (_, _) =>
            {
                Session.Clear();

                textBox1.Clear(); // Clear username
                textBox2.Clear(); // Clear password


                Show();
                Activate();
            };

            homepage.Show();
        }

        //employee login button for employee accounts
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

            // Open EmployeeDashboard, then close this login form
            EmployeeDashboard dashboard = new EmployeeDashboard();
            dashboard.FormClosed += (_, _) =>
            {
                Session.Clear();

                textBox1.Clear(); // Clear username
                textBox2.Clear(); // Clear password

                Show();
                Activate();
                textBox1.Focus();
            };

            Hide();
            dashboard.Show();
        }

        private void TestDatabaseConnection()
        {
            try
            {
                using var connection =
                    new Npgsql.NpgsqlConnection(
                        DatabaseConfiguration.ConnectionString);

                connection.Open();

                MessageBox.Show(
                    "Database connection successful.",
                    "Database test",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Database connection failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }



        private void LoginForm_Load(object sender, EventArgs e)
        {
            TestDatabaseConnection();
        }

        private void mainPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            textBox2.UseSystemPasswordChar = !checkBox1.Checked;
        }
    }
}
