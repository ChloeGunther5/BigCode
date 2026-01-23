namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Events;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Threading;
    using System.Windows.Forms;
    using System.Xml;

    [ToolboxItem(false), DesignTimeVisible(false)]
    public abstract class BaseItem : Component, ICloneable, IBlock, ICommandSource, IComparable, IBindableComponent, IComponent, IDisposable
    {
        private EventHandler Click;
        private EventHandler DoubleClick;
        private EventHandler ExpandChange;
        private EventHandler LostFocus;
        private EventHandler GotFocus;
        private MouseEventHandler MouseDown;
        private MouseEventHandler MouseUp;
        private EventHandler MouseEnter;
        private EventHandler MouseLeave;
        private MouseEventHandler MouseMove;
        private EventHandler MouseHover;
        private EventHandler ItemCopied;
        private EventHandler TextChanged;
        private EventHandler VisibleChanged;
        private EventHandler EnabledChanged;
        private EventHandler ToolTipVisibleChanged;
        private CollectionChangeEventHandler SubItemsChanged;
        protected string m_Text;
        protected Rectangle m_Rect;
        protected SubItemsCollection m_SubItems;
        protected bool m_Visible;
        protected BaseItem m_HotSubItem;
        protected bool m_IsContainer;
        protected BaseItem m_Parent;
        protected bool m_NeedRecalcSize;
        protected bool m_Expanded;
        protected bool m_AutoExpand;
        protected object m_ContainerControl;
        protected bool m_Displayed;
        protected object m_ItemData;
        protected bool m_Enabled;
        protected bool m_BeginGroup;
        protected eDotNetBarStyle m_Style;
        protected string m_Description;
        protected string m_Tooltip;
        protected string m_Name;
        private string m_GlobalName;
        protected string m_Category;
        protected eOrientation m_Orientation;
        protected bool m_SystemItem;
        protected eSupportedOrientation m_SupportedOrientation;
        protected bool m_RecalculatingSize;
        protected bool m_CheckMouseMovePressed;
        private bool m_CanCustomize;
        private int m_Id;
        private bool m_ShowSubItems;
        private bool m_Focused;
        private bool m_Stretch;
        internal Rectangle m_ViewRectangle;
        protected FastReport.DevComponents.DotNetBar.ToolTip m_ToolTipWnd;
        private static int s_IdCounter;
        private bool m_IsOnCustomizeMenu;
        private bool m_IsOnCustomizeDialog;
        protected char m_AccessKey;
        private bool m_DesignMode;
        private eItemAlignment m_ItemAlignment;
        private ShortcutsCollection m_Shortcuts;
        private string m_ShortcutString;
        private Point m_MouseDownPt;
        private object m_Owner;
        private bool m_ClickAutoRepeat;
        private int m_ClickRepeatInterval;
        private bool m_AutoCollapseOnClick;
        private bool m_SuspendLayout;
        private bool m_IsRightToLeft;
        protected bool m_ThemeAware;
        private bool m_GlobalItem;
        private eDesignInsertPosition m_DesignInsertMarker;
        private System.Windows.Forms.Cursor m_Cursor;
        private System.Windows.Forms.Cursor m_ContainerCursor;
        protected bool m_ShouldSerialize;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool _IgnoreClick;
        protected bool m_AllowOnlyOneSubItemExpanded;
        private string m_AccessibleDefaultActionDescription;
        private System.Windows.Forms.AccessibleRole m_AccessibleRole;
        private string m_AccessibleName;
        private string m_AccessibleDescription;
        private bool m_IsAccessible;
        private string m_OriginalBarName;
        private int m_OriginalPosition;
        private string m_KeyTips;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public Point DesignTimeMouseDownPoint;
        internal bool RenderText;
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool MouseUpNotification;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool MouseDownCapture;
        private bool m_UserCustomized;
        private bool m_IsDisposed;
        private bool _IsRendered;
        private bool _DesignTimeVisible;
        internal bool LockDisplayedChange;
        private bool _CollapseAllBeforeRaisingClick;
        private bool m_InClickEvent;
        private bool m_Refreshing;
        private bool _AccessKeyEnabled;
        private eDesignMarkerOrientation _DesignMarkerOrientation;
        private ItemAccessibleObject _ItemAccessibleObject;
        internal bool _AccessibleExpandAction;
        private eContainerState _ContainerState;
        private Point _DragStartPoint;
        private bool _AllowDrop;
        private FastReport.DevComponents.DotNetBar.Padding _Margin;
        private ICommand _Command;
        private object _CommandParameter;
        private BodyElement m_TextMarkup;
        private System.Windows.Forms.BindingContext _BindingContext;
        private ControlBindingsCollection _DataBindings;

        [Description("Occurs when Item is clicked.")]
        public event EventHandler Click
        {
            add
            {
                EventHandler click = this.Click;
                while (true)
                {
                    EventHandler comparand = click;
                    EventHandler handler3 = comparand + value;
                    click = Interlocked.CompareExchange<EventHandler>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler click = this.Click;
                while (true)
                {
                    EventHandler comparand = click;
                    EventHandler handler3 = comparand - value;
                    click = Interlocked.CompareExchange<EventHandler>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Item is double-clicked.")]
        public event EventHandler DoubleClick
        {
            add
            {
                EventHandler doubleClick = this.DoubleClick;
                while (true)
                {
                    EventHandler comparand = doubleClick;
                    EventHandler handler3 = comparand + value;
                    doubleClick = Interlocked.CompareExchange<EventHandler>(ref this.DoubleClick, handler3, comparand);
                    if (ReferenceEquals(doubleClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler doubleClick = this.DoubleClick;
                while (true)
                {
                    EventHandler comparand = doubleClick;
                    EventHandler handler3 = comparand - value;
                    doubleClick = Interlocked.CompareExchange<EventHandler>(ref this.DoubleClick, handler3, comparand);
                    if (ReferenceEquals(doubleClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Enabled property of an Item has changed.")]
        public event EventHandler EnabledChanged
        {
            add
            {
                EventHandler enabledChanged = this.EnabledChanged;
                while (true)
                {
                    EventHandler comparand = enabledChanged;
                    EventHandler handler3 = comparand + value;
                    enabledChanged = Interlocked.CompareExchange<EventHandler>(ref this.EnabledChanged, handler3, comparand);
                    if (ReferenceEquals(enabledChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler enabledChanged = this.EnabledChanged;
                while (true)
                {
                    EventHandler comparand = enabledChanged;
                    EventHandler handler3 = comparand - value;
                    enabledChanged = Interlocked.CompareExchange<EventHandler>(ref this.EnabledChanged, handler3, comparand);
                    if (ReferenceEquals(enabledChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Item Expanded property has changed.")]
        public event EventHandler ExpandChange
        {
            add
            {
                EventHandler expandChange = this.ExpandChange;
                while (true)
                {
                    EventHandler comparand = expandChange;
                    EventHandler handler3 = comparand + value;
                    expandChange = Interlocked.CompareExchange<EventHandler>(ref this.ExpandChange, handler3, comparand);
                    if (ReferenceEquals(expandChange, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler expandChange = this.ExpandChange;
                while (true)
                {
                    EventHandler comparand = expandChange;
                    EventHandler handler3 = comparand - value;
                    expandChange = Interlocked.CompareExchange<EventHandler>(ref this.ExpandChange, handler3, comparand);
                    if (ReferenceEquals(expandChange, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when item receives input focus.")]
        public event EventHandler GotFocus
        {
            add
            {
                EventHandler gotFocus = this.GotFocus;
                while (true)
                {
                    EventHandler comparand = gotFocus;
                    EventHandler handler3 = comparand + value;
                    gotFocus = Interlocked.CompareExchange<EventHandler>(ref this.GotFocus, handler3, comparand);
                    if (ReferenceEquals(gotFocus, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler gotFocus = this.GotFocus;
                while (true)
                {
                    EventHandler comparand = gotFocus;
                    EventHandler handler3 = comparand - value;
                    gotFocus = Interlocked.CompareExchange<EventHandler>(ref this.GotFocus, handler3, comparand);
                    if (ReferenceEquals(gotFocus, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when copy of the item is made.")]
        public event EventHandler ItemCopied
        {
            add
            {
                EventHandler itemCopied = this.ItemCopied;
                while (true)
                {
                    EventHandler comparand = itemCopied;
                    EventHandler handler3 = comparand + value;
                    itemCopied = Interlocked.CompareExchange<EventHandler>(ref this.ItemCopied, handler3, comparand);
                    if (ReferenceEquals(itemCopied, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler itemCopied = this.ItemCopied;
                while (true)
                {
                    EventHandler comparand = itemCopied;
                    EventHandler handler3 = comparand - value;
                    itemCopied = Interlocked.CompareExchange<EventHandler>(ref this.ItemCopied, handler3, comparand);
                    if (ReferenceEquals(itemCopied, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when item loses input focus.")]
        public event EventHandler LostFocus
        {
            add
            {
                EventHandler lostFocus = this.LostFocus;
                while (true)
                {
                    EventHandler comparand = lostFocus;
                    EventHandler handler3 = comparand + value;
                    lostFocus = Interlocked.CompareExchange<EventHandler>(ref this.LostFocus, handler3, comparand);
                    if (ReferenceEquals(lostFocus, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler lostFocus = this.LostFocus;
                while (true)
                {
                    EventHandler comparand = lostFocus;
                    EventHandler handler3 = comparand - value;
                    lostFocus = Interlocked.CompareExchange<EventHandler>(ref this.LostFocus, handler3, comparand);
                    if (ReferenceEquals(lostFocus, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse button is pressed.")]
        public event MouseEventHandler MouseDown
        {
            add
            {
                MouseEventHandler mouseDown = this.MouseDown;
                while (true)
                {
                    MouseEventHandler comparand = mouseDown;
                    MouseEventHandler handler3 = comparand + value;
                    mouseDown = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseDown, handler3, comparand);
                    if (ReferenceEquals(mouseDown, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler mouseDown = this.MouseDown;
                while (true)
                {
                    MouseEventHandler comparand = mouseDown;
                    MouseEventHandler handler3 = comparand - value;
                    mouseDown = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseDown, handler3, comparand);
                    if (ReferenceEquals(mouseDown, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse enters the item.")]
        public event EventHandler MouseEnter
        {
            add
            {
                EventHandler mouseEnter = this.MouseEnter;
                while (true)
                {
                    EventHandler comparand = mouseEnter;
                    EventHandler handler3 = comparand + value;
                    mouseEnter = Interlocked.CompareExchange<EventHandler>(ref this.MouseEnter, handler3, comparand);
                    if (ReferenceEquals(mouseEnter, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler mouseEnter = this.MouseEnter;
                while (true)
                {
                    EventHandler comparand = mouseEnter;
                    EventHandler handler3 = comparand - value;
                    mouseEnter = Interlocked.CompareExchange<EventHandler>(ref this.MouseEnter, handler3, comparand);
                    if (ReferenceEquals(mouseEnter, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse remains still inside an item for an amount of time.")]
        public event EventHandler MouseHover
        {
            add
            {
                EventHandler mouseHover = this.MouseHover;
                while (true)
                {
                    EventHandler comparand = mouseHover;
                    EventHandler handler3 = comparand + value;
                    mouseHover = Interlocked.CompareExchange<EventHandler>(ref this.MouseHover, handler3, comparand);
                    if (ReferenceEquals(mouseHover, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler mouseHover = this.MouseHover;
                while (true)
                {
                    EventHandler comparand = mouseHover;
                    EventHandler handler3 = comparand - value;
                    mouseHover = Interlocked.CompareExchange<EventHandler>(ref this.MouseHover, handler3, comparand);
                    if (ReferenceEquals(mouseHover, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse leaves the item.")]
        public event EventHandler MouseLeave
        {
            add
            {
                EventHandler mouseLeave = this.MouseLeave;
                while (true)
                {
                    EventHandler comparand = mouseLeave;
                    EventHandler handler3 = comparand + value;
                    mouseLeave = Interlocked.CompareExchange<EventHandler>(ref this.MouseLeave, handler3, comparand);
                    if (ReferenceEquals(mouseLeave, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler mouseLeave = this.MouseLeave;
                while (true)
                {
                    EventHandler comparand = mouseLeave;
                    EventHandler handler3 = comparand - value;
                    mouseLeave = Interlocked.CompareExchange<EventHandler>(ref this.MouseLeave, handler3, comparand);
                    if (ReferenceEquals(mouseLeave, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse moves over the item.")]
        public event MouseEventHandler MouseMove
        {
            add
            {
                MouseEventHandler mouseMove = this.MouseMove;
                while (true)
                {
                    MouseEventHandler comparand = mouseMove;
                    MouseEventHandler handler3 = comparand + value;
                    mouseMove = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseMove, handler3, comparand);
                    if (ReferenceEquals(mouseMove, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler mouseMove = this.MouseMove;
                while (true)
                {
                    MouseEventHandler comparand = mouseMove;
                    MouseEventHandler handler3 = comparand - value;
                    mouseMove = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseMove, handler3, comparand);
                    if (ReferenceEquals(mouseMove, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when mouse button is released.")]
        public event MouseEventHandler MouseUp
        {
            add
            {
                MouseEventHandler mouseUp = this.MouseUp;
                while (true)
                {
                    MouseEventHandler comparand = mouseUp;
                    MouseEventHandler handler3 = comparand + value;
                    mouseUp = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseUp, handler3, comparand);
                    if (ReferenceEquals(mouseUp, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler mouseUp = this.MouseUp;
                while (true)
                {
                    MouseEventHandler comparand = mouseUp;
                    MouseEventHandler handler3 = comparand - value;
                    mouseUp = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseUp, handler3, comparand);
                    if (ReferenceEquals(mouseUp, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when content of SubItems collection has changed")]
        public event CollectionChangeEventHandler SubItemsChanged
        {
            add
            {
                CollectionChangeEventHandler subItemsChanged = this.SubItemsChanged;
                while (true)
                {
                    CollectionChangeEventHandler comparand = subItemsChanged;
                    CollectionChangeEventHandler handler3 = comparand + value;
                    subItemsChanged = Interlocked.CompareExchange<CollectionChangeEventHandler>(ref this.SubItemsChanged, handler3, comparand);
                    if (ReferenceEquals(subItemsChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CollectionChangeEventHandler subItemsChanged = this.SubItemsChanged;
                while (true)
                {
                    CollectionChangeEventHandler comparand = subItemsChanged;
                    CollectionChangeEventHandler handler3 = comparand - value;
                    subItemsChanged = Interlocked.CompareExchange<CollectionChangeEventHandler>(ref this.SubItemsChanged, handler3, comparand);
                    if (ReferenceEquals(subItemsChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Text property of an Item has changed.")]
        public event EventHandler TextChanged
        {
            add
            {
                EventHandler textChanged = this.TextChanged;
                while (true)
                {
                    EventHandler comparand = textChanged;
                    EventHandler handler3 = comparand + value;
                    textChanged = Interlocked.CompareExchange<EventHandler>(ref this.TextChanged, handler3, comparand);
                    if (ReferenceEquals(textChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler textChanged = this.TextChanged;
                while (true)
                {
                    EventHandler comparand = textChanged;
                    EventHandler handler3 = comparand - value;
                    textChanged = Interlocked.CompareExchange<EventHandler>(ref this.TextChanged, handler3, comparand);
                    if (ReferenceEquals(textChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when item's tooltip visibility has changed.")]
        public event EventHandler ToolTipVisibleChanged
        {
            add
            {
                EventHandler toolTipVisibleChanged = this.ToolTipVisibleChanged;
                while (true)
                {
                    EventHandler comparand = toolTipVisibleChanged;
                    EventHandler handler3 = comparand + value;
                    toolTipVisibleChanged = Interlocked.CompareExchange<EventHandler>(ref this.ToolTipVisibleChanged, handler3, comparand);
                    if (ReferenceEquals(toolTipVisibleChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler toolTipVisibleChanged = this.ToolTipVisibleChanged;
                while (true)
                {
                    EventHandler comparand = toolTipVisibleChanged;
                    EventHandler handler3 = comparand - value;
                    toolTipVisibleChanged = Interlocked.CompareExchange<EventHandler>(ref this.ToolTipVisibleChanged, handler3, comparand);
                    if (ReferenceEquals(toolTipVisibleChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Visible property of an Item has changed.")]
        public event EventHandler VisibleChanged
        {
            add
            {
                EventHandler visibleChanged = this.VisibleChanged;
                while (true)
                {
                    EventHandler comparand = visibleChanged;
                    EventHandler handler3 = comparand + value;
                    visibleChanged = Interlocked.CompareExchange<EventHandler>(ref this.VisibleChanged, handler3, comparand);
                    if (ReferenceEquals(visibleChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler visibleChanged = this.VisibleChanged;
                while (true)
                {
                    EventHandler comparand = visibleChanged;
                    EventHandler handler3 = comparand - value;
                    visibleChanged = Interlocked.CompareExchange<EventHandler>(ref this.VisibleChanged, handler3, comparand);
                    if (ReferenceEquals(visibleChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public BaseItem() : this("", "")
        {
        }

        public BaseItem(string sItemName) : this(sItemName, "")
        {
        }

        public BaseItem(string sItemName, string ItemText)
        {
            this.m_Name = "";
            this.m_GlobalName = "";
            this.m_ShortcutString = "";
            this.m_ClickRepeatInterval = 600;
            this.m_AutoCollapseOnClick = true;
            this.m_GlobalItem = true;
            this.m_ShouldSerialize = true;
            this.m_AllowOnlyOneSubItemExpanded = true;
            this.m_AccessibleDefaultActionDescription = "";
            this.m_AccessibleRole = System.Windows.Forms.AccessibleRole.Default;
            this.m_AccessibleName = "";
            this.m_AccessibleDescription = "";
            this.m_IsAccessible = true;
            this.m_OriginalBarName = "";
            this.m_OriginalPosition = -1;
            this.m_KeyTips = "";
            this.DesignTimeMouseDownPoint = Point.Empty;
            this.RenderText = true;
            this._IsRendered = true;
            this._DesignTimeVisible = true;
            this._CollapseAllBeforeRaisingClick = true;
            this._AccessKeyEnabled = true;
            this._AllowDrop = true;
            this._Margin = new FastReport.DevComponents.DotNetBar.Padding(0);
            ItemText ??= "";
            this.m_Text = ItemText;
            if (this.m_Text != "")
            {
                this.m_AccessKey = NativeFunctions.GetAccessKey(this.m_Text);
            }
            this.m_Rect = Rectangle.Empty;
            this.m_ContainerControl = null;
            this.m_HotSubItem = null;
            this.m_IsContainer = false;
            this.m_SubItems = null;
            this.m_Parent = null;
            this.m_NeedRecalcSize = true;
            this.m_Visible = true;
            this.m_Expanded = false;
            this.m_AutoExpand = false;
            this.m_ItemData = null;
            this.m_Enabled = true;
            this.m_BeginGroup = false;
            this.m_Style = eDotNetBarStyle.OfficeXP;
            this.m_Description = "";
            this.m_Tooltip = "";
            this.m_Name = sItemName;
            this.m_Category = "";
            this.m_Orientation = eOrientation.Horizontal;
            this.m_ToolTipWnd = null;
            this.m_Id = ++s_IdCounter;
            this.m_IsOnCustomizeMenu = false;
            this.m_IsOnCustomizeDialog = false;
            this.m_SystemItem = false;
            this.m_Shortcuts = null;
            this.m_DesignMode = false;
            this.m_CanCustomize = true;
            this.m_ShowSubItems = true;
            this.m_ItemAlignment = eItemAlignment.Near;
            this.m_Focused = false;
            this.m_Owner = null;
            this.MarkupTextChanged();
        }

        internal void ClearClick()
        {
            this.Click = null;
        }

        private void ClickCollapseAll()
        {
            if (this.m_AutoCollapseOnClick)
            {
                if (((!this.SystemItem || (this.SystemItem && this.Name.StartsWith("mdi-"))) && (IsOnPopup(this) && ((this.m_Parent == null) || (!this.m_Parent.SystemItem || (this.m_Parent is DisplayMoreItem))))) && (!(this is PopupItem) || (!((PopupItem) this).ShowSubItems || ((this.SubItems.Count <= 0) && (((PopupItem) this).PopupType != ePopupType.Container)))))
                {
                    CollapseAll(this);
                }
                if ((this.m_Parent != null) && (this.m_Parent.AutoExpand && (this.SubItems.Count == 0)))
                {
                    this.m_Parent.AutoExpand = false;
                }
            }
        }

        public object Clone() => 
            this.Copy();

        public static void CollapseAll(BaseItem objItem)
        {
            if (objItem != null)
            {
                do
                {
                    Control containerControl = objItem.ContainerControl as Control;
                    if (containerControl is MenuPanel)
                    {
                        if (objItem.Parent != null)
                        {
                            objItem = objItem.Parent;
                        }
                    }
                    else if (containerControl is Bar)
                    {
                        if (((Bar) containerControl).ParentInternal == null)
                        {
                            break;
                        }
                        objItem = ((Bar) containerControl).ParentItem;
                    }
                    else
                    {
                        if ((objItem is RadialMenuContainer) && (objItem.Parent != null))
                        {
                            break;
                        }
                        if (objItem.Parent != null)
                        {
                            objItem = objItem.Parent;
                        }
                    }
                }
                while ((objItem != null) && (objItem.Parent != null));
                if (objItem != null)
                {
                    objItem.Expanded = false;
                    objItem.AutoExpand = false;
                    if (objItem.Parent != null)
                    {
                        objItem.Parent.AutoExpand = false;
                    }
                }
            }
        }

        public static void CollapseSubItems(BaseItem item)
        {
            if ((item != null) || (item.SubItems.Count != 0))
            {
                BaseItem[] array = new BaseItem[item.SubItems.Count];
                item.SubItems.CopyTo(array, 0);
                foreach (BaseItem item2 in array)
                {
                    if (item2.Expanded)
                    {
                        item2.Expanded = false;
                    }
                }
            }
        }

        public static void CollapseSubItemsTree(BaseItem item)
        {
            if ((item != null) || (item.SubItems.Count != 0))
            {
                BaseItem[] array = new BaseItem[item.SubItems.Count];
                item.SubItems.CopyTo(array, 0);
                foreach (BaseItem item2 in array)
                {
                    CollapseSubItemsTree(item2);
                    if (item2.Expanded)
                    {
                        item2.Expanded = false;
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void ContainerGotFocus()
        {
            if (this.m_SubItems != null)
            {
                foreach (BaseItem item in this.m_SubItems)
                {
                    item.ContainerGotFocus();
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void ContainerLostFocus(bool appLostFocus)
        {
            if (this.m_SubItems != null)
            {
                foreach (BaseItem item in this.m_SubItems)
                {
                    item.ContainerLostFocus(appLostFocus);
                }
            }
            if (this.m_HotSubItem != null)
            {
                bool flag = true;
                if (!appLostFocus)
                {
                    Control containerControl = this.ContainerControl as Control;
                    if ((containerControl != null) && this.m_HotSubItem.DisplayRectangle.Contains(containerControl.PointToClient(Control.MousePosition)))
                    {
                        flag = false;
                    }
                }
                if (flag)
                {
                    this.m_HotSubItem.InternalMouseLeave();
                    this.HotSubItem = null;
                }
            }
            if (this.Focused)
            {
                IOwner owner = this.GetOwner() as IOwner;
                if (owner != null)
                {
                    owner.SetFocusItem(null);
                }
            }
        }

        public abstract BaseItem Copy();
        protected virtual void CopyToItem(BaseItem objCopy)
        {
            objCopy.Visible = this.m_Visible;
            objCopy.SetIsContainer(this.m_IsContainer);
            objCopy.AutoExpand = this.m_AutoExpand;
            objCopy.BeginGroup = this.m_BeginGroup;
            objCopy.Enabled = this.m_Enabled;
            objCopy.Description = this.m_Description;
            objCopy.Tooltip = this.m_Tooltip;
            objCopy.Category = this.m_Category;
            objCopy.Orientation = this.m_Orientation;
            objCopy.Text = this.m_Text;
            objCopy.Name = this.m_Name;
            objCopy.GlobalName = this.m_GlobalName;
            objCopy.GlobalItem = this.m_GlobalItem;
            objCopy.Style = this.m_Style;
            objCopy.SetDesignMode(this.m_DesignMode);
            objCopy.ShowSubItems = this.m_ShowSubItems;
            objCopy.Stretch = this.m_Stretch;
            if ((this.m_Shortcuts != null) && (this.m_Shortcuts.Count > 0))
            {
                objCopy.Shortcuts.FromString(this.m_Shortcuts.ToString(","), ",");
            }
            objCopy.Click = this.Click;
            objCopy.ExpandChange = this.ExpandChange;
            objCopy.LostFocus = this.LostFocus;
            objCopy.GotFocus = this.GotFocus;
            objCopy.MouseDown = this.MouseDown;
            objCopy.MouseEnter = this.MouseEnter;
            objCopy.MouseHover = this.MouseHover;
            objCopy.MouseLeave = this.MouseLeave;
            objCopy.MouseMove = this.MouseMove;
            objCopy.MouseUp = this.MouseUp;
            objCopy.VisibleChanged = this.VisibleChanged;
            objCopy.EnabledChanged = this.EnabledChanged;
            objCopy.TextChanged = this.TextChanged;
            objCopy.IsRightToLeft = this.IsRightToLeft;
            objCopy.Cursor = this.m_Cursor;
            objCopy.ThemeAware = this.m_ThemeAware;
            objCopy.AutoCollapseOnClick = this.AutoCollapseOnClick;
            objCopy.Tag = this.m_ItemData;
            objCopy.CanCustomize = this.m_CanCustomize;
            objCopy.Command = this.Command;
            objCopy.CommandParameter = this.CommandParameter;
            objCopy.KeyTips = this.KeyTips;
            if (this.m_SubItems != null)
            {
                foreach (BaseItem item in this.m_SubItems)
                {
                    objCopy.SubItems.Add(item.Copy());
                }
            }
            if (this.ItemCopied != null)
            {
                this.ItemCopied(objCopy, new EventArgs());
            }
        }

        protected virtual System.Windows.Forms.AccessibleObject CreateAccessibilityInstance()
        {
            this._ItemAccessibleObject ??= new ItemAccessibleObject(this);
            return this._ItemAccessibleObject;
        }

        private void DelayedInvokeTimerTick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer timer = (System.Windows.Forms.Timer) sender;
            MethodInvoker tag = (MethodInvoker) timer.Tag;
            timer.Stop();
            timer.Dispose();
            if (!this.IsDisposed)
            {
                tag();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void Deserialize(ItemSerializationContext context)
        {
            string str;
            XmlElement itemXmlElement = context.ItemXmlElement;
            this.m_Name = itemXmlElement.GetAttribute("name");
            if (itemXmlElement.HasAttribute("globalname"))
            {
                this.m_GlobalName = itemXmlElement.GetAttribute("globalname");
            }
            this.m_Text = itemXmlElement.GetAttribute("text");
            this.m_AccessKey = NativeFunctions.GetAccessKey(this.m_Text);
            this.m_IsContainer = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("iscontainer"));
            if (context._DesignerHost == null)
            {
                this.m_Visible = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("visible"));
            }
            else
            {
                TypeDescriptor.GetProperties(this)["Visible"].SetValue(this, XmlConvert.ToBoolean(itemXmlElement.GetAttribute("visible")));
            }
            this.m_ItemData = (itemXmlElement.GetAttribute("itemdata") == "") ? null : itemXmlElement.GetAttribute("itemdata");
            this.m_Enabled = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("enabled"));
            this.m_BeginGroup = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("begingroup"));
            this.m_Style = (eDotNetBarStyle) XmlConvert.ToInt32(itemXmlElement.GetAttribute("style"));
            this.m_Description = itemXmlElement.GetAttribute("desc");
            this.m_Tooltip = itemXmlElement.GetAttribute("tooltip");
            this.m_Category = itemXmlElement.GetAttribute("category");
            this.m_CanCustomize = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("cancustomize"));
            this.m_ShowSubItems = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("showsubitems"));
            this.m_ItemAlignment = (eItemAlignment) XmlConvert.ToInt32(itemXmlElement.GetAttribute("itemalignment"));
            this.m_Stretch = itemXmlElement.HasAttribute("stretch") && XmlConvert.ToBoolean(itemXmlElement.GetAttribute("stretch"));
            if (itemXmlElement.HasAttribute("global"))
            {
                this.m_GlobalItem = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("global"));
            }
            if (itemXmlElement.HasAttribute("themes"))
            {
                this.m_ThemeAware = XmlConvert.ToBoolean(itemXmlElement.GetAttribute("themes"));
            }
            if (itemXmlElement.HasAttribute("adefdesc"))
            {
                this.m_AccessibleDefaultActionDescription = itemXmlElement.GetAttribute("adefdesc");
            }
            if (itemXmlElement.HasAttribute("adesc"))
            {
                this.m_AccessibleDescription = itemXmlElement.GetAttribute("adesc");
            }
            if (itemXmlElement.HasAttribute("aname"))
            {
                this.m_AccessibleName = itemXmlElement.GetAttribute("aname");
            }
            if (itemXmlElement.HasAttribute("arole"))
            {
                this.m_AccessibleRole = (System.Windows.Forms.AccessibleRole) XmlConvert.ToInt32(itemXmlElement.GetAttribute("arole"));
            }
            this.m_AutoCollapseOnClick = !itemXmlElement.HasAttribute("autocollapse") || XmlConvert.ToBoolean(itemXmlElement.GetAttribute("autocollapse"));
            this.m_ClickAutoRepeat = itemXmlElement.HasAttribute("autorepeat") && XmlConvert.ToBoolean(itemXmlElement.GetAttribute("autorepeat"));
            this.m_ClickRepeatInterval = !itemXmlElement.HasAttribute("clickrepinterv") ? 600 : XmlConvert.ToInt32(itemXmlElement.GetAttribute("clickrepinterv"));
            if (itemXmlElement.HasAttribute("cur") && ((str = itemXmlElement.GetAttribute("cur")) != null))
            {
                int num;
                if (<PrivateImplementationDetails>{B1B1D0D0-B392-4BC5-9AB5-E1A4802B3C23}.$$method0x60001f9-1 == null)
                {
                    Dictionary<string, int> dictionary1 = new Dictionary<string, int>(0x1b);
                    dictionary1.Add("4", 0);
                    dictionary1.Add("1", 1);
                    dictionary1.Add("2", 2);
                    dictionary1.Add("3", 3);
                    dictionary1.Add("5", 4);
                    dictionary1.Add("6", 5);
                    dictionary1.Add("7", 6);
                    dictionary1.Add("8", 7);
                    dictionary1.Add("9", 8);
                    dictionary1.Add("10", 9);
                    dictionary1.Add("11", 10);
                    dictionary1.Add("12", 11);
                    dictionary1.Add("13", 12);
                    dictionary1.Add("14", 13);
                    dictionary1.Add("15", 14);
                    dictionary1.Add("16", 15);
                    dictionary1.Add("17", 0x10);
                    dictionary1.Add("18", 0x11);
                    dictionary1.Add("19", 0x12);
                    dictionary1.Add("20", 0x13);
                    dictionary1.Add("21", 20);
                    dictionary1.Add("22", 0x15);
                    dictionary1.Add("23", 0x16);
                    dictionary1.Add("24", 0x17);
                    dictionary1.Add("25", 0x18);
                    dictionary1.Add("26", 0x19);
                    dictionary1.Add("27", 0x1a);
                    <PrivateImplementationDetails>{B1B1D0D0-B392-4BC5-9AB5-E1A4802B3C23}.$$method0x60001f9-1 = dictionary1;
                }
                if (<PrivateImplementationDetails>{B1B1D0D0-B392-4BC5-9AB5-E1A4802B3C23}.$$method0x60001f9-1.TryGetValue(str, out num))
                {
                    switch (num)
                    {
                        case 0:
                            this.m_Cursor = Cursors.Hand;
                            break;

                        case 1:
                            this.m_Cursor = Cursors.AppStarting;
                            break;

                        case 2:
                            this.m_Cursor = Cursors.Arrow;
                            break;

                        case 3:
                            this.m_Cursor = Cursors.Cross;
                            break;

                        case 4:
                            this.m_Cursor = Cursors.Help;
                            break;

                        case 5:
                            this.m_Cursor = Cursors.HSplit;
                            break;

                        case 6:
                            this.m_Cursor = Cursors.IBeam;
                            break;

                        case 7:
                            this.m_Cursor = Cursors.No;
                            break;

                        case 8:
                            this.m_Cursor = Cursors.NoMove2D;
                            break;

                        case 9:
                            this.m_Cursor = Cursors.NoMoveHoriz;
                            break;

                        case 10:
                            this.m_Cursor = Cursors.NoMoveVert;
                            break;

                        case 11:
                            this.m_Cursor = Cursors.PanEast;
                            break;

                        case 12:
                            this.m_Cursor = Cursors.PanNE;
                            break;

                        case 13:
                            this.m_Cursor = Cursors.PanNorth;
                            break;

                        case 14:
                            this.m_Cursor = Cursors.PanNW;
                            break;

                        case 15:
                            this.m_Cursor = Cursors.PanSE;
                            break;

                        case 0x10:
                            this.m_Cursor = Cursors.PanSouth;
                            break;

                        case 0x11:
                            this.m_Cursor = Cursors.PanSW;
                            break;

                        case 0x12:
                            this.m_Cursor = Cursors.PanWest;
                            break;

                        case 0x13:
                            this.m_Cursor = Cursors.SizeAll;
                            break;

                        case 20:
                            this.m_Cursor = Cursors.SizeNESW;
                            break;

                        case 0x15:
                            this.m_Cursor = Cursors.SizeNS;
                            break;

                        case 0x16:
                            this.m_Cursor = Cursors.SizeNWSE;
                            break;

                        case 0x17:
                            this.m_Cursor = Cursors.SizeWE;
                            break;

                        case 0x18:
                            this.m_Cursor = Cursors.UpArrow;
                            break;

                        case 0x19:
                            this.m_Cursor = Cursors.VSplit;
                            break;

                        case 0x1a:
                            this.m_Cursor = Cursors.WaitCursor;
                            break;

                        default:
                            break;
                    }
                }
            }
            XmlNodeList elementsByTagName = itemXmlElement.GetElementsByTagName("subitems");
            if (elementsByTagName.Count > 0)
            {
                foreach (XmlElement element2 in elementsByTagName[0].ChildNodes)
                {
                    BaseItem item = context.CreateItemFromXml(element2);
                    if (item != null)
                    {
                        this.SubItems.Add(item);
                        context.ItemXmlElement = element2;
                        item.Deserialize(context);
                        context.ItemXmlElement = itemXmlElement;
                    }
                }
            }
            if (itemXmlElement.HasAttribute("shortcuts"))
            {
                this.m_Shortcuts ??= new ShortcutsCollection(this);
                this.m_Shortcuts.FromString(itemXmlElement.GetAttribute("shortcuts"), ",");
            }
            if (context.HasDeserializeItemHandlers)
            {
                XmlNodeList list2 = itemXmlElement.GetElementsByTagName("customData");
                if (list2.Count > 0)
                {
                    SerializeItemEventArgs e = new SerializeItemEventArgs(this, itemXmlElement, list2[0] as XmlElement);
                    context.Serializer.InvokeDeserializeItem(e);
                }
            }
            this.MarkupTextChanged();
        }

        protected override void Dispose(bool disposing)
        {
            if (this.m_Expanded && (((this.Site != null) && !this.Site.DesignMode) || (this.Site == null)))
            {
                this.Expanded = false;
            }
            this.HideToolTip();
            if (this.m_Parent != null)
            {
                this.m_Parent = null;
            }
            IOwner owner = this.GetOwner() as IOwner;
            if (owner != null)
            {
                owner.RemoveShortcutsFromItem(this);
            }
            if ((this.Site == null) || ((this.Site != null) && !this.Site.DesignMode))
            {
                if ((this.m_SubItems != null) && (this.m_SubItems.Count > 0))
                {
                    ArrayList list = new ArrayList(this.m_SubItems.Count);
                    this.m_SubItems.CopyTo(list);
                    foreach (BaseItem item in list)
                    {
                        if (ReferenceEquals(item.Parent, this))
                        {
                            item.Dispose();
                        }
                    }
                    this.m_SubItems._Clear();
                }
                this.m_SubItems = null;
            }
            if ((this.Site == null) || ((this.Site != null) && !this.Site.DesignMode))
            {
                if (this.m_Shortcuts != null)
                {
                    this.m_Shortcuts = null;
                }
                this.m_ContainerControl = null;
            }
            if (this._Command != null)
            {
                this.Command = null;
            }
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.HyperLinkClick -= new EventHandler(this.TextMarkupLinkClick);
                this.m_TextMarkup = null;
            }
            this.m_IsDisposed = true;
            base.Dispose(disposing);
        }

        internal virtual void DoAccesibleDefaultAction()
        {
            if ((this.VisibleSubItems <= 0) || (!this.IsOnMenu && (!this.IsOnMenuBar && !this._AccessibleExpandAction)))
            {
                this.RaiseClick(eEventSource.Keyboard);
            }
            else
            {
                if (this.Expanded)
                {
                    this.Expanded = false;
                    if ((this.Parent != null) && this.IsOnMenuBar)
                    {
                        this.Parent.AutoExpand = false;
                    }
                }
                else
                {
                    if (this.IsOnMenuBar && (this.Parent != null))
                    {
                        this.Parent.AutoExpand = true;
                    }
                    this.Expanded = true;
                }
                this.Refresh();
                this._AccessibleExpandAction = false;
            }
        }

        protected internal void DrawInsertMarker(Graphics g)
        {
            IOwner owner = this.GetOwner() as IOwner;
            if (((this.m_DesignInsertMarker != eDesignInsertPosition.None) && (this.Visible && this.Displayed)) && (((owner != null) && owner.DragInProgress) || this.DesignMode))
            {
                Color color = ColorScheme.GetColor("834DD5");
                Color color2 = ColorScheme.GetColor("CCCFF8");
                int num = 4;
                int num2 = 1;
                int num3 = 2;
                if (this.IsDesignMarkHorizontal)
                {
                    Point point = new Point(this.m_Rect.X, this.m_Rect.Y + num3);
                    Point point2 = new Point(this.m_Rect.X, this.m_Rect.Bottom - (num3 + 1));
                    if (this.m_DesignInsertMarker == eDesignInsertPosition.After)
                    {
                        point = new Point(this.m_Rect.Right - (num * 2), this.m_Rect.Y + num3);
                        point2 = new Point(this.m_Rect.Right - (num * 2), this.m_Rect.Bottom - (num3 + 1));
                    }
                    using (SolidBrush brush = new SolidBrush(color2))
                    {
                        using (Pen pen = new Pen(color, 1f))
                        {
                            using (GraphicsPath path = new GraphicsPath())
                            {
                                path.AddLine(point.X, point.Y + num, point.X + num, point.Y);
                                path.AddLine((int) (point.X + (num * 2)), (int) (point.Y + num), (int) (point.X + ((num * 2) - (num - num2))), (int) (point.Y + num));
                                path.AddLine((int) (point2.X + ((num * 2) - (num - num2))), (int) (point2.Y - num), (int) (point2.X + (num * 2)), (int) (point2.Y - num));
                                path.AddLine(point2.X + num, point2.Y, point2.X, point2.Y - num);
                                path.AddLine((int) (point2.X + (num - num2)), (int) (point2.Y - num), (int) (point.X + (num - num2)), (int) (point.Y + num));
                                path.CloseAllFigures();
                                g.FillPath(brush, path);
                                g.DrawPath(pen, path);
                            }
                        }
                    }
                }
                else
                {
                    Point point3 = new Point(this.m_Rect.X + num3, this.m_Rect.Y);
                    Point point4 = new Point(this.m_Rect.Right - (num3 + 1), this.m_Rect.Y);
                    if (this.m_DesignInsertMarker == eDesignInsertPosition.After)
                    {
                        point3 = new Point(this.m_Rect.X + num3, this.m_Rect.Bottom - ((num * 2) + 1));
                        point4 = new Point(this.m_Rect.Right - (num3 + 1), this.m_Rect.Bottom - ((num * 2) + 1));
                    }
                    using (SolidBrush brush2 = new SolidBrush(color2))
                    {
                        using (Pen pen2 = new Pen(color, 1f))
                        {
                            using (GraphicsPath path2 = new GraphicsPath())
                            {
                                path2.AddLine(point3.X, point3.Y + num, point3.X + num, point3.Y);
                                path2.AddLine((int) (point3.X + num), (int) (point3.Y + (num - num2)), (int) (point4.X - num), (int) (point4.Y + (num - num2)));
                                path2.AddLine(point4.X - num, point4.Y, point4.X, point4.Y + num);
                                path2.AddLine((int) (point4.X - num), (int) (point4.Y + (num * 2)), (int) (point4.X - num), (int) (point4.Y + ((num * 2) - (num - num3))));
                                path2.AddLine((int) (point3.X + num), (int) (point3.Y + ((num * 2) - (num - num3))), (int) (point3.X + num), (int) (point3.Y + (num * 2)));
                                path2.CloseAllFigures();
                                g.FillPath(brush2, path2);
                                g.DrawPath(pen2, path2);
                            }
                        }
                    }
                }
            }
        }

        protected virtual void ExecuteCommand()
        {
            if ((this._Command != null) && (!(this._Command is FastReport.DevComponents.DotNetBar.Command) || !((FastReport.DevComponents.DotNetBar.Command) this._Command).IsSyncingCommand))
            {
                CommandManager.ExecuteCommand(this);
            }
        }

        internal void ExecuteCommandInternal()
        {
            this.ExecuteCommand();
        }

        protected internal virtual BaseItem ExpandedItem()
        {
            if (this.m_IsContainer && (this.m_SubItems != null))
            {
                using (IEnumerator enumerator = this.m_SubItems.GetEnumerator())
                {
                    while (true)
                    {
                        BaseItem item3;
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        BaseItem current = (BaseItem) enumerator.Current;
                        if ((current is GalleryContainer) && ((GalleryContainer) current).IsGalleryPopupOpen)
                        {
                            item3 = current;
                        }
                        else if (!(current is ItemContainer))
                        {
                            if (!current.Expanded)
                            {
                                continue;
                            }
                            item3 = current;
                        }
                        else
                        {
                            BaseItem item2 = current.ExpandedItem();
                            if (item2 == null)
                            {
                                continue;
                            }
                            item3 = item2;
                        }
                        return item3;
                    }
                }
            }
            return null;
        }

        public virtual void Focus()
        {
            if (IsOnPopup(this))
            {
                MenuPanel containerControl = this.ContainerControl as MenuPanel;
                if ((containerControl != null) && (containerControl.ParentItem.Parent == null))
                {
                    containerControl.SetFocusItem(this);
                    return;
                }
            }
            IOwner owner = this.GetOwner() as IOwner;
            if (owner != null)
            {
                owner.SetFocusItem(this);
            }
            else
            {
                this.OnGotFocus();
            }
            if (this.Parent != null)
            {
                this.Parent.OnSubItemGotFocus(this);
            }
        }

        protected internal BaseItem FocusedItem()
        {
            if (this.m_IsContainer && (this.m_SubItems != null))
            {
                using (IEnumerator enumerator = this.m_SubItems.GetEnumerator())
                {
                    while (true)
                    {
                        BaseItem item3;
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (current.Focused)
                        {
                            item3 = current;
                        }
                        else
                        {
                            if (!current.IsContainer)
                            {
                                continue;
                            }
                            BaseItem item2 = current.FocusedItem();
                            if (item2 == null)
                            {
                                continue;
                            }
                            item3 = item2;
                        }
                        return item3;
                    }
                }
            }
            return null;
        }

        internal void GenerateAccessibilityEvent(AccessibleEvents e)
        {
            if ((this.ContainerControl is Bar) && ((Bar) this.ContainerControl).m_AccessibleObjectCreated)
            {
                Bar.BarAccessibleObject accessibilityObject = ((Bar) this.ContainerControl).AccessibilityObject as Bar.BarAccessibleObject;
                if (accessibilityObject != null)
                {
                    accessibilityObject.GenerateEvent(this, e);
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public object GetContainerControl(bool checkIsContainer) => 
            (this.m_Parent != null) ? (((this.m_ContainerControl != null) || (!this.m_Parent.IsContainer && checkIsContainer)) ? this.m_ContainerControl : this.m_Parent.GetContainerControl(checkIsContainer)) : this.m_ContainerControl;

        internal bool GetEnabled() => 
            this.GetEnabled(this.GetContainerControl(false) as Control);

        internal bool GetEnabled(Control container)
        {
            if (!this.m_Enabled || (container == null))
            {
                return this.m_Enabled;
            }
            if (!container.Enabled)
            {
                return false;
            }
            if (this.m_Parent != null)
            {
                for (BaseItem item = this.m_Parent; item != null; item = item.Parent)
                {
                    if (!item.Enabled)
                    {
                        return false;
                    }
                }
            }
            return (container.Enabled && this.m_Enabled);
        }

        public override int GetHashCode() => 
            this.m_Id;

        protected virtual Rectangle GetInvalidateBounds() => 
            this.m_Rect;

        protected internal IOwnerItemEvents GetIOwnerItemEvents() => 
            this.GetOwner() as IOwnerItemEvents;

        public object GetOwner()
        {
            if (this.m_Owner != null)
            {
                return this.m_Owner;
            }
            Control containerControl = this.ContainerControl as Control;
            return (!(containerControl is Bar) ? (!(containerControl is MenuPanel) ? this.m_Parent?.GetOwner() : ((MenuPanel) containerControl).Owner) : ((Bar) containerControl).Owner);
        }

        internal Control GetParentControl()
        {
            Control containerControl = this.ContainerControl as Control;
            if (containerControl == null)
            {
                for (BaseItem item = this.ContainerControl as BaseItem; item != null; item = item.Parent)
                {
                    containerControl = item.ContainerControl as Control;
                    if (containerControl != null)
                    {
                        break;
                    }
                }
            }
            return containerControl;
        }

        protected virtual string GetTooltipShortcutString() => 
            this.ShortcutString;

        protected internal unsafe void HideToolTip()
        {
            if (this.m_ToolTipWnd != null)
            {
                Rectangle bounds = this.m_ToolTipWnd.Bounds;
                Rectangle* rectanglePtr1 = &bounds;
                rectanglePtr1.Width += 5;
                Rectangle* rectanglePtr2 = &bounds;
                rectanglePtr2.Height += 6;
                this.OnTooltip(false);
                this.OnToolTipVisibleChanged(new EventArgs());
                try
                {
                    if (this.m_ToolTipWnd != null)
                    {
                        this.m_ToolTipWnd.Hide();
                        this.m_ToolTipWnd.Dispose();
                        this.m_ToolTipWnd = null;
                    }
                }
                catch
                {
                }
                if (this.ContainerControl != null)
                {
                    Control containerControl = this.ContainerControl as Control;
                    if (containerControl != null)
                    {
                        containerControl.Invalidate(containerControl.RectangleToClient(bounds), false);
                    }
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void InternalClick(MouseButtons mb, Point mpos)
        {
            if (this.m_HotSubItem != null)
            {
                this.m_HotSubItem.InternalClick(mb, mpos);
            }
            else if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.Click(this.ContainerControl as Control);
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void InternalDoubleClick(MouseButtons mb, Point mpos)
        {
            if (this.m_HotSubItem != null)
            {
                this.m_HotSubItem.InternalDoubleClick(mb, mpos);
            }
            else
            {
                this.InvokeDoubleClick();
                IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
                {
                    iOwnerItemEvents.InvokeItemDoubleClick(this, new MouseEventArgs(mb, 2, mpos.X, mpos.Y, 0));
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void InternalKeyDown(KeyEventArgs objArg)
        {
            if (this.m_DesignMode)
            {
                objArg.Handled = true;
            }
            else
            {
                if (this.m_HotSubItem != null)
                {
                    this.m_HotSubItem.InternalKeyDown(objArg);
                }
                if ((((objArg.KeyCode == Keys.Enter) || (objArg.KeyCode == Keys.Enter)) && (!this.IsOnMenuBar && ((!this.IsOnMenu && !this.ShowSubItems) || (this.SubItems.Count <= 0)))) && this.GetEnabled())
                {
                    this.RaiseClick(eEventSource.Keyboard);
                    objArg.Handled = true;
                    if ((this.GetOwner() is RibbonStrip) || (this.GetOwner() is RibbonBar))
                    {
                        ((ItemControl) this.GetOwner()).ReleaseFocus();
                        ((ItemControl) this.GetOwner()).MenuFocus = false;
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public virtual void InternalMouseDown(MouseEventArgs objArg)
        {
            IOwner owner = null;
            this.m_MouseDownPt = new Point(objArg.X, objArg.Y);
            BaseItem objA = this.ExpandedItem();
            if ((objA != null) && (!ReferenceEquals(objA, this.m_HotSubItem) && (!this.DesignMode && (this.m_AllowOnlyOneSubItemExpanded && this.ShouldCollapseParentItem()))))
            {
                objA.Expanded = false;
                this.m_AutoExpand = false;
            }
            if (this.m_DesignMode && (this.m_CanCustomize || ((this.Site != null) && this.Site.DesignMode)))
            {
                if (this.IsContainer && (this.SubItems.Count > 0))
                {
                    BaseItem objFocusItem = this.ItemAtLocation(objArg.X, objArg.Y);
                    if (((objFocusItem != null) && ((objFocusItem.CanCustomize || ((this.Site != null) && this.Site.DesignMode)) || ((objFocusItem.Site != null) && objFocusItem.Site.DesignMode))) && (!objFocusItem.DesignMode || objFocusItem.DesignTimeVisible))
                    {
                        owner = this.GetOwner() as IOwner;
                        if (owner != null)
                        {
                            owner.SetFocusItem(objFocusItem);
                        }
                    }
                    else if (objFocusItem == null)
                    {
                        owner = this.GetOwner() as IOwner;
                        if (owner != null)
                        {
                            owner.SetFocusItem(null);
                        }
                    }
                    if ((objFocusItem != null) && !ReferenceEquals(objFocusItem, this))
                    {
                        objFocusItem.InternalMouseDown(objArg);
                    }
                }
                if ((objArg.Button == MouseButtons.Right) && !this.m_IsContainer)
                {
                    owner = this.GetOwner() as IOwner;
                    if (owner != null)
                    {
                        owner.DesignTimeContextMenu(this);
                    }
                }
            }
            if (!this.DesignMode)
            {
                owner = this.GetOwner() as IOwner;
                if (((owner != null) && (owner.GetFocusItem() != null)) && !ReferenceEquals(this.ItemAtLocation(objArg.X, objArg.Y), owner.GetFocusItem()))
                {
                    owner.GetFocusItem().ReleaseFocus();
                }
            }
            if (this.m_HotSubItem != null)
            {
                this.m_HotSubItem.InternalMouseDown(objArg);
            }
            else if (!this.m_DesignMode)
            {
                if (this.m_TextMarkup != null)
                {
                    this.m_TextMarkup.MouseDown(this.ContainerControl as Control, objArg);
                }
                this.RaiseMouseDown(objArg);
                IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
                {
                    iOwnerItemEvents.InvokeMouseDown(this, objArg);
                }
            }
            this.HideToolTip();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public virtual void InternalMouseEnter()
        {
            if (!this.m_DesignMode)
            {
                if (this.MouseEnter != null)
                {
                    this.MouseEnter(this, new EventArgs());
                }
                IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
                {
                    iOwnerItemEvents.InvokeMouseEnter(this, new EventArgs());
                }
            }
            if (!this.DesignMode)
            {
                this.ResetHover();
                Control containerControl = this.ContainerControl as Control;
                if ((this.m_Cursor != null) && (containerControl != null))
                {
                    this.m_ContainerCursor = containerControl.Cursor;
                    containerControl.Cursor = this.m_Cursor;
                }
                if ((!BarUtilities.AlwaysGenerateAccessibilityFocusEvent || (containerControl is MenuPanel)) && (!(containerControl is Bar) || !this.IsOnMenuBar))
                {
                    if ((containerControl is MenuPanel) && !((MenuPanel) containerControl).IsDisposed)
                    {
                        MenuPanel.PopupMenuAccessibleObject accessibilityObject = containerControl.AccessibilityObject as MenuPanel.PopupMenuAccessibleObject;
                        if (accessibilityObject != null)
                        {
                            accessibilityObject.GenerateEvent(this, AccessibleEvents.Focus);
                        }
                    }
                }
                else
                {
                    Bar.BarAccessibleObject accessibilityObject = containerControl.AccessibilityObject as Bar.BarAccessibleObject;
                    if (accessibilityObject != null)
                    {
                        accessibilityObject.GenerateEvent(this, AccessibleEvents.Focus);
                    }
                    else
                    {
                        ItemControlAccessibleObject obj3 = containerControl.AccessibilityObject as ItemControlAccessibleObject;
                        if (obj3 != null)
                        {
                            obj3.GenerateEvent(this, AccessibleEvents.Focus);
                        }
                    }
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void InternalMouseHover()
        {
            if (!this.m_DesignMode)
            {
                if (this.m_HotSubItem != null)
                {
                    if (!this.m_AutoExpand)
                    {
                        BaseItem objB = this.ExpandedItem();
                        if ((objB != null) && (!ReferenceEquals(this.m_HotSubItem, objB) && (objB.Visible && (this.IsOnMenu || ((this.ContainerControl is Bar) || (this.ContainerControl is RibbonBar))))))
                        {
                            objB.Expanded = false;
                        }
                    }
                    if (this.m_HotSubItem != null)
                    {
                        this.m_HotSubItem.InternalMouseHover();
                    }
                }
                else
                {
                    if (Control.MouseButtons == MouseButtons.None)
                    {
                        this.ShowToolTip();
                    }
                    if (!this.m_DesignMode)
                    {
                        if (this.MouseHover != null)
                        {
                            this.MouseHover(this, new EventArgs());
                        }
                        IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                        if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
                        {
                            iOwnerItemEvents.InvokeMouseHover(this, new EventArgs());
                        }
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public virtual void InternalMouseLeave()
        {
            if (this.m_ContainerCursor != null)
            {
                Control containerControl = this.ContainerControl as Control;
                if (containerControl != null)
                {
                    containerControl.Cursor = this.m_ContainerCursor;
                }
                this.m_ContainerCursor = null;
            }
            if (!this.m_DesignMode)
            {
                if (this.m_HotSubItem != null)
                {
                    this.m_HotSubItem.InternalMouseLeave();
                    this.HotSubItem = null;
                }
                else
                {
                    if (this.m_TextMarkup != null)
                    {
                        this.m_TextMarkup.MouseLeave(this.ContainerControl as Control);
                    }
                    if (this.MouseLeave != null)
                    {
                        this.MouseLeave(this, new EventArgs());
                    }
                    IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                    if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
                    {
                        iOwnerItemEvents.InvokeMouseLeave(this, new EventArgs());
                    }
                }
                this.HideToolTip();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public virtual void InternalMouseMove(MouseEventArgs objArg)
        {
            if (this.m_DesignMode && ((objArg.Button == MouseButtons.Left) && ((Math.Abs((int) (objArg.X - this.m_MouseDownPt.X)) >= 2) || (Math.Abs((int) (objArg.Y - this.m_MouseDownPt.Y)) >= 2))))
            {
                BaseItem objItem = this.FocusedItem();
                if ((objItem == null) || !objItem.CanCustomize)
                {
                    if (!this.m_IsContainer && (!this.SystemItem && this.m_CanCustomize))
                    {
                        IOwner owner = this.GetOwner() as IOwner;
                        if (owner != null)
                        {
                            owner.StartItemDrag(this);
                        }
                    }
                }
                else if (!objItem.SystemItem)
                {
                    IOwner owner = this.GetOwner() as IOwner;
                    if (owner != null)
                    {
                        owner.StartItemDrag(objItem);
                    }
                }
            }
            else if (!this.m_IsContainer || this.m_DesignMode)
            {
                if (!this.m_DesignMode)
                {
                    if (this.m_TextMarkup != null)
                    {
                        Control parentControl = this.GetParentControl();
                        if (parentControl != null)
                        {
                            this.m_TextMarkup.MouseMove(parentControl, objArg);
                        }
                    }
                    if (this.MouseMove != null)
                    {
                        this.MouseMove(this, objArg);
                    }
                    IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                    if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
                    {
                        iOwnerItemEvents.InvokeMouseMove(this, objArg);
                    }
                }
            }
            else
            {
                BaseItem objA = this.ItemAtLocation(objArg.X, objArg.Y);
                if ((ReferenceEquals(objA, this.m_HotSubItem) || ((objArg.Button != MouseButtons.None) && ((this.m_HotSubItem != null) && !this.m_CheckMouseMovePressed))) || ((this.m_HotSubItem != null) && (this.m_HotSubItem.MouseDownCapture && (objArg.Button == MouseButtons.Left))))
                {
                    if (this.m_HotSubItem != null)
                    {
                        this.m_HotSubItem.InternalMouseMove(objArg);
                    }
                    else
                    {
                        if (this.MouseMove != null)
                        {
                            this.MouseMove(this, objArg);
                        }
                        IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                        if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
                        {
                            iOwnerItemEvents.InvokeMouseMove(this, objArg);
                        }
                    }
                }
                else
                {
                    this.LeaveHotSubItem(objA);
                    if (objA == null)
                    {
                        this.HotSubItem = null;
                    }
                    else
                    {
                        if (this.m_AutoExpand)
                        {
                            BaseItem item3 = this.ExpandedItem();
                            if ((item3 != null) && !ReferenceEquals(item3, objA))
                            {
                                item3.Expanded = false;
                            }
                        }
                        if (!ReferenceEquals(objA, this))
                        {
                            objA.InternalMouseEnter();
                            objA.InternalMouseMove(objArg);
                            if (objA.GetEnabled() && (this.m_AutoExpand && objA.ShowSubItems))
                            {
                                if (!(objA is PopupItem))
                                {
                                    objA.Expanded = true;
                                }
                                else
                                {
                                    PopupItem item4 = objA as PopupItem;
                                    ePopupAnimation popupAnimation = item4.PopupAnimation;
                                    item4.PopupAnimation = ePopupAnimation.None;
                                    if (objA.SubItems.Count > 0)
                                    {
                                        objA.Expanded = true;
                                    }
                                    item4.PopupAnimation = popupAnimation;
                                }
                            }
                            this.HotSubItem = objA;
                        }
                    }
                    if (this.MouseMove != null)
                    {
                        this.MouseMove(this, objArg);
                    }
                }
                if (this.m_TextMarkup != null)
                {
                    Control parentControl = this.GetParentControl();
                    if (parentControl != null)
                    {
                        this.m_TextMarkup.MouseMove(parentControl, objArg);
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public virtual void InternalMouseUp(MouseEventArgs objArg)
        {
            if (this.m_HotSubItem != null)
            {
                if (this.m_HotSubItem.DisplayRectangle.Contains(objArg.X, objArg.Y) || this.m_HotSubItem.MouseUpNotification)
                {
                    this.m_HotSubItem.InternalMouseUp(objArg);
                }
            }
            else if (this.m_DesignMode)
            {
                BaseItem objA = this.ItemAtLocation(objArg.X, objArg.Y);
                if ((objA != null) && !ReferenceEquals(objA, this))
                {
                    objA.InternalMouseUp(objArg);
                }
            }
            else
            {
                if (this.m_TextMarkup != null)
                {
                    this.m_TextMarkup.MouseUp(this.ContainerControl as Control, objArg);
                }
                this.RaiseMouseUp(objArg);
                IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
                {
                    iOwnerItemEvents.InvokeMouseUp(this, objArg);
                }
                if (((objArg.Button == MouseButtons.Left) || ((objArg.Button == MouseButtons.Right) && this.IsOnContextMenu)) && (this.DisplayRectangle.Contains(objArg.X, objArg.Y) && ((this.DisplayRectangle.Contains(this.m_MouseDownPt) && this.GetEnabled()) || this.IsOnMenu)))
                {
                    this.RaiseClick(eEventSource.Mouse);
                }
            }
            this.m_MouseDownPt = Point.Empty;
        }

        protected virtual void Invalidate()
        {
            Control containerControl = this.ContainerControl as Control;
            if (containerControl != null)
            {
                this.Invalidate(containerControl);
            }
        }

        protected virtual void Invalidate(Control containerControl)
        {
            MethodInvoker method = null;
            MethodInvoker invoker2 = null;
            if (this.DesignMode)
            {
                if ((containerControl is Form) && !(containerControl is RadialMenuPopup))
                {
                    if (IsHandleValid(containerControl))
                    {
                        InvalidateFormCaption(containerControl);
                    }
                    containerControl.Refresh();
                }
                else if (!containerControl.InvokeRequired)
                {
                    containerControl.Invalidate();
                }
                else
                {
                    if (method == null)
                    {
                        method = () => containerControl.Invalidate();
                    }
                    containerControl.BeginInvoke(method);
                }
            }
            else if ((containerControl is Form) && !(containerControl is RadialMenuPopup))
            {
                if (IsHandleValid(containerControl))
                {
                    InvalidateFormCaption(containerControl);
                }
            }
            else if (containerControl.InvokeRequired)
            {
                if (invoker2 == null)
                {
                    invoker2 = () => containerControl.Invalidate(this.GetInvalidateBounds(), true);
                }
                containerControl.BeginInvoke(invoker2);
            }
            else
            {
                containerControl.Invalidate(this.GetInvalidateBounds(), true);
            }
        }

        private static void InvalidateFormCaption(Control containerControl)
        {
            int num = SystemInformation.Border3DSize.Height + SystemInformation.CaptionHeight;
            WinApi.RECT lprcUpdate = new WinApi.RECT(0, -num, containerControl.Width, num);
            WinApi.RedrawWindow(containerControl.Handle, ref lprcUpdate, IntPtr.Zero, WinApi.RedrawWindowFlags.RDW_FRAME | WinApi.RedrawWindowFlags.RDW_INVALIDATE | WinApi.RedrawWindowFlags.RDW_UPDATENOW);
        }

        public object Invoke(Delegate method)
        {
            Control containerControl = this.ContainerControl as Control;
            return (!containerControl.IsDisposed ? containerControl.Invoke(method) : null);
        }

        public object Invoke(Delegate method, object[] args)
        {
            Control containerControl = this.ContainerControl as Control;
            return (!containerControl.IsDisposed ? containerControl.Invoke(method, args) : null);
        }

        protected void InvokeDelayed(MethodInvoker method)
        {
            this.InvokeDelayed(method, 10);
        }

        protected void InvokeDelayed(MethodInvoker method, int delayInterval)
        {
            System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
            timer = new System.Windows.Forms.Timer {
                Tag = method,
                Interval = delayInterval
            };
            timer.Tick += new EventHandler(this.DelayedInvokeTimerTick);
            timer.Start();
        }

        protected virtual void InvokeDoubleClick()
        {
            if (this.DoubleClick != null)
            {
                this.DoubleClick(this, new EventArgs());
            }
        }

        protected internal virtual bool IsAnyOnHandle(IntPtr iHandle)
        {
            bool flag = false;
            if ((this.m_SubItems != null) && (this.m_SubItems.Count != 0))
            {
                BaseItem item = this.m_SubItems[0];
                Control containerControl = null;
                if (item != null)
                {
                    containerControl = item.ContainerControl as Control;
                    if ((containerControl is MenuPanel) && ((MenuPanel) containerControl).PopupMenu)
                    {
                        containerControl = containerControl.Parent;
                    }
                    if ((containerControl != null) && (containerControl.Handle == iHandle))
                    {
                        return true;
                    }
                    item = null;
                }
                foreach (BaseItem item2 in this.m_SubItems)
                {
                    if (item2.Expanded && item2.IsAnyOnHandle(iHandle))
                    {
                        flag = true;
                        break;
                    }
                }
            }
            return flag;
        }

        protected internal static bool IsHandleValid(Control objCtrl) => 
            (objCtrl != null) && (!objCtrl.Disposing && (!objCtrl.IsDisposed && objCtrl.IsHandleCreated));

        public static bool IsOnPopup(BaseItem item)
        {
            if (item == null)
            {
                return false;
            }
            object containerControl = item.ContainerControl;
            return ((containerControl != null) ? (!(containerControl is MenuPanel) ? ((!(containerControl is Bar) || (((Bar) containerControl).BarState != eBarState.Popup)) ? (containerControl is RadialMenuPopup) : true) : true) : false);
        }

        public virtual BaseItem ItemAtLocation(int x, int y)
        {
            if (this.m_IsContainer && (this.m_SubItems != null))
            {
                using (IEnumerator enumerator = this.m_SubItems.GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        BaseItem current = (BaseItem) enumerator.Current;
                        if ((current.Visible || this.m_IsOnCustomizeMenu) && (current.Displayed && (current.DisplayRectangle.Contains(x, y) && (this.m_ViewRectangle.IsEmpty || this.m_ViewRectangle.Contains(x, y)))))
                        {
                            return current;
                        }
                    }
                }
            }
            return null;
        }

        protected virtual void LeaveHotSubItem(BaseItem newMouseOverItem)
        {
            BaseItem hotSubItem = this.m_HotSubItem;
            if (hotSubItem != null)
            {
                hotSubItem.InternalMouseLeave();
                if ((newMouseOverItem != null) && (hotSubItem.Expanded && (this.IsOnMenu || ((this.ContainerControl is Bar) && (((Bar) this.ContainerControl).BarType == eBarType.MenuBar)))))
                {
                    hotSubItem.Expanded = false;
                }
                this.HotSubItem = null;
            }
        }

        private void MarkupTextChanged()
        {
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.HyperLinkClick -= new EventHandler(this.TextMarkupLinkClick);
            }
            this.m_TextMarkup = null;
            if (this.IsMarkupSupported && MarkupParser.IsMarkup(ref this.m_Text))
            {
                this.m_TextMarkup = MarkupParser.Parse(this.m_Text);
                if (this.m_TextMarkup != null)
                {
                    this.m_TextMarkup.HyperLinkClick += new EventHandler(this.TextMarkupLinkClick);
                }
            }
        }

        protected internal virtual void OnAfterItemRemoved(BaseItem item)
        {
            if (item != null)
            {
                if (this.SubItemsChanged != null)
                {
                    this.OnSubItemsChanged(new CollectionChangeEventArgs(CollectionChangeAction.Remove, item));
                }
                IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                if (iOwnerItemEvents != null)
                {
                    iOwnerItemEvents.InvokeItemRemoved(item, this);
                }
            }
        }

        protected internal void OnAppearanceChanged()
        {
            if (!this.m_Refreshing && this.DesignMode)
            {
                this.m_Refreshing = true;
                try
                {
                    Control containerControl = this.ContainerControl as Control;
                    if (containerControl != null)
                    {
                        BarFunctions.InvokeRecalcLayout(containerControl, true);
                    }
                }
                finally
                {
                    this.m_Refreshing = false;
                }
            }
        }

        protected internal virtual void OnBeforeItemRemoved(BaseItem item)
        {
        }

        protected virtual void OnClick()
        {
        }

        protected virtual void OnCommandChanged()
        {
        }

        protected internal virtual void OnContainerChanged(object objOldContainer)
        {
            if ((this.m_SubItems != null) && this.IsContainer)
            {
                foreach (BaseItem item in this.m_SubItems)
                {
                    item.OnContainerChanged(objOldContainer);
                }
            }
        }

        protected virtual void OnDesignModeChanged()
        {
        }

        protected virtual void OnDisplayedChanged()
        {
            if (this.Displayed && this.Visible)
            {
                this.GenerateAccessibilityEvent(AccessibleEvents.Show);
            }
            else
            {
                this.GenerateAccessibilityEvent(AccessibleEvents.Hide);
            }
        }

        protected virtual void OnDragStartPointChanged(Point oldValue, Point newValue)
        {
        }

        protected virtual void OnEnabledChanged()
        {
            if (this.EnabledChanged != null)
            {
                this.EnabledChanged(this, new EventArgs());
            }
        }

        protected internal virtual void OnExpandChange()
        {
            this.HideToolTip();
            this.RaiseExpandChange(EventArgs.Empty);
        }

        protected virtual void OnExternalSizeChange()
        {
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void OnGotFocus()
        {
            this.m_Focused = true;
            if (!this.m_DesignMode)
            {
                IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
                {
                    iOwnerItemEvents.InvokeGotFocus(this, new EventArgs());
                }
            }
            this.Refresh();
            if (this.GotFocus != null)
            {
                this.GotFocus(this, new EventArgs());
            }
        }

        protected virtual void OnHotSubItemChanged(BaseItem newValue, BaseItem oldValue)
        {
        }

        protected virtual void OnIsOnCustomizeDialogChanged()
        {
        }

        protected virtual void OnIsOnCustomizeMenuChanged()
        {
        }

        protected internal virtual void OnItemAdded(BaseItem item)
        {
            if (this.SubItemsChanged != null)
            {
                this.OnSubItemsChanged(new CollectionChangeEventArgs(CollectionChangeAction.Add, item));
            }
            IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
            if (iOwnerItemEvents != null)
            {
                iOwnerItemEvents.InvokeItemAdded(item, new EventArgs());
            }
        }

        protected virtual void OnLeftLocationChanged(int oldValue)
        {
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void OnLostFocus()
        {
            if (!this.IsDisposed)
            {
                if (this.m_DesignMode)
                {
                    this.InternalMouseLeave();
                }
                else
                {
                    IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                    if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
                    {
                        iOwnerItemEvents.InvokeLostFocus(this, new EventArgs());
                    }
                }
                this.m_Focused = false;
                this.Refresh();
                if (this.LostFocus != null)
                {
                    this.LostFocus(this, new EventArgs());
                }
            }
        }

        protected virtual void OnOwnerChanged()
        {
        }

        protected virtual void OnParentChanged()
        {
        }

        protected internal virtual void OnProcessDelayedCommands()
        {
        }

        protected virtual void OnSiteChanged()
        {
        }

        protected virtual void OnStyleChanged()
        {
        }

        protected internal virtual void OnSubItemExpandChange(BaseItem item)
        {
        }

        protected virtual void OnSubItemGotFocus(BaseItem item)
        {
        }

        protected virtual void OnSubItemLostFocus(BaseItem item)
        {
        }

        protected virtual void OnSubItemsChanged(CollectionChangeEventArgs e)
        {
            CollectionChangeEventHandler subItemsChanged = this.SubItemsChanged;
            if (subItemsChanged != null)
            {
                subItemsChanged(this, e);
            }
        }

        protected internal virtual void OnSubItemsClear()
        {
        }

        protected virtual void OnTextChanged()
        {
            this.MarkupTextChanged();
            if (this.TextChanged != null)
            {
                this.TextChanged(this, new EventArgs());
            }
            IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
            if (iOwnerItemEvents != null)
            {
                iOwnerItemEvents.InvokeItemTextChanged(this, new EventArgs());
            }
            this.GenerateAccessibilityEvent(AccessibleEvents.NameChange);
            this.OnAppearanceChanged();
        }

        protected virtual void OnTooltip(bool bShow)
        {
        }

        protected virtual void OnTooltipChanged()
        {
        }

        private void OnToolTipVisibleChanged(EventArgs eventArgs)
        {
            if (this.ToolTipVisibleChanged != null)
            {
                this.ToolTipVisibleChanged(this, eventArgs);
            }
        }

        protected virtual void OnTopLocationChanged(int oldValue)
        {
        }

        protected internal virtual void OnVisibleChanged(bool newValue)
        {
            if (this.VisibleChanged != null)
            {
                this.VisibleChanged(this, new EventArgs());
            }
            if (!this.DesignMode)
            {
                if ((this.Parent != null) && (this.Parent is ItemContainer))
                {
                    this.Parent.NeedRecalcSize = true;
                }
            }
            else if (this.Parent != null)
            {
                this.Parent.NeedRecalcSize = true;
                this.Parent.Refresh();
            }
        }

        public abstract void Paint(ItemPaintArgs p);
        public virtual void RaiseClick()
        {
            this.RaiseClick(eEventSource.Code);
        }

        public virtual void RaiseClick(eEventSource source)
        {
            if (this.CanRaiseClick)
            {
                IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                BaseItem rootParentItem = this.RootParentItem;
                if (this._CollapseAllBeforeRaisingClick)
                {
                    this.ClickCollapseAll();
                }
                if (!this.m_InClickEvent)
                {
                    this.m_InClickEvent = true;
                    try
                    {
                        this.OnClick();
                        if (this.Click != null)
                        {
                            this.Click(this, new EventSourceArgs(source));
                        }
                        if ((rootParentItem == null) || !(rootParentItem.ContainerControl is Bar))
                        {
                            if ((this.GetOwner() is Bar) && (iOwnerItemEvents == null))
                            {
                                ((Bar) this.GetOwner()).InvokeItemClick(this, new EventSourceArgs(source));
                            }
                        }
                        else
                        {
                            Bar containerControl = rootParentItem.ContainerControl as Bar;
                            if (containerControl != null)
                            {
                                containerControl.InvokeItemClick(this, new EventSourceArgs(source));
                            }
                        }
                        if (((iOwnerItemEvents != null) && (!this.SystemItem && !this.IsOnCustomizeMenu)) && !this.IsOnCustomizeDialog)
                        {
                            iOwnerItemEvents.InvokeItemClick(this);
                        }
                    }
                    finally
                    {
                        this.m_InClickEvent = false;
                    }
                    if (!this._CollapseAllBeforeRaisingClick)
                    {
                        this.ClickCollapseAll();
                    }
                }
            }
        }

        protected virtual void RaiseExpandChange(EventArgs e)
        {
            if (this.ExpandChange != null)
            {
                this.ExpandChange(this, e);
            }
            IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
            if ((iOwnerItemEvents != null) && (!this.SystemItem && (!this.IsOnCustomizeMenu && !this.IsOnCustomizeDialog)))
            {
                iOwnerItemEvents.InvokeExpandedChange(this, e);
            }
        }

        protected void RaiseMouseDown(MouseEventArgs objArg)
        {
            if (this.MouseDown != null)
            {
                this.MouseDown(this, objArg);
            }
        }

        protected void RaiseMouseUp(MouseEventArgs objArg)
        {
            if (this.MouseUp != null)
            {
                this.MouseUp(this, objArg);
            }
        }

        public virtual void RecalcSize()
        {
            this.m_NeedRecalcSize = false;
        }

        public virtual void Refresh()
        {
            MethodInvoker method = null;
            if (!this.m_SuspendLayout && ((this.m_Visible || this.m_IsOnCustomizeMenu) && this.m_Displayed))
            {
                Control containerControl = this.ContainerControl as Control;
                if ((containerControl != null) && (IsHandleValid(containerControl) && !(containerControl is ItemsListBox)))
                {
                    if (containerControl.InvokeRequired)
                    {
                        if (method == null)
                        {
                            method = () => this.Refresh();
                        }
                        containerControl.BeginInvoke(method);
                    }
                    else
                    {
                        if (this.m_NeedRecalcSize)
                        {
                            if (this.m_Parent is ItemContainer)
                            {
                                this.m_Parent.RecalcSize();
                            }
                            else
                            {
                                this.RecalcSize();
                                if (this.m_Parent != null)
                                {
                                    this.m_Parent.SubItemSizeChanged(this);
                                }
                            }
                        }
                        this.Invalidate(containerControl);
                    }
                }
            }
        }

        internal void RefreshShortcutString()
        {
            this.m_ShortcutString = "";
            if ((this.m_Shortcuts != null) && (this.m_Shortcuts.Count != 0))
            {
                this.m_ShortcutString = new KeysConverter().ConvertToString((Keys) this.m_Shortcuts[0]);
            }
        }

        public virtual void ReleaseFocus()
        {
            if (this.m_Focused)
            {
                if (IsOnPopup(this))
                {
                    MenuPanel containerControl = this.ContainerControl as MenuPanel;
                    if ((containerControl != null) && (containerControl.ParentItem.Parent == null))
                    {
                        containerControl.SetFocusItem(null);
                        return;
                    }
                }
                IOwner owner = this.GetOwner() as IOwner;
                if (owner != null)
                {
                    owner.SetFocusItem(null);
                }
                else
                {
                    this.OnLostFocus();
                }
                if (this.Parent != null)
                {
                    this.Parent.OnSubItemLostFocus(this);
                }
            }
        }

        protected virtual void ResetHover()
        {
            Control containerControl = this.ContainerControl as Control;
            if (IsHandleValid(containerControl))
            {
                NativeFunctions.TRACKMOUSEEVENT structure = new NativeFunctions.TRACKMOUSEEVENT {
                    dwFlags = 0x40000000,
                    hwndTrack = containerControl.Handle
                };
                structure.cbSize = Marshal.SizeOf(structure);
                NativeFunctions.TrackMouseEvent(ref structure);
                structure.dwFlags |= 1;
                NativeFunctions.TrackMouseEvent(ref structure);
                containerControl = null;
            }
        }

        protected internal virtual void Serialize(ItemSerializationContext context)
        {
            XmlElement itemXmlElement = context.ItemXmlElement;
            System.Type type = base.GetType();
            AssemblyName name = type.Assembly.GetName();
            if (name.Name != "FastReport.DevComponents.DotNetBar")
            {
                itemXmlElement.SetAttribute("assembly", name.Name + ", PublicKeyToken=" + Encoding.ASCII.GetString(name.GetPublicKey()));
            }
            else
            {
                itemXmlElement.SetAttribute("assembly", name.Name);
            }
            itemXmlElement.SetAttribute("class", type.FullName);
            itemXmlElement.SetAttribute("name", this.m_Name);
            itemXmlElement.SetAttribute("globalname", this.m_GlobalName);
            itemXmlElement.SetAttribute("text", this.m_Text);
            itemXmlElement.SetAttribute("iscontainer", XmlConvert.ToString(this.m_IsContainer));
            itemXmlElement.SetAttribute("visible", XmlConvert.ToString(this.m_Visible));
            if ((this.m_ItemData != null) && (this.m_ItemData.ToString() != ""))
            {
                itemXmlElement.SetAttribute("itemdata", this.m_ItemData.ToString());
            }
            else
            {
                itemXmlElement.SetAttribute("itemdata", "");
            }
            itemXmlElement.SetAttribute("enabled", XmlConvert.ToString(this.m_Enabled));
            itemXmlElement.SetAttribute("begingroup", XmlConvert.ToString(this.m_BeginGroup));
            itemXmlElement.SetAttribute("style", XmlConvert.ToString((int) this.m_Style));
            itemXmlElement.SetAttribute("desc", this.m_Description);
            itemXmlElement.SetAttribute("tooltip", this.m_Tooltip);
            itemXmlElement.SetAttribute("category", this.m_Category);
            itemXmlElement.SetAttribute("cancustomize", XmlConvert.ToString(this.m_CanCustomize));
            itemXmlElement.SetAttribute("showsubitems", XmlConvert.ToString(this.m_ShowSubItems));
            itemXmlElement.SetAttribute("itemalignment", XmlConvert.ToString((int) this.m_ItemAlignment));
            itemXmlElement.SetAttribute("stretch", XmlConvert.ToString(this.m_Stretch));
            itemXmlElement.SetAttribute("global", XmlConvert.ToString(this.m_GlobalItem));
            itemXmlElement.SetAttribute("themes", XmlConvert.ToString(this.m_ThemeAware));
            if (this.m_AccessibleDefaultActionDescription != "")
            {
                itemXmlElement.SetAttribute("adefdesc", this.m_AccessibleDefaultActionDescription);
            }
            if (this.m_AccessibleDescription != "")
            {
                itemXmlElement.SetAttribute("adesc", this.m_AccessibleDescription);
            }
            if (this.m_AccessibleName != "")
            {
                itemXmlElement.SetAttribute("aname", this.m_AccessibleName);
            }
            if (this.m_AccessibleRole != System.Windows.Forms.AccessibleRole.Default)
            {
                itemXmlElement.SetAttribute("arole", XmlConvert.ToString((int) this.m_AccessibleRole));
            }
            if (!this.m_AutoCollapseOnClick)
            {
                itemXmlElement.SetAttribute("autocollapse", XmlConvert.ToString(this.m_AutoCollapseOnClick));
            }
            if (this.m_ClickAutoRepeat)
            {
                itemXmlElement.SetAttribute("autorepeat", XmlConvert.ToString(this.m_ClickAutoRepeat));
            }
            if (this.m_ClickRepeatInterval != 600)
            {
                itemXmlElement.SetAttribute("clickrepinterv", XmlConvert.ToString(this.m_ClickRepeatInterval));
            }
            if (this.m_Cursor != null)
            {
                if (this.m_Cursor == Cursors.Hand)
                {
                    itemXmlElement.SetAttribute("cur", "4");
                }
                else if (this.m_Cursor == Cursors.AppStarting)
                {
                    itemXmlElement.SetAttribute("cur", "1");
                }
                else if (this.m_Cursor == Cursors.Arrow)
                {
                    itemXmlElement.SetAttribute("cur", "2");
                }
                else if (this.m_Cursor == Cursors.Cross)
                {
                    itemXmlElement.SetAttribute("cur", "3");
                }
                else if (this.m_Cursor == Cursors.Help)
                {
                    itemXmlElement.SetAttribute("cur", "5");
                }
                else if (this.m_Cursor == Cursors.HSplit)
                {
                    itemXmlElement.SetAttribute("cur", "6");
                }
                else if (this.m_Cursor == Cursors.IBeam)
                {
                    itemXmlElement.SetAttribute("cur", "7");
                }
                else if (this.m_Cursor == Cursors.No)
                {
                    itemXmlElement.SetAttribute("cur", "8");
                }
                else if (this.m_Cursor == Cursors.NoMove2D)
                {
                    itemXmlElement.SetAttribute("cur", "9");
                }
                else if (this.m_Cursor == Cursors.NoMoveHoriz)
                {
                    itemXmlElement.SetAttribute("cur", "10");
                }
                else if (this.m_Cursor == Cursors.NoMoveVert)
                {
                    itemXmlElement.SetAttribute("cur", "11");
                }
                else if (this.m_Cursor == Cursors.PanEast)
                {
                    itemXmlElement.SetAttribute("cur", "12");
                }
                else if (this.m_Cursor == Cursors.PanNE)
                {
                    itemXmlElement.SetAttribute("cur", "13");
                }
                else if (this.m_Cursor == Cursors.PanNorth)
                {
                    itemXmlElement.SetAttribute("cur", "14");
                }
                else if (this.m_Cursor == Cursors.PanNW)
                {
                    itemXmlElement.SetAttribute("cur", "15");
                }
                else if (this.m_Cursor == Cursors.PanSE)
                {
                    itemXmlElement.SetAttribute("cur", "16");
                }
                else if (this.m_Cursor == Cursors.PanSouth)
                {
                    itemXmlElement.SetAttribute("cur", "17");
                }
                else if (this.m_Cursor == Cursors.PanSW)
                {
                    itemXmlElement.SetAttribute("cur", "18");
                }
                else if (this.m_Cursor == Cursors.PanWest)
                {
                    itemXmlElement.SetAttribute("cur", "19");
                }
                else if (this.m_Cursor == Cursors.SizeAll)
                {
                    itemXmlElement.SetAttribute("cur", "20");
                }
                else if (this.m_Cursor == Cursors.SizeNESW)
                {
                    itemXmlElement.SetAttribute("cur", "21");
                }
                else if (this.m_Cursor == Cursors.SizeNS)
                {
                    itemXmlElement.SetAttribute("cur", "22");
                }
                else if (this.m_Cursor == Cursors.SizeNWSE)
                {
                    itemXmlElement.SetAttribute("cur", "23");
                }
                else if (this.m_Cursor == Cursors.SizeWE)
                {
                    itemXmlElement.SetAttribute("cur", "24");
                }
                else if (this.m_Cursor == Cursors.UpArrow)
                {
                    itemXmlElement.SetAttribute("cur", "25");
                }
                else if (this.m_Cursor == Cursors.VSplit)
                {
                    itemXmlElement.SetAttribute("cur", "26");
                }
                else if (this.m_Cursor == Cursors.WaitCursor)
                {
                    itemXmlElement.SetAttribute("cur", "27");
                }
            }
            if ((this.SubItems.Count > 0) && this.ShouldSerializeSubItems())
            {
                XmlElement newChild = itemXmlElement.OwnerDocument.CreateElement("subitems");
                itemXmlElement.AppendChild(newChild);
                foreach (BaseItem item in this.SubItems)
                {
                    if (item.ShouldSerialize)
                    {
                        XmlElement element3 = itemXmlElement.OwnerDocument.CreateElement("item");
                        type = item.GetType();
                        newChild.AppendChild(element3);
                        context.ItemXmlElement = element3;
                        item.Serialize(context);
                        context.ItemXmlElement = itemXmlElement;
                    }
                }
            }
            if ((this.m_Shortcuts != null) && (this.m_Shortcuts.Count > 0))
            {
                itemXmlElement.SetAttribute("shortcuts", this.m_Shortcuts.ToString(","));
            }
            if (context.HasSerializeItemHandlers)
            {
                XmlElement customXmlElement = itemXmlElement.OwnerDocument.CreateElement("customData");
                SerializeItemEventArgs e = new SerializeItemEventArgs(this, itemXmlElement, customXmlElement);
                context.Serializer.InvokeSerializeItem(e);
                if ((customXmlElement.Attributes.Count > 0) || (customXmlElement.ChildNodes.Count > 0))
                {
                    itemXmlElement.AppendChild(customXmlElement);
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDesignMode(bool b)
        {
            if (this.m_DesignMode != b)
            {
                this.m_DesignMode = b;
                if (this.m_SubItems != null)
                {
                    foreach (BaseItem item in this.m_SubItems)
                    {
                        item.SetDesignMode(this.m_DesignMode);
                    }
                }
                if (this.m_HotSubItem != null)
                {
                    this.m_HotSubItem.InternalMouseLeave();
                    this.HotSubItem = null;
                }
                this.OnDesignModeChanged();
            }
        }

        internal void SetDisplayRectangle(Rectangle r)
        {
            this.m_Rect = r;
        }

        protected internal void SetIsContainer(bool b)
        {
            this.m_IsContainer = b;
        }

        internal void SetIsOnCustomizeDialog(bool b)
        {
            if (this.m_IsOnCustomizeDialog != b)
            {
                this.m_IsOnCustomizeDialog = b;
                this.OnIsOnCustomizeDialogChanged();
            }
        }

        internal void SetIsOnCustomizeMenu(bool b)
        {
            if (this.m_IsOnCustomizeMenu != b)
            {
                this.m_IsOnCustomizeMenu = b;
                this.OnIsOnCustomizeMenuChanged();
            }
        }

        internal void SetOrientation(eOrientation o)
        {
            if (this.m_Orientation != o)
            {
                this.m_Orientation = o;
                if (this.m_SubItems != null)
                {
                    foreach (BaseItem item in this.m_SubItems)
                    {
                        item.Orientation = this.m_Orientation;
                    }
                }
                this.m_NeedRecalcSize = true;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetOwner(object owner)
        {
            if (this.m_Owner != owner)
            {
                this.m_Owner = owner;
                this.OnOwnerChanged();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public virtual void SetParent(BaseItem o)
        {
            this.m_Parent = o;
            this.m_NeedRecalcSize = true;
            this.OnParentChanged();
        }

        internal void SetSystemItem(bool b)
        {
            this.m_SystemItem = b;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetViewRectangle(Rectangle r)
        {
            this.m_ViewRectangle = r;
        }

        internal void SetVisibleDirect(bool b)
        {
            this.m_Visible = b;
            if (!this.m_Visible && !this.m_IsOnCustomizeMenu)
            {
                this.m_Displayed = false;
            }
        }

        protected virtual bool ShouldCollapseParentItem() => 
            true;

        protected virtual bool ShouldSerializeSubItems() => 
            true;

        public virtual void ShowToolTip()
        {
            if (!this.m_DesignMode && (this.m_Visible && (this.m_Displayed && !this.m_Expanded)))
            {
                IOwner owner = this.GetOwner() as IOwner;
                if (((owner == null) || owner.ShowToolTips) && this.ShowToolTips)
                {
                    Control containerControl = this.ContainerControl as Control;
                    if ((!(containerControl is Bar) || ((Bar) containerControl).ShowToolTips) && (!(containerControl is MenuPanel) || ((MenuPanel) containerControl).ShowToolTips))
                    {
                        this.OnTooltip(true);
                        if (this.m_Tooltip != "")
                        {
                            this.m_ToolTipWnd ??= new FastReport.DevComponents.DotNetBar.ToolTip();
                            this.m_ToolTipWnd.Style = this.EffectiveStyle;
                            this.m_ToolTipWnd.Text = this.m_Tooltip;
                            if ((owner != null) && (owner.ShowShortcutKeysInToolTips && ((this.m_Shortcuts != null) && (this.m_Shortcuts.Count > 0))))
                            {
                                this.m_ToolTipWnd.Text = this.m_ToolTipWnd.Text + " (" + this.GetTooltipShortcutString() + ")";
                            }
                            IOwnerItemEvents iOwnerItemEvents = this.GetIOwnerItemEvents();
                            if (iOwnerItemEvents != null)
                            {
                                iOwnerItemEvents.InvokeToolTipShowing(this, new EventArgs());
                            }
                            this.m_ToolTipWnd.ReferenceRectangle = this.ScreenRectangle;
                            this.OnToolTipVisibleChanged(new EventArgs());
                            this.m_ToolTipWnd.ShowToolTip();
                        }
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void SubItemSizeChanged(BaseItem objChildItem)
        {
        }

        int IComparable.CompareTo(object obj)
        {
            if (obj == null)
            {
                return 1;
            }
            BaseItem item = obj as BaseItem;
            if (item == null)
            {
                throw new ArgumentException("Object is not a BaseItem");
            }
            return string.Compare(this.Text, item.Text);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void TextMarkupBodyArrange(Rectangle r, MarkupDrawContext d)
        {
            this.TextMarkupBody.Arrange(r, d);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void TextMarkupBodyMeasure(System.Drawing.Size size, MarkupDrawContext d)
        {
            this.TextMarkupBody.InvalidateElementsSize();
            this.TextMarkupBody.Measure(size, d);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void TextMarkupBodyRender(MarkupDrawContext d)
        {
            this.TextMarkupBody.Render(d);
        }

        protected virtual void TextMarkupLinkClick(object sender, EventArgs e)
        {
        }

        public override string ToString() => 
            this.m_Text;

        protected virtual void Update()
        {
            Control containerControl = this.ContainerControl as Control;
            if (containerControl != null)
            {
                this.Update(containerControl);
            }
        }

        protected virtual void Update(Control containerControl)
        {
            if (containerControl.InvokeRequired)
            {
                containerControl.BeginInvoke(() => containerControl.Update());
            }
            else
            {
                containerControl.Update();
            }
        }

        public void UpdateBindings()
        {
            if (this._DataBindings != null)
            {
                System.Windows.Forms.BindingContext bindingContext = this.BindingContext;
                for (int i = 0; i < this._DataBindings.Count; i++)
                {
                    System.Windows.Forms.BindingContext.UpdateBinding(bindingContext, this._DataBindings[i]);
                }
            }
            if (this.m_SubItems != null)
            {
                foreach (BaseItem item in this.m_SubItems)
                {
                    item.UpdateBindings();
                }
            }
        }

        internal bool IsRendered
        {
            get => 
                this._IsRendered;
            set => 
                this._IsRendered = value;
        }

        internal bool DesignTimeVisible
        {
            get => 
                this._DesignTimeVisible;
            set => 
                this._DesignTimeVisible = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual object ContainerControl
        {
            get => 
                this.GetContainerControl(true);
            set
            {
                object containerControl = this.ContainerControl;
                this.m_ContainerControl = value;
                this.OnContainerChanged(containerControl);
            }
        }

        [Browsable(false)]
        public virtual BaseItem Parent
        {
            get
            {
                if (this.ContainerControl is Bar)
                {
                    Bar containerControl = this.ContainerControl as Bar;
                    if (ReferenceEquals(containerControl.ParentItem, this))
                    {
                        return null;
                    }
                    if (ReferenceEquals(this.m_Parent, containerControl.ItemsContainer))
                    {
                        return containerControl.ParentItem;
                    }
                }
                return this.m_Parent;
            }
        }

        [Description("Indicates whether is item enabled."), DevCoBrowsable(true), DefaultValue(true), Category("Behavior"), Browsable(true)]
        public virtual bool Enabled
        {
            get => 
                this.m_Enabled;
            set
            {
                if (this.m_Enabled != value)
                {
                    this.m_Enabled = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "Enabled");
                    }
                    if (!this.m_Enabled && this.m_Expanded)
                    {
                        this.Expanded = false;
                    }
                    this.Refresh();
                    this.OnEnabledChanged();
                    this.OnAppearanceChanged();
                }
            }
        }

        [Description("Indicates whether this item is beginning of the group."), Category("Appearance"), Browsable(true), DefaultValue(false), DevCoBrowsable(true)]
        public virtual bool BeginGroup
        {
            get => 
                this.m_BeginGroup;
            set
            {
                if (this.m_BeginGroup != value)
                {
                    this.NeedRecalcSize = true;
                    this.m_BeginGroup = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "BeginGroup");
                    }
                    this.Refresh();
                    this.OnAppearanceChanged();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public virtual int LeftInternal
        {
            get => 
                this.m_Rect.Left;
            set
            {
                if (this.m_Rect.X != value)
                {
                    int x = this.m_Rect.X;
                    this.m_Rect.X = value;
                    this.OnLeftLocationChanged(x);
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public virtual int TopInternal
        {
            get => 
                this.m_Rect.Top;
            set
            {
                if (this.m_Rect.Y != value)
                {
                    int y = this.m_Rect.Y;
                    this.m_Rect.Y = value;
                    this.OnTopLocationChanged(y);
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public virtual int WidthInternal
        {
            get => 
                this.m_Rect.Width;
            set
            {
                if (this.m_Rect.Width != value)
                {
                    this.m_Rect.Width = value;
                    this.OnExternalSizeChange();
                }
            }
        }

        protected internal virtual bool IsRightToLeft
        {
            get => 
                this.m_IsRightToLeft;
            set
            {
                if (this.m_IsRightToLeft != value)
                {
                    this.m_IsRightToLeft = value;
                    foreach (BaseItem item in this.SubItems)
                    {
                        item.IsRightToLeft = value;
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual int HeightInternal
        {
            get => 
                this.m_Rect.Height;
            set
            {
                if (this.m_Rect.Height != value)
                {
                    this.m_Rect.Height = value;
                    this.OnExternalSizeChange();
                }
            }
        }

        [DevCoBrowsable(true), DefaultValue(true), Description("Determines whether the item is visible or hidden."), Browsable(true), Category("Behavior")]
        public virtual bool Visible
        {
            get => 
                this.m_Visible;
            set
            {
                if (this.m_Visible != value)
                {
                    this.m_Visible = value;
                    this.NeedRecalcSize = true;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "Visible");
                    }
                    if (!this.m_Visible && (this.m_Displayed && (this.m_Parent != null)))
                    {
                        this.m_Parent.SubItemSizeChanged(this);
                    }
                    if (!this.m_IsOnCustomizeMenu)
                    {
                        this.Displayed = false;
                    }
                    this.OnVisibleChanged(value);
                }
            }
        }

        [DefaultValue(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool Expanded
        {
            get => 
                this.m_Expanded;
            set
            {
                if (this.m_Expanded != value)
                {
                    this.m_Expanded = value;
                    this.OnExpandChange();
                    if (this.m_Parent != null)
                    {
                        this.m_Parent.OnSubItemExpandChange(this);
                    }
                }
            }
        }

        [DefaultValue(true), Description("Indicates whether the item will auto-collapse (fold) when clicked."), Browsable(true), DevCoBrowsable(true), Category("Behavior")]
        public virtual bool AutoCollapseOnClick
        {
            get => 
                this.m_AutoCollapseOnClick;
            set => 
                this.m_AutoCollapseOnClick = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(false), Browsable(false)]
        public virtual bool AutoExpand
        {
            get => 
                this.m_AutoExpand;
            set
            {
                if (this.m_AutoExpand != value)
                {
                    this.m_AutoExpand = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "AutoExpand");
                    }
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual Rectangle DisplayRectangle =>
            this.m_Rect;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual System.Drawing.Size Size
        {
            get => 
                this.m_Rect.Size;
            set
            {
                if (this.m_Rect.Size != value)
                {
                    this.m_Rect.Size = value;
                    this.OnExternalSizeChange();
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual Rectangle Bounds
        {
            get => 
                this.m_Rect;
            set
            {
                if (this.m_Rect != value)
                {
                    bool flag = this.m_Rect.Size != value.Size;
                    this.m_Rect = value;
                    if (flag)
                    {
                        this.OnExternalSizeChange();
                    }
                }
            }
        }

        [Browsable(false)]
        public virtual bool IsContainer =>
            this.m_IsContainer;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool Displayed
        {
            get => 
                this.m_Displayed;
            set
            {
                if ((this.m_Displayed != value) && !this.LockDisplayedChange)
                {
                    this.m_Displayed = value;
                    this.OnDisplayedChanged();
                }
            }
        }

        internal Point MouseDownPt =>
            this.m_MouseDownPt;

        [Browsable(false)]
        public bool IsOnContextMenu =>
            this.GetOwner() is ContextMenuBar;

        internal bool CanRaiseClick =>
            !this.DesignMode && ((this.m_Visible || (this.SystemItem || this.IsOnCustomizeMenu)) && (!this._IgnoreClick && (this.GetEnabled() && (!(this.ContainerControl is BaseItemControl) || !((BaseItemControl) this.ContainerControl).IsValidationCancelled))));

        internal bool CollapseAllBeforeRaisingClick
        {
            get => 
                this._CollapseAllBeforeRaisingClick;
            set => 
                this._CollapseAllBeforeRaisingClick = value;
        }

        private BaseItem RootParentItem
        {
            get
            {
                BaseItem parent = this.m_Parent;
                while ((parent != null) && (parent.Parent != null))
                {
                    parent = parent.Parent;
                }
                return parent;
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual bool Focused =>
            this.m_Focused;

        [Browsable(false), DevCoBrowsable(false)]
        public bool IsRecalculatingSize =>
            this.m_RecalculatingSize;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool SuspendLayout
        {
            get => 
                this.m_SuspendLayout;
            set => 
                this.m_SuspendLayout = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsDisposed =>
            this.m_IsDisposed;

        [DevCoBrowsable(false), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public virtual SubItemsCollection SubItems
        {
            get
            {
                this.m_SubItems ??= new SubItemsCollection(this);
                return this.m_SubItems;
            }
        }

        [Browsable(false)]
        public int VisibleSubItems
        {
            get
            {
                int num = 0;
                foreach (BaseItem item in this.SubItems)
                {
                    if (item.Visible)
                    {
                        num++;
                    }
                }
                return num;
            }
        }

        [Description("Specifies unique ID of the item."), Browsable(false), Category("Design")]
        public long Id =>
            (long) this.m_Id;

        [TypeConverter(typeof(StringConverter)), Category("Data"), Localizable(true), DefaultValue((string) null), Browsable(true), DevCoBrowsable(true)]
        public virtual object Tag
        {
            get => 
                this.m_ItemData;
            set => 
                this.m_ItemData = value;
        }

        [DefaultValue(0), Category("Appearance"), Description("Determines the display of the item when shown."), Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual eDotNetBarStyle Style
        {
            get => 
                this.m_Style;
            set
            {
                this.m_Style = value;
                if (this.m_SubItems != null)
                {
                    foreach (BaseItem item in this.m_SubItems)
                    {
                        item.Style = this.m_Style;
                    }
                }
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public virtual eDotNetBarStyle EffectiveStyle =>
            (this.Style != eDotNetBarStyle.StyleManagerControlled) ? this.Style : StyleManager.GetEffectiveStyle();

        [Description("Determines whether sub-items are displayed."), DefaultValue(true), Category("Behavior"), Browsable(true), DevCoBrowsable(true)]
        public virtual bool ShowSubItems
        {
            get => 
                this.m_ShowSubItems;
            set
            {
                if (this.m_ShowSubItems != value)
                {
                    this.NeedRecalcSize = true;
                    this.m_ShowSubItems = value;
                    if (this.Displayed)
                    {
                        this.Refresh();
                    }
                }
            }
        }

        [Description("Determines alignment of the item inside the container."), Category("Appearance"), Browsable(true), DevCoBrowsable(true), DefaultValue(0)]
        public virtual eItemAlignment ItemAlignment
        {
            get => 
                this.m_ItemAlignment;
            set
            {
                if (this.m_ItemAlignment != value)
                {
                    this.m_ItemAlignment = value;
                    this.NeedRecalcSize = true;
                    if (this.Displayed && (this.Parent != null))
                    {
                        this.Parent.SubItemSizeChanged(this);
                    }
                    if (this.DesignMode)
                    {
                        this.OnAppearanceChanged();
                        this.Refresh();
                    }
                }
            }
        }

        [Browsable(true), DefaultValue(""), Category("Design"), Localizable(true), DevCoBrowsable(true), Description("Indicates description of the item that is displayed during design.")]
        public virtual string Description
        {
            get => 
                this.m_Description;
            set
            {
                if (this.m_Description != value)
                {
                    this.m_Description = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "Description");
                    }
                }
            }
        }

        [Category("Appearance"), Description("Indicates whether item will stretch to consume empty space. Items on stretchable, no-wrap Bars only."), DefaultValue(false), Browsable(true), DevCoBrowsable(true)]
        public virtual bool Stretch
        {
            get => 
                this.m_Stretch;
            set
            {
                if (this.m_Stretch != value)
                {
                    this.m_Stretch = value;
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "Stretch");
                    }
                    this.NeedRecalcSize = true;
                    if (this.Displayed && ((this.m_Parent != null) && !this.m_SuspendLayout))
                    {
                        this.m_Parent.SubItemSizeChanged(this);
                    }
                    this.OnAppearanceChanged();
                }
            }
        }

        [DevCoBrowsable(true), Localizable(true), DefaultValue(""), Category("Appearance"), Browsable(true), Description("Indicates the text that is displayed when mouse hovers over the item.")]
        public virtual string Tooltip
        {
            get => 
                this.m_Tooltip;
            set
            {
                if (this.m_Tooltip != value)
                {
                    value ??= "";
                    this.m_Tooltip = value;
                    if (this.ToolTipVisible)
                    {
                        if (string.IsNullOrEmpty(this.m_Tooltip))
                        {
                            this.HideToolTip();
                        }
                        else
                        {
                            FastReport.DevComponents.DotNetBar.ToolTip toolTipWnd = this.m_ToolTipWnd;
                            toolTipWnd.Text = this.m_Tooltip;
                            toolTipWnd.ShowToolTip();
                            toolTipWnd.Invalidate();
                        }
                    }
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "Tooltip");
                    }
                    this.OnTooltipChanged();
                }
            }
        }

        [DevCoBrowsable(true), DefaultValue(""), Category("Design"), Localizable(true), Description("Indicates item category used to group similar items at design-time."), Browsable(true)]
        public virtual string Category
        {
            get => 
                this.m_Category;
            set => 
                this.m_Category = value;
        }

        [Description("Indicates the name used to identify item."), Browsable(true), DevCoBrowsable(true), Category("Design")]
        public virtual string Name
        {
            get
            {
                if (this.Site != null)
                {
                    this.m_Name = this.Site.Name;
                }
                return this.m_Name;
            }
            set
            {
                if (this.Site != null)
                {
                    this.Site.Name = value;
                }
                if (value == null)
                {
                    this.m_Name = "";
                }
                else
                {
                    this.m_Name = value;
                }
            }
        }

        [Description("Indicates global name of the item that is used to synchronize the Global properties for the item across all instances with same global name."), Browsable(true), DefaultValue(""), Category("Design")]
        public virtual string GlobalName
        {
            get => 
                this.m_GlobalName;
            set => 
                this.m_GlobalName = value;
        }

        protected virtual bool ShouldSyncProperties =>
            this.GlobalItem && (((this.GlobalName.Length > 0) || (this.Name.Length > 0)) && !this.m_IsOnCustomizeDialog);

        [Browsable(false)]
        public eSupportedOrientation SupportedOrientation =>
            this.m_SupportedOrientation;

        [Category("Behavior"), DefaultValue(true), Browsable(true), Description("Indicates whether certain global properties are propagated to all items with the same name when changed."), DevCoBrowsable(true)]
        public virtual bool GlobalItem
        {
            get => 
                this.m_GlobalItem;
            set => 
                this.m_GlobalItem = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual eOrientation Orientation
        {
            get => 
                this.m_Orientation;
            set
            {
                if (this.m_Orientation != value)
                {
                    this.SetOrientation(value);
                    this.NeedRecalcSize = true;
                }
            }
        }

        internal BaseItem HotSubItem
        {
            get => 
                this.m_HotSubItem;
            set
            {
                BaseItem hotSubItem = this.m_HotSubItem;
                this.m_HotSubItem = value;
                if (!ReferenceEquals(hotSubItem, value))
                {
                    this.OnHotSubItemChanged(value, hotSubItem);
                }
            }
        }

        protected virtual bool ShowToolTips =>
            true;

        internal virtual Rectangle ScreenRectangle
        {
            get
            {
                Control containerControl = this.ContainerControl as Control;
                return ((containerControl != null) ? new Rectangle(containerControl.PointToScreen(this.DisplayRectangle.Location), this.DisplayRectangle.Size) : Rectangle.Empty);
            }
        }

        protected internal bool ToolTipVisible =>
            !ReferenceEquals(this.m_ToolTipWnd, null);

        internal string OriginalBarName
        {
            get => 
                this.m_OriginalBarName;
            set => 
                this.m_OriginalBarName = value;
        }

        internal int OriginalPosition
        {
            get => 
                this.m_OriginalPosition;
            set => 
                this.m_OriginalPosition = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UserCustomized
        {
            get => 
                this.m_UserCustomized;
            set => 
                this.m_UserCustomized = value;
        }

        [Browsable(false)]
        public FastReport.DevComponents.DotNetBar.ToolTip ToolTipControl =>
            this.m_ToolTipWnd;

        [Description("Indicates the Key Tips access key or keys for the item when on Ribbon Control or Ribbon Bar."), Category("Appearance"), DefaultValue(""), Browsable(true)]
        public virtual string KeyTips
        {
            get => 
                this.m_KeyTips;
            set
            {
                value ??= "";
                this.m_KeyTips = value.ToUpper();
            }
        }

        [DevCoBrowsable(true), Browsable(true), Category("Appearance"), Description("The text contained in the item."), Localizable(true), DefaultValue(""), Bindable(true)]
        public virtual string Text
        {
            get => 
                this.m_Text;
            set
            {
                if (this.m_Text != value)
                {
                    this.m_Text = (value != null) ? value : "";
                    this.m_AccessKey = NativeFunctions.GetAccessKey(this.m_Text);
                    if (this.ShouldSyncProperties)
                    {
                        BarFunctions.SyncProperty(this, "Text");
                    }
                    this.NeedRecalcSize = true;
                    if (this.Displayed && ((this.m_Parent != null) && !this.m_SuspendLayout))
                    {
                        this.RecalcSize();
                        this.m_Parent.SubItemSizeChanged(this);
                    }
                    this.OnTextChanged();
                    this.OnAppearanceChanged();
                }
            }
        }

        [Category("Behavior"), DefaultValue(true), Browsable(true), Description("Indicates whether item can be customized by user."), DevCoBrowsable(true)]
        public virtual bool CanCustomize
        {
            get => 
                this.m_CanCustomize;
            set => 
                this.m_CanCustomize = value;
        }

        protected internal bool IsOnCustomizeMenu =>
            this.m_IsOnCustomizeMenu;

        protected internal bool IsOnCustomizeDialog =>
            this.m_IsOnCustomizeDialog;

        [Browsable(false)]
        public bool IsOnMenu =>
            (this.ContainerControl is MenuPanel) || (this.ContainerControl is ItemsListBox);

        [Browsable(false)]
        public virtual bool IsOnMenuBar
        {
            get
            {
                Control containerControl = this.ContainerControl as Control;
                return ((containerControl != null) && ((containerControl is Bar) && ((Bar) containerControl).MenuBar));
            }
        }

        [Browsable(false)]
        public bool IsOnBar
        {
            get
            {
                Control containerControl = this.ContainerControl as Control;
                return ((containerControl != null) && (containerControl is Bar));
            }
        }

        [DevCoBrowsable(false), Browsable(false)]
        public virtual bool DesignMode =>
            this.m_DesignMode;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool NeedRecalcSize
        {
            get => 
                this.m_NeedRecalcSize;
            set
            {
                this.m_NeedRecalcSize = value;
                if (value && ((this.Parent != null) && (this.ContainerControl == this.Parent.ContainerControl)))
                {
                    this.Parent.NeedRecalcSize = true;
                }
            }
        }

        [Browsable(false)]
        public bool SystemItem =>
            this.m_SystemItem;

        [DefaultValue(true), Description("Indicates whether access key processing set using ampersand key in Text is enabled. When enabled, and access key is pressed, item will raise Click event."), Category("Behavior")]
        public bool AccessKeyEnabled
        {
            get => 
                this._AccessKeyEnabled;
            set => 
                this._AccessKeyEnabled = value;
        }

        protected internal char AccessKey =>
            this.m_AccessKey;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true), Browsable(true), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ShortcutsConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Category("Design"), Description("Indicates list of shortcut keys for this item."), Editor("FastReport.DevComponents.DotNetBar.Design.ShortcutsDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public virtual ShortcutsCollection Shortcuts
        {
            get
            {
                this.m_Shortcuts ??= new ShortcutsCollection(this);
                return this.m_Shortcuts;
            }
            set
            {
                IOwner owner = this.GetOwner() as IOwner;
                if ((this.m_Shortcuts != null) && (owner != null))
                {
                    owner.RemoveShortcutsFromItem(this);
                }
                this.m_Shortcuts = value;
                this.m_Shortcuts.Parent = this;
                if ((this.m_Shortcuts != null) && (owner != null))
                {
                    owner.AddShortcutsFromItem(this);
                }
            }
        }

        protected internal string ShortcutString =>
            this.m_ShortcutString;

        [Category("Behavior"), DefaultValue(false), Browsable(true), Description("Gets or sets whether Click event will be auto repeated when mouse button is kept pressed over the item."), DevCoBrowsable(true)]
        public virtual bool ClickAutoRepeat
        {
            get => 
                this.m_ClickAutoRepeat;
            set => 
                this.m_ClickAutoRepeat = value;
        }

        [DevCoBrowsable(true), Description("Gets or sets the auto-repeat interval for the click event when mouse button is kept pressed over the item."), DefaultValue(600), Category("Behavior"), Browsable(true)]
        public virtual int ClickRepeatInterval
        {
            get => 
                this.m_ClickRepeatInterval;
            set => 
                this.m_ClickRepeatInterval = value;
        }

        internal eDesignInsertPosition DesignInsertMarker
        {
            get => 
                this.m_DesignInsertMarker;
            set
            {
                if (this.m_DesignInsertMarker != value)
                {
                    this.m_DesignInsertMarker = value;
                    this.Refresh();
                }
            }
        }

        protected internal virtual eDesignMarkerOrientation DesignMarkerOrientation
        {
            get => 
                this._DesignMarkerOrientation;
            set => 
                this._DesignMarkerOrientation = value;
        }

        internal bool IsDesignMarkHorizontal =>
            (this._DesignMarkerOrientation == eDesignMarkerOrientation.NotSet) ? (!(this.Parent is ItemContainer) ? ((this.m_Orientation == eOrientation.Horizontal) && (!this.IsOnMenu && (!(this.Parent is SideBarPanelItem) && !(this.Parent is ExplorerBarGroupItem)))) : (((ItemContainer) this.Parent).LayoutOrientation == eOrientation.Horizontal)) : (this._DesignMarkerOrientation == eDesignMarkerOrientation.Horizontal);

        [Description("Specifies the mouse cursor displayed when mouse is over the item."), DevCoBrowsable(true), DefaultValue((string) null), Browsable(true), Category("Appearance")]
        public virtual System.Windows.Forms.Cursor Cursor
        {
            get => 
                this.m_Cursor;
            set
            {
                if (this.m_Cursor != value)
                {
                    this.m_Cursor = value;
                    if ((this.m_Cursor != null) && (this.m_Visible && this.m_Displayed))
                    {
                        Control containerControl = this.ContainerControl as Control;
                        if (containerControl != null)
                        {
                            Point pt = containerControl.PointToClient(Control.MousePosition);
                            if (this.m_Rect.Contains(pt))
                            {
                                containerControl.Cursor = this.m_Cursor;
                            }
                        }
                    }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override ISite Site
        {
            get => 
                base.Site;
            set
            {
                base.Site = value;
                this.OnSiteChanged();
            }
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerialize
        {
            get => 
                this.m_ShouldSerialize;
            set => 
                this.m_ShouldSerialize = value;
        }

        internal bool IsThemed =>
            this.m_ThemeAware && (BarFunctions.ThemedOS && Themes.ThemesActive);

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public virtual bool IsWindowed =>
            false;

        [Category("Appearance"), Browsable(true), DevCoBrowsable(true), Description("Specifies whether item is drawn using Themes when running on OS that supports themes like Windows XP."), DefaultValue(false)]
        public virtual bool ThemeAware
        {
            get => 
                this.m_ThemeAware;
            set
            {
                this.m_ThemeAware = value;
                if (this.m_SubItems != null)
                {
                    foreach (BaseItem item in this.m_SubItems)
                    {
                        item.ThemeAware = value;
                    }
                }
            }
        }

        [DevCoBrowsable(false), Browsable(false)]
        public virtual System.Windows.Forms.AccessibleObject AccessibleObject =>
            this.CreateAccessibilityInstance();

        [DefaultValue(""), Browsable(true), DevCoBrowsable(true), Category("Accessibility"), Description("Gets or sets the default action description of the control for use by accessibility client applications.")]
        public virtual string AccessibleDefaultActionDescription
        {
            get => 
                this.m_AccessibleDefaultActionDescription;
            set => 
                this.m_AccessibleDefaultActionDescription = value;
        }

        [Description("Gets or sets the description of the control used by accessibility client applications."), Browsable(true), Category("Accessibility"), DefaultValue(""), DevCoBrowsable(true)]
        public virtual string AccessibleDescription
        {
            get => 
                this.m_AccessibleDescription;
            set
            {
                if (this.m_AccessibleDescription != value)
                {
                    this.m_AccessibleDescription = value;
                    this.GenerateAccessibilityEvent(AccessibleEvents.DescriptionChange);
                }
            }
        }

        [DefaultValue(""), Description("Gets or sets the name of the control used by accessibility client applications."), DevCoBrowsable(true), Browsable(true), Category("Accessibility")]
        public virtual string AccessibleName
        {
            get => 
                this.m_AccessibleName;
            set
            {
                if (this.m_AccessibleName != value)
                {
                    this.m_AccessibleName = value;
                    this.GenerateAccessibilityEvent(AccessibleEvents.NameChange);
                }
            }
        }

        [DefaultValue(-1), Description("Gets or sets the accessible role of the item."), DevCoBrowsable(true), Browsable(true), Category("Accessibility")]
        public virtual System.Windows.Forms.AccessibleRole AccessibleRole
        {
            get => 
                this.m_AccessibleRole;
            set => 
                this.m_AccessibleRole = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DevCoBrowsable(false)]
        public virtual bool IsAccessible
        {
            get => 
                this.m_IsAccessible;
            set => 
                this.m_IsAccessible = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eContainerState ContainerState
        {
            get => 
                this._ContainerState;
            internal set => 
                this._ContainerState = value;
        }

        internal Point DragStartPoint
        {
            get => 
                this._DragStartPoint;
            set
            {
                if (value != this._DragStartPoint)
                {
                    Point oldValue = this._DragStartPoint;
                    this._DragStartPoint = value;
                    this.OnDragStartPointChanged(oldValue, value);
                }
            }
        }

        internal bool AllowDrop
        {
            get => 
                this._AllowDrop;
            set => 
                this._AllowDrop = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.DevComponents.DotNetBar.Padding Margin
        {
            get => 
                this._Margin;
            set => 
                this._Margin = value;
        }

        [Description("Indicates the command assigned to the item."), DefaultValue((string) null), Category("Commands")]
        public virtual FastReport.DevComponents.DotNetBar.Command Command
        {
            get => 
                (FastReport.DevComponents.DotNetBar.Command) ((ICommandSource) this).Command;
            set
            {
                ((ICommandSource) this).Command = value;
                if (this.ShouldSyncProperties)
                {
                    BarFunctions.SyncProperty(this, "Command");
                }
            }
        }

        ICommand ICommandSource.Command
        {
            get => 
                this._Command;
            set
            {
                bool flag = false;
                if (!ReferenceEquals(this._Command, value))
                {
                    flag = true;
                }
                if (this._Command != null)
                {
                    CommandManager.UnRegisterCommandSource(this, this._Command);
                }
                this._Command = value;
                if (value != null)
                {
                    CommandManager.RegisterCommand(this, value);
                }
                if (flag)
                {
                    this.OnCommandChanged();
                }
            }
        }

        [TypeConverter(typeof(StringConverter)), DefaultValue((string) null), Localizable(true), Browsable(true), Category("Commands"), Description("Indicates user defined data value that can be passed to the command when it is executed.")]
        public virtual object CommandParameter
        {
            get => 
                this._CommandParameter;
            set
            {
                this._CommandParameter = value;
                if (this.ShouldSyncProperties)
                {
                    BarFunctions.SyncProperty(this, "CommandParameter");
                }
            }
        }

        internal BodyElement TextMarkupBody =>
            this.m_TextMarkup;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Rectangle TextMarkupBodyBounds
        {
            get => 
                (this.TextMarkupBody != null) ? this.TextMarkupBody.Bounds : Rectangle.Empty;
            set => 
                this.TextMarkupBody.Bounds = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool IsUsingTextMarkup =>
            !ReferenceEquals(this.m_TextMarkup, null);

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public string PlainText =>
            (this.m_TextMarkup != null) ? this.m_TextMarkup.PlainText : this.Text;

        protected virtual bool IsMarkupSupported =>
            false;

        [EditorBrowsable(EditorBrowsableState.Advanced), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.BindingContext BindingContext
        {
            get
            {
                if (this._BindingContext != null)
                {
                    return this._BindingContext;
                }
                Control containerControl = this.ContainerControl as Control;
                switch (containerControl)
                {
                    case (null):
                    {
                        object owner = this.GetOwner();
                        if ((owner is DotNetBarManager) && (((DotNetBarManager) owner).ParentForm != null))
                        {
                            return ((DotNetBarManager) owner).ParentForm.BindingContext;
                        }
                        if (owner is Control)
                        {
                            return ((Control) owner).BindingContext;
                        }
                        break;
                    }
                    default:
                    {
                        if (!(containerControl is MenuPanel))
                        {
                            return containerControl.BindingContext;
                        }
                        object owner = this.GetOwner();
                        if ((owner is DotNetBarManager) && (((DotNetBarManager) owner).ParentForm != null))
                        {
                            return ((DotNetBarManager) owner).ParentForm.BindingContext;
                        }
                        if (owner is Control)
                        {
                            return ((Control) owner).BindingContext;
                        }
                        break;
                    }
                }
                return null;
            }
            set
            {
                this._BindingContext = value;
                this.UpdateBindings();
            }
        }

        [RefreshProperties(RefreshProperties.All), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Data"), ParenthesizePropertyName(true)]
        public ControlBindingsCollection DataBindings
        {
            get
            {
                this._DataBindings ??= new ControlBindingsCollection(this);
                return this._DataBindings;
            }
        }

        [Browsable(false)]
        public bool InvokeRequired
        {
            get
            {
                Control containerControl = this.ContainerControl as Control;
                return ((containerControl != null) && containerControl.InvokeRequired);
            }
        }

        public class ItemAccessibleObject : AccessibleObject
        {
            private BaseItem m_Owner;
            private bool m_Hot;

            public ItemAccessibleObject(BaseItem owner)
            {
                this.m_Owner = owner;
                this.m_Owner.MouseEnter += new EventHandler(this.OnMouseEnter);
                this.m_Owner.MouseLeave += new EventHandler(this.OnMouseLeave);
            }

            public override void DoDefaultAction()
            {
                if (this.m_Owner != null)
                {
                    Control containerControl = this.m_Owner.ContainerControl as Control;
                    if ((containerControl is MenuPanel) && !(containerControl is IAccessibilitySupport))
                    {
                        containerControl = ((MenuPanel) containerControl).ParentItem.ContainerControl as Control;
                    }
                    IAccessibilitySupport support = containerControl as IAccessibilitySupport;
                    if (support != null)
                    {
                        support.DoDefaultActionItem = this.m_Owner;
                        NativeFunctions.PostMessage(containerControl.Handle, 0x46b, IntPtr.Zero, IntPtr.Zero);
                    }
                    base.DoDefaultAction();
                }
            }

            public override AccessibleObject GetChild(int iIndex) => 
                ((this.m_Owner == null) || ((iIndex < 0) || (iIndex >= this.m_Owner.SubItems.Count))) ? null : this.m_Owner.SubItems[iIndex].AccessibleObject;

            public override int GetChildCount() => 
                (this.m_Owner != null) ? this.m_Owner.SubItems.Count : 0;

            private BaseItem GetFirstVisible(SubItemsCollection col, int startIndex)
            {
                int count = col.Count;
                if (count != 0)
                {
                    if (startIndex >= col.Count)
                    {
                        startIndex = col.Count - 1;
                    }
                    for (int i = startIndex; i < count; i++)
                    {
                        if (col[i].Visible)
                        {
                            return col[i];
                        }
                    }
                }
                return null;
            }

            private BaseItem GetFirstVisibleReverse(SubItemsCollection col, int startIndex)
            {
                if (col.Count != 0)
                {
                    if (startIndex >= col.Count)
                    {
                        startIndex = col.Count - 1;
                    }
                    for (int i = startIndex; i >= 0; i--)
                    {
                        if (col[i].Visible)
                        {
                            return col[i];
                        }
                    }
                }
                return null;
            }

            public override AccessibleObject GetSelected()
            {
                AccessibleObject accessibleObject;
                if (this.m_Owner == null)
                {
                    return base.GetSelected();
                }
                using (IEnumerator enumerator = this.m_Owner.SubItems.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            BaseItem current = (BaseItem) enumerator.Current;
                            if ((current.AccessibleObject.State & AccessibleStates.HotTracked) != AccessibleStates.HotTracked)
                            {
                                continue;
                            }
                            accessibleObject = current.AccessibleObject;
                        }
                        else
                        {
                            return base.GetSelected();
                        }
                        break;
                    }
                }
                return accessibleObject;
            }

            public override AccessibleObject HitTest(int x, int y)
            {
                AccessibleObject accessibleObject;
                if (this.m_Owner == null)
                {
                    return base.HitTest(x, y);
                }
                Point p = new Point(x, y);
                using (IEnumerator enumerator = this.m_Owner.SubItems.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            BaseItem current = (BaseItem) enumerator.Current;
                            Control containerControl = current.ContainerControl as Control;
                            if ((containerControl == null) || !current.DisplayRectangle.Contains(containerControl.PointToClient(p)))
                            {
                                continue;
                            }
                            accessibleObject = current.AccessibleObject;
                        }
                        else
                        {
                            return base.HitTest(x, y);
                        }
                        break;
                    }
                }
                return accessibleObject;
            }

            public override AccessibleObject Navigate(AccessibleNavigation navdir)
            {
                if (this.m_Owner == null)
                {
                    return base.Navigate(navdir);
                }
                BaseItem firstVisible = null;
                if ((navdir == AccessibleNavigation.Down) || (navdir == AccessibleNavigation.Right))
                {
                    if (this.m_Owner.Parent != null)
                    {
                        BaseItem parent = this.m_Owner.Parent;
                        firstVisible = this.GetFirstVisible(parent.SubItems, parent.SubItems.IndexOf(this.m_Owner) + 1);
                    }
                }
                else if (navdir == AccessibleNavigation.Next)
                {
                    if ((this.m_Owner != null) && (this.m_Owner.Parent != null))
                    {
                        int index = this.m_Owner.Parent.SubItems.IndexOf(this.m_Owner);
                        if (index < (this.m_Owner.Parent.SubItems.Count - 1))
                        {
                            firstVisible = this.m_Owner.Parent.SubItems[index + 1];
                        }
                    }
                }
                else if (navdir == AccessibleNavigation.Previous)
                {
                    if ((this.m_Owner != null) && (this.m_Owner.Parent != null))
                    {
                        int index = this.m_Owner.Parent.SubItems.IndexOf(this.m_Owner);
                        if (index > 0)
                        {
                            firstVisible = this.m_Owner.Parent.SubItems[index - 1];
                        }
                    }
                }
                else if (navdir == AccessibleNavigation.FirstChild)
                {
                    firstVisible = this.GetFirstVisible(this.m_Owner.SubItems, 0);
                }
                else if (navdir == AccessibleNavigation.LastChild)
                {
                    firstVisible = this.GetFirstVisibleReverse(this.m_Owner.SubItems, this.m_Owner.SubItems.Count - 1);
                }
                else if (navdir != AccessibleNavigation.Up)
                {
                    if (navdir == AccessibleNavigation.Left)
                    {
                        BaseItem parent = this.m_Owner.Parent;
                        firstVisible = this.GetFirstVisibleReverse(this.m_Owner.SubItems, parent.SubItems.IndexOf(this.m_Owner) - 1);
                    }
                }
                else
                {
                    if ((this.m_Owner != null) && (this.m_Owner.Parent.IsContainer && this.m_Owner.Parent.SystemItem))
                    {
                        Control containerControl = this.m_Owner.Parent.ContainerControl as Control;
                        if (containerControl != null)
                        {
                            return containerControl.AccessibilityObject;
                        }
                    }
                    if (this.m_Owner.Parent != null)
                    {
                        return this.m_Owner.Parent.AccessibleObject;
                    }
                }
                return ((firstVisible == null) ? base.Navigate(navdir) : firstVisible.AccessibleObject);
            }

            protected virtual void OnMouseEnter(object sender, EventArgs e)
            {
                this.m_Hot = true;
            }

            protected virtual void OnMouseLeave(object sender, EventArgs e)
            {
                this.m_Hot = false;
            }

            internal BaseItem Owner =>
                this.m_Owner;

            public override string Name
            {
                get => 
                    (this.m_Owner != null) ? ((this.m_Owner.AccessibleName == "") ? ((this.m_Owner.Text == null) ? this.m_Owner.Tooltip : this.m_Owner.Text.Replace("&", "")) : this.m_Owner.AccessibleName) : "";
                set => 
                    this.m_Owner.AccessibleName = value;
            }

            public override string Description =>
                (this.m_Owner != null) ? ((this.m_Owner.AccessibleDescription == "") ? (!this.m_Owner.IsOnMenu ? (!this.m_Owner.IsOnMenuBar ? (this.Name + " button") : (this.Name + " menu")) : (this.Name + " menu item")) : this.m_Owner.AccessibleDescription) : "";

            public override AccessibleRole Role
            {
                get
                {
                    if ((this.m_Owner == null) || !this.m_Owner.IsAccessible)
                    {
                        return AccessibleRole.None;
                    }
                    if (this.m_Owner.AccessibleRole != AccessibleRole.Default)
                    {
                        return this.m_Owner.AccessibleRole;
                    }
                    BaseItem owner = this.m_Owner;
                    while (owner.Parent != null)
                    {
                        owner = owner.Parent;
                    }
                    return ((this.m_Owner.IsOnMenu || (this.m_Owner.IsOnMenuBar || owner.IsOnMenuBar)) ? AccessibleRole.MenuItem : AccessibleRole.PushButton);
                }
            }

            public override AccessibleStates State
            {
                get
                {
                    if (this.m_Owner == null)
                    {
                        return AccessibleStates.Unavailable;
                    }
                    AccessibleStates none = AccessibleStates.None;
                    if (!this.m_Owner.IsAccessible)
                    {
                        return AccessibleStates.Unavailable;
                    }
                    if (!this.m_Owner.Displayed || !this.m_Owner.Visible)
                    {
                        none |= AccessibleStates.Invisible;
                    }
                    else
                    {
                        if (!this.m_Owner.GetEnabled())
                        {
                            none = AccessibleStates.Unavailable;
                            if (this.m_Owner.Expanded || (this.m_Hot || ((this.m_Owner is ButtonItem) && ((ButtonItem) this.m_Owner).IsMouseOver)))
                            {
                                none |= AccessibleStates.HotTracked | AccessibleStates.Focused;
                            }
                            return none;
                        }
                        none = (this.m_Owner.Expanded || (this.m_Hot || ((this.m_Owner is ButtonItem) && ((ButtonItem) this.m_Owner).IsMouseOver))) ? (none | (AccessibleStates.HotTracked | AccessibleStates.Focused)) : (none | AccessibleStates.Focusable);
                        if (this.m_Owner.ShowSubItems && (this.m_Owner.SubItems.Count > 0))
                        {
                            none = !this.m_Owner.Expanded ? (none | AccessibleStates.Collapsed) : (none | AccessibleStates.Expanded);
                        }
                    }
                    return none;
                }
            }

            public override AccessibleObject Parent
            {
                get
                {
                    if (this.m_Owner == null)
                    {
                        return null;
                    }
                    if ((this.m_Owner.Parent != null) && (!(this.m_Owner.Parent is GenericItemContainer) || !((GenericItemContainer) this.m_Owner.Parent).SystemContainer))
                    {
                        return this.m_Owner.Parent.AccessibleObject;
                    }
                    Control containerControl = this.m_Owner.ContainerControl as Control;
                    return containerControl?.AccessibilityObject;
                }
            }

            public override Rectangle Bounds
            {
                get
                {
                    if (this.m_Owner == null)
                    {
                        return Rectangle.Empty;
                    }
                    Control containerControl = this.m_Owner.ContainerControl as Control;
                    return ((containerControl == null) ? this.m_Owner.m_Rect : containerControl.RectangleToScreen(this.m_Owner.DisplayRectangle));
                }
            }

            public override string DefaultAction =>
                (this.m_Owner.AccessibleDefaultActionDescription == "") ? "Press" : this.m_Owner.AccessibleDefaultActionDescription;

            public override string KeyboardShortcut =>
                this.m_Owner.ShortcutString;
        }
    }
}

