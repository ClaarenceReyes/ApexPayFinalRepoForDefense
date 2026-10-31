using System;
using System.Globalization;
using System.Windows.Forms;

namespace ApexPay
{
    public partial class LeaveRequestForm : Form
    {
        public LeaveRequestForm()
        {
            InitializeComponent();
        }

        // Load the form and populate the leave type combo box
        private void LeaveRequestForm_Load(object sender, EventArgs e)
        {
            cmbType.Items.Clear();

            // Populate the leave type combo box with predefined leave types
            cmbType.Items.AddRange(new object[]
            {
                "Vacation", "Sick", "Emergency", "Unpaid", "Maternity", "Paternity"
            });
            cmbType.SelectedIndex = 0;

            // Load the employee's existing leave requests into the DataGridView
            LoadMyRequests();
        }

        // Load the employee's leave requests into the DataGridView
        private void LoadMyRequests()
        {
            // Attempt to retrieve the leave requests for the current employee and bind them to the DataGridView
            try
            {
                
                dgvRequests.DataSource = LeaveRequestHelper.GetRequestsByEmployee(Session.EmployeeId);

                // Hide the "id" column in the DataGridView if it exists
                if (dgvRequests.Columns["id"] != null)
                    dgvRequests.Columns["id"].Visible = false;
            }

            // Catch any DataAccessException that occurs during the data retrieval and display an error message
            catch (DataAccessException ex)
            {
                MessageBox.Show("Load failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Handle the submission of a new leave request
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string type = cmbType.SelectedItem == null ? "" : cmbType.SelectedItem.ToString();
            string startText = txtStart.Text.Trim();
            string endText = txtEnd.Text.Trim();
            string reason = txtReason.Text.Trim();

            if (string.IsNullOrWhiteSpace(type) ||
                string.IsNullOrWhiteSpace(startText) ||
                string.IsNullOrWhiteSpace(endText) ||
                string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Complete all fields please.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate the date formats and logical order of the dates
            DateTime start, end;
            if (!DateTime.TryParseExact(startText, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out start))
            {
                MessageBox.Show("Start date must be yyyy-MM-dd.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Validate the end date format and ensure it is not before the start date
            if (!DateTime.TryParseExact(endText, "yyyy-MM-dd",
                    CultureInfo.InvariantCulture, DateTimeStyles.None, out end))
            {
                MessageBox.Show("End date must be yyyy-MM-dd.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Ensure the end date is not before the start date and that the start date is not in the past
            if (end.Date < start.Date)
            {
                MessageBox.Show("End date cannot be before start date.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Ensure the start date is not in the past
            if (start.Date < DateTime.Today)
            {
                MessageBox.Show("Start date cannot be in the past.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            // Ensure the end date is not in the past
            if (end.Date < DateTime.Today)
            {
                MessageBox.Show("End date cannot be in the past.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Attempt to create the leave request and handle any exceptions that may occur
            try
            {
                LeaveRequestHelper.CreateRequest(
                    Session.EmployeeId, type, start, end, reason);

                MessageBox.Show("Leave request submitted.", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                ClearInputs();
                LoadMyRequests();
            }

            // Catch any DataAccessException that occurs during the request creation and display an error message
            catch (DataAccessException ex)
            {
                MessageBox.Show("Save failed: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Clear the input fields when the Clear button is clicked
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        // Reset the form inputs to their default state
        private void ClearInputs()
        {
            cmbType.SelectedIndex = 0;
            txtStart.Clear();
            txtEnd.Clear();
            txtReason.Clear();
            txtStart.Focus();
        }
    }
}
