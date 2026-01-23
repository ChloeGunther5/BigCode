namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.TimeSelectorDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(DotNetBarManager), "TimeSelector.ico"), DefaultEvent("SelectedTimeChanged"), DefaultProperty("SelectedTime")]
    public class TimeSelector : ItemControl
    {
        private TimeSelectorItem _TimeSelector;
        private EventHandler SelectedTimeChanged;
        private EventHandler OkClick;
        private Size _PreferredSize;

        [Description("Occurs when OK button is clicked.")]
        public event EventHandler OkClick;

        [Description("Occurs after SelectedTime changes.")]
        public event EventHandler SelectedTimeChanged;

        public TimeSelector();
        private void AdjustSize();
        internal bool GetDesignModeInternal();
        public override Size GetPreferredSize(Size proposedSize);
        public void InvalidateAutoSize();
        protected override void OnFontChanged(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected virtual void OnOkClick(EventArgs e);
        protected virtual void OnSelectedTimeChanged(EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectedTime();
        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSelectedTime();
        private void TimeSelector_OkClick(object sender, EventArgs e);
        private void TimeSelector_SelectedTimeChanged(object sender, EventArgs e);

        [Description("Indicates text displayed on OK button."), Category("Appearance"), DefaultValue("OK"), Localizable(true)]
        public string OkText { get; set; }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether Ok button is visible.")]
        public bool OkButtonVisible { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DateTime SelectedDateTime { get; set; }

        [Category("Data"), Description("Indicates selected time.")]
        public TimeSpan SelectedTime { get; set; }

        [DefaultValue(0), Category("Appearance"), Description("Indicates time format used to present time by the selector."), Localizable(true)]
        public eTimeSelectorFormat TimeFormat { get; set; }

        [DefaultValue("hh:mm tt"), Category("Data"), Description("Indicates format for the 12 Hour Time Display."), Localizable(true)]
        public string TimeFormat12H { get; set; }

        [DefaultValue("HH:mm"), Category("Data"), Description("Indicates format for the 24 Hour Time Display."), Localizable(true)]
        public string TimeFormat24H { get; set; }

        [Browsable(false)]
        public override string Text { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Browsable(true), DefaultValue(false), EditorBrowsable(EditorBrowsableState.Always)]
        public override bool AutoSize { get; set; }

        [Browsable(false)]
        public override bool ThemeAware { get; set; }

        [DefaultValue(1), Category("Appearance"), Description("Indicates the type of the selector used to select time.")]
        public eTimeSelectorType SelectorType { get; set; }

        [DefaultValue("Clear"), Category("Appearance"), Description("Indicates text displayed on Clear button only when MonthCalendarStyle is used."), Localizable(true)]
        public string ClearText { get; set; }

        [DefaultValue("Hour"), Category("Appearance"), Description("Indicates text displayed on Hour label."), Localizable(true)]
        public string HourText { get; set; }

        [DefaultValue("Minute"), Category("Appearance"), Description("Indicates text displayed on Minute label."), Localizable(true)]
        public string MinuteText { get; set; }
    }
}

