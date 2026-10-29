using System;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class EmployeeDashboard : Form
    {
        public EmployeeDashboard()
        {
            InitializeComponent();
        }

        private void EmployeeDashboard_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Welcome, " + Session.DisplayName;
            lblRole.Text = "Logged in as: Employee (id " + Session.EmployeeId + ")";
        }

        private void logoutButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        // napindot ko lang
        private void lblWelcome_Click(object sender, EventArgs e) { }
        private void lblRole_Click(object sender, EventArgs e) { }
    }
}