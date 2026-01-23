namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [DesignTimeVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.RatingItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultEvent("RatingChanged"), ToolboxItem(false)]
    public class RatingItem : PopupItem
    {
        private EventHandler RatingChanged;
        private EventHandler RatingValueChanged;
        private RatingChangeEventHandler RatingChanging;
        private EventHandler AverageRatingChanged;
        private EventHandler AverageRatingValueChanged;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private ParseIntegerValueEventHandler ParseRatingValue;
        private ParseDoubleValueEventHandler ParseAverageRatingValue;
        private double _AverageRating;
        private int _Rating;
        private bool _IsEditable;
        private bool _Initialized;
        private RatingItem.RatingInfo[] _RatingInfo;
        private Size _DefaultImageSize;
        private Image _DefaultImage;
        private int _MouseOverRatingIndex;
        private int _MenuIndent;
        private Size _TextSize;
        private bool _RenderMenuSide;
        private Size _CalcSize;
        private ElementStyle _BackgroundStyle;
        private RatingImages _CustomImages;
        private bool _TextVisible;
        private Color _TextColor;
        private int _TextSpacing;
        private eOrientation _RatingOrientation;
        private int _NumberOfStars;
        private bool _EnableMarkup;

        [Description("Occurs when AverageRating property has changed.")]
        public event EventHandler AverageRatingChanged;

        [Description("Occurs when AverageRatingValue property has changed.")]
        public event EventHandler AverageRatingValueChanged;

        public event MarkupLinkClickEventHandler MarkupLinkClick;

        public event ParseDoubleValueEventHandler ParseAverageRatingValue;

        public event ParseIntegerValueEventHandler ParseRatingValue;

        [Description("Occurs when Rating property has changed.")]
        public event EventHandler RatingChanged;

        [Description("Occurs when Rating property has changed.")]
        public event RatingChangeEventHandler RatingChanging;

        [Description("Occurs when Rating property has changed.")]
        public event EventHandler RatingValueChanged;

        public RatingItem();
        private bool AcceptCustomAverageRatingValue(object value);
        private bool AcceptCustomRatingValue(object value);
        private void BackgroundStyleChanged(object sender, EventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override void Dispose(bool disposing);
        private void EnsureDefaultImage();
        private RatingItem.RatingImage GetAverageRatedImage();
        private Rectangle GetClientRectangle();
        private Rectangle GetClientRectangle(Rectangle bounds);
        private Size GetMaxImageSize();
        private RatingItem.RatingImage GetRatedImage();
        private RatingItem.RatingImage GetRatedMouseOverImage();
        private Color GetTextColor(ItemPaintArgs pa);
        private RatingItem.RatingImage GetUnratedImage();
        private RatingItem.RatingImage GetUnratedMouseOverImage();
        public override void InternalClick(MouseButtons buttons, Point position);
        public override void InternalMouseLeave();
        public override void InternalMouseMove(MouseEventArgs e);
        protected virtual bool IsNull(object value);
        protected virtual void OnAverageRatingChanged(EventArgs eventArgs);
        protected override void OnLeftLocationChanged(int oldValue);
        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e);
        protected virtual void OnParseAverageRatingValue(ParseDoubleValueEventArgs e);
        protected virtual void OnParseRatingValue(ParseIntegerValueEventArgs e);
        protected virtual void OnRatingChanged(EventArgs eventArgs);
        protected virtual void OnRatingChanging(RatingChangeEventArgs e);
        protected override void OnTopLocationChanged(int oldValue);
        public override void Paint(ItemPaintArgs p);
        protected virtual void PaintBackground(ItemPaintArgs p);
        private void PaintMenuItemSide(ItemPaintArgs pa, ref Rectangle r);
        private void PaintText(ItemPaintArgs p, Rectangle bounds);
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor();
        internal void SetBackgroundStyle(ElementStyle elementStyle);
        private void SetMouseOverIndex(int mouseOverIndex);
        public void SetRating(int newRating, eEventSource source);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor();
        protected override void TextMarkupLinkClick(object sender, EventArgs e);
        private void UpdateRatingBounds();

        [Description("Indicates average rating shown by control."), DefaultValue((double) 0.0), Category("Data")]
        public double AverageRating { get; set; }

        [Bindable(true), TypeConverter(typeof(StringConverter)), Browsable(false), RefreshProperties(RefreshProperties.All), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public object AverageRatingValue { get; set; }

        [Category("Data"), DefaultValue(0), Description("Indicates rating value represented by the control.")]
        public int Rating { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), Bindable(true), RefreshProperties(RefreshProperties.All)]
        public object RatingValue { get; set; }

        [Description("Indicates whether rating can be edited."), DefaultValue(true), Category("Behavior")]
        public bool IsEditable { get; set; }

        internal Size CalcSize { get; }

        public override Rectangle Bounds { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets or sets control background style."), Browsable(true), DevCoBrowsable(true), Category("Style")]
        public ElementStyle BackgroundStyle { get; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Images"), Description("Gets the reference to custom rating images.")]
        public RatingImages CustomImages { get; }

        [Description("Indicates whether text assigned to the check box is visible."), Browsable(true), DefaultValue(true), Category("Appearance")]
        public bool TextVisible { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates text color.")]
        public Color TextColor { get; set; }

        [DefaultValue(0), Category("Appearance"), Description("Gets or sets the spacing between optional text and the rating.")]
        public int TextSpacing { get; set; }

        [Category("Appearance"), DefaultValue(0), Description("Gets or sets the orientation of rating control.")]
        public eOrientation RatingOrientation { get; set; }

        [Category("Appearance"), DefaultValue(5), Description("Indicates number of stars used for the rating.")]
        public int NumberOfStars { get; set; }

        protected override bool IsMarkupSupported { get; }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether text-markup support is enabled for items Text property.")]
        public bool EnableMarkup { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override SubItemsCollection SubItems { get; }

        [Browsable(false)]
        public override bool ClickAutoRepeat { get; set; }

        [Browsable(false)]
        public override int ClickRepeatInterval { get; set; }

        [Browsable(false)]
        public override ePersonalizedMenus PersonalizedMenus { get; set; }

        [Browsable(false)]
        public override ePopupAnimation PopupAnimation { get; set; }

        [Browsable(false)]
        public override Font PopupFont { get; set; }

        [Browsable(false)]
        public override ePopupSide PopupSide { get; set; }

        [Browsable(false)]
        public override ePopupType PopupType { get; set; }

        [Browsable(false)]
        public override int PopupWidth { get; set; }

        [Browsable(false)]
        public override ShortcutsCollection Shortcuts { get; set; }

        [Browsable(false)]
        public override bool ShowSubItems { get; set; }

        [Browsable(false)]
        public override bool Stretch { get; set; }

        [Browsable(false)]
        public override bool ThemeAware { get; set; }

        [DefaultValue(false)]
        public override bool AutoCollapseOnClick { get; set; }

        [StructLayout(LayoutKind.Sequential)]
        private struct RatingImage
        {
            public System.Drawing.Image Image;
            public Rectangle SourceBounds;
            public RatingImage(System.Drawing.Image image, Rectangle sourceBounds);
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RatingInfo
        {
            public Rectangle Bounds;
            public bool IsMouseOver;
        }
    }
}

