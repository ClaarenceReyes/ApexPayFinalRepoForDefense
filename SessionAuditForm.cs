using System;
using System.Data;
using System.Windows.Forms;

namespace ApexPay;

public partial class SessionAuditForm : Form
{
    public SessionAuditForm()
    {
        InitializeComponent();
        Load += SessionAuditForm_Load;
        btnRefreshSessions.Click += (_, _) => LoadSessions();
        btnRefreshActivity.Click += (_, _) => LoadSelectedActivity();
        dgvSessions.SelectionChanged += DgvSessions_SelectionChanged;
    }

    private void SessionAuditForm_Load(object? sender, EventArgs e)
    {
        if (Session.Role != "Admin")
        {
            MessageBox.Show("Access denied. Admins only.", "Access denied",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        LoadSessions();
    }

    private void LoadSessions()
    {
        Guid? selectedSession = GetSelectedSessionId();
        try
        {
            dgvSessions.DataSource = SessionAuditDatabaseHelper.GetSessions();
            ConfigureSessionColumns();
            lblSessionCount.Text = "Recorded sessions: " + dgvSessions.Rows.Count;

            if (selectedSession.HasValue)
            {
                foreach (DataGridViewRow row in dgvSessions.Rows)
                {
                    if (row.Cells["session_id"].Value is Guid id && id == selectedSession.Value)
                    {
                        row.Selected = true;
                        break;
                    }
                }
            }

            if (dgvSessions.SelectedRows.Count == 0 && dgvSessions.Rows.Count > 0)
                dgvSessions.Rows[0].Selected = true;

            LoadSelectedActivity();
        }
        catch (DataAccessException ex)
        {
            ShowDataError("Could not load login sessions.", ex);
        }
    }

    private void ConfigureSessionColumns()
    {
        if (!dgvSessions.Columns.Contains("session_id"))
            return;

        dgvSessions.Columns["session_id"].Visible = false;
        dgvSessions.Columns["account_name"].HeaderText = "Account";
        dgvSessions.Columns["display_name"].HeaderText = "Name";
        dgvSessions.Columns["role"].HeaderText = "Role";
        dgvSessions.Columns["started_at"].HeaderText = "Started";
        dgvSessions.Columns["ended_at"].HeaderText = "Ended";
        dgvSessions.Columns["status"].HeaderText = "Status";
        dgvSessions.Columns["last_activity_at"].HeaderText = "Last Activity";
        dgvSessions.Columns["duration_minutes"].HeaderText = "Duration (min)";
        dgvSessions.Columns["started_at"].DefaultCellStyle.Format = "g";
        dgvSessions.Columns["ended_at"].DefaultCellStyle.Format = "g";
        dgvSessions.Columns["last_activity_at"].DefaultCellStyle.Format = "g";
        dgvSessions.Columns["duration_minutes"].DefaultCellStyle.Format = "N1";
    }

    private void DgvSessions_SelectionChanged(object? sender, EventArgs e)
    {
        LoadSelectedActivity();
    }

    private void LoadSelectedActivity()
    {
        Guid? sessionId = GetSelectedSessionId();
        if (!sessionId.HasValue)
        {
            dgvActivity.DataSource = null;
            lblSelectedSession.Text = "Select a session to view its activity.";
            return;
        }

        try
        {
            dgvActivity.DataSource = SessionAuditDatabaseHelper.GetActivity(sessionId.Value);
            if (dgvActivity.Columns.Contains("activity_type"))
                dgvActivity.Columns["activity_type"].HeaderText = "Activity";
            if (dgvActivity.Columns.Contains("details"))
                dgvActivity.Columns["details"].HeaderText = "Details";
            if (dgvActivity.Columns.Contains("occurred_at"))
            {
                dgvActivity.Columns["occurred_at"].HeaderText = "Time";
                dgvActivity.Columns["occurred_at"].DefaultCellStyle.Format = "g";
            }

            string accountName = Convert.ToString(dgvSessions.SelectedRows[0].Cells["account_name"].Value) ?? "";
            lblSelectedSession.Text = "Activity for: " + accountName;
        }
        catch (DataAccessException ex)
        {
            ShowDataError("Could not load activity for this session.", ex);
        }
    }

    private Guid? GetSelectedSessionId()
    {
        if (dgvSessions.SelectedRows.Count == 0 ||
            !dgvSessions.Columns.Contains("session_id"))
        {
            return null;
        }

        object? value = dgvSessions.SelectedRows[0].Cells["session_id"].Value;
        return value is Guid id ? id : null;
    }

    private static void ShowDataError(string message, DataAccessException ex)
    {
        string details = ex.InnerException?.Message ?? ex.Message;
        MessageBox.Show(message + Environment.NewLine + Environment.NewLine + details,
            "Session history error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
