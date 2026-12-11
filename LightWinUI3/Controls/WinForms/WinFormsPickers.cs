using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* MonthCalendar members. The WinUI calendar selects a single day, so a range always starts and ends on SelectedDate. */
    public partial class LightCalendar
    {
        private DateTime todayDate = DateTime.MinValue;
        private Day firstDayOfWeek = Day.Default;
        private bool showTodayCircle = true;
        private readonly List<DateTime> boldedDates = new List<DateTime>();
        private readonly List<DateTime> annuallyBoldedDates = new List<DateTime>();
        private readonly List<DateTime> monthlyBoldedDates = new List<DateTime>();
        private Font boldFont = null;
        private Font boldFontSource = null;


        [Category("Behavior")]
        [Description("Days drawn in bold.")]
        [Localizable(true)]
        public DateTime[] BoldedDates
        {
            get { return this.boldedDates.ToArray(); }
            set
            {
                this.boldedDates.Clear();
                if (value != null)
                    this.boldedDates.AddRange(value);

                this.Invalidate();
            }
        }


        private bool ShouldSerializeBoldedDates()
        {
            return this.boldedDates.Count > 0;
        }


        [Category("Behavior")]
        [Description("Days drawn in bold every year, only their month and day count.")]
        [Localizable(true)]
        public DateTime[] AnnuallyBoldedDates
        {
            get { return this.annuallyBoldedDates.ToArray(); }
            set
            {
                this.annuallyBoldedDates.Clear();
                if (value != null)
                    this.annuallyBoldedDates.AddRange(value);

                this.Invalidate();
            }
        }


        private bool ShouldSerializeAnnuallyBoldedDates()
        {
            return this.annuallyBoldedDates.Count > 0;
        }


        [Category("Behavior")]
        [Description("Days drawn in bold every month, only their day counts.")]
        [Localizable(true)]
        public DateTime[] MonthlyBoldedDates
        {
            get { return this.monthlyBoldedDates.ToArray(); }
            set
            {
                this.monthlyBoldedDates.Clear();
                if (value != null)
                    this.monthlyBoldedDates.AddRange(value);

                this.Invalidate();
            }
        }


        private bool ShouldSerializeMonthlyBoldedDates()
        {
            return this.monthlyBoldedDates.Count > 0;
        }


        [Browsable(false)]
        public Size SingleMonthSize
        {
            get { return this.Size; }
        }


        [Category("Behavior")]
        [Description("The day shown as today, follows the system clock until it's set.")]
        public DateTime TodayDate
        {
            get { return this.todayDate == DateTime.MinValue ? DateTime.Today : this.todayDate; }
            set
            {
                this.todayDate = value.Date;
                this.Invalidate();
            }
        }


        [Browsable(false)]
        public bool TodayDateSet
        {
            get { return this.todayDate != DateTime.MinValue; }
        }


        [Category("Behavior")]
        [Description("The day the weeks start on, Default uses the culture's.")]
        [DefaultValue(Day.Default)]
        public Day FirstDayOfWeek
        {
            get { return this.firstDayOfWeek; }
            set
            {
                this.firstDayOfWeek = value;
                this.Invalidate();
            }
        }


        [Category("Appearance")]
        [Description("Whether today is highlighted.")]
        [DefaultValue(true)]
        public bool ShowTodayCircle
        {
            get { return this.showTodayCircle; }
            set
            {
                this.showTodayCircle = value;
                this.Invalidate();
            }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime SelectionStart
        {
            get { return this.SelectedDate; }
            set { this.SelectedDate = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime SelectionEnd
        {
            get { return this.SelectedDate; }
            set { this.SelectedDate = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SelectionRange SelectionRange
        {
            get { return new SelectionRange(this.SelectedDate, this.SelectedDate); }
            set { this.SelectedDate = value.Start; }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int MaxSelectionCount { get; set; } = 7;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowToday { get; set; } = true;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowWeekNumbers { get; set; } = false;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Size CalendarDimensions { get; set; } = new Size(1, 1);


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ScrollChange { get; set; } = 0;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color TitleBackColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color TitleForeColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color TrailingForeColor { get; set; } = Color.Empty;


        public void AddBoldedDate(DateTime date)
        {
            this.boldedDates.Add(date.Date);
        }


        public void AddAnnuallyBoldedDate(DateTime date)
        {
            this.annuallyBoldedDates.Add(date.Date);
        }


        public void AddMonthlyBoldedDate(DateTime date)
        {
            this.monthlyBoldedDates.Add(date.Date);
        }


        public void RemoveBoldedDate(DateTime date)
        {
            this.boldedDates.RemoveAll(day => day == date.Date);
        }


        public void RemoveAnnuallyBoldedDate(DateTime date)
        {
            this.annuallyBoldedDates.RemoveAll(day => day.Month == date.Month && day.Day == date.Day);
        }


        public void RemoveMonthlyBoldedDate(DateTime date)
        {
            this.monthlyBoldedDates.RemoveAll(day => day.Day == date.Day);
        }


        public void RemoveAllBoldedDates()
        {
            this.boldedDates.Clear();
        }


        public void RemoveAllAnnuallyBoldedDates()
        {
            this.annuallyBoldedDates.Clear();
        }


        public void RemoveAllMonthlyBoldedDates()
        {
            this.monthlyBoldedDates.Clear();
        }


        /* Like MonthCalendar, the Add and Remove methods show their change after UpdateBoldedDates. */
        public void UpdateBoldedDates()
        {
            this.Invalidate();
        }


        /* The shown month, or with visible false every day of the six week grid, including those of the months around it. */
        public SelectionRange GetDisplayRange(bool visible)
        {
            if (visible)
                return new SelectionRange(this.displayMonth, this.displayMonth.AddMonths(1).AddDays(-1));

            return new SelectionRange(this.FirstVisibleDay, this.FirstVisibleDay.AddDays(41));
        }


        /* The WinUI calendar shows one month at a time. */
        public void SetCalendarDimensions(int x, int y)
        {
            this.CalendarDimensions = new Size(x, y);
        }


        public void SetDate(DateTime date)
        {
            this.SelectedDate = date;
        }


        public void SetSelectionRange(DateTime date1, DateTime date2)
        {
            this.SelectedDate = date1 < date2 ? date1 : date2;
        }


        public void ResetTodayDate()
        {
            this.todayDate = DateTime.MinValue;
            this.Invalidate();
        }


        private bool IsBoldedDate(DateTime day)
        {
            return this.boldedDates.Contains(day)
                || this.annuallyBoldedDates.Exists(date => date.Month == day.Month && date.Day == day.Day)
                || this.monthlyBoldedDates.Exists(date => date.Day == day.Day);
        }


        /* The bold variant of Font, made again when Font changes. */
        private Font BoldFont
        {
            get
            {
                if (this.boldFont == null || this.boldFontSource != this.Font)
                {
                    if (this.boldFont != null)
                        this.boldFont.Dispose();

                    this.boldFontSource = this.Font;
                    this.boldFont = new Font(this.Font, FontStyle.Bold);
                }

                return this.boldFont;
            }
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing && this.boldFont != null)
            {
                this.boldFont.Dispose();
                this.boldFont = null;
            }

            base.Dispose(disposing);
        }


        private bool ShouldSerializeTodayDate()
        {
            return this.todayDate != DateTime.MinValue;
        }


        private DayOfWeek EffectiveFirstDayOfWeek
        {
            get
            {
                if (this.firstDayOfWeek == Day.Default)
                    return CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;

                /* Day counts from Monday, DayOfWeek from Sunday. */
                return (DayOfWeek)(((int)this.firstDayOfWeek + 1) % 7);
            }
        }
    }






    public partial class LightDatePicker
    {
        private bool showCheckBox = false;
        private bool isChecked = true;


        [Category("Appearance")]
        [Description("Shows a check box before the date, an unchecked box means no date is chosen.")]
        [DefaultValue(false)]
        public bool ShowCheckBox
        {
            get { return this.showCheckBox; }
            set
            {
                this.showCheckBox = value;
                this.Invalidate();
            }
        }


        [Category("Behavior")]
        [Description("Whether the check box is checked, only used with ShowCheckBox.")]
        [DefaultValue(true)]
        [Bindable(true)]
        public bool Checked
        {
            get { return this.isChecked; }
            set
            {
                if (this.isChecked == value)
                    return;

                this.isChecked = value;
                this.Invalidate();
                this.OnValueChanged(EventArgs.Empty);
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowUpDown { get; set; } = false;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LeftRightAlignment DropDownAlign { get; set; } = LeftRightAlignment.Left;


        [Category("Action")]
        public event EventHandler DropDown;


        [Category("Action")]
        public event EventHandler CloseUp;


        public static readonly DateTime MinDateTime = DateTimePicker.MinDateTime;


        public static readonly DateTime MaxDateTime = DateTimePicker.MaxDateTime;


        public static DateTime MinimumDateTime
        {
            get { return DateTimePicker.MinimumDateTime; }
        }


        public static DateTime MaximumDateTime
        {
            get { return DateTimePicker.MaximumDateTime; }
        }


        [Browsable(false)]
        public int PreferredHeight
        {
            get { return this.Height; }
        }


        /* The picker opens its own WinUI calendar, so the settings of the WinForms drop down calendar have no effect. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Font CalendarFont { get; set; } = null;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CalendarForeColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CalendarMonthBackground { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CalendarTitleBackColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CalendarTitleForeColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CalendarTrailingForeColor { get; set; } = Color.Empty;


        [Category("Property Changed")]
        public event EventHandler FormatChanged;


        protected virtual void OnFormatChanged(EventArgs e)
        {
            EventHandler handler = this.FormatChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnDropDown(EventArgs e)
        {
            EventHandler handler = this.DropDown;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnCloseUp(EventArgs e)
        {
            EventHandler handler = this.CloseUp;
            if (handler != null)
                handler(this, e);
        }


        private Rectangle CheckBoxBounds
        {
            get
            {
                int size = this.DipInt(16);
                return new Rectangle(this.DipInt(11), (this.Height - size) / 2, size, size);
            }
        }


        private void PaintCheckBox(Graphics graphics, Color background)
        {
            Palette palette = this.Palette;
            RectangleF box = this.CheckBoxBounds;
            float radius = this.Dip(3f);

            if (this.isChecked)
            {
                Color fill = this.Enabled ? palette.AccentDefault : palette.AccentDisabled;
                Color glyph = this.Enabled ? palette.TextOnAccentPrimary : palette.TextOnAccentDisabled;
                Rendering.FillRoundedRectangle(graphics, fill, box, radius);
                Rendering.DrawCheckMark(graphics, box, Rendering.Compose(glyph, Rendering.Compose(fill, background)), this.Dip(1.5f));
                return;
            }

            Rendering.FillRoundedRectangle(graphics, this.Enabled ? palette.ControlAltFillSecondary : palette.ControlAltFillDisabled, box, radius);
            Rendering.DrawRoundedRectangle(graphics, this.Enabled ? palette.ControlStrongStrokeDefault : palette.ControlStrongStrokeDisabled, box, radius, Math.Max(1f, this.ScaleFactor));
        }
    }






    public partial class LightTimePicker
    {
        /* DateTimePicker names for Time and TimeChanged, Value is today's date at the picked time. */
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Bindable(true)]
        public DateTime Value
        {
            get { return DateTime.Today + this.Time; }
            set { this.Time = value.TimeOfDay; }
        }


        [Browsable(false)]
        public event EventHandler ValueChanged
        {
            add { this.TimeChanged += value; }
            remove { this.TimeChanged -= value; }
        }


        private DateTimePickerFormat format = DateTimePickerFormat.Time;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTimePickerFormat Format
        {
            get { return this.format; }
            set
            {
                if (this.format == value)
                    return;

                this.format = value;
                this.OnFormatChanged(EventArgs.Empty);
            }
        }


        /* The time picker always has a time, so these date settings of DateTimePicker have no effect. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowCheckBox { get; set; } = false;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Checked { get; set; } = true;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime MinDate { get; set; } = DateTimePicker.MinimumDateTime;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime MaxDate { get; set; } = DateTimePicker.MaximumDateTime;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LeftRightAlignment DropDownAlign { get; set; } = LeftRightAlignment.Left;


        [Category("Action")]
        public event EventHandler DropDown;


        [Category("Action")]
        public event EventHandler CloseUp;


        public static readonly DateTime MinDateTime = DateTimePicker.MinDateTime;


        public static readonly DateTime MaxDateTime = DateTimePicker.MaxDateTime;


        public static DateTime MinimumDateTime
        {
            get { return DateTimePicker.MinimumDateTime; }
        }


        public static DateTime MaximumDateTime
        {
            get { return DateTimePicker.MaximumDateTime; }
        }


        [Browsable(false)]
        public int PreferredHeight
        {
            get { return this.Height; }
        }


        /* The picker opens its own WinUI calendar, so the settings of the WinForms drop down calendar have no effect. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Font CalendarFont { get; set; } = null;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CalendarForeColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CalendarMonthBackground { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CalendarTitleBackColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CalendarTitleForeColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CalendarTrailingForeColor { get; set; } = Color.Empty;


        [Category("Property Changed")]
        public event EventHandler FormatChanged;


        protected virtual void OnFormatChanged(EventArgs e)
        {
            EventHandler handler = this.FormatChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnDropDown(EventArgs e)
        {
            EventHandler handler = this.DropDown;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnCloseUp(EventArgs e)
        {
            EventHandler handler = this.CloseUp;
            if (handler != null)
                handler(this, e);
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string CustomFormat { get; set; } = "";


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ShowUpDown { get; set; } = false;
    }
}
