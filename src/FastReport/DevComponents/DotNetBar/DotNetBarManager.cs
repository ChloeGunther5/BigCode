namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using System.Xml;

    [ToolboxBitmap(typeof(DotNetBarManager), "DotNetBarManager.ico"), ToolboxItem(true), DefaultEvent("ItemClick"), Designer("FastReport.DevComponents.DotNetBar.Design.DotNetBarManagerDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ComVisible(false)]
    public class DotNetBarManager : Component, IExtenderProvider, IOwnerItemEvents, IOwnerMenuSupport, IOwner, IOwnerBarSupport, IOwnerAutoHideSupport, IMessageHandlerClient, IOwnerLocalize, ICustomSerialization
    {
        private BarStateChangedEventHandler BarStateChanged;
        private ActiveDockContainerChangedEventHandler ActiveDockContainerChanged;
        private DotNetBarManager.CustomizeContextMenuEventHandler CustomizeContextMenu;
        private EventHandler ItemClick;
        private MouseEventHandler ItemDoubleClick;
        private EventHandler PopupContainerLoad;
        private EventHandler PopupContainerUnload;
        private DotNetBarManager.PopupOpenEventHandler PopupOpen;
        private EventHandler PopupClose;
        private EventHandler PopupShowing;
        private EventHandler ExpandedChange;
        private EventHandler BarDock;
        private EventHandler BarUndock;
        private EventHandler BeforeDockTabDisplay;
        private EventHandler AutoHideChanged;
        private MouseEventHandler MouseDown;
        private MouseEventHandler MouseUp;
        private EventHandler MouseEnter;
        private EventHandler MouseLeave;
        private MouseEventHandler MouseMove;
        private EventHandler MouseHover;
        private EventHandler LostFocus;
        private EventHandler GotFocus;
        private EventHandler UserCustomize;
        private EventHandler DefinitionLoaded;
        private EventHandler ResetDefinition;
        private DotNetBarManager.ItemRemovedEventHandler ItemRemoved;
        private EventHandler ItemAdded;
        private EventHandler ContainerLoadControl;
        private EventHandler ItemTextChanged;
        private EventHandler EnterCustomize;
        private EventHandler ExitCustomize;
        private ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlSerialize;
        private ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlDeserialize;
        private DotNetBarManager.DockTabChangeEventHandler DockTabChange;
        private DotNetBarManager.BarClosingEventHandler BarClosing;
        private DotNetBarManager.AutoHideDisplayEventHandler AutoHideDisplay;
        private EventHandler CustomizeStartItemDrag;
        private EventHandler BarTearOff;
        private DotNetBarManager.LocalizeStringEventHandler LocalizeString;
        private OptionGroupChangingEventHandler OptionGroupChanging;
        private EventHandler ToolTipShowing;
        private EndUserCustomizeEventHandler EndUserCustomize;
        private DockTabClosingEventHandler DockTabClosing;
        private DockTabClosingEventHandler DockTabClosed;
        private SerializeItemEventHandler SerializeItem;
        private SerializeItemEventHandler DeserializeItem;
        private EventHandler TextBoxItemTextChanged;
        private EventHandler ColorPickerSelectedColorChanged;
        private EventHandler ButtonCheckedChanged;
        private static Hashtable m_MdiChildParentHandlers;
        private License m_License;
        private DockSite m_TopDockSite;
        private DockSite m_BottomDockSite;
        private DockSite m_LeftDockSite;
        private DockSite m_RightDockSite;
        private DockSite m_FillDockSite;
        private DockSite m_ToolbarTopDockSite;
        private DockSite m_ToolbarBottomDockSite;
        private DockSite m_ToolbarLeftDockSite;
        private DockSite m_ToolbarRightDockSite;
        private FastReport.DevComponents.DotNetBar.Bars m_Bars;
        private ArrayList m_WereVisible;
        private FastReport.DevComponents.DotNetBar.Items m_Items;
        private Hashtable m_ShortcutTable;
        private bool m_FilterInstalled;
        private frmCustomize m_frmCustomize;
        private ArrayList m_DisabledControls;
        private BaseItem m_FocusItem;
        private BaseItem m_ExpandedItem;
        private ArrayList m_RegisteredPopups;
        private MDIClientMsgHandler m_MdiHandler;
        private Form m_ActiveMdiChild;
        private bool m_MdiChildMaximized;
        private bool m_IgnoreSysKeyUp;
        private bool m_EatSysKeyUp;
        private ImageList m_ImageList;
        private ImageList m_ImageListMedium;
        private ImageList m_ImageListLarge;
        private DotNetBarStreamer m_BarStreamer;
        private Form m_ParentForm;
        private bool m_Disposed;
        private bool m_ParentActivated;
        private bool m_PersonalizedAllVisible;
        private Timer m_ClickTimer;
        private BaseItem m_ClickRepeatItem;
        private bool m_ShowCustomizeContextMenu;
        private PopupItem m_ContextMenu;
        private ContextMenusCollection m_ContextMenus;
        private eMenuDropShadow m_MenuDropShadow;
        private bool m_AlphaBlendShadow;
        private bool m_UseHook;
        private Hook m_Hook;
        private bool m_ShowResetButton;
        private bool m_AlwaysShowFullMenus;
        private bool m_ShowFullMenusOnHover;
        private bool m_ShowToolTips;
        private bool m_ShowShortcutKeysInToolTips;
        private ePopupAnimation m_PopupAnimation;
        private Hashtable m_ContextExMenus;
        private Hashtable m_ContextExHandlers;
        private bool m_AllowUserBarCustomize;
        private bool m_EventControlAdded;
        private bool m_MdiChildActivateHandled;
        private bool m_MdiClientHandleCreatedHandled;
        private bool m_UseCustomCustomizeDialog;
        private bool m_MdiSystemItemVisible;
        private bool m_DispatchShortcuts;
        private ShortcutsCollection m_AutoDispatchShortcuts;
        private AutoHidePanel m_LeftAutoHidePanel;
        private AutoHidePanel m_RightAutoHidePanel;
        private AutoHidePanel m_TopAutoHidePanel;
        private AutoHidePanel m_BottomAutoHidePanel;
        private bool m_SuspendLayout;
        private string m_DefinitionName;
        private bool m_DefinitionLoaded;
        private bool m_IgnoreF10Key;
        private bool m_ThemeAware;
        private eDotNetBarStyle m_Style;
        private bool m_DefinitionCodeSerialize;
        private Bar m_FocusedBar;
        private Control m_ParentUserControl;
        private bool m_DockingHints;
        internal bool IgnoreLoadedControlDispose;
        private bool m_AlwaysDisplayKeyAccelerators;
        private bool m_EnableFullSizeDock;
        private bool m_LoadingDefinition;
        private bool m_LoadingLayout;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private bool m_UseGlobalColorScheme;
        private bool m_ApplyDocumentBarStyle;
        private bool m_HideMdiSystemMenu;
        private bool m_IncludeDockDocumentsInDefinition;
        private Size m_MinimumClientSize;
        private ContextMenuBar m_GlobalContextMenuBar;
        private string m_LicenseKey;
        private bool _EnableDockCtrlTabKey;
        private DockContainerItem _ActiveDockContainerItem;
        private bool m_DisposeGCCollect;
        private DockingHint m_DockingHintLeft;
        private DockingHint m_DockingHintRight;
        private DockingHint m_DockingHintTop;
        private DockingHint m_DockingHintBottom;
        private DockingHint m_DockingHintMiddle;
        private bool m_DockingHintSetup;
        private bool m_ClosingHints;
        private bool m_DisabledImagesGrayScale;
        private bool m_AutoCreatedCategories;
        private bool m_Customizing;
        private Timer _DelayCheckTimer;
        private bool _ActivateOnLayoutLoad;

        [Description("Occurs when focused (active) DockContainerItem has changed. You can use ActiveDockContainerItem property to get reference to currently focused DockContainerItem.")]
        public event ActiveDockContainerChangedEventHandler ActiveDockContainerChanged;

        [Description("Occurs when Bar auto-hide state has changed."), Category("Bar")]
        public event EventHandler AutoHideChanged;

        [Category("Bar"), Description("Occurs when Bar in auto-hide state is about to be displayed.")]
        public event DotNetBarManager.AutoHideDisplayEventHandler AutoHideDisplay;

        [Category("Bar"), Description("Occurs when Bar is about to be closed as a result of user clicking the Close button on the bar.")]
        public event DotNetBarManager.BarClosingEventHandler BarClosing;

        [Category("Bar"), Description("Occurs when Bar is docked.")]
        public event EventHandler BarDock;

        [Description("Occurs after bar registered with DotNetBarManager state has changed, like selected dock tab has changed, bar has closed, bar has been docked or undocked etc.")]
        public event BarStateChangedEventHandler BarStateChanged;

        [Description("Occurs when users Tears-off the Tab from the Bar and new Bar is created as result of that action.")]
        public event EventHandler BarTearOff;

        [Description("Occurs when Bar is Undocked."), Category("Bar")]
        public event EventHandler BarUndock;

        [Category("Bar"), Description("Occurs before dock tab is displayed.")]
        public event EventHandler BeforeDockTabDisplay;

        public event EventHandler ButtonCheckedChanged;

        [Description("Occurs when color is choosen from drop-down color picker or from Custom Colors dialog box.")]
        public event EventHandler ColorPickerSelectedColorChanged;

        public event ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlDeserialize;

        public event ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlSerialize;

        [Description("Occurs when ControlContainerControl is created and contained control is needed."), Category("Item")]
        public event EventHandler ContainerLoadControl;

        [Description("Occurs just before customize popup menu is shown."), Category("Item")]
        public event DotNetBarManager.CustomizeContextMenuEventHandler CustomizeContextMenu;

        [Description("Occurs when user start to drag item when customize dialog is open.")]
        public event EventHandler CustomizeStartItemDrag;

        [Description("Occurs after DotNetBar definition is loaded."), Category("General")]
        public event EventHandler DefinitionLoaded;

        public event SerializeItemEventHandler DeserializeItem;

        [Category("Bar"), Description("Occurs when current Dock tab has changed.")]
        public event DotNetBarManager.DockTabChangeEventHandler DockTabChange;

        [Description("Occurs on dockable bars after DockContainerItem is closed. This event cannot be cancelled.")]
        public event DockTabClosingEventHandler DockTabClosed;

        [Description("Occurs on dockable bars when end-user attempts to close the individual DockContainerItem objects using system buttons on dock tab.")]
        public event DockTabClosingEventHandler DockTabClosing;

        public event EndUserCustomizeEventHandler EndUserCustomize;

        [Category("General"), Description("Occurs when Customize Dialog is about to be shown.")]
        public event EventHandler EnterCustomize;

        [Category("General"), Description("Occurs when Customize Dialog is closed.")]
        public event EventHandler ExitCustomize;

        [Description("Occurs when Item Expanded property has changed."), Category("Item")]
        public event EventHandler ExpandedChange;

        [Category("Item"), Description("Occurs when item receives input focus.")]
        public event EventHandler GotFocus;

        [Description("Occurs after an Item has been added to the SubItemsCollection."), Category("Item")]
        public event EventHandler ItemAdded;

        [Description("Occurs when Item is clicked."), Category("Item")]
        public event EventHandler ItemClick;

        [Description("Occurs when Item is double-clicked.")]
        public event MouseEventHandler ItemDoubleClick;

        [Category("Item"), Description("Occurs after an Item is removed from SubItemsCollection.")]
        public event DotNetBarManager.ItemRemovedEventHandler ItemRemoved;

        [Description("Occurs when Text property of an Item has changed."), Category("Item")]
        public event EventHandler ItemTextChanged;

        public event DotNetBarManager.LocalizeStringEventHandler LocalizeString;

        [Category("Item"), Description("Occurs when item loses input focus.")]
        public event EventHandler LostFocus;

        [Description("Occurs when mouse button is pressed."), Category("Item")]
        public event MouseEventHandler MouseDown;

        [Category("Item"), Description("Occurs when mouse enters the item.")]
        public event EventHandler MouseEnter;

        [Category("Item"), Description("Occurs when mouse remains still inside an item for an amount of time.")]
        public event EventHandler MouseHover;

        [Description("Occurs when mouse leaves the item."), Category("Item")]
        public event EventHandler MouseLeave;

        [Description("Occurs when mouse moves over the item."), Category("Item")]
        public event MouseEventHandler MouseMove;

        [Description("Occurs when mouse button is released."), Category("Item")]
        public event MouseEventHandler MouseUp;

        public event OptionGroupChangingEventHandler OptionGroupChanging;

        [Category("Item"), Description("Occurs when popup item is closing.")]
        public event EventHandler PopupClose;

        [Description("Occurs when popup of type container is loading."), Category("Item")]
        public event EventHandler PopupContainerLoad;

        [Description("Occurs when popup of type container is unloading."), Category("Item")]
        public event EventHandler PopupContainerUnload;

        [Category("Item"), Description("Occurs when popup item is about to open.")]
        public event DotNetBarManager.PopupOpenEventHandler PopupOpen;

        [Description("Occurs just before popup window is shown."), Category("Item")]
        public event EventHandler PopupShowing;

        [Description("Occurs when users wants to reset the DotNetBar to default state."), Category("General")]
        public event EventHandler ResetDefinition;

        public event SerializeItemEventHandler SerializeItem;

        public event EventHandler TextBoxItemTextChanged;

        public event EventHandler ToolTipShowing;

        [Description("Occurs when user changes the item position, removes the item, adds new item or creates new bar."), Category("Item")]
        public event EventHandler UserCustomize;

        static DotNetBarManager();
        public DotNetBarManager();
        public DotNetBarManager(IContainer cont);
        internal DotNetBarManager(IContainer cont, bool dnbe);
        private void AutoCategorizeItem(BaseItem item);
        private void BarStreamLoad();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void BarStreamLoad(bool bForceLoad);
        public void BeginModalDisplay();
        private bool CanDockToBar(IDockInfo barDockInfo, Bar referenceBar);
        private void ClickTimerTick(object sender, EventArgs e);
        private void CloseDockingHints();
        private void ClosePopups();
        public void Customize();
        [Browsable(false)]
        public void CustomizeClosing();
        private void CustomizeItemClick(object sender, EventArgs e);
        private void DelayCheckMaximizedState();
        private void DelayCheckTimerTick(object sender, EventArgs e);
        private void DestroyAutoHidePanels();
        protected override void Dispose(bool disposing);
        public void Dock(Bar barToDock, eDockSide side);
        public void Dock(DockContainerItem itemToDock, eDockSide side);
        public void Dock(Bar barToDock, Bar referenceBar, eDockSide dockToReferenceBarSide);
        public void Dock(DockContainerItem itemToDock, Bar referenceBar, eDockSide dockToReferenceBarSide);
        private void Dock(DockContainerItem itemToDock, Bar referenceBar, eDockSide dockToReferenceBarSide, Point initialFloatLocation);
        private bool DockingHintHandler(ref DockSiteInfo dockInfo, IDockInfo barDockInfo, int x, int y);
        private void DockSiteParentChanged(object sender, EventArgs e);
        public void EndModalDisplay();
        void ICustomSerialization.InvokeDeserializeItem(SerializeItemEventArgs e);
        void ICustomSerialization.InvokeSerializeItem(SerializeItemEventArgs e);
        bool IMessageHandlerClient.OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnMouseMove(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        void IOwner.AddShortcutsFromItem(BaseItem objItem);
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
        void IOwner.StartItemDrag(BaseItem objItem);
        void IOwnerBarSupport.AddShortcutsFromBar(Bar bar);
        void IOwnerBarSupport.BarContextMenu(Control bar, MouseEventArgs e);
        void IOwnerBarSupport.DockComplete();
        DockSiteInfo IOwnerBarSupport.GetDockInfo(IDockInfo pDock, int x, int y);
        void IOwnerBarSupport.InvokeAutoHideChanged(Bar bar, EventArgs e);
        void IOwnerBarSupport.InvokeAutoHideDisplay(Bar bar, AutoHideDisplayEventArgs e);
        void IOwnerBarSupport.InvokeBarClosing(Bar bar, BarClosingEventArgs e);
        void IOwnerBarSupport.InvokeBarDock(Bar bar, EventArgs e);
        void IOwnerBarSupport.InvokeBarTearOff(Bar bar, EventArgs e);
        void IOwnerBarSupport.InvokeBarUndock(Bar bar, EventArgs e);
        void IOwnerBarSupport.InvokeBeforeDockTabDisplay(BaseItem item, EventArgs e);
        void IOwnerBarSupport.InvokeDockTabChange(Bar bar, DockTabChangeEventArgs e);
        void IOwnerBarSupport.RemoveShortcutsFromBar(Bar bar);
        void IOwnerItemEvents.InvokeCheckedChanged(ButtonItem item, EventArgs e);
        void IOwnerItemEvents.InvokeContainerControlDeserialize(BaseItem item, ControlContainerSerializationEventArgs e);
        void IOwnerItemEvents.InvokeContainerControlSerialize(BaseItem item, ControlContainerSerializationEventArgs e);
        void IOwnerItemEvents.InvokeContainerLoadControl(BaseItem item, EventArgs e);
        void IOwnerItemEvents.InvokeExpandedChange(BaseItem item, EventArgs e);
        void IOwnerItemEvents.InvokeGotFocus(BaseItem item, EventArgs e);
        void IOwnerItemEvents.InvokeItemAdded(BaseItem item, EventArgs e);
        void IOwnerItemEvents.InvokeItemClick(BaseItem objItem);
        void IOwnerItemEvents.InvokeItemDoubleClick(BaseItem objItem, MouseEventArgs e);
        void IOwnerItemEvents.InvokeItemRemoved(BaseItem item, BaseItem parent);
        void IOwnerItemEvents.InvokeItemTextChanged(BaseItem item, EventArgs e);
        void IOwnerItemEvents.InvokeLostFocus(BaseItem item, EventArgs e);
        void IOwnerItemEvents.InvokeMouseDown(BaseItem item, MouseEventArgs e);
        void IOwnerItemEvents.InvokeMouseEnter(BaseItem item, EventArgs e);
        void IOwnerItemEvents.InvokeMouseHover(BaseItem item, EventArgs e);
        void IOwnerItemEvents.InvokeMouseLeave(BaseItem item, EventArgs e);
        void IOwnerItemEvents.InvokeMouseMove(BaseItem item, MouseEventArgs e);
        void IOwnerItemEvents.InvokeMouseUp(BaseItem item, MouseEventArgs e);
        void IOwnerItemEvents.InvokeOptionGroupChanging(BaseItem item, OptionGroupChangingEventArgs e);
        void IOwnerItemEvents.InvokeToolTipShowing(object item, EventArgs e);
        void IOwnerLocalize.InvokeLocalizeString(LocalizeEventArgs e);
        void IOwnerMenuSupport.ClosePopups();
        void IOwnerMenuSupport.InvokePopupClose(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.InvokePopupContainerLoad(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.InvokePopupContainerUnload(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.InvokePopupOpen(PopupItem item, PopupOpenEventArgs e);
        void IOwnerMenuSupport.InvokePopupShowing(PopupItem item, EventArgs e);
        bool IOwnerMenuSupport.RelayMouseHover();
        public void Float(Bar barToFloat);
        public void Float(DockContainerItem itemToFloat);
        public void Float(Bar barToFloat, Point initialFloatingLocation);
        public void Float(DockContainerItem itemToFloat, Point initialFloatLocation);
        public void ForceDefinitionLoad();
        public string GetContextMenuEx(Control control);
        internal bool GetDesignMode();
        private Hashtable GetDockControls();
        private string GetDockSitesZOrder();
        private DocumentDockUIManager GetDocumentUIManager(eDockSide side);
        private eDotNetBarStyle GetEffectiveStyle();
        public BaseItem GetItem(string ItemName);
        public BaseItem GetItem(string ItemName, bool FullSearch);
        [Browsable(false)]
        public Bar GetItemBar(BaseItem item);
        public ArrayList GetItems(string ItemName);
        public ArrayList GetItems(string ItemName, bool FullSearch);
        public ArrayList GetItems(string itemName, Type itemType);
        public ArrayList GetItems(string itemName, Type itemType, bool fullSearch);
        public ArrayList GetItems(string itemName, Type itemType, bool fullSearch, bool useGlobalName);
        private Bar GetMenuBar();
        private BaseItem GetSubItemByName(BaseItem objParent, string ItemName);
        private void GetSubItemsByName(BaseItem objParent, string ItemName, ArrayList list);
        private void GetSubItemsByNameAndType(BaseItem objParent, string ItemName, ArrayList list, Type itemType);
        private void ImageListDisposed(object sender, EventArgs e);
        private void InitializeComponent(IContainer cont);
        internal void InternalDockContainerActivated(DockContainerItem item);
        internal void InternalDockContainerDeactivated(DockContainerItem item);
        internal void InvokeColorPickerSelectedColorChanged(ColorPickerDropDown d);
        internal void InvokeDockTabClosed(Bar bar, DockTabClosingEventArgs e);
        internal void InvokeDockTabClosing(Bar bar, DockTabClosingEventArgs e);
        internal void InvokeOnBarStateChanged(BarStateChangedEventArgs e);
        internal void InvokeTextBoxItemTextChanged(TextBoxItem ti);
        internal bool IsDesignTime();
        internal bool IsHandleOwnedByPopup(IntPtr handle);
        internal static bool IsManagerRegistered(IOwner manager, Form parentForm);
        public void LoadDefinition(string FileName);
        internal void LoadDefinition(XmlDocument xmlDoc);
        public void LoadLayout(string FileName);
        internal void LoadLayout(XmlDocument xmlDoc);
        public void MdiChildActivated();
        private void MdiClientHandleCreates(object sender, EventArgs e);
        protected virtual void OnActiveDockContainerChanged(ActiveDockContainerChangedEventArgs e);
        private void OnApplicationActivateInternal();
        private void OnApplicationDeactivateInternal();
        protected virtual void OnBarStateChanged(BarStateChangedEventArgs e);
        internal void OnCustomizeContextMenu(object Sender, ButtonItem Parent);
        protected virtual void OnItemDoubleClick(BaseItem objItem, MouseEventArgs e);
        private void OnMdiChildActivate(object sender, EventArgs e);
        private void OnMdiChildResize(object sender, EventArgs e);
        private void OnMdiChildVisibleChanged(object sender, EventArgs e);
        private void OnMdiSetMenu(object sender, EventArgs e);
        private void OnParentChanged();
        private void ParentActivated(object sender, EventArgs e);
        private void ParentControlAdded(object sender, ControlEventArgs e);
        private void ParentDeactivate(object sender, EventArgs e);
        private void ParentHandleCreated(object sender, EventArgs e);
        private void ParentHandleDestroyed(object sender, EventArgs e);
        private void ParentLoad(object sender, EventArgs e);
        private void ParentResize(object sender, EventArgs e);
        private void ParentUserControlParentChanged(object sender, EventArgs e);
        private void ParentVisibleChanged(object sender, EventArgs e);
        private void ProcessDelayedCommands();
        private bool ProcessShortcut(eShortcut key);
        internal static void RegisterOwnerParentMsgHandler(IOwner owner, Form parentForm);
        internal static void RegisterParentMsgHandler(IOwner manager, Form parentForm);
        public void RegisterPopup(PopupItem objPopup);
        internal static void RelayApplicationActivate(bool bActivate);
        private void ReleaseParentFormHooks();
        public void RemoveBar(Bar bar);
        private void RescanCategories();
        public void ResetColorScheme();
        private void ResetItemUsageData(BaseItem item);
        public void ResetUsageData();
        private void RestoreDockSiteZOrder(string s);
        public void SaveDefinition(string FileName);
        internal void SaveDefinition(XmlDocument xmlDoc);
        public void SaveLayout(string FileName);
        internal void SaveLayout(XmlDocument xmlDoc);
        private void SerializeDockSite(DockSite site, XmlElement xmlBars);
        private void SerializeDockSiteLayout(DockSite site, XmlElement xmlBars);
        public void SetContextMenuEx(Control control, string value);
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDesignMode(bool designmode);
        internal void SetFloatingBarVisible(bool bVisible);
        private void SetupClientMsgHandler(MdiClient client);
        private void SetupDockingHintWindows(Bar barMouseOver, IDockInfo barDockInfo);
        private void SetupMdiHandler(MdiClient client);
        private void SetupParentUserControl();
        [DevCoBrowsable(false), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBars();
        protected bool ShouldSerializeBarStream();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColorScheme();
        public bool ShouldSerializeMinimumClientSize();
        bool IExtenderProvider.CanExtend(object target);
        internal static void UnRegisterOwnerParentMsgHandler(IOwner owner, Form parentForm);
        internal static void UnRegisterParentMsgHandler(IOwner manager, Form parentForm);
        public void UnregisterPopup(PopupItem objPopup);

        [Browsable(false), DefaultValue("")]
        public string LicenseKey { get; set; }

        [Description("Indicates whether Ctrl+Tab keys cycles the currently selected dock tab"), DefaultValue(true), Category("Behavior")]
        public bool EnableDockCtrlTabKey { get; set; }

        [Category("Data"), DefaultValue((string) null), Description("Indicates Context menu bar associated with the DotNetBarManager which is used as part of Global Items feature.")]
        public ContextMenuBar GlobalContextMenuBar { get; set; }

        [Description("Gets or sets the form DotNetBarManager is attached to."), Browsable(true), Category("Data")]
        public Form ParentForm { get; set; }

        [Browsable(false), DefaultValue((string) null)]
        public Control ParentUserControl { get; set; }

        [Browsable(false)]
        public DockContainerItem ActiveDockContainerItem { get; }

        private bool IsPopupProviderOnly { get; }

        ArrayList IOwnerBarSupport.WereVisible { get; }

        [Browsable(false)]
        public bool IsDisposed { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool DisposeGCCollect { get; set; }

        [Browsable(true), Description("Indicates minimum client size that docking windows will try to maintain for the client area (not occupied by dock windows)."), Category("Docking")]
        public Size MinimumClientSize { get; set; }

        [Description("Indicates whether DotNetBar provides docking hints for easy docking of bars."), Obsolete, Browsable(false), DefaultValue(true), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Category("Docking")]
        public bool DockingHintsEnabled { get; set; }

        [Browsable(true), Description("Indicates whether user can control how first bar is docked when using docking hints."), DefaultValue(true), Category("Docking")]
        public bool EnableFullSizeDock { get; set; }

        [Browsable(true), Category("Docking"), Description(""), DefaultValue(true)]
        public bool ApplyDocumentBarStyle { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(false)]
        public FastReport.DevComponents.DotNetBar.Bars Bars { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string DefinitionName { get; set; }

        [Browsable(false), DevCoBrowsable(false)]
        public bool IsDefinitionLoaded { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Browsable(false)]
        public DotNetBarStreamer BarStream { get; set; }

        [Browsable(false)]
        public FastReport.DevComponents.DotNetBar.Items Items { get; }

        [Obsolete("ContextMenus on DotNetBarManager is removed. Use ContextMenuBar control instead."), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ContextMenusCollection ContextMenus { get; }

        private bool IsDocumentDockingEnabled { get; }

        [Description("Indicates whether shortucts handled by items are dispatched to the next handler or control."), Browsable(true), DefaultValue(false), Category("Behavior")]
        public bool DispatchShortcuts { get; set; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.ShortcutsDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true), DevCoBrowsable(true), Category("Behavior"), Description("Indicates list of shortcut keys that are automatically dispatched to the control that has focus even if they are handled and used by one of the items."), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ShortcutsConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ShortcutsCollection AutoDispatchShortcuts { get; set; }

        [Browsable(true), DefaultValue(false), Category("Behavior"), Description("Indicates whether Reset buttons is shown that allows end-user to reset the toolbar state.")]
        public bool ShowResetButton { get; set; }

        [Browsable(true), Description("ImageList for images used on Items. Images specified here will always be used on menu-items and are by default used on all Bars."), DefaultValue((string) null), Category("Data")]
        public ImageList Images { get; set; }

        [Category("Data"), Browsable(true), DefaultValue((string) null), Description("ImageList for medium-sized images used on Items.")]
        public ImageList ImagesMedium { get; set; }

        [Browsable(true), Category("Data"), Description("ImageList for large-sized images used on Items."), DefaultValue((string) null)]
        public ImageList ImagesLarge { get; set; }

        [DefaultValue(false), Browsable(false)]
        public bool SuspendLayout { get; set; }

        [Browsable(true), Description("Specifes whether drop shadow is displayed for Menus and pop-up Bars. OfficeXP Style only."), DefaultValue(0), Category("Behavior")]
        public eMenuDropShadow MenuDropShadow { get; set; }

        [Description("Specifes whether to use Alpha-Blending shadows for pop-up items if supported by target OS. Disabling Alpha-Blended shadows can improve performance."), Browsable(true), DefaultValue(true), Category("Behavior")]
        public bool AlphaBlendShadow { get; set; }

        [Browsable(true), Description("Gets or sets whether gray-scale algorithm is used to create automatic gray-scale images."), DefaultValue(true), Category("Appearance")]
        public bool DisabledImagesGrayScale { get; set; }

        [Browsable(true), Category("Behavior"), Description("Gets or sets whether hooks are used for internal DotNetBar system functionality. Using hooks is recommended only if DotNetBar is used in hybrid environments like Visual Studio designers or IE."), DefaultValue(false)]
        public bool UseHook { get; set; }

        bool IOwnerMenuSupport.ShowPopupShadow { get; }

        bool ICustomSerialization.HasSerializeItemHandlers { get; }

        bool ICustomSerialization.HasDeserializeItemHandlers { get; }

        internal bool IsLoadingDefinition { get; }

        [DefaultValue(false), Browsable(false)]
        public bool IncludeDockDocumentsInDefinition { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Definition { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string LayoutDefinition { get; set; }

        [Browsable(false)]
        public bool IsLoadingLayout { get; }

        internal bool IsCustomizing { get; }

        [Description("Specifies that custom customize dialog will be used. Use EnterCustomize event to show your custom dialog box."), Browsable(true), DefaultValue(false), Category("Run-time Behavior")]
        public bool UseCustomCustomizeDialog { get; set; }

        BaseItem IOwner.DragItem { get; }

        bool IOwner.DragInProgress { get; }

        internal Form CustomizeForm { get; }

        [Browsable(false), DefaultValue((string) null)]
        public DockSite ToolbarTopDockSite { get; set; }

        [DefaultValue((string) null), Browsable(false)]
        public DockSite ToolbarBottomDockSite { get; set; }

        [Browsable(false), DefaultValue((string) null)]
        public DockSite ToolbarLeftDockSite { get; set; }

        [Browsable(false), DefaultValue((string) null)]
        public DockSite ToolbarRightDockSite { get; set; }

        [Browsable(false)]
        public DockSite TopDockSite { get; set; }

        [Browsable(false)]
        public DockSite BottomDockSite { get; set; }

        [Browsable(false)]
        public DockSite LeftDockSite { get; set; }

        [Browsable(false)]
        public DockSite RightDockSite { get; set; }

        [DefaultValue((string) null), Browsable(false)]
        public DockSite FillDockSite { get; set; }

        AutoHidePanel IOwnerAutoHideSupport.LeftAutoHidePanel { get; set; }

        bool IOwnerAutoHideSupport.HasLeftAutoHidePanel { get; }

        AutoHidePanel IOwnerAutoHideSupport.RightAutoHidePanel { get; set; }

        bool IOwnerAutoHideSupport.HasRightAutoHidePanel { get; }

        AutoHidePanel IOwnerAutoHideSupport.TopAutoHidePanel { get; set; }

        bool IOwnerAutoHideSupport.HasTopAutoHidePanel { get; }

        AutoHidePanel IOwnerAutoHideSupport.BottomAutoHidePanel { get; set; }

        bool IOwnerAutoHideSupport.HasBottomAutoHidePanel { get; }

        [Description("Specifies whether new bars created are drawn using Themes when running on OS that supports themes like Windows XP."), Browsable(true), DevCoBrowsable(false), DefaultValue(false), Category("Appearance")]
        public virtual bool ThemeAware { get; set; }

        [Browsable(true), Description("Specifies the default visual style of the Bars."), DevCoBrowsable(true), Category("Color Scheme")]
        public eDotNetBarStyle Style { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Editor(typeof(ColorSchemeVSEditor), typeof(UITypeEditor)), Browsable(true), DevCoBrowsable(true), Category("Color Scheme"), Description("Indicates Color Scheme for all bars.")]
        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Color Scheme"), Description("Indicates whether ColorScheme object on DotNetBarManager is used as a default ColorScheme for all bars managed by DotNetBarManager."), DefaultValue(false)]
        public bool UseGlobalColorScheme { get; set; }

        [Browsable(true), DefaultValue(false), Category("Run-time Behavior"), Description("Indicates whether the Personalized menu setting is ignored and full menus are always shown.")]
        public bool AlwaysShowFullMenus { get; set; }

        [DefaultValue(false), Browsable(true), Category("Run-time Behavior"), Description("Indicates whether accelerator letters for menu or toolbar commands are underlined regardless of current Windows settings.")]
        public bool AlwaysDisplayKeyAccelerators { get; set; }

        [Browsable(false)]
        public bool IsThemeActive { get; }

        [Browsable(true), Description("Indicates whether the CustomizeItem (allows toolbar customization) is added for new Bars end users are creating."), DefaultValue(true), Category("Run-time Behavior")]
        public bool AllowUserBarCustomize { get; set; }

        [Description("Indicates whether DotNetBar ignores the F10 key which when pressed sets the focus to menu bar."), Browsable(true), DefaultValue(false), Category("Run-time Behavior")]
        public bool IgnoreF10Key { get; set; }

        [DefaultValue(true), Browsable(true), Category("Run-time Behavior"), Description("Indicates whether the items that are not most recenly used are shown after mouse hovers over the expand button.")]
        public bool ShowFullMenusOnHover { get; set; }

        [Browsable(true), DefaultValue(true), Category("Run-time Behavior"), Description("Indicates whether Tooltips are shown on Bars and menus.")]
        public bool ShowToolTips { get; set; }

        [Browsable(true), DefaultValue(false), Category("Run-time Behavior"), Description("Indicates whether item shortcut is displayed in Tooltips.")]
        public bool ShowShortcutKeysInToolTips { get; set; }

        [Browsable(true), DefaultValue(6), Category("Run-time Behavior"), Description("Specifies the pop-up animation style.")]
        public ePopupAnimation PopupAnimation { get; set; }

        [Description("Specifies whether the MDI system buttons are displayed in menu bar when MDI Child window is maximized."), DefaultValue(true), Category("Run-time Behavior"), Browsable(true)]
        public bool MdiSystemItemVisible { get; set; }

        [Browsable(true), DefaultValue(false), Category("Run-time Behavior"), Description("Indicates whether MDI Child form System Menu is hidden. Default value is false.")]
        public bool HideMdiSystemMenu { get; set; }

        bool IOwner.DesignMode { get; }

        Form IOwner.ActiveMdiChild { get; }

        internal Bar FocusedBar { get; set; }

        bool IMessageHandlerClient.IsModal { get; }

        [Description("Gets or sets whether customize context menu is shown on all bars or dock sites."), DefaultValue(true), Category("Run-time Behavior"), Browsable(true)]
        public bool ShowCustomizeContextMenu { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public bool PersonalizedAllVisible { get; set; }

        [Browsable(false), DefaultValue(true)]
        public bool ActivateOnLayoutLoad { get; set; }

        public delegate void AutoHideDisplayEventHandler(object sender, AutoHideDisplayEventArgs e);

        public delegate void BarClosingEventHandler(object sender, BarClosingEventArgs e);

        public delegate void CustomizeContextMenuEventHandler(object sender, CustomizeContextMenuEventArgs e);

        public delegate void DockTabChangeEventHandler(object sender, DockTabChangeEventArgs e);

        public delegate void ItemRemovedEventHandler(object sender, ItemRemovedEventArgs e);

        public delegate void LocalizeStringEventHandler(object sender, LocalizeEventArgs e);

        public delegate void PopupOpenEventHandler(object sender, PopupOpenEventArgs e);
    }
}

