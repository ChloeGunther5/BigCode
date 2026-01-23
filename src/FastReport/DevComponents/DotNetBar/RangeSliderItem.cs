namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    [Browsable(false), Designer("FastReport.DevComponents.DotNetBar.Design.SimpleItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class RangeSliderItem : BaseItem
    {
        private RangeSliderValueChangingEventHandler ValueChanging;
        private EventHandler ValueChanged;
        private int _TicksHeight;
        private int _TicksRangeButtonSpacing;
        private eRangeSliderPart _MouseOverPart;
        private eRangeSliderPart _MouseDownPart;
        private ToolTip _RangeTooltip;
        private int _Minimum;
        private int _Maximum;
        private static readonly RangeValue _DefaultRangeValue;
        private RangeValue _Value;
        private bool _TicksVisible;
        private Rectangle _TicksBounds;
        private Rectangle _TicksBounds2;
        private Rectangle _RangeButtonMinBounds;
        private Rectangle _RangeButtonMaxBounds;
        private int _TicksStep;
        private eOrientation _SliderOrientation;
        private int _Width;
        private int _Height;
        private static readonly Size DefaultRangeButtonSize;
        private Size _RangeButtonSize;
        private eTicksPosition _TicksPosition;
        private int _MinimumAbsoluteRange;
        private string _RangeTooltipFormat;
        private bool _ShowRangeTooltip;
        private Image _MinRangeSliderImage;
        private Image _MaxRangeSliderImage;
        private int _RangeLineHeight;
        private bool _ClientClickRangeChangeEnabled;
        private Color _RangeValueColor;

        [Description("Occurs after Value property has changed.")]
        public event EventHandler ValueChanged;

        [Description("Occurs before Value has changed and allow the cancellation of the change.")]
        public event RangeSliderValueChangingEventHandler ValueChanging;

        static RangeSliderItem();
        public RangeSliderItem();
        public RangeSliderItem(string sItemName);
        public RangeSliderItem(string sItemName, string ItemText);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override void Dispose(bool disposing);
        internal RangeValue GetNormalizedMinMaxValues();
        internal RangeValue GetNormalizedRangeValue();
        private Point GetRangeTooltipLocation();
        private string GetRangeTooltipText();
        internal static double GetXStep(int ticksBoundsWidth, int min, int max, int tickSteps);
        private void HideRangeTooltip();
        public eRangeSliderPart HitTest(Point p);
        internal void InternalCopyToItem(SliderItem copy);
        public override void InternalMouseDown(MouseEventArgs e);
        public override void InternalMouseLeave();
        public override void InternalMouseMove(MouseEventArgs e);
        public override void InternalMouseUp(MouseEventArgs objArg);
        protected virtual void OnMaximumChanged(int oldValue, int newValue);
        protected virtual void OnMaxRangeSliderImageChanged(Image oldValue, Image newValue);
        protected virtual void OnMinimumAbsoluteRangeChanged(int oldValue, int newValue);
        protected virtual void OnMinimumChanged(int oldValue, int newValue);
        protected virtual void OnMinRangeSliderImageChanged(Image oldValue, Image newValue);
        protected virtual void OnRangeButtonSizeChanged(Size oldValue, Size newValue);
        protected virtual void OnRangeLineHeightChanged(int oldValue, int newValue);
        protected virtual void OnRangeTooltipFormatChanged(string oldValue, string newValue);
        protected virtual void OnTicksPositionChanged(eTicksPosition oldValue, eTicksPosition newValue);
        protected virtual void OnTicksStepChanged(int oldValue, int newValue);
        protected virtual void OnTicksVisibleChanged(bool oldValue, bool newValue);
        protected virtual void OnValueChanged(EventArgs e);
        protected virtual void OnValueChanged(RangeValue oldValue, RangeValue newValue);
        protected virtual void OnValueChanging(RangeSliderValueChangingEventArgs e);
        public override void Paint(ItemPaintArgs p);
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRangeButtonSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRangeValueColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetValue();
        public bool SetValue(RangeValue value, eEventSource source);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRangeButtonSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRangeValueColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeValue();
        private void UpdateAndShowRangeTooltip();
        private void UpdateRangeButtonBounds();
        private void UpdateTicksBounds();

        [Browsable(false)]
        public eRangeSliderPart MouseOverPart { get; private set; }

        [Browsable(false)]
        public eRangeSliderPart MouseDownPart { get; private set; }

        protected override bool ShowToolTips { get; }

        [Description("Gets or sets the minimum value of the range of the control."), Category("Behavior"), DefaultValue(0)]
        public int Minimum { get; set; }

        [Category("Behavior"), Description("Gets or sets the maximum value of the range of the control."), DefaultValue(10)]
        public int Maximum { get; set; }

        [Description("Specifies range displayed by the control."), Category("Data")]
        public RangeValue Value { get; set; }

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether tick lines are shown")]
        public bool TicksVisible { get; set; }

        [Browsable(false)]
        public Rectangle TicksBounds { get; }

        [Browsable(false)]
        public Rectangle TicksBounds2 { get; }

        [Browsable(false)]
        public Rectangle RangeButtonMinBounds { get; }

        [Browsable(false)]
        public Rectangle RangeButtonMaxBounds { get; }

        [DefaultValue(1), Category("Appearance"), Description("Indicates tick display period")]
        public int TicksStep { get; set; }

        [DefaultValue(0), Category("Appearance"), Description("Indicates slider orientation.")]
        public eOrientation SliderOrientation { get; set; }

        [Browsable(true), DefaultValue(140), Category("Layout"), Description("Indicates the width of range slider in pixels.")]
        public int Width { get; set; }

        [Description("Indicates the Height of range slider in pixels."), DefaultValue(0x18), Category("Layout"), Browsable(true)]
        public int Height { get; set; }

        [Category("Appearance"), Description("Indicates the size of the range change buttons.")]
        public Size RangeButtonSize { get; set; }

        [Category("Appearance"), DefaultValue(1), Description("Specifies the ticks position inside of Range Slider.")]
        public eTicksPosition TicksPosition { get; set; }

        [Browsable(false)]
        public override string Text { get; set; }

        [Description("Specifies minimum absolute range that user can select. Absolute range is defined as Abs(Value.Max-Value.Min) Applies to user performed selection through mouse only."), Category("Behavior"), DefaultValue(0)]
        public int MinimumAbsoluteRange { get; set; }

        [DefaultValue("{0} - {1}"), Description("Indicate string that is used to format the range value to be displayed while user moves the range buttons. Value set here is used in string.Format(RangeTooltipFormat, Value.Min, Value.Max)."), Localizable(true), Category("Behavior")]
        public string RangeTooltipFormat { get; set; }

        [Category("Behavior"), DefaultValue(true), Description("Specifies whether range tooltip is shown while user is changing the range")]
        public bool ShowRangeTooltip { get; set; }

        [Category("Appearance"), DefaultValue((string) null), Description("Indicates image to be used as minimum range slider button instead of built-in button. Image is scaled to size set by RangeButtonSize.")]
        public Image MinRangeSliderImage { get; set; }

        [DefaultValue((string) null), Category("Appearance"), Description("Indicates image to be used as maximum range slider button instead of built-in button. Image is scaled to size set by RangeButtonSize.")]
        public Image MaxRangeSliderImage { get; set; }

        [DefaultValue(7), Category("Appearance"), Description("Specifies the height of the range line")]
        public int RangeLineHeight { get; set; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether clicking the area outside of the range change buttons moves the range change button to the clicked location if possible thus allowing range change.")]
        public bool ClientClickRangeChangeEnabled { get; set; }

        [Category("Appearance"), Description("Indicates color of range value.")]
        public Color RangeValueColor { get; set; }
    }
}

