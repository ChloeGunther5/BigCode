namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using Microsoft.Win32;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using System.Xml;

    [ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.BarDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ComVisible(false), DefaultEvent("ItemClick"), ToolboxBitmap(typeof(Bar), "Bar.ico")]
    public class Bar : Control, IDockInfo, IBarImageSize, IOwner, IOwnerMenuSupport, IMessageHandlerClient, ISupportInitialize, IBarDesignerServices, ICustomSerialization, IRenderingSupport, IAccessibilitySupport, IOwnerLocalize
    {
        private const int WM_MOUSEACTIVATE = 0x21;
        private const int MA_NOACTIVATE = 3;
        private const int MA_NOACTIVATEANDEAT = 4;
        private const long WS_POPUP = 0x80000000L;
        private const long WS_CLIPSIBLINGS = 0x4000000L;
        private const long WS_CLIPCHILDREN = 0x2000000L;
        private const long WS_EX_TOPMOST = 8L;
        private const long WS_EX_TOOLWINDOW = 0x80L;
        private const long WS_VISIBLE = 0x10000000L;
        private const int WM_WINDOWPOSCHANGING = 70;
        private const int WM_WINDOWPOSCHANGED = 0x47;
        private const int SIZE_W = 1;
        private const int SIZE_E = 2;
        private const int SIZE_N = 3;
        private const int SIZE_S = 4;
        private const int SIZE_NWN = 5;
        private const int SIZE_NWS = 6;
        private const int SIZE_NEN = 7;
        private const int SIZE_NES = 8;
        private const int SIZE_HSPLITRIGHT = 9;
        private const int SIZE_HSPLITLEFT = 10;
        private const int SIZE_VSPLITTOP = 11;
        private const int SIZE_VSPLITBOTTOM = 12;
        private const int SIZE_HSPLIT = 13;
        private const int SIZE_VSPLIT = 14;
        private const int SIZE_PARENTRESIZE = 15;
        private const int DRAGRECTANGLE_WIDTH = 3;
        private const int GrabHandleDotNetWidth = 7;
        private const int GrabHandleOfficeWidth = 7;
        private const int GrabHandleResizeWidth = 0x11;
        private const int GrabHandleTaskPaneHeight = 0x17;
        private const int GrabHandleCaptionHeight = 20;
        private const int DOCKTABSTRIP_HEIGHT = 0x19;
        private BarStateChangedEventHandler BarStateChanged;
        private EventHandler ItemClick;
        private EventHandler BarDock;
        private EventHandler BarUndock;
        private EventHandler DefinitionLoaded;
        private DotNetBarManager.DockTabChangeEventHandler DockTabChange;
        private EventHandler UserVisibleChanged;
        private EventHandler AutoHideChanged;
        private DotNetBarManager.BarClosingEventHandler Closing;
        private DotNetBarManager.AutoHideDisplayEventHandler AutoHideDisplay;
        private EventHandler PopupClose;
        private EventHandler PopupContainerLoad;
        private EventHandler PopupContainerUnload;
        private DotNetBarManager.PopupOpenEventHandler PopupOpen;
        private EventHandler PopupShowing;
        private EventHandler BeforeDockTabDisplayed;
        private EventHandler CaptionButtonClick;
        private DockTabClosingEventHandler DockTabClosing;
        private DockTabClosingEventHandler DockTabClosed;
        private SerializeItemEventHandler SerializeItem;
        private SerializeItemEventHandler DeserializeItem;
        private EventHandler TabStripStyleChanged;
        private RenderBarEventHandler PreRender;
        private RenderBarEventHandler PostRender;
        private DotNetBarManager.LocalizeStringEventHandler LocalizeString;
        private BaseItem m_ParentItem;
        private Point m_ParentItemScreenPos;
        private object m_OldContainer;
        private Rectangle m_ClientRect;
        private SideBarImage m_SideBarImage;
        private Rectangle m_SideBarRect;
        private GenericItemContainer m_ItemContainer;
        private int m_InitialContainerWidth;
        private eBarState m_BarState;
        private eGrabHandleStyle m_GrabHandleStyle;
        private Rectangle m_GrabHandleRect;
        private int m_DockOffset;
        private int m_DockLine;
        private object m_Owner;
        private Point m_MouseDownPt;
        private System.Drawing.Size m_MouseDownSize;
        private bool m_MoveWindow;
        private int m_DockTabTearOffIndex;
        private Rectangle m_FloatingRect;
        private System.Drawing.Size m_DockedSizeH;
        private System.Drawing.Size m_DockedSizeV;
        private int m_SizeWindow;
        private DockSiteInfo m_DragDockInfo;
        private Rectangle m_LastDragRect;
        internal DockSiteInfo m_LastDockSiteInfo;
        private bool m_WrapItemsDock;
        private bool m_WrapItemsFloat;
        private bool m_MenuBar;
        private bool m_DockStretch;
        private FloatingContainer m_Float;
        private bool m_DockingInProgress;
        private IntPtr m_LastFocusWindow;
        private bool m_CanDockLeft;
        private bool m_CanDockRight;
        private bool m_CanDockTop;
        private bool m_CanDockBottom;
        private bool m_CanUndock;
        private bool m_CanTearOffTabs;
        private bool m_CanReorderTabs;
        private bool m_CanDockTab;
        private bool m_CanDockDocument;
        private bool m_CanHide;
        private bool m_CloseSingleTab;
        private bool m_AcceptDropItems;
        private eBorderType m_DockedBorder;
        private Color m_SingleLineColor;
        private bool m_CustomBar;
        private Bar.System_Buttons m_SystemButtons;
        private ePopupAnimation m_PopupAnimation;
        private PopupShadow m_DropShadow;
        private eBarImageSize m_ImageSize;
        private Color m_CaptionBackColor;
        private Color m_CaptionForeColor;
        private PopupItem m_CustomizeMenu;
        private TabStrip m_TabDockItems;
        private bool m_AutoHideState;
        private bool m_CanAutoHide;
        private bool m_HasFocus;
        private bool m_SystemPrefChanged;
        private bool m_CustomFont;
        private bool m_LockDockPosition;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        internal bool PassiveBar;
        private bool m_ThemeAware;
        private Bar.ThemeMargin m_ThemeWindowMargins;
        private FastReport.DevComponents.DotNetBar.ThemeWindow m_ThemeWindow;
        private FastReport.DevComponents.DotNetBar.ThemeRebar m_ThemeRebar;
        private FastReport.DevComponents.DotNetBar.ThemeToolbar m_ThemeToolbar;
        private FastReport.DevComponents.DotNetBar.ThemeHeader m_ThemeHeader;
        private FastReport.DevComponents.DotNetBar.ThemeScrollBar m_ThemeScrollBar;
        private FastReport.DevComponents.DotNetBar.ThemeProgress m_ThemeProgress;
        private int m_SplitDockWidthPercent;
        private int m_SplitDockHeightPercent;
        private Bar m_TempTabBar;
        private eTabStripAlignment m_DockTabAlignment;
        private bool m_HideFloatingInactive;
        private Point m_ResizeOffset;
        private bool m_TabNavigation;
        internal bool m_AccessibleObjectCreated;
        private bool m_BarDefinitionLoading;
        private bool m_ParentMsgHandlerRegistered;
        private BaseItem m_DoDefaultActionItem;
        private int m_AutoHideAnimationTime;
        private eBackgroundImagePosition m_BackgroundImagePosition;
        private byte m_BackgroundImageAlpha;
        private bool m_ShowToolTips;
        private bool m_IgnoreAnimation;
        protected ToolTip m_ToolTipWnd;
        private int m_DockSideDelayed;
        private bool m_AnimationInProgress;
        private bool m_EnableRedraw;
        private bool m_AlwaysDisplayDockTab;
        private bool m_MenuEventSupport;
        private bool m_MenuFocus;
        private int m_BarShowIndex;
        private bool m_AlwaysDisplayKeyAccelerators;
        private bool m_AutoCreateCaptionMenu;
        private PopupItem m_CaptionMenu;
        private bool m_AutoSyncBarCaption;
        private bool m_SaveLayoutChanges;
        private bool m_TabsRearranged;
        private IBarItemDesigner m_BarDesigner;
        private bool m_LoadingHideFloating;
        private bool m_DesignerSelection;
        internal Hashtable PropertyBag;
        private int m_CornerSize;
        private bool m_FadeEffect;
        private bool m_AntiAlias;
        private eBarType m_BarType;
        private bool m_RoundCorners;
        private bool m_AutoHideTextAlwaysVisible;
        private bool m_DockTabCloseButtonVisible;
        internal bool IsDisposing;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode;
        private bool m_RecalculatingSize;
        private EventHandler ItemLayoutUpdated;
        private int _CaptionHeight;
        private bool m_InMouseMove;
        private Rectangle m_OldOutlineRectangle;
        private Form m_OutlineForm;
        private eDoubleClickBarBehavior _DoubleClickBehavior;
        private bool m_IsVisible;
        private bool m_LayoutSuspended;
        private bool m_DesignerParent;
        private bool m_AutoHideStateDelayed;
        private Component m_GlobalParentComponent;
        private CancelEventHandler BeforeAutoHideDisplayed;
        private CancelEventHandler BeforeAutoHideHidden;
        private bool _DockTabVisible;
        private int _DockTabStripHeight;
        private bool m_RefreshingDockTab;
        private bool _CanMove;
        private bool m_DisabledImagesGrayScale;
        private eDockSide _LastDockSidePrivate;
        private BaseItem m_ExpandedItem;
        private BaseItem m_FocusItem;
        private Hashtable m_ShortcutTable;
        private EventHandler FocusItemChange;
        private ImageList m_ImageList;
        private ImageList m_ImageListMedium;
        private ImageList m_ImageListLarge;
        private bool _UseHook;
        private ArrayList m_RegisteredPopups;
        private bool m_FilterInstalled;
        private Hook m_Hook;
        private bool m_DispatchShortcuts;
        private bool m_IgnoreSysKeyUp;
        private bool m_EatSysKeyUp;
        private bool m_IgnoreF10Key;
        private bool _ProcessMnemonics;
        private bool m_DragDropInProgress;
        private int m_InsertPosition;
        private bool m_InsertBefore;
        private IDesignTimeProvider m_DesignTimeProvider;
        private BaseItem m_DragItem;
        private IDesignTimeProvider m_DragDropDesignTimeProvider;

        [Description("Occurs when bar auto hide state has changed.")]
        public event EventHandler AutoHideChanged;

        [Description("Occurs when Bar in auto-hide state is about to be displayed.")]
        public event DotNetBarManager.AutoHideDisplayEventHandler AutoHideDisplay;

        [Description("Occurs after Bar is docked.")]
        public event EventHandler BarDock;

        [Description("Occurs after bar state has changed, like selected dock tab has changed, bar has closed, bar has been docked or undocked etc.")]
        public event BarStateChangedEventHandler BarStateChanged;

        [Description("Occurs after Bar is undocked.")]
        public event EventHandler BarUndock;

        public event CancelEventHandler BeforeAutoHideDisplayed;

        public event CancelEventHandler BeforeAutoHideHidden;

        [Description("Occurs before dock tab is displayed.")]
        public event EventHandler BeforeDockTabDisplayed;

        [Description("Occurs when caption button is clicked on bars with grab handle style task pane.")]
        public event EventHandler CaptionButtonClick;

        [Description("Occurs when Bar is about to be closed as a result of user clicking the Close button on the bar.")]
        public event DotNetBarManager.BarClosingEventHandler Closing;

        [Description("Occurs after Bar definition is loaded.")]
        public event EventHandler DefinitionLoaded;

        public event SerializeItemEventHandler DeserializeItem;

        [Description("Occurs when current Dock tab has changed.")]
        public event DotNetBarManager.DockTabChangeEventHandler DockTabChange;

        [Description("Occurs on dockable bars after DockContainerItem is closed by end-user. This action cannot be cancelled.")]
        public event DockTabClosingEventHandler DockTabClosed;

        [Description("Occurs on dockable bars when end-user attempts to close the individual DockContainerItem objects using system buttons on dock tab.")]
        public event DockTabClosingEventHandler DockTabClosing;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event EventHandler FocusItemChange;

        [Description("Occurs when Item is clicked."), Category("Item")]
        public event EventHandler ItemClick;

        public event EventHandler ItemLayoutUpdated;

        public event DotNetBarManager.LocalizeStringEventHandler LocalizeString;

        [Category("Item"), Description("Occurs when popup item is closing.")]
        public event EventHandler PopupClose;

        [Category("Item"), Description("Occurs when popup of type container is loading.")]
        public event EventHandler PopupContainerLoad;

        [Description("Occurs when popup of type container is unloading."), Category("Item")]
        public event EventHandler PopupContainerUnload;

        [Description("Occurs when popup item is about to open."), Category("Item")]
        public event DotNetBarManager.PopupOpenEventHandler PopupOpen;

        [Category("Item"), Description("Occurs just before popup window is shown.")]
        public event EventHandler PopupShowing;

        public event RenderBarEventHandler PostRender;

        public event RenderBarEventHandler PreRender;

        public event SerializeItemEventHandler SerializeItem;

        public event EventHandler TabStripStyleChanged;

        [Description("Occurs when bar visibility has changed as a result of user action.")]
        public event EventHandler UserVisibleChanged;

        public Bar();
        public Bar(string BarCaption);
        private bool AddtoDesignTimeContainer();
        internal bool AnimateHide();
        internal bool AnimateShow();
        internal void AppActivate();
        internal void AppLostFocus();
        private void AutoHideStateChanged();
        private void BeforeTabDisplay(object sender, EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void BeginInit();
        private void CaptionMenuClose(object sender, EventArgs e);
        private void CaptionMenuItemClick(object sender, EventArgs e);
        private void CaptionMenuShowing(object sender, EventArgs e);
        private void ChangeAutoHidePanel(eDockSide side);
        private void ChangeSplitSize(System.Drawing.Size size);
        internal void ClearMDIChildSystemItems(bool bRecalcLayout);
        internal void CloseBar();
        public void CloseDockTab(DockContainerItem dockTab);
        public void CloseDockTab(DockContainerItem dockTab, eEventSource source);
        internal void ClosePopups();
        protected override AccessibleObject CreateAccessibilityInstance();
        internal void CreateDockTab();
        public Graphics CreateGraphics();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public Form CreateOutlineForm();
        internal void Deserialize(XmlElement xmlThisBar);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void Deserialize(XmlElement xmlThisBar, ItemSerializationContext context);
        internal void DeserializeLayout(XmlElement xmlBar);
        private void DesignTimeMouseDown(MouseEventArgs e);
        private void DesignTimeMouseMove(MouseEventArgs e);
        private void DesignTimeMouseUp(MouseEventArgs e);
        private void DestroyDockTab();
        protected override void Dispose(bool disposing);
        private void DisposeDockingPreview();
        private void DisposeThemes();
        internal void DockContainerItemCanCloseChanged(DockContainerItem item, eDockContainerClose oldValue, eDockContainerClose newValue);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void DockDocumentManager(DockSiteInfo pDockInfo);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void DockingHandler(DockSiteInfo pDockInfo, Point p);
        internal void DragMouseMove();
        internal void DragMouseUp();
        private void EndDocking(bool revertLast, Point mousePos);
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void EndInit();
        internal void ExKeyDown(KeyEventArgs e);
        void ICustomSerialization.InvokeDeserializeItem(SerializeItemEventArgs e);
        void ICustomSerialization.InvokeSerializeItem(SerializeItemEventArgs e);
        System.Drawing.Size IDockInfo.MinimumDockSize(eOrientation dockOrientation);
        System.Drawing.Size IDockInfo.PreferredDockSize(eOrientation dockOrientation);
        void IDockInfo.SetDockLine(int iLine);
        bool IMessageHandlerClient.OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnMouseMove(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        void IOwner.AddShortcutsFromItem(BaseItem objItem);
        void IOwner.Customize();
        void IOwner.DesignTimeContextMenu(BaseItem objItem);
        BaseItem IOwner.GetExpandedItem();
        BaseItem IOwner.GetFocusItem();
        MdiClient IOwner.GetMdiClient(Form MdiForm);
        void IOwner.InvokeDefinitionLoaded(object sender, EventArgs e);
        void IOwner.InvokeEndUserCustomize(object sender, EndUserCustomizeEventArgs e);
        void IOwner.InvokeResetDefinition(BaseItem item, EventArgs e);
        void IOwner.InvokeUserCustomize(object sender, EventArgs e);
        void IOwner.OnApplicationActivate();
        void IOwner.OnApplicationDeactivate();
        void IOwner.OnParentPositionChanging();
        void IOwner.RemoveShortcutsFromItem(BaseItem objItem);
        void IOwner.SetExpandedItem(BaseItem objItem);
        void IOwner.SetFocusItem(BaseItem objFocusItem);
        void IOwner.StartItemDrag(BaseItem item);
        void IOwnerLocalize.InvokeLocalizeString(LocalizeEventArgs e);
        void IOwnerMenuSupport.ClosePopups();
        void IOwnerMenuSupport.InvokePopupClose(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.InvokePopupContainerLoad(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.InvokePopupContainerUnload(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.InvokePopupOpen(PopupItem item, PopupOpenEventArgs e);
        void IOwnerMenuSupport.InvokePopupShowing(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.RegisterPopup(PopupItem objPopup);
        bool IOwnerMenuSupport.RelayMouseHover();
        void IOwnerMenuSupport.UnregisterPopup(PopupItem objPopup);
        internal System.Drawing.Size GetAdjustedFullSize(System.Drawing.Size size);
        public AutoHidePanel GetAutoHidePanel();
        private AutoHidePanel GetAutoHidePanel(DockStyle dock);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int GetBarDockedSize(eOrientation o);
        internal FastReport.DevComponents.DotNetBar.ColorScheme GetColorScheme();
        internal bool GetDesignMode();
        private bool GetDockTabVisible();
        private BaseItem GetFirstVisibleItem();
        private System.Drawing.Size GetFloatingSize();
        private int GetFormClientHeight();
        private int GetFormClientWidth();
        private int GetGrabHandleCaptionHeight();
        private int GetGrabHandleTaskPaneHeight();
        public BaseItem GetItem(string name);
        internal ItemPaintArgs GetItemPaintArgs(Graphics g);
        public ArrayList GetItems(string ItemName);
        public ArrayList GetItems(string ItemName, Type itemType);
        public ArrayList GetItems(string ItemName, Type itemType, bool useGlobalName);
        private System.Drawing.Size GetLargestMinSize();
        private Bar GetNextVisibleBar(Bar startBar);
        internal int GetNonClientHeight();
        private Control GetOwnerControl();
        private bool GetPaintAutoHidePin();
        private Bar GetPreviousVisibleBar(Bar startBar);
        public virtual BaseRenderer GetRenderer();
        private ISite GetSite();
        private int GetTabIndex(int start, int direction);
        public void Hide();
        internal void HideAllToolTips();
        internal void HideBar();
        private void HideItemToolTips(BaseItem item);
        private void HideToolTip();
        private void ImageListDisposed(object sender, EventArgs e);
        internal void InternalMouseHover();
        internal void InternalMouseMove(MouseEventArgs e);
        internal void InternalMouseUp(MouseEventArgs e);
        protected virtual bool InternalSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        private void InvalidateFontChange();
        private void InvokeAutoHideChanged();
        private void InvokeBarClosing(BarClosingEventArgs e);
        internal void InvokeBarDockEvents();
        internal void InvokeBeforeDockTabDisplayed(BaseItem item);
        protected void InvokeCaptionButtonClick();
        private bool InvokeDockTabChange(BaseItem oldItem, BaseItem newItem);
        private void InvokeDockTabClosed(DockTabClosingEventArgs e);
        internal void InvokeDockTabClosing(DockTabClosingEventArgs e);
        internal void InvokeItemClick(BaseItem item, EventArgs e);
        internal void InvokeUserVisibleChanged();
        private bool IsAnyControl(Control ctrlParent, Control ctrlReference);
        protected virtual bool IsContextPopup(BaseItem popup);
        protected override bool IsInputKey(Keys keyData);
        internal bool IsPositionOnDockTab(int x, int y);
        private void LoadCommonProperties(XmlElement xmlBar);
        public void LoadDefinition(string FileName);
        internal void LoadDefinition(XmlDocument xmlDoc);
        public void LoadLayout(string FileName);
        internal void LoadLayout(XmlDocument xmlDoc);
        private void LoadLayoutItems(XmlElement xmlBar);
        private void MDISysItemClick(object sender, EventArgs e);
        private void MenuEventSupportHook();
        private void MenuEventSupportUnhook();
        public System.Drawing.Size MinimumDockSize(eOrientation dockOrientation);
        internal void OnAddedToBars();
        protected virtual void OnBarStateChanged(BarStateChangedEventArgs e);
        protected virtual void OnBeforeAutoHideDisplayed(CancelEventArgs e);
        protected virtual void OnBeforeAutoHideHidden(CancelEventArgs e);
        protected override void OnBindingContextChanged(EventArgs e);
        protected override void OnClick(EventArgs e);
        protected override void OnDockChanged(EventArgs e);
        internal void OnDockContainerHeightChanged(DockContainerItem item, int height);
        internal void OnDockContainerMinimumSizeChanged(DockContainerItem item);
        internal void OnDockContainerVisibleChanged(DockContainerItem dockItem);
        internal void OnDockContainerWidthChanged(DockContainerItem item, int width);
        protected virtual void OnDockTabStripHeightChanged(int oldValue, int newValue);
        protected override void OnDoubleClick(EventArgs e);
        protected override void OnEnter(EventArgs e);
        internal void OnEscapeKey();
        protected override void OnFontChanged(EventArgs e);
        protected override void OnGotFocus(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected virtual void OnItemClick(BaseItem item, EventArgs e);
        protected virtual void OnItemLayoutUpdated(EventArgs e);
        protected override void OnKeyDown(KeyEventArgs e);
        protected override void OnLeave(EventArgs e);
        protected override void OnLostFocus(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnParentChanged(EventArgs e);
        protected virtual void OnPostRender(RenderBarEventArgs e);
        protected virtual void OnPreRender(RenderBarEventArgs e);
        protected override void OnResize(EventArgs e);
        internal void OnSubItemRemoved(BaseItem objItem);
        protected override void OnSystemColorsChanged(EventArgs e);
        protected override void OnVisibleChanged(EventArgs e);
        private void PaintAutoHideButton();
        private void PaintAutoHideButton(ItemPaintArgs pa);
        private void PaintBackgroundImage(Graphics g);
        private void PaintCaptionButton();
        private void PaintCaptionButton(ItemPaintArgs pa);
        private void PaintCaptionText(ItemPaintArgs pa, Rectangle targetRect);
        private void PaintCloseButton();
        private void PaintCloseButton(ItemPaintArgs pa);
        private void PaintCustomizeButton();
        private void PaintCustomizeButton(ItemPaintArgs pa);
        protected void PaintDotNet(PaintEventArgs e);
        internal void PaintGrabHandle(ItemPaintArgs pa);
        private void PaintGrabHandleButtons(ItemPaintArgs pa, ref Rectangle targetRect);
        protected void PaintOffice(Graphics g);
        internal void PaintSideBar(Graphics g);
        private void ParentDeactivate(object sender, EventArgs e);
        private void ParentResize(object sender, EventArgs e);
        private void PreferenceChanged(object sender, UserPreferenceChangedEventArgs e);
        public System.Drawing.Size PreferredDockSize(eOrientation dockOrientation);
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        internal void ProcessDelayedCommands();
        protected override bool ProcessMnemonic(char charCode);
        private bool ProcessShortcut(eShortcut key);
        public void RecalcLayout();
        public void RecalcSize();
        internal void RecalcSize(System.Drawing.Size frameSize);
        private System.Drawing.Size RecalcSizeDotNet();
        private System.Drawing.Size RecalcSizeDotNet(bool bCalculateOnly, System.Drawing.Size objFrameSize, eOrientation barOrientation, eBarState barState, bool bWrapItems);
        private System.Drawing.Size RecalcSizeOffice();
        private System.Drawing.Size RecalcSizeOffice(bool bCalculateOnly, System.Drawing.Size objFrameSize, eOrientation barOrientation, eBarState barState, bool bWrapItems);
        private System.Drawing.Size RecalcSizeOnly(System.Drawing.Size objFrameSize);
        private System.Drawing.Size RecalcSizeOnly(System.Drawing.Size objFrameSize, eOrientation barOrientation, eBarState barState, bool bWrapItems);
        public void ReDock();
        internal void RefreshAutoHidePanel();
        internal void RefreshDockContainerItem(DockContainerItem item);
        internal void RefreshDockTab(bool bFireEvents);
        private void RefreshDockTabItems();
        private void RefreshOffice2003Region();
        internal void RefreshTabStrip();
        private void RefreshThemeMargins();
        private void RefreshThemes();
        public void ReleaseFocus();
        internal void RemoveFromFloatingContainer();
        private void RemoveTempTabBarItems();
        private void ResetActiveControl();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void ResetBackColor();
        public void ResetColorScheme();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFont();
        private void ResetHover();
        private void ResizeDockTab();
        private void RestoreContainer();
        public void ResumeLayout();
        public void ResumeLayout(bool performLayout);
        public void SaveDefinition(string FileName);
        internal void SaveDefinition(XmlDocument xmlDoc);
        public void SaveLayout(string FileName);
        internal void SaveLayout(XmlDocument xmlDoc);
        internal bool SelectNextTab(bool cycle);
        internal bool SelectPreviousTab(bool cycle);
        internal void Serialize(XmlElement xmlThisBar);
        internal void Serialize(XmlElement xmlThisBar, bool bPropertiesOnly);
        internal void SerializeLayout(XmlElement xmlThisBar);
        internal void SetAutoHideSize();
        internal void SetBarState(eBarState state);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDesignMode(bool b);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDockLine(int iLine);
        internal void SetDockTabStyle(eDotNetBarStyle style);
        internal void SetHasFocus(bool b);
        private void SetRoundRegion(Control c);
        [Obsolete("Method is obsolete. Use DocumentDockUIManager.SetBarWidth or DocumentDockUIManager.SetBarHeight instead. You can obtain DocumentDockUIManager using DockSite.GetDocumentUIManager method.")]
        public void SetSize(System.Drawing.Size size);
        [Obsolete("Method is obsolete. Use DocumentDockUIManager.SetBarWidth or DocumentDockUIManager.SetBarHeight instead. You can obtain DocumentDockUIManager using DockSite.GetDocumentUIManager method.")]
        public void SetSize(int width, int height);
        internal void SetSystemFocus();
        private void SetupAccessibility();
        private void SetupRegion();
        public bool ShouldSerializeBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackgroundImageAlpha();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColorScheme();
        public bool ShouldSerializeDockSide();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFont();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSingleLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSize();
        public void Show();
        internal void ShowBar();
        internal void ShowMDIChildSystemItems(Form objMdiChild, bool bRecalcLayout);
        private void ShowToolTip(string tipText);
        internal void StartBarMove();
        internal Bar StartTabDrag();
        public void SuspendLayout();
        internal void SyncBarCaption();
        private void SyncBarCaption(BaseItem selected);
        internal void SyncLineMinHeight();
        internal void SyncLineMinWidth();
        private void SysButtonHideTooltip(object sender, EventArgs e);
        private void SysButtonMouseOverAutoHide(object sender, EventArgs e);
        private void SysButtonMouseOverClose(object sender, EventArgs e);
        private void SysButtonMouseOverCustomize(object sender, EventArgs e);
        private void TabDockItemsSelectedTabChanged(object sender, TabStripTabChangedEventArgs e);
        private void TabStripTabChanging(object sender, TabStripTabChangingEventArgs e);
        private void TabStripTabItemClose(object sender, TabStripActionEventArgs e);
        private void TabStripTabMoved(object sender, TabStripTabMovedEventArgs e);
        internal Bar TearOffDockContainerItem(DockContainerItem item, bool floatBar);
        internal Bar TearOffDockContainerItem(DockContainerItem item, bool floatBar, Point initialFloatLocation);
        private void ToggleCaptionMenu();
        public override string ToString();
        private void UpdateCloseButtonVisibility();
        private void UpdateDockTabSettings();
        protected override void WndProc(ref Message m);

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue((string) null)]
        public object Owner { get; set; }

        protected override System.Windows.Forms.CreateParams CreateParams { get; }

        internal bool HasFocus { get; }

        internal bool EnableRedraw { get; set; }

        BaseItem IAccessibilitySupport.DoDefaultActionItem { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false), Browsable(false)]
        public Control LastFocusControl { get; }

        private bool IsGradientStyle { get; }

        [Browsable(false), DefaultValue(1)]
        public eRenderMode RenderMode { get; set; }

        [Browsable(false), DefaultValue((string) null)]
        public BaseRenderer Renderer { get; set; }

        private bool HasPostRender { get; }

        private bool GradientBackground { get; }

        internal bool ThemedBackground { get; }

        internal bool DrawThemedCaption { get; }

        internal BaseItem ParentInternal { get; }

        [Browsable(false)]
        public BaseItem ParentItem { get; set; }

        internal int SplitDockHeight { get; set; }

        internal int SplitDockWidth { get; set; }

        internal int MinHeight { get; set; }

        [Category("Appearance"), DefaultValue(0), Description("Indicates docked bar caption height. Default value is 0 which means system predefined height is used.")]
        public int CaptionHeight { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool LoadingHideFloating { get; set; }

        internal Bar TempTabBar { get; }

        internal bool IsBarMoving { get; }

        internal bool IsSizingWindow { get; }

        [Description("Specifies the bar behavior when its title is double-clicked"), DefaultValue(3), Category("Behavior")]
        public eDoubleClickBarBehavior DoubleClickBehavior { get; set; }

        internal bool IsVisible { get; }

        internal FastReport.DevComponents.DotNetBar.ThemeWindow ThemeWindow { get; }

        internal FastReport.DevComponents.DotNetBar.ThemeRebar ThemeRebar { get; }

        internal FastReport.DevComponents.DotNetBar.ThemeToolbar ThemeToolbar { get; }

        internal FastReport.DevComponents.DotNetBar.ThemeHeader ThemeHeader { get; }

        internal FastReport.DevComponents.DotNetBar.ThemeScrollBar ThemeScrollBar { get; }

        internal FastReport.DevComponents.DotNetBar.ThemeProgress ThemeProgress { get; }

        private int ClientMarginLeft { get; }

        private int ClientMarginTop { get; }

        private int ClientMarginRight { get; }

        private int ClientMarginBottom { get; }

        internal bool DisplayShadow { get; }

        internal bool AlphaShadow { get; }

        internal bool MenuFocus { get; set; }

        internal int PopupWidth { get; set; }

        [DefaultValue(1), Browsable(false)]
        public ePopupAnimation PopupAnimation { get; set; }

        bool ICustomSerialization.HasSerializeItemHandlers { get; }

        bool ICustomSerialization.HasDeserializeItemHandlers { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Definition { get; set; }

        private bool CanSaveMinWidth { get; }

        private bool CanSaveMinHeight { get; }

        [Category("Behavior"), Browsable(true), DevCoBrowsable(true), DefaultValue(true), Description("Indicates whether layout changes are saved for this bar")]
        public bool SaveLayoutChanges { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string LayoutDefinition { get; set; }

        [Description("Specifies background image position when container is larger than image."), Browsable(true), DevCoBrowsable(true), Category("Appearance"), DefaultValue(0)]
        public eBackgroundImagePosition BackgroundImagePosition { get; set; }

        [Browsable(true), Category("Appearance"), DefaultValue((byte) 0xff), DevCoBrowsable(true), Description("Specifies the transparency of background image.")]
        public byte BackgroundImageAlpha { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SideBarImage SideBar { get; set; }

        [DevCoBrowsable(true)]
        public override string Text { get; set; }

        [DevCoBrowsable(true)]
        public override System.Drawing.Font Font { get; set; }

        protected internal bool IsThemed { get; }

        [Description("Specifies whether SideBar is drawn using Themes when running on OS that supports themes like Windows XP."), Browsable(true), DevCoBrowsable(true), DefaultValue(false), Category("Appearance")]
        public virtual bool ThemeAware { get; set; }

        [Browsable(false)]
        public eBarState BarState { get; }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SubItemsCollection Items { get; }

        [Browsable(false)]
        public GenericItemContainer ItemsContainer { get; }

        [Description("Indicates whether the items that could not be displayed on the non-wrap Bar are displayed on popup menu or popup Bar."), Browsable(true), DevCoBrowsable(true), Category("Behavior"), DefaultValue(false)]
        public bool DisplayMoreItemsOnMenu { get; set; }

        [Browsable(true), DefaultValue(0), DevCoBrowsable(true), Category("Layout"), Description("Indicates the spacing in pixels between the sub-items.")]
        public int ItemSpacing { get; set; }

        [DefaultValue(1), Browsable(true), DevCoBrowsable(true), Category("Layout"), Description("Gets/Sets the padding in pixels. This represents the spacing between the top of the bar and the top of the item.")]
        public int PaddingTop { get; set; }

        [Category("Layout"), DevCoBrowsable(true), Browsable(true), Description("Gets/Sets the padding in pixels. This represents the spacing between the bottom edge of the bar and the bottom of the item."), DefaultValue(1)]
        public int PaddingBottom { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Layout"), Description("Gets/Sets the padding in pixels. This represents the spacing between the left edge of the bar and the left position of the first item."), DefaultValue(1)]
        public int PaddingLeft { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Layout"), Description("Gets/Sets the padding in pixels. This represents the spacing between the right edge of the bar and the right side of the last item."), DefaultValue(1)]
        public int PaddingRight { get; set; }

        [Category("Behavior"), DevCoBrowsable(true), Browsable(true), Description("Indicates Bar layout type."), DefaultValue(false)]
        public bool MenuBar { get; set; }

        [Browsable(true), DevCoBrowsable(true), DefaultValue(0), Category("Appearance"), Description("Indicates visual type of the bar. The type specified here is used to determine the appearance of the bar.")]
        public eBarType BarType { get; set; }

        [DevCoBrowsable(true), Editor(typeof(ColorSchemeVSEditor), typeof(UITypeEditor)), Browsable(true), Category("Appearance"), Description("Gets or sets Bar Color Scheme."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme { get; set; }

        [Category("Appearance"), DevCoBrowsable(true), Browsable(false), Description("Indicates the background color of the caption (Title bar)."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CaptionBackColor { get; set; }

        [Browsable(false), DevCoBrowsable(true), Category("Appearance"), Description("Indicates the caption (Title bar) text color."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CaptionForeColor { get; set; }

        [DevCoBrowsable(false), Browsable(true), Category("Appearance"), Description("Indicates whether toolbars with appropriate style appear with rounded corners."), DefaultValue(true)]
        public bool RoundCorners { get; set; }

        [DefaultValue(0), Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Specifies the visual style of the Bar.")]
        public eDotNetBarStyle Style { get; set; }

        internal bool DockingInProgress { get; }

        [Browsable(false)]
        public bool WrapItems { get; }

        [DevCoBrowsable(true), Browsable(true), DefaultValue(false), Category("Layout"), Description("Indicates whether the items will be wrapped into next line when Bar is full. Applies only to Bars that are docked.")]
        public bool WrapItemsDock { get; set; }

        [Browsable(false), DefaultValue(true), DevCoBrowsable(true), Category("Layout"), Description("Indicates whether the items will be wrapped into next line when Bar is full. Applies only to Bars that are floating.")]
        public bool WrapItemsFloat { get; set; }

        [DefaultValue(0), Description("Indicates the grab handle style of the docked Bars."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public eGrabHandleStyle GrabHandleStyle { get; set; }

        [Browsable(false), DevCoBrowsable(false)]
        public Rectangle GrabHandleRect { get; }

        private bool CanHideResolved { get; }

        [DefaultValue(false), Browsable(true), DevCoBrowsable(true), Category("Behavior"), Description("Determines whether bar can be hidden.")]
        public bool CanHide { get; set; }

        [Category("Appearance"), Browsable(true), DevCoBrowsable(true), Description("Indicates border style when Bar is docked."), DefaultValue(0)]
        public eBorderType DockedBorderStyle { get; set; }

        [Category("Docking"), Browsable(true), DevCoBrowsable(true), DefaultValue(true), Description("Indicates whether floating bar is hidden when application loses focus.")]
        public bool HideFloatingInactive { get; set; }

        [DevCoBrowsable(true), Browsable(true), Description("Indicates whether tab navigation buttons are shown for tabbed dockable bars."), DefaultValue(false), Category("Docking")]
        public bool TabNavigation { get; set; }

        [Description("Indicates the border line color when docked border is a single line."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public Color SingleLineColor { get; set; }

        [DevCoBrowsable(true), DefaultValue(true)]
        public bool Visible { get; set; }

        [Browsable(false)]
        public int VisibleItemCount { get; }

        [Description("Determines whether end-user can drag and drop items on the Bar."), Browsable(false), DevCoBrowsable(true), Category("Behavior"), DefaultValue(true)]
        public bool AcceptDropItems { get; set; }

        [Browsable(true), Description("Gets or sets whether items on the Bar can be customized."), DefaultValue(true), Category("Behavior")]
        public bool CanCustomize { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool CustomBar { get; set; }

        [DevCoBrowsable(true), Browsable(false), Category("Design"), Description("Bar name that can be used to identify Bar from code.")]
        public string Name { get; set; }

        [DefaultValue(0), Browsable(true), DevCoBrowsable(true), Category("Behavior"), Description("Specifies the Image size that will be used by items on this bar.")]
        public eBarImageSize ImageSize { get; set; }

        [DevCoBrowsable(true), Browsable(true), DefaultValue(0), Category("Layout"), Description("Indicates Bar layout type.")]
        public eLayoutType LayoutType { get; set; }

        [Browsable(true), DefaultValue(false), DevCoBrowsable(true), Category("Behavior"), Description("Indicates that buttons will be automatically resized to match the size of the largest button on the bar.")]
        public bool EqualButtonSize { get; set; }

        internal int CornerSize { get; set; }

        [Category("Appearance"), Description("Gets or sets whether anti-aliasing is used while painting."), DefaultValue(false), Browsable(true)]
        public bool AntiAlias { get; set; }

        [DefaultValue(false), Browsable(true), Description("Indicates whether mouse over fade effect for buttons is enabled."), Category("Appearance")]
        public bool FadeEffect { get; set; }

        internal bool IsFadeEnabled { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Specifies background color of the Bar.")]
        public override Color BackColor { get; set; }

        [Category("Behavior"), Browsable(false), Description("Indicates the Customize popup menu."), DefaultValue((string) null)]
        public PopupItem CustomizeMenu { get; set; }

        [Browsable(false), DevCoBrowsable(false), Category("Behavior"), Description("Indicates the auto-hide side of the parent form where bar is positioned.")]
        public eDockSide AutoHideSide { get; }

        [Browsable(true), Description(""), DefaultValue(false), Category("Auto-Hide")]
        public bool AutoHideTabTextAlwaysVisible { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(true), DefaultValue(false), DevCoBrowsable(true), Category("Auto-Hide"), Description("Indicates whether Bar is in auto-hide state. Applies to non-document dockable bars only.")]
        public virtual bool AutoHide { get; set; }

        [Description("Gets or sets the visibility of the bar when bar is in auto-hide state."), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DevCoBrowsable(false), Category("Auto-Hide")]
        public bool AutoHideVisible { get; set; }

        [Category("Auto-Hide"), Browsable(true), DefaultValue(true), Description("Indicates whether Bar can be auto hidden.")]
        public bool CanAutoHide { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Component GlobalParentComponent { get; set; }

        [Browsable(true), Description("Specifies how long it takes to play the auto-hide animation, in milliseconds. Maximum value is 2000, 0 disables animation."), DevCoBrowsable(true), DefaultValue(100), Category("Auto-Hide")]
        public virtual int AutoHideAnimationTime { get; set; }

        private bool ShowCustomizeMenuButton { get; }

        private bool ToolTipVisible { get; }

        [Browsable(false), DefaultValue(true)]
        public bool DockTabVisible { get; set; }

        [Category("Appearance"), DefaultValue(0x19), Description("Indicates height of the docked bar tab strip which displays docked tabs.")]
        public int DockTabStripHeight { get; set; }

        [Browsable(false), DevCoBrowsable(false)]
        public TabStrip DockTabControl { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public DockContainerItem SelectedDockContainerItem { get; set; }

        [DevCoBrowsable(true), DefaultValue(-1), Browsable(true), Category("Docking"), Description("Gets or sets the tab (DockContainerItem) index for Bars with LayoutType set to eLayoutType.DockContainer.")]
        public int SelectedDockTab { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override System.Windows.Forms.Cursor Cursor { get; set; }

        [DevCoBrowsable(true), Category("Appearance"), Description("Indicates Bar background image."), Browsable(true)]
        public override Image BackgroundImage { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override Color ForeColor { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override System.Windows.Forms.RightToLeft RightToLeft { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override System.Windows.Forms.ContextMenu ContextMenu { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public System.Windows.Forms.ImeMode ImeMode { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public int TabIndex { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool TabStop { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool CausesValidation { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override AnchorStyles Anchor { get; set; }

        [DevCoBrowsable(false), Browsable(true), EditorBrowsable(EditorBrowsableState.Never)]
        public override DockStyle Dock { get; set; }

        [Browsable(false)]
        public Point Location { get; set; }

        [Browsable(false)]
        public System.Drawing.Size Size { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override bool AllowDrop { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public System.Windows.Forms.Padding Padding { get; set; }

        [Category("Behavior"), Browsable(true), DevCoBrowsable(true), DefaultValue(true), Description("Indicates whether caption button drop-down menu is automatically created")]
        public virtual bool AutoCreateCaptionMenu { get; set; }

        [Browsable(true), Description("Indicates whether caption is automatically set to the active dock container item text."), DevCoBrowsable(true), DefaultValue(false), Category("Behavior")]
        public virtual bool AutoSyncBarCaption { get; set; }

        [Category("Docking"), DefaultValue(true), Browsable(true), DevCoBrowsable(true), Description("Specifies whether Bar can be undocked.")]
        public bool CanUndock { get; set; }

        [Description("Specifes whether end-user can tear-off (deattach) the tabs on dockable window."), DefaultValue(true), Browsable(false), DevCoBrowsable(true), Category("Docking")]
        public bool CanTearOffTabs { get; set; }

        [DevCoBrowsable(true), Description("Specifes whether end-user can reorder the tabs on dockable window."), DefaultValue(true), Category("Docking"), Browsable(true)]
        public bool CanReorderTabs { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Docking"), DefaultValue(true), Description("Indicates whether bar or DockContainerItem that is torn-off this bar can be docked as tab to another bar.")]
        public bool CanDockTab { get; set; }

        [Description("Indicates whether dock bar can be moved by dragging its caption using the mouse."), DefaultValue(true), Category("Docking")]
        public bool CanMove { get; set; }

        [DevCoBrowsable(true), Description("Determines whether bar can be docked to the top edge of container."), Browsable(true), DefaultValue(true), Category("Docking")]
        public bool CanDockTop { get; set; }

        [DefaultValue(true), Description("Determines whether bar can be docked to the bottom edge of container."), Category("Docking"), Browsable(true), DevCoBrowsable(true)]
        public bool CanDockBottom { get; set; }

        [Browsable(true), DefaultValue(true), Description("Determines whether bar can be docked to the left edge of container."), DevCoBrowsable(true), Category("Docking")]
        public bool CanDockLeft { get; set; }

        [DefaultValue(true), Category("Docking"), Description("Determines whether bar can be docked to the right edge of container."), Browsable(true), DevCoBrowsable(true)]
        public bool CanDockRight { get; set; }

        [Category("Docking"), Browsable(true), DefaultValue(false), Description("Specifies whether Bar can be docked as document.")]
        public bool CanDockDocument { get; set; }

        [DefaultValue(false), Browsable(false), Description("Specifies whether Bar will stretch to always fill the space in dock site."), Category("Layout")]
        public bool Stretch { get; set; }

        [Browsable(true), Description("Gets or sets whether gray-scale algorithm is used to create automatic gray-scale images."), DefaultValue(true), Category("Appearance")]
        public bool DisabledImagesGrayScale { get; set; }

        [Browsable(false), Description("Indicates the distance from the far left/top side of the docking site.."), DefaultValue(0), Category("Docking"), DevCoBrowsable(true)]
        public int DockOffset { get; set; }

        [Description("Indicates the docking line."), Browsable(false), DefaultValue(0), DevCoBrowsable(true), Category("Docking")]
        public int DockLine { get; set; }

        [DevCoBrowsable(true), Category("Docking"), Description("Gets or sets the dock tab alignment."), DefaultValue(3), Browsable(true)]
        public eTabStripAlignment DockTabAlignment { get; set; }

        [Category("Docking"), DefaultValue(false), Description("Indicates whether selected dock tab is closed when Bar caption close button is pressed. Default value is false which indicates that whole bar will be hidden when bars close button is pressed."), Browsable(true)]
        public bool CloseSingleTab { get; set; }

        [DefaultValue(false), Description("Indicates whether close button is displayed on each dock tab that allows closing of the tab."), Browsable(true), Category("Docking")]
        public bool DockTabCloseButtonVisible { get; set; }

        [Browsable(true), DevCoBrowsable(true), Description("Indicates whether tab that shows all dock containers on the bar is visible all the time."), DefaultValue(false), Category("Docking")]
        public virtual bool AlwaysDisplayDockTab { get; set; }

        [DevCoBrowsable(true), Category("Docking"), Description("Indicates whether bar is locked to prevent docking below it. Applies to undockable bars only."), DefaultValue(false), Browsable(false)]
        public bool LockDockPosition { get; set; }

        [DefaultValue(0), Browsable(true), DevCoBrowsable(false)]
        public eOrientation DockOrientation { get; set; }

        [Browsable(false)]
        public bool Docked { get; }

        [Browsable(false)]
        public Control DockedSite { get; }

        internal eDockSide LastDockSide { get; set; }

        [Category("Docking"), Browsable(false), DevCoBrowsable(true), Description("Indicates the dock side for the Bar.")]
        public eDockSide DockSide { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DevCoBrowsable(false), Description("Indicates the inital floating location.")]
        public Point InitalFloatLocation { get; set; }

        [DevCoBrowsable(true), Description("Indicates whether Tooltips are shown on Bar and it's sub-items."), Browsable(true), DefaultValue(true), Category("Run-time Behavior")]
        public bool ShowToolTips { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public bool DesignerSelection { get; set; }

        bool IOwner.DesignMode { get; }

        [DevCoBrowsable(false), Description("Indicates whether accelerator letters for menu or toolbar commands are underlined regardless of current Windows settings."), Browsable(true), DefaultValue(false), Category("Run-time Behavior")]
        public bool AlwaysDisplayKeyAccelerators { get; set; }

        Form IOwner.ParentForm { get; set; }

        Form IOwner.ActiveMdiChild { get; }

        [Category("Data"), DefaultValue((string) null), Description("ImageList for images used on Items. Images specified here will always be used on menu-items and are by default used on all Bars."), Browsable(true), DevCoBrowsable(false)]
        public ImageList Images { get; set; }

        [Category("Data"), Description("ImageList for medium-sized images used on Items."), DefaultValue((string) null), Browsable(true)]
        public ImageList ImagesMedium { get; set; }

        [Description("ImageList for large-sized images used on Items."), Category("Data"), Browsable(true), DefaultValue((string) null)]
        public ImageList ImagesLarge { get; set; }

        IBarItemDesigner IBarDesignerServices.Designer { get; set; }

        bool IOwner.ShowResetButton { get; set; }

        bool IOwner.ShowShortcutKeysInToolTips { get; set; }

        BaseItem IOwner.DragItem { get; }

        bool IOwner.DragInProgress { get; }

        [DefaultValue(false), Browsable(false), Description("Gets or sets whether hooks are used for internal DotNetBar system functionality. Using hooks is recommended only if DotNetBar is used in hybrid environments like Visual Studio designers or IE."), Category("Behavior")]
        public bool UseHook { get; set; }

        bool IOwnerMenuSupport.PersonalizedAllVisible { get; set; }

        bool IOwnerMenuSupport.ShowFullMenusOnHover { get; set; }

        bool IOwnerMenuSupport.AlwaysShowFullMenus { get; set; }

        bool IOwnerMenuSupport.ShowPopupShadow { get; }

        eMenuDropShadow IOwnerMenuSupport.MenuDropShadow { get; set; }

        ePopupAnimation IOwnerMenuSupport.PopupAnimation { get; set; }

        bool IOwnerMenuSupport.AlphaBlendShadow { get; set; }

        internal bool IgnoreSysKeyUp { get; set; }

        internal bool EatSysKeyUp { get; set; }

        bool IMessageHandlerClient.IsModal { get; }

        private bool IsHandlingShortcuts { get; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether mnemonic keys, accelerator keys, which are set through item Text property used ampersand character are processed by control.")]
        public bool ProcessMnemonics { get; set; }

        bool IDockInfo.CanDockTop { get; }

        bool IDockInfo.CanDockBottom { get; }

        bool IDockInfo.CanDockLeft { get; }

        bool IDockInfo.CanDockRight { get; }

        bool IDockInfo.CanDockDocument { get; }

        bool IDockInfo.Stretch { get; set; }

        int IDockInfo.DockOffset { get; set; }

        int IDockInfo.DockLine { get; set; }

        eOrientation IDockInfo.DockOrientation { get; set; }

        bool IDockInfo.Docked { get; }

        Control IDockInfo.DockedSite { get; }

        eDockSide IDockInfo.DockSide { get; set; }

        bool IDockInfo.LockDockPosition { get; set; }

        public class BarAccessibleObject : Control.ControlAccessibleObject
        {
            private Bar m_Owner;

            public BarAccessibleObject(Bar owner);
            internal void GenerateEvent(BaseItem sender, AccessibleEvents e);
            public override AccessibleObject GetChild(int iIndex);
            public override int GetChildCount();
            public override AccessibleObject Navigate(AccessibleNavigation navdir);

            public override AccessibleRole Role { get; }

            public override AccessibleObject Parent { get; }

            public override Rectangle Bounds { get; }

            public override AccessibleStates State { get; }
        }

        private class System_Buttons
        {
            private EventHandler MouseOverCloseChanged;
            private EventHandler MouseOverCustomizeChanged;
            private EventHandler MouseOverAutoHideChanged;
            private EventHandler MouseDownCloseChanged;
            private EventHandler MouseDownCustomizeChanged;
            private EventHandler MouseDownAutoHideChanged;
            private EventHandler MouseOverCaptionChanged;
            private EventHandler MouseDownCaptionChanged;
            public Rectangle CloseButtonRect;
            public Rectangle CustomizeButtonRect;
            public Rectangle AutoHideButtonRect;
            public Rectangle CaptionButtonRect;
            public Size ButtonSize;
            private bool m_MouseOverClose;
            private bool m_MouseOverCustomize;
            private bool m_MouseDownClose;
            private bool m_MouseDownCustomize;
            private bool m_MouseOverAutoHide;
            private bool m_MouseDownAutoHide;
            private bool m_MouseOverCaption;
            private bool m_MouseDownCaption;

            public event EventHandler MouseDownAutoHideChanged;

            public event EventHandler MouseDownCaptionChanged;

            public event EventHandler MouseDownCloseChanged;

            public event EventHandler MouseDownCustomizeChanged;

            public event EventHandler MouseOverAutoHideChanged;

            public event EventHandler MouseOverCaptionChanged;

            public event EventHandler MouseOverCloseChanged;

            public event EventHandler MouseOverCustomizeChanged;

            public System_Buttons(Rectangle closerect, Rectangle custrect, bool mouseoverclose, bool mouseovercustomize, bool mousednclose, bool mousedncust);

            public bool MouseOverClose { get; set; }

            public bool MouseOverCaption { get; set; }

            public bool MouseOverCustomize { get; set; }

            public bool MouseDownClose { get; set; }

            public bool MouseDownCaption { get; set; }

            public bool MouseDownCustomize { get; set; }

            public bool MouseOverAutoHide { get; set; }

            public bool MouseDownAutoHide { get; set; }
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ThemeMargin
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public bool IsEmpty { get; }
        }
    }
}

