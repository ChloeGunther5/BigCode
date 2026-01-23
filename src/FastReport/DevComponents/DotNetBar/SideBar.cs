namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using System.Xml;

    [ComVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.SideBarDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true)]
    public class SideBar : Control, IOwnerItemEvents, IOwner, IThemeCache, IMessageHandlerClient, IOwnerMenuSupport, IBarDesignerServices, ICustomSerialization
    {
        private const string INFO_EMPTYSIDEBAR = "Right-click and choose Add New Panel or use Panels collection to create new panels. Right-click to Choose Color Scheme.";
        private EventHandler ButtonCheckedChanged;
        private EventHandler ItemClick;
        private MouseEventHandler ItemDoubleClick;
        private EventHandler PopupContainerLoad;
        private EventHandler PopupContainerUnload;
        private EventHandler PopupOpen;
        private EventHandler PopupClose;
        private EventHandler PopupShowing;
        private EventHandler ExpandedChange;
        private MouseEventHandler EventMouseDown;
        private MouseEventHandler EventMouseUp;
        private EventHandler EventMouseEnter;
        private EventHandler EventMouseLeave;
        private MouseEventHandler EventMouseMove;
        private EventHandler EventMouseHover;
        private EventHandler EventLostFocus;
        private EventHandler EventGotFocus;
        private EventHandler UserCustomize;
        private SideBar.ItemRemovedEventHandler ItemRemoved;
        private EventHandler ItemAdded;
        private EventHandler ContainerLoadControl;
        private EventHandler ItemTextChanged;
        private ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlSerialize;
        private ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlDeserialize;
        private EventHandler DefinitionLoaded;
        private OptionGroupChangingEventHandler OptionGroupChanging;
        private EventHandler ToolTipShowing;
        private SerializeItemEventHandler SerializeItem;
        private SerializeItemEventHandler DeserializeItem;
        private SideBarContainerItem m_ItemContainer;
        private Timer m_ClickTimer;
        private BaseItem m_ClickRepeatItem;
        private BaseItem m_ExpandedItem;
        private BaseItem m_FocusItem;
        private ImageList m_ImageList;
        private ImageList m_ImageListMedium;
        private ImageList m_ImageListLarge;
        private bool m_ShowToolTips;
        private bool m_ShowShortcutKeysInToolTips;
        private Hashtable m_ShortcutTable;
        private eBorderType m_BorderStyle;
        private SideBarPanelItem m_DelayedExpandedPanel;
        private BaseItem m_DragItem;
        private bool m_DragInProgress;
        private Cursor m_MoveCursor;
        private Cursor m_CopyCursor;
        private Cursor m_NACursor;
        private IDesignTimeProvider m_DesignTimeProvider;
        private int m_InsertPosition;
        private bool m_InsertBefore;
        private bool m_AllowUserCustomize;
        private bool m_ThemeAware;
        private ThemeWindow m_ThemeWindow;
        private ThemeRebar m_ThemeRebar;
        private ThemeToolbar m_ThemeToolbar;
        private ThemeHeader m_ThemeHeader;
        private ThemeScrollBar m_ThemeScrollBar;
        private ThemeExplorerBar m_ThemeExplorerBar;
        private ThemeProgress m_ThemeProgress;
        private ThemeButton m_ThemeButton;
        private bool m_UseNativeDragDrop;
        private bool m_AllowExternalDrop;
        private bool m_ExternalDragInProgress;
        private bool m_DragLeft;
        private bool m_DispatchShortcuts;
        private bool m_FilterInstalled;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private eSideBarAppearance m_Appearance;
        private eSideBarColorScheme m_PredefinedColorScheme;
        private bool m_UsingSystemColors;
        private bool m_MenuEventSupport;
        private IBarItemDesigner m_BarDesigner;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode;
        private EventHandler ItemLayoutUpdated;
        private bool m_DisabledImagesGrayScale;
        private ArrayList m_RegisteredPopups;
        private Hook m_Hook;

        public event EventHandler ButtonCheckedChanged;

        public event ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlDeserialize;

        public event ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlSerialize;

        [Description("Occurs when ControlContainerControl is created and contained control is needed.")]
        public event EventHandler ContainerLoadControl;

        [Description("Occurs after DotNetBar definition is loaded.")]
        public event EventHandler DefinitionLoaded;

        public event SerializeItemEventHandler DeserializeItem;

        [Description("Occurs when Item Expanded property has changed.")]
        public event EventHandler ExpandedChange;

        [Description("Occurs when item receives input focus.")]
        public event EventHandler GotFocus;

        [Description("Occurs after an Item has been added to the SubItemsCollection.")]
        public event EventHandler ItemAdded;

        [Description("Occurs when Item is clicked.")]
        public event EventHandler ItemClick;

        [Description("Occurs when Item is double-clicked.")]
        public event MouseEventHandler ItemDoubleClick;

        public event EventHandler ItemLayoutUpdated;

        [Description("Occurs after an Item is removed from SubItemsCollection.")]
        public event SideBar.ItemRemovedEventHandler ItemRemoved;

        [Description("Occurs when Text property of an Item has changed.")]
        public event EventHandler ItemTextChanged;

        [Description("Occurs when item loses input focus.")]
        public event EventHandler LostFocus;

        [Description("Occurs when mouse button is pressed.")]
        public event MouseEventHandler MouseDown;

        [Description("Occurs when mouse enters the item.")]
        public event EventHandler MouseEnter;

        [Description("Occurs when mouse remains still inside an item for an amount of time.")]
        public event EventHandler MouseHover;

        [Description("Occurs when mouse leaves the item.")]
        public event EventHandler MouseLeave;

        [Description("Occurs when mouse moves over the item.")]
        public event MouseEventHandler MouseMove;

        [Description("Occurs when mouse button is released.")]
        public event MouseEventHandler MouseUp;

        public event OptionGroupChangingEventHandler OptionGroupChanging;

        [Description("Occurs when popup item is closing.")]
        public event EventHandler PopupClose;

        [Description("Occurs when popup of type container is loading.")]
        public event EventHandler PopupContainerLoad;

        [Description("Occurs when popup of type container is unloading.")]
        public event EventHandler PopupContainerUnload;

        [Description("Occurs when popup item is about to open.")]
        public event EventHandler PopupOpen;

        [Description("Occurs just before popup window is shown.")]
        public event EventHandler PopupShowing;

        public event SerializeItemEventHandler SerializeItem;

        public event EventHandler ToolTipShowing;

        [Description("Occurs when user changes the item position.")]
        public event EventHandler UserCustomize;

        public SideBar();
        public static void ApplyColorScheme(FastReport.DevComponents.DotNetBar.ColorScheme cs, eSideBarColorScheme scheme);
        public static void ApplyColorScheme(SideBarPanelItem item, eSideBarColorScheme scheme);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ApplyPredefinedColorScheme(eSideBarColorScheme scheme);
        private void ClickTimerTick(object sender, EventArgs e);
        private void ClosePopups();
        protected override AccessibleObject CreateAccessibilityInstance();
        internal void Deserialize(XmlElement xmlThisBar);
        protected override void Dispose(bool disposing);
        private void DisposeThemes();
        internal void ExKeyDown(KeyEventArgs e);
        void ICustomSerialization.InvokeDeserializeItem(SerializeItemEventArgs e);
        void ICustomSerialization.InvokeSerializeItem(SerializeItemEventArgs e);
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
        void IOwnerMenuSupport.ClosePopups();
        void IOwnerMenuSupport.InvokePopupClose(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.InvokePopupContainerLoad(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.InvokePopupContainerUnload(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.InvokePopupOpen(PopupItem item, PopupOpenEventArgs e);
        void IOwnerMenuSupport.InvokePopupShowing(PopupItem item, EventArgs e);
        void IOwnerMenuSupport.RegisterPopup(PopupItem objPopup);
        bool IOwnerMenuSupport.RelayMouseHover();
        void IOwnerMenuSupport.UnregisterPopup(PopupItem objPopup);
        private static SideBarColors GetColorScheme(eSideBarColorScheme scheme);
        private static SideBarColors GetFlatColorScheme(eSideBarColorScheme scheme);
        private static SideBarColors GetGradientColorScheme(eSideBarColorScheme scheme);
        public BaseItem GetItem(string ItemName);
        public ArrayList GetItems(string ItemName);
        public ArrayList GetItems(string ItemName, Type itemType);
        public ArrayList GetItems(string ItemName, Type itemType, bool useGlobalName);
        public virtual BaseRenderer GetRenderer();
        private static SideBarColors GetSystemColorScheme();
        private void ImageListDisposed(object sender, EventArgs e);
        public void LoadDefinition(string FileName);
        internal void LoadDefinition(XmlDocument xmlDoc);
        private void MenuEventSupportHook();
        private void MenuEventSupportUnhook();
        private void MouseDragDrop(int x, int y, DragEventArgs dragArgs);
        private void MouseDragOver(int x, int y, DragEventArgs dragArgs);
        protected override void OnBindingContextChanged(EventArgs e);
        protected override void OnClick(EventArgs e);
        protected override void OnDoubleClick(EventArgs e);
        protected override void OnDragDrop(DragEventArgs e);
        protected override void OnDragEnter(DragEventArgs e);
        protected override void OnDragLeave(EventArgs e);
        protected override void OnDragOver(DragEventArgs e);
        protected override void OnGotFocus(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected virtual void OnItemDoubleClick(BaseItem objItem, MouseEventArgs e);
        protected virtual void OnItemLayoutUpdated(EventArgs e);
        protected override void OnKeyDown(KeyEventArgs e);
        protected override void OnLostFocus(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnMouseWheel(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnParentChanged(EventArgs e);
        protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnSystemColorsChanged(EventArgs e);
        private void ParentDeactivate(object sender, EventArgs e);
        private void ParentResize(object sender, EventArgs e);
        protected override bool ProcessDialogKey(Keys keyData);
        private bool ProcessShortcut(eShortcut key);
        public void RecalcLayout();
        protected virtual void RecalcSize();
        private void RefreshThemes();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTraditional();
        public void SaveDefinition(string FileName);
        internal void SaveDefinition(XmlDocument xmlDoc);
        internal void Serialize(XmlElement xmlThisBar);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDesignMode();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColorScheme();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        protected override void WndProc(ref Message m);

        IBarItemDesigner IBarDesignerServices.Designer { get; set; }

        [Browsable(false), DefaultValue(1)]
        public eRenderMode RenderMode { get; set; }

        [Browsable(false), DefaultValue((string) null)]
        public BaseRenderer Renderer { get; set; }

        [Description("Indicates visual appearance for the control."), Browsable(true), DefaultValue(0), Category("Appearance")]
        public eSideBarAppearance Appearance { get; set; }

        [Browsable(false), DefaultValue(false)]
        public bool UsingSystemColors { get; set; }

        [Browsable(false), DesignOnly(true)]
        public eSideBarColorScheme PredefinedColorScheme { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(false), Category("Appearance"), Description("Gets or sets Bar Color Scheme.")]
        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme { get; set; }

        [Category("Appearance"), Browsable(true), DevCoBrowsable(true), Description("Specifies the visual style of the side bar."), DefaultValue(0)]
        public eDotNetBarStyle Style { get; set; }

        protected bool IsThemed { get; }

        [Browsable(true), DevCoBrowsable(true), DefaultValue(false), Category("Appearance"), Description("Specifies whether SideBar is drawn using Themes when running on OS that supports themes like Windows XP.")]
        public virtual bool ThemeAware { get; set; }

        ThemeWindow IThemeCache.ThemeWindow { get; }

        ThemeRebar IThemeCache.ThemeRebar { get; }

        ThemeToolbar IThemeCache.ThemeToolbar { get; }

        ThemeHeader IThemeCache.ThemeHeader { get; }

        ThemeScrollBar IThemeCache.ThemeScrollBar { get; }

        ThemeExplorerBar IThemeCache.ThemeExplorerBar { get; }

        ThemeProgress IThemeCache.ThemeProgress { get; }

        ThemeButton IThemeCache.ThemeButton { get; }

        [Category("Data"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Editor("FastReport.DevComponents.DotNetBar.Design.SideBarPanelsEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Returns the collection of side-bar Panels.")]
        public SubItemsCollection Panels { get; }

        [Browsable(true), Category("Data"), Description("Gets or sets the expanded panel. Only one panel can be expanded at a time.")]
        public SideBarPanelItem ExpandedPanel { get; set; }

        Form IOwner.ParentForm { get; set; }

        bool IOwner.DesignMode { get; }

        [Browsable(true), DefaultValue(true), Category("Behavior"), Description("Specifies whether end-user can rearrange the items inside the panels.")]
        public bool AllowUserCustomize { get; set; }

        [Browsable(true), DefaultValue(false), Category("Behavior"), Description("Specifies whether native .NET Drag and Drop is used by side-bar to perform drag and drop operations.")]
        public bool UseNativeDragDrop { get; set; }

        [DefaultValue(false), Browsable(true), Category("Behavior"), Description("Gets or sets whether external ButtonItem object is accepted in drag and drop operation.")]
        public bool AllowExternalDrop { get; set; }

        [Category("Appearance"), DefaultValue(true), Browsable(true), Description("Gets or sets whether gray-scale algorithm is used to create automatic gray-scale images.")]
        public bool DisabledImagesGrayScale { get; set; }

        [Browsable(true), Category("Data"), DefaultValue((string) null), Description("ImageList for images used on Items. Images specified here will always be used on menu-items and are by default used on all Bars.")]
        public ImageList Images { get; set; }

        [Category("Data"), Browsable(true), DefaultValue((string) null), Description("ImageList for medium-sized images used on Items.")]
        public ImageList ImagesMedium { get; set; }

        [Description("ImageList for large-sized images used on Items."), Browsable(true), Category("Data"), DefaultValue((string) null)]
        public ImageList ImagesLarge { get; set; }

        bool IOwner.DragInProgress { get; }

        BaseItem IOwner.DragItem { get; }

        [DefaultValue(true), Browsable(true), Description("Indicates whether Tooltips are shown on Bars and menus."), Category("Run-time Behavior")]
        public bool ShowToolTips { get; set; }

        [Browsable(true), DefaultValue(false), Category("Run-time Behavior"), Description("Indicates whether item shortcut is displayed in Tooltips.")]
        public bool ShowShortcutKeysInToolTips { get; set; }

        bool IOwner.AlwaysDisplayKeyAccelerators { get; set; }

        Form IOwner.ActiveMdiChild { get; }

        bool IOwner.ShowResetButton { get; set; }

        [Browsable(false)]
        public SideBarContainerItem ItemsContainer { get; }

        [Browsable(true), Description("Indicates border style when Bar is docked."), Category("Appearance"), DefaultValue(3)]
        public eBorderType BorderStyle { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override Image BackgroundImage { get; set; }

        bool ICustomSerialization.HasSerializeItemHandlers { get; }

        bool ICustomSerialization.HasDeserializeItemHandlers { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string Definition { get; set; }

        [DefaultValue(false), Browsable(true), Category("Behavior"), Description("Indicates whether shortucts handled by items are dispatched to the next handler or control.")]
        public bool DispatchShortcuts { get; set; }

        private bool IsParentFormActive { get; }

        bool IMessageHandlerClient.IsModal { get; }

        bool IOwnerMenuSupport.PersonalizedAllVisible { get; set; }

        bool IOwnerMenuSupport.ShowFullMenusOnHover { get; set; }

        bool IOwnerMenuSupport.AlwaysShowFullMenus { get; set; }

        bool IOwnerMenuSupport.ShowPopupShadow { get; }

        eMenuDropShadow IOwnerMenuSupport.MenuDropShadow { get; set; }

        ePopupAnimation IOwnerMenuSupport.PopupAnimation { get; set; }

        bool IOwnerMenuSupport.AlphaBlendShadow { get; set; }

        public delegate void ItemRemovedEventHandler(object sender, ItemRemovedEventArgs e);

        public class SideBarAccessibleObject : Control.ControlAccessibleObject
        {
            private SideBar m_Owner;

            public SideBarAccessibleObject(SideBar owner);
            internal void GenerateEvent(BaseItem sender, AccessibleEvents e);
            public override AccessibleObject GetChild(int iIndex);
            public override int GetChildCount();

            public override AccessibleRole Role { get; }

            public override AccessibleObject Parent { get; }

            public override Rectangle Bounds { get; }

            public override AccessibleStates State { get; }
        }
    }
}

