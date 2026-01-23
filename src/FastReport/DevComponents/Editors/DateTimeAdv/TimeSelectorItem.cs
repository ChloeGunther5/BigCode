namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public class TimeSelectorItem : BaseItem
    {
        internal const string DefaultTimeFormat24H = "HH:mm";
        internal const string DefaultTimeFormat12H = "hh:mm tt";
        private Command _HourCommand;
        private Command _MinuteCommand;
        private Command _MinuteChangeCommand;
        private Command _ClearCommand;
        private Command _AmPmCommand;
        private Command _OkCommand;
        private Font _DualButtonFont;
        private ItemContainer _InnerContainer;
        private LabelItem _AmPmLabel;
        private LabelItem _HourLabel;
        private LabelItem _MinuteLabel;
        private EventHandler SelectedTimeChanged;
        private EventHandler OkClick;
        private LabelItem _CurrentTimeLabel;
        private ButtonItem _ButtonAm;
        private ButtonItem _ButtonPm;
        private static readonly Size DefaultHourMinuteButtonSize;
        private TimeSpan _SelectedTime;
        private string _TimeFormat24H;
        private string _TimeFormat12H;
        private DateTime _SelectedDateTime;
        private string _OkText;
        private string _ClearText;
        private eTimeSelectorFormat _TimeFormat;
        private bool _OkButtonVisible;
        private bool _ClearButtonVisible;
        private eTimeSelectorType _SelectorType;
        private string _HourText;
        private string _MinuteText;
        private Size _HourMinuteButtonSize;

        [Description("Occurs when OK button is clicked.")]
        public event EventHandler OkClick;

        [Description("Occurs after SelectedTime changes.")]
        public event EventHandler SelectedTimeChanged;

        static TimeSelectorItem();
        public TimeSelectorItem();
        private void AmPmCommandExecuted(object sender, EventArgs e);
        private void ClearCommandExecuted(object sender, EventArgs e);
        public override BaseItem Copy();
        private void CreateDualButtonFont();
        private BaseItem CreateHourItem(int hour, eTimeSelectorType style);
        private BaseItem CreateMinuteItem(int minute, eTimeSelectorType style);
        protected override void Dispose(bool disposing);
        private string GetClearText();
        private eTimeSelectorFormat GetEffectiveTimeFormat();
        private string GetHourText();
        private string GetMinuteText();
        private string GetOkText();
        private void HourCommandExecuted(object sender, EventArgs e);
        private void MinuteChangeCommandExecuted(object sender, EventArgs e);
        private void MinuteCommandExecuted(object sender, EventArgs e);
        private void OkCommandExecuted(object sender, EventArgs e);
        protected virtual void OnClearButtonVisibleChanged(bool oldValue, bool newValue);
        protected virtual void OnClearTextChanged(string oldValue, string newValue);
        protected virtual void OnHourTextChanged(string oldValue, string newValue);
        protected virtual void OnMinuteTextChanged(string oldValue, string newValue);
        protected virtual void OnOkButtonVisibleChanged(bool oldValue, bool newValue);
        protected virtual void OnOkClick(EventArgs e);
        protected virtual void OnOkTextChanged(string oldValue, string newValue);
        protected virtual void OnSelectedDateTimeChanged(DateTime oldValue, DateTime newValue);
        protected virtual void OnSelectedTimeChanged(EventArgs e);
        protected virtual void OnSelectedTimeChanged(TimeSpan oldValue, TimeSpan newValue);
        protected virtual void OnSelectorTypeChanged(eTimeSelectorType oldValue, eTimeSelectorType newValue);
        protected virtual void OnTimeFormat12HChanged(string oldValue, string newValue);
        protected virtual void OnTimeFormat24HChanged(string oldValue, string newValue);
        protected virtual void OnTimeFormatChanged(eTimeSelectorFormat oldValue, eTimeSelectorFormat newValue);
        public override void Paint(ItemPaintArgs p);
        public override void RecalcSize();
        private void RecreateItems();
        private void RecreateItemsMonthCalendarStyle();
        private void RecreateItemsTouchStyle();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectedTime();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSelectedTime();
        private void UpdateSelectedTimeText();

        private bool IsZuluTime { get; }

        [Category("Data"), Description("Indicates selected time.")]
        public TimeSpan SelectedTime { get; set; }

        [Localizable(true), DefaultValue("HH:mm"), Category("Data"), Description("Indicates format for the 24 Hour Time Display.")]
        public string TimeFormat24H { get; set; }

        [Category("Data"), DefaultValue("hh:mm tt"), Description("Indicates format for the 12 Hour Time Display."), Localizable(true)]
        public string TimeFormat12H { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime SelectedDateTime { get; set; }

        [Localizable(true), DefaultValue("OK"), Category("Appearance"), Description("Indicates text displayed on OK button.")]
        public string OkText { get; set; }

        [Category("Appearance"), DefaultValue("Clear"), Description("Indicates text displayed on Clear button only when MonthCalendarStyle is used."), Localizable(true)]
        public string ClearText { get; set; }

        [DefaultValue(0), Category("Appearance"), Description("Indicates time format used to present time by the selector."), Localizable(true)]
        public eTimeSelectorFormat TimeFormat { get; set; }

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether Ok button is visible.")]
        public bool OkButtonVisible { get; set; }

        [Description("Indicates whether Ok button is visible."), DefaultValue(true), Category("Appearance")]
        public bool ClearButtonVisible { get; set; }

        [Category("Appearance"), DefaultValue(1), Description("Indicates the type of the selector used to select time.")]
        public eTimeSelectorType SelectorType { get; set; }

        [Localizable(true), DefaultValue("Hour"), Category("Appearance"), Description("Indicates text displayed on Hour label.")]
        public string HourText { get; set; }

        [Description("Indicates text displayed on Minute label."), Category("Appearance"), DefaultValue("Minute"), Localizable(true)]
        public string MinuteText { get; set; }

        internal Size HourMinuteButtonSize { get; set; }
    }
}

