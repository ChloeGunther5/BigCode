namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Threading;
    using System.Windows.Forms;

    public abstract class PopupItemControl : Control, IThemeCache, IMessageHandlerClient, IOwnerMenuSupport, IOwner, IRenderingSupport, IAccessibilitySupport, IOwnerLocalize
    {
        private EventHandler PopupContainerLoad;
        private EventHandler PopupContainerUnload;
        private EventHandler PopupOpen;
        private EventHandler PopupClose;
        private EventHandler PopupShowing;
        private DotNetBarManager.LocalizeStringEventHandler LocalizeString;
        private PopupItem m_PopupItem;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private bool m_AntiAlias;
        private bool m_FilterInstalled;
        private bool m_MenuEventSupport;
        private bool m_MenuFocus;
        private System.Windows.Forms.Timer m_ActiveWindowTimer;
        private IntPtr m_ForegroundWindow = IntPtr.Zero;
        private IntPtr m_ActiveWindow = IntPtr.Zero;
        private Hashtable m_ShortcutTable = new Hashtable();
        private BaseItem m_ExpandedItem;
        private BaseItem m_FocusItem;
        private ImageList m_ImageList;
        private ImageList m_ImageListMedium;
        private ImageList m_ImageListLarge;
        private bool m_DisabledImagesGrayScale = true;
        private ThemeWindow m_ThemeWindow;
        private ThemeRebar m_ThemeRebar;
        private ThemeToolbar m_ThemeToolbar;
        private ThemeHeader m_ThemeHeader;
        private ThemeScrollBar m_ThemeScrollBar;
        private ThemeExplorerBar m_ThemeExplorerBar;
        private ThemeProgress m_ThemeProgress;
        private ThemeButton m_ThemeButton;
        private BaseItem m_DoDefaultActionItem;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode = eRenderMode.Global;
        private bool m_UseHook;
        private Hook m_Hook;
        private ArrayList m_RegisteredPopups = new ArrayList();
        private PopupDelayedClose m_DelayClose;

        public event DotNetBarManager.LocalizeStringEventHandler LocalizeString
        {
            add
            {
                DotNetBarManager.LocalizeStringEventHandler localizeString = this.LocalizeString;
                while (true)
                {
                    DotNetBarManager.LocalizeStringEventHandler comparand = localizeString;
                    DotNetBarManager.LocalizeStringEventHandler handler3 = comparand + value;
                    localizeString = Interlocked.CompareExchange<DotNetBarManager.LocalizeStringEventHandler>(ref this.LocalizeString, handler3, comparand);
                    if (ReferenceEquals(localizeString, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                DotNetBarManager.LocalizeStringEventHandler localizeString = this.LocalizeString;
                while (true)
                {
                    DotNetBarManager.LocalizeStringEventHandler comparand = localizeString;
                    DotNetBarManager.LocalizeStringEventHandler handler3 = comparand - value;
                    localizeString = Interlocked.CompareExchange<DotNetBarManager.LocalizeStringEventHandler>(ref this.LocalizeString, handler3, comparand);
                    if (ReferenceEquals(localizeString, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when popup item is closing.")]
        public event EventHandler PopupClose
        {
            add
            {
                EventHandler popupClose = this.PopupClose;
                while (true)
                {
                    EventHandler comparand = popupClose;
                    EventHandler handler3 = comparand + value;
                    popupClose = Interlocked.CompareExchange<EventHandler>(ref this.PopupClose, handler3, comparand);
                    if (ReferenceEquals(popupClose, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler popupClose = this.PopupClose;
                while (true)
                {
                    EventHandler comparand = popupClose;
                    EventHandler handler3 = comparand - value;
                    popupClose = Interlocked.CompareExchange<EventHandler>(ref this.PopupClose, handler3, comparand);
                    if (ReferenceEquals(popupClose, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when popup of type container is loading.")]
        public event EventHandler PopupContainerLoad
        {
            add
            {
                EventHandler popupContainerLoad = this.PopupContainerLoad;
                while (true)
                {
                    EventHandler comparand = popupContainerLoad;
                    EventHandler handler3 = comparand + value;
                    popupContainerLoad = Interlocked.CompareExchange<EventHandler>(ref this.PopupContainerLoad, handler3, comparand);
                    if (ReferenceEquals(popupContainerLoad, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler popupContainerLoad = this.PopupContainerLoad;
                while (true)
                {
                    EventHandler comparand = popupContainerLoad;
                    EventHandler handler3 = comparand - value;
                    popupContainerLoad = Interlocked.CompareExchange<EventHandler>(ref this.PopupContainerLoad, handler3, comparand);
                    if (ReferenceEquals(popupContainerLoad, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when popup of type container is unloading.")]
        public event EventHandler PopupContainerUnload
        {
            add
            {
                EventHandler popupContainerUnload = this.PopupContainerUnload;
                while (true)
                {
                    EventHandler comparand = popupContainerUnload;
                    EventHandler handler3 = comparand + value;
                    popupContainerUnload = Interlocked.CompareExchange<EventHandler>(ref this.PopupContainerUnload, handler3, comparand);
                    if (ReferenceEquals(popupContainerUnload, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler popupContainerUnload = this.PopupContainerUnload;
                while (true)
                {
                    EventHandler comparand = popupContainerUnload;
                    EventHandler handler3 = comparand - value;
                    popupContainerUnload = Interlocked.CompareExchange<EventHandler>(ref this.PopupContainerUnload, handler3, comparand);
                    if (ReferenceEquals(popupContainerUnload, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when popup item is about to open.")]
        public event EventHandler PopupOpen
        {
            add
            {
                EventHandler popupOpen = this.PopupOpen;
                while (true)
                {
                    EventHandler comparand = popupOpen;
                    EventHandler handler3 = comparand + value;
                    popupOpen = Interlocked.CompareExchange<EventHandler>(ref this.PopupOpen, handler3, comparand);
                    if (ReferenceEquals(popupOpen, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler popupOpen = this.PopupOpen;
                while (true)
                {
                    EventHandler comparand = popupOpen;
                    EventHandler handler3 = comparand - value;
                    popupOpen = Interlocked.CompareExchange<EventHandler>(ref this.PopupOpen, handler3, comparand);
                    if (ReferenceEquals(popupOpen, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs just before popup window is shown.")]
        public event EventHandler PopupShowing
        {
            add
            {
                EventHandler popupShowing = this.PopupShowing;
                while (true)
                {
                    EventHandler comparand = popupShowing;
                    EventHandler handler3 = comparand + value;
                    popupShowing = Interlocked.CompareExchange<EventHandler>(ref this.PopupShowing, handler3, comparand);
                    if (ReferenceEquals(popupShowing, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler popupShowing = this.PopupShowing;
                while (true)
                {
                    EventHandler comparand = popupShowing;
                    EventHandler handler3 = comparand - value;
                    popupShowing = Interlocked.CompareExchange<EventHandler>(ref this.PopupShowing, handler3, comparand);
                    if (ReferenceEquals(popupShowing, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public PopupItemControl()
        {
            PainterFactory.InitFactory();
            if (!ColorFunctions.ColorsLoaded)
            {
                NativeFunctions.RefreshSettings();
                NativeFunctions.OnDisplayChange();
                ColorFunctions.LoadColors();
            }
            this.m_PopupItem = this.CreatePopupItem();
            this.m_PopupItem.GlobalItem = false;
            this.m_PopupItem.ContainerControl = this;
            this.m_PopupItem.Style = eDotNetBarStyle.Office2007;
            this.m_PopupItem.SetOwner(this);
            this.m_ColorScheme = new FastReport.DevComponents.DotNetBar.ColorScheme(this.m_PopupItem.EffectiveStyle);
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            base.SetStyle(ControlStyles.ContainerControl, false);
            base.SetStyle(ControlStyles.Selectable, true);
        }

        private void ActiveWindowTimer_Tick(object sender, EventArgs e)
        {
            if (this.m_ActiveWindowTimer != null)
            {
                IntPtr activeWindow = NativeFunctions.GetActiveWindow();
                if ((NativeFunctions.GetForegroundWindow() != this.m_ForegroundWindow) || (activeWindow != this.m_ActiveWindow))
                {
                    Control parent = FromChildHandle(activeWindow);
                    if (parent != null)
                    {
                        do
                        {
                            if ((parent is MenuPanel) || ((parent is Bar) || ((parent is PopupContainer) || (parent is PopupContainerControl))))
                            {
                                return;
                            }
                            parent = parent.Parent;
                        }
                        while ((parent != null) && (parent.Parent != null));
                    }
                    this.m_ActiveWindowTimer.Stop();
                    this.OnActiveWindowChanged();
                }
            }
        }

        protected virtual void AdjustSize()
        {
        }

        private void ClosePopups()
        {
            foreach (PopupItem item in new ArrayList(this.m_RegisteredPopups))
            {
                item.ClosePopup();
            }
        }

        public Graphics CreateGraphics()
        {
            Graphics graphics = base.CreateGraphics();
            if (this.m_AntiAlias)
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                if (!SystemInformation.IsFontSmoothingEnabled)
                {
                    graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                }
            }
            return graphics;
        }

        protected abstract PopupItem CreatePopupItem();
        internal void DesignerNewItemAdded()
        {
            this.GetDelayClose().EraseDelayClose();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.m_PopupItem != null))
            {
                this.m_PopupItem.Dispose();
            }
            base.Dispose(disposing);
        }

        private void DisposeThemes()
        {
            if (this.m_ThemeWindow != null)
            {
                this.m_ThemeWindow.Dispose();
                this.m_ThemeWindow = null;
            }
            if (this.m_ThemeRebar != null)
            {
                this.m_ThemeRebar.Dispose();
                this.m_ThemeRebar = null;
            }
            if (this.m_ThemeToolbar != null)
            {
                this.m_ThemeToolbar.Dispose();
                this.m_ThemeToolbar = null;
            }
            if (this.m_ThemeHeader != null)
            {
                this.m_ThemeHeader.Dispose();
                this.m_ThemeHeader = null;
            }
            if (this.m_ThemeScrollBar != null)
            {
                this.m_ThemeScrollBar.Dispose();
                this.m_ThemeScrollBar = null;
            }
            if (this.m_ThemeProgress != null)
            {
                this.m_ThemeProgress.Dispose();
                this.m_ThemeProgress = null;
            }
            if (this.m_ThemeExplorerBar != null)
            {
                this.m_ThemeExplorerBar.Dispose();
                this.m_ThemeExplorerBar = null;
            }
            if (this.m_ThemeButton != null)
            {
                this.m_ThemeButton.Dispose();
                this.m_ThemeButton = null;
            }
        }

        bool IMessageHandlerClient.OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            this.OnKeyDown(hWnd, wParam, lParam);

        bool IMessageHandlerClient.OnMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            if (this.m_RegisteredPopups.Count == 0)
            {
                return false;
            }
            BaseItem[] array = new BaseItem[this.m_RegisteredPopups.Count];
            this.m_RegisteredPopups.CopyTo(array);
            int index = array.Length - 1;
            while (true)
            {
                if (index >= 0)
                {
                    PopupItem item = array[index] as PopupItem;
                    bool flag = item.IsAnyOnHandle(hWnd);
                    if (!flag)
                    {
                        Control parent = FromChildHandle(hWnd);
                        if (parent == null)
                        {
                            if (NativeFunctions.GetClassName(hWnd).ToLower().IndexOf("combolbox") >= 0)
                            {
                                flag = true;
                            }
                        }
                        else
                        {
                            if (parent is MenuPanel)
                            {
                                flag = true;
                            }
                            else
                            {
                                while (parent.Parent != null)
                                {
                                    parent = parent.Parent;
                                    if ((parent.GetType().FullName.IndexOf("DropDownHolder") >= 0) || ((parent is MenuPanel) || (parent is PopupContainerControl)))
                                    {
                                        flag = true;
                                        break;
                                    }
                                }
                            }
                            flag ??= item.IsAnyOnHandle(parent.Handle);
                        }
                    }
                    if (!flag)
                    {
                        Control popupControl = item.PopupControl;
                        if (popupControl != null)
                        {
                            while (popupControl.Parent != null)
                            {
                                popupControl = popupControl.Parent;
                            }
                        }
                        if ((popupControl != null) && popupControl.Bounds.Contains(Control.MousePosition))
                        {
                            flag = true;
                        }
                    }
                    if (!flag && (!item.Displayed || !item.DisplayRectangle.Contains(base.PointToClient(Control.MousePosition))))
                    {
                        if (this.GetDesignMode())
                        {
                            this.GetDelayClose().DelayClose(item);
                        }
                        else
                        {
                            item.ClosePopup();
                        }
                        if (this.m_RegisteredPopups.Count != 0)
                        {
                            index--;
                            continue;
                        }
                    }
                }
                if (this.m_RegisteredPopups.Count == 0)
                {
                    this.MenuFocus = false;
                }
                return false;
            }
        }

        bool IMessageHandlerClient.OnMouseMove(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            if (this.m_RegisteredPopups.Count > 0)
            {
                using (IEnumerator enumerator = this.m_RegisteredPopups.GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (current.Parent == null)
                        {
                            Control popupControl = ((PopupItem) current).PopupControl;
                            if ((popupControl != null) && ((popupControl.Handle != hWnd) && (!current.IsAnyOnHandle(hWnd) && ((popupControl.Parent == null) || (popupControl.Parent.Handle == hWnd)))))
                            {
                                return true;
                            }
                        }
                    }
                }
            }
            return false;
        }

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
                    if (this.m_ShortcutTable.ContainsKey(shortcut))
                    {
                        entry = (ShortcutTableEntry) this.m_ShortcutTable[objItem.Shortcuts[0]];
                    }
                    else
                    {
                        entry = new ShortcutTableEntry(shortcut);
                        this.m_ShortcutTable.Add(entry.Shortcut, entry);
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
        }

        void IOwner.DesignTimeContextMenu(BaseItem objItem)
        {
        }

        BaseItem IOwner.GetExpandedItem() => 
            this.m_ExpandedItem;

        BaseItem IOwner.GetFocusItem() => 
            this.m_FocusItem;

        BaseItem IOwner.GetItem(string ItemName)
        {
            BaseItem subItemByName = BarFunctions.GetSubItemByName(this.m_PopupItem, ItemName);
            return ((subItemByName == null) ? null : subItemByName);
        }

        ArrayList IOwner.GetItems(string ItemName)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByName(this.m_PopupItem, ItemName, list);
            return list;
        }

        ArrayList IOwner.GetItems(string ItemName, System.Type itemType)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByNameAndType(this.m_PopupItem, ItemName, list, itemType);
            return list;
        }

        ArrayList IOwner.GetItems(string ItemName, System.Type itemType, bool useGlobalName)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByNameAndType(this.m_PopupItem, ItemName, list, itemType, useGlobalName);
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
            this.ClosePopups();
        }

        void IOwner.OnParentPositionChanging()
        {
        }

        void IOwner.RemoveShortcutsFromItem(BaseItem objItem)
        {
            ShortcutTableEntry entry = null;
            if (objItem.ShortcutString != "")
            {
                foreach (eShortcut shortcut in objItem.Shortcuts)
                {
                    if (this.m_ShortcutTable.ContainsKey(shortcut))
                    {
                        entry = (ShortcutTableEntry) this.m_ShortcutTable[shortcut];
                        try
                        {
                            entry.Items.Remove(objItem.Id);
                            if (entry.Items.Count == 0)
                            {
                                this.m_ShortcutTable.Remove(entry.Shortcut);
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
            if ((objItem == null) || !(objItem.Parent is PopupItem))
            {
                if (this.m_ExpandedItem != null)
                {
                    if (objItem == null)
                    {
                        BaseItem.CollapseSubItemsTree(this.m_ExpandedItem);
                    }
                    if (this.m_ExpandedItem.Expanded)
                    {
                        this.m_ExpandedItem.Expanded = false;
                    }
                    this.m_ExpandedItem = null;
                }
                this.m_ExpandedItem = objItem;
            }
        }

        void IOwner.SetFocusItem(BaseItem objFocusItem)
        {
            if ((this.m_FocusItem != null) && !ReferenceEquals(this.m_FocusItem, objFocusItem))
            {
                this.m_FocusItem.OnLostFocus();
            }
            this.m_FocusItem = objFocusItem;
            if (this.m_FocusItem != null)
            {
                this.m_FocusItem.OnGotFocus();
            }
        }

        void IOwner.StartItemDrag(BaseItem item)
        {
        }

        void IOwnerLocalize.InvokeLocalizeString(LocalizeEventArgs e)
        {
            if (this.LocalizeString != null)
            {
                this.LocalizeString(this, e);
            }
        }

        void IOwnerMenuSupport.ClosePopups()
        {
            this.ClosePopups();
        }

        void IOwnerMenuSupport.InvokePopupClose(PopupItem item, EventArgs e)
        {
            if (this.PopupClose != null)
            {
                this.PopupClose(item, e);
            }
        }

        void IOwnerMenuSupport.InvokePopupContainerLoad(PopupItem item, EventArgs e)
        {
            if (this.PopupContainerLoad != null)
            {
                this.PopupContainerLoad(item, e);
            }
        }

        void IOwnerMenuSupport.InvokePopupContainerUnload(PopupItem item, EventArgs e)
        {
            if (this.PopupContainerUnload != null)
            {
                this.PopupContainerUnload(item, e);
            }
        }

        void IOwnerMenuSupport.InvokePopupOpen(PopupItem item, PopupOpenEventArgs e)
        {
            if (this.PopupOpen != null)
            {
                this.PopupOpen(item, e);
            }
        }

        void IOwnerMenuSupport.InvokePopupShowing(PopupItem item, EventArgs e)
        {
            if (this.PopupShowing != null)
            {
                this.PopupShowing(item, e);
            }
        }

        void IOwnerMenuSupport.RegisterPopup(PopupItem objPopup)
        {
            this.MenuFocus = true;
            if (!this.m_RegisteredPopups.Contains(objPopup))
            {
                if (this.GetDesignMode() || this.m_UseHook)
                {
                    this.m_Hook ??= new Hook(this);
                }
                else if (!this.m_FilterInstalled)
                {
                    MessageHandler.RegisterMessageClient(this);
                    this.m_FilterInstalled = true;
                }
                if (!this.m_MenuEventSupport)
                {
                    this.MenuEventSupportHook();
                }
                if (this.m_RegisteredPopups.Count == 0)
                {
                    PopupManager.RegisterPopup(this);
                }
                this.m_RegisteredPopups.Add(objPopup);
                if (objPopup.GetOwner() != this)
                {
                    objPopup.SetOwner(this);
                }
            }
        }

        bool IOwnerMenuSupport.RelayMouseHover()
        {
            bool flag;
            using (IEnumerator enumerator = this.m_RegisteredPopups.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        PopupItem current = (PopupItem) enumerator.Current;
                        Control popupControl = current.PopupControl;
                        if ((popupControl == null) || !popupControl.DisplayRectangle.Contains(Control.MousePosition))
                        {
                            continue;
                        }
                        if (popupControl is MenuPanel)
                        {
                            ((MenuPanel) popupControl).InternalMouseHover();
                        }
                        else if (popupControl is Bar)
                        {
                            ((Bar) popupControl).InternalMouseHover();
                        }
                        flag = true;
                    }
                    else
                    {
                        return false;
                    }
                    break;
                }
            }
            return flag;
        }

        void IOwnerMenuSupport.UnregisterPopup(PopupItem objPopup)
        {
            if (this.m_RegisteredPopups.Contains(objPopup))
            {
                this.m_RegisteredPopups.Remove(objPopup);
            }
            if (this.m_RegisteredPopups.Count == 0)
            {
                this.MenuEventSupportUnhook();
                if (this.m_Hook != null)
                {
                    this.m_Hook.Dispose();
                    this.m_Hook = null;
                }
                PopupManager.UnregisterPopup(this);
                this.MenuFocus = false;
            }
        }

        protected internal virtual FastReport.DevComponents.DotNetBar.ColorScheme GetColorScheme()
        {
            if (BarFunctions.IsOffice2007Style(this.Style))
            {
                BaseRenderer renderer = this.GetRenderer();
                if (renderer is Office2007Renderer)
                {
                    return ((Office2007Renderer) renderer).ColorTable.LegacyColors;
                }
            }
            return this.m_ColorScheme;
        }

        private PopupDelayedClose GetDelayClose()
        {
            this.m_DelayClose ??= new PopupDelayedClose();
            return this.m_DelayClose;
        }

        private bool GetDesignMode() => 
            base.DesignMode;

        internal virtual ItemPaintArgs GetItemPaintArgs(Graphics g)
        {
            ItemPaintArgs args = new ItemPaintArgs(this, this, g, this.GetColorScheme()) {
                Renderer = this.GetRenderer()
            };
            args.ButtonStringFormat &= ~(args.ButtonStringFormat & eTextFormat.SingleLine);
            args.ButtonStringFormat |= eTextFormat.EndEllipsis | eTextFormat.WordBreak;
            return args;
        }

        public virtual BaseRenderer GetRenderer()
        {
            if ((this.m_RenderMode == eRenderMode.Global) && (GlobalManager.Renderer != null))
            {
                return GlobalManager.Renderer;
            }
            if (((this.m_RenderMode != eRenderMode.Custom) || (this.m_Renderer == null)) && ((this.m_DefaultRenderer == null) && BarFunctions.IsOffice2007Style(this.Style)))
            {
                this.m_DefaultRenderer = new Office2007Renderer();
            }
            return this.m_Renderer;
        }

        private void ImageListDisposed(object sender, EventArgs e)
        {
            if (sender == this.m_ImageList)
            {
                this.m_ImageList = null;
            }
            else if (sender == this.m_ImageListLarge)
            {
                this.m_ImageListLarge = null;
            }
            else if (sender == this.m_ImageListMedium)
            {
                this.m_ImageListMedium = null;
            }
        }

        internal void InternalAccessibilityNotifyClients(AccessibleEvents accEvent, int childID)
        {
            base.AccessibilityNotifyClients(accEvent, childID);
        }

        protected virtual void InvalidateAutoSize()
        {
        }

        private void MenuEventSupportHook()
        {
            if (!this.m_MenuEventSupport)
            {
                this.m_MenuEventSupport = true;
                Form parentForm = base.FindForm();
                if (parentForm == null)
                {
                    this.m_MenuEventSupport = false;
                }
                else
                {
                    parentForm.Resize += new EventHandler(this.ParentResize);
                    parentForm.Deactivate += new EventHandler(this.ParentDeactivate);
                    DotNetBarManager.RegisterParentMsgHandler(this, parentForm);
                }
            }
        }

        private void MenuEventSupportUnhook()
        {
            if (this.m_MenuEventSupport)
            {
                this.m_MenuEventSupport = false;
                Form parentForm = base.FindForm();
                if (parentForm != null)
                {
                    DotNetBarManager.UnRegisterParentMsgHandler(this, parentForm);
                    parentForm.Resize -= new EventHandler(this.ParentResize);
                    parentForm.Deactivate -= new EventHandler(this.ParentDeactivate);
                }
            }
        }

        protected virtual void OnActiveWindowChanged()
        {
            if (this.MenuFocus)
            {
                this.MenuFocus = false;
            }
        }

        protected override void OnBindingContextChanged(EventArgs e)
        {
            base.OnBindingContextChanged(e);
            if (this.m_PopupItem != null)
            {
                this.m_PopupItem.UpdateBindings();
            }
        }

        protected virtual void OnDotNetBarStyleChanged()
        {
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            if (this.m_PopupItem != null)
            {
                this.m_PopupItem.Enabled = base.Enabled;
            }
            base.OnEnabledChanged(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            if (this.m_PopupItem != null)
            {
                BarUtilities.InvalidateFontChange(this.m_PopupItem);
            }
            base.OnFontChanged(e);
            this.RecalcLayout();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (!this.m_FilterInstalled && !base.DesignMode)
            {
                MessageHandler.RegisterMessageClient(this);
                this.m_FilterInstalled = true;
            }
            if (this.AutoSize)
            {
                this.AdjustSize();
            }
            this.RecalcLayout();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            this.DisposeThemes();
            this.MenuEventSupportUnhook();
            base.OnHandleDestroyed(e);
            if (this.m_FilterInstalled)
            {
                MessageHandler.UnregisterMessageClient(this);
                this.m_FilterInstalled = false;
            }
        }

        protected virtual bool OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            int num = WinApi.ToInt(wParam);
            if ((this.m_RegisteredPopups.Count > 0) && (((BaseItem) this.m_RegisteredPopups[this.m_RegisteredPopups.Count - 1]).Parent == null))
            {
                PopupItem item = (PopupItem) this.m_RegisteredPopups[this.m_RegisteredPopups.Count - 1];
                Control popupControl = item.PopupControl;
                Control parent = FromChildHandle(hWnd);
                if (parent != null)
                {
                    while (parent.Parent != null)
                    {
                        parent = parent.Parent;
                    }
                }
                bool flag = false;
                if ((parent != null) && (item != null))
                {
                    flag = item.IsAnyOnHandle(parent.Handle);
                }
                bool flag2 = ((popupControl == null) || ((parent == null) || (popupControl.Handle != parent.Handle))) ? flag : true;
                if (!flag)
                {
                    Keys keys = (Keys) NativeFunctions.MapVirtualKey((uint) ((int) wParam), 2);
                    keys ??= ((Keys) num);
                    KeyEventArgs objArg = new KeyEventArgs(keys | Control.ModifierKeys);
                    item.InternalKeyDown(objArg);
                    if (objArg.Handled)
                    {
                        flag2 = false;
                    }
                    if (!this.EatMenuFilterKeyDown)
                    {
                        flag2 = true;
                    }
                }
                return !flag2;
            }
            if (this.MenuFocus)
            {
                bool flag3 = true;
                Control parent = FromChildHandle(hWnd);
                if (parent != null)
                {
                    while (true)
                    {
                        if (parent.Parent == null)
                        {
                            if (((parent is MenuPanel) || ((parent is ItemControl) || ((parent is PopupContainer) || (parent is PopupContainerControl)))) && (parent.Handle != hWnd))
                            {
                                flag3 = false;
                            }
                            break;
                        }
                        parent = parent.Parent;
                    }
                }
                if (flag3)
                {
                    Keys keyData = (Keys) NativeFunctions.MapVirtualKey((uint) ((int) wParam), 2);
                    keyData ??= ((Keys) num);
                    this.m_PopupItem.InternalKeyDown(new KeyEventArgs(keyData));
                    return true;
                }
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
            return this.ProcessShortcut((eShortcut) num2);
        }

        protected virtual bool OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            false;

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (base.DesignMode)
            {
                this.m_PopupItem.SetDesignMode(base.DesignMode);
            }
        }

        protected virtual bool OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            if (!this.GetDesignMode())
            {
                int num = WinApi.ToInt(wParam);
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

        public abstract void PerformClick();
        private bool ProcessShortcut(eShortcut key)
        {
            bool flag;
            using (IEnumerator enumerator = this.m_PopupItem.Shortcuts.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        eShortcut current = (eShortcut) enumerator.Current;
                        if (current != key)
                        {
                            continue;
                        }
                        this.PerformClick();
                        flag = true;
                    }
                    else
                    {
                        return BarFunctions.ProcessItemsShortcuts(key, this.m_ShortcutTable);
                    }
                    break;
                }
            }
            return flag;
        }

        public void RecalcLayout()
        {
            this.RecalcSize();
            base.Invalidate();
        }

        protected abstract void RecalcSize();
        protected void RefreshThemes()
        {
            if (this.m_ThemeWindow != null)
            {
                this.m_ThemeWindow.Dispose();
                this.m_ThemeWindow = new ThemeWindow(this);
            }
            if (this.m_ThemeRebar != null)
            {
                this.m_ThemeRebar.Dispose();
                this.m_ThemeRebar = new ThemeRebar(this);
            }
            if (this.m_ThemeToolbar != null)
            {
                this.m_ThemeToolbar.Dispose();
                this.m_ThemeToolbar = new ThemeToolbar(this);
            }
            if (this.m_ThemeHeader != null)
            {
                this.m_ThemeHeader.Dispose();
                this.m_ThemeHeader = new ThemeHeader(this);
            }
            if (this.m_ThemeScrollBar != null)
            {
                this.m_ThemeScrollBar.Dispose();
                this.m_ThemeScrollBar = new ThemeScrollBar(this);
            }
            if (this.m_ThemeProgress != null)
            {
                this.m_ThemeProgress.Dispose();
                this.m_ThemeProgress = new ThemeProgress(this);
            }
            if (this.m_ThemeExplorerBar != null)
            {
                this.m_ThemeExplorerBar.Dispose();
                this.m_ThemeExplorerBar = new ThemeExplorerBar(this);
            }
            if (this.m_ThemeButton != null)
            {
                this.m_ThemeButton.Dispose();
                this.m_ThemeButton = new ThemeButton(this);
            }
        }

        protected virtual void ReleaseActiveWindowTimer()
        {
            if (this.m_ActiveWindowTimer != null)
            {
                System.Windows.Forms.Timer activeWindowTimer = this.m_ActiveWindowTimer;
                this.m_ActiveWindowTimer = null;
                activeWindowTimer.Stop();
                activeWindowTimer.Tick -= new EventHandler(this.ActiveWindowTimer_Tick);
                activeWindowTimer.Dispose();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDesignMode(bool value)
        {
            if (this.m_PopupItem != null)
            {
                this.m_PopupItem.SetDesignMode(value);
            }
        }

        protected virtual void SetupActiveWindowTimer()
        {
            if (this.m_ActiveWindowTimer == null)
            {
                this.m_ActiveWindowTimer = new System.Windows.Forms.Timer();
                this.m_ActiveWindowTimer.Interval = 100;
                this.m_ActiveWindowTimer.Tick += new EventHandler(this.ActiveWindowTimer_Tick);
                this.m_ForegroundWindow = NativeFunctions.GetForegroundWindow();
                this.m_ActiveWindow = NativeFunctions.GetActiveWindow();
                this.m_ActiveWindowTimer.Start();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        private bool ShouldSerializeColorScheme() => 
            this.m_ColorScheme.SchemeChanged;

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x31a)
            {
                this.RefreshThemes();
            }
            else if ((m.Msg == 0x46b) && (this.m_DoDefaultActionItem != null))
            {
                if (!this.m_DoDefaultActionItem._AccessibleExpandAction)
                {
                    this.PerformClick();
                }
                this.m_DoDefaultActionItem.DoAccesibleDefaultAction();
                this.m_DoDefaultActionItem = null;
            }
            base.WndProc(ref m);
        }

        [Description("Specifies the visual style of the button."), Category("Appearance"), DefaultValue(4)]
        public virtual eDotNetBarStyle Style
        {
            get => 
                this.InternalStyle;
            set => 
                this.InternalStyle = value;
        }

        protected eDotNetBarStyle InternalStyle
        {
            get => 
                this.m_PopupItem.Style;
            set
            {
                this.m_ColorScheme.Style = value;
                this.m_PopupItem.Style = value;
                this.OnDotNetBarStyleChanged();
                this.RecalcLayout();
            }
        }

        [Browsable(false), DefaultValue(1)]
        public eRenderMode RenderMode
        {
            get => 
                this.m_RenderMode;
            set
            {
                if (this.m_RenderMode != value)
                {
                    this.m_RenderMode = value;
                    base.Invalidate(true);
                }
            }
        }

        [Browsable(false), DefaultValue((string) null)]
        public BaseRenderer Renderer
        {
            get => 
                this.m_Renderer;
            set => 
                this.m_Renderer = value;
        }

        [Description("Gets or sets whether anti-aliasing is used while painting."), DefaultValue(false), Browsable(true), Category("Appearance")]
        public bool AntiAlias
        {
            get => 
                this.m_AntiAlias;
            set
            {
                if (this.m_AntiAlias != value)
                {
                    this.m_AntiAlias = value;
                    this.InvalidateAutoSize();
                    base.Invalidate();
                }
            }
        }

        [Browsable(false), DevCoBrowsable(false), Category("Appearance"), Description("Gets or sets Bar Color Scheme."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme
        {
            get => 
                this.m_ColorScheme;
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("NULL is not a valid value for this property.");
                }
                this.m_ColorScheme = value;
                if (base.Visible)
                {
                    base.Invalidate();
                }
            }
        }

        [Description("Specifies whether button is drawn using Themes when running on OS that supports themes like Windows XP."), Browsable(true), DevCoBrowsable(true), DefaultValue(false), Category("Appearance")]
        public virtual bool ThemeAware
        {
            get => 
                this.m_PopupItem.ThemeAware;
            set
            {
                this.m_PopupItem.ThemeAware = value;
                this.RecalcLayout();
            }
        }

        protected bool IsThemed =>
            this.ThemeAware && ((this.m_PopupItem.EffectiveStyle != eDotNetBarStyle.Office2000) && (BarFunctions.ThemedOS && Themes.ThemesActive));

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BaseItem InternalItem =>
            this.m_PopupItem;

        [DefaultValue(false), Browsable(false), Category("Behavior"), Description("Gets or sets whether hooks are used for internal DotNetBar system functionality. Using hooks is recommended only if DotNetBar is used in hybrid environments like Visual Studio designers or IE.")]
        public bool UseHook
        {
            get => 
                this.m_UseHook;
            set => 
                this.m_UseHook = value;
        }

        bool IOwnerMenuSupport.PersonalizedAllVisible
        {
            get => 
                false;
            set
            {
            }
        }

        bool IOwnerMenuSupport.ShowFullMenusOnHover
        {
            get => 
                true;
            set
            {
            }
        }

        bool IOwnerMenuSupport.AlwaysShowFullMenus
        {
            get => 
                false;
            set
            {
            }
        }

        bool IOwnerMenuSupport.ShowPopupShadow =>
            true;

        eMenuDropShadow IOwnerMenuSupport.MenuDropShadow
        {
            get => 
                eMenuDropShadow.SystemDefault;
            set
            {
            }
        }

        ePopupAnimation IOwnerMenuSupport.PopupAnimation
        {
            get => 
                ePopupAnimation.SystemDefault;
            set
            {
            }
        }

        bool IOwnerMenuSupport.AlphaBlendShadow
        {
            get => 
                true;
            set
            {
            }
        }

        internal bool MenuFocus
        {
            get => 
                this.m_MenuFocus;
            set
            {
                if (this.m_MenuFocus != value)
                {
                    this.m_MenuFocus = value;
                    if (this.m_MenuFocus)
                    {
                        this.SetupActiveWindowTimer();
                    }
                    else
                    {
                        this.ReleaseActiveWindowTimer();
                        this.ClosePopups();
                    }
                    base.Invalidate();
                }
            }
        }

        bool IMessageHandlerClient.IsModal
        {
            get
            {
                Form objB = base.FindForm();
                return ((objB != null) && (objB.Modal && ReferenceEquals(Form.ActiveForm, objB)));
            }
        }

        protected virtual bool EatMenuFilterKeyDown =>
            true;

        protected bool IsParentFormActive
        {
            get
            {
                Form objA = base.FindForm();
                return ((objA != null) ? (!objA.IsMdiChild ? ReferenceEquals(objA, Form.ActiveForm) : ((objA.MdiParent != null) ? ReferenceEquals(objA.MdiParent.ActiveMdiChild, objA) : false)) : false);
            }
        }

        ThemeWindow IThemeCache.ThemeWindow
        {
            get
            {
                this.m_ThemeWindow ??= new ThemeWindow(this);
                return this.m_ThemeWindow;
            }
        }

        ThemeRebar IThemeCache.ThemeRebar
        {
            get
            {
                this.m_ThemeRebar ??= new ThemeRebar(this);
                return this.m_ThemeRebar;
            }
        }

        ThemeToolbar IThemeCache.ThemeToolbar
        {
            get
            {
                this.m_ThemeToolbar ??= new ThemeToolbar(this);
                return this.m_ThemeToolbar;
            }
        }

        ThemeHeader IThemeCache.ThemeHeader
        {
            get
            {
                this.m_ThemeHeader ??= new ThemeHeader(this);
                return this.m_ThemeHeader;
            }
        }

        ThemeScrollBar IThemeCache.ThemeScrollBar
        {
            get
            {
                this.m_ThemeScrollBar ??= new ThemeScrollBar(this);
                return this.m_ThemeScrollBar;
            }
        }

        ThemeExplorerBar IThemeCache.ThemeExplorerBar
        {
            get
            {
                this.m_ThemeExplorerBar ??= new ThemeExplorerBar(this);
                return this.m_ThemeExplorerBar;
            }
        }

        ThemeProgress IThemeCache.ThemeProgress
        {
            get
            {
                this.m_ThemeProgress ??= new ThemeProgress(this);
                return this.m_ThemeProgress;
            }
        }

        ThemeButton IThemeCache.ThemeButton
        {
            get
            {
                this.m_ThemeButton ??= new ThemeButton(this);
                return this.m_ThemeButton;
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

        bool IOwner.DesignMode =>
            this.GetDesignMode();

        Form IOwner.ActiveMdiChild
        {
            get
            {
                Form form = base.FindForm();
                return ((form != null) ? (!form.IsMdiContainer ? null : form.ActiveMdiChild) : null);
            }
        }

        bool IOwner.AlwaysDisplayKeyAccelerators
        {
            get => 
                true;
            set
            {
            }
        }

        bool IOwner.ShowResetButton
        {
            get => 
                false;
            set
            {
            }
        }

        bool IOwner.DragInProgress =>
            false;

        BaseItem IOwner.DragItem =>
            null;

        [Category("Data"), Browsable(false), Description("ImageList for images used on Items. Images specified here will always be used on menu-items and are by default used on all Bars."), DefaultValue((string) null)]
        public ImageList Images
        {
            get => 
                this.m_ImageList;
            set
            {
                if (this.m_ImageList != null)
                {
                    this.m_ImageList.Disposed -= new EventHandler(this.ImageListDisposed);
                }
                this.m_ImageList = value;
                if (this.m_ImageList != null)
                {
                    this.m_ImageList.Disposed += new EventHandler(this.ImageListDisposed);
                }
            }
        }

        [Browsable(false), Description("ImageList for medium-sized images used on Items."), Category("Data"), DefaultValue((string) null)]
        public ImageList ImagesMedium
        {
            get => 
                this.m_ImageListMedium;
            set
            {
                if (this.m_ImageListMedium != null)
                {
                    this.m_ImageListMedium.Disposed -= new EventHandler(this.ImageListDisposed);
                }
                this.m_ImageListMedium = value;
                if (this.m_ImageListMedium != null)
                {
                    this.m_ImageListMedium.Disposed += new EventHandler(this.ImageListDisposed);
                }
            }
        }

        [Browsable(false), Description("ImageList for large-sized images used on Items."), Category("Data"), DefaultValue((string) null)]
        public ImageList ImagesLarge
        {
            get => 
                this.m_ImageListLarge;
            set
            {
                if (this.m_ImageListLarge != null)
                {
                    this.m_ImageListLarge.Disposed -= new EventHandler(this.ImageListDisposed);
                }
                this.m_ImageListLarge = value;
                if (this.m_ImageListLarge != null)
                {
                    this.m_ImageListLarge.Disposed += new EventHandler(this.ImageListDisposed);
                }
            }
        }

        bool IOwner.ShowToolTips
        {
            get => 
                true;
            set
            {
            }
        }

        bool IOwner.ShowShortcutKeysInToolTips
        {
            get => 
                true;
            set
            {
            }
        }

        [Description("Gets or sets whether gray-scale algorithm is used to create automatic gray-scale images."), Browsable(true), DefaultValue(true), Category("Appearance")]
        public virtual bool DisabledImagesGrayScale
        {
            get => 
                this.m_DisabledImagesGrayScale;
            set => 
                this.m_DisabledImagesGrayScale = value;
        }

        BaseItem IAccessibilitySupport.DoDefaultActionItem
        {
            get => 
                this.m_DoDefaultActionItem;
            set => 
                this.m_DoDefaultActionItem = value;
        }
    }
}

