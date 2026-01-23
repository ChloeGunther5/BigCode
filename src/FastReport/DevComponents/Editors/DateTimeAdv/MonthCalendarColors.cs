namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [DesignTimeVisible(false), TypeConverter(typeof(ExpandableObjectConverter)), ToolboxItem(false)]
    public class MonthCalendarColors
    {
        private BaseItem _Parent;
        private DateAppearanceDescription _Today;
        private DateAppearanceDescription _Selection;
        private DateAppearanceDescription _TrailingDay;
        private DateAppearanceDescription _WeekOfYear;
        private Color _DaysDividerBorderColors;
        private DateAppearanceDescription _Day;
        private DateAppearanceDescription _Weekend;
        private DateAppearanceDescription _TrailingWeekend;
        private DateAppearanceDescription _DayLabel;
        private DateAppearanceDescription _MonthlyMarker;
        private DateAppearanceDescription _AnnualMarker;
        private DateAppearanceDescription _DayMarker;
        private DateAppearanceDescription _WeeklyMarker;

        public MonthCalendarColors();
        private void Refresh();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDay();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDayLabel();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDaysDividerBorderColors();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelection();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetToday();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTrailingDay();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTrailingWeekend();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWeekend();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWeekOfYear();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDaysDividerBorderColors();

        internal BaseItem Parent { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), NotifyParentProperty(true), Description("Indicates appearance settings for the todays date.")]
        public DateAppearanceDescription Today { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), NotifyParentProperty(true), Description("Indicates appearance settings for selected days.")]
        public DateAppearanceDescription Selection { get; }

        [Description("Indicates appearance settings for the trailing days on calendar."), NotifyParentProperty(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public DateAppearanceDescription TrailingDay { get; }

        [NotifyParentProperty(true), Description("Indicates appearance settings for the labels that show week of year number."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public DateAppearanceDescription WeekOfYear { get; }

        [Description("Indicates days divider line color."), Category("Colors")]
        public Color DaysDividerBorderColors { get; set; }

        [NotifyParentProperty(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Indicates appearance settings for the numeric day of month label.")]
        public DateAppearanceDescription Day { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), NotifyParentProperty(true), Description("Indicates appearance settings for the weekend days on calendar (Saturday and Sunday).")]
        public DateAppearanceDescription Weekend { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Indicates appearance settings for the trailing weekend days on calendar (Saturday and Sunday)."), NotifyParentProperty(true)]
        public DateAppearanceDescription TrailingWeekend { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Indicates appearance settings for the labels that display day name in calendar header."), NotifyParentProperty(true)]
        public DateAppearanceDescription DayLabel { get; }

        [NotifyParentProperty(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets marker settings for days specified by MonthCalendarAdv.MonthlyMarkedDates property.")]
        public DateAppearanceDescription MonthlyMarker { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), NotifyParentProperty(true), Description("Gets marker settings for days specified by MonthCalendarAdv.AnnuallyMarkedDates property.")]
        public DateAppearanceDescription AnnualMarker { get; }

        [NotifyParentProperty(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets marker settings for days specified by MonthCalendarAdv.MarkedDates property.")]
        public DateAppearanceDescription DayMarker { get; }

        [NotifyParentProperty(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets marker settings for days specified by MonthCalendarAdv.WeeklyMarkedDays property.")]
        public DateAppearanceDescription WeeklyMarker { get; }
    }
}

