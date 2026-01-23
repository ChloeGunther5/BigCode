namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.SideBarPanelItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class SideBarPanelItem : ImageItem, IDesignTimeProvider
    {
        private const string INFO_EMPTYPANEL = "Right-click header and choose Add New Button or use SubItems collection to create new buttons.";
        private const int FLAT_NOIMAGESIDEWIDTH = 0x1a;
        private const int IMAGE_MARGIN = 2;
        private int m_TopItemIndex;
        private bool m_ScrollDownButton;
        private Rectangle[] m_ScrollButtonRect;
        private int m_ScrollButtonHot;
        private int m_Margin;
        private bool m_MouseOver;
        private bool m_MouseDown;
        private Rectangle m_PanelRect;
        private Color m_ForeColor;
        private Color m_HotForeColor;
        private bool m_HotFontUnderline;
        private bool m_HotFontBold;
        private bool m_FontBold;
        private eBarImageSize m_ItemImageSize;
        private Point m_MouseDownPt;
        private SideBarPanelControlHost m_ControlHost;
        private ItemStyle m_BackgroundStyle;
        private ItemStyle m_HeaderStyle;
        private ItemStyle m_HeaderHotStyle;
        private ItemStyle m_HeaderMouseDownStyle;
        private ItemStyle m_HeaderSideStyle;
        private ItemStyle m_HeaderSideHotStyle;
        private ItemStyle m_HeaderSideMouseDownStyle;
        private bool m_WordWrap;
        private System.Drawing.Image m_Image;
        private int m_ImageIndex;
        private System.Drawing.Image m_HoverImage;
        private int m_HoverImageIndex;
        private System.Drawing.Image m_PressedImage;
        private int m_PressedImageIndex;
        private System.Drawing.Icon m_Icon;
        private System.Drawing.Image m_ImageCachedIdx;
        private ItemPaintArgs _ItemPaintArgs;
        private eSideBarAppearance m_Appearance;
        private bool m_IgnoreNextClick;
        private DateTime m_IgnoreClickDateTime;
        private Rectangle m_IgnoreScrollRect;
        private bool m_EnableScrollButtons;
        private eSideBarLayoutType m_LayoutType;
        private eStyleTextAlignment m_TextAlignment;

        public SideBarPanelItem();
        public SideBarPanelItem(string sItemName);
        public SideBarPanelItem(string sItemName, string ItemText);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        private void CreateControlPanelHost();
        public override void Deserialize(ItemSerializationContext context);
        protected override void Dispose(bool disposing);
        void IDesignTimeProvider.DrawReversibleMarker(int iPos, bool Before);
        InsertPosition IDesignTimeProvider.GetInsertPosition(Point pScreen, BaseItem DragItem);
        void IDesignTimeProvider.InsertItemAt(BaseItem objItem, int iPos, bool Before);
        private int GetAppendPosition(BaseItem objParent);
        internal virtual Font GetFont();
        internal CompositeImage GetImage();
        private CompositeImage GetImage(ImageState state);
        private System.Drawing.Image GetImageFromImageList(int ImageIndex);
        internal eTextFormat GetStringFormat();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalClick(MouseButtons mb, Point mpos);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseDown(MouseEventArgs objArg);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseLeave();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseMove(MouseEventArgs objArg);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseUp(MouseEventArgs objArg);
        protected internal override void OnBeforeItemRemoved(BaseItem item);
        protected internal override void OnExpandChange();
        protected internal override void OnItemAdded(BaseItem item);
        internal void OnMouseWheel(MouseEventArgs e);
        public override void Paint(ItemPaintArgs pa);
        private void PaintArrow(Graphics g, Rectangle rect, Color c, bool up);
        private void PaintInfoText(ItemPaintArgs pa);
        private void PaintThemed(ItemPaintArgs pa);
        private void PaintThemeScrollState();
        public override void RecalcSize();
        public override void Refresh();
        internal void RefreshItemStyleSystemColors();
        public void ResetBackgroundStyle();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetForeColor();
        public void ResetHeaderHotStyle();
        public void ResetHeaderMouseDownStyle();
        public void ResetHeaderSideHotStyle();
        public void ResetHeaderSideMouseDownStyle();
        public void ResetHeaderSideStyle();
        public void ResetHeaderStyle();
        internal void ScrollButtonClick(bool up);
        protected internal override void Serialize(ItemSerializationContext context);
        internal void SetBackgroundStyle(ItemStyle newStyle);
        internal void SetHeaderHotStyle(ItemStyle style);
        internal void SetHeaderMouseDownStyle(ItemStyle style);
        internal void SetHeaderSideHotStyle(ItemStyle style);
        internal void SetHeaderSideMouseDownStyle(ItemStyle style);
        internal void SetHeaderSideStyle(ItemStyle style);
        internal void SetHeaderStyle(ItemStyle style);
        internal void SetImageIndex(int iImageIndex);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeForeColor();
        public bool ShouldSerializeHotForeColor();
        public override void ShowToolTip();
        public override void SubItemSizeChanged(BaseItem objChildItem);
        private void VisualPropertyChanged(object sender, EventArgs e);

        [Browsable(false)]
        public bool IsMouseOver { get; }

        [Browsable(false)]
        public bool IsMouseDown { get; }

        [Description("Specifies alignment of the text."), DevCoSerialize, Browsable(true), Category("Appearance"), DefaultValue(1)]
        public eStyleTextAlignment TextAlignment { get; set; }

        [Description("Gets or sets the layout type for the items."), DevCoBrowsable(true), Category("Appearance"), DefaultValue(0), Browsable(true)]
        public eSideBarLayoutType LayoutType { get; set; }

        [DevCoBrowsable(true), Localizable(true), Category("Appearance"), Description("The text contained in the item."), Browsable(true)]
        public override string Text { get; set; }

        [Category("Style"), Description("Gets or sets group background style."), DevCoBrowsable(true), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ItemStyle BackgroundStyle { get; }

        internal bool HasFlatStyle { get; }

        [Category("Style"), Description("Gets or sets the item header style. Applies only when SideBar.Appearance is set to Flat."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true), NotifyParentProperty(true), Browsable(true)]
        public ItemStyle HeaderStyle { get; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), Description("Gets or sets the item header style when mouse is over the header. Applies only when SideBar.Appearance is set to Flat.")]
        public ItemStyle HeaderHotStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), Description("Gets or sets the item header style when left mouse button is pressed on header. Applies only when SideBar.Appearance is set to Flat.")]
        public ItemStyle HeaderMouseDownStyle { get; }

        [Category("Style"), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Description("Gets or sets the item header side style. Applies only when SideBar.Appearance is set to Flat."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ItemStyle HeaderSideStyle { get; }

        [Category("Style"), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Description("Gets or sets the item header side style when mouse is over the header. Applies only when SideBar.Appearance is set to Flat."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ItemStyle HeaderSideHotStyle { get; }

        [Browsable(true), Category("Style"), DevCoBrowsable(true), NotifyParentProperty(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets or sets the item header side style when left mouse button is pressed on header. Applies only when SideBar.Appearance is set to Flat.")]
        public ItemStyle HeaderSideMouseDownStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public eSideBarAppearance Appearance { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Appearance"), Description("Specifies that text font is bold when text is rendered."), DefaultValue(false)]
        public bool FontBold { get; set; }

        [Category("Appearance"), DevCoBrowsable(true), Browsable(true), Description("Specifies that text font is bold when mouse is over the item."), DefaultValue(false)]
        public bool HotFontBold { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Specifies that text font is underlined when mouse is over the item."), DefaultValue(false)]
        public bool HotFontUnderline { get; set; }

        [Description("The foreground color used to display text when mouse is over the item."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public Color HotForeColor { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("The foreground color used to display text.")]
        public Color ForeColor { get; set; }

        [DefaultValue(0), Browsable(false), DevCoBrowsable(false), Category("Appearance"), Description("Determines alignment of the item inside the container.")]
        public override eItemAlignment ItemAlignment { get; set; }

        [DevCoBrowsable(false), Browsable(false), Description("Indicates whether item will stretch to consume empty space. Items on stretchable, no-wrap Bars only."), DefaultValue(false), Category("Appearance")]
        public override bool Stretch { get; set; }

        [Browsable(false), Description("Indicates whether the item will auto-collapse (fold) when clicked."), DevCoBrowsable(false), Category("Behavior"), DefaultValue(true)]
        public override bool AutoCollapseOnClick { get; set; }

        [DefaultValue(true), Browsable(false), DevCoBrowsable(false), Category("Behavior"), Description("Determines whether sub-items are displayed.")]
        public override bool ShowSubItems { get; set; }

        [DefaultValue(""), DevCoBrowsable(false), Browsable(false), Category("Design"), Description("Indicates item category used to group similar items at design-time.")]
        public override string Category { get; set; }

        [Browsable(false), DevCoBrowsable(false), DefaultValue(""), Category("Design"), Description("Indicates description of the item that is displayed during design.")]
        public override string Description { get; set; }

        [Category("Appearance"), DevCoBrowsable(false), DefaultValue(false), Browsable(false), Description("Indicates whether this item is beginning of the group.")]
        public override bool BeginGroup { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(false), Editor("FastReport.DevComponents.DotNetBar.Design.SideBarPanelItemEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Data"), Description("Collection of sub items."), Browsable(true)]
        public override SubItemsCollection SubItems { get; }

        [DefaultValue(0), DevCoBrowsable(true), Browsable(true), Category("Behavior"), Description("Specifies the Image size that will be used by items on this bar.")]
        public eBarImageSize ItemImageSize { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Rectangle PanelRect { get; }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int TopItemIndex { get; set; }

        [DevCoBrowsable(true), Browsable(true), DefaultValue(false), Description("Indicates a value that determines whether text is displayed in multiple lines or one long line."), Category("Layout")]
        public bool WordWrap { get; set; }

        [Category("Behavior"), DevCoBrowsable(true), DefaultValue(true), Browsable(true), Description("Specifies whether scroll buttons are displayed when content of the panel exceeds it's height.")]
        public bool EnableScrollButtons { get; set; }

        internal bool HasScrollButtons { get; }

        internal bool ScrollDownButton { get; }

        internal bool UseThemes { get; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public System.Windows.Forms.ImageList ImageList { get; }

        [DevCoBrowsable(true), Browsable(true), Category("Appearance"), Description("Specifies the Button icon. Icons support multiple image sizes and alpha blending."), DefaultValue((string) null)]
        public System.Drawing.Icon Icon { get; set; }

        [Category("Appearance"), Browsable(true), DevCoBrowsable(true), Description("The image that will be displayed on the face of the item."), DefaultValue((string) null)]
        public System.Drawing.Image Image { get; set; }

        [DefaultValue(-1), Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("The image list image index of the image that will be displayed on the face of the item."), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter))]
        public int ImageIndex { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Appearance"), Description("The image that will be displayed when mouse hovers over the item."), DefaultValue((string) null)]
        public System.Drawing.Image HoverImage { get; set; }

        [Browsable(true), DefaultValue(-1), DevCoBrowsable(true), Category("Appearance"), Description("The image list image index of the image that will be displayed when mouse hovers over the item."), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter))]
        public int HoverImageIndex { get; set; }

        [DevCoBrowsable(true), DefaultValue((string) null), Browsable(true), Category("Appearance"), Description("The image that will be displayed when item is pressed.")]
        public System.Drawing.Image PressedImage { get; set; }

        [DevCoBrowsable(true), Browsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance"), Description("The image list image index of the image that will be displayed when item is pressed."), DefaultValue(-1), TypeConverter(typeof(ImageIndexConverter))]
        public int PressedImageIndex { get; set; }

        private Size IconSize { get; }
    }
}

