namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ToolboxItem(false), DefaultEvent("Click"), Designer("FastReport.DevComponents.DotNetBar.Design.SimpleBaseItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class LabelItem : BaseItem, IBlockExtended, IBlock
    {
        internal const eBorderSide DEFAULT_BORDERSIDE = eBorderSide.All;
        private eBorderType m_BorderType;
        private Color m_BackColor;
        private Color m_ForeColor;
        private Color m_SingleLineColor;
        private bool m_SingleLineColorCustom;
        private StringAlignment m_TextAlignment;
        private StringAlignment m_TextLineAlignment;
        private System.Drawing.Font m_Font;
        private bool m_DividerStyle;
        private int m_PaddingLeft;
        private int m_PaddingRight;
        private int m_PaddingTop;
        private int m_PaddingBottom;
        private int m_Width;
        private int m_Height;
        private bool m_WordWrap;
        private eImagePosition m_ImagePosition;
        private System.Drawing.Image m_Image;
        private System.Drawing.Image m_ImageCachedIdx;
        private System.Drawing.Image m_DisabledImage;
        private System.Drawing.Icon m_DisabledIcon;
        private System.Drawing.Icon m_Icon;
        private int m_ImageIndex;
        private ItemPaintArgs _ItemPaintArgs;
        private eBorderSide m_BorderSide;
        private bool m_ShowPrefix;
        internal bool SuspendPaint;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private int _ImageTextSpacing;
        private bool _EnableMarkup;
        private eColorSchemePart _ForeColorColorSchemePart;
        private eOrientation _TextOrientation;
        private bool _VerticalTextTopUp;
        private string _Symbol;
        private float _SymbolSize;
        private Color _SymbolColor;
        private bool _ContainerNewLineAfter;

        [Description("Occurs when text markup link is clicked. Markup links can be created using a tag.")]
        public event MarkupLinkClickEventHandler MarkupLinkClick;

        public LabelItem();
        public LabelItem(string sName);
        public LabelItem(string sName, string ItemText);
        private void ArrangeMarkup(int specifiedWidth);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        private void CreateDisabledImage();
        private Graphics CreateGraphics();
        public override void Deserialize(ItemSerializationContext context);
        protected override void Dispose(bool disposing);
        protected virtual System.Drawing.Font GetFont();
        private CompositeImage GetImage();
        private CompositeImage GetImage(ImageState state);
        private System.Drawing.Image GetImageFromImageList(int ImageIndex);
        private Size GetMarkupAvailableSize(Graphics g, int specifiedWidth);
        private Color GetSingleLineColor();
        private eTextFormat GetStringFormat();
        private Size GetSymbolSize(Graphics g);
        private Color GetTextColor(ItemPaintArgs pa);
        internal static Color GetTextColor(ItemPaintArgs pa, eDotNetBarStyle effectiveStyle, bool isEnabled, Color defaultColor);
        internal void InternalCopyToItem(LabelItem copy);
        protected override void OnCommandChanged();
        protected override void OnExternalSizeChange();
        private void OnImageChanged();
        protected virtual void OnImageTextSpacingChanged(int oldValue, int newValue);
        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e);
        protected virtual void OnSymbolChanged(string oldValue, string newValue);
        protected virtual void OnSymbolSizeChanged(float oldValue, float newValue);
        public override void Paint(ItemPaintArgs pa);
        public override void RecalcSize();
        private void RecalcSizeMarkup();
        internal void RecalcSizeMarkup(int proposedWidth);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSingleLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSymbolColor();
        protected internal override void Serialize(ItemSerializationContext context);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeForeColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSingleLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSymbolColor();
        protected override void TextMarkupLinkClick(object sender, EventArgs e);

        [DefaultValue(2), Description("Specifies spacing between label image and text."), Category("Appearance")]
        public int ImageTextSpacing { get; set; }

        protected override bool IsMarkupSupported { get; }

        [Description("Indicates whether text-markup support is enabled for items Text property."), DefaultValue(true), Category("Appearance")]
        public bool EnableMarkup { get; set; }

        [Category("Appearance"), Browsable(true), DefaultValue(0), Description("Indicates the type of the border drawn around the label.")]
        public eBorderType BorderType { get; set; }

        [DefaultValue(15), Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Specifies border sides that are displayed.")]
        public eBorderSide BorderSide { get; set; }

        [Browsable(true), Description("Determines the background color of the label."), DevCoBrowsable(true), Category("Appearance")]
        public Color BackColor { get; set; }

        internal eColorSchemePart ForeColorColorSchemePart { get; set; }

        [Description("Indicates text color."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public Color ForeColor { get; set; }

        [Description("Indicates border line color when border is single line."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public Color SingleLineColor { get; set; }

        [Browsable(true), DefaultValue(0), DevCoBrowsable(true), Category("Layout"), Description("Indicates text alignment.")]
        public StringAlignment TextAlignment { get; set; }

        [Category("Layout"), DefaultValue(1), DevCoBrowsable(true), Browsable(true), Description("Indicates text line alignment.")]
        public StringAlignment TextLineAlignment { get; set; }

        [DevCoBrowsable(true), DefaultValue((string) null), Browsable(true), Category("Appearance"), Description("Indicates label font.")]
        public System.Drawing.Font Font { get; set; }

        [Browsable(true), DefaultValue(0), DevCoBrowsable(true), Category("Layout"), Description("Indicates left padding in pixels.")]
        public int PaddingLeft { get; set; }

        [Description("Indicates right padding in pixels."), Browsable(true), DefaultValue(0), DevCoBrowsable(true), Category("Layout")]
        public int PaddingRight { get; set; }

        [DevCoBrowsable(true), DefaultValue(0), Browsable(true), Category("Layout"), Description("Indicates top padding in pixels.")]
        public int PaddingTop { get; set; }

        [Browsable(true), DefaultValue(0), DevCoBrowsable(true), Category("Layout"), Description("Indicates bottom padding in pixels.")]
        public int PaddingBottom { get; set; }

        [DevCoBrowsable(true), Browsable(true), DefaultValue(0), Category("Layout"), Description("Indicates the width of the label in pixels.")]
        public int Width { get; set; }

        [Description("Indicates height of the label in pixels."), Browsable(true), DevCoBrowsable(true), DefaultValue(0), Category("Layout")]
        public int Height { get; set; }

        [DefaultValue(false), Browsable(true), Description("Indicates whether label has divider style."), DevCoBrowsable(true), Category("Appearance")]
        public bool DividerStyle { get; set; }

        [Browsable(true), Description("Gets or sets a value that determines whether text is displayed in multiple lines or one long line."), DevCoBrowsable(true), Category("Style"), DefaultValue(false)]
        public bool WordWrap { get; set; }

        internal bool ShowPrefix { get; set; }

        [DevCoBrowsable(true), Browsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance"), Description("The text contained in the item.")]
        public override string Text { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Specifies the label icon."), DefaultValue((string) null)]
        public System.Drawing.Icon Icon { get; set; }

        [Category("Appearance"), DevCoBrowsable(true), Browsable(true), Description("The image that will be displayed on the face of the item."), DefaultValue((string) null)]
        public System.Drawing.Image Image { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public System.Windows.Forms.ImageList ImageList { get; }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("The image list image index of the image that will be displayed on the face of the item."), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter)), DefaultValue(-1)]
        public int ImageIndex { get; set; }

        [DefaultValue(0), DevCoBrowsable(true), Category("Appearance"), Description("The alignment of the image in relation to text displayed by this item."), Browsable(true)]
        public eImagePosition ImagePosition { get; set; }

        private Size IconSize { get; }

        [Description("Indicates text-orientation"), Category("Appearance"), DefaultValue(0)]
        public eOrientation TextOrientation { get; set; }

        [Description("Indicates how vertical text is rotated when TextOrientation = Vertical."), Category("Appearance"), DefaultValue(true)]
        public bool VerticalTextTopUp { get; set; }

        [DefaultValue(""), Category("Appearance"), Description("Indicates the symbol displayed on face of the tile instead of the image. Setting the symbol overrides the image setting."), Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string Symbol { get; set; }

        [Category("Appearance"), DefaultValue((float) 0f), Description("Indicates the size of the symbol in points.")]
        public float SymbolSize { get; set; }

        [Description("Indicates color of the symbol."), Category("Columns")]
        public Color SymbolColor { get; set; }

        [DefaultValue(false), Category("Layout"), Description("Indicates whether label hosted in multi-line ItemContainer triggers new line switch after label is processed.")]
        public bool ContainerNewLineAfter { get; set; }

        bool IBlockExtended.IsBlockElement { get; }

        bool IBlockExtended.IsNewLineAfterElement { get; }

        bool IBlockExtended.CanStartNewLine { get; }

        bool IBlockExtended.IsBlockContainer { get; }
    }
}

