namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class SuperTabStripItem : BaseItem, IDesignTimeProvider
    {
        private EventHandler<SuperTabStripTabItemOpenEventArgs> TabItemOpen;
        private EventHandler<SuperTabStripTabItemCloseEventArgs> TabItemClose;
        private EventHandler<SuperTabStripTabRemovedEventArgs> TabRemoved;
        private EventHandler<SuperTabStripBeforeTabDisplayEventArgs> BeforeTabDisplay;
        private EventHandler<SuperTabStripTabMovingEventArgs> TabMoving;
        private EventHandler<SuperTabStripTabMovedEventArgs> TabMoved;
        private EventHandler<SuperTabStripSelectedTabChangingEventArgs> SelectedTabChanging;
        private EventHandler<SuperTabStripSelectedTabChangedEventArgs> SelectedTabChanged;
        private EventHandler<SuperTabGetTabItemPathEventArgs> GetTabItemPath;
        private EventHandler<SuperTabGetTabItemContentRectangleEventArgs> GetTabItemContentRectangle;
        private EventHandler<SuperTabMeasureTabItemEventArgs> MeasureTabItem;
        private EventHandler<SuperTabPreRenderTabItemEventArgs> PreRenderTabItem;
        private EventHandler<SuperTabPostRenderTabItemEventArgs> PostRenderTabItem;
        private EventHandler<SuperTabGetTabTextBoundsEventArgs> GetTabTextBounds;
        private EventHandler<SuperTabGetTabImageBoundsEventArgs> GetTabImageBounds;
        private EventHandler<SuperTabGetTabCloseBoundsEventArgs> GetTabCloseBounds;
        private EventHandler<SuperTabStripPaintBackgroundEventArgs> TabStripPaintBackground;
        private EventHandler<SuperTabStripTabColorChangedEventArgs> TabStripTabColorChanged;
        private EventHandler<EventArgs> TabStripColorChanged;
        private eSuperTabStyle _TabStyle;
        private eSuperTabLayoutType _TabLayoutType;
        private Image _TabCloseButtonNormal;
        private Image _TabCloseButtonHot;
        private Image _TabCloseButtonPressed;
        private Size _TabCloseButtonSize;
        private Size _DefaultTabCloseButtonSize;
        private int _TabHorizontalSpacing;
        private int _TabVerticalSpacing;
        private bool _CloseButtonOnTabsVisible;
        private bool _CloseButtonOnTabsAlwaysDisplayed;
        private bool _DisplaySelectedTextOnly;
        private bool _ShowFocusRectangle;
        private Size _FixedTabSize;
        private bool _HorizontalText;
        private bool _AutoCloseTabs;
        private bool _AutoSelectAttachedControl;
        private bool _ReorderTabsEnabled;
        private bool _RotateVerticalText;
        private Font _TabFont;
        private Font _SelectedTabFont;
        private SuperTabColorTable _TabStripColor;
        private SuperTabItem _HotTab;
        private SuperTabItem _SelectedTab;
        private BaseItem _VisibleTab;
        private int _SelectedTabIndex;
        private SuperTabControlBox _TabControlBox;
        private SuperTabStripBaseDisplay _TabDisplay;
        private Rectangle _TabItemsBounds;
        private SuperTabItem _DesignTimeSelection;
        private eTabStripAlignment _TabAlignment;
        private eTabCloseButtonPosition _CloseButtonPosition;
        private SuperTabStrip _TabStrip;
        private int _TabLines;
        private eItemAlignment _TextAlignment;
        private eSuperTabArea _TabArea;
        private SuperTabItem _MouseDownTab;
        private Point _MouseDownLocation;
        private bool _IsTabDragging;
        private SuperTabDragWindow _TabDragWindow;
        private BaseItem _InsertTab;
        private bool _InsertBefore;
        private bool _RecalcInProgress;
        private Padding _ItemPadding;
        private FastReport.DevComponents.DotNetBar.ImageAlignment _ImageAlignment;

        [Description("Occurs when a tab is about to be displayed.")]
        public event EventHandler<SuperTabStripBeforeTabDisplayEventArgs> BeforeTabDisplay;

        [Description("Occurs when the control needs to get the tab's Close Button Bounds.")]
        public event EventHandler<SuperTabGetTabCloseBoundsEventArgs> GetTabCloseBounds;

        [Description("Occurs when the control needs to get the tab's Image Bounds.")]
        public event EventHandler<SuperTabGetTabImageBoundsEventArgs> GetTabImageBounds;

        [Description("Occurs when the control needs a tab's Content Rectangle.")]
        public event EventHandler<SuperTabGetTabItemContentRectangleEventArgs> GetTabItemContentRectangle;

        [Description("Occurs when the control needs a tab's bordering path.")]
        public event EventHandler<SuperTabGetTabItemPathEventArgs> GetTabItemPath;

        [Description("Occurs when the control needs to get the tab's Text Bounds.")]
        public event EventHandler<SuperTabGetTabTextBoundsEventArgs> GetTabTextBounds;

        [Description("Occurs when the control needs to measure a tab.")]
        public event EventHandler<SuperTabMeasureTabItemEventArgs> MeasureTabItem;

        [Description("Occurs After all tab rendering is complete.")]
        public event EventHandler<SuperTabPostRenderTabItemEventArgs> PostRenderTabItem;

        [Description("Occurs before any tab rendering is done.")]
        public event EventHandler<SuperTabPreRenderTabItemEventArgs> PreRenderTabItem;

        [Description("Occurs when the Selected tab has changed.")]
        public event EventHandler<SuperTabStripSelectedTabChangedEventArgs> SelectedTabChanged;

        [Description("Occurs when the Selected tab is changing.")]
        public event EventHandler<SuperTabStripSelectedTabChangingEventArgs> SelectedTabChanging;

        [Description("Occurs when a tab is about to Close.")]
        public event EventHandler<SuperTabStripTabItemCloseEventArgs> TabItemClose;

        [Description("Occurs when a tab is added to the Tabs collection.")]
        public event EventHandler<SuperTabStripTabItemOpenEventArgs> TabItemOpen;

        [Description("Occurs when a tab has been moved or dragged by the user.")]
        public event EventHandler<SuperTabStripTabMovedEventArgs> TabMoved;

        [Description("Occurs when a tab is being moved or dragged by the user.")]
        public event EventHandler<SuperTabStripTabMovingEventArgs> TabMoving;

        [Description("Occurs when a tab is removed from the Tabs collection.")]
        public event EventHandler<SuperTabStripTabRemovedEventArgs> TabRemoved;

        [Description("Occurs when the TabStrip TabColor has changed.")]
        public event EventHandler<EventArgs> TabStripColorChanged;

        [Description("Occurs when the TabStrip background needs painted.")]
        public event EventHandler<SuperTabStripPaintBackgroundEventArgs> TabStripPaintBackground;

        [Description("Occurs when the TabStrip TabColor has changed.")]
        public event EventHandler<SuperTabStripTabColorChangedEventArgs> TabStripTabColorChanged;

        public SuperTabStripItem(SuperTabStrip tabStrip);
        private void ApplyTabStyle();
        public void CloseTab(SuperTabItem tab);
        private void ColorTableColorTableChanged(object sender, EventArgs e);
        private void ControlBoxMouseMove(MouseEventArgs objArg);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        protected override void Dispose(bool disposing);
        public void EnsureVisible(BaseItem item);
        void IDesignTimeProvider.DrawReversibleMarker(int iPos, bool before);
        InsertPosition IDesignTimeProvider.GetInsertPosition(Point pScreen, BaseItem dragItem);
        void IDesignTimeProvider.InsertItemAt(BaseItem objItem, int iPos, bool before);
        protected virtual InsertPosition GetContainerInsertPosition(Point pScreen, BaseItem dragItem);
        public BaseItem GetItemFromPoint(Point pt);
        private List<BaseItem> GetNewOrder();
        internal SuperTabItem GetNewSelectTab(int index);
        internal int GetNextSelectableTab(SuperTabItem tab);
        internal int GetNextSelectableTab(SubItemsCollection items, int n);
        internal SuperTabItem GetNextVisibleTab(int index);
        private List<BaseItem> GetOldOrder();
        internal int GetPrevSelectableTab(SuperTabItem tab);
        internal int GetPrevSelectableTab(SubItemsCollection items, int n);
        private eDotNetBarStyle GetStyleFromTabStyle();
        private eDesignMarkerOrientation GetTabAlignmentBasedOrientation();
        public SuperTabItem GetTabFromPoint(Point pt);
        private void HookEvents(bool hook);
        private void HotTabMouseMove(MouseEventArgs objArg, SuperTabItem tab);
        public override void InternalClick(MouseButtons mb, Point pt);
        public override void InternalMouseDown(MouseEventArgs objArg);
        public override void InternalMouseLeave();
        public override void InternalMouseMove(MouseEventArgs objArg);
        public override void InternalMouseUp(MouseEventArgs objArg);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalOnMouseDown(MouseEventArgs objArg);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalOnMouseLeave();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalOnMouseMove(MouseEventArgs objArg);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalOnMouseUp(MouseEventArgs objArg);
        public override BaseItem ItemAtLocation(int x, int y);
        private void MyRefresh();
        internal void OnBeforeTabDisplay(SuperTabItem item);
        internal Rectangle OnGetCloseBounds(SuperTabItem tab, Rectangle bounds);
        internal Rectangle OnGetImageBounds(SuperTabItem tab, Rectangle bounds);
        internal Rectangle OnGetTabItemContentRectangle(SuperTabItem tab);
        internal GraphicsPath OnGetTabItemPath(SuperTabItem tab);
        internal Rectangle OnGetTextBounds(SuperTabItem tab, Rectangle bounds);
        protected internal override void OnItemAdded(BaseItem item);
        internal Size OnMeasureTabItem(SuperTabItem tab, Size size, Graphics g);
        internal void OnPaintBackground(Graphics g, SuperTabColorTable ct);
        internal void OnPostRenderTabItem(SuperTabItem tab, Graphics g);
        internal bool OnPreRenderTabItem(SuperTabItem tab, Graphics g);
        private void OnSelectedTabChanged(SuperTabItem oldTab, SuperTabItem newTab, eEventSource eventSource);
        private bool OnSelectedTabChanging(SuperTabItem value, eEventSource eventSource);
        internal void OnSelectedTabRemoved(int index, SuperTabItem item);
        private bool OnTabItemClose(SuperTabItem tab);
        protected bool OnTabMoved(SuperTabItem tab, List<BaseItem> oldOrder, ref List<BaseItem> newOrder);
        protected bool OnTabMoving(BaseItem moveTab, BaseItem insertTab, bool insertBefore);
        private void OnTabStripColorChanged();
        private void OnTabStyleChanged();
        public override void Paint(ItemPaintArgs p);
        private void ProcessMouseMove(MouseEventArgs objArg);
        private void ProcessMouseUp(MouseEventArgs objArg);
        private void ProcessTabMove(MouseEventArgs objArg);
        private void ProcessTabUp();
        private void RecalcDisplaySize();
        public override void RecalcSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectedTabFont();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTabFont();
        internal void SelectNewTab(BaseItem item);
        internal void SelectNewTab(int index);
        public bool SelectNextTab();
        internal bool SelectNextTab(eEventSource eventSource);
        public bool SelectPreviousTab();
        internal bool SelectPreviousTab(eEventSource eventSource);
        public void SelectTab(SuperTabItem tab, eEventSource eventSource);
        private void SetDragWindowRegion();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFixedTabSize();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSelectedTabFont();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabFont();
        private bool StartTabMove(MouseEventArgs objArg);
        public override void SubItemSizeChanged(BaseItem objChildItem);
        private void SuperTabStripItemSubItemsChanged(object sender, CollectionChangeEventArgs e);
        private void SyncMouseState();
        private void SyncOrientation();
        private void TabDragWindowPaint(object sender, PaintEventArgs e);
        internal void TabItemAdded(BaseItem item);
        internal void TabItemRemoved(BaseItem item);
        private void TabTabColorChanged(object sender, EventArgs e);
        internal void UpdateSelectedTab();

        public bool AutoCloseTabs { get; set; }

        public bool AutoSelectAttachedControl { get; set; }

        public Image TabCloseButtonNormal { get; set; }

        public Image TabCloseButtonHot { get; set; }

        public Image TabCloseButtonPressed { get; set; }

        public int TabHorizontalSpacing { get; set; }

        public int TabVerticalSpacing { get; set; }

        public bool CloseButtonOnTabsVisible { get; set; }

        public bool CloseButtonOnTabsAlwaysDisplayed { get; set; }

        public eTabCloseButtonPosition CloseButtonPosition { get; set; }

        public SuperTabControlBox ControlBox { get; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SuperTabItem DesignTimeSelection { get; set; }

        public bool DisplaySelectedTextOnly { get; set; }

        public override bool Expanded { get; set; }

        public Font TabFont { get; set; }

        public Font SelectedTabFont { get; set; }

        public bool HorizontalText { get; set; }

        [Category("Appearance"), DefaultValue(-1), Description("Indicates the default alignment of the Image within the tab.")]
        public FastReport.DevComponents.DotNetBar.ImageAlignment ImageAlignment { get; set; }

        public Padding ItemPadding { get; set; }

        public bool RotateVerticalText { get; set; }

        public bool ShowFocusRectangle { get; set; }

        public Size FixedTabSize { get; set; }

        public bool IsTabDragging { get; internal set; }

        public int MinTabStripHeight { get; }

        public bool ReorderTabsEnabled { get; set; }

        public SuperTabItem SelectedTab { get; set; }

        public int SelectedTabIndex { get; set; }

        public eTabStripAlignment TabAlignment { get; set; }

        public eSuperTabLayoutType TabLayoutType { get; set; }

        public SuperTabColorTable TabStripColor { get; set; }

        public eSuperTabStyle TabStyle { get; set; }

        public eItemAlignment TextAlignment { get; set; }

        internal SuperTabItem FirstVisibleTab { get; }

        internal SuperTabItem HotTab { get; }

        internal BaseItem InsertTab { get; }

        internal bool InsertBefore { get; }

        internal SuperTabItem MouseOverTab { get; }

        internal bool IsVertical { get; }

        internal SuperTabItem LastVisibleTab { get; }

        internal Size TabCloseButtonSize { get; }

        internal SuperTabStripBaseDisplay TabDisplay { get; }

        internal Rectangle TabItemsBounds { get; set; }

        internal int TabLines { get; set; }

        internal SuperTabStrip TabStrip { get; }

        internal int VisibleTabCount { get; }

        internal BaseItem VisibleTab { get; set; }
    }
}

