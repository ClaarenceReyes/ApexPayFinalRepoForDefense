using System.Drawing;
using System.Windows.Forms;

namespace ApexPay
{
    internal sealed partial class AttendancePunchCorrectionRequestForm
    {
        private TableLayoutPanel layout = null!;
        private FlowLayoutPanel buttons = null!;
        private CheckBox changeTimeIn = null!;
        private CheckBox changeTimeOut = null!;
        private DateTimePicker timeIn = null!;
        private DateTimePicker timeOut = null!;
        private Label reasonLabel = null!;
        private TextBox reason = null!;
        private Button submitButton = null!;
        private Button cancelButton = null!;

        private void InitializeComponent()
        {
            layout = new TableLayoutPanel();
            changeTimeIn = new CheckBox();
            timeIn = new DateTimePicker();
            changeTimeOut = new CheckBox();
            timeOut = new DateTimePicker();
            reasonLabel = new Label();
            reason = new TextBox();
            buttons = new FlowLayoutPanel();
            cancelButton = new Button();
            submitButton = new Button();
            layout.SuspendLayout();
            buttons.SuspendLayout();
            SuspendLayout();
            // 
            // layout
            // 
            layout.BackColor = SystemColors.Info;
            layout.ColumnCount = 2;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Controls.Add(changeTimeIn, 0, 0);
            layout.Controls.Add(timeIn, 1, 0);
            layout.Controls.Add(changeTimeOut, 0, 1);
            layout.Controls.Add(timeOut, 1, 1);
            layout.Controls.Add(reasonLabel, 0, 2);
            layout.Controls.Add(reason, 0, 3);
            layout.Controls.Add(buttons, 0, 4);
            layout.Dock = DockStyle.Fill;
            layout.Location = new Point(0, 0);
            layout.Name = "layout";
            layout.Padding = new Padding(12);
            layout.RowCount = 5;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layout.Size = new Size(520, 350);
            layout.TabIndex = 0;
            // 
            // changeTimeIn
            // 
            changeTimeIn.AutoSize = true;
            changeTimeIn.Dock = DockStyle.Fill;
            changeTimeIn.Location = new Point(15, 15);
            changeTimeIn.Name = "changeTimeIn";
            changeTimeIn.Size = new Size(139, 36);
            changeTimeIn.TabIndex = 0;
            changeTimeIn.Text = "Correct clock-in";
            // 
            // timeIn
            // 
            timeIn.CustomFormat = "yyyy-MM-dd HH:mm";
            timeIn.Dock = DockStyle.Fill;
            timeIn.Format = DateTimePickerFormat.Custom;
            timeIn.Location = new Point(160, 15);
            timeIn.Name = "timeIn";
            timeIn.Size = new Size(345, 23);
            timeIn.TabIndex = 1;
            // 
            // changeTimeOut
            // 
            changeTimeOut.AutoSize = true;
            changeTimeOut.Dock = DockStyle.Fill;
            changeTimeOut.Location = new Point(15, 57);
            changeTimeOut.Name = "changeTimeOut";
            changeTimeOut.Size = new Size(139, 36);
            changeTimeOut.TabIndex = 2;
            changeTimeOut.Text = "Correct clock-out";
            // 
            // timeOut
            // 
            timeOut.CustomFormat = "yyyy-MM-dd HH:mm";
            timeOut.Dock = DockStyle.Fill;
            timeOut.Format = DateTimePickerFormat.Custom;
            timeOut.Location = new Point(160, 57);
            timeOut.Name = "timeOut";
            timeOut.Size = new Size(345, 23);
            timeOut.TabIndex = 3;
            // 
            // reasonLabel
            // 
            reasonLabel.Anchor = AnchorStyles.Left;
            reasonLabel.AutoSize = true;
            reasonLabel.Location = new Point(15, 107);
            reasonLabel.Name = "reasonLabel";
            reasonLabel.Size = new Size(45, 15);
            reasonLabel.TabIndex = 4;
            reasonLabel.Text = "Reason";
            // 
            // reason
            // 
            layout.SetColumnSpan(reason, 2);
            reason.Dock = DockStyle.Fill;
            reason.Location = new Point(15, 137);
            reason.MaxLength = 1000;
            reason.Multiline = true;
            reason.Name = "reason";
            reason.ScrollBars = ScrollBars.Vertical;
            reason.Size = new Size(490, 154);
            reason.TabIndex = 5;
            // 
            // buttons
            // 
            layout.SetColumnSpan(buttons, 2);
            buttons.Controls.Add(cancelButton);
            buttons.Controls.Add(submitButton);
            buttons.Dock = DockStyle.Fill;
            buttons.FlowDirection = FlowDirection.RightToLeft;
            buttons.Location = new Point(15, 297);
            buttons.Name = "buttons";
            buttons.Size = new Size(490, 38);
            buttons.TabIndex = 6;
            buttons.WrapContents = false;
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(397, 3);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(90, 30);
            cancelButton.TabIndex = 0;
            cancelButton.Text = "Cancel";
            // 
            // submitButton
            // 
            submitButton.Location = new Point(271, 3);
            submitButton.Name = "submitButton";
            submitButton.Size = new Size(120, 30);
            submitButton.TabIndex = 1;
            submitButton.Text = "Submit Request";
            // 
            // AttendancePunchCorrectionRequestForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 350);
            Controls.Add(layout);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AttendancePunchCorrectionRequestForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Request Punch Correction";
            layout.ResumeLayout(false);
            layout.PerformLayout();
            buttons.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
