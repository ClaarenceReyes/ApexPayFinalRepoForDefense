using System;
using System.Windows.Forms;

namespace ApexPay
{
    internal sealed partial class AttendancePunchCorrectionRequestForm : Form
    {
        private readonly int employeeId;
        private readonly long attendanceId;

        public AttendancePunchCorrectionRequestForm() : this(0, 0, null, null)
        {
        }

        public AttendancePunchCorrectionRequestForm(int employeeId, long attendanceId, DateTime? originalTimeIn, DateTime? originalTimeOut)
        {
            this.employeeId = employeeId;
            this.attendanceId = attendanceId;
            InitializeComponent();
            changeTimeIn.CheckedChanged += (_, _) => timeIn.Enabled = changeTimeIn.Checked;
            changeTimeOut.CheckedChanged += (_, _) => timeOut.Enabled = changeTimeOut.Checked;
            timeIn.Value = originalTimeIn ?? DateTime.Now;
            timeOut.Value = originalTimeOut ?? DateTime.Now;
            changeTimeIn.Checked = !originalTimeIn.HasValue;
            timeIn.Enabled = changeTimeIn.Checked;
            timeOut.Enabled = false;
            submitButton.Click += (_, _) => Submit();
        }

        private void Submit()
        {
            try
            {
                AttendancePunchCorrectionDatabaseHelper.SubmitRequest(
                    employeeId,
                    attendanceId,
                    changeTimeIn.Checked ? timeIn.Value : null,
                    changeTimeOut.Checked ? timeOut.Value : null,
                    reason.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Invalid correction request", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                    "Could not submit correction", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
