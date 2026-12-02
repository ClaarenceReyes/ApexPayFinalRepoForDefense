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


        private void btnLogin_Click(object sender, EventArgs e)
        {
            Session.Clear();
            string user = textBox1.Text.Trim();
            string pass = textBox2.Text;
            string error;

            // try to log in as an Admin
            bool isAdmin = AuthenticationHelper.TryAdminLogin(user, pass, out error);

            // If that fails, check if they are an Employee
            if (!isAdmin)
            {
                bool isEmployee = AuthenticationHelper.TryEmployeeLogin(user, pass, out error);

                // If they logged in but are a normal employee (not admin)
                if (isEmployee && Session.Role == "Employee")
                {
                    try
                    {
                        SessionAuditDatabaseHelper.StartCurrentSession();
                    }
                    catch (DataAccessException ex)
                    {
                        Session.Clear();
                        MessageBox.Show(
                            "Login succeeded, but the session could not be recorded. Apply SessionAuditSchema.sql and verify the database connection before signing in."
                                + Environment.NewLine + Environment.NewLine + (ex.InnerException?.Message ?? ex.Message),
                            "Session tracking unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // Success: Route to Employee Dashboard
                    Hide();
                    var dashboard = new EmployeeDashboard();
                    dashboard.FormClosed += (_, _) =>
                    {
                        Session.Clear();
                        textBox1.Clear();
                        textBox2.Clear();
                        Show();
                        Activate();
                        textBox1.Focus();
                    };
                    dashboard.Show();
                    return;
                }
            }

            // 3. If they are an Admin (either hardcoded or promoted employee)
            if (isAdmin || (Session.Role == "Admin"))
            {
                try
                {
                    SessionAuditDatabaseHelper.StartCurrentSession();
                }
                catch (DataAccessException ex)
                {
                    Session.Clear();
                    MessageBox.Show(
                        "Login succeeded, but the session could not be recorded. Apply SessionAuditSchema.sql and verify the database connection before signing in."
                            + Environment.NewLine + Environment.NewLine + (ex.InnerException?.Message ?? ex.Message),
                        "Session tracking unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Success: Route to Admin Homepage
                Hide();
                var homepage = new AdminHomepage();
                homepage.FormClosed += (_, _) =>
                {
                    Session.Clear();
                    textBox1.Clear();
                    textBox2.Clear();
                    Show();
                    Activate();
                    textBox1.Focus();
                };
                homepage.Show();
                return;
            }

            // 4. If we get here, BOTH login attempts failed
            MessageBox.Show(error, "Login failed",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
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
