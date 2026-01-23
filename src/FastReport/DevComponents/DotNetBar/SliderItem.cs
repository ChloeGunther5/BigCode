namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.SimpleItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Browsable(false)]
    public class SliderItem : BaseItem
    {
        private int m_Maximum;
        private int m_Minimum;
        private int m_Value;
        private int m_Step;
        private bool m_LabelVisible;
        private int m_Width;
        private int m_LabelWidth;
        private eSliderLabelPosition m_LabelPosition;
        private eSliderPart m_MouseOverPart;
        private eSliderPart m_MouseDownPart;
        private int m_ButtonSize;
        private Size m_SlideSize;
        private bool m_TrackMarker;
        private Color m_TextColor;
        private string m_DecreaseTooltip;
        private string m_IncreaseTooltip;
        private string m_ItemTooltip;
        private EventHandler ValueChanged;
        private CancelIntValueEventHandler ValueChanging;
        private EventHandler IncreaseButtonClick;
        private EventHandler DecreaseButtonClick;
        private Timer m_ClickTimer;
        private Rectangle m_LabelBounds;
        private Rectangle m_DecreaseBounds;
        private Rectangle m_IncreaseBounds;
        private Rectangle m_SlideBounds;
        private Rectangle m_TrackBounds;
        private bool _EnableMarkup;
        private eOrientation _SliderOrientation;

        public event EventHandler DecreaseButtonClick;

        public event EventHandler IncreaseButtonClick;

        public event EventHandler ValueChanged;

        public event CancelIntValueEventHandler ValueChanging;

        public SliderItem();
        public SliderItem(string sItemName);
        public SliderItem(string sItemName, string ItemText);
        private void ClickTimerTick(object sender, EventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override void Dispose(bool disposing);
        private void DisposeClickTimer();
        private Font GetFont(ItemPaintArgs pa);
        private int GetValueFromX(int x);
        private int GetValueFromY(int y);
        public eSliderPart HitTest(int x, int y);
        public virtual void Increment(int value);
        public virtual void Increment(int value, eEventSource eventSource);
        internal void InternalCopyToItem(SliderItem copy);
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseLeave();
        public override void InternalMouseMove(MouseEventArgs objArg);
        public override void InternalMouseUp(MouseEventArgs objArg);
        protected virtual void OnDecreaseButtonClick(EventArgs e);
        protected override void OnExternalSizeChange();
        protected virtual void OnIncreaseButtonClick(EventArgs e);
        protected override void OnTooltipChanged();
        protected virtual void OnValueChanged();
        protected virtual void OnValueChanging(CancelIntValueEventArgs e);
        public override void Paint(ItemPaintArgs p);
        public virtual void PerformStep();
        public virtual void PerformStep(eEventSource eventSource);
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor();
        private void SetInternalTooltip(string t);
        private void SetValue(int value, eEventSource source);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor();
        private void UpdateLayout();
        private void UpdateTooltip();

        internal eSliderPart MouseOverPart { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eSliderPart MouseDownPart { get; set; }

        internal Rectangle LabelBounds { get; }

        internal Rectangle DecreaseBounds { get; }

        internal Rectangle IncreaseBounds { get; }

        internal Rectangle SlideBounds { get; }

        internal Rectangle TrackBounds { get; set; }

        [Category("Appearance"), Browsable(true), DevCoBrowsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("The text contained in the item."), Localizable(true), DefaultValue("")]
        public override string Text { get; set; }

        protected override bool IsMarkupSupported { get; }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether text-markup support is enabled for items Text property.")]
        public bool EnableMarkup { get; set; }

        [Browsable(true), DevCoBrowsable(true), Description("Gets or sets the maximum value of the range of the control."), Category("Behavior"), DefaultValue(100)]
        public int Maximum { get; set; }

        [Category("Behavior"), DevCoBrowsable(true), Browsable(true), Description("Gets or sets the minimum value of the range of the control."), DefaultValue(0)]
        public int Minimum { get; set; }

        [DevCoBrowsable(true), Browsable(true), Description("Gets or sets the current position of the slider."), Category("Behavior")]
        public int Value { get; set; }

        [Description("Gets or sets the amount by which a call to the PerformStep method increases the current position of the slider."), DevCoBrowsable(true), Browsable(true), Category("Behavior"), DefaultValue(1)]
        public int Step { get; set; }

        [Browsable(true), DevCoBrowsable(true), DefaultValue(true), Description("Gets or sets whether the label text is displayed."), Category("Behavior")]
        public bool LabelVisible { get; set; }

        [Browsable(true), Description("Indicates the width of the slider part of the item in pixels."), DevCoBrowsable(true), DefaultValue(0x88), Category("Layout")]
        public int Width { get; set; }

        [DevCoBrowsable(true), Description("Indicates width of the label part of the item in pixels."), Browsable(true), DefaultValue(0x26), Category("Layout")]
        public int LabelWidth { get; set; }

        [DefaultValue(0), Browsable(true), Description("Indicates text label position in relationship to the slider"), Category("Layout")]
        public eSliderLabelPosition LabelPosition { get; set; }

        [Description("Gets or sets whether Click event will be auto repeated when mouse button is kept pressed over the item."), Browsable(false), DevCoBrowsable(false), DefaultValue(false), Category("Behavior")]
        public override bool ClickAutoRepeat { get; set; }

        [Browsable(true), Description("Gets or sets the auto-repeat interval for the click event when mouse button is kept pressed over the item."), DevCoBrowsable(true), DefaultValue(200), Category("Behavior")]
        public override int ClickRepeatInterval { get; set; }

        [DefaultValue(true), Browsable(true), Category("Appearance"), Description("Indicates whether vertical line track marker is displayed on the slide line.")]
        public virtual bool TrackMarker { get; set; }

        [Browsable(true), Description("Indicates color of the label text."), Category("Appearance")]
        public Color TextColor { get; set; }

        [Browsable(false), Description("Indicates the Key Tips access key or keys for the item when on Ribbon Control or Ribbon Bar."), Category("Appearance"), DefaultValue("")]
        public override string KeyTips { get; set; }

        [DevCoBrowsable(false), Browsable(false), Category("Design"), Description("Indicates list of shortcut keys for this item."), Editor("FastReport.DevComponents.DotNetBar.Design.ShortcutsDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ShortcutsConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public override ShortcutsCollection Shortcuts { get; set; }

        [Browsable(false), DevCoBrowsable(false), DefaultValue(true), Category("Behavior"), Description("Determines whether sub-items are displayed.")]
        public override bool ShowSubItems { get; set; }

        [Description("Specifies whether item is drawn using Themes when running on OS that supports themes like Windows XP."), Browsable(false), DevCoBrowsable(false), DefaultValue(false), Category("Appearance")]
        public override bool ThemeAware { get; set; }

        [Browsable(false), DevCoBrowsable(false), DefaultValue(false), Category("Appearance"), Description("Indicates whether item will stretch to consume empty space. Items on stretchable, no-wrap Bars only.")]
        public override bool Stretch { get; set; }

        [Browsable(true), Description("Indicates tooltip for the Increase button of the slider."), DefaultValue(""), Localizable(true), Category("Appearance")]
        public string IncreaseTooltip { get; set; }

        [Browsable(true), Category("Appearance"), Description("Indicates tooltip for the Increase button of the slider."), Localizable(true), DefaultValue("")]
        public string DecreaseTooltip { get; set; }

        [Description("Indicates slider orientation."), DefaultValue(0), Category("Appearance")]
        public eOrientation SliderOrientation { get; set; }
    }
}

