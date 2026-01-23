namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.SuperTabItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class SuperTabItem : BaseItem
    {
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private EventHandler<EventArgs> TabColorChanged;
        private System.Drawing.Icon _Icon;
        private System.Drawing.Image _Image;
        private int _ImageIndex;
        private Rectangle _ImageBounds;
        private eTabItemColor _PredefinedColor;
        private SuperTabItemColorTable _TabColor;
        private bool _EnableMarkup;
        private eItemAlignment? _TextAlignment;
        private Rectangle _TextBounds;
        private Font _TabFont;
        private Font _SelectedTabFont;
        private bool _CloseButtonVisible;
        private bool _CloseButtonMouseOver;
        private bool _CloseButtonPressed;
        private Rectangle _CloseButtonBounds;
        private SuperTabStripItem _TabStripItem;
        private Control _AttachedControl;
        private SuperTabItemBaseDisplay _TabItemDisplay;
        private Font _DefaultSelectedTabFont;
        private bool _EnableImageAnimation;
        private bool _CanAnimateImage;
        private FastReport.DevComponents.DotNetBar.ImageAlignment _ImageAlignment;
        private Padding _ImagePadding;
        private Size _FixedTabSize;
        private Color _SymbolColor;
        private string _Symbol;
        private float _SymbolSize;

        [Description("Occurs when text markup link is clicked.")]
        public event MarkupLinkClickEventHandler MarkupLinkClick;

        [Description("Occurs when the tab colors have changed.")]
        public event EventHandler<EventArgs> TabColorChanged;

        public SuperTabItem();
        private Rectangle CalcHorizontalImageBounds(CompositeImage image, Rectangle r);
        private Rectangle CalcVerticalImageBounds(CompositeImage image, Rectangle r);
        public void Close();
        private void ColorTableColorTableChanged(object sender, EventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override void Dispose(bool disposing);
        private Rectangle GetCloseButtonBounds();
        private System.Drawing.Image GetImage();
        private Rectangle GetImageBounds();
        internal SuperTabPanelItemColorTable GetPanelColorTable();
        internal Size GetSymbolSize();
        public eSuperTabArea GetTabAreaFromPoint(Point pt);
        internal SuperTabItemStateColorTable GetTabColorTable();
        internal SuperTabItemStateColorTable GetTabColorTable(eTabState tabState);
        internal SuperTabItemStateColorTable GetTabColorTableEx(eTabState tabState);
        public Font GetTabFont();
        internal CompositeImage GetTabImage();
        public GraphicsPath GetTabItemPath();
        private Rectangle GetTextBounds();
        private void HookEvents(bool hook);
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseEnter();
        public override void InternalMouseLeave();
        public override void InternalMouseMove(MouseEventArgs objArg);
        public override void InternalMouseUp(MouseEventArgs objArg);
        private void OnImageChanged();
        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e);
        protected virtual void OnSymbolChanged(string oldValue, string newValue);
        protected virtual void OnSymbolSizeChanged(float oldValue, float newValue);
        protected void OnTabColorChanged();
        public override void Paint(ItemPaintArgs p);
        public bool PointInTab(Point pt);
        private Rectangle ProcessCloseBounds(Rectangle r);
        private Rectangle ProcessImageBounds(Rectangle r);
        public override void Refresh();
        private void RefreshOwner();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false)]
        public void ResetIcon();
        [Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetImageIndex();
        [EditorBrowsable(EditorBrowsableState.Never)]
        private void ResetImagePadding();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectedTabFont();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSymbolColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTabColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTabFont();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFixedTabSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        private bool ShouldSerializeImagePadding();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeSelectedTabFont();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSymbolColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeTabFont();
        private Rectangle SubHorizontalImageBounds(CompositeImage image, Rectangle r);
        private Rectangle SubVerticalImageBounds(CompositeImage image, Rectangle r);
        private void SuperTabItemTextChanged(object sender, EventArgs e);
        protected override void TextMarkupLinkClick(object sender, EventArgs e);
        public override string ToString();
        protected void UpdateChangeHandler(INotifyPropertyChanged oldValue, INotifyPropertyChanged newValue);
        private void ValuePropertyChanged(object sender, PropertyChangedEventArgs e);

        protected override bool IsMarkupSupported { get; }

        protected Font DefaultSelectedTabFont { get; set; }

        internal bool CanAnimateImage { get; }

        internal Rectangle CloseButtonBounds { get; }

        internal bool CloseButtonMouseOver { get; set; }

        internal bool CloseButtonPressed { get; set; }

        internal FastReport.DevComponents.DotNetBar.ImageAlignment EffectiveImageAlignment { get; }

        internal Rectangle ImageBounds { get; }

        internal bool IsVertical { get; }

        internal SuperTabItemBaseDisplay TabItemDisplay { get; }

        internal SuperTabStrip TabStrip { get; }

        internal Rectangle TextBounds { get; }

        [Description("Indicates whether image animation is enabled."), Category("Appearance"), Browsable(true), DevCoBrowsable(true), DefaultValue(false)]
        public bool EnableImageAnimation { get; set; }

        [Category("Style"), Browsable(true), Description("Contains user specified tab display colors.")]
        public SuperTabItemColorTable TabColor { get; set; }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether Close button on the tab is visible when SuperTabStrip.CloseButtonOnTabsVisible property is set to true."), Browsable(true)]
        public bool CloseButtonVisible { get; set; }

        [Description("Indicates whether the tab is enabled."), Category("Behavior"), Browsable(true), DefaultValue(true)]
        public override bool Enabled { get; set; }

        [DefaultValue(true), Description("Indicates whether text-markup support is enabled for the control's Text property."), Category("Appearance")]
        public bool EnableMarkup { get; set; }

        public Size FixedTabSize { get; set; }

        [Browsable(true), Description("Indicates the tab icon. Icon has same functionality as Image except that it supports Alpha blending."), DevCoBrowsable(true), DefaultValue((string) null), Category("Appearance")]
        public System.Drawing.Icon Icon { get; set; }

        [DefaultValue((string) null), DevCoBrowsable(true), Description("Indicates the tab image."), Browsable(true), Category("Appearance")]
        public System.Drawing.Image Image { get; set; }

        [Description("Indicates the tab image index"), TypeConverter(typeof(ImageIndexConverter)), DefaultValue(-1), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance"), Browsable(true), DevCoBrowsable(true)]
        public int ImageIndex { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public System.Windows.Forms.ImageList ImageList { get; }

        [Description("Indicates the alignment of the Image within the tab."), DefaultValue(-1), Category("Appearance")]
        public FastReport.DevComponents.DotNetBar.ImageAlignment ImageAlignment { get; set; }

        [Description("Indicates the spacing between content and edges of the Image"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Padding ImagePadding { get; set; }

        [Browsable(true), Category("Style"), Description("Indicates the predefined color for the tab."), DefaultValue(0)]
        public eTabItemColor PredefinedColor { get; set; }

        [Browsable(true), Description("Indicates the selected tab Font"), DevCoBrowsable(true), Category("Style"), DefaultValue((string) null)]
        public Font SelectedTabFont { get; set; }

        [Description("Indicates the symbol displayed on face of the button instead of the image. Setting the symbol overrides the image setting."), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance")]
        public string Symbol { get; set; }

        [Category("Appearance"), Description("Indicates color of the Symbol.")]
        public Color SymbolColor { get; set; }

        [Description("Indicates the size of the symbol in points."), DefaultValue((float) 0f), Category("Appearance")]
        public float SymbolSize { get; set; }

        [Description("Indicates text alignment."), Browsable(true), DefaultValue((string) null), DevCoBrowsable(true), Category("Layout")]
        public eItemAlignment? TextAlignment { get; set; }

        [Category("Style"), DevCoBrowsable(true), DefaultValue((string) null), Description("Indicates the tab Font"), Browsable(true)]
        public Font TabFont { get; set; }

        [Description("Indicates the tab text."), Category("Appearance"), Browsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public override string Text { get; set; }

        [DefaultValue((string) null), Browsable(false), Category("Behavior"), DevCoBrowsable(true)]
        public Control AttachedControl { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override Rectangle Bounds { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsMouseOver { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsSelected { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eTabStripAlignment TabAlignment { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Rectangle ContentRectangle { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SuperTabStripItem TabStripItem { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eSuperTabStyle TabStyle { get; internal set; }

        public override bool Visible { get; set; }
    }
}

