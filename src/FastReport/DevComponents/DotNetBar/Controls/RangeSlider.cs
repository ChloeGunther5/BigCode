namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;

    [ToolboxBitmap(typeof(RangeSlider), "Controls.RangeSlider.ico"), DefaultEvent("ValueChanged"), ComVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.RangeSliderDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true)]
    public class RangeSlider : BaseItemControl
    {
        private RangeSliderItem _Slider;
        private RangeSliderValueChangingEventHandler ValueChanging;
        private EventHandler ValueChanged;
        private Rectangle _TicksBounds2;

        [Description("Occurs after Value property has changed.")]
        public event EventHandler ValueChanged;

        [Description("Occurs before Value has changed and allow the cancellation of the change.")]
        public event RangeSliderValueChangingEventHandler ValueChanging;

        public RangeSlider();
        protected override void OnHandleCreated(EventArgs e);
        protected virtual void OnValueChanged(EventArgs e);
        protected virtual void OnValueChanging(RangeSliderValueChangingEventArgs e);
        public override void RecalcLayout();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRangeButtonSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRangeValueColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRangeButtonSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRangeValueColor();
        private void Slider_ValueChanged(object sender, EventArgs e);
        private void Slider_ValueChanging(object sender, RangeSliderValueChangingEventArgs e);

        internal RangeSliderItem SliderItem { get; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether clicking the area outside of the range change buttons moves the range change button to the clicked location if possible thus allowing range change.")]
        public bool ClientClickRangeChangeEnabled { get; set; }

        [Category("Behavior"), Description("Gets or sets the maximum value of the range of the control."), DefaultValue(10)]
        public int Maximum { get; set; }

        [Description("Gets or sets the minimum value of the range of the control."), Category("Behavior"), DefaultValue(0)]
        public int Minimum { get; set; }

        [DefaultValue((string) null), Description("Indicates image to be used as maximum range slider button instead of built-in button. Image is scaled to size set by RangeButtonSize."), Category("Appearance")]
        public Image MaxRangeSliderImage { get; set; }

        [Description("Indicates image to be used as minimum range slider button instead of built-in button. Image is scaled to size set by RangeButtonSize."), DefaultValue((string) null), Category("Appearance")]
        public Image MinRangeSliderImage { get; set; }

        [DefaultValue(0), Description("Specifies minimum absolute range that user can select. Absolute range is defined as Abs(Value.Max-Value.Min) Applies to user performed selection through mouse only."), Category("Behavior")]
        public int MinimumAbsoluteRange { get; set; }

        [Browsable(false)]
        public eRangeSliderPart MouseDownPart { get; }

        [Browsable(false)]
        public eRangeSliderPart MouseOverPart { get; }

        [Browsable(false)]
        public Rectangle RangeButtonMaxBounds { get; }

        [Browsable(false)]
        public Rectangle RangeButtonMinBounds { get; }

        [Category("Appearance"), Description("Indicates the size of the range change buttons.")]
        public Size RangeButtonSize { get; set; }

        [DefaultValue(7), Description("Specifies the height of the range line"), Category("Appearance")]
        public int RangeLineHeight { get; set; }

        [DefaultValue("{0} - {1}"), Category("Behavior"), Description("Indicate string that is used to format the range value to be displayed while user moves the range buttons. Value set here is used in string.Format(RangeTooltipFormat, Value.Min, Value.Max)."), Localizable(true)]
        public string RangeTooltipFormat { get; set; }

        [Category("Appearance"), Description("Indicates color of range value.")]
        public Color RangeValueColor { get; set; }

        [Description("Specifies whether range tooltip is shown while user is changing the range"), DefaultValue(true), Category("Behavior")]
        public bool ShowRangeTooltip { get; set; }

        [DefaultValue(0), Category("Appearance"), Description("Indicates slider orientation.")]
        public eOrientation SliderOrientation { get; set; }

        [Browsable(false)]
        public override string Text { get; set; }

        [Browsable(false)]
        public Rectangle TicksBounds { get; }

        [Browsable(false)]
        public Rectangle TicksBounds2 { get; }

        [Description("Specifies the ticks position inside of Range Slider."), DefaultValue(1), Category("Appearance")]
        public eTicksPosition TicksPosition { get; set; }

        [DefaultValue(1), Description("Indicates tick display period"), Category("Appearance")]
        public int TicksStep { get; set; }

        [Description("Indicates whether tick lines are shown"), DefaultValue(true), Category("Appearance")]
        public bool TicksVisible { get; set; }

        [Category("Data"), Description("Specifies range displayed by the control.")]
        public RangeValue Value { get; set; }
    }
}

