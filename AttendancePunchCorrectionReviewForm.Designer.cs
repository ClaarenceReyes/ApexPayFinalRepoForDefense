using System.Drawing;
using System.Windows.Forms;

namespace ApexPay
{
    internal sealed partial class AttendancePunchCorrectionReviewForm
    {
        private TableLayoutPanel layout = null!;
        private TableLayoutPanel noteLayout = null!;
        private FlowLayoutPanel actions = null!;
        private DataGridView requestsGrid = null!;
        private Label reviewNoteLabel = null!;
        private TextBox reviewNote = null!;
        private Button closeButton = null!;
        private Button rejectButton = null!;
        private Button approveButton = null!;
        private Button refreshButton = null!;

        private void InitializeComponent()
        {
            layout = new TableLayoutPanel();
            requestsGrid = new DataGridView();
            noteLayout = new TableLayoutPanel();
            reviewNoteLabel = new Label();
            reviewNote = new TextBox();
            actions = new FlowLayoutPanel();
            closeButton = new Button();
            rejectButton = new Button();
            approveButton = new Button();
            refreshButton = new Button();
            layout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)requestsGrid).BeginInit();
            noteLayout.SuspendLayout();
            actions.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(requestsGrid, 0, 0);
            layout.Controls.Add(noteLayout, 0, 1);
            layout.Controls.Add(actions, 0, 2);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(12);
            layout.RowCount = 3;
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.Size = new Size(1100, 650);
            layout.TabIndex = 0;
            // 
            // requestsGrid
            // 
            requestsGrid.AllowUserToAddRows = false;
            requestsGrid.AllowUserToDeleteRows = false;
            requestsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            requestsGrid.Dock = DockStyle.Fill;
            requestsGrid.Location = new Point(15, 15);
            requestsGrid.MultiSelect = false;
            requestsGrid.Name = "requestsGrid";
            requestsGrid.ReadOnly = true;
            requestsGrid.RowHeadersVisible = false;
            requestsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            requestsGrid.Size = new Size(1070, 536);
            requestsGrid.TabIndex = 0;
            // 
            // noteLayout
            // 
            noteLayout.ColumnCount = 2;
            noteLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100F));
            noteLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            noteLayout.Controls.Add(reviewNoteLabel, 0, 0);
            noteLayout.Controls.Add(reviewNote, 1, 0);
            noteLayout.Dock = DockStyle.Fill;
            noteLayout.Location = new Point(15, 557);
            noteLayout.Name = "noteLayout";
            noteLayout.RowCount = 1;
            noteLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            noteLayout.Size = new Size(1070, 36);
            noteLayout.TabIndex = 1;
            // 
            // reviewNoteLabel
            // 
            reviewNoteLabel.Anchor = AnchorStyles.Left;
            reviewNoteLabel.AutoSize = true;
            reviewNoteLabel.Location = new Point(3, 10);
            reviewNoteLabel.Name = "reviewNoteLabel";
            reviewNoteLabel.Size = new Size(71, 15);
            reviewNoteLabel.TabIndex = 0;
            reviewNoteLabel.Text = "Review note";
            // 
            // reviewNote
            // 
            reviewNote.Dock = DockStyle.Fill;
            reviewNote.Location = new Point(103, 3);
            reviewNote.MaxLength = 1000;
            reviewNote.Name = "reviewNote";
            reviewNote.Size = new Size(964, 23);
            reviewNote.TabIndex = 1;
            // 
            // actions
            // 
            actions.Controls.Add(closeButton);
            actions.Controls.Add(rejectButton);
            actions.Controls.Add(approveButton);
            actions.Controls.Add(refreshButton);
            actions.Dock = DockStyle.Fill;
            actions.FlowDirection = FlowDirection.RightToLeft;
            actions.Location = new Point(15, 599);
            actions.Name = "actions";
            actions.Size = new Size(1070, 36);
            actions.TabIndex = 2;
            actions.WrapContents = false;
            // 
            // closeButton
            // 
            closeButton.Location = new Point(977, 3);
            closeButton.Name = "closeButton";
            closeButton.Size = new Size(90, 30);
            closeButton.TabIndex = 0;
            closeButton.Text = "Close";
            // 
            // rejectButton
            // 
            rejectButton.Location = new Point(881, 3);
            rejectButton.Name = "rejectButton";
            rejectButton.Size = new Size(90, 30);
            rejectButton.TabIndex = 1;
            rejectButton.Text = "Reject";
            // 
            // approveButton
            // 
            approveButton.Location = new Point(785, 3);
            approveButton.Name = "approveButton";
            approveButton.Size = new Size(90, 30);
            approveButton.TabIndex = 2;
            approveButton.Text = "Approve";
            // 
            // refreshButton
            // 
            refreshButton.Location = new Point(689, 3);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(90, 30);
            refreshButton.TabIndex = 3;
            refreshButton.Text = "Refresh";
            // 
            // AttendancePunchCorrectionReviewForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1100, 650);
            Controls.Add(layout);
            MinimumSize = new Size(850, 500);
            Name = "AttendancePunchCorrectionReviewForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Attendance Punch Correction Requests";
            layout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)requestsGrid).EndInit();
            noteLayout.ResumeLayout(false);
            noteLayout.PerformLayout();
            actions.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
