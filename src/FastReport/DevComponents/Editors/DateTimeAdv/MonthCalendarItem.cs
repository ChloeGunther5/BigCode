namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;

    public class MonthCalendarItem : CalendarBase
    {
        private Size _Spacing;
        private List<DateTime> _AnnuallyMarkedDates;
        private List<DateTime> _MonthlyMarkedDates;
        private List<DateTime> _MarkedDates;
        private static string _BottomContainerName;
        private static string _TodayButtonName;
        private static string _ClearButtonName;
        private ItemContainer _BottomContainer;
        private ButtonItem _TodayButton;
        private ButtonItem _ClearButton;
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
        private int _MaxSelectionCount;
        private DateTime _SelectionStart;
        private DateTime _SelectionEnd;
        private bool _MultiSelect;
        private Point _MouseDownLocation;
        private DateTime _MouseDownDate;
        private List<DayOfWeek> _WeeklyMarkedDays;
        private DateTime _DisplayMonth;
        private MonthCalendarColors _Colors;
        private Size _CalendarDimensions;
        private bool _UpdatingSelectedDate;
        private DateTime _SelectedDate;
        private bool _TodayButtonVisible;
        private bool _ClearButtonVisible;
        private bool _DayClickAutoClosePopup;
        private bool _YearSelectionEnabled;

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

        static MonthCalendarItem();
        public MonthCalendarItem();
        private void ApplyCommonProperties(SingleMonthCalendar m);
        public void ApplySelection();
        private void ClearButtonClick(object sender, EventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem c);
        private ButtonItem CreateClearButton();
        private ButtonItem CreateTodayButton();
        private void FirstCalendarBackStyleChanged(object sender, EventArgs e);
        private void FirstCalendarMonthChanged(object sender, EventArgs e);
        private void FirstCalendarMonthChanging(object sender, EventArgs e);
        private string GetClearButtonText();
        public DayLabel GetDay(DateTime date);
        public DayLabel GetDayAt(int x, int y);
        private bool GetDesignMode();
        private string GetTodayButtonText();
        internal void InternalCopyToItem(MonthCalendarItem copy);
        private void InternalLabelMouseDown(object sender, MouseEventArgs e);
        private void InternalLabelMouseEnter(object sender, EventArgs e);
        private void InternalLabelMouseHover(object sender, EventArgs e);
        private void InternalLabelMouseLeave(object sender, EventArgs e);
        private void InternalLabelMouseMove(object sender, MouseEventArgs e);
        private void InternalLabelMouseUp(object sender, MouseEventArgs e);
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseMove(MouseEventArgs objArg);
        public override void InternalMouseUp(MouseEventArgs objArg);
        private void InternalPaintLabel(object sender, DayPaintEventArgs e);
        private void OnAnnuallyMarkedDatesChanged(DateTime[] dates);
        protected virtual void OnDateChanged(EventArgs e);
        protected virtual void OnDateSelected(DateRangeEventArgs e);
        protected virtual void OnDayClickAutoClosePopupChanged(bool oldValue, bool newValue);
        protected internal override void OnItemAdded(BaseItem item);
        protected virtual void OnLabelMouseDown(object sender, MouseEventArgs e);
        protected virtual void OnLabelMouseEnter(object sender, EventArgs e);
        protected virtual void OnLabelMouseHover(object sender, EventArgs e);
        protected virtual void OnLabelMouseLeave(object sender, EventArgs e);
        protected virtual void OnLabelMouseMove(object sender, MouseEventArgs e);
        protected virtual void OnLabelMouseUp(object sender, MouseEventArgs e);
        private void OnMarkedDatesChanged(DateTime[] dates);
        protected virtual void OnMonthChanged(EventArgs e);
        protected virtual void OnMonthChanging(EventArgs e);
        private void OnMonthlyMarkedDatesChanged(DateTime[] dates);
        private void OnMultiSelectChanged();
        protected virtual void OnPaintLabel(DayLabel label, DayPaintEventArgs e);
        private void OnWeeklyMarkedDaysChanged(DayOfWeek[] days);
        public override void RecalcSize();
        public void ReloadLocalizedStrings();
        public void RemoveAllAnnuallyMarkedDates();
        public void RemoveAllMarkedDates();
        public void RemoveAllMonthlyMarkedDates();
        public void RemoveAllWeeklyMarkedDays();
        public void RemoveAnnuallyMarkedDate(DateTime dt);
        public void RemoveMarkedDate(DateTime dt);
        public void RemoveMonthlyMarkedDate(DateTime dt);
        public void RemoveWeeklyMarkedDay(DayOfWeek day);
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
        private void SingleMonthSelectedDateChanged(object sender, EventArgs e);
        private void TodayButtonClick(object sender, EventArgs e);
        public void UpdateMarkedDates();
        private void UpdateSelectedDates(SingleMonthCalendar m);
        private void UpdateSystemButtonsVisibility();

        [DefaultValue(7), Description("Gets or sets the maximum number of days that can be selected in a month calendar control.")]
        public int MaxSelectionCount { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime SelectionStart { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime SelectionEnd { get; set; }

        [Description("Indicates selected range of dates for a month calendar control."), Bindable(true)]
        public System.Windows.Forms.SelectionRange SelectionRange { get; set; }

        [Description("Indicates whether selection of multiple dates up to the MaxSelectionCount is enabled."), DefaultValue(false)]
        public bool MultiSelect { get; set; }

        [DefaultValue((string) null), Localizable(true), Description("Indicates array of DateTime objects that determine which monthly days to mark using Colors.MonthlyMarker settings. ")]
        public DateTime[] MonthlyMarkedDates { get; set; }

        [Description("Indicates array of DayOfWeek members that determine which days of week to mark using Colors.WeeklyMarker settings. "), Localizable(true), DefaultValue((string) null)]
        public DayOfWeek[] WeeklyMarkedDays { get; set; }

        [Description("Indicates array of DateTime objects that determines which annual days are marked using Colors.AnnualMarker settings."), DefaultValue((string) null), Localizable(true)]
        public DateTime[] AnnuallyMarkedDates { get; set; }

        [Description("Indicates array of DateTime objects that determines which nonrecurring dates are marked using Colors.DayMarker settings."), Localizable(true), DefaultValue((string) null)]
        public DateTime[] MarkedDates { get; set; }

        [Description("Indicates the first month displayed on the control.")]
        public DateTime DisplayMonth { get; set; }

        [Browsable(false)]
        public int DisplayedMonthCount { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets colors used by control."), NotifyParentProperty(true), Category("Appearance")]
        public MonthCalendarColors Colors { get; }

        private SingleMonthCalendar FirstCalendar { get; }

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

        [Description("Indicates whether weekend days can be selected."), DefaultValue(true)]
        public bool WeekendDaysSelectable { get; set; }

        [Description("Indicates rule used to determine first week of the year for week of year display on calendar."), DefaultValue(0)]
        public CalendarWeekRule WeekOfYearRule { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime TodayDate { get; set; }

        [Browsable(false)]
        public bool TodayDateSet { get; }

        [DefaultValue(true), Description("Indicates whether today marker that indicates TodayDate is visible on the calendar.")]
        public bool ShowTodayMarker { get; set; }

        [Description("Indicates whether week of year is visible."), DefaultValue(false)]
        public bool ShowWeekNumbers { get; set; }

        [DefaultValue(true), Description("Indicates whether control uses the two letter day names.")]
        public bool TwoLetterDayName { get; set; }

        [DefaultValue((string) null), Description("Indicates array of custom names for days displayed on calendar header."), Localizable(true)]
        public string[] DayNames { get; set; }

        [Description("Indicates first day of week displayed on the calendar."), DefaultValue(0)]
        public DayOfWeek FirstDayOfWeek { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime SelectedDate { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ItemContainer BottomContainer { get; }

        [Browsable(false)]
        public ButtonItem TodayButton { get; }

        [DefaultValue(false), Description("Indicates whether Today button displayed at the bottom of the calendar is visible.")]
        public bool TodayButtonVisible { get; set; }

        [Description("Indicates whether Clear button displayed at the bottom of the calendar is visible. Clear button clears the currently selected date."), DefaultValue(false)]
        public bool ClearButtonVisible { get; set; }

        [DefaultValue(false), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool Expanded { get; set; }

        [DefaultValue(true), Browsable(false)]
        public bool DayClickAutoClosePopup { get; set; }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether Year/Century selection is enabled when calendar is displaying single month.")]
        public bool YearSelectionEnabled { get; set; }
    }
}

