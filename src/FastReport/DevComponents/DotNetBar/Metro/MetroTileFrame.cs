namespace FastReport.DevComponents.DotNetBar.Metro
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;

    [DesignTimeVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.MetroTileFrameDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class MetroTileFrame : Component, ICloneable, INotifyPropertyChanged
    {
        private string _TitleText;
        private BodyElement _TitleTextMarkup;
        private EventHandler TitleTextMarkupLinkClick;
        private Font _TitleTextFont;
        private Rectangle _TitleTextBounds;
        private Color _TitleTextColor;
        private ContentAlignment _TitleTextAlignment;
        private ElementStyle _TileStyle;
        private string _Symbol;
        private float _SymbolSize;
        private Color _SymbolColor;
        private System.Drawing.Image _Image;
        private static readonly Point DefaultImageIndent;
        private Point _ImageIndent;
        private string _Text;
        private eMetroTileColor _TileColor;
        private ElementStyle _EffectiveStyle;
        private int _FrameDisplayDuration;
        private BodyElement _TextMarkup;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private bool _TextMarkupEnabled;
        private ContentAlignment _ImageTextAlignment;
        private PropertyChangedEventHandler PropertyChanged;

        [Description("Occurs when text markup link is clicked. Markup links can be created using a tag.")]
        public event MarkupLinkClickEventHandler MarkupLinkClick;

        [Description("Occurs when property on BindingDef object has changed.Occurs when property on BindingDef object has changed.")]
        public event PropertyChangedEventHandler PropertyChanged;

        public event EventHandler TitleTextMarkupLinkClick;

        static MetroTileFrame();
        public MetroTileFrame();
        public object Clone();
        protected override void Dispose(bool disposing);
        private ElementStyle GetPredefinedTileStyle(eMetroTileColor tileColor);
        private void MarkupTextChanged();
        internal static Size MeasureText(MetroTileFrame item, Graphics g, int containerWidth, Font font, eTextFormat stringFormat, bool rightToLeft);
        protected virtual void OnFrameDisplayDurationChanged(int oldValue, int newValue);
        protected virtual void OnImageChanged(System.Drawing.Image oldValue, System.Drawing.Image newValue);
        protected virtual void OnImageIndentChanged(Point oldValue, Point newValue);
        protected virtual void OnImageTextAlignmentChanged(ContentAlignment oldValue, ContentAlignment newValue);
        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e);
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e);
        protected virtual void OnSymbolChanged(string oldValue, string newValue);
        protected virtual void OnSymbolSizeChanged(float oldValue, float newValue);
        protected virtual void OnTextChanged(string oldValue, string newValue);
        protected virtual void OnTextMarkupEnabledChanged(bool oldValue, bool newValue);
        protected virtual void OnTileColorChanged(eMetroTileColor oldValue, eMetroTileColor newValue);
        protected virtual void OnTitleTextAlignmentChanged(ContentAlignment oldValue, ContentAlignment newValue);
        protected virtual void OnTitleTextChanged(string oldValue, string newValue);
        protected virtual void OnTitleTextColorChanged(Color oldValue, Color newValue);
        protected virtual void OnTitleTextFontChanged(Font oldValue, Font newValue);
        protected virtual void OnTitleTextMarkupLinkClick(EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetImageIndent();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSymbolColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTitleTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImageIndent();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSymbolColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTitleTextColor();
        protected virtual void TextMarkupLinkClick(object sender, EventArgs e);
        private void TileStyleChanged(object sender, EventArgs e);
        private void TitleTextMarkupLinkClicked(object sender, EventArgs e);
        private void TitleTextMarkupUpdate();
        private void UpdateEffectiveStyle();

        [Description("Indicates tile title text displayed by default in lower left corner"), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance"), DefaultValue("")]
        public string TitleText { get; set; }

        internal BodyElement TitleTextMarkupBody { get; }

        [DefaultValue((string) null), Category("Appearance"), Description("Gets or sets the title text font.")]
        public Font TitleTextFont { get; set; }

        internal Rectangle TitleTextBounds { get; set; }

        [Category("Columns"), Description("Indicates color of title text.")]
        public Color TitleTextColor { get; set; }

        [DefaultValue(0x100), Description("Indicates title text alignment."), Category("Appearance")]
        public ContentAlignment TitleTextAlignment { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ElementStyle EffectiveStyle { get; }

        [DevCoBrowsable(true), Category("Style"), Description("Gets or sets Tile style of the item."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true)]
        public ElementStyle TileStyle { get; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the symbol displayed on face of the tile instead of the image. Setting the symbol overrides the image setting."), DefaultValue(""), Category("Appearance")]
        public string Symbol { get; set; }

        [Category("Appearance"), DefaultValue((float) 0f), Description("Indicates the size of the symbol in points.")]
        public float SymbolSize { get; set; }

        [Description("Indicates color of the symbol."), Category("Columns")]
        public Color SymbolColor { get; set; }

        [DefaultValue((string) null), Description("Indicates image displayed on the tile."), Category("Appearance")]
        public System.Drawing.Image Image { get; set; }

        [Category("Appearance"), Description("Indicates  top-left location of the image.")]
        public Point ImageIndent { get; set; }

        [Localizable(true), Category("Appearance"), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("The text contained in the item."), Browsable(true)]
        public string Text { get; set; }

        [Category("Appearance"), Description("Indicates predefined tile color.")]
        public eMetroTileColor TileColor { get; set; }

        [Description("Indicates frame display duration in milliseconds during metro-tile frame animation. When not set then each frame will stay visible for duration set on MetroTileItem.AutoRotateFramesInterval."), DefaultValue(0), Category("Behavior")]
        public int FrameDisplayDuration { get; set; }

        internal BodyElement TextMarkupBody { get; }

        [Category("Appearance"), Description("Indicates whether text-markup can be used in Text property."), DefaultValue(true)]
        public bool TextMarkupEnabled { get; set; }

        [DefaultValue(1), Category("Appearance"), Description("Indicates the image alignment in relation to text.")]
        public ContentAlignment ImageTextAlignment { get; set; }
    }
}

