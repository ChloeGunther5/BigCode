namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Events;
    using FastReport.DevComponents.DotNetBar.Metro;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;
    using System.Xml;

    [ToolboxItem(false), DesignTimeVisible(false)]
    public abstract class PopupItem : ImageItem, IDesignTimeProvider
    {
        private EventHandler PopupContainerLoad;
        private EventHandler PopupContainerUnload;
        private DotNetBarManager.PopupOpenEventHandler PopupOpen;
        private EventHandler PopupClose;
        private CancelableEventSourceHandler QueryPopupClose;
        private EventHandler PopupFinalized;
        private EventHandler PopupShowing;
        private MenuPanel m_PopupMenu;
        private Bar m_PopupBar;
        private FastReport.DevComponents.DotNetBar.PopupContainerControl m_PopupContainer;
        private bool m_FilterInstalled;
        protected SideBarImage m_SideBar;
        private ePopupType m_PopupType;
        private bool m_WasParentFocused;
        private Size m_OldSubItemsImageSize;
        private int m_PopupWidth;
        private ePersonalizedMenus m_PersonalizedMenus;
        private Point m_PopupLocation;
        private ePopupAnimation m_PopupAnimation;
        private Font m_PopupFont;
        private Control m_SourceControl;
        private ePopupSide m_PopupSide;
        private bool m_PopupPositionAdjusted;
        private bool _VerifyPopupScreenPosition;
        private static readonly Point DefaultPopupOffset = Point.Empty;
        private Point _PopupOffset;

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

        [Description("Occurs after popup item has been closed.")]
        public event EventHandler PopupFinalized
        {
            add
            {
                EventHandler popupFinalized = this.PopupFinalized;
                while (true)
                {
                    EventHandler comparand = popupFinalized;
                    EventHandler handler3 = comparand + value;
                    popupFinalized = Interlocked.CompareExchange<EventHandler>(ref this.PopupFinalized, handler3, comparand);
                    if (ReferenceEquals(popupFinalized, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler popupFinalized = this.PopupFinalized;
                while (true)
                {
                    EventHandler comparand = popupFinalized;
                    EventHandler handler3 = comparand - value;
                    popupFinalized = Interlocked.CompareExchange<EventHandler>(ref this.PopupFinalized, handler3, comparand);
                    if (ReferenceEquals(popupFinalized, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when popup item is about to open.")]
        public event DotNetBarManager.PopupOpenEventHandler PopupOpen
        {
            add
            {
                DotNetBarManager.PopupOpenEventHandler popupOpen = this.PopupOpen;
                while (true)
                {
                    DotNetBarManager.PopupOpenEventHandler comparand = popupOpen;
                    DotNetBarManager.PopupOpenEventHandler handler3 = comparand + value;
                    popupOpen = Interlocked.CompareExchange<DotNetBarManager.PopupOpenEventHandler>(ref this.PopupOpen, handler3, comparand);
                    if (ReferenceEquals(popupOpen, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                DotNetBarManager.PopupOpenEventHandler popupOpen = this.PopupOpen;
                while (true)
                {
                    DotNetBarManager.PopupOpenEventHandler comparand = popupOpen;
                    DotNetBarManager.PopupOpenEventHandler handler3 = comparand - value;
                    popupOpen = Interlocked.CompareExchange<DotNetBarManager.PopupOpenEventHandler>(ref this.PopupOpen, handler3, comparand);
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

        [Description("Occurs before popup is closed and allows you to cancel closing.")]
        public event CancelableEventSourceHandler QueryPopupClose
        {
            add
            {
                CancelableEventSourceHandler queryPopupClose = this.QueryPopupClose;
                while (true)
                {
                    CancelableEventSourceHandler comparand = queryPopupClose;
                    CancelableEventSourceHandler handler3 = comparand + value;
                    queryPopupClose = Interlocked.CompareExchange<CancelableEventSourceHandler>(ref this.QueryPopupClose, handler3, comparand);
                    if (ReferenceEquals(queryPopupClose, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CancelableEventSourceHandler queryPopupClose = this.QueryPopupClose;
                while (true)
                {
                    CancelableEventSourceHandler comparand = queryPopupClose;
                    CancelableEventSourceHandler handler3 = comparand - value;
                    queryPopupClose = Interlocked.CompareExchange<CancelableEventSourceHandler>(ref this.QueryPopupClose, handler3, comparand);
                    if (ReferenceEquals(queryPopupClose, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public PopupItem() : this("", "")
        {
        }

        public PopupItem(string sName) : this(sName, "")
        {
        }

        public PopupItem(string sName, string ItemText) : base(sName, ItemText)
        {
            this.m_PopupWidth = 200;
            this.m_PopupLocation = Point.Empty;
            this.m_PopupAnimation = ePopupAnimation.ManagerControlled;
            this._VerifyPopupScreenPosition = true;
            this._PopupOffset = DefaultPopupOffset;
            this.m_PopupMenu = null;
            this.m_PopupBar = null;
            this.m_FilterInstalled = false;
            this.m_PopupType = ePopupType.Menu;
            this.m_SideBar = new SideBarImage();
            this.m_WasParentFocused = false;
            this.m_OldSubItemsImageSize = Size.Empty;
        }

        public virtual void ClosePopup()
        {
            if (this.m_OldSubItemsImageSize != Size.Empty)
            {
                this.SubItemsImageSize = this.m_OldSubItemsImageSize;
                this.m_OldSubItemsImageSize = Size.Empty;
            }
            IOwnerMenuSupport iOwnerMenuSupport = this.GetIOwnerMenuSupport();
            if (iOwnerMenuSupport != null)
            {
                iOwnerMenuSupport.UnregisterPopup(this);
            }
            this.m_FilterInstalled = false;
            if (this.m_PopupContainer != null)
            {
                if (this.PopupContainerUnload != null)
                {
                    this.PopupContainerUnload(this, new EventArgs());
                }
                if (iOwnerMenuSupport != null)
                {
                    iOwnerMenuSupport.InvokePopupContainerUnload(this, new EventArgs());
                }
            }
            if (((this.m_PopupBar != null) || ((this.m_PopupMenu != null) || (this.m_PopupContainer != null))) && (iOwnerMenuSupport != null))
            {
                this.OnPopupClose(EventArgs.Empty);
            }
            if (this.m_PopupMenu != null)
            {
                if (this.ContainerControl is IKeyTipsControl)
                {
                    (this.ContainerControl as IKeyTipsControl).ShowKeyTips = this.m_PopupMenu.ShowKeyTips;
                    this.m_PopupMenu.ShowKeyTips = false;
                }
                this.m_PopupMenu.Close();
                this.m_PopupMenu.Dispose();
                this.m_PopupMenu = null;
            }
            if (this.m_PopupBar != null)
            {
                this.m_PopupBar.Hide();
                this.m_PopupBar.Dispose();
                this.m_PopupBar = null;
            }
            if (this.m_PopupContainer != null)
            {
                this.m_PopupContainer.Hide();
                this.m_PopupContainer.Dispose();
                this.m_PopupContainer = null;
            }
            this.Expanded = false;
            IOwner owner = base.GetOwner() as IOwner;
            if ((owner != null) && (owner.ParentForm != null))
            {
                owner.ParentForm.Update();
            }
            this.OnPopupFinalized(EventArgs.Empty);
        }

        public override void ContainerLostFocus(bool appLostFocus)
        {
            base.ContainerLostFocus(appLostFocus);
            if (this.Expanded)
            {
                this.Expanded = false;
                if (base.m_Parent != null)
                {
                    base.m_Parent.AutoExpand = false;
                }
            }
        }

        protected override void CopyToItem(BaseItem copy)
        {
            base.CopyToItem(copy);
            PopupItem item = copy as PopupItem;
            item.PopupContainerLoad = this.PopupContainerLoad;
            item.PopupContainerUnload = this.PopupContainerUnload;
            item.PersonalizedMenus = this.PersonalizedMenus;
            item.PopUpSideBar = this.PopUpSideBar;
            item.PopupAnimation = this.PopupAnimation;
            item.PopupSide = this.PopupSide;
            item.PopupWidth = this.PopupWidth;
            item.PopupClose = this.PopupClose;
            item.PopupContainerLoad = this.PopupContainerLoad;
            item.PopupContainerUnload = this.PopupContainerUnload;
            item.PopupFinalized = this.PopupFinalized;
            item.PopupOpen = this.PopupOpen;
            item.PopupShowing = this.PopupShowing;
            item.PopupType = this.PopupType;
            item.PopupWidth = this.PopupWidth;
        }

        public virtual void CreatePopupContainer(bool fireLoadEvents)
        {
            if (this.PopupType != ePopupType.Container)
            {
                throw new InvalidOperationException("Method can only be called for PopupType set to ePopupType.Container");
            }
            if (this.m_PopupContainer == null)
            {
                this.m_PopupContainer = new FastReport.DevComponents.DotNetBar.PopupContainerControl();
                this.m_PopupContainer.Owner = base.GetOwner();
                this.m_PopupContainer.ParentItem = this;
                this.m_PopupContainer.CreateControl();
                this.m_PopupContainer.SetDesignMode(this.DesignMode);
                this.m_PopupContainer.Width = this.m_PopupWidth;
                if (fireLoadEvents)
                {
                    IOwnerMenuSupport iOwnerMenuSupport = this.GetIOwnerMenuSupport();
                    if (this.PopupContainerLoad != null)
                    {
                        this.PopupContainerLoad(this, new EventArgs());
                    }
                    if (iOwnerMenuSupport != null)
                    {
                        iOwnerMenuSupport.InvokePopupContainerLoad(this, new EventArgs());
                    }
                    this.m_PopupContainer.RecalcSize();
                }
            }
        }

        public override void Deserialize(ItemSerializationContext context)
        {
            base.Deserialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            this.m_PopupType = (ePopupType) XmlConvert.ToInt32(itemXmlElement.GetAttribute("PopupType"));
            this.m_PopupWidth = XmlConvert.ToInt32(itemXmlElement.GetAttribute("PopupWidth"));
            this.m_PersonalizedMenus = (ePersonalizedMenus) XmlConvert.ToInt32(itemXmlElement.GetAttribute("PersonalizedMenus"));
            this.m_PopupAnimation = !itemXmlElement.HasAttribute("panim") ? ePopupAnimation.SystemDefault : ((ePopupAnimation) XmlConvert.ToInt32(itemXmlElement.GetAttribute("panim")));
            this.m_PopupFont = null;
            if (itemXmlElement.HasAttribute("fontname"))
            {
                string attribute = itemXmlElement.GetAttribute("fontname");
                float emSize = XmlConvert.ToSingle(itemXmlElement.GetAttribute("fontemsize"));
                FontStyle style = (FontStyle) XmlConvert.ToInt32(itemXmlElement.GetAttribute("fontstyle"));
                try
                {
                    this.m_PopupFont = new Font(attribute, emSize, style);
                }
                catch (Exception)
                {
                    this.m_PopupFont = null;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (this.Expanded)
            {
                this.ClosePopup();
            }
            base.Dispose(disposing);
        }

        public void DrawReversibleMarker(int iPos, bool Before)
        {
            if (this.Expanded)
            {
                if (this.m_PopupMenu != null)
                {
                    this.m_PopupMenu.DrawReversibleMarker(iPos, Before);
                }
                else if (this.m_PopupBar != null)
                {
                    ((IDesignTimeProvider) this.m_PopupBar.Items).DrawReversibleMarker(iPos, Before);
                }
            }
        }

        private Point GetDisplayLocation()
        {
            Point empty = Point.Empty;
            if ((this.Parent != null) || (this.ContainerControl is ButtonX))
            {
                if (this.m_PopupSide == ePopupSide.Right)
                {
                    empty.X = base.m_Rect.Right;
                    empty.Y = base.m_Rect.Top;
                }
                else if (this.m_PopupSide == ePopupSide.Left)
                {
                    Size popupSize = this.PopupSize;
                    empty.X = base.m_Rect.Left - popupSize.Width;
                    empty.Y = base.m_Rect.Top;
                }
                else if (this.m_PopupSide == ePopupSide.Top)
                {
                    Size popupSize = this.PopupSize;
                    empty.Y = base.m_Rect.Top - popupSize.Height;
                    empty.X = (popupSize.Width <= base.m_Rect.Width) ? (base.m_Rect.Right - popupSize.Width) : base.m_Rect.Left;
                }
                else if (this.m_PopupSide == ePopupSide.Bottom)
                {
                    Size popupSize = this.PopupSize;
                    empty.Y = base.m_Rect.Bottom;
                    empty.X = (popupSize.Width <= base.m_Rect.Width) ? (base.m_Rect.Right - popupSize.Width) : base.m_Rect.Left;
                }
            }
            return empty;
        }

        public InsertPosition GetInsertPosition(Point pScreen, BaseItem DragItem) => 
            this.Expanded ? ((this.m_PopupMenu == null) ? this.m_PopupBar?.ItemsContainer.GetInsertPosition(pScreen, DragItem) : this.m_PopupMenu.GetInsertPosition(pScreen, DragItem)) : null;

        protected internal IOwnerMenuSupport GetIOwnerMenuSupport() => 
            base.GetOwner() as IOwnerMenuSupport;

        public void InsertItemAt(BaseItem objItem, int iPos, bool Before)
        {
            if (this.Expanded)
            {
                if (this.m_PopupMenu != null)
                {
                    this.m_PopupMenu.InsertItemAt(objItem, iPos, Before);
                }
                else
                {
                    ((IDesignTimeProvider) this.m_PopupBar.Items).InsertItemAt(objItem, iPos, Before);
                }
            }
        }

        public override void InternalKeyDown(KeyEventArgs objArg)
        {
            if (!this.Expanded)
            {
                base.InternalKeyDown(objArg);
            }
            else if (this.m_PopupMenu == null)
            {
                if (this.m_PopupBar != null)
                {
                    this.m_PopupBar.ExKeyDown(objArg);
                }
                else
                {
                    FastReport.DevComponents.DotNetBar.PopupContainerControl popupContainer = this.m_PopupContainer;
                }
            }
            else
            {
                if (this.m_PopupMenu.FocusedItem() != null)
                {
                    this.m_PopupMenu.FocusedItem().InternalKeyDown(objArg);
                }
                if (this.m_PopupMenu != null)
                {
                    this.m_PopupMenu.ExKeyDown(objArg);
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            base.InternalMouseMove(objArg);
            if (this.Expanded && ((this.m_PopupMenu != null) && !this.DesignMode))
            {
                Control containerControl = this.ContainerControl as Control;
                MenuPanel popupMenu = this.m_PopupMenu;
                if (containerControl != null)
                {
                    Point p = containerControl.PointToScreen(new Point(objArg.X, objArg.Y));
                    if ((popupMenu != null) && !popupMenu.IsDisposed)
                    {
                        p = popupMenu.PointToClient(p);
                        popupMenu.InternalMouseMove(new MouseEventArgs(objArg.Button, objArg.Clicks, p.X, p.Y, objArg.Delta));
                    }
                }
            }
            else if (this.Expanded && ((this.m_PopupBar != null) && !this.DesignMode))
            {
                Control containerControl = this.ContainerControl as Control;
                Bar popupBar = this.m_PopupBar;
                if (containerControl != null)
                {
                    Point p = containerControl.PointToScreen(new Point(objArg.X, objArg.Y));
                    if ((popupBar != null) && !popupBar.IsDisposed)
                    {
                        p = popupBar.PointToClient(p);
                        popupBar.InternalMouseMove(new MouseEventArgs(MouseButtons.None, objArg.Clicks, p.X, p.Y, objArg.Delta));
                    }
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            base.InternalMouseUp(objArg);
            if (this.Expanded && ((this.m_PopupMenu != null) && !this.DesignMode))
            {
                Control containerControl = this.ContainerControl as Control;
                if (containerControl != null)
                {
                    Point p = containerControl.PointToScreen(new Point(objArg.X, objArg.Y));
                    p = this.m_PopupMenu.PointToClient(p);
                    this.m_PopupMenu.InternalMouseUp(new MouseEventArgs(objArg.Button, objArg.Clicks, p.X, p.Y, objArg.Delta));
                }
            }
            else if (this.Expanded && ((this.m_PopupBar != null) && !this.DesignMode))
            {
                Control containerControl = this.ContainerControl as Control;
                if (containerControl != null)
                {
                    Point p = containerControl.PointToScreen(new Point(objArg.X, objArg.Y));
                    p = this.m_PopupBar.PointToClient(p);
                    this.m_PopupBar.InternalMouseUp(new MouseEventArgs(objArg.Button, objArg.Clicks, p.X, p.Y, objArg.Delta));
                }
            }
        }

        protected internal override bool IsAnyOnHandle(IntPtr iHandle)
        {
            bool flag = base.IsAnyOnHandle(iHandle);
            if (!flag && ((this.m_PopupContainer != null) && (this.m_PopupContainer.Handle == iHandle)))
            {
                flag = true;
            }
            return flag;
        }

        protected internal override void OnAfterItemRemoved(BaseItem objItem)
        {
            base.OnAfterItemRemoved(objItem);
            if (this.Expanded && (objItem == null))
            {
                this.Expanded = false;
            }
            if ((this.m_PopupMenu != null) && !this.SuspendLayout)
            {
                this.m_PopupMenu.RecalcSize();
            }
            else if ((this.m_PopupBar != null) && !this.SuspendLayout)
            {
                this.m_PopupBar.RecalcLayout();
            }
        }

        protected internal override void OnBeforeItemRemoved(BaseItem objItem)
        {
            base.OnBeforeItemRemoved(objItem);
            if ((this.m_PopupBar != null) && (objItem != null))
            {
                this.m_PopupBar.Items.Remove(objItem);
            }
        }

        protected override void OnDisplayedChanged()
        {
            if (!this.Displayed && this.Expanded)
            {
                this.Expanded = false;
            }
        }

        protected internal override void OnExpandChange()
        {
            base.OnExpandChange();
            if (!this.Expanded)
            {
                this.m_PopupLocation = Point.Empty;
            }
            Control containerControl = this.ContainerControl as Control;
            if (!IsOnPopup(this) || (this.Parent == null))
            {
                IOwner owner = base.GetOwner() as IOwner;
                if ((owner != null) && (this.Name != "syscustomizepopupmenu"))
                {
                    if (this.Expanded)
                    {
                        owner.SetExpandedItem(this);
                    }
                    else if (ReferenceEquals(owner.GetExpandedItem(), this))
                    {
                        owner.SetExpandedItem(null);
                    }
                    owner = null;
                }
                if (!(containerControl is Bar) || this.DesignMode)
                {
                    if ((containerControl is ItemControl) && !this.DesignMode)
                    {
                        if (this.Expanded)
                        {
                            this.m_WasParentFocused = false;
                            if (containerControl.Focused)
                            {
                                this.m_WasParentFocused = true;
                            }
                            else
                            {
                                (containerControl as ItemControl).MenuFocus = true;
                            }
                        }
                        else
                        {
                            if (!this.Expanded && ((this.m_PopupMenu != null) || ((this.m_PopupBar != null) || (this.m_PopupContainer != null))))
                            {
                                this.ClosePopup();
                            }
                            if (!this.m_WasParentFocused)
                            {
                                ((ItemControl) containerControl).ReleaseFocus();
                            }
                            ((ItemControl) containerControl).MenuFocus = false;
                            this.m_WasParentFocused = false;
                        }
                    }
                }
                else if (!this.Expanded)
                {
                    if (!this.m_WasParentFocused)
                    {
                        ((Bar) containerControl).ReleaseFocus();
                    }
                    Bar bar2 = containerControl as Bar;
                    if ((bar2.BarState != eBarState.Floating) && !bar2.MenuBar)
                    {
                        bar2.MenuFocus = false;
                    }
                    this.m_WasParentFocused = false;
                }
                else
                {
                    this.m_WasParentFocused = false;
                    if (containerControl.Focused)
                    {
                        this.m_WasParentFocused = true;
                    }
                    else if (!(containerControl is Bar))
                    {
                        containerControl.Focus();
                    }
                    else
                    {
                        Bar bar = containerControl as Bar;
                        if ((bar.BarState != eBarState.Floating) || bar.MenuBar)
                        {
                            bar.MenuFocus = true;
                        }
                    }
                }
            }
            if (!this.Expanded && ((this.m_PopupMenu != null) || ((this.m_PopupBar != null) || (this.m_PopupContainer != null))))
            {
                this.ClosePopup();
            }
            if (containerControl != null)
            {
                if (IsHandleValid(containerControl))
                {
                    this.Refresh();
                }
                if (this.Expanded && ((this.m_PopupMenu == null) && ((this.m_PopupBar == null) && ((this.m_PopupContainer == null) && IsHandleValid(containerControl)))))
                {
                    if (this.m_PopupType == ePopupType.Menu)
                    {
                        Point popupLocation;
                        if (!this.m_PopupLocation.IsEmpty)
                        {
                            popupLocation = this.m_PopupLocation;
                        }
                        else if (this.m_PopupSide != ePopupSide.Default)
                        {
                            popupLocation = this.GetDisplayLocation();
                        }
                        else if ((this.Parent is CustomizeItem) || (this is CustomizeItem))
                        {
                            if (this.IsRightHanded)
                            {
                                popupLocation = new Point(base.m_Rect.Left + 3, base.m_Rect.Top);
                            }
                            else
                            {
                                popupLocation = new Point(base.m_Rect.Right - 2, base.m_Rect.Top - 2);
                            }
                        }
                        else if (base.IsOnMenu)
                        {
                            if (this.IsRightHanded)
                            {
                                popupLocation = new Point(base.m_Rect.Left + 2, base.m_Rect.Top - 2);
                            }
                            else
                            {
                                popupLocation = new Point(base.m_Rect.Right, base.m_Rect.Top - 2);
                            }
                        }
                        else if (base.m_Orientation != eOrientation.Horizontal)
                        {
                            popupLocation = new Point(base.m_Rect.Right, base.m_Rect.Top);
                        }
                        else if (this.IsRightHanded)
                        {
                            popupLocation = new Point(base.m_Rect.Right, base.m_Rect.Bottom);
                        }
                        else
                        {
                            popupLocation = new Point(base.m_Rect.Left, base.m_Rect.Bottom);
                        }
                        Point p = containerControl.PointToScreen(popupLocation);
                        this.PopupMenu(p);
                    }
                    else if (this.m_PopupType == ePopupType.ToolBar)
                    {
                        Point popupLocation;
                        if (!this.m_PopupLocation.IsEmpty)
                        {
                            popupLocation = this.m_PopupLocation;
                        }
                        else if (this.m_PopupSide != ePopupSide.Default)
                        {
                            popupLocation = this.GetDisplayLocation();
                        }
                        else if (base.IsOnMenu)
                        {
                            if (this.IsRightHanded)
                            {
                                popupLocation = new Point(base.m_Rect.Left + 2, base.m_Rect.Top - 2);
                            }
                            else
                            {
                                popupLocation = new Point(base.m_Rect.Right, base.m_Rect.Top - 2);
                            }
                        }
                        else if (base.m_Orientation != eOrientation.Horizontal)
                        {
                            popupLocation = new Point(base.m_Rect.Right, base.m_Rect.Top);
                        }
                        else if (this.IsRightHanded)
                        {
                            popupLocation = new Point(base.m_Rect.Right, base.m_Rect.Bottom);
                        }
                        else
                        {
                            popupLocation = new Point(base.m_Rect.Left, base.m_Rect.Bottom);
                        }
                        Point p = containerControl.PointToScreen(popupLocation);
                        this.PopupBar(p);
                    }
                    else if (this.m_PopupType == ePopupType.Container)
                    {
                        Point popupLocation;
                        if (!this.m_PopupLocation.IsEmpty)
                        {
                            popupLocation = this.m_PopupLocation;
                        }
                        else if (this.m_PopupSide != ePopupSide.Default)
                        {
                            popupLocation = this.GetDisplayLocation();
                        }
                        else if (base.IsOnMenu)
                        {
                            if (this.IsRightHanded)
                            {
                                popupLocation = new Point(base.m_Rect.Left + 2, base.m_Rect.Top - 2);
                            }
                            else
                            {
                                popupLocation = new Point(base.m_Rect.Right, base.m_Rect.Top - 2);
                            }
                        }
                        else if (base.m_Orientation != eOrientation.Horizontal)
                        {
                            popupLocation = new Point(base.m_Rect.Right, base.m_Rect.Top);
                        }
                        else if (this.IsRightHanded)
                        {
                            popupLocation = new Point(base.m_Rect.Right, base.m_Rect.Bottom);
                        }
                        else
                        {
                            popupLocation = new Point(base.m_Rect.Left, base.m_Rect.Bottom);
                        }
                        Point p = containerControl.PointToScreen(popupLocation);
                        this.PopupContainer(p);
                    }
                }
                containerControl = null;
            }
        }

        protected internal override void OnItemAdded(BaseItem objItem)
        {
            base.OnItemAdded(objItem);
            if (this.SubItems.Count > 1)
            {
                base.m_NeedRecalcSize = false;
            }
        }

        protected virtual void OnPopupClose(EventArgs e)
        {
            IOwnerMenuSupport iOwnerMenuSupport = this.GetIOwnerMenuSupport();
            if (this.PopupClose != null)
            {
                this.PopupClose(this, e);
            }
            if (iOwnerMenuSupport != null)
            {
                iOwnerMenuSupport.InvokePopupClose(this, e);
            }
        }

        protected virtual void OnPopupFinalized(EventArgs e)
        {
            if (this.PopupFinalized != null)
            {
                this.PopupFinalized(this, e);
            }
        }

        protected virtual void OnPopupOpen(PopupOpenEventArgs e)
        {
            if (this.PopupOpen != null)
            {
                this.PopupOpen(this, e);
            }
            if (!e.Cancel)
            {
                IOwnerMenuSupport iOwnerMenuSupport = this.GetIOwnerMenuSupport();
                if (iOwnerMenuSupport != null)
                {
                    iOwnerMenuSupport.InvokePopupOpen(this, e);
                }
            }
        }

        protected virtual void OnPopupShowing(EventArgs e)
        {
            if (this.PopupShowing != null)
            {
                this.PopupShowing(this, e);
            }
            IOwnerMenuSupport iOwnerMenuSupport = this.GetIOwnerMenuSupport();
            if (iOwnerMenuSupport != null)
            {
                iOwnerMenuSupport.InvokePopupShowing(this, e);
            }
        }

        protected internal override void OnSubItemExpandChange(BaseItem objItem)
        {
            base.OnSubItemExpandChange(objItem);
            if (objItem.Expanded)
            {
                foreach (BaseItem item in this.SubItems)
                {
                    if (item.Expanded && !ReferenceEquals(item, objItem))
                    {
                        item.Expanded = false;
                    }
                }
            }
        }

        protected override void OnSubItemGotFocus(BaseItem objItem)
        {
            foreach (BaseItem item in this.SubItems)
            {
                PopupItem item2 = item as PopupItem;
                if ((item2 != null) && (item2.Expanded && !ReferenceEquals(objItem, item)))
                {
                    item2.Expanded = false;
                }
            }
            base.OnSubItemGotFocus(objItem);
        }

        public virtual void Popup(Point p)
        {
            this.Popup(p.X, p.Y);
        }

        public virtual void Popup(int x, int y)
        {
            if ((this.m_PopupBar != null) || ((this.m_PopupMenu != null) || (this.m_PopupContainer != null)))
            {
                this.ClosePopup();
            }
            switch (this.m_PopupType)
            {
                case ePopupType.Menu:
                    this.PopupMenu(x, y);
                    return;

                case ePopupType.ToolBar:
                    this.PopupBar(x, y);
                    return;

                case ePopupType.Container:
                    this.PopupContainer(x, y);
                    return;
            }
        }

        public void PopupBar(Point p)
        {
            this.PopupBar(p.X, p.Y);
        }

        public virtual unsafe void PopupBar(int x, int y)
        {
            IOwnerMenuSupport iOwnerMenuSupport = this.GetIOwnerMenuSupport();
            Control containerControl = this.ContainerControl as Control;
            if (iOwnerMenuSupport != null)
            {
                PopupOpenEventArgs e = new PopupOpenEventArgs();
                if (this.PopupOpen != null)
                {
                    this.PopupOpen(this, e);
                }
                if (!e.Cancel)
                {
                    iOwnerMenuSupport.InvokePopupOpen(this, e);
                }
                if (e.Cancel)
                {
                    this.Expanded = false;
                    return;
                }
            }
            foreach (BaseItem item in this.SubItems)
            {
                item.Orientation = eOrientation.Horizontal;
            }
            if (this.m_PopupBar == null)
            {
                this.m_PopupBar = new Bar();
                if (this.m_PopupFont != null)
                {
                    this.m_PopupBar.Font = this.m_PopupFont;
                }
                else if ((containerControl != null) && (containerControl.Font != null))
                {
                    this.m_PopupBar.Font = (Font) containerControl.Font.Clone();
                }
                this.m_PopupBar.ColorScheme = (!(containerControl is Bar) || (((Bar) containerControl).ColorScheme == null)) ? ((!(containerControl is MenuPanel) || (((MenuPanel) containerControl).ColorScheme == null)) ? ((!(containerControl is ItemControl) || (((ItemControl) containerControl).ColorScheme == null)) ? ((!(containerControl is ButtonX) || (((ButtonX) containerControl).ColorScheme == null)) ? new ColorScheme(this.EffectiveStyle) : ((ButtonX) containerControl).ColorScheme) : ((ItemControl) containerControl).ColorScheme) : ((MenuPanel) containerControl).ColorScheme) : ((Bar) containerControl).ColorScheme;
                this.m_PopupBar.SetBarState(eBarState.Popup);
                this.m_PopupBar.PopupAnimation = this.m_PopupAnimation;
                this.m_PopupBar.Owner = base.GetOwner();
                this.m_PopupBar.ParentItem = this;
                if (containerControl != null)
                {
                    this.m_PopupBar.RightToLeft = containerControl.RightToLeft;
                }
                this.m_PopupBar.CreateControl();
                this.m_PopupBar.SetDesignMode(this.DesignMode);
                this.m_PopupBar.ThemeAware = this.ThemeAware;
                if (containerControl is IBarImageSize)
                {
                    this.m_PopupBar.ImageSize = ((IBarImageSize) containerControl).ImageSize;
                }
                this.m_PopupBar.PopupWidth = this.m_PopupWidth;
                this.m_PopupBar.RecalcSize();
            }
            ScreenInformation information = null;
            information = !IsHandleValid(containerControl) ? BarFunctions.ScreenFromPoint(new Point(x, y)) : BarFunctions.ScreenFromControl(containerControl);
            if (this.IsRightHanded)
            {
                x -= this.m_PopupBar.Width;
            }
            if ((information != null) && ((x + this.m_PopupBar.Width) > information.WorkingArea.Right))
            {
                x = information.WorkingArea.Right - this.m_PopupBar.Width;
            }
            else if ((information != null) && (x < information.WorkingArea.Left))
            {
                x = information.WorkingArea.Left;
            }
            if ((information != null) && (((y + this.m_PopupBar.Height) > information.WorkingArea.Bottom) && (this.Displayed && (containerControl != null))))
            {
                Point p = new Point(base.m_Rect.Left, base.m_Rect.Bottom);
                Point point2 = containerControl.PointToScreen(p);
                Point* pointPtr1 = &point2;
                pointPtr1.Y += 2;
                if ((point2.Y - this.m_PopupBar.Height) >= information.WorkingArea.Top)
                {
                    y = point2.Y - this.m_PopupBar.Height;
                }
            }
            x += this._PopupOffset.X;
            y += this._PopupOffset.Y;
            this.m_PopupBar.Location = new Point(x, y);
            if (iOwnerMenuSupport != null)
            {
                iOwnerMenuSupport.InvokePopupShowing(this, new EventArgs());
            }
            this.m_PopupBar.ShowBar();
            this.Expanded = true;
            if (iOwnerMenuSupport != null)
            {
                if (!(containerControl is Bar) && !(containerControl is MenuPanel))
                {
                    iOwnerMenuSupport.RegisterPopup(this);
                    this.m_FilterInstalled = true;
                }
                else if (containerControl is Bar)
                {
                    if ((containerControl as Bar).BarState != eBarState.Popup)
                    {
                        iOwnerMenuSupport.RegisterPopup(this);
                        this.m_FilterInstalled = true;
                    }
                }
            }
        }

        public void PopupContainer(Point p)
        {
            this.PopupContainer(p.X, p.Y);
        }

        public virtual unsafe void PopupContainer(int x, int y)
        {
            IOwnerMenuSupport iOwnerMenuSupport = this.GetIOwnerMenuSupport();
            if (iOwnerMenuSupport == null)
            {
                throw new InvalidOperationException("Current owner is not assigned or it does not have popup bar support.");
            }
            this.CreatePopupContainer(true);
            Control containerControl = this.ContainerControl as Control;
            ScreenInformation information = null;
            information = !IsHandleValid(containerControl) ? BarFunctions.ScreenFromPoint(new Point(x, y)) : BarFunctions.ScreenFromControl(containerControl);
            if (this.IsRightHanded)
            {
                x -= this.m_PopupContainer.Width;
            }
            if ((information != null) && ((x + this.m_PopupContainer.Width) > information.WorkingArea.Right))
            {
                x = information.WorkingArea.Right - this.m_PopupContainer.Width;
            }
            else if ((information != null) && (x < information.WorkingArea.Left))
            {
                x = information.WorkingArea.Left;
            }
            if ((information != null) && (((y + this.m_PopupContainer.Height) > information.WorkingArea.Bottom) && (this.Displayed && (containerControl != null))))
            {
                Point p = new Point(base.m_Rect.Left, base.m_Rect.Top);
                Point point2 = containerControl.PointToScreen(p);
                Point* pointPtr1 = &point2;
                pointPtr1.Y += 2;
                if ((point2.Y - this.m_PopupContainer.Height) >= information.WorkingArea.Top)
                {
                    y = point2.Y - this.m_PopupContainer.Height;
                }
            }
            x += this._PopupOffset.X;
            y += this._PopupOffset.Y;
            this.m_PopupContainer.Location = new Point(x, y);
            if (iOwnerMenuSupport != null)
            {
                iOwnerMenuSupport.InvokePopupShowing(this, new EventArgs());
            }
            this.m_PopupContainer.Show();
            this.Expanded = true;
            if (iOwnerMenuSupport != null)
            {
                if (!(containerControl is Bar) && !(containerControl is MenuPanel))
                {
                    iOwnerMenuSupport.RegisterPopup(this);
                    this.m_FilterInstalled = true;
                }
                else if (containerControl is Bar)
                {
                    if ((containerControl as Bar).BarState != eBarState.Popup)
                    {
                        iOwnerMenuSupport.RegisterPopup(this);
                        this.m_FilterInstalled = true;
                    }
                }
            }
        }

        public void PopupMenu(Point p)
        {
            this.PopupMenu(p.X, p.Y);
        }

        public virtual void PopupMenu(int x, int y)
        {
            this.PopupMenu(x, y, this._VerifyPopupScreenPosition);
        }

        public virtual unsafe void PopupMenu(int x, int y, bool verifyScreenPosition)
        {
            this.PopupPositionAdjusted = false;
            IOwnerMenuSupport iOwnerMenuSupport = this.GetIOwnerMenuSupport();
            Control containerControl = this.ContainerControl as Control;
            if (iOwnerMenuSupport != null)
            {
                PopupOpenEventArgs e = new PopupOpenEventArgs();
                this.OnPopupOpen(e);
                if (e.Cancel)
                {
                    this.Expanded = false;
                    return;
                }
            }
            if ((this.SubItemsImageSize.Width == ImageItem._InitalImageSize.Width) && (this.SubItemsImageSize.Height == ImageItem._InitalImageSize.Height))
            {
                this.m_OldSubItemsImageSize = this.SubItemsImageSize;
                this.SubItemsImageSize = new Size(0x10, 0x10);
            }
            foreach (BaseItem item in this.SubItems)
            {
                item.Orientation = eOrientation.Horizontal;
            }
            switch (this.m_PopupMenu)
            {
                case (null):
                    this.m_PopupMenu = new MenuPanel();
                    this.m_PopupMenu.Owner = base.GetOwner();
                    this.m_PopupMenu.UseWholeScreenForSizeChecking = !verifyScreenPosition;
                    if (this.m_PopupFont != null)
                    {
                        this.m_PopupMenu.Font = this.m_PopupFont;
                    }
                    else if ((containerControl != null) && (containerControl.Font != null))
                    {
                        this.m_PopupMenu.Font = (!containerControl.GetType().Name.Contains("MetroTabStrip") || ((containerControl.Parent == null) || (containerControl.Parent.Font == null))) ? containerControl.Font : containerControl.Parent.Font;
                    }
                    this.m_PopupMenu.PersonalizedMenus = ((iOwnerMenuSupport == null) || !iOwnerMenuSupport.AlwaysShowFullMenus) ? this.m_PersonalizedMenus : ePersonalizedMenus.Disabled;
                    if ((iOwnerMenuSupport != null) && (!iOwnerMenuSupport.ShowFullMenusOnHover && ((this.m_PopupMenu.PersonalizedMenus == ePersonalizedMenus.DisplayOnHover) || (this.m_PopupMenu.PersonalizedMenus == ePersonalizedMenus.Both))))
                    {
                        this.m_PopupMenu.PersonalizedMenus = ePersonalizedMenus.DisplayOnClick;
                    }
                    this.m_PopupMenu.PopupAnimation = this.m_PopupAnimation;
                    if ((iOwnerMenuSupport != null) && (this.IsOnMenuBar || base.IsOnMenu))
                    {
                        this.m_PopupMenu.PersonalizedAllVisible = iOwnerMenuSupport.PersonalizedAllVisible;
                    }
                    if ((this.Parent is CustomizeItem) || ((this is CustomizeItem) && !(this is QatCustomizeItem)))
                    {
                        this.m_PopupMenu.IsCustomizeMenu = true;
                    }
                    if (containerControl is Bar)
                    {
                        Bar bar = (Bar) containerControl;
                        this.m_PopupMenu.ColorScheme = bar.GetColorScheme();
                        this.m_PopupMenu.ShowToolTips = bar.ShowToolTips;
                        this.m_PopupMenu.AntiAlias = bar.AntiAlias;
                        if (containerControl is ContextMenuBar)
                        {
                            this.m_PopupMenu.UseWholeScreenForSizeChecking = true;
                        }
                    }
                    else if (containerControl is MenuPanel)
                    {
                        MenuPanel panel = (MenuPanel) containerControl;
                        this.m_PopupMenu.ColorScheme = panel.ColorScheme;
                        this.m_PopupMenu.ShowToolTips = panel.ShowToolTips;
                        this.m_PopupMenu.AntiAlias = panel.AntiAlias;
                    }
                    else if (containerControl is SideBar)
                    {
                        this.m_PopupMenu.ColorScheme = ((SideBar) containerControl).ColorScheme;
                    }
                    else if (containerControl is ExplorerBar)
                    {
                        ExplorerBar bar2 = containerControl as ExplorerBar;
                        this.m_PopupMenu.ColorScheme = bar2.ColorScheme;
                        this.m_PopupMenu.AntiAlias = bar2.AntiAlias;
                    }
                    else if (containerControl is BarBaseControl)
                    {
                        this.m_PopupMenu.ColorScheme = ((BarBaseControl) containerControl).ColorScheme;
                    }
                    else if (containerControl is ItemControl)
                    {
                        ItemControl control2 = (ItemControl) containerControl;
                        this.m_PopupMenu.ColorScheme = control2.GetColorSchemeInternal();
                        this.m_PopupMenu.AntiAlias = control2.AntiAlias;
                    }
                    else if (containerControl is PopupItemControl)
                    {
                        PopupItemControl control3 = (PopupItemControl) containerControl;
                        this.m_PopupMenu.ColorScheme = control3.GetColorScheme();
                        this.m_PopupMenu.AntiAlias = control3.AntiAlias;
                    }
                    else
                    {
                        this.m_PopupMenu.ColorScheme = ((this.Style != eDotNetBarStyle.StyleManagerControlled) || !(GlobalManager.Renderer is Office2007Renderer)) ? new ColorScheme(this.EffectiveStyle) : ((Office2007Renderer) GlobalManager.Renderer).ColorTable.LegacyColors;
                        object owner = base.GetOwner();
                        if (owner is ItemControl)
                        {
                            this.m_PopupMenu.AntiAlias = ((ItemControl) owner).AntiAlias;
                        }
                        else if (owner is Bar)
                        {
                            this.m_PopupMenu.AntiAlias = ((Bar) owner).AntiAlias;
                        }
                    }
                    if (containerControl != null)
                    {
                        this.m_PopupMenu.RightToLeft = containerControl.RightToLeft;
                    }
                    this.m_PopupMenu.SideBar = this.m_SideBar;
                    this.m_PopupMenu.ParentItem = this;
                    this.m_PopupMenu.CreateControl();
                    this.m_PopupMenu.RecalcSize();
                    break;
            }
            ScreenInformation information = BarFunctions.ScreenFromPoint(new Point(x, y));
            if ((information == null) && IsHandleValid(containerControl))
            {
                information = BarFunctions.ScreenFromControl(containerControl);
            }
            Rectangle workingArea = information.WorkingArea;
            if (this.Parent == null)
            {
                workingArea = information.Bounds;
                this.m_PopupMenu.UseWholeScreenForSizeChecking = true;
            }
            if (this.IsRightHanded)
            {
                x -= this.m_PopupMenu.Width;
                if ((information != null) && ((x < workingArea.Left) && verifyScreenPosition))
                {
                    this.PopupPositionAdjusted = true;
                    if (!this.Displayed || ((containerControl == null) || (!this.m_PopupMenu.IsCustomizeMenu && !base.IsOnMenu)))
                    {
                        x = workingArea.Left;
                    }
                    else
                    {
                        Point point;
                        if (this.m_PopupMenu.IsCustomizeMenu)
                        {
                            point = new Point(base.m_Rect.Right, base.m_Rect.Bottom);
                        }
                        else
                        {
                            point = new Point(base.m_Rect.Right, base.m_Rect.Top);
                        }
                        x = containerControl.PointToScreen(point).X;
                        if ((x + this.m_PopupMenu.Width) > workingArea.Right)
                        {
                            x = workingArea.Right - this.m_PopupMenu.Width;
                        }
                    }
                }
            }
            else if (((information != null) && (((x + this.m_PopupMenu.Width) > workingArea.Right) || (x < workingArea.Left))) && verifyScreenPosition)
            {
                this.PopupPositionAdjusted = true;
                if ((x + this.m_PopupMenu.Width) <= workingArea.Right)
                {
                    if (x < workingArea.Left)
                    {
                        x = workingArea.Left;
                    }
                }
                else if (!this.Displayed || ((containerControl == null) || (containerControl is ContextMenuBar)))
                {
                    x = workingArea.Right - this.m_PopupMenu.Width;
                }
                else
                {
                    Point point3;
                    if (this.m_PopupMenu.IsCustomizeMenu)
                    {
                        point3 = new Point(base.m_Rect.Left, base.m_Rect.Bottom);
                    }
                    else if (base.IsOnMenu)
                    {
                        point3 = new Point(base.m_Rect.Left, base.m_Rect.Top);
                    }
                    else
                    {
                        point3 = new Point(base.m_Rect.Right, base.m_Rect.Top);
                    }
                    x = containerControl.PointToScreen(point3).X - this.m_PopupMenu.Width;
                    if ((x + this.m_PopupMenu.Width) > workingArea.Right)
                    {
                        x = workingArea.Right - this.m_PopupMenu.Width;
                    }
                }
            }
            if ((information != null) && (verifyScreenPosition && ((y + this.m_PopupMenu.Height) > workingArea.Bottom)))
            {
                if (!this.Displayed || ((containerControl == null) || !containerControl.Visible))
                {
                    y = workingArea.Bottom - this.m_PopupMenu.Height;
                }
                else
                {
                    Point p = new Point(base.m_Rect.Left, base.m_Rect.Bottom - 1);
                    Point point6 = containerControl.PointToScreen(p);
                    Point* pointPtr1 = &point6;
                    pointPtr1.Y += 2;
                    if ((point6.Y - this.m_PopupMenu.Height) >= workingArea.Top)
                    {
                        y = Math.Min(workingArea.Bottom, point6.Y) - this.m_PopupMenu.Height;
                    }
                    else if (this is ApplicationButton)
                    {
                        y = (workingArea.Bottom - this.m_PopupMenu.Height) - 4;
                    }
                    else if (this is MetroAppButton)
                    {
                        y = (workingArea.Bottom - this.m_PopupMenu.Height) - 4;
                    }
                }
                if (y < workingArea.Top)
                {
                    y = workingArea.Top;
                }
                this.PopupPositionAdjusted = true;
            }
            x += this._PopupOffset.X;
            y += this._PopupOffset.Y;
            this.m_PopupMenu.Location = new Point(x, y);
            this.OnPopupShowing(EventArgs.Empty);
            this.m_PopupMenu.Show();
            if (this.ContainerControl is IKeyTipsControl)
            {
                IKeyTipsControl control4 = this.ContainerControl as IKeyTipsControl;
                this.m_PopupMenu.ShowKeyTips = control4.ShowKeyTips;
                control4.ShowKeyTips = false;
            }
            this.Expanded = true;
            if (iOwnerMenuSupport != null)
            {
                if (!(containerControl is Bar) && !(containerControl is MenuPanel))
                {
                    iOwnerMenuSupport.RegisterPopup(this);
                    this.m_FilterInstalled = true;
                }
                else if (containerControl is Bar)
                {
                    if ((containerControl as Bar).BarState != eBarState.Popup)
                    {
                        iOwnerMenuSupport.RegisterPopup(this);
                        this.m_FilterInstalled = true;
                    }
                }
            }
        }

        internal bool QueryPopupClosing(eEventSource eventSource)
        {
            CancelableEventSourceHandler queryPopupClose = this.QueryPopupClose;
            if (queryPopupClose == null)
            {
                return true;
            }
            CancelableEventSourceArgs e = new CancelableEventSourceArgs(eventSource);
            queryPopupClose(this, e);
            return !e.Cancel;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetPopupOffset()
        {
            this.PopupOffset = DefaultPopupOffset;
        }

        protected internal override void Serialize(ItemSerializationContext context)
        {
            base.Serialize(context);
            XmlElement itemXmlElement = context.ItemXmlElement;
            itemXmlElement.SetAttribute("PopupType", XmlConvert.ToString((int) this.m_PopupType));
            itemXmlElement.SetAttribute("PopupWidth", XmlConvert.ToString(this.m_PopupWidth));
            itemXmlElement.SetAttribute("PersonalizedMenus", XmlConvert.ToString((int) this.m_PersonalizedMenus));
            itemXmlElement.SetAttribute("panim", XmlConvert.ToString((int) this.m_PopupAnimation));
            if (this.m_PopupFont != null)
            {
                itemXmlElement.SetAttribute("fontname", this.m_PopupFont.Name);
                itemXmlElement.SetAttribute("fontemsize", XmlConvert.ToString(this.m_PopupFont.Size));
                itemXmlElement.SetAttribute("fontstyle", XmlConvert.ToString((int) this.m_PopupFont.Style));
            }
        }

        public void SetSourceControl(Control ctrl)
        {
            this.m_SourceControl = ctrl;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePopupOffset() => 
            this._PopupOffset != DefaultPopupOffset;

        public override void SubItemSizeChanged(BaseItem objChildItem)
        {
            if (this.m_PopupMenu != null)
            {
                this.m_PopupMenu.RecalcSize();
            }
            else if (this.m_PopupBar != null)
            {
                this.m_PopupBar.RecalcLayout();
            }
        }

        protected virtual bool IsRightHanded =>
            false;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Size PopupSize
        {
            get
            {
                if ((this.SubItemsImageSize.Width == ImageItem._InitalImageSize.Width) && (this.SubItemsImageSize.Height == ImageItem._InitalImageSize.Height))
                {
                    this.m_OldSubItemsImageSize = this.SubItemsImageSize;
                    this.SubItemsImageSize = new Size(0x10, 0x10);
                }
                if (this.m_PopupType == ePopupType.Container)
                {
                    this.CreatePopupContainer(true);
                    return ((this.m_PopupContainer == null) ? new Size(this.m_PopupWidth, 150) : this.m_PopupContainer.Size);
                }
                foreach (BaseItem item in this.SubItems)
                {
                    item.Orientation = eOrientation.Horizontal;
                }
                MenuPanel panel = new MenuPanel();
                Control containerControl = this.ContainerControl as Control;
                IOwnerMenuSupport iOwnerMenuSupport = this.GetIOwnerMenuSupport();
                panel.Owner = base.GetOwner();
                if (this.m_PopupFont != null)
                {
                    panel.Font = this.m_PopupFont;
                }
                else if ((containerControl != null) && (containerControl.Font != null))
                {
                    panel.Font = containerControl.Font;
                }
                panel.PersonalizedMenus = ((iOwnerMenuSupport == null) || !iOwnerMenuSupport.AlwaysShowFullMenus) ? this.m_PersonalizedMenus : ePersonalizedMenus.Disabled;
                if ((iOwnerMenuSupport != null) && (!iOwnerMenuSupport.ShowFullMenusOnHover && ((panel.PersonalizedMenus == ePersonalizedMenus.DisplayOnHover) || (panel.PersonalizedMenus == ePersonalizedMenus.Both))))
                {
                    panel.PersonalizedMenus = ePersonalizedMenus.DisplayOnClick;
                }
                panel.PopupAnimation = this.m_PopupAnimation;
                if ((iOwnerMenuSupport != null) && (this.IsOnMenuBar || base.IsOnMenu))
                {
                    panel.PersonalizedAllVisible = iOwnerMenuSupport.PersonalizedAllVisible;
                }
                if ((this.Parent is CustomizeItem) || ((this is CustomizeItem) && !(this is QatCustomizeItem)))
                {
                    panel.IsCustomizeMenu = true;
                }
                if ((base.GetOwner() is DotNetBarManager) && ((DotNetBarManager) base.GetOwner()).UseGlobalColorScheme)
                {
                    panel.ColorScheme = ((DotNetBarManager) base.GetOwner()).ColorScheme;
                }
                panel.ColorScheme = !(containerControl is Bar) ? (!(containerControl is MenuPanel) ? (!(containerControl is PopupItemControl) ? ((!BarFunctions.IsOffice2007Style(this.EffectiveStyle) || !(GlobalManager.Renderer is Office2007Renderer)) ? new ColorScheme(this.EffectiveStyle) : ((Office2007Renderer) GlobalManager.Renderer).ColorTable.LegacyColors) : ((PopupItemControl) containerControl).GetColorScheme()) : ((MenuPanel) containerControl).ColorScheme) : ((Bar) containerControl).ColorScheme;
                panel.SideBar = this.m_SideBar;
                panel.ParentItem = this;
                panel.CreateControl();
                panel.RecalcSize();
                panel.Dispose();
                panel = null;
                return panel.Size;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(true), Browsable(false)]
        public bool VerifyPopupScreenPosition
        {
            get => 
                this._VerifyPopupScreenPosition;
            set => 
                this._VerifyPopupScreenPosition = value;
        }

        [Browsable(true), Description("Indicates whether sub-items are shown on popup Bar or popup menu."), DefaultValue(0), DevCoBrowsable(true), Category("Appearance")]
        public virtual ePopupType PopupType
        {
            get => 
                this.m_PopupType;
            set
            {
                if (this.m_PopupType != value)
                {
                    this.m_PopupType = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "PopupType");
                    }
                    this.NeedRecalcSize = true;
                    this.Refresh();
                }
            }
        }

        [Description("Indicates the font that will be used on the popup window."), Browsable(true), Category("Appearance"), DefaultValue((string) null), DevCoBrowsable(true)]
        public virtual Font PopupFont
        {
            get => 
                this.m_PopupFont;
            set
            {
                if (!ReferenceEquals(this.m_PopupFont, value))
                {
                    this.m_PopupFont = value;
                }
            }
        }

        [Browsable(false), Category("Appearance"), Description("Indicates side bar for pop-up window.")]
        public virtual SideBarImage PopUpSideBar
        {
            get => 
                this.m_SideBar;
            set => 
                this.m_SideBar = value;
        }

        [DevCoBrowsable(false), Description("Indicates location of popup in relation to it's parent."), Browsable(true), DefaultValue(0)]
        public virtual ePopupSide PopupSide
        {
            get => 
                this.m_PopupSide;
            set
            {
                this.m_PopupSide = value;
                base.OnAppearanceChanged();
            }
        }

        [Description("Indicates popup offset."), Category("Behavior")]
        public Point PopupOffset
        {
            get => 
                this._PopupOffset;
            set => 
                this._PopupOffset = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Point PopupLocation
        {
            get => 
                (this.m_PopupMenu == null) ? ((this.m_PopupBar == null) ? ((this.m_PopupContainer == null) ? this.m_PopupLocation : this.m_PopupContainer.Location) : this.m_PopupBar.Location) : this.m_PopupMenu.Location;
            set
            {
                this.m_PopupLocation = value;
                if (this.m_PopupMenu != null)
                {
                    this.m_PopupMenu.Location = value;
                }
                else if (this.m_PopupBar != null)
                {
                    this.m_PopupBar.Location = value;
                }
                else if (this.m_PopupContainer != null)
                {
                    this.m_PopupContainer.Location = value;
                }
            }
        }

        [DefaultValue(0), Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Indicates when menu items are displayed when MenuVisiblity is set to VisibleIfRecentlyUsed and RecentlyUsed is true.")]
        public virtual ePersonalizedMenus PersonalizedMenus
        {
            get => 
                this.m_PersonalizedMenus;
            set => 
                this.m_PersonalizedMenus = value;
        }

        [Description("Indicates Animation type for Popups."), DefaultValue(1), Browsable(true), DevCoBrowsable(true), Category("Behavior")]
        public virtual ePopupAnimation PopupAnimation
        {
            get => 
                this.m_PopupAnimation;
            set => 
                this.m_PopupAnimation = value;
        }

        internal bool FilterInstalled
        {
            get => 
                this.m_FilterInstalled;
            set => 
                this.m_FilterInstalled = true;
        }

        [DefaultValue(200), Category("Layout"), Description("Specifies the inital width for the Bar that hosts pop-up items. Applies to PopupType.Toolbar only."), Browsable(true), DevCoBrowsable(true)]
        public virtual int PopupWidth
        {
            get => 
                this.m_PopupWidth;
            set
            {
                if ((this.m_PopupWidth != value) && (value > 0))
                {
                    this.m_PopupWidth = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "PopupWidth");
                    }
                }
            }
        }

        [Description("Gets the control that is displaying the context menu."), Browsable(false), DevCoBrowsable(false)]
        public Control SourceControl =>
            this.m_SourceControl;

        [Browsable(false)]
        public FastReport.DevComponents.DotNetBar.PopupContainerControl PopupContainerControl =>
            this.m_PopupContainer;

        [Browsable(false)]
        public Control PopupControl =>
            (this.m_PopupMenu == null) ? ((this.m_PopupBar == null) ? ((this.m_PopupContainer == null) ? null : ((Control) this.m_PopupContainer)) : ((Control) this.m_PopupBar)) : ((Control) this.m_PopupMenu);

        internal virtual bool PopupPositionAdjusted
        {
            get => 
                this.m_PopupPositionAdjusted;
            set => 
                this.m_PopupPositionAdjusted = value;
        }
    }
}

