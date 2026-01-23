namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using System.Xml;

    [Designer("FastReport.DevComponents.DotNetBar.Design.ExplorerBarGroupItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(false)]
    public class ExplorerBarGroupItem : ImageItem, IDesignTimeProvider
    {
        private const int EXPAND_MARGIN = 0x19;
        private const string INFO_EMPTYPANEL = "Right-click header and choose one of Create commands or use SubItems collection to create new buttons. You can also drag & drop controls on this panel.";
        private Rectangle m_ExpandButtonRect;
        private bool m_ExpandButtonHot;
        private int m_Margin;
        private bool m_MouseOver;
        private bool m_MouseDown;
        private Rectangle m_PanelRect;
        private ItemStyleMapper m_HeaderStyle;
        private ItemStyleMapper m_HeaderHotStyle;
        private ItemStyleMapper m_BackgroundStyle;
        private ElementStyle m_TitleStyle;
        private ElementStyle m_TitleHotStyle;
        private ElementStyle m_BackStyle;
        private eExplorerBarStockStyle m_StockStyle;
        private bool m_ExpandButtonVisible;
        private Point m_MouseDownPt;
        private System.Drawing.Image m_Image;
        private int m_ImageIndex;
        private System.Drawing.Image m_ImageCachedIdx;
        private int m_SubItemsMargin;
        private bool m_XPSpecialGroup;
        private Color m_ExpandBorderColor;
        private Color m_ExpandBackColor;
        private Color m_ExpandForeColor;
        private Color m_ExpandHotBorderColor;
        private Color m_ExpandHotBackColor;
        private Color m_ExpandHotForeColor;
        private bool m_HeaderExpands;
        private bool m_WordWrapSubItems;
        private bool m_DropShadow;
        private ShadowPaintInfo m_ShadowPaintInfo;
        private bool m_IsPainting;

        public ExplorerBarGroupItem();
        public ExplorerBarGroupItem(string sItemName);
        public ExplorerBarGroupItem(string sItemName, string ItemText);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        public override void Deserialize(ItemSerializationContext context);
        private void DeserializeElementStyle(ElementStyle style, XmlElement xmlElement);
        protected override void Dispose(bool disposing);
        internal void ExpandButtonClick();
        void IDesignTimeProvider.DrawReversibleMarker(int iPos, bool Before);
        InsertPosition IDesignTimeProvider.GetInsertPosition(Point pScreen, BaseItem dragItem);
        void IDesignTimeProvider.InsertItemAt(BaseItem objItem, int iPos, bool Before);
        private int GetAppendPosition(BaseItem objParent);
        protected virtual InsertPosition GetContainerInsertPosition(Point pScreen, BaseItem dragItem);
        protected virtual Font GetFont(out bool disposeFont);
        private System.Drawing.Image GetImage();
        private System.Drawing.Image GetImageFromImageList(int ImageIndex);
        private Rectangle GetRtlRectangle(Rectangle bounds, Rectangle r);
        private ShadowPaintInfo GetShadowPaintInfo();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalClick(MouseButtons mb, Point mpos);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseDown(MouseEventArgs objArg);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseLeave();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseMove(MouseEventArgs objArg);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseUp(MouseEventArgs objArg);
        protected internal override void OnBeforeItemRemoved(BaseItem item);
        protected internal override void OnContainerChanged(object objOldContainer);
        protected internal override void OnExpandChange();
        protected internal override void OnItemAdded(BaseItem item);
        protected internal override void OnSubItemsClear();
        protected override void OnTopLocationChanged(int oldValue);
        protected internal override void OnVisibleChanged(bool bVisible);
        public override void Paint(ItemPaintArgs pa);
        private void PaintArrow(Graphics g, Rectangle rect, Color c, bool up);
        private void PaintExpandButton();
        private void PaintExpandButton(ItemPaintArgs pa, Rectangle r, bool bHot, bool bPressed, bool bExpanded);
        private void PaintInfoText(ItemPaintArgs pa);
        private void PaintThemed(ItemPaintArgs pa);
        private void PaintThemeExpandButton();
        public override void RecalcSize();
        public override void Refresh();
        protected internal override void Serialize(ItemSerializationContext context);
        private void SerializeElementStyle(ElementStyle style, XmlElement xmlElement);
        public void SetDefaultAppearance();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static void SetDesignTimeDefaults(ButtonItem button, eExplorerBarStockStyle e);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false)]
        public bool ShouldSerializeExpandBackColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DevCoBrowsable(false)]
        public bool ShouldSerializeExpandBorderColor();
        [Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeExpandForeColor();
        [Browsable(false), DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeExpandHotBackColor();
        [DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeExpandHotBorderColor();
        [DevCoBrowsable(false), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeExpandHotForeColor();
        public override void ShowToolTip();
        public override void SubItemSizeChanged(BaseItem objChildItem);
        internal void VisualPropertyChanged();
        private void VisualPropertyChanged(object sender, EventArgs e);

        [DefaultValue(false), Category("Appearance"), Description("Specifies whether item is drawn using Themes when running on OS that supports themes like Windows XP."), DevCoBrowsable(false), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override bool ThemeAware { get; set; }

        [DevCoBrowsable(true), Description("Gets or sets whether expand button is visible."), DefaultValue(true), Browsable(true), Category("Behavior")]
        public bool ExpandButtonVisible { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DefaultValue(false), Browsable(true), Description("Gets or sets a value indicating whether group is expanded or not."), DevCoBrowsable(true), Category("Behavior")]
        public override bool Expanded { get; set; }

        [DefaultValue(true), Category("Appearance"), Browsable(true), Description("Indicates whether drop shadow is displayed when non-themed display is used.")]
        public bool DropShadow { get; set; }

        [Description("Gets or sets a normal item style."), Category("Style"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true)]
        public ElementStyle TitleStyle { get; }

        [Description("Gets or sets a mouse over item style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true), Category("Style"), Browsable(true)]
        public ElementStyle TitleHotStyle { get; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true), Category("Style"), Description("Gets or sets group background style.")]
        public ElementStyle BackStyle { get; }

        [DevCoBrowsable(false), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Obsolete("This property is obsolete. Use TitleStyle property instead"), EditorBrowsable(EditorBrowsableState.Never)]
        public ItemStyleMapper HeaderStyle { get; }

        [Obsolete("This property is obsolete. Use TitleHotStyle property instead"), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ItemStyleMapper HeaderHotStyle { get; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Obsolete("This property is obsolete. Use BackStyle property instead")]
        public ItemStyleMapper BackgroundStyle { get; }

        [DevCoBrowsable(true), Category("Behavior"), Description("Determines whether clicking the header of the control expands the item."), Browsable(true), DefaultValue(true)]
        public bool HeaderExpands { get; set; }

        [Description("Applies the stock style to the object."), DefaultValue(0x63), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DevCoBrowsable(true), Category("Style"), Browsable(true)]
        public eExplorerBarStockStyle StockStyle { get; set; }

        [Description("Determines the display of the item when shown."), Browsable(false), DevCoBrowsable(false), DefaultValue(0), Category("Appearance")]
        public override eDotNetBarStyle Style { get; set; }

        [Category("Style"), DevCoBrowsable(true), Browsable(true), Description("Specifies expand button border color.")]
        public Color ExpandBorderColor { get; set; }

        [Category("Style"), Description("Specifies expand button back color."), DevCoBrowsable(true), Browsable(true)]
        public Color ExpandBackColor { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Style"), Description("Specifies expand button fore color.")]
        public Color ExpandForeColor { get; set; }

        [Browsable(true), Category("Style"), Description("Specifies hot expand button border color."), DevCoBrowsable(true)]
        public Color ExpandHotBorderColor { get; set; }

        [Description("Specifies hot expand button back color."), Browsable(true), Category("Style"), DevCoBrowsable(true)]
        public Color ExpandHotBackColor { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Style"), Description("Specifies hot expand button fore color.")]
        public Color ExpandHotForeColor { get; set; }

        [Category("Appearance"), DevCoBrowsable(false), DefaultValue(0), Browsable(false), Description("Determines alignment of the item inside the container.")]
        public override eItemAlignment ItemAlignment { get; set; }

        [Category("Appearance"), Description("Indicates whether item will stretch to consume empty space. Items on stretchable, no-wrap Bars only."), DevCoBrowsable(false), DefaultValue(false), Browsable(false)]
        public override bool Stretch { get; set; }

        [Browsable(false), Description("Indicates whether the item will auto-collapse (fold) when clicked."), DevCoBrowsable(false), Category("Behavior"), DefaultValue(true)]
        public override bool AutoCollapseOnClick { get; set; }

        [Category("Behavior"), DefaultValue(true), Browsable(false), Description("Determines whether sub-items are displayed."), DevCoBrowsable(false)]
        public override bool ShowSubItems { get; set; }

        [Category("Design"), Description("Indicates item category used to group similar items at design-time."), DevCoBrowsable(false), DefaultValue(""), Browsable(false)]
        public override string Category { get; set; }

        [Browsable(false), Description("Indicates description of the item that is displayed during design."), DevCoBrowsable(false), DefaultValue(""), Category("Design")]
        public override string Description { get; set; }

        [Browsable(false), DefaultValue(false), Category("Appearance"), Description("Indicates whether this item is beginning of the group."), DevCoBrowsable(false)]
        public override bool BeginGroup { get; set; }

        [Category("Behavior"), Description("Indicates whether is item enabled."), DevCoBrowsable(false), DefaultValue(true), Browsable(false)]
        public override bool Enabled { get; set; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.ExplorerBarGroupItemEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Collection of sub items."), DevCoBrowsable(false), Browsable(true)]
        public override SubItemsCollection SubItems { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Rectangle PanelRect { get; }

        internal bool UseThemes { get; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public System.Windows.Forms.ImageList ImageList { get; }

        [DevCoBrowsable(true), DefaultValue((string) null), Category("Appearance"), Description("The image that will be displayed on the face of the item."), Browsable(true)]
        public System.Drawing.Image Image { get; set; }

        [Category("Appearance"), DefaultValue(false), DevCoBrowsable(true), Browsable(true), Description("Indicates whether XP themed special group colors are used for drawing.")]
        public bool XPSpecialGroup { get; set; }

        [Category("Appearance"), DevCoBrowsable(true), Browsable(true), DefaultValue(4), Description("Indicates margin in pixels between the edge of the container and the items contained inside of it")]
        public int SubItemsMargin { get; set; }

        [Description("Indicates whether text on sub items is wrapped on new line if it cannot fit the space available."), DefaultValue(true), DevCoBrowsable(true), Category("Behavior"), Browsable(true)]
        public bool WordWrapSubItems { get; set; }

        [DevCoBrowsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter)), DefaultValue(-1), Browsable(true), Category("Appearance"), Description("The image list image index of the image that will be displayed on the face of the item.")]
        public int ImageIndex { get; set; }
    }
}

