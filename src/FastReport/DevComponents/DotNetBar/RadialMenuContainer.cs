namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Animation;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class RadialMenuContainer : BaseItem
    {
        private const int MinItemRadialAngle = 0x12;
        private EventHandler Opened;
        private EventHandler Closed;
        private SizeF _ScaleFactor;
        private RadialMenuContainer.RadialSubItemInfo[] _SubItemsInfo;
        private bool _RecalcSizeInProgress;
        private Rectangle _InnerBounds;
        private int _OpenState;
        private int _InnerScale;
        private FastReport.DevComponents.DotNetBar.Animation.Animation _CurrentAnimation;
        private RadialMenuPopup _Popup;
        private bool _IsOpening;
        private RadialMenuContainer.RadialMenuPopupProxy _PopupProxy;
        private int _DelayCount;
        private int _MaxItemRadialAngle;
        private int _Diameter;
        private int _CenterButtonDiameter;
        private int _SubMenuEdgeWidth;
        private int _SubMenuEdgeItemSpacing;
        private Point _MenuLocation;
        private FastReport.DevComponents.DotNetBar.RadialMenu _RadialMenu;
        private Storyline _CurrentStoryline;
        private int _HotSubItemInfoIndex;
        private int _SubMenuEdgeWidthAnimated;
        private int _BackSymbolSize;
        private string _BackSymbol;
        private int _MaxItemPieAngle;
        private RadialMenuColorTable _Colors;
        private eRadialMenuType _MenuType;
        private Size _SymbolTextSize;
        private string _Symbol;
        private float _SymbolSize;
        private System.Drawing.Image _Image;
        private System.Drawing.Font _Font;

        [Description("Occurs after radial menu is closed.")]
        public event EventHandler Closed;

        [Description("Occurs after radial menu is opened.")]
        public event EventHandler Opened;

        public RadialMenuContainer();
        private void AbortCurrentAnimation();
        private bool AnyVisibleSubItems(BaseItem item);
        internal void Close();
        private void CollapseRecursively(BaseItem item);
        private void ColorsPropertyChanged(object sender, PropertyChangedEventArgs e);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override void Dispose(bool disposing);
        private void DisposeSubItemsInfo();
        protected internal override BaseItem ExpandedItem();
        internal static RadialMenuColorTable GetColorTable();
        private SubItemsCollection GetDisplayCollection();
        private BaseItem GetExpandedItemRecursevly(BaseItem item);
        protected internal IOwnerMenuSupport GetIOwnerMenuSupport();
        private int GetVisibleItemsCount(SubItemsCollection displayCollection);
        internal void InternalCopyToItem(RadialMenuContainer copy);
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseLeave();
        public override void InternalMouseMove(MouseEventArgs objArg);
        protected override void Invalidate(Control containerControl);
        public override BaseItem ItemAtLocation(int x, int y);
        protected virtual void OnBackSymbolChanged(string oldValue, string newValue);
        protected virtual void OnBackSymbolSizeChanged(int oldValue, int newValue);
        protected virtual void OnCenterButtonDiameterChanged(int oldValue, int newValue);
        protected virtual void OnClosed(EventArgs e);
        protected internal override void OnContainerChanged(object objOldContainer);
        protected virtual void OnDiameterChanged(int oldValue, int newValue);
        protected internal override void OnExpandChange();
        protected virtual void OnFontChanged(System.Drawing.Font oldValue, System.Drawing.Font newValue);
        protected virtual void OnImageChanged(System.Drawing.Image oldValue, System.Drawing.Image newValue);
        protected virtual void OnMaxItemPieAngleChanged(int oldValue, int newValue);
        protected virtual void OnMaxItemRadialAngleChanged(int oldValue, int newValue);
        protected virtual void OnMenuLocationChanged(Point oldValue, Point newValue);
        protected virtual void OnMenuTypeChanged(eRadialMenuType oldValue, eRadialMenuType newValue);
        protected virtual void OnOpened(EventArgs e);
        protected virtual void OnOpenStateChanged(int oldValue, int newValue);
        protected virtual void OnRadialMenuChanged(FastReport.DevComponents.DotNetBar.RadialMenu oldValue, FastReport.DevComponents.DotNetBar.RadialMenu newValue);
        protected internal override void OnSubItemExpandChange(BaseItem item);
        protected virtual void OnSubMenuEdgeItemSpacingChanged(int oldValue, int newValue);
        protected virtual void OnSubMenuEdgeWidthChanged(int oldValue, int newValue);
        protected virtual void OnSymbolChanged(string oldValue, string newValue);
        protected virtual void OnSymbolSizeChanged(float oldValue, float newValue);
        internal void Open();
        public override void Paint(ItemPaintArgs p);
        private void PaintCircular(ItemPaintArgs p);
        public override void RecalcSize();
        private void RunExpandItemAnimation();
        private void SetContainerRecursevly(BaseItem item, object newContainer);
        protected override bool ShouldCollapseParentItem();
        private void UpateHotSubItemInfoIndex(MouseEventArgs objArg);
        private void WaitForCurrentAnimationToComplete();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SizeF ScaleFactor { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int OpenState { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int InnerScale { get; set; }

        [EditorBrowsable(EditorBrowsableState.Advanced), Browsable(false)]
        public RadialMenuPopup Popup { get; }

        [Description("Indicates maximum radial angle single item in menu can consume. Max value is 180."), DefaultValue(0), Category("Appearance")]
        public int MaxItemRadialAngle { get; set; }

        private int ActualDiameter { get; }

        [DefaultValue(180), Description("Radial menu diameter."), Category("Appearance")]
        public int Diameter { get; set; }

        private int ActualCenterButtonDiameter { get; }

        [Description("Indicates diameter of center button of radial menu."), DefaultValue(0x20), Category("Appearance")]
        public int CenterButtonDiameter { get; set; }

        [Description("Specifies the width of the sub-menu edge around the radial menu."), Category("Appearance"), DefaultValue(0x12)]
        public int SubMenuEdgeWidth { get; set; }

        [DefaultValue(3), Description("Indicates spacing between sub-menu marking edge and the item."), Category("Appearance")]
        public int SubMenuEdgeItemSpacing { get; set; }

        [Description("Indicates the position of top-left corner of radial menu when shown in screen coordinates"), Category("Behavior")]
        public Point MenuLocation { get; set; }

        internal FastReport.DevComponents.DotNetBar.RadialMenu RadialMenu { get; set; }

        private int HotSubItemInfoIndex { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SubMenuEdgeWidthAnimated { get; set; }

        [Browsable(false), Description("Indicates the size of the back symbol that is displayed on center of radial menu"), DefaultValue(0x12)]
        public int BackButtonSymbolSize { get; set; }

        [Description("Specifies the back button symbol."), DefaultValue(""), Category("Appearance")]
        public string BackButtonSymbol { get; set; }

        [Category("Appearance"), Description("Specifies the maximum pie part angle an item will occupy. Maximum is 180, minimum is 1 degree."), DefaultValue(90)]
        public int MaxItemPieAngle { get; set; }

        [Description("Gets reference to colors used by the radial menu."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Appearance")]
        public RadialMenuColorTable Colors { get; }

        [DefaultValue(0), Category("Appearance"), Description("Indicates the radial menu type.")]
        public eRadialMenuType MenuType { get; set; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue(""), Description("Indicates the symbol displayed on face of the button instead of the image. Setting the symbol overrides the image setting."), Category("Appearance")]
        public string Symbol { get; set; }

        [Category("Appearance"), Description("Indicates the size of the symbol in points."), DefaultValue((float) 0f)]
        public float SymbolSize { get; set; }

        [Description("Indicates image displayed on the item."), DefaultValue((string) null), Category("Appearance")]
        public System.Drawing.Image Image { get; set; }

        [Category("Appearance"), Description("Specifies font for menu items."), DefaultValue((string) null)]
        public System.Drawing.Font Font { get; set; }

        private class RadialMenuPopupProxy : PopupItem
        {
            internal RadialMenuContainer _ParentRadialMenu;
            private bool _Expanded;

            public RadialMenuPopupProxy(RadialMenuContainer parentRadialMenu);
            public override BaseItem Copy();
            protected internal override bool IsAnyOnHandle(IntPtr iHandle);
            public override void Paint(ItemPaintArgs p);

            public override bool Expanded { get; set; }
        }

        private class RadialSubItemInfo
        {
            public GraphicsPath Path;
            public GraphicsPath SignPath;
            public int ItemAngle;
            public int ItemPieAngle;

            public RadialSubItemInfo(GraphicsPath path, GraphicsPath signPath, int itemAngle, int itemPieAngle);
            public void Dispose();
        }
    }
}

