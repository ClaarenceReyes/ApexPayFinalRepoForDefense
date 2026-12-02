namespace ApexPay;

partial class SessionAuditForm
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle = null!;
    private Label lblSubtitle = null!;
    private Label lblSessionCount = null!;
    private Label lblSelectedSession = null!;
    private DataGridView dgvSessions = null!;
    private DataGridView dgvActivity = null!;
    private Button btnRefreshSessions = null!;
    private Button btnRefreshActivity = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && components != null)
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblSubtitle = new Label();
        lblSessionCount = new Label();
        lblSelectedSession = new Label();
        dgvSessions = new DataGridView();
        dgvActivity = new DataGridView();
        btnRefreshSessions = new Button();
        btnRefreshActivity = new Button();
        var rootLayout = new TableLayoutPanel();
        var sessionHeader = new Panel();
        var activityHeader = new Panel();
        ((System.ComponentModel.ISupportInitialize)dgvSessions).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvActivity).BeginInit();
        rootLayout.SuspendLayout();
        sessionHeader.SuspendLayout();
        activityHeader.SuspendLayout();
        SuspendLayout();
        //
        // rootLayout
        //
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.RowCount = 4;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Padding = new Padding(18);
        rootLayout.Controls.Add(CreateTitlePanel(), 0, 0);
        rootLayout.Controls.Add(sessionHeader, 0, 1);
        rootLayout.Controls.Add(dgvSessions, 0, 2);
        rootLayout.Controls.Add(CreateActivityPanel(activityHeader), 0, 3);
        //
        // sessionHeader
        //
        sessionHeader.Dock = DockStyle.Fill;
        sessionHeader.Controls.Add(lblSessionCount);
        sessionHeader.Controls.Add(btnRefreshSessions);
        //
        // lblSessionCount
        //
        lblSessionCount.AutoSize = true;
        lblSessionCount.Location = new Point(4, 12);
        lblSessionCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSessionCount.Text = "Recorded sessions: 0";
        //
        // btnRefreshSessions
        //
        btnRefreshSessions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefreshSessions.Location = new Point(1330, 3);
        btnRefreshSessions.Size = new Size(130, 32);
        btnRefreshSessions.Text = "Refresh Sessions";
        //
        // dgvSessions
        //
        ConfigureGrid(dgvSessions);
        dgvSessions.Name = "dgvSessions";
        //
        // activityHeader
        //
        activityHeader.Dock = DockStyle.Fill;
        activityHeader.Controls.Add(lblSelectedSession);
        activityHeader.Controls.Add(btnRefreshActivity);
        //
        // lblSelectedSession
        //
        lblSelectedSession.AutoSize = true;
        lblSelectedSession.Location = new Point(4, 12);
        lblSelectedSession.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        lblSelectedSession.Text = "Select a session to view its activity.";
        //
        // btnRefreshActivity
        //
        btnRefreshActivity.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefreshActivity.Location = new Point(1330, 3);
        btnRefreshActivity.Size = new Size(130, 32);
        btnRefreshActivity.Text = "Refresh Activity";
        //
        // dgvActivity
        //
        ConfigureGrid(dgvActivity);
        dgvActivity.Name = "dgvActivity";
        //
        // SessionAuditForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = SystemColors.Info;
        ClientSize = new Size(1500, 850);
        Controls.Add(rootLayout);
        Name = "SessionAuditForm";
        Text = "Sessions and Activity";
        ((System.ComponentModel.ISupportInitialize)dgvSessions).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvActivity).EndInit();
        rootLayout.ResumeLayout(false);
        sessionHeader.ResumeLayout(false);
        sessionHeader.PerformLayout();
        activityHeader.ResumeLayout(false);
        activityHeader.PerformLayout();
        ResumeLayout(false);
    }

    private Control CreateTitlePanel()
    {
        var panel = new Panel { Dock = DockStyle.Fill };
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.Navy;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Text = "Login Sessions and Activity";
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Color.DimGray;
        lblSubtitle.Location = new Point(3, 43);
        lblSubtitle.Text = "Review account sign-ins, sign-outs, and modules accessed.";
        panel.Controls.Add(lblTitle);
        panel.Controls.Add(lblSubtitle);
        return panel;
    }

    private Control CreateActivityPanel(Panel header)
    {
        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            RowCount = 2,
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 0, 0, 6)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.Controls.Add(header, 0, 0);
        layout.Controls.Add(dgvActivity, 0, 1);
        return layout;
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.FixedSingle;
        grid.Dock = DockStyle.Fill;
        grid.ReadOnly = true;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
    }
}
