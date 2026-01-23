namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Events;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(true), DefaultEvent("ItemClick"), ToolboxBitmap(typeof(ToolboxIconResFinder), "RadialMenu.ico"), ComVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.RadialMenuDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class RadialMenu : Control, IMessageHandlerClient, IOwner, IOwnerItemEvents
    {
        private RadialMenuContainer _MenuContainer = new RadialMenuContainer();
        private CancelableEventSourceHandler BeforeMenuClose;
        private CancelableEventSourceHandler BeforeMenuOpen;
        private EventHandler MenuOpened;
        private EventHandler MenuClosed;
        private System.Drawing.Image _Image;
        private bool _IsOpen;
        private Size _SymbolTextSize = Size.Empty;
        private bool _Painting;
        private bool _ShortcutsEnabled = true;
        private bool _CloseMenuOnAppDeactivate = true;
        private bool _UseHook;
        private bool _MenuEventSupport;
        private Hook _Hook;
        private bool _FilterInstalled;
        private bool _AutoScale = true;
        private bool _DesignModeInternal;
        private bool _DispatchShortcuts;
        private PopupDelayedClose m_DelayClose;
        private ArrayList _RegisteredPopups = new ArrayList();
        private BaseItem _ExpandedItem;
        private BaseItem _FocusItem;
        private Hashtable _ShortcutTable = new Hashtable();
        private bool _ShowToolTips = true;
        private bool _ShowShortcutKeysInToolTips;
        private bool _AlwaysDisplayKeyAccelerators;
        private bool _DisabledImagesGrayScale = true;
        private EventHandler ItemAdded;
        private ItemControl.ItemRemovedEventHandler ItemRemoved;
        private EventHandler ItemMouseEnter;
        private EventHandler ItemMouseHover;
        private EventHandler ItemMouseLeave;
        private MouseEventHandler ItemMouseDown;
        private MouseEventHandler ItemMouseUp;
        private MouseEventHandler ItemMouseMove;
        private EventHandler ItemClick;
        private MouseEventHandler ItemDoubleClick;
        private EventHandler ItemExpandedChanged;
        private EventHandler ItemTextChanged;
        private EventHandler ItemTooltipShowing;

        [Description("Occurs before menu is closed and allows you to cancel closing.")]
        public event CancelableEventSourceHandler BeforeMenuClose
        {
            add
            {
                CancelableEventSourceHandler beforeMenuClose = this.BeforeMenuClose;
                while (true)
                {
                    CancelableEventSourceHandler comparand = beforeMenuClose;
                    CancelableEventSourceHandler handler3 = comparand + value;
                    beforeMenuClose = Interlocked.CompareExchange<CancelableEventSourceHandler>(ref this.BeforeMenuClose, handler3, comparand);
                    if (ReferenceEquals(beforeMenuClose, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CancelableEventSourceHandler beforeMenuClose = this.BeforeMenuClose;
                while (true)
                {
                    CancelableEventSourceHandler comparand = beforeMenuClose;
                    CancelableEventSourceHandler handler3 = comparand - value;
                    beforeMenuClose = Interlocked.CompareExchange<CancelableEventSourceHandler>(ref this.BeforeMenuClose, handler3, comparand);
                    if (ReferenceEquals(beforeMenuClose, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs before menu has been opened and allows you to cancel opening.")]
        public event CancelableEventSourceHandler BeforeMenuOpen
        {
            add
            {
                CancelableEventSourceHandler beforeMenuOpen = this.BeforeMenuOpen;
                while (true)
                {
                    CancelableEventSourceHandler comparand = beforeMenuOpen;
                    CancelableEventSourceHandler handler3 = comparand + value;
                    beforeMenuOpen = Interlocked.CompareExchange<CancelableEventSourceHandler>(ref this.BeforeMenuOpen, handler3, comparand);
                    if (ReferenceEquals(beforeMenuOpen, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CancelableEventSourceHandler beforeMenuOpen = this.BeforeMenuOpen;
                while (true)
                {
                    CancelableEventSourceHandler comparand = beforeMenuOpen;
                    CancelableEventSourceHandler handler3 = comparand - value;
                    beforeMenuOpen = Interlocked.CompareExchange<CancelableEventSourceHandler>(ref this.BeforeMenuOpen, handler3, comparand);
                    if (ReferenceEquals(beforeMenuOpen, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs after an item has been added to items collection.")]
        public event EventHandler ItemAdded
        {
            add
            {
                EventHandler itemAdded = this.ItemAdded;
                while (true)
                {
                    EventHandler comparand = itemAdded;
                    EventHandler handler3 = comparand + value;
                    itemAdded = Interlocked.CompareExchange<EventHandler>(ref this.ItemAdded, handler3, comparand);
                    if (ReferenceEquals(itemAdded, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler itemAdded = this.ItemAdded;
                while (true)
                {
                    EventHandler comparand = itemAdded;
                    EventHandler handler3 = comparand - value;
                    itemAdded = Interlocked.CompareExchange<EventHandler>(ref this.ItemAdded, handler3, comparand);
                    if (ReferenceEquals(itemAdded, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when an item is clicked.")]
        public event EventHandler ItemClick
        {
            add
            {
                EventHandler itemClick = this.ItemClick;
                while (true)
                {
                    EventHandler comparand = itemClick;
                    EventHandler handler3 = comparand + value;
                    itemClick = Interlocked.CompareExchange<EventHandler>(ref this.ItemClick, handler3, comparand);
                    if (ReferenceEquals(itemClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler itemClick = this.ItemClick;
                while (true)
                {
                    EventHandler comparand = itemClick;
                    EventHandler handler3 = comparand - value;
                    itemClick = Interlocked.CompareExchange<EventHandler>(ref this.ItemClick, handler3, comparand);
                    if (ReferenceEquals(itemClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when an item is double-clicked.")]
        public event MouseEventHandler ItemDoubleClick
        {
            add
            {
                MouseEventHandler itemDoubleClick = this.ItemDoubleClick;
                while (true)
                {
                    MouseEventHandler comparand = itemDoubleClick;
                    MouseEventHandler handler3 = comparand + value;
                    itemDoubleClick = Interlocked.CompareExchange<MouseEventHandler>(ref this.ItemDoubleClick, handler3, comparand);
                    if (ReferenceEquals(itemDoubleClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler itemDoubleClick = this.ItemDoubleClick;
                while (true)
                {
                    MouseEventHandler comparand = itemDoubleClick;
                    MouseEventHandler handler3 = comparand - value;
                    itemDoubleClick = Interlocked.CompareExchange<MouseEventHandler>(ref this.ItemDoubleClick, handler3, comparand);
                    if (ReferenceEquals(itemDoubleClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when an item Expanded property value has changed.")]
        public event EventHandler ItemExpandedChanged
        {
            add
            {
                EventHandler itemExpandedChanged = this.ItemExpandedChanged;
                while (true)
                {
                    EventHandler comparand = itemExpandedChanged;
                    EventHandler handler3 = comparand + value;
                    itemExpandedChanged = Interlocked.CompareExchange<EventHandler>(ref this.ItemExpandedChanged, handler3, comparand);
                    if (ReferenceEquals(itemExpandedChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler itemExpandedChanged = this.ItemExpandedChanged;
                while (true)
                {
                    EventHandler comparand = itemExpandedChanged;
                    EventHandler handler3 = comparand - value;
                    itemExpandedChanged = Interlocked.CompareExchange<EventHandler>(ref this.ItemExpandedChanged, handler3, comparand);
                    if (ReferenceEquals(itemExpandedChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse button is pressed on item.")]
        public event MouseEventHandler ItemMouseDown
        {
            add
            {
                MouseEventHandler itemMouseDown = this.ItemMouseDown;
                while (true)
                {
                    MouseEventHandler comparand = itemMouseDown;
                    MouseEventHandler handler3 = comparand + value;
                    itemMouseDown = Interlocked.CompareExchange<MouseEventHandler>(ref this.ItemMouseDown, handler3, comparand);
                    if (ReferenceEquals(itemMouseDown, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler itemMouseDown = this.ItemMouseDown;
                while (true)
                {
                    MouseEventHandler comparand = itemMouseDown;
                    MouseEventHandler handler3 = comparand - value;
                    itemMouseDown = Interlocked.CompareExchange<MouseEventHandler>(ref this.ItemMouseDown, handler3, comparand);
                    if (ReferenceEquals(itemMouseDown, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse pointer enters boundaries of an item.")]
        public event EventHandler ItemMouseEnter
        {
            add
            {
                EventHandler itemMouseEnter = this.ItemMouseEnter;
                while (true)
                {
                    EventHandler comparand = itemMouseEnter;
                    EventHandler handler3 = comparand + value;
                    itemMouseEnter = Interlocked.CompareExchange<EventHandler>(ref this.ItemMouseEnter, handler3, comparand);
                    if (ReferenceEquals(itemMouseEnter, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler itemMouseEnter = this.ItemMouseEnter;
                while (true)
                {
                    EventHandler comparand = itemMouseEnter;
                    EventHandler handler3 = comparand - value;
                    itemMouseEnter = Interlocked.CompareExchange<EventHandler>(ref this.ItemMouseEnter, handler3, comparand);
                    if (ReferenceEquals(itemMouseEnter, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse pointer hovers over an item.")]
        public event EventHandler ItemMouseHover
        {
            add
            {
                EventHandler itemMouseHover = this.ItemMouseHover;
                while (true)
                {
                    EventHandler comparand = itemMouseHover;
                    EventHandler handler3 = comparand + value;
                    itemMouseHover = Interlocked.CompareExchange<EventHandler>(ref this.ItemMouseHover, handler3, comparand);
                    if (ReferenceEquals(itemMouseHover, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler itemMouseHover = this.ItemMouseHover;
                while (true)
                {
                    EventHandler comparand = itemMouseHover;
                    EventHandler handler3 = comparand - value;
                    itemMouseHover = Interlocked.CompareExchange<EventHandler>(ref this.ItemMouseHover, handler3, comparand);
                    if (ReferenceEquals(itemMouseHover, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse pointer leaves boundaries of an item.")]
        public event EventHandler ItemMouseLeave
        {
            add
            {
                EventHandler itemMouseLeave = this.ItemMouseLeave;
                while (true)
                {
                    EventHandler comparand = itemMouseLeave;
                    EventHandler handler3 = comparand + value;
                    itemMouseLeave = Interlocked.CompareExchange<EventHandler>(ref this.ItemMouseLeave, handler3, comparand);
                    if (ReferenceEquals(itemMouseLeave, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler itemMouseLeave = this.ItemMouseLeave;
                while (true)
                {
                    EventHandler comparand = itemMouseLeave;
                    EventHandler handler3 = comparand - value;
                    itemMouseLeave = Interlocked.CompareExchange<EventHandler>(ref this.ItemMouseLeave, handler3, comparand);
                    if (ReferenceEquals(itemMouseLeave, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse moves over an item.")]
        public event MouseEventHandler ItemMouseMove
        {
            add
            {
                MouseEventHandler itemMouseMove = this.ItemMouseMove;
                while (true)
                {
                    MouseEventHandler comparand = itemMouseMove;
                    MouseEventHandler handler3 = comparand + value;
                    itemMouseMove = Interlocked.CompareExchange<MouseEventHandler>(ref this.ItemMouseMove, handler3, comparand);
                    if (ReferenceEquals(itemMouseMove, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler itemMouseMove = this.ItemMouseMove;
                while (true)
                {
                    MouseEventHandler comparand = itemMouseMove;
                    MouseEventHandler handler3 = comparand - value;
                    itemMouseMove = Interlocked.CompareExchange<MouseEventHandler>(ref this.ItemMouseMove, handler3, comparand);
                    if (ReferenceEquals(itemMouseMove, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse button is released on item.")]
        public event MouseEventHandler ItemMouseUp
        {
            add
            {
                MouseEventHandler itemMouseUp = this.ItemMouseUp;
                while (true)
                {
                    MouseEventHandler comparand = itemMouseUp;
                    MouseEventHandler handler3 = comparand + value;
                    itemMouseUp = Interlocked.CompareExchange<MouseEventHandler>(ref this.ItemMouseUp, handler3, comparand);
                    if (ReferenceEquals(itemMouseUp, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler itemMouseUp = this.ItemMouseUp;
                while (true)
                {
                    MouseEventHandler comparand = itemMouseUp;
                    MouseEventHandler handler3 = comparand - value;
                    itemMouseUp = Interlocked.CompareExchange<MouseEventHandler>(ref this.ItemMouseUp, handler3, comparand);
                    if (ReferenceEquals(itemMouseUp, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs after an item has been removed from items collection.")]
        public event ItemControl.ItemRemovedEventHandler ItemRemoved
        {
            add
            {
                ItemControl.ItemRemovedEventHandler itemRemoved = this.ItemRemoved;
                while (true)
                {
                    ItemControl.ItemRemovedEventHandler comparand = itemRemoved;
                    ItemControl.ItemRemovedEventHandler handler3 = comparand + value;
                    itemRemoved = Interlocked.CompareExchange<ItemControl.ItemRemovedEventHandler>(ref this.ItemRemoved, handler3, comparand);
                    if (ReferenceEquals(itemRemoved, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ItemControl.ItemRemovedEventHandler itemRemoved = this.ItemRemoved;
                while (true)
                {
                    ItemControl.ItemRemovedEventHandler comparand = itemRemoved;
                    ItemControl.ItemRemovedEventHandler handler3 = comparand - value;
                    itemRemoved = Interlocked.CompareExchange<ItemControl.ItemRemovedEventHandler>(ref this.ItemRemoved, handler3, comparand);
                    if (ReferenceEquals(itemRemoved, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when an item Text property value has changed.")]
        public event EventHandler ItemTextChanged
        {
            add
            {
                EventHandler itemTextChanged = this.ItemTextChanged;
                while (true)
                {
                    EventHandler comparand = itemTextChanged;
                    EventHandler handler3 = comparand + value;
                    itemTextChanged = Interlocked.CompareExchange<EventHandler>(ref this.ItemTextChanged, handler3, comparand);
                    if (ReferenceEquals(itemTextChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler itemTextChanged = this.ItemTextChanged;
                while (true)
                {
                    EventHandler comparand = itemTextChanged;
                    EventHandler handler3 = comparand - value;
                    itemTextChanged = Interlocked.CompareExchange<EventHandler>(ref this.ItemTextChanged, handler3, comparand);
                    if (ReferenceEquals(itemTextChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when tooltip for an item is about to be displayed.")]
        public event EventHandler ItemTooltipShowing
        {
            add
            {
                EventHandler itemTooltipShowing = this.ItemTooltipShowing;
                while (true)
                {
                    EventHandler comparand = itemTooltipShowing;
                    EventHandler handler3 = comparand + value;
                    itemTooltipShowing = Interlocked.CompareExchange<EventHandler>(ref this.ItemTooltipShowing, handler3, comparand);
                    if (ReferenceEquals(itemTooltipShowing, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler itemTooltipShowing = this.ItemTooltipShowing;
                while (true)
                {
                    EventHandler comparand = itemTooltipShowing;
                    EventHandler handler3 = comparand - value;
                    itemTooltipShowing = Interlocked.CompareExchange<EventHandler>(ref this.ItemTooltipShowing, handler3, comparand);
                    if (ReferenceEquals(itemTooltipShowing, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs after menu is closed.")]
        public event EventHandler MenuClosed
        {
            add
            {
                EventHandler menuClosed = this.MenuClosed;
                while (true)
                {
                    EventHandler comparand = menuClosed;
                    EventHandler handler3 = comparand + value;
                    menuClosed = Interlocked.CompareExchange<EventHandler>(ref this.MenuClosed, handler3, comparand);
                    if (ReferenceEquals(menuClosed, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler menuClosed = this.MenuClosed;
                while (true)
                {
                    EventHandler comparand = menuClosed;
                    EventHandler handler3 = comparand - value;
                    menuClosed = Interlocked.CompareExchange<EventHandler>(ref this.MenuClosed, handler3, comparand);
                    if (ReferenceEquals(menuClosed, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs after menu has been opened.")]
        public event EventHandler MenuOpened
        {
            add
            {
                EventHandler menuOpened = this.MenuOpened;
                while (true)
                {
                    EventHandler comparand = menuOpened;
                    EventHandler handler3 = comparand + value;
                    menuOpened = Interlocked.CompareExchange<EventHandler>(ref this.MenuOpened, handler3, comparand);
                    if (ReferenceEquals(menuOpened, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler menuOpened = this.MenuOpened;
                while (true)
                {
                    EventHandler comparand = menuOpened;
                    EventHandler handler3 = comparand - value;
                    menuOpened = Interlocked.CompareExchange<EventHandler>(ref this.MenuOpened, handler3, comparand);
                    if (ReferenceEquals(menuOpened, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public RadialMenu()
        {
            this._MenuContainer.RadialMenu = this;
            this._MenuContainer.Opened += new EventHandler(this.RadialMenuOpened);
            this._MenuContainer.Closed += new EventHandler(this.RadialMenuClosed);
            base.SetStyle(((ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.Opaque | ControlStyles.UserPaint) | DisplayHelp.DoubleBufferFlag) | ControlStyles.SupportsTransparentBackColor, true);
            this._MenuContainer.SetOwner(this);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void DesignerNewItemAdded()
        {
            this.GetDelayClose().EraseDelayClose();
        }

        protected override void Dispose(bool disposing)
        {
            this._MenuContainer.Dispose();
            base.Dispose(disposing);
        }

        bool IMessageHandlerClient.OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            this.OnKeyDown(hWnd, wParam, lParam);

        bool IMessageHandlerClient.OnMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            this.OnSysMouseDown(hWnd, wParam, lParam);

        bool IMessageHandlerClient.OnMouseMove(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            this._IsOpen && ((this._MenuContainer.Popup != null) && (this._MenuContainer.Popup.Handle != hWnd));

        bool IMessageHandlerClient.OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            this.OnMouseWheel(hWnd, wParam, lParam);

        bool IMessageHandlerClient.OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            this.OnSysKeyDown(hWnd, wParam, lParam);

        bool IMessageHandlerClient.OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            this.OnSysKeyUp(hWnd, wParam, lParam);

        void IOwner.AddShortcutsFromItem(BaseItem objItem)
        {
            ShortcutTableEntry entry = null;
            if (objItem.ShortcutString != "")
            {
                foreach (eShortcut shortcut in objItem.Shortcuts)
                {
                    if (this._ShortcutTable.ContainsKey(shortcut))
                    {
                        entry = (ShortcutTableEntry) this._ShortcutTable[objItem.Shortcuts[0]];
                    }
                    else
                    {
                        entry = new ShortcutTableEntry(shortcut);
                        this._ShortcutTable.Add(entry.Shortcut, entry);
                    }
                    try
                    {
                        entry.Items.Add(objItem.Id, objItem);
                    }
                    catch (ArgumentException)
                    {
                    }
                }
            }
            IOwner owner = this;
            foreach (BaseItem item in objItem.SubItems)
            {
                owner.AddShortcutsFromItem(item);
            }
        }

        void IOwner.Customize()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        void IOwner.DesignTimeContextMenu(BaseItem objItem)
        {
        }

        BaseItem IOwner.GetExpandedItem() => 
            this._ExpandedItem;

        BaseItem IOwner.GetFocusItem() => 
            this._FocusItem;

        BaseItem IOwner.GetItem(string ItemName)
        {
            BaseItem subItemByName = BarFunctions.GetSubItemByName(this._MenuContainer, ItemName);
            return ((subItemByName == null) ? null : subItemByName);
        }

        ArrayList IOwner.GetItems(string ItemName)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByName(this._MenuContainer, ItemName, list);
            return list;
        }

        ArrayList IOwner.GetItems(string ItemName, System.Type itemType)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByNameAndType(this._MenuContainer, ItemName, list, itemType);
            return list;
        }

        ArrayList IOwner.GetItems(string ItemName, System.Type itemType, bool useGlobalName)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByNameAndType(this._MenuContainer, ItemName, list, itemType, useGlobalName);
            return list;
        }

        MdiClient IOwner.GetMdiClient(Form MdiForm) => 
            BarFunctions.GetMdiClient(MdiForm);

        void IOwner.InvokeDefinitionLoaded(object sender, EventArgs e)
        {
        }

        void IOwner.InvokeEndUserCustomize(object sender, EndUserCustomizeEventArgs e)
        {
        }

        void IOwner.InvokeResetDefinition(BaseItem item, EventArgs e)
        {
        }

        void IOwner.InvokeUserCustomize(object sender, EventArgs e)
        {
        }

        void IOwner.OnApplicationActivate()
        {
        }

        void IOwner.OnApplicationDeactivate()
        {
            if (this.IsOpen && this._CloseMenuOnAppDeactivate)
            {
                this.IsOpen = false;
            }
        }

        void IOwner.OnParentPositionChanging()
        {
            if (this.IsOpen)
            {
                this.IsOpen = false;
            }
        }

        void IOwner.RemoveShortcutsFromItem(BaseItem objItem)
        {
            ShortcutTableEntry entry = null;
            if (objItem.ShortcutString != "")
            {
                foreach (eShortcut shortcut in objItem.Shortcuts)
                {
                    if (this._ShortcutTable.ContainsKey(shortcut))
                    {
                        entry = (ShortcutTableEntry) this._ShortcutTable[shortcut];
                        try
                        {
                            entry.Items.Remove(objItem.Id);
                            if (entry.Items.Count == 0)
                            {
                                this._ShortcutTable.Remove(entry.Shortcut);
                            }
                        }
                        catch (ArgumentException)
                        {
                        }
                    }
                }
            }
            IOwner owner = this;
            foreach (BaseItem item in objItem.SubItems)
            {
                owner.RemoveShortcutsFromItem(item);
            }
        }

        void IOwner.SetExpandedItem(BaseItem objItem)
        {
            if (objItem != null)
            {
                if (objItem.Parent is RadialMenuContainer)
                {
                    return;
                }
                BaseItem parent = objItem.Parent;
            }
            if (this._ExpandedItem != null)
            {
                if (this._ExpandedItem.Expanded)
                {
                    this._ExpandedItem.Expanded = false;
                }
                this._ExpandedItem = null;
            }
            this._ExpandedItem = objItem;
        }

        void IOwner.SetFocusItem(BaseItem objFocusItem)
        {
            if ((this._FocusItem != null) && !ReferenceEquals(this._FocusItem, objFocusItem))
            {
                this._FocusItem.OnLostFocus();
            }
            this.OnSetFocusItem(objFocusItem);
            this._FocusItem = objFocusItem;
            if (this._FocusItem != null)
            {
                this._FocusItem.OnGotFocus();
            }
        }

        void IOwner.StartItemDrag(BaseItem objItem)
        {
            throw new Exception("The method or operation is not implemented.");
        }

        void IOwnerItemEvents.InvokeCheckedChanged(ButtonItem item, EventArgs e)
        {
        }

        void IOwnerItemEvents.InvokeContainerControlDeserialize(BaseItem item, ControlContainerSerializationEventArgs e)
        {
        }

        void IOwnerItemEvents.InvokeContainerControlSerialize(BaseItem item, ControlContainerSerializationEventArgs e)
        {
        }

        void IOwnerItemEvents.InvokeContainerLoadControl(BaseItem item, EventArgs e)
        {
        }

        void IOwnerItemEvents.InvokeExpandedChange(BaseItem item, EventArgs e)
        {
            this.OnItemExpandedChanged(item, e);
        }

        void IOwnerItemEvents.InvokeGotFocus(BaseItem item, EventArgs e)
        {
        }

        void IOwnerItemEvents.InvokeItemAdded(BaseItem item, EventArgs e)
        {
            this.OnItemAdded(item, e);
        }

        void IOwnerItemEvents.InvokeItemClick(BaseItem objItem)
        {
            this.OnItemClick(objItem, EventArgs.Empty);
        }

        void IOwnerItemEvents.InvokeItemDoubleClick(BaseItem objItem, MouseEventArgs e)
        {
            this.OnItemDoubleClick(objItem, e);
        }

        void IOwnerItemEvents.InvokeItemRemoved(BaseItem item, BaseItem parent)
        {
            this.OnItemRemoved(item, new ItemRemovedEventArgs(parent));
        }

        void IOwnerItemEvents.InvokeItemTextChanged(BaseItem item, EventArgs e)
        {
            this.OnItemTextChanged(item, e);
        }

        void IOwnerItemEvents.InvokeLostFocus(BaseItem item, EventArgs e)
        {
        }

        void IOwnerItemEvents.InvokeMouseDown(BaseItem item, MouseEventArgs e)
        {
            this.OnItemMouseDown(item, e);
        }

        void IOwnerItemEvents.InvokeMouseEnter(BaseItem item, EventArgs e)
        {
            this.OnItemMouseEnter(item, e);
        }

        void IOwnerItemEvents.InvokeMouseHover(BaseItem item, EventArgs e)
        {
            this.OnItemMouseHover(item, e);
        }

        void IOwnerItemEvents.InvokeMouseLeave(BaseItem item, EventArgs e)
        {
            this.OnItemMouseLeave(item, e);
        }

        void IOwnerItemEvents.InvokeMouseMove(BaseItem item, MouseEventArgs e)
        {
            this.OnItemMouseMove(item, e);
        }

        void IOwnerItemEvents.InvokeMouseUp(BaseItem item, MouseEventArgs e)
        {
            this.OnItemMouseUp(item, e);
        }

        void IOwnerItemEvents.InvokeOptionGroupChanging(BaseItem item, OptionGroupChangingEventArgs e)
        {
        }

        void IOwnerItemEvents.InvokeToolTipShowing(object item, EventArgs e)
        {
            this.OnItemTooltipShowing(item, e);
        }

        private PopupDelayedClose GetDelayClose()
        {
            this.m_DelayClose ??= new PopupDelayedClose();
            return this.m_DelayClose;
        }

        protected bool GetDesignMode() => 
            this._DesignModeInternal ? this._DesignModeInternal : base.DesignMode;

        public override Size GetPreferredSize(Size proposedSize) => 
            (proposedSize.Width > 0) ? new Size(proposedSize.Width, proposedSize.Height) : new Size(0x1a, 0x1a);

        private void MenuEventSupportHook()
        {
            if (!this._MenuEventSupport)
            {
                this._MenuEventSupport = true;
                Form parentForm = base.FindForm();
                if (parentForm == null)
                {
                    this._MenuEventSupport = false;
                }
                else
                {
                    if (parentForm.IsMdiChild && (parentForm.MdiParent != null))
                    {
                        parentForm = parentForm.MdiParent;
                    }
                    parentForm.Resize += new EventHandler(this.ParentResize);
                    parentForm.Deactivate += new EventHandler(this.ParentDeactivate);
                    DotNetBarManager.RegisterParentMsgHandler(this, parentForm);
                }
            }
        }

        private void MenuEventSupportUnhook()
        {
            if (this._MenuEventSupport)
            {
                this._MenuEventSupport = false;
                Form parentForm = base.FindForm();
                if (parentForm != null)
                {
                    if (parentForm.IsMdiChild && (parentForm.MdiParent != null))
                    {
                        parentForm = parentForm.MdiParent;
                    }
                    DotNetBarManager.UnRegisterParentMsgHandler(this, parentForm);
                    parentForm.Resize -= new EventHandler(this.ParentResize);
                    parentForm.Deactivate -= new EventHandler(this.ParentDeactivate);
                }
            }
        }

        protected virtual void OnBeforeMenuClose(CancelableEventSourceArgs e)
        {
            CancelableEventSourceHandler beforeMenuClose = this.BeforeMenuClose;
            if (beforeMenuClose != null)
            {
                beforeMenuClose(this, e);
            }
        }

        protected virtual void OnBeforeMenuOpen(CancelableEventSourceArgs e)
        {
            CancelableEventSourceHandler beforeMenuOpen = this.BeforeMenuOpen;
            if (beforeMenuOpen != null)
            {
                beforeMenuOpen(this, e);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            this.SetIsOpen(!this.IsOpen, eEventSource.Mouse);
            base.OnClick(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            if (!this._FilterInstalled && !base.DesignMode)
            {
                MessageHandler.RegisterMessageClient(this);
                this._FilterInstalled = true;
            }
            if (this.GetDesignMode() || this._UseHook)
            {
                this._Hook ??= new Hook(this);
            }
            else if (!this._MenuEventSupport)
            {
                this.MenuEventSupportHook();
            }
            this.UpdateScaleFactor();
            base.OnHandleCreated(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            this.MenuEventSupportUnhook();
            base.OnHandleDestroyed(e);
            if (this._FilterInstalled)
            {
                MessageHandler.UnregisterMessageClient(this);
                this._FilterInstalled = false;
            }
            if (this._Hook != null)
            {
                this._Hook.Dispose();
                this._Hook = null;
            }
        }

        protected virtual void OnImageChanged(System.Drawing.Image oldValue, System.Drawing.Image newValue)
        {
            base.Invalidate();
        }

        protected virtual void OnIsOpenChanged(bool oldValue, bool newValue)
        {
        }

        protected virtual void OnItemAdded(BaseItem source, EventArgs e)
        {
            EventHandler itemAdded = this.ItemAdded;
            if (itemAdded != null)
            {
                itemAdded(source, e);
            }
        }

        protected virtual void OnItemClick(BaseItem source, EventArgs e)
        {
            EventHandler itemClick = this.ItemClick;
            if (itemClick != null)
            {
                itemClick(source, e);
            }
        }

        protected virtual void OnItemDoubleClick(BaseItem source, MouseEventArgs e)
        {
            MouseEventHandler itemDoubleClick = this.ItemDoubleClick;
            if (itemDoubleClick != null)
            {
                itemDoubleClick(source, e);
            }
        }

        protected virtual void OnItemExpandedChanged(BaseItem source, EventArgs e)
        {
            EventHandler itemExpandedChanged = this.ItemExpandedChanged;
            if (itemExpandedChanged != null)
            {
                itemExpandedChanged(source, e);
            }
        }

        protected virtual void OnItemMouseDown(BaseItem source, MouseEventArgs e)
        {
            MouseEventHandler itemMouseDown = this.ItemMouseDown;
            if (itemMouseDown != null)
            {
                itemMouseDown(source, e);
            }
        }

        protected virtual void OnItemMouseEnter(BaseItem source, EventArgs e)
        {
            EventHandler itemMouseEnter = this.ItemMouseEnter;
            if (itemMouseEnter != null)
            {
                itemMouseEnter(source, e);
            }
        }

        protected virtual void OnItemMouseHover(BaseItem source, EventArgs e)
        {
            EventHandler itemMouseHover = this.ItemMouseHover;
            if (itemMouseHover != null)
            {
                itemMouseHover(source, e);
            }
        }

        protected virtual void OnItemMouseLeave(BaseItem source, EventArgs e)
        {
            EventHandler itemMouseLeave = this.ItemMouseLeave;
            if (itemMouseLeave != null)
            {
                itemMouseLeave(source, e);
            }
        }

        protected virtual void OnItemMouseMove(BaseItem source, MouseEventArgs e)
        {
            MouseEventHandler itemMouseMove = this.ItemMouseMove;
            if (itemMouseMove != null)
            {
                itemMouseMove(source, e);
            }
        }

        protected virtual void OnItemMouseUp(BaseItem source, MouseEventArgs e)
        {
            MouseEventHandler itemMouseUp = this.ItemMouseUp;
            if (itemMouseUp != null)
            {
                itemMouseUp(source, e);
            }
        }

        protected virtual void OnItemRemoved(BaseItem source, ItemRemovedEventArgs e)
        {
            ItemControl.ItemRemovedEventHandler itemRemoved = this.ItemRemoved;
            if (itemRemoved != null)
            {
                itemRemoved(source, e);
            }
        }

        protected virtual void OnItemTextChanged(BaseItem source, EventArgs e)
        {
            EventHandler itemTextChanged = this.ItemTextChanged;
            if (itemTextChanged != null)
            {
                itemTextChanged(source, e);
            }
        }

        protected virtual void OnItemTooltipShowing(object source, EventArgs e)
        {
            EventHandler itemTooltipShowing = this.ItemTooltipShowing;
            if (itemTooltipShowing != null)
            {
                itemTooltipShowing(source, e);
            }
        }

        protected virtual bool OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            bool designMode = this.GetDesignMode();
            int num = WinApi.ToInt(wParam);
            if (this._MenuContainer.Expanded && (num == 0x1b))
            {
                this.SetIsOpen(false, eEventSource.Keyboard);
                return true;
            }
            if (this._MenuContainer.Expanded && ((this._MenuContainer.Popup != null) && (this._MenuContainer.Popup.Handle == hWnd)))
            {
                Keys keyData = (Keys) NativeFunctions.MapVirtualKey((uint) ((int) wParam), 2);
                keyData ??= ((Keys) num);
                this._MenuContainer.InternalKeyDown(new KeyEventArgs(keyData));
                return false;
            }
            if (!this.IsParentFormActive)
            {
                return false;
            }
            if ((num < 0x70) && ((Control.ModifierKeys == Keys.None) && (((WinApi.ToInt(lParam) & 0x1000000000L) == 0L) && ((num != 0x2e) && (num != 0x2d)))))
            {
                return false;
            }
            int num2 = ((int) Control.ModifierKeys) | num;
            return (this.ProcessShortcut((eShortcut) num2) && !designMode);
        }

        protected virtual void OnMenuClosed(EventArgs e)
        {
            EventHandler menuClosed = this.MenuClosed;
            if (menuClosed != null)
            {
                menuClosed(this, e);
            }
        }

        protected virtual void OnMenuOpened(EventArgs e)
        {
            EventHandler menuOpened = this.MenuOpened;
            if (menuOpened != null)
            {
                menuOpened(this, e);
            }
        }

        protected virtual bool OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            false;

        protected override unsafe void OnPaint(PaintEventArgs e)
        {
            if (!this._Painting)
            {
                this._Painting = true;
                try
                {
                    RadialMenuColorTable colorTable = RadialMenuContainer.GetColorTable();
                    RadialMenuColorTable colors = this._MenuContainer.Colors;
                    Color radialMenuButtonBorder = ColorScheme.GetColor(0x2b579a);
                    Color white = Color.White;
                    if (!colors.RadialMenuButtonBorder.IsEmpty)
                    {
                        radialMenuButtonBorder = colors.RadialMenuButtonBorder;
                    }
                    else if ((colorTable != null) && !colorTable.RadialMenuButtonBorder.IsEmpty)
                    {
                        radialMenuButtonBorder = colorTable.RadialMenuButtonBorder;
                    }
                    if (!colors.RadialMenuButtonBackground.IsEmpty)
                    {
                        white = colors.RadialMenuButtonBackground;
                    }
                    else if ((colorTable != null) && !colorTable.RadialMenuButtonBackground.IsEmpty)
                    {
                        white = colorTable.RadialMenuButtonBackground;
                    }
                    SolidBrush brush = new SolidBrush(white);
                    Graphics g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    Rectangle clientRectangle = base.ClientRectangle;
                    clientRectangle.Inflate(1, 1);
                    if (this.BackColor.IsEmpty || !(this.BackColor != Color.Transparent))
                    {
                        if (this.BackColor == Color.Transparent)
                        {
                            this.PaintParentControlOnBackground(e.Graphics);
                        }
                    }
                    else
                    {
                        using (SolidBrush brush2 = new SolidBrush(this.BackColor))
                        {
                            g.FillRectangle(brush2, clientRectangle);
                        }
                    }
                    clientRectangle = base.ClientRectangle;
                    Rectangle* rectanglePtr1 = &clientRectangle;
                    rectanglePtr1.Width--;
                    Rectangle* rectanglePtr2 = &clientRectangle;
                    rectanglePtr2.Height--;
                    Rectangle rect = clientRectangle;
                    rect.Inflate(-1, -1);
                    g.FillEllipse(brush, rect);
                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddEllipse(clientRectangle);
                        clientRectangle.Inflate(-2, -2);
                        path.AddEllipse(clientRectangle);
                        using (SolidBrush brush3 = new SolidBrush(radialMenuButtonBorder))
                        {
                            g.FillPath(brush3, path);
                        }
                    }
                    if (string.IsNullOrEmpty(this._MenuContainer.Symbol))
                    {
                        if (this._Image != null)
                        {
                            clientRectangle = base.ClientRectangle;
                            ImageHelper.DrawImageCenteredDpiAware(g, this._Image, clientRectangle);
                        }
                    }
                    else
                    {
                        float symbolSize = this._MenuContainer.SymbolSize;
                        Font fontAwesome = Symbols.GetFontAwesome(symbolSize);
                        if (this._SymbolTextSize.IsEmpty)
                        {
                            this._SymbolTextSize = TextDrawing.MeasureStringLegacy(g, this._MenuContainer.Symbol, Symbols.GetFontAwesome(symbolSize), Size.Empty, eTextFormat.Default);
                            int num2 = (int) Math.Ceiling((double) ((fontAwesome.FontFamily.GetCellDescent(fontAwesome.Style) * fontAwesome.Size) / ((float) fontAwesome.FontFamily.GetEmHeight(fontAwesome.Style))));
                            Size* sizePtr1 = &this._SymbolTextSize;
                            sizePtr1.Height -= num2;
                        }
                        TextDrawing.DrawStringLegacy(g, this._MenuContainer.Symbol, Symbols.GetFontAwesome(symbolSize), radialMenuButtonBorder, new Rectangle(base.ClientRectangle.Width / 2, clientRectangle.Y + ((clientRectangle.Height - this._SymbolTextSize.Height) / 2), 0, 0), eTextFormat.HorizontalCenter);
                    }
                    brush.Dispose();
                    brush = null;
                }
                finally
                {
                    this._Painting = false;
                }
                base.OnPaint(e);
            }
        }

        protected virtual void OnSetFocusItem(BaseItem objFocusItem)
        {
        }

        protected virtual bool OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            if (!this.GetDesignMode())
            {
                int num = WinApi.ToInt(wParam);
                if ((num == 0x12) && (Control.ModifierKeys == Keys.Alt))
                {
                    this.SetIsOpen(false, eEventSource.Keyboard);
                }
                if ((Control.ModifierKeys != Keys.None) || ((num >= 0x70) && (num <= 0x7b)))
                {
                    int num2 = ((int) Control.ModifierKeys) | num;
                    return this.ProcessShortcut((eShortcut) num2);
                }
            }
            return false;
        }

        protected virtual bool OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            false;

        protected virtual bool OnSysMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            if ((this._IsOpen && (!this.GetDesignMode() && (this._MenuContainer.Popup != null))) && !this._MenuContainer.Popup.Bounds.Contains(Control.MousePosition))
            {
                this.SetIsOpen(false, eEventSource.Mouse);
            }
            return false;
        }

        private void PaintParentControlOnBackground(Graphics g)
        {
            Control parent = base.Parent;
            if (parent != null)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                using (Bitmap bitmap = new Bitmap(parent.Width, parent.Height, g))
                {
                    parent.DrawToBitmap(bitmap, parent.ClientRectangle);
                    g.TranslateTransform((float) -base.Left, (float) -base.Top);
                    g.DrawImage(bitmap, Point.Empty);
                    g.TranslateTransform((float) base.Left, (float) base.Top);
                }
            }
        }

        private void ParentDeactivate(object sender, EventArgs e)
        {
            Form form = base.FindForm();
            if ((form != null) && (form.WindowState == FormWindowState.Minimized))
            {
                ((IOwner) this).OnApplicationDeactivate();
            }
        }

        private void ParentResize(object sender, EventArgs e)
        {
            Form form = base.FindForm();
            if ((form != null) && (form.WindowState == FormWindowState.Minimized))
            {
                ((IOwner) this).OnApplicationDeactivate();
            }
        }

        private bool ProcessShortcut(eShortcut key)
        {
            if (!this._ShortcutsEnabled || !base.Enabled)
            {
                return false;
            }
            Form objA = base.FindForm();
            if (((objA == null) || (((!ReferenceEquals(objA, Form.ActiveForm) && (objA.MdiParent == null)) || ((objA.MdiParent != null) && !ReferenceEquals(objA.MdiParent.ActiveMdiChild, objA))) && !objA.IsMdiContainer)) || ((Form.ActiveForm != null) && (Form.ActiveForm.Modal && !ReferenceEquals(Form.ActiveForm, objA))))
            {
                return false;
            }
            bool flag = BarFunctions.ProcessItemsShortcuts(key, this._ShortcutTable);
            return (!this._DispatchShortcuts && flag);
        }

        private void RadialMenuClosed(object sender, EventArgs e)
        {
            this._IsOpen = false;
            this.OnMenuClosed(EventArgs.Empty);
        }

        private void RadialMenuOpened(object sender, EventArgs e)
        {
            this.OnMenuOpened(EventArgs.Empty);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDesignMode(bool mode)
        {
            this._DesignModeInternal = mode;
            this._MenuContainer.SetDesignMode(mode);
        }

        public void SetIsOpen(bool isOpen, eEventSource source)
        {
            if (isOpen != this._IsOpen)
            {
                if (isOpen)
                {
                    CancelableEventSourceArgs e = new CancelableEventSourceArgs(source);
                    this.OnBeforeMenuOpen(e);
                    if (e.Cancel)
                    {
                        return;
                    }
                }
                else
                {
                    CancelableEventSourceArgs e = new CancelableEventSourceArgs(source);
                    this.OnBeforeMenuClose(e);
                    if (e.Cancel)
                    {
                        return;
                    }
                }
                bool oldValue = this._IsOpen;
                this._IsOpen = isOpen;
                this._MenuContainer.Expanded = isOpen;
                this.OnIsOpenChanged(oldValue, isOpen);
            }
        }

        private void UpdateScaleFactor()
        {
            if (base.IsHandleCreated)
            {
                if (!this._AutoScale)
                {
                    this._MenuContainer.ScaleFactor = new SizeF(1f, 1f);
                }
                else
                {
                    using (Graphics graphics = base.CreateGraphics())
                    {
                        SizeF ef = new SizeF(graphics.DpiX / 96f, graphics.DpiY / 96f);
                        if (ef.Width != 1f)
                        {
                            this._MenuContainer.ScaleFactor = ef;
                        }
                    }
                }
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x2e0)
            {
                this.UpdateScaleFactor();
            }
            base.WndProc(ref m);
        }

        [Description("Specifies the width of the sub-menu edge around the radial menu."), DefaultValue(0x12), Category("Appearance")]
        public int SubMenuEdgeWidth
        {
            get => 
                this._MenuContainer.SubMenuEdgeWidth;
            set => 
                this._MenuContainer.SubMenuEdgeWidth = value;
        }

        [Description("Indicates spacing between sub-menu marking edge and the item."), DefaultValue(3), Category("Appearance")]
        public int SubMenuEdgeItemSpacing
        {
            get => 
                this._MenuContainer.SubMenuEdgeItemSpacing;
            set => 
                this._MenuContainer.SubMenuEdgeItemSpacing = value;
        }

        [DefaultValue(180), Category("Appearance"), Description("Radial menu diameter.")]
        public int Diameter
        {
            get => 
                this._MenuContainer.Diameter;
            set => 
                this._MenuContainer.Diameter = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Appearance"), Description("Gets reference to colors used by the radial menu.")]
        public RadialMenuColorTable Colors =>
            this._MenuContainer.Colors;

        [Description("Indicates the size of the back symbol that is displayed on center of radial menu"), Browsable(false), DefaultValue(0x12)]
        public int BackButtonSymbolSize
        {
            get => 
                this._MenuContainer.BackButtonSymbolSize;
            set => 
                this._MenuContainer.BackButtonSymbolSize = value;
        }

        [Description("Specifies the back button symbol."), DefaultValue(""), Category("Appearance")]
        public string BackButtonSymbol
        {
            get => 
                this._MenuContainer.BackButtonSymbol;
            set => 
                this._MenuContainer.BackButtonSymbol = value;
        }

        [DefaultValue(0x20), Category("Appearance"), Description("Indicates diameter of center button of radial menu.")]
        public int CenterButtonDiameter
        {
            get => 
                this._MenuContainer.CenterButtonDiameter;
            set => 
                this._MenuContainer.CenterButtonDiameter = value;
        }

        [Description("Specifies the maximum pie part angle an item will occupy. Maximum is 180, minimum is 1 degree."), Category("Appearance"), DefaultValue(90)]
        public int MaxItemPieAngle
        {
            get => 
                this._MenuContainer.MaxItemPieAngle;
            set => 
                this._MenuContainer.MaxItemPieAngle = value;
        }

        [Description("Indicates maximum radial angle single item in menu can consume. Max value is 180."), DefaultValue(0), Category("Appearance")]
        public int MaxItemRadialAngle
        {
            get => 
                this._MenuContainer.MaxItemRadialAngle;
            set => 
                this._MenuContainer.MaxItemRadialAngle = value;
        }

        [Category("Behavior"), Browsable(false), Description("Indicates the position of top-left corner of radial menu when shown in screen coordinates"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Point MenuLocation
        {
            get => 
                this._MenuContainer.MenuLocation;
            set => 
                this._MenuContainer.MenuLocation = value;
        }

        [Description("Indicates image displayed in center of the radial menu."), DefaultValue((string) null), Category("Appearance")]
        public System.Drawing.Image Image
        {
            get => 
                this._Image;
            set
            {
                if (!ReferenceEquals(value, this._Image))
                {
                    System.Drawing.Image oldValue = this._Image;
                    this._Image = value;
                    this.OnImageChanged(oldValue, value);
                }
            }
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates image displayed in center of the radial menu.  When set, it overrides any Image settings."), Category("Appearance"), DefaultValue("")]
        public string Symbol
        {
            get => 
                this._MenuContainer.Symbol;
            set
            {
                this._MenuContainer.Symbol = value;
                this._SymbolTextSize = Size.Empty;
                base.Invalidate();
            }
        }

        [Category("Appearance"), DefaultValue((float) 0f), Description("Indicates the size of the symbol in points.")]
        public float SymbolSize
        {
            get => 
                this._MenuContainer.SymbolSize;
            set
            {
                this._MenuContainer.SymbolSize = value;
                this._SymbolTextSize = Size.Empty;
                base.Invalidate();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsOpen
        {
            get => 
                this._IsOpen;
            set
            {
                if (value != this._IsOpen)
                {
                    this.SetIsOpen(value, eEventSource.Code);
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(false)]
        public SubItemsCollection Items =>
            this._MenuContainer.SubItems;

        protected override Size DefaultSize =>
            new Size(0x1c, 0x1c);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool ShortcutsEnabled
        {
            get => 
                this._ShortcutsEnabled;
            set => 
                this._ShortcutsEnabled = value;
        }

        [Description("Indicates whether radial menu is closed automatically when app is deactivated"), Category("Behavior"), DefaultValue(true), Browsable(false)]
        public bool CloseMenuOnAppDeactivate
        {
            get => 
                this._CloseMenuOnAppDeactivate;
            set => 
                this._CloseMenuOnAppDeactivate = value;
        }

        [Category("Behavior"), Description("Gets or sets whether hooks are used for internal DotNetBar system functionality. Using hooks is recommended only if DotNetBar is used in hybrid environments like Visual Studio designers or IE."), DefaultValue(false), Browsable(false)]
        public bool UseHook
        {
            get => 
                this._UseHook;
            set => 
                this._UseHook = value;
        }

        [Category("Appearance"), Description("Indicates the radial menu type."), DefaultValue(0)]
        public eRadialMenuType MenuType
        {
            get => 
                this._MenuContainer.MenuType;
            set => 
                this._MenuContainer.MenuType = value;
        }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether control automatically scales the items if the parent Form performs scaling due to AutoScale settings.")]
        public bool AutoScale
        {
            get => 
                this._AutoScale;
            set
            {
                this._AutoScale = value;
                this.UpdateScaleFactor();
            }
        }

        bool IMessageHandlerClient.IsModal
        {
            get
            {
                Form form = base.FindForm();
                return ((form != null) && form.Modal);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool HasRegisteredPopups =>
            this._MenuContainer.Expanded;

        [Description("Indicates whether shortucts handled by items are dispatched to the next handler or control."), Category("Behavior"), Browsable(false), DefaultValue(false)]
        public bool DispatchShortcuts
        {
            get => 
                this._DispatchShortcuts;
            set => 
                this._DispatchShortcuts = value;
        }

        protected bool IsParentFormActive
        {
            get
            {
                Form objA = base.FindForm();
                return ((objA != null) ? (!objA.IsMdiChild ? ReferenceEquals(objA, Form.ActiveForm) : ((objA.MdiParent != null) ? ReferenceEquals(objA.MdiParent.ActiveMdiChild, objA) : false)) : false);
            }
        }

        Form IOwner.ParentForm
        {
            get => 
                base.FindForm();
            set
            {
            }
        }

        ImageList IOwner.Images
        {
            get => 
                null;
            set
            {
            }
        }

        ImageList IOwner.ImagesMedium
        {
            get => 
                null;
            set
            {
            }
        }

        ImageList IOwner.ImagesLarge
        {
            get => 
                null;
            set
            {
            }
        }

        BaseItem IOwner.DragItem
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        bool IOwner.DragInProgress
        {
            get
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        [Description("Indicates whether items show tooltips."), DefaultValue(true), Category("Behavior")]
        public bool ShowToolTips
        {
            get => 
                this._ShowToolTips;
            set => 
                this._ShowToolTips = value;
        }

        [Browsable(true), Description("Indicates whether item shortcut is displayed in Tooltips."), DefaultValue(false), Category("Behavior")]
        public virtual bool ShowShortcutKeysInToolTips
        {
            get => 
                this._ShowShortcutKeysInToolTips;
            set => 
                this._ShowShortcutKeysInToolTips = value;
        }

        [Browsable(true), Category("Behavior"), Description("Indicates whether accelerator letters for buttons are underlined regardless of current Windows settings."), DefaultValue(false)]
        public bool AlwaysDisplayKeyAccelerators
        {
            get => 
                this._AlwaysDisplayKeyAccelerators;
            set
            {
                if (this._AlwaysDisplayKeyAccelerators != value)
                {
                    this._AlwaysDisplayKeyAccelerators = value;
                    base.Invalidate();
                }
            }
        }

        Form IOwner.ActiveMdiChild
        {
            get
            {
                Form form = base.FindForm();
                return ((form != null) ? (!form.IsMdiContainer ? null : form.ActiveMdiChild) : null);
            }
        }

        bool IOwner.ShowResetButton
        {
            get => 
                false;
            set
            {
                throw new Exception("The method or operation is not implemented.");
            }
        }

        bool IOwner.DesignMode =>
            base.DesignMode;

        [Description("Gets or sets whether gray-scale algorithm is used to create automatic gray-scale images."), Category("Appearance"), Browsable(true), DefaultValue(true)]
        public bool DisabledImagesGrayScale
        {
            get => 
                this._DisabledImagesGrayScale;
            set => 
                this._DisabledImagesGrayScale = value;
        }
    }
}

