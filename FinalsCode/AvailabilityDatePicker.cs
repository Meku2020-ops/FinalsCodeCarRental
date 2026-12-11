using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace FinalsCode
{
    public sealed class AvailabilityDatePicker : UserControl
    {
        private readonly TextBox _dateText;
        private readonly Button _calendarButton;
        private DateTime _value = DateTime.Today;
        private DateTime _minDate = DateTimePicker.MinimumDateTime;
        private DateTime _maxDate = DateTimePicker.MaximumDateTime;

        public AvailabilityDatePicker()
        {
            Height = 24;
            MinimumSize = new Size(100, 24);

            _dateText = new TextBox
            {
                BorderStyle = BorderStyle.FixedSingle,
                Dock = DockStyle.Fill,
                ReadOnly = true,
                TabStop = false
            };
            _calendarButton = new Button
            {
                Dock = DockStyle.Right,
                Width = 25,
                Text = "▼",
                Font = new Font("Segoe UI", 7F),
                FlatStyle = FlatStyle.Flat,
                TabStop = true
            };
            _calendarButton.FlatAppearance.BorderSize = 0;
            _calendarButton.Click += (sender, args) => ShowCalendar();
            _dateText.Click += (sender, args) => ShowCalendar();
            Controls.Add(_dateText);
            Controls.Add(_calendarButton);
            UpdateDateText();
        }

        public event EventHandler? ValueChanged;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTimePickerFormat Format { get; set; } = DateTimePickerFormat.Short;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime Value
        {
            get => _value;
            set
            {
                DateTime normalized = value.Date;
                if (normalized < _minDate.Date) normalized = _minDate.Date;
                if (normalized > _maxDate.Date) normalized = _maxDate.Date;
                if (_value.Date == normalized) return;

                _value = normalized;
                UpdateDateText();
                ValueChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime MinDate
        {
            get => _minDate;
            set
            {
                _minDate = value.Date;
                if (_value.Date < _minDate.Date) Value = _minDate;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime MaxDate
        {
            get => _maxDate;
            set
            {
                _maxDate = value.Date;
                if (_value.Date > _maxDate.Date) Value = _maxDate;
            }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Func<DateTime, bool>? IsDateUnavailable { get; set; }

        private void UpdateDateText()
        {
            _dateText.Text = Format == DateTimePickerFormat.Long
                ? _value.ToLongDateString()
                : _value.ToShortDateString();
        }

        private void ShowCalendar()
        {
            using (var calendar = new AvailabilityCalendarForm(
                _value, _minDate, _maxDate, IsDateUnavailable))
            {
                if (calendar.ShowDialog(FindForm()) == DialogResult.OK)
                    Value = calendar.SelectedDate;
            }
        }
    }

    internal sealed class AvailabilityCalendarForm : Form
    {
        private readonly DateTime _minDate;
        private readonly DateTime _maxDate;
        private readonly Func<DateTime, bool>? _isDateUnavailable;
        private readonly Label _monthLabel;
        private readonly TableLayoutPanel _daysGrid;
        private DateTime _displayedMonth;

        public AvailabilityCalendarForm(
            DateTime selectedDate,
            DateTime minDate,
            DateTime maxDate,
            Func<DateTime, bool>? isDateUnavailable)
        {
            _minDate = minDate.Date;
            _maxDate = maxDate.Date;
            _isDateUnavailable = isDateUnavailable;
            _displayedMonth = new DateTime(selectedDate.Year, selectedDate.Month, 1);
            SelectedDate = selectedDate.Date;

            Text = "Select date";
            ClientSize = new Size(286, 286);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;

            var previousButton = new Button
            {
                Text = "‹",
                Location = new Point(10, 10),
                Size = new Size(36, 28)
            };
            previousButton.Click += (sender, args) => ChangeMonth(-1);
            var nextButton = new Button
            {
                Text = "›",
                Location = new Point(240, 10),
                Size = new Size(36, 28)
            };
            nextButton.Click += (sender, args) => ChangeMonth(1);
            _monthLabel = new Label
            {
                Location = new Point(50, 14),
                Size = new Size(186, 22),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold)
            };

            var weekdays = new TableLayoutPanel
            {
                Location = new Point(10, 48),
                Size = new Size(266, 24),
                ColumnCount = 7,
                RowCount = 1
            };
            for (int column = 0; column < 7; column++)
            {
                weekdays.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 7F));
                string dayName = CultureInfo.CurrentCulture.DateTimeFormat
                    .AbbreviatedDayNames[(column + (int)CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek) % 7];
                weekdays.Controls.Add(new Label
                {
                    Text = dayName,
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = Color.FromArgb(71, 85, 105)
                }, column, 0);
            }

            _daysGrid = new TableLayoutPanel
            {
                Location = new Point(10, 74),
                Size = new Size(266, 168),
                ColumnCount = 7,
                RowCount = 6
            };
            for (int column = 0; column < 7; column++)
                _daysGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 7F));
            for (int row = 0; row < 6; row++)
                _daysGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / 6F));

            Controls.Add(previousButton);
            Controls.Add(_monthLabel);
            Controls.Add(nextButton);
            Controls.Add(weekdays);
            Controls.Add(_daysGrid);
            Controls.Add(new Label
            {
                Text = "Booked dates are greyed out.",
                Location = new Point(10, 250),
                Size = new Size(266, 24),
                ForeColor = Color.FromArgb(100, 116, 139),
                TextAlign = ContentAlignment.MiddleCenter
            });

            RefreshDays();
        }

        public DateTime SelectedDate { get; private set; }

        private void ChangeMonth(int offset)
        {
            DateTime nextMonth = _displayedMonth.AddMonths(offset);
            if (nextMonth < new DateTime(_minDate.Year, _minDate.Month, 1) ||
                nextMonth > new DateTime(_maxDate.Year, _maxDate.Month, 1))
                return;

            _displayedMonth = nextMonth;
            RefreshDays();
        }

        private void RefreshDays()
        {
            _daysGrid.Controls.Clear();
            _monthLabel.Text = _displayedMonth.ToString("MMMM yyyy");
            DateTime firstDay = new DateTime(_displayedMonth.Year, _displayedMonth.Month, 1);
            int offset = ((int)firstDay.DayOfWeek -
                (int)CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek + 7) % 7;
            DateTime gridStart = firstDay.AddDays(-offset);

            for (int index = 0; index < 42; index++)
            {
                DateTime date = gridStart.AddDays(index);
                bool inDisplayedMonth = date.Month == _displayedMonth.Month;
                bool unavailable = !inDisplayedMonth || date < _minDate || date > _maxDate ||
                    (_isDateUnavailable != null && _isDateUnavailable(date));
                var dayButton = new Button
                {
                    Text = inDisplayedMonth ? date.Day.ToString() : "",
                    Dock = DockStyle.Fill,
                    Margin = new Padding(1),
                    FlatStyle = FlatStyle.Flat,
                    UseVisualStyleBackColor = false,
                    Enabled = !unavailable,
                    BackColor = date == SelectedDate ? Color.FromArgb(13, 148, 136) : Color.White,
                    ForeColor = date == SelectedDate ? Color.White : Color.FromArgb(15, 23, 42)
                };
                dayButton.FlatAppearance.BorderSize = 0;
                if (unavailable)
                {
                    dayButton.BackColor = Color.Gainsboro;
                    dayButton.ForeColor = Color.Gray;
                }
                else
                {
                    DateTime chosenDate = date;
                    dayButton.Click += (sender, args) =>
                    {
                        SelectedDate = chosenDate;
                        DialogResult = DialogResult.OK;
                        Close();
                    };
                }
                _daysGrid.Controls.Add(dayButton, index % 7, index / 7);
            }
        }
    }
}
