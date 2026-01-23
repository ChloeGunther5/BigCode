namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Events;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [DefaultProperty("Value"), DefaultEvent("ValueChanged")]
    public class SwitchButtonItem : BaseItem
    {
        private EventHandler ValueChanging;
        private EventHandler ValueChanged;
        internal static readonly int TextButtonSpacing;
        private bool _EnableMarkup;
        private bool _Value;
        private Point _MouseDownPoint;
        private Rectangle _SwitchBounds;
        private Rectangle _ButtonBounds;
        private Rectangle _OnPartBounds;
        private Rectangle _OffPartBounds;
        private int _SwitchOffset;
        private bool _SwitchPressed;
        private int _SwitchWidth;
        private string _OnText;
        private string _OffText;
        private bool _AsyncValue;
        private eEventSource _AsyncSource;
        private int _AsyncTotalSwitchOffset;
        private BackgroundWorker _AnimationWorker;
        private bool _AnimationEnabled;
        private int _ButtonWidth;
        private int _ButtonHeight;
        private Padding _TextPadding;
        private Padding _Margin;
        private Color _OffBackColor;
        private Color _OnBackColor;
        private Color _OnTextColor;
        private Color _OffTextColor;
        private Color _BorderColor;
        private Color _SwitchBorderColor;
        private Color _SwitchBackColor;
        private bool _TextVisible;
        private Color _TextColor;
        private Font _SwitchFont;
        private bool _IsReadOnly;
        private bool _ShowReadOnlyMarker;
        private static readonly Color DefaultReadOnlyMarkerColor;
        private Color _ReadOnlyMarkerColor;

        public event EventHandler ValueChanged;

        public event EventHandler ValueChanging;

        static SwitchButtonItem();
        public SwitchButtonItem();
        public SwitchButtonItem(string sItemName);
        public SwitchButtonItem(string sItemName, string itemText);
        private void AnimationWorkerDoWork(object sender, DoWorkEventArgs e);
        private void AnimationWorkerRunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e);
        internal void CancelAnimation();
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override void Dispose(bool disposing);
        internal Size GetPreferredSize();
        internal void InternalCopyToItem(SwitchButtonItem copy);
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseMove(MouseEventArgs objArg);
        public override void InternalMouseUp(MouseEventArgs objArg);
        private void MarginPropertyChanged(object sender, PropertyChangedEventArgs e);
        protected virtual void OnValueChanged(EventSourceArgs e);
        protected virtual void OnValueChanging(CancelableEventSourceArgs e);
        public override void Paint(ItemPaintArgs p);
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        private void ResetMargin();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetOffBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetOffTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetOnBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetOnTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetReadOnlyMarkerColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSwitchBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSwitchBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        private void ResetTextPadding();
        public void SetValue(bool newValue, eEventSource source);
        public void SetValueAndAnimate(bool value, eEventSource source);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMargin();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeOffBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeOffTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeOnBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeOnTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeReadOnlyMarkerColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSwitchBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSwitchBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextPadding();

        protected override bool IsMarkupSupported { get; }

        [Description("Indicates whether text-markup support is enabled for items Text property."), DefaultValue(true), Category("Appearance")]
        public bool EnableMarkup { get; set; }

        [Browsable(true), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance"), Description("The text contained in the item."), Localizable(true)]
        public override string Text { get; set; }

        [Category("Appearance"), DefaultValue(false), Description("Indicates switch value."), Bindable(true)]
        public bool Value { get; set; }

        [Browsable(false)]
        public Rectangle SwitchBounds { get; internal set; }

        [Browsable(false)]
        public Rectangle ButtonBounds { get; internal set; }

        [Browsable(false)]
        public Rectangle OnPartBounds { get; internal set; }

        [Browsable(false)]
        public Rectangle OffPartBounds { get; internal set; }

        internal int SwitchOffset { get; set; }

        [Browsable(false)]
        public bool SwitchPressed { get; internal set; }

        [Category("Appearance"), DefaultValue(0x1c), Description("Indicates width in pixels of the switch part of the button.")]
        public int SwitchWidth { get; set; }

        [Description("Indicates text that is displayed on switch when Value property is set to true."), DefaultValue("ON"), Localizable(true), Category("Appearance")]
        public string OnText { get; set; }

        [DefaultValue("OFF"), Category("Appearance"), Description("Indicates text that is displayed on switch when Value property is set to true."), Localizable(true)]
        public string OffText { get; set; }

        protected virtual bool IsAnimationEnabled { get; }

        [DefaultValue(true), Description("Indicates whether state transition animation is enabled."), Category("Appearance")]
        public bool AnimationEnabled { get; set; }

        [DefaultValue(0x42), Description("Indicates width of the switch button. Must be greater than SwitchWidth."), Category("Appearance")]
        public int ButtonWidth { get; set; }

        [Description("Indicates height of the switch button. Must be greater than 5."), DefaultValue(0x16), Category("Appearance")]
        public int ButtonHeight { get; set; }

        [Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Description("Gets or sets text padding.")]
        public Padding TextPadding { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Appearance"), Description("Gets or sets switch margin.")]
        public Padding Margin { get; }

        [Category("Appearance"), Description("Indicates color of OFF state background.")]
        public Color OffBackColor { get; set; }

        [Description("Indicates color of ON state background."), Category("Appearance")]
        public Color OnBackColor { get; set; }

        [Category("Appearance"), Description("Indicates color of ON state text.")]
        public Color OnTextColor { get; set; }

        [Category("Appearance"), Description("Indicates color of OFF state text.")]
        public Color OffTextColor { get; set; }

        [Category("Appearance"), Description("Indicates item border color.")]
        public Color BorderColor { get; set; }

        [Description("Indicates border color of the button switch."), Category("Appearance")]
        public Color SwitchBorderColor { get; set; }

        [Description("Indicates background color of the switch button."), Category("Appearance")]
        public Color SwitchBackColor { get; set; }

        [Description("Indicates whether caption/label set using Text property is visible."), DefaultValue(true), Category("Appearance")]
        public bool TextVisible { get; set; }

        [Category("Appearance"), Description("Indicates text color.")]
        public Color TextColor { get; set; }

        [Category("Appearance"), DefaultValue((string) null), Description("Indicates font that is used to draw ON/OFF text on the switch button.")]
        public Font SwitchFont { get; set; }

        [Description("Indicates whether button is in read-only state meaning that it appears as enabled but user cannot change its state."), DefaultValue(false), Category("Behavior")]
        public bool IsReadOnly { get; set; }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether lock marker is visible on face of the control when IsReadOnly is set to true.")]
        public bool ShowReadOnlyMarker { get; set; }

        [Description("Indicates color of read-only marker."), Category("Appearance")]
        public Color ReadOnlyMarkerColor { get; set; }
    }
}

