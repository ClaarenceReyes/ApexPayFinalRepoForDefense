using System.Drawing;
using System.Windows.Forms;

namespace ApexPay
{
    internal sealed partial class AttendanceScheduleExceptionsForm
    {
        private TabControl tabs = null!;
        private TabPage scheduleTab = null!;
        private TabPage holidaysTab = null!;
        private TableLayoutPanel scheduleLayout = null!;
        private FlowLayoutPanel scheduleInput = null!;
        private FlowLayoutPanel scheduleFooter = null!;
        private TableLayoutPanel holidayLayout = null!;
        private FlowLayoutPanel holidayInput = null!;
        private FlowLayoutPanel holidayFooter = null!;
        private Label dateLabel = null!;
        private Label shiftStartLabel = null!;
        private Label shiftEndLabel = null!;
        private DateTimePicker overrideDate = null!;
        private CheckBox isWorkday = null!;
        private CheckBox specifyShift = null!;
        private DateTimePicker shiftStart = null!;
        private DateTimePicker shiftEnd = null!;
        private DataGridView overridesGrid = null!;
        private Button saveOverrideButton = null!;
        private Button deleteOverrideButton = null!;
        private DateTimePicker holidayDate = null!;
        private TextBox holidayName = null!;
        private DataGridView holidaysGrid = null!;
        private Button saveHolidayButton = null!;
        private Button deleteHolidayButton = null!;

        private void InitializeComponent()
        {
            tabs = new TabControl();
            scheduleTab = new TabPage();
            scheduleLayout = new TableLayoutPanel();
            scheduleInput = new FlowLayoutPanel();
            dateLabel = new Label();
            overrideDate = new DateTimePicker();
            isWorkday = new CheckBox();
            specifyShift = new CheckBox();
            shiftStartLabel = new Label();
            shiftStart = new DateTimePicker();
            shiftEndLabel = new Label();
            shiftEnd = new DateTimePicker();
            saveOverrideButton = new Button();
            overridesGrid = new DataGridView();
            scheduleFooter = new FlowLayoutPanel();
            deleteOverrideButton = new Button();
            holidaysTab = new TabPage();
            holidayLayout = new TableLayoutPanel();
            holidayInput = new FlowLayoutPanel();
            holidayDate = new DateTimePicker();
            holidayName = new TextBox();
            saveHolidayButton = new Button();
            holidaysGrid = new DataGridView();
            holidayFooter = new FlowLayoutPanel();
            deleteHolidayButton = new Button();
            tabs.SuspendLayout();
            scheduleTab.SuspendLayout();
            scheduleLayout.SuspendLayout();
            scheduleInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)overridesGrid).BeginInit();
            scheduleFooter.SuspendLayout();
            holidaysTab.SuspendLayout();
            holidayLayout.SuspendLayout();
            holidayInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)holidaysGrid).BeginInit();
            holidayFooter.SuspendLayout();
            SuspendLayout();
            // 
            // tabs
            // 
            tabs.Controls.Add(scheduleTab);
            tabs.Controls.Add(holidaysTab);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 0);
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(900, 650);
            tabs.TabIndex = 0;
            // 
            // scheduleTab
            // 
            scheduleTab.Controls.Add(scheduleLayout);
            scheduleTab.Location = new Point(4, 24);
            scheduleTab.Name = "scheduleTab";
            scheduleTab.Size = new Size(892, 622);
            scheduleTab.TabIndex = 0;
            scheduleTab.Text = "Date-specific schedule";
            // 
            // scheduleLayout
            // 
            scheduleLayout.BackColor = SystemColors.Info;
            scheduleLayout.ColumnCount = 1;
            scheduleLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            scheduleLayout.Controls.Add(scheduleInput, 0, 0);
            scheduleLayout.Controls.Add(overridesGrid, 0, 1);
            scheduleLayout.Controls.Add(scheduleFooter, 0, 2);
            scheduleLayout.Dock = DockStyle.Fill;
            scheduleLayout.Location = new Point(0, 0);
            scheduleLayout.Name = "scheduleLayout";
            scheduleLayout.Padding = new Padding(12);
            scheduleLayout.RowCount = 3;
            scheduleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            scheduleLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            scheduleLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            scheduleLayout.Size = new Size(892, 622);
            scheduleLayout.TabIndex = 0;
            // 
            // scheduleInput
            // 
            scheduleInput.AutoScroll = true;
            scheduleInput.Controls.Add(dateLabel);
            scheduleInput.Controls.Add(overrideDate);
            scheduleInput.Controls.Add(isWorkday);
            scheduleInput.Controls.Add(specifyShift);
            scheduleInput.Controls.Add(shiftStartLabel);
            scheduleInput.Controls.Add(shiftStart);
            scheduleInput.Controls.Add(shiftEndLabel);
            scheduleInput.Controls.Add(shiftEnd);
            scheduleInput.Controls.Add(saveOverrideButton);
            scheduleInput.Dock = DockStyle.Fill;
            scheduleInput.Location = new Point(15, 15);
            scheduleInput.Name = "scheduleInput";
            scheduleInput.Size = new Size(862, 106);
            scheduleInput.TabIndex = 0;
            // 
            // dateLabel
            // 
            dateLabel.AutoSize = true;
            dateLabel.Location = new Point(4, 9);
            dateLabel.Margin = new Padding(4, 9, 4, 4);
            dateLabel.Name = "dateLabel";
            dateLabel.Size = new Size(31, 15);
            dateLabel.TabIndex = 0;
            dateLabel.Text = "Date";
            // 
            // overrideDate
            // 
            overrideDate.Format = DateTimePickerFormat.Short;
            overrideDate.Location = new Point(43, 4);
            overrideDate.Margin = new Padding(4);
            overrideDate.Name = "overrideDate";
            overrideDate.Size = new Size(115, 23);
            overrideDate.TabIndex = 1;
            // 
            // isWorkday
            // 
            isWorkday.AutoSize = true;
            isWorkday.Checked = true;
            isWorkday.CheckState = CheckState.Checked;
            isWorkday.Location = new Point(174, 7);
            isWorkday.Margin = new Padding(12, 7, 4, 4);
            isWorkday.Name = "isWorkday";
            isWorkday.Size = new Size(129, 19);
            isWorkday.TabIndex = 2;
            isWorkday.Text = "Scheduled workday";
            // 
            // specifyShift
            // 
            specifyShift.AutoSize = true;
            specifyShift.Location = new Point(319, 7);
            specifyShift.Margin = new Padding(12, 7, 4, 4);
            specifyShift.Name = "specifyShift";
            specifyShift.Size = new Size(100, 19);
            specifyShift.TabIndex = 3;
            specifyShift.Text = "Set shift times";
            // 
            // shiftStartLabel
            // 
            shiftStartLabel.AutoSize = true;
            shiftStartLabel.Location = new Point(427, 9);
            shiftStartLabel.Margin = new Padding(4, 9, 0, 4);
            shiftStartLabel.Name = "shiftStartLabel";
            shiftStartLabel.Size = new Size(31, 15);
            shiftStartLabel.TabIndex = 4;
            shiftStartLabel.Text = "Start";
            // 
            // shiftStart
            // 
            shiftStart.CustomFormat = "HH:mm";
            shiftStart.Format = DateTimePickerFormat.Custom;
            shiftStart.Location = new Point(462, 4);
            shiftStart.Margin = new Padding(4);
            shiftStart.Name = "shiftStart";
            shiftStart.ShowUpDown = true;
            shiftStart.Size = new Size(95, 23);
            shiftStart.TabIndex = 5;
            shiftStart.Value = new DateTime(2026, 12, 3, 9, 0, 0, 0);
            // 
            // shiftEndLabel
            // 
            shiftEndLabel.AutoSize = true;
            shiftEndLabel.Location = new Point(565, 9);
            shiftEndLabel.Margin = new Padding(4, 9, 0, 4);
            shiftEndLabel.Name = "shiftEndLabel";
            shiftEndLabel.Size = new Size(27, 15);
            shiftEndLabel.TabIndex = 6;
            shiftEndLabel.Text = "End";
            // 
            // shiftEnd
            // 
            shiftEnd.CustomFormat = "HH:mm";
            shiftEnd.Format = DateTimePickerFormat.Custom;
            shiftEnd.Location = new Point(596, 4);
            shiftEnd.Margin = new Padding(4);
            shiftEnd.Name = "shiftEnd";
            shiftEnd.ShowUpDown = true;
            shiftEnd.Size = new Size(95, 23);
            shiftEnd.TabIndex = 7;
            shiftEnd.Value = new DateTime(2026, 12, 3, 17, 0, 0, 0);
            // 
            // saveOverrideButton
            // 
            saveOverrideButton.Location = new Point(8, 34);
            saveOverrideButton.Margin = new Padding(8, 3, 3, 3);
            saveOverrideButton.Name = "saveOverrideButton";
            saveOverrideButton.Size = new Size(165, 32);
            saveOverrideButton.TabIndex = 8;
            saveOverrideButton.Text = "Save / Update Override";
            // 
            // overridesGrid
            // 
            overridesGrid.AllowUserToAddRows = false;
            overridesGrid.AllowUserToDeleteRows = false;
            overridesGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            overridesGrid.BackgroundColor = Color.White;
            overridesGrid.Dock = DockStyle.Fill;
            overridesGrid.Location = new Point(15, 127);
            overridesGrid.MultiSelect = false;
            overridesGrid.Name = "overridesGrid";
            overridesGrid.ReadOnly = true;
            overridesGrid.RowHeadersVisible = false;
            overridesGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            overridesGrid.Size = new Size(862, 438);
            overridesGrid.TabIndex = 1;
            // 
            // scheduleFooter
            // 
            scheduleFooter.Controls.Add(deleteOverrideButton);
            scheduleFooter.Dock = DockStyle.Fill;
            scheduleFooter.FlowDirection = FlowDirection.RightToLeft;
            scheduleFooter.Location = new Point(15, 571);
            scheduleFooter.Name = "scheduleFooter";
            scheduleFooter.Size = new Size(862, 36);
            scheduleFooter.TabIndex = 2;
            scheduleFooter.WrapContents = false;
            // 
            // deleteOverrideButton
            // 
            deleteOverrideButton.Location = new Point(679, 3);
            deleteOverrideButton.Name = "deleteOverrideButton";
            deleteOverrideButton.Size = new Size(180, 32);
            deleteOverrideButton.TabIndex = 0;
            deleteOverrideButton.Text = "Delete Selected Override";
            // 
            // holidaysTab
            // 
            holidaysTab.Controls.Add(holidayLayout);
            holidaysTab.Location = new Point(4, 24);
            holidaysTab.Name = "holidaysTab";
            holidaysTab.Size = new Size(192, 72);
            holidaysTab.TabIndex = 1;
            holidaysTab.Text = "Employee holidays";
            // 
            // holidayLayout
            // 
            holidayLayout.ColumnCount = 1;
            holidayLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            holidayLayout.Controls.Add(holidayInput, 0, 0);
            holidayLayout.Controls.Add(holidaysGrid, 0, 1);
            holidayLayout.Controls.Add(holidayFooter, 0, 2);
            holidayLayout.Dock = DockStyle.Fill;
            holidayLayout.Location = new Point(0, 0);
            holidayLayout.Name = "holidayLayout";
            holidayLayout.Padding = new Padding(12);
            holidayLayout.RowCount = 3;
            holidayLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            holidayLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            holidayLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            holidayLayout.Size = new Size(192, 72);
            holidayLayout.TabIndex = 0;
            // 
            // holidayInput
            // 
            holidayInput.Controls.Add(holidayDate);
            holidayInput.Controls.Add(holidayName);
            holidayInput.Controls.Add(saveHolidayButton);
            holidayInput.Dock = DockStyle.Fill;
            holidayInput.Location = new Point(15, 15);
            holidayInput.Name = "holidayInput";
            holidayInput.Size = new Size(162, 52);
            holidayInput.TabIndex = 0;
            holidayInput.WrapContents = false;
            // 
            // holidayDate
            // 
            holidayDate.Format = DateTimePickerFormat.Short;
            holidayDate.Location = new Point(4, 4);
            holidayDate.Margin = new Padding(4);
            holidayDate.Name = "holidayDate";
            holidayDate.Size = new Size(120, 23);
            holidayDate.TabIndex = 0;
            // 
            // holidayName
            // 
            holidayName.Location = new Point(132, 4);
            holidayName.Margin = new Padding(4);
            holidayName.MaxLength = 200;
            holidayName.Name = "holidayName";
            holidayName.PlaceholderText = "Holiday name";
            holidayName.Size = new Size(350, 23);
            holidayName.TabIndex = 1;
            // 
            // saveHolidayButton
            // 
            saveHolidayButton.Location = new Point(490, 4);
            saveHolidayButton.Margin = new Padding(4);
            saveHolidayButton.Name = "saveHolidayButton";
            saveHolidayButton.Size = new Size(160, 32);
            saveHolidayButton.TabIndex = 2;
            saveHolidayButton.Text = "Save / Update Holiday";
            // 
            // holidaysGrid
            // 
            holidaysGrid.AllowUserToAddRows = false;
            holidaysGrid.AllowUserToDeleteRows = false;
            holidaysGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            holidaysGrid.BackgroundColor = Color.White;
            holidaysGrid.Dock = DockStyle.Fill;
            holidaysGrid.Location = new Point(15, 73);
            holidaysGrid.MultiSelect = false;
            holidaysGrid.Name = "holidaysGrid";
            holidaysGrid.ReadOnly = true;
            holidaysGrid.RowHeadersVisible = false;
            holidaysGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            holidaysGrid.Size = new Size(162, 1);
            holidaysGrid.TabIndex = 1;
            // 
            // holidayFooter
            // 
            holidayFooter.Controls.Add(deleteHolidayButton);
            holidayFooter.Dock = DockStyle.Fill;
            holidayFooter.FlowDirection = FlowDirection.RightToLeft;
            holidayFooter.Location = new Point(15, 21);
            holidayFooter.Name = "holidayFooter";
            holidayFooter.Size = new Size(162, 36);
            holidayFooter.TabIndex = 2;
            holidayFooter.WrapContents = false;
            // 
            // deleteHolidayButton
            // 
            deleteHolidayButton.Location = new Point(-21, 3);
            deleteHolidayButton.Name = "deleteHolidayButton";
            deleteHolidayButton.Size = new Size(180, 32);
            deleteHolidayButton.TabIndex = 0;
            deleteHolidayButton.Text = "Delete Selected Holiday";
            // 
            // AttendanceScheduleExceptionsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 650);
            Controls.Add(tabs);
            MinimumSize = new Size(760, 560);
            Name = "AttendanceScheduleExceptionsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Schedule Overrides and Holidays";
            tabs.ResumeLayout(false);
            scheduleTab.ResumeLayout(false);
            scheduleLayout.ResumeLayout(false);
            scheduleInput.ResumeLayout(false);
            scheduleInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)overridesGrid).EndInit();
            scheduleFooter.ResumeLayout(false);
            holidaysTab.ResumeLayout(false);
            holidayLayout.ResumeLayout(false);
            holidayInput.ResumeLayout(false);
            holidayInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)holidaysGrid).EndInit();
            holidayFooter.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
