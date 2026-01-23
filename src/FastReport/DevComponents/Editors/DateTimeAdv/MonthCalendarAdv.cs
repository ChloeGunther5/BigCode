namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(DotNetBarManager), "MonthCalendarAdv.ico"), ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.MonthCalendarAdvDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class MonthCalendarAdv : ItemControl
    {
        private MonthCalendarItem _MonthCalendar;
        private EventHandler MonthChanged;
        private EventHandler MonthChanging;
        private DayPaintEventHandler PaintLabel;
        private MouseEventHandler LabelMouseDown;
        private MouseEventHandler LabelMouseUp;
        private EventHandler LabelMouseEnter;
        private EventHandler LabelMouseLeave;
        private MouseEventHandler LabelMouseMove;
        private EventHandler LabelMouseHover;
        private EventHandler DateChanged;
        private DateRangeEventHandler DateSelected;
        private Size _PreferredSize;

        [Description("Occurs when SelectedDate property has changed.")]
        public event EventHandler DateChanged;

        [Description("Occurs when the user makes an explicit date selection using the mouse.")]
        public event DateRangeEventHandler DateSelected;

        [Description("Occurs when mouse button is pressed over the day/week label inside of the calendar.")]
        public event MouseEventHandler LabelMouseDown;

        [Description("Occurs when mouse enters the day/week label inside of the calendar.")]
        public event EventHandler LabelMouseEnter;

        [Description("Occurs when mouse remains still inside an day/week label of the calendar for an amount of time.")]
        public event EventHandler LabelMouseHover;

        [Description("Occurs when mouse leaves the day/week label inside of the calendar.")]
        public event EventHandler LabelMouseLeave;

        [Description("Occurs when mouse moves over the day/week label inside of the calendar.")]
        public event MouseEventHandler LabelMouseMove;

        [Description("Occurs when mouse button is released over day/week label inside of the calendar.")]
        public event MouseEventHandler LabelMouseUp;

        public event EventHandler MonthChanged;

        public event EventHandler MonthChanging;

        public event DayPaintEventHandler PaintLabel;

        public MonthCalendarAdv();
        private void AdjustSize();
        public DayLabel GetDay(DateTime date);
        public DayLabel GetDayAt(int x, int y);
        internal bool GetDesignModeInternal();
        public override Size GetPreferredSize(Size proposedSize);
        public void InvalidateAutoSize();
        private void MonthCalendar_DateChanged(object sender, EventArgs e);
        private void MonthCalendar_DateSelected(object sender, DateRangeEventArgs e);
        private void MonthCalendar_LabelMouseDown(object sender, MouseEventArgs e);
        private void MonthCalendar_LabelMouseEnter(object sender, EventArgs e);
        private void MonthCalendar_LabelMouseHover(object sender, EventArgs e);
        private void MonthCalendar_LabelMouseLeave(object sender, EventArgs e);
        private void MonthCalendar_LabelMouseMove(object sender, MouseEventArgs e);
        private void MonthCalendar_LabelMouseUp(object sender, MouseEventArgs e);
        private void MonthCalendar_MonthChanged(object sender, EventArgs e);
        private void MonthCalendar_MonthChanging(object sender, EventArgs e);
        private void MonthCalendar_PaintLabel(object sender, DayPaintEventArgs e);
        protected virtual void OnDateChanged(EventArgs e);
        protected virtual void OnDateSelected(DateRangeEventArgs e);
        protected override void OnFontChanged(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected virtual void OnLabelMouseDown(object sender, MouseEventArgs e);
        protected virtual void OnLabelMouseEnter(object sender, EventArgs e);
        protected virtual void OnLabelMouseHover(object sender, EventArgs e);
        protected virtual void OnLabelMouseLeave(object sender, EventArgs e);
        protected virtual void OnLabelMouseMove(object sender, MouseEventArgs e);
        protected virtual void OnLabelMouseUp(object sender, MouseEventArgs e);
        protected virtual void OnMonthChanged(EventArgs e);
        protected virtual void OnMonthChanging(EventArgs e);
        protected virtual void OnPaintLabel(object label, DayPaintEventArgs e);
        public void RemoveAllAnnuallyMarkedDates();
        public void RemoveAllMarkedDates();
        public void RemoveAllMonthlyMarkedDates();
        public void RemoveAllWeeklyMarkedDays();
        public void RemoveAnnuallyMarkedDate(DateTime dt);
        public void RemoveMarkedDate(DateTime dt);
        public void RemoveMonthlyMarkedDate(DateTime dt);
        public void RemoveWeeklyMarkedDay(DayOfWeek dt);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAnnuallyMarkedDates();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCalendarDimensions();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDaySize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetMarkedDates();
        public void ResetMaxDate();
        public void ResetMinDate();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetMonthlyMarkedDates();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWeeklyMarkedDays();
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified);
        public void SetCalendarDimensions(int columns, int rows);
        public void SetSelectionRange(DateTime startDate, DateTime endDate);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAnnuallyMarkedDates();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCalendarDimensions();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDaySize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMarkedDates();
        public bool ShouldSerializeMaxDate();
        public bool ShouldSerializeMinDate();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMonthlyMarkedDates();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSelectionRange();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWeeklyMarkedDays();
        public void UpdateMarkedDates();

        [DefaultValue((string) null), Localizable(true), Description("Indicates array of DateTime objects that determine which monthly days to mark using Colors.MonthlyMarker settings. ")]
        public DateTime[] MonthlyMarkedDates { get; set; }

        [Localizable(true), DefaultValue((string) null), Description("Indicates array of DateTime objects that determine which monthly days to mark using Colors.MonthlyMarker settings. ")]
        public DayOfWeek[] WeeklyMarkedDays { get; set; }

        [Description("Indicates array of DateTime objects that determines which annual days are marked using Colors.AnnualMarker settings."), Localizable(true), DefaultValue((string) null)]
        public DateTime[] AnnuallyMarkedDates { get; set; }

        [Localizable(true), DefaultValue((string) null), Description("Indicates array of DateTime objects that determines which non-recurring dates are marked using Colors.DayMarker settings.")]
        public DateTime[] MarkedDates { get; set; }

        [Description("Indicates the first month displayed on the control.")]
        public DateTime DisplayMonth { get; set; }

        [Browsable(false)]
        public int DisplayedMonthCount { get; }

        [Category("Appearance"), NotifyParentProperty(true), Description("Gets colors used by control."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public MonthCalendarColors Colors { get; }

        [Description("Indicate size of each day item on the calendar.")]
        public Size DaySize { get; set; }

        [Description("Indicates minimum date and time that can be selected in the control.")]
        public DateTime MinDate { get; set; }

        [Description("Indicates maximum date and time that can be selected in the control.")]
        public DateTime MaxDate { get; set; }

        [Category("Style"), Browsable(true), Description("Specifies the commands container background style. Commands container displays Today and Clear buttons if they are visible."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle CommandsBackgroundStyle { get; }

        [Browsable(true), Category("Style"), Description("Indicates navigation container background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle NavigationBackgroundStyle { get; }

        [Description("Indicates number of columns and rows of months displayed on control.")]
        public Size CalendarDimensions { get; set; }

        [DefaultValue(true), Description("Indicates whether weekend days can be selected.")]
        public bool WeekendDaysSelectable { get; set; }

        [Description("Indicates rule used to determine first week of the year for week of year display on calendar."), DefaultValue(0)]
        public CalendarWeekRule WeekOfYearRule { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime TodayDate { get; set; }

        [Browsable(false)]
        public bool TodayDateSet { get; }

        [DefaultValue(true), Description("Indicates whether today marker that indicates TodayDate is visible on the calendar.")]
        public bool ShowTodayMarker { get; set; }

        [DefaultValue(false), Description("Indicates whether week of year is visible.")]
        public bool ShowWeekNumbers { get; set; }

        [DefaultValue((string) null), Description("Indicates array of custom names for days displayed on calendar header."), Localizable(true)]
        public string[] DayNames { get; set; }

        [DefaultValue(0), Description("Indicates first day of week displayed on the calendar.")]
        public DayOfWeek FirstDayOfWeek { get; set; }

        [DefaultValue(true), Description("Indicates whether control uses the two letter day names.")]
        public bool TwoLetterDayName { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime SelectedDate { get; set; }

        [Description("Indicates whether selection of multiple dates up to the MaxSelectionCount is enabled."), DefaultValue(false)]
        public bool MultiSelect { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ItemContainer BottomContainer { get; }

        [DefaultValue(false), Description("Indicates whether Today button displayed at the bottom of the calendar is visible.")]
        public bool TodayButtonVisible { get; set; }

        [DefaultValue(false), Description("Indicates whether Clear button displayed at the bottom of the calendar is visible. Clear button clears the currently selected date.")]
        public bool ClearButtonVisible { get; set; }

        [DefaultValue(7), Description("Gets or sets the maximum number of days that can be selected in a month calendar control.")]
        public int MaxSelectionCount { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public DateTime SelectionStart { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public DateTime SelectionEnd { get; set; }

        [Bindable(true), Description("Indicates selected range of dates for a month calendar control. ")]
        public System.Windows.Forms.SelectionRange SelectionRange { get; set; }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether Year/Century selection is enabled when calendar is displaying single month.")]
        public bool YearSelectionEnabled { get; set; }

        [EditorBrowsable(EditorBrowsableState.Always), DefaultValue(false), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override bool AutoSize { get; set; }

        [Browsable(false)]
        public override bool ThemeAware { get; set; }
    }
}

