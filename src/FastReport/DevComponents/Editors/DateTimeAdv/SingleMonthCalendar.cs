namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.ItemContainerDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class SingleMonthCalendar : CalendarBase
    {
        private const string NavigationContainerName = "navigationContainer";
        private const string NavMonthLabel = "monthLabel";
        private const string NavYearLabel = "yearLabel";
        private const string NavDecreaseMonth = "decreaseMonth";
        private const string NavIncreaseMonth = "increaseMonth";
        private const string NavDecreaseYear = "decreaseYear";
        private const string NavIncreaseYear = "increaseYear";
        private const string MonthsPopupMenu = "monthsPopupMenu";
        internal static readonly Size _DefaultDaySize;
        private ButtonItem _MonthsPopupMenu;
        private YearSelectorControl _YearSelector;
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
        private bool _YearSelectionEnabled;
        private eCurrentSingleMonthCalendarOperation _CurrentOperation;
        private DateTime _DisplayMonth;
        private DayOfWeek _FirstDayOfWeek;
        internal bool _TrailingDaysVisible;
        internal bool _TrailingDaysBeforeVisible;
        internal bool _TrailingDaysAfterVisible;
        private bool _ShowWeekNumbers;
        private CalendarWeekRule _WeekOfYearRule;
        private Size _DaySize;
        private MonthCalendarColors _Colors;
        private bool _MultiSelect;
        private bool _MouseSelectionEnabled;
        private DateTime _SelectedDate;
        private bool _WeekendDaysSelectable;
        private eLabelPartAlignment _DefaultDayLabelTextAlign;
        private bool _TwoLetterDayName;
        private string[] _DayNames;
        private bool _HeaderNavigationEnabled;
        private bool _ShowTodayMarker;
        private DateTime _TodayDate;
        private DateTime _MinDate;
        private DateTime _MaxDate;
        private int _NavigationMonthsAheadVisibility;
        private bool _DayClickAutoClosePopup;

        [Description("Occurs when SelectedDate property has changed.")]
        public event EventHandler DateChanged;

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

        static SingleMonthCalendar();
        public SingleMonthCalendar();
        private void AnimationCompleted(object sender, EventArgs e);
        private void ApplyAnnualMarker(DayLabel day);
        private void ApplyDayMarker(DayLabel day);
        private void ApplyDayOfWeekMarker(DayLabel day);
        private void ApplyMarker(DayLabel day, DateAppearanceDescription c);
        private void ApplyMonthlyMarker(DayLabel day);
        private void ApplyWeeklyMarker(DayLabel day);
        private void ApplyWeekOfYearMarker(DayLabel day);
        private bool AutoSelectDate();
        private bool CanSelect(DateTime d);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem c);
        internal void DayLabelClick(DayLabel day);
        private bool[] GetAnnualMarkers(int month);
        private DateTime GetBeginningOfTheMonth(DateTime date);
        internal MonthCalendarColors GetColors();
        public DayLabel GetDayLabel(DateTime date);
        private bool[] GetMarkedDays(int month, int year);
        private bool[] GetMonthlyMarkers();
        private ItemContainer GetNavigationContainer();
        private string GetTwoLetterDayName(string s);
        private bool[] GetWeeklyMarkers();
        private void MonthNavigationDecreaseClick(object sender, EventArgs e);
        private void MonthNavigationIncreaseClick(object sender, EventArgs e);
        protected virtual void OnDayClickAutoClosePopupChanged(bool oldValue, bool newValue);
        private void OnDaySizeChanged();
        private void OnHeaderNavigationEnabledChanged();
        internal void OnLabelMouseDown(DayLabel sender, MouseEventArgs e);
        internal void OnLabelMouseEnter(DayLabel sender, EventArgs e);
        internal void OnLabelMouseHover(DayLabel sender, EventArgs e);
        internal void OnLabelMouseLeave(DayLabel sender, EventArgs e);
        internal void OnLabelMouseMove(DayLabel sender, MouseEventArgs e);
        internal void OnLabelMouseUp(DayLabel sender, MouseEventArgs e);
        protected virtual void OnMonthChanged(EventArgs e);
        protected virtual void OnMonthChanging(EventArgs e);
        internal void OnPaintLabel(DayLabel label, DayPaintEventArgs e);
        protected virtual void OnSelectedDateChanged(EventArgs e);
        private void OnShowWeekNumbersChanged();
        protected internal override void OnSubItemExpandChange(BaseItem item);
        private void OnTrailingDaysVisibleChanged();
        public override void Paint(ItemPaintArgs p);
        private void PopupMonthSelectionClick(object sender, EventArgs e);
        public override void RecalcSize();
        private void RemoveYearSelector(bool animate);
        private void ResetDayLabel(DayLabel day);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDaySize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetMaxDate();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetMinDate();
        private void SetDisplayMonth(DateTime date, eEventSource source);
        private void SetDisplayMonth(int month, int year, eEventSource source);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDaySize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMaxDate();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMinDate();
        private void ShowAnimationCompleted(object sender, EventArgs e);
        private void ShowMonthSelectionPopupMenu(object sender, EventArgs e);
        private void ShowYearSelection(object sender, EventArgs e);
        private void UpdateNavigationButtonsEnabled();
        private void UpdateTodayMarker();
        private void YearNavigationDecreaseClick(object sender, EventArgs e);
        private void YearNavigationIncreaseClick(object sender, EventArgs e);
        private void YearSelectorSelectedYearChanged(object sender, EventArgs e);

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether Year/Century selection is enabled.")]
        public bool YearSelectionEnabled { get; set; }

        [Description("")]
        public DateTime DisplayMonth { get; set; }

        [DefaultValue(0), Description("Indicates first day of week displayed on the calendar.")]
        public DayOfWeek FirstDayOfWeek { get; set; }

        [DefaultValue(true)]
        public bool TrailingDaysVisible { get; set; }

        internal bool TrailingDaysBeforeVisible { get; set; }

        internal bool TrailingDaysAfterVisible { get; set; }

        [Description("Indicates whether week of year is visible."), DefaultValue(false)]
        public bool ShowWeekNumbers { get; set; }

        [DefaultValue(0), Description("Indicates rule used to determine first week of the year for week of year display on calendar.")]
        public CalendarWeekRule WeekOfYearRule { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override SubItemsCollection SubItems { get; }

        [Description("Indicate size of each day item on the calendar.")]
        public Size DaySize { get; set; }

        [NotifyParentProperty(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Appearance"), Description("Gets colors used by control.")]
        public MonthCalendarColors Colors { get; }

        [Description("Indicates whether multiple days can be selected by clicking each day."), DefaultValue(false)]
        public bool MultiSelect { get; set; }

        [Description("Indicates whether selection of dates using mouse is enabled."), DefaultValue(true)]
        public bool MouseSelectionEnabled { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime SelectedDate { get; set; }

        [Description("Indicates whether weekend days can be selected."), DefaultValue(true)]
        public bool WeekendDaysSelectable { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(false)]
        public override bool Expanded { get; set; }

        [DefaultValue(4), Description("Indicates default text alignment for the DayLabel items representing calendar days.")]
        public eLabelPartAlignment DefaultDayLabelTextAlign { get; set; }

        [Description("Indicates whether control uses the two letter day names."), DefaultValue(true)]
        public bool TwoLetterDayName { get; set; }

        [Description("Indicates array of custom names for days displayed on calendar header."), DefaultValue((string) null), Localizable(true)]
        public string[] DayNames { get; set; }

        [Description("Indicates whether header navigation buttons for month and year are visible."), DefaultValue(true)]
        public bool HeaderNavigationEnabled { get; set; }

        [Category("Style"), Browsable(true), Description("Indicates navigation container background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle NavigationBackgroundStyle { get; }

        [Description("Indicates whether today marker that indicates TodayDate is visible on the calendar."), DefaultValue(true)]
        public bool ShowTodayMarker { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime TodayDate { get; set; }

        [Browsable(false)]
        public bool TodayDateSet { get; }

        [Description("Indicates minimum date and time that can be selected in the control.")]
        public DateTime MinDate { get; set; }

        [Description("Indicates maximum date and time that can be selected in the control.")]
        public DateTime MaxDate { get; set; }

        internal int NavigationMonthsAheadVisibility { get; set; }

        [DefaultValue(true), Browsable(false)]
        public bool DayClickAutoClosePopup { get; set; }
    }
}

