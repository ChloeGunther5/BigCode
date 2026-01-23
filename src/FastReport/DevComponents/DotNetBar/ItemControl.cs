namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Animation;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.Touch;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ComVisible(false), DefaultEvent("ItemClick"), ToolboxItem(false)]
    public abstract class ItemControl : ContainerControl, IOwner, IOwnerMenuSupport, IMessageHandlerClient, IOwnerItemEvents, IThemeCache, IOwnerLocalize, IBarDesignerServices, IKeyTipsRenderer, IRenderingSupport, IAccessibilitySupport, IRibbonCustomize, IBarImageSize, IKeyTipsControl
    {
        private const uint WM_GESTURENOTIFY = 0x11a;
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
        private ItemRemovedEventHandler ItemRemoved;
        private EventHandler ItemAdded;
        private EventHandler ContainerLoadControl;
        private EventHandler ItemTextChanged;
        private ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlSerialize;
        private ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlDeserialize;
        private EventHandler DefinitionLoaded;
        private DotNetBarManager.LocalizeStringEventHandler LocalizeString;
        private OptionGroupChangingEventHandler OptionGroupChanging;
        private EventHandler ToolTipShowing;
        private BaseItem m_BaseItemContainer;
        private BaseItem m_ExpandedItem;
        private BaseItem m_FocusItem;
        private Hashtable m_ShortcutTable = new Hashtable();
        private ImageList m_ImageList;
        private ImageList m_ImageListMedium;
        private ImageList m_ImageListLarge;
        private BaseItem m_DragItem;
        private bool m_DragDropSupport;
        private bool m_DragLeft;
        private bool m_AllowExternalDrop;
        private bool m_UseNativeDragDrop;
        private bool m_DragInProgress;
        private bool m_ExternalDragInProgress;
        private Cursor m_MoveCursor;
        private Cursor m_NACursor;
        private bool m_ShowToolTips = true;
        private bool m_ShowShortcutKeysInToolTips;
        private bool m_FilterInstalled;
        private bool m_DispatchShortcuts;
        private bool m_MenuEventSupport;
        private IDesignTimeProvider m_DesignTimeProvider;
        private int m_InsertPosition;
        private bool m_InsertBefore;
        private System.Windows.Forms.Timer m_ClickTimer;
        private BaseItem m_ClickRepeatItem;
        private ThemeWindow m_ThemeWindow;
        private ThemeRebar m_ThemeRebar;
        private ThemeToolbar m_ThemeToolbar;
        private ThemeHeader m_ThemeHeader;
        private ThemeScrollBar m_ThemeScrollBar;
        private ThemeExplorerBar m_ThemeExplorerBar;
        private ThemeProgress m_ThemeProgress;
        private ThemeButton m_ThemeButton;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private bool m_ThemeAware;
        private string m_EmptyContainerDesignTimeHint = "Right-click to add more items...";
        private ElementStyle m_BackgroundStyle = new ElementStyle();
        private bool m_DesignModeInternal;
        private bool m_AntiAlias = true;
        private bool m_AutoSize;
        private bool m_DesignerSelection;
        private IBarItemDesigner m_BarDesigner;
        private bool m_ShowKeyTips;
        private Font m_KeyTipsFont;
        private string m_KeyTipsKeysStack = "";
        private KeyTipsCanvasControl m_KeyTipsCanvas;
        private bool m_MenuFocus;
        private IntPtr m_LastFocusWindow = IntPtr.Zero;
        private System.Windows.Forms.Timer m_ActiveWindowTimer;
        private IntPtr m_ForegroundWindow = IntPtr.Zero;
        private IntPtr m_ActiveWindow = IntPtr.Zero;
        private bool m_FadeEffect = true;
        private BaseItem m_DoDefaultActionItem;
        private eBarImageSize m_ImageSize;
        private bool m_ShortcutsEnabled = true;
        private bool m_UseHook;
        private bool m_AlwaysDisplayKeyAccelerators;
        private CancelEventHandler BeforeItemDrag;
        private Hook m_Hook;
        private ArrayList m_RegisteredPopups = new ArrayList();
        private PopupDelayedClose m_DelayClose;
        private bool _EnableGestureNotifyHandler;
        private bool _ContainerControlProcessDialogKey = true;
        private int m_SyncingSize;
        private bool m_DisabledImagesGrayScale = true;
        private bool _AnimateNextPaintRequest;
        private System.Windows.Forms.Timer m_KeyTipDelayRefreshTimer;
        private bool m_FirstScrollPaint = true;
        private bool _CanAnimate;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode = eRenderMode.Global;
        private int m_UpdateSuspendCount;
        private EventHandler ItemLayoutUpdated;

        [Description("Occurs before an item drag & drop operation is started and allows cancellation")]
        public event CancelEventHandler BeforeItemDrag
        {
            add
            {
                CancelEventHandler beforeItemDrag = this.BeforeItemDrag;
                while (true)
                {
                    CancelEventHandler comparand = beforeItemDrag;
                    CancelEventHandler handler3 = comparand + value;
                    beforeItemDrag = Interlocked.CompareExchange<CancelEventHandler>(ref this.BeforeItemDrag, handler3, comparand);
                    if (ReferenceEquals(beforeItemDrag, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                CancelEventHandler beforeItemDrag = this.BeforeItemDrag;
                while (true)
                {
                    CancelEventHandler comparand = beforeItemDrag;
                    CancelEventHandler handler3 = comparand - value;
                    beforeItemDrag = Interlocked.CompareExchange<CancelEventHandler>(ref this.BeforeItemDrag, handler3, comparand);
                    if (ReferenceEquals(beforeItemDrag, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler ButtonCheckedChanged
        {
            add
            {
                EventHandler buttonCheckedChanged = this.ButtonCheckedChanged;
                while (true)
                {
                    EventHandler comparand = buttonCheckedChanged;
                    EventHandler handler3 = comparand + value;
                    buttonCheckedChanged = Interlocked.CompareExchange<EventHandler>(ref this.ButtonCheckedChanged, handler3, comparand);
                    if (ReferenceEquals(buttonCheckedChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler buttonCheckedChanged = this.ButtonCheckedChanged;
                while (true)
                {
                    EventHandler comparand = buttonCheckedChanged;
                    EventHandler handler3 = comparand - value;
                    buttonCheckedChanged = Interlocked.CompareExchange<EventHandler>(ref this.ButtonCheckedChanged, handler3, comparand);
                    if (ReferenceEquals(buttonCheckedChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlDeserialize
        {
            add
            {
                ControlContainerItem.ControlContainerSerializationEventHandler containerControlDeserialize = this.ContainerControlDeserialize;
                while (true)
                {
                    ControlContainerItem.ControlContainerSerializationEventHandler comparand = containerControlDeserialize;
                    ControlContainerItem.ControlContainerSerializationEventHandler handler3 = comparand + value;
                    containerControlDeserialize = Interlocked.CompareExchange<ControlContainerItem.ControlContainerSerializationEventHandler>(ref this.ContainerControlDeserialize, handler3, comparand);
                    if (ReferenceEquals(containerControlDeserialize, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ControlContainerItem.ControlContainerSerializationEventHandler containerControlDeserialize = this.ContainerControlDeserialize;
                while (true)
                {
                    ControlContainerItem.ControlContainerSerializationEventHandler comparand = containerControlDeserialize;
                    ControlContainerItem.ControlContainerSerializationEventHandler handler3 = comparand - value;
                    containerControlDeserialize = Interlocked.CompareExchange<ControlContainerItem.ControlContainerSerializationEventHandler>(ref this.ContainerControlDeserialize, handler3, comparand);
                    if (ReferenceEquals(containerControlDeserialize, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ControlContainerItem.ControlContainerSerializationEventHandler ContainerControlSerialize
        {
            add
            {
                ControlContainerItem.ControlContainerSerializationEventHandler containerControlSerialize = this.ContainerControlSerialize;
                while (true)
                {
                    ControlContainerItem.ControlContainerSerializationEventHandler comparand = containerControlSerialize;
                    ControlContainerItem.ControlContainerSerializationEventHandler handler3 = comparand + value;
                    containerControlSerialize = Interlocked.CompareExchange<ControlContainerItem.ControlContainerSerializationEventHandler>(ref this.ContainerControlSerialize, handler3, comparand);
                    if (ReferenceEquals(containerControlSerialize, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ControlContainerItem.ControlContainerSerializationEventHandler containerControlSerialize = this.ContainerControlSerialize;
                while (true)
                {
                    ControlContainerItem.ControlContainerSerializationEventHandler comparand = containerControlSerialize;
                    ControlContainerItem.ControlContainerSerializationEventHandler handler3 = comparand - value;
                    containerControlSerialize = Interlocked.CompareExchange<ControlContainerItem.ControlContainerSerializationEventHandler>(ref this.ContainerControlSerialize, handler3, comparand);
                    if (ReferenceEquals(containerControlSerialize, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when ControlContainerControl is created and contained control is needed.")]
        public event EventHandler ContainerLoadControl
        {
            add
            {
                EventHandler containerLoadControl = this.ContainerLoadControl;
                while (true)
                {
                    EventHandler comparand = containerLoadControl;
                    EventHandler handler3 = comparand + value;
                    containerLoadControl = Interlocked.CompareExchange<EventHandler>(ref this.ContainerLoadControl, handler3, comparand);
                    if (ReferenceEquals(containerLoadControl, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler containerLoadControl = this.ContainerLoadControl;
                while (true)
                {
                    EventHandler comparand = containerLoadControl;
                    EventHandler handler3 = comparand - value;
                    containerLoadControl = Interlocked.CompareExchange<EventHandler>(ref this.ContainerLoadControl, handler3, comparand);
                    if (ReferenceEquals(containerLoadControl, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs after DotNetBar definition is loaded.")]
        public event EventHandler DefinitionLoaded
        {
            add
            {
                EventHandler definitionLoaded = this.DefinitionLoaded;
                while (true)
                {
                    EventHandler comparand = definitionLoaded;
                    EventHandler handler3 = comparand + value;
                    definitionLoaded = Interlocked.CompareExchange<EventHandler>(ref this.DefinitionLoaded, handler3, comparand);
                    if (ReferenceEquals(definitionLoaded, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler definitionLoaded = this.DefinitionLoaded;
                while (true)
                {
                    EventHandler comparand = definitionLoaded;
                    EventHandler handler3 = comparand - value;
                    definitionLoaded = Interlocked.CompareExchange<EventHandler>(ref this.DefinitionLoaded, handler3, comparand);
                    if (ReferenceEquals(definitionLoaded, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Item Expanded property has changed.")]
        public event EventHandler ExpandedChange
        {
            add
            {
                EventHandler expandedChange = this.ExpandedChange;
                while (true)
                {
                    EventHandler comparand = expandedChange;
                    EventHandler handler3 = comparand + value;
                    expandedChange = Interlocked.CompareExchange<EventHandler>(ref this.ExpandedChange, handler3, comparand);
                    if (ReferenceEquals(expandedChange, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler expandedChange = this.ExpandedChange;
                while (true)
                {
                    EventHandler comparand = expandedChange;
                    EventHandler handler3 = comparand - value;
                    expandedChange = Interlocked.CompareExchange<EventHandler>(ref this.ExpandedChange, handler3, comparand);
                    if (ReferenceEquals(expandedChange, comparand))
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
                this.EventGotFocus += value;
            }
            remove
            {
                this.EventGotFocus -= value;
            }
        }

        [Description("Occurs after an Item has been added to the SubItemsCollection.")]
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

        [Description("Occurs when Item is clicked.")]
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

        [Description("Occurs when Item is double-clicked.")]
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

        public event EventHandler ItemLayoutUpdated
        {
            add
            {
                EventHandler itemLayoutUpdated = this.ItemLayoutUpdated;
                while (true)
                {
                    EventHandler comparand = itemLayoutUpdated;
                    EventHandler handler3 = comparand + value;
                    itemLayoutUpdated = Interlocked.CompareExchange<EventHandler>(ref this.ItemLayoutUpdated, handler3, comparand);
                    if (ReferenceEquals(itemLayoutUpdated, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler itemLayoutUpdated = this.ItemLayoutUpdated;
                while (true)
                {
                    EventHandler comparand = itemLayoutUpdated;
                    EventHandler handler3 = comparand - value;
                    itemLayoutUpdated = Interlocked.CompareExchange<EventHandler>(ref this.ItemLayoutUpdated, handler3, comparand);
                    if (ReferenceEquals(itemLayoutUpdated, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs after an Item is removed from SubItemsCollection.")]
        public event ItemRemovedEventHandler ItemRemoved
        {
            add
            {
                ItemRemovedEventHandler itemRemoved = this.ItemRemoved;
                while (true)
                {
                    ItemRemovedEventHandler comparand = itemRemoved;
                    ItemRemovedEventHandler handler3 = comparand + value;
                    itemRemoved = Interlocked.CompareExchange<ItemRemovedEventHandler>(ref this.ItemRemoved, handler3, comparand);
                    if (ReferenceEquals(itemRemoved, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ItemRemovedEventHandler itemRemoved = this.ItemRemoved;
                while (true)
                {
                    ItemRemovedEventHandler comparand = itemRemoved;
                    ItemRemovedEventHandler handler3 = comparand - value;
                    itemRemoved = Interlocked.CompareExchange<ItemRemovedEventHandler>(ref this.ItemRemoved, handler3, comparand);
                    if (ReferenceEquals(itemRemoved, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Text property of an Item has changed.")]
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

        [Description("Occurs when item loses input focus.")]
        public event EventHandler LostFocus
        {
            add
            {
                this.EventLostFocus += value;
            }
            remove
            {
                this.EventLostFocus -= value;
            }
        }

        [Description("Occurs when mouse button is pressed.")]
        public event MouseEventHandler MouseDown
        {
            add
            {
                this.EventMouseDown += value;
            }
            remove
            {
                this.EventMouseDown -= value;
            }
        }

        [Description("Occurs when mouse enters the item.")]
        public event EventHandler MouseEnter
        {
            add
            {
                this.EventMouseEnter += value;
            }
            remove
            {
                this.EventMouseEnter -= value;
            }
        }

        [Description("Occurs when mouse remains still inside an item for an amount of time.")]
        public event EventHandler MouseHover
        {
            add
            {
                this.EventMouseHover += value;
            }
            remove
            {
                this.EventMouseHover -= value;
            }
        }

        [Description("Occurs when mouse leaves the item.")]
        public event EventHandler MouseLeave
        {
            add
            {
                this.EventMouseLeave += value;
            }
            remove
            {
                this.EventMouseLeave -= value;
            }
        }

        [Description("Occurs when mouse moves over the item.")]
        public event MouseEventHandler MouseMove
        {
            add
            {
                this.EventMouseMove += value;
            }
            remove
            {
                this.EventMouseMove -= value;
            }
        }

        [Description("Occurs when mouse button is released.")]
        public event MouseEventHandler MouseUp
        {
            add
            {
                this.EventMouseUp += value;
            }
            remove
            {
                this.EventMouseUp -= value;
            }
        }

        public event OptionGroupChangingEventHandler OptionGroupChanging
        {
            add
            {
                OptionGroupChangingEventHandler optionGroupChanging = this.OptionGroupChanging;
                while (true)
                {
                    OptionGroupChangingEventHandler comparand = optionGroupChanging;
                    OptionGroupChangingEventHandler handler3 = comparand + value;
                    optionGroupChanging = Interlocked.CompareExchange<OptionGroupChangingEventHandler>(ref this.OptionGroupChanging, handler3, comparand);
                    if (ReferenceEquals(optionGroupChanging, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                OptionGroupChangingEventHandler optionGroupChanging = this.OptionGroupChanging;
                while (true)
                {
                    OptionGroupChangingEventHandler comparand = optionGroupChanging;
                    OptionGroupChangingEventHandler handler3 = comparand - value;
                    optionGroupChanging = Interlocked.CompareExchange<OptionGroupChangingEventHandler>(ref this.OptionGroupChanging, handler3, comparand);
                    if (ReferenceEquals(optionGroupChanging, comparand))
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

        public event EventHandler ToolTipShowing
        {
            add
            {
                EventHandler toolTipShowing = this.ToolTipShowing;
                while (true)
                {
                    EventHandler comparand = toolTipShowing;
                    EventHandler handler3 = comparand + value;
                    toolTipShowing = Interlocked.CompareExchange<EventHandler>(ref this.ToolTipShowing, handler3, comparand);
                    if (ReferenceEquals(toolTipShowing, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler toolTipShowing = this.ToolTipShowing;
                while (true)
                {
                    EventHandler comparand = toolTipShowing;
                    EventHandler handler3 = comparand - value;
                    toolTipShowing = Interlocked.CompareExchange<EventHandler>(ref this.ToolTipShowing, handler3, comparand);
                    if (ReferenceEquals(toolTipShowing, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when user changes the item position.")]
        public event EventHandler UserCustomize
        {
            add
            {
                EventHandler userCustomize = this.UserCustomize;
                while (true)
                {
                    EventHandler comparand = userCustomize;
                    EventHandler handler3 = comparand + value;
                    userCustomize = Interlocked.CompareExchange<EventHandler>(ref this.UserCustomize, handler3, comparand);
                    if (ReferenceEquals(userCustomize, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler userCustomize = this.UserCustomize;
                while (true)
                {
                    EventHandler comparand = userCustomize;
                    EventHandler handler3 = comparand - value;
                    userCustomize = Interlocked.CompareExchange<EventHandler>(ref this.UserCustomize, handler3, comparand);
                    if (ReferenceEquals(userCustomize, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ItemControl()
        {
            BaseRenderer renderer = GlobalManager.Renderer;
            if (!ColorFunctions.ColorsLoaded)
            {
                NativeFunctions.RefreshSettings();
                NativeFunctions.OnDisplayChange();
                ColorFunctions.LoadColors();
            }
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.m_MoveCursor = null;
            this.m_NACursor = null;
            this.m_ColorScheme = new FastReport.DevComponents.DotNetBar.ColorScheme(eDotNetBarStyle.Office2003);
            this.m_BackgroundStyle.SetColorScheme(this.m_ColorScheme);
            this.m_BackgroundStyle.StyleChanged += new EventHandler(this.VisualPropertyChanged);
            base.IsAccessible = true;
        }

        private void ActiveWindowTimer_Tick(object sender, EventArgs e)
        {
            if (this.m_ActiveWindowTimer != null)
            {
                IntPtr activeWindow = NativeFunctions.GetActiveWindow();
                if ((NativeFunctions.GetForegroundWindow() != this.m_ForegroundWindow) || (activeWindow != this.m_ActiveWindow))
                {
                    if (activeWindow != IntPtr.Zero)
                    {
                        Control control = FromHandle(activeWindow);
                        if ((control is PopupContainer) || (control is PopupContainerControl))
                        {
                            return;
                        }
                    }
                    this.m_ActiveWindowTimer.Stop();
                    this.OnActiveWindowChanged();
                }
            }
        }

        private void AnimationCompleted(object sender, EventArgs e)
        {
            FastReport.DevComponents.DotNetBar.Animation.Animation animation = (FastReport.DevComponents.DotNetBar.Animation.Animation) sender;
            animation.AnimationCompleted -= new EventHandler(this.AnimationCompleted);
            animation.Dispose();
        }

        public virtual void AutoSyncSize()
        {
            if ((this.m_AutoSize && ((this.m_SyncingSize <= 2) && (this.m_BaseItemContainer != null))) && !this.m_BaseItemContainer.NeedRecalcSize)
            {
                this.m_SyncingSize++;
                try
                {
                    int autoSizeHeight = this.GetAutoSizeHeight();
                    if ((base.Height != autoSizeHeight) && (this.m_BaseItemContainer.HeightInternal > 0))
                    {
                        base.Height = autoSizeHeight;
                        this.RecalcSize();
                    }
                }
                finally
                {
                    this.m_SyncingSize--;
                }
            }
        }

        public void BeginUpdate()
        {
            this.m_UpdateSuspendCount++;
        }

        protected virtual void ClearBackground(ItemPaintArgs pa)
        {
            using (SolidBrush brush = new SolidBrush(this.BackColor))
            {
                pa.Graphics.FillRectangle(brush, base.ClientRectangle);
            }
        }

        private void ClickTimerTick(object sender, EventArgs e)
        {
            if (this.m_ClickRepeatItem != null)
            {
                this.m_ClickRepeatItem.RaiseClick();
            }
            else
            {
                this.m_ClickTimer.Stop();
            }
        }

        internal void ClosePopup(string popupName)
        {
            foreach (PopupItem item in new ArrayList(this.m_RegisteredPopups))
            {
                if (item.Name == popupName)
                {
                    item.ClosePopup();
                }
            }
        }

        internal void ClosePopups()
        {
            foreach (PopupItem item in new ArrayList(this.m_RegisteredPopups))
            {
                item.ClosePopup();
            }
        }

        protected void CopyIOwnerEvents(ItemControl target)
        {
            target.ItemClick = this.ItemClick;
        }

        protected override AccessibleObject CreateAccessibilityInstance() => 
            new ItemControlAccessibleObject(this);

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

        protected virtual void CreateKeyTipCanvas()
        {
            if (this.m_KeyTipsCanvas != null)
            {
                this.m_KeyTipsCanvas.BringToFront();
                if (this.m_KeyTipsCanvas.Parent != null)
                {
                    this.m_KeyTipsCanvas.Parent.Invalidate(this.m_KeyTipsCanvas.Bounds);
                }
            }
            else
            {
                this.m_KeyTipsCanvas = new KeyTipsCanvasControl(this);
                this.m_KeyTipsCanvas.Bounds = this.GetKeyTipCanvasBounds();
                this.m_KeyTipsCanvas.Visible = true;
                RibbonControl ribbonControl = this.GetRibbonControl();
                if (ribbonControl == null)
                {
                    base.Controls.Add(this.m_KeyTipsCanvas);
                }
                else if (ribbonControl.Expanded && !this.NeedsTopLevelKeyTipCanvasParent)
                {
                    ribbonControl.Controls.Add(this.m_KeyTipsCanvas);
                }
                else
                {
                    Form form = ribbonControl.FindForm();
                    if (form != null)
                    {
                        form.Controls.Add(this.m_KeyTipsCanvas);
                    }
                    else
                    {
                        ribbonControl.Controls.Add(this.m_KeyTipsCanvas);
                    }
                }
                this.m_KeyTipsCanvas.BringToFront();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void DesignerNewItemAdded()
        {
            this.GetDelayClose().EraseDelayClose();
        }

        protected virtual void DestroyKeyTipCanvas()
        {
            if (this.m_KeyTipsCanvas != null)
            {
                this.m_KeyTipsCanvas.Visible = false;
                if (this.m_KeyTipsCanvas.Parent != null)
                {
                    this.m_KeyTipsCanvas.Parent.Controls.Remove(this.m_KeyTipsCanvas);
                }
                this.m_KeyTipsCanvas.Dispose();
                this.m_KeyTipsCanvas = null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (this.m_ClickTimer != null)
                {
                    this.m_ClickTimer.Stop();
                    this.m_ClickTimer.Dispose();
                    this.m_ClickTimer = null;
                }
                if (this.m_DelayClose != null)
                {
                    this.m_DelayClose.Dispose();
                    this.m_DelayClose = null;
                }
                if (this.m_BaseItemContainer != null)
                {
                    this.m_BaseItemContainer.Dispose();
                }
                if (this.m_ImageList != null)
                {
                    this.m_ImageList.Disposed -= new EventHandler(this.ImageListDisposed);
                }
                if (this.m_ImageListMedium != null)
                {
                    this.m_ImageListMedium.Disposed -= new EventHandler(this.ImageListDisposed);
                }
                if (this.m_ImageListLarge != null)
                {
                    this.m_ImageListLarge.Disposed -= new EventHandler(this.ImageListDisposed);
                }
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
            if (this.m_ThemeButton != null)
            {
                this.m_ThemeButton.Dispose();
                this.m_ThemeButton = null;
            }
        }

        public void EndUpdate()
        {
            this.EndUpdate(true);
        }

        public void EndUpdate(bool callRecalcLayout)
        {
            if (this.m_UpdateSuspendCount > 0)
            {
                this.m_UpdateSuspendCount--;
                if ((this.m_UpdateSuspendCount == 0) && callRecalcLayout)
                {
                    this.RecalcLayout();
                }
            }
        }

        internal virtual void ExKeyDown(KeyEventArgs e)
        {
            this.m_BaseItemContainer.InternalKeyDown(e);
        }

        void IKeyTipsRenderer.PaintKeyTips(Graphics g)
        {
            this.PaintKeyTips(g);
        }

        bool IMessageHandlerClient.OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            this.OnKeyDown(hWnd, wParam, lParam);

        bool IMessageHandlerClient.OnMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            this.OnSysMouseDown(hWnd, wParam, lParam);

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

        MdiClient IOwner.GetMdiClient(Form MdiForm) => 
            BarFunctions.GetMdiClient(MdiForm);

        void IOwner.InvokeDefinitionLoaded(object sender, EventArgs e)
        {
            if (this.DefinitionLoaded != null)
            {
                this.DefinitionLoaded(sender, e);
            }
        }

        void IOwner.InvokeEndUserCustomize(object sender, EndUserCustomizeEventArgs e)
        {
        }

        void IOwner.InvokeResetDefinition(BaseItem item, EventArgs e)
        {
        }

        void IOwner.InvokeUserCustomize(object sender, EventArgs e)
        {
            if (this.UserCustomize != null)
            {
                this.UserCustomize(sender, e);
            }
        }

        void IOwner.OnApplicationActivate()
        {
        }

        void IOwner.OnApplicationDeactivate()
        {
            this.ClosePopups();
            if (this.m_BaseItemContainer is GenericItemContainer)
            {
                ((GenericItemContainer) this.m_BaseItemContainer).ContainerLostFocus(true);
            }
            else if (this.m_BaseItemContainer is RibbonStripContainerItem)
            {
                ((RibbonStripContainerItem) this.m_BaseItemContainer).ContainerLostFocus(true);
            }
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
            this.OnSetFocusItem(objFocusItem);
            this.m_FocusItem = objFocusItem;
            if (this.m_FocusItem != null)
            {
                this.m_FocusItem.OnGotFocus();
            }
        }

        void IOwnerItemEvents.InvokeCheckedChanged(ButtonItem item, EventArgs e)
        {
            this.OnButtonCheckedChanged(item, e);
        }

        void IOwnerItemEvents.InvokeContainerControlDeserialize(BaseItem item, ControlContainerSerializationEventArgs e)
        {
            if (this.ContainerControlDeserialize != null)
            {
                this.ContainerControlDeserialize(item, e);
            }
        }

        void IOwnerItemEvents.InvokeContainerControlSerialize(BaseItem item, ControlContainerSerializationEventArgs e)
        {
            if (this.ContainerControlSerialize != null)
            {
                this.ContainerControlSerialize(item, e);
            }
        }

        void IOwnerItemEvents.InvokeContainerLoadControl(BaseItem item, EventArgs e)
        {
            if (this.ContainerLoadControl != null)
            {
                this.ContainerLoadControl(item, e);
            }
        }

        void IOwnerItemEvents.InvokeExpandedChange(BaseItem item, EventArgs e)
        {
            if (this.ExpandedChange != null)
            {
                this.ExpandedChange(item, e);
            }
        }

        void IOwnerItemEvents.InvokeGotFocus(BaseItem item, EventArgs e)
        {
            if (this.EventGotFocus != null)
            {
                this.EventGotFocus(item, e);
            }
        }

        void IOwnerItemEvents.InvokeItemAdded(BaseItem item, EventArgs e)
        {
            this.OnItemAdded(item, e);
        }

        void IOwnerItemEvents.InvokeItemClick(BaseItem objItem)
        {
            this.OnItemClick(objItem);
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
            if (this.ItemTextChanged != null)
            {
                this.ItemTextChanged(item, e);
            }
        }

        void IOwnerItemEvents.InvokeLostFocus(BaseItem item, EventArgs e)
        {
            if (this.EventLostFocus != null)
            {
                this.EventLostFocus(item, e);
            }
        }

        void IOwnerItemEvents.InvokeMouseDown(BaseItem item, MouseEventArgs e)
        {
            this.OnItemMouseDown(item, e);
        }

        void IOwnerItemEvents.InvokeMouseEnter(BaseItem item, EventArgs e)
        {
            if (this.EventMouseEnter != null)
            {
                this.EventMouseEnter(item, e);
            }
        }

        void IOwnerItemEvents.InvokeMouseHover(BaseItem item, EventArgs e)
        {
            if (this.EventMouseHover != null)
            {
                this.EventMouseHover(item, e);
            }
        }

        void IOwnerItemEvents.InvokeMouseLeave(BaseItem item, EventArgs e)
        {
            if (this.EventMouseLeave != null)
            {
                this.EventMouseLeave(item, e);
            }
        }

        void IOwnerItemEvents.InvokeMouseMove(BaseItem item, MouseEventArgs e)
        {
            if (this.EventMouseMove != null)
            {
                this.EventMouseMove(item, e);
            }
        }

        void IOwnerItemEvents.InvokeMouseUp(BaseItem item, MouseEventArgs e)
        {
            this.OnItemMouseUp(item, e);
        }

        void IOwnerItemEvents.InvokeOptionGroupChanging(BaseItem item, OptionGroupChangingEventArgs e)
        {
            if (this.OptionGroupChanging != null)
            {
                this.OptionGroupChanging(item, e);
            }
        }

        void IOwnerItemEvents.InvokeToolTipShowing(object item, EventArgs e)
        {
            if (this.ToolTipShowing != null)
            {
                this.ToolTipShowing(item, e);
            }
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
            if (!this.m_RegisteredPopups.Contains(objPopup))
            {
                if (this.GetDesignMode() || this.m_UseHook)
                {
                    this.m_Hook ??= new Hook(this);
                }
                else
                {
                    this.InstallMessageFilter();
                    if (!this.m_MenuEventSupport)
                    {
                        this.MenuEventSupportHook();
                    }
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
            }
        }

        void IRibbonCustomize.ItemRightClick(BaseItem item)
        {
            this.OnPopupItemRightClick(item);
        }

        public virtual int GetAutoSizeHeight() => 
            this.m_BaseItemContainer.HeightInternal + ElementStyleLayout.VerticalStyleWhiteSpace(this.GetBackgroundStyle());

        protected virtual ElementStyle GetBackgroundStyle() => 
            this.m_BackgroundStyle;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public BaseItem GetBaseItemContainer() => 
            this.m_BaseItemContainer;

        protected virtual FastReport.DevComponents.DotNetBar.ColorScheme GetColorScheme()
        {
            if (BarFunctions.IsOffice2007Style(this.m_BaseItemContainer.EffectiveStyle))
            {
                BaseRenderer renderer = this.GetRenderer();
                if (renderer is Office2007Renderer)
                {
                    return ((Office2007Renderer) renderer).ColorTable.LegacyColors;
                }
            }
            return this.m_ColorScheme;
        }

        internal FastReport.DevComponents.DotNetBar.ColorScheme GetColorSchemeInternal() => 
            this.GetColorScheme();

        private PopupDelayedClose GetDelayClose()
        {
            this.m_DelayClose ??= new PopupDelayedClose();
            return this.m_DelayClose;
        }

        protected bool GetDesignMode() => 
            this.m_DesignModeInternal ? this.m_DesignModeInternal : base.DesignMode;

        public virtual BaseItem GetItem(string ItemName)
        {
            BaseItem subItemByName = BarFunctions.GetSubItemByName(this.m_BaseItemContainer, ItemName);
            return ((subItemByName == null) ? null : subItemByName);
        }

        protected virtual unsafe Rectangle GetItemContainerRectangle()
        {
            ElementStyle backgroundStyle = this.GetBackgroundStyle();
            if (backgroundStyle == null)
            {
                return base.ClientRectangle;
            }
            Rectangle clientRectangle = base.ClientRectangle;
            Rectangle* rectanglePtr1 = &clientRectangle;
            rectanglePtr1.X += ElementStyleLayout.LeftWhiteSpace(backgroundStyle);
            Rectangle* rectanglePtr2 = &clientRectangle;
            rectanglePtr2.Width -= ElementStyleLayout.HorizontalStyleWhiteSpace(backgroundStyle);
            Rectangle* rectanglePtr3 = &clientRectangle;
            rectanglePtr3.Y += ElementStyleLayout.TopWhiteSpace(backgroundStyle);
            Rectangle* rectanglePtr4 = &clientRectangle;
            rectanglePtr4.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(backgroundStyle);
            return clientRectangle;
        }

        protected virtual BaseItem GetItemForMnemonic(BaseItem container, char charCode, bool deepScan, bool stackKeys)
        {
            bool partialMatch = false;
            return this.GetItemForMnemonic(container, charCode, deepScan, stackKeys, ref partialMatch);
        }

        private BaseItem GetItemForMnemonic(BaseItem container, char charCode, bool deepScan, bool stackKeys, ref bool partialMatch)
        {
            BaseItem item3;
            string str = (this.m_KeyTipsKeysStack + charCode.ToString()).ToUpper();
            CaptionItemContainer container2 = container as CaptionItemContainer;
            int count = container.SubItems.Count;
            if ((container2 != null) && ((container2.MoreItems != null) && container2.MoreItems.Visible))
            {
                count++;
            }
            BaseItem[] array = new BaseItem[count];
            container.SubItems.CopyTo(array, 0);
            if ((container2 != null) && ((container2.MoreItems != null) && container2.MoreItems.Visible))
            {
                array[count - 1] = container2.MoreItems;
            }
            BaseItem[] itemArray2 = array;
            int index = 0;
            goto TR_0014;
        TR_0006:
            index++;
        TR_0014:
            while (true)
            {
                if (index >= itemArray2.Length)
                {
                    if (partialMatch && stackKeys)
                    {
                        ((IKeyTipsControl) this).KeyTipsKeysStack = ((IKeyTipsControl) this).KeyTipsKeysStack + charCode.ToString().ToUpper();
                    }
                    return null;
                }
                BaseItem item = itemArray2[index];
                if ((item.KeyTips == "") && (this.m_KeyTipsKeysStack == ""))
                {
                    if (IsMnemonic(charCode, item.Text) && (item.Visible && item.GetEnabled()))
                    {
                        item3 = item;
                        break;
                    }
                }
                else if (item.KeyTips != "")
                {
                    if (item.KeyTips == str)
                    {
                        if (item.Visible && item.GetEnabled())
                        {
                            item3 = item;
                            break;
                        }
                    }
                    else if (item.KeyTips.StartsWith(str))
                    {
                        partialMatch = true;
                    }
                }
                if (!deepScan || !item.IsContainer)
                {
                    goto TR_0006;
                }
                else
                {
                    BaseItem item2 = this.GetItemForMnemonic(item, charCode, deepScan, false, ref partialMatch);
                    if (item2 == null)
                    {
                        goto TR_0006;
                    }
                    else
                    {
                        item3 = item2;
                    }
                }
                break;
            }
            return item3;
        }

        internal virtual ItemPaintArgs GetItemPaintArgs(Graphics g)
        {
            ItemPaintArgs args = new ItemPaintArgs(this, this, g, this.GetColorScheme()) {
                Renderer = this.GetRenderer(),
                DesignerSelection = this.m_DesignerSelection,
                GlassEnabled = !base.DesignMode && this.IsGlassEnabled,
                DragInProgress = this.DragInProgress,
                AnimationEnabled = this._AnimateNextPaintRequest
            };
            if (this._AnimateNextPaintRequest)
            {
                args.AnimationRequests = new List<AnimationRequest>();
            }
            this._AnimateNextPaintRequest = false;
            return args;
        }

        public virtual ArrayList GetItems(string ItemName)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByName(this.m_BaseItemContainer, ItemName, list);
            return list;
        }

        public virtual ArrayList GetItems(string ItemName, System.Type itemType)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByNameAndType(this.m_BaseItemContainer, ItemName, list, itemType);
            return list;
        }

        public virtual ArrayList GetItems(string ItemName, System.Type itemType, bool useGlobalName)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByNameAndType(this.m_BaseItemContainer, ItemName, list, itemType, useGlobalName);
            return list;
        }

        protected virtual Rectangle GetKeyTipCanvasBounds() => 
            (base.Parent == null) ? new Rectangle(0, 0, base.Width, base.Height) : new Rectangle(base.Bounds.X, base.Bounds.Y, base.Bounds.Width, base.Bounds.Height + 0x10);

        protected virtual Font GetKeyTipFont()
        {
            Font keyTipsFont = this.Font;
            if (this.m_KeyTipsFont != null)
            {
                keyTipsFont = this.m_KeyTipsFont;
            }
            return keyTipsFont;
        }

        protected virtual unsafe Rectangle GetKeyTipRectangle(Graphics g, BaseItem item, Font font, string keyTip)
        {
            Size keyTipsPadding = KeyTipsPainter.KeyTipsPadding;
            Size size2 = TextDrawing.MeasureString(g, keyTip, font);
            Size* sizePtr1 = &size2;
            sizePtr1.Width += keyTipsPadding.Width;
            Size* sizePtr2 = &size2;
            sizePtr2.Height += keyTipsPadding.Height;
            Rectangle displayRectangle = item.DisplayRectangle;
            Rectangle rectangle2 = new Rectangle(displayRectangle.X + ((displayRectangle.Width - size2.Width) / 2), displayRectangle.Bottom - size2.Height, size2.Width, size2.Height);
            if (item is RibbonTabItem)
            {
                rectangle2.Y = displayRectangle.Bottom - 7;
            }
            return rectangle2;
        }

        internal ElementStyle GetPaintBackgroundStyle() => 
            this.GetBackgroundStyle();

        protected virtual Rectangle GetPaintClipRectangle() => 
            this.GetItemContainerRectangle();

        protected virtual Rectangle GetPaintControlBackgroundRectangle() => 
            base.ClientRectangle;

        public virtual BaseRenderer GetRenderer()
        {
            if ((this.m_RenderMode == eRenderMode.Global) && (GlobalManager.Renderer != null))
            {
                return GlobalManager.Renderer;
            }
            if ((this.m_RenderMode != eRenderMode.Custom) || (this.m_Renderer == null))
            {
                this.m_DefaultRenderer ??= new Office2007Renderer();
            }
            return this.m_Renderer;
        }

        protected virtual RibbonControl GetRibbonControl()
        {
            Control parent = base.Parent;
            while ((parent != null) && !(parent is RibbonControl))
            {
                if ((parent is RibbonPanel) && (((RibbonPanel) parent).GetRibbonControl() != null))
                {
                    return ((RibbonPanel) parent).GetRibbonControl();
                }
                parent = parent.Parent;
            }
            return (parent as RibbonControl);
        }

        public virtual BaseItem HitTest(int x, int y) => 
            this.m_BaseItemContainer.ItemAtLocation(x, y);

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

        internal void InstallMessageFilter()
        {
            if (!this.m_FilterInstalled)
            {
                MessageHandler.RegisterMessageClient(this);
                this.m_FilterInstalled = true;
            }
        }

        internal void InternalAccessibilityNotifyClients(AccessibleEvents accEvent, int childID)
        {
            base.AccessibilityNotifyClients(accEvent, childID);
        }

        protected virtual void InternalMouseMove(MouseEventArgs e)
        {
            if (!this.m_DragDropSupport || !this.m_DragInProgress)
            {
                this.m_BaseItemContainer.InternalMouseMove(e);
            }
            else if (!this.m_UseNativeDragDrop)
            {
                this.MouseDragOver(e.X, e.Y, null);
            }
        }

        protected virtual void InternalOnClick(MouseButtons mb, Point mousePos)
        {
            this.m_BaseItemContainer.InternalClick(mb, mousePos);
        }

        internal void InternalPaint(PaintEventArgs e)
        {
            this.OnPaint(e, true);
        }

        private void InvalidateFontChange()
        {
            BarUtilities.InvalidateFontChange(this.m_BaseItemContainer.SubItems);
        }

        internal void InvalidateKeyTipsCanvas()
        {
            if (this.m_KeyTipsCanvas != null)
            {
                this.m_KeyTipsCanvas.Invalidate();
            }
        }

        private void InvalidateKeyTipsDelayed()
        {
            if (this.m_KeyTipDelayRefreshTimer == null)
            {
                this.m_KeyTipDelayRefreshTimer = new System.Windows.Forms.Timer();
                this.m_KeyTipDelayRefreshTimer.Tick += new EventHandler(this.KeyTipDelayRefreshTimerTick);
                this.m_KeyTipDelayRefreshTimer.Interval = 100;
                this.m_KeyTipDelayRefreshTimer.Start();
            }
        }

        public void InvalidateLayout()
        {
            this.m_BaseItemContainer.NeedRecalcSize = true;
        }

        private void KeyTipDelayRefreshTimerTick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer keyTipDelayRefreshTimer = this.m_KeyTipDelayRefreshTimer;
            this.m_KeyTipDelayRefreshTimer = null;
            keyTipDelayRefreshTimer.Stop();
            keyTipDelayRefreshTimer.Tick -= new EventHandler(this.KeyTipDelayRefreshTimerTick);
            keyTipDelayRefreshTimer.Dispose();
            this.InvalidateKeyTipsCanvas();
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

        protected virtual void MouseDragDrop(int x, int y, DragEventArgs dragArgs)
        {
            if (this.m_DragInProgress || this.m_ExternalDragInProgress)
            {
                BaseItem dragItem = this.m_DragItem;
                if (this.m_ExternalDragInProgress)
                {
                    dragItem = dragArgs.Data.GetData(typeof(ButtonItem)) as BaseItem;
                }
                if (dragItem != null)
                {
                    dragItem.InternalMouseLeave();
                }
                if (this.m_DesignTimeProvider != null)
                {
                    if ((x == -1) && (y == -1))
                    {
                        this.m_DesignTimeProvider.DrawReversibleMarker(this.m_InsertPosition, this.m_InsertBefore);
                    }
                    else
                    {
                        this.m_DesignTimeProvider.DrawReversibleMarker(this.m_InsertPosition, this.m_InsertBefore);
                        if (dragItem != null)
                        {
                            BaseItem parent = dragItem.Parent;
                            if (parent != null)
                            {
                                if (ReferenceEquals(parent, (BaseItem) this.m_DesignTimeProvider) && ((this.m_InsertPosition > 0) && (parent.SubItems.IndexOf(dragItem) < this.m_InsertPosition)))
                                {
                                    this.m_InsertPosition--;
                                }
                                parent.SubItems.Remove(dragItem);
                                parent.Refresh();
                                if (parent.ContainerControl != this)
                                {
                                    BarUtilities.InvokeRecalcLayout(parent.ContainerControl as Control);
                                }
                            }
                            this.m_DesignTimeProvider.InsertItemAt(dragItem, this.m_InsertPosition, this.m_InsertBefore);
                            this.m_DesignTimeProvider = null;
                            ((IOwner) this).InvokeUserCustomize(dragItem, new EventArgs());
                        }
                    }
                }
                this.m_DesignTimeProvider = null;
                this.DragInProgress = false;
                this.m_ExternalDragInProgress = false;
                if (!this.m_UseNativeDragDrop)
                {
                    Cursor.Current = Cursors.Default;
                }
                base.Capture = false;
                if (dragItem != null)
                {
                    dragItem._IgnoreClick = true;
                    dragItem.DragStartPoint = Point.Empty;
                }
                this.m_BaseItemContainer.InternalMouseUp(new MouseEventArgs(MouseButtons.Left, 0, x, y, 0));
                if (dragItem != null)
                {
                    dragItem._IgnoreClick = false;
                }
                this.m_DragItem = null;
                if (this.UserCustomize != null)
                {
                    this.UserCustomize(this, new EventArgs());
                }
            }
        }

        private void MouseDragOver(int x, int y, DragEventArgs dragArgs)
        {
            if (this.m_DragInProgress || this.m_ExternalDragInProgress)
            {
                BaseItem dragItem = this.m_DragItem;
                if (this.m_ExternalDragInProgress && (dragArgs != null))
                {
                    dragItem = dragArgs.Data.GetData(typeof(ButtonItem)) as BaseItem;
                }
                if (this.m_DesignTimeProvider != null)
                {
                    this.m_DesignTimeProvider.DrawReversibleMarker(this.m_InsertPosition, this.m_InsertBefore);
                    this.m_DesignTimeProvider = null;
                }
                if (!this.m_ExternalDragInProgress || (dragItem != null))
                {
                    Point pScreen = base.PointToScreen(new Point(x, y));
                    InsertPosition insertPosition = ((IDesignTimeProvider) this.m_BaseItemContainer).GetInsertPosition(pScreen, dragItem);
                    if (insertPosition == null)
                    {
                        if (!this.m_UseNativeDragDrop)
                        {
                            Cursor.Current = (this.m_NACursor == null) ? Cursors.No : this.m_NACursor;
                        }
                        else if (dragArgs != null)
                        {
                            dragArgs.Effect = DragDropEffects.None;
                        }
                    }
                    else if (insertPosition.TargetProvider == null)
                    {
                        if (!this.m_UseNativeDragDrop)
                        {
                            Cursor.Current = (this.m_NACursor == null) ? Cursors.No : this.m_NACursor;
                        }
                    }
                    else
                    {
                        insertPosition.TargetProvider.DrawReversibleMarker(insertPosition.Position, insertPosition.Before);
                        this.m_InsertPosition = insertPosition.Position;
                        this.m_InsertBefore = insertPosition.Before;
                        this.m_DesignTimeProvider = insertPosition.TargetProvider;
                        if (!this.m_UseNativeDragDrop)
                        {
                            Cursor.Current = (this.m_MoveCursor == null) ? Cursors.Hand : this.m_MoveCursor;
                        }
                        else if (dragArgs != null)
                        {
                            dragArgs.Effect = DragDropEffects.Move;
                        }
                    }
                    this.OnMouseDragOverProcessed(x, y, dragArgs);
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

        private void OnAutoSizeChanged()
        {
            this.AutoSyncSize();
        }

        protected virtual void OnBeforeItemDrag(BaseItem itemSource, CancelEventArgs e)
        {
            CancelEventHandler beforeItemDrag = this.BeforeItemDrag;
            if (beforeItemDrag != null)
            {
                beforeItemDrag(itemSource, e);
            }
        }

        protected override void OnBindingContextChanged(EventArgs e)
        {
            base.OnBindingContextChanged(e);
            if (this.m_BaseItemContainer != null)
            {
                this.m_BaseItemContainer.UpdateBindings();
            }
        }

        protected virtual void OnButtonCheckedChanged(ButtonItem item, EventArgs e)
        {
            if (this.ButtonCheckedChanged != null)
            {
                this.ButtonCheckedChanged(item, e);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            Point mousePos = base.PointToClient(Control.MousePosition);
            this.InternalOnClick(Control.MouseButtons, mousePos);
            base.OnClick(e);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            this.m_BaseItemContainer.InternalDoubleClick(Control.MouseButtons, Control.MousePosition);
            base.OnDoubleClick(e);
        }

        protected override void OnDragDrop(DragEventArgs e)
        {
            if (this.m_DragDropSupport)
            {
                if (this.m_DragInProgress)
                {
                    Point point = base.PointToClient(new Point(e.X, e.Y));
                    this.MouseDragDrop(point.X, point.Y, null);
                }
                else if (this.m_ExternalDragInProgress)
                {
                    Point point2 = base.PointToClient(new Point(e.X, e.Y));
                    this.MouseDragDrop(point2.X, point2.Y, e);
                }
            }
            base.OnDragDrop(e);
        }

        protected override void OnDragEnter(DragEventArgs e)
        {
            base.OnDragEnter(e);
            if (this.m_DragDropSupport && (!this.m_DragInProgress && this.m_AllowExternalDrop))
            {
                if (e.Data.GetData(typeof(ButtonItem)) == null)
                {
                    if (e.Effect != DragDropEffects.None)
                    {
                        this.m_ExternalDragInProgress = true;
                    }
                }
                else
                {
                    if ((e.AllowedEffect & DragDropEffects.Move) == DragDropEffects.Move)
                    {
                        e.Effect = DragDropEffects.Move;
                    }
                    else if ((e.AllowedEffect & DragDropEffects.Copy) == DragDropEffects.Copy)
                    {
                        e.Effect = DragDropEffects.Move;
                    }
                    else
                    {
                        if ((e.AllowedEffect & DragDropEffects.Link) != DragDropEffects.Link)
                        {
                            return;
                        }
                        e.Effect = DragDropEffects.Move;
                    }
                    this.m_ExternalDragInProgress = true;
                }
            }
        }

        protected virtual void OnDragInProgressChanged()
        {
        }

        protected override void OnDragLeave(EventArgs e)
        {
            if (this.m_DragDropSupport)
            {
                if (this.m_DragInProgress || this.m_ExternalDragInProgress)
                {
                    if (Control.MouseButtons == MouseButtons.None)
                    {
                        this.MouseDragDrop(-1, -1, null);
                    }
                    else
                    {
                        this.MouseDragOver(-1, -1, null);
                    }
                }
                this.m_DragLeft = true;
                this.m_ExternalDragInProgress = false;
            }
            base.OnDragLeave(e);
        }

        protected override void OnDragOver(DragEventArgs e)
        {
            if (!this.m_DragDropSupport || (!this.m_DragInProgress && !this.m_ExternalDragInProgress))
            {
                base.OnDragOver(e);
            }
            else
            {
                e.Effect = DragDropEffects.Move;
                base.OnDragOver(e);
                if (e.Effect != DragDropEffects.None)
                {
                    Point point = base.PointToClient(new Point(e.X, e.Y));
                    this.MouseDragOver(point.X, point.Y, e);
                }
                this.m_DragLeft = false;
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            this.InvalidateFontChange();
            this.InvalidateLayout();
            this.RecalcLayout();
            base.OnFontChanged(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (!this.m_FilterInstalled && !base.DesignMode)
            {
                MessageHandler.RegisterMessageClient(this);
                this.m_FilterInstalled = true;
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
            if (this.m_Hook != null)
            {
                this.m_Hook.Dispose();
                this.m_Hook = null;
            }
        }

        protected virtual void OnItemAdded(BaseItem item, EventArgs e)
        {
            if (this.ItemAdded != null)
            {
                this.ItemAdded(item, e);
            }
        }

        protected virtual void OnItemClick(BaseItem item)
        {
            RibbonControl ribbonControl = this.GetRibbonControl();
            if (ribbonControl != null)
            {
                ribbonControl.OnChildItemClick(item);
            }
            if (this.ShowKeyTips)
            {
                this.ShowKeyTips = false;
            }
            if (this.ItemClick != null)
            {
                this.ItemClick(item, new EventArgs());
            }
        }

        protected virtual void OnItemDoubleClick(BaseItem objItem, MouseEventArgs e)
        {
            MouseEventHandler itemDoubleClick = this.ItemDoubleClick;
            if (itemDoubleClick != null)
            {
                itemDoubleClick(objItem, e);
            }
        }

        protected virtual void OnItemLayoutUpdated(EventArgs e)
        {
            EventHandler itemLayoutUpdated = this.ItemLayoutUpdated;
            if (itemLayoutUpdated != null)
            {
                itemLayoutUpdated(this, e);
            }
        }

        protected virtual void OnItemMouseDown(BaseItem item, MouseEventArgs e)
        {
            if (this.EventMouseDown != null)
            {
                this.EventMouseDown(item, e);
            }
            if (item.ClickAutoRepeat && (e.Button == MouseButtons.Left))
            {
                this.m_ClickRepeatItem = item;
                this.m_ClickTimer ??= new System.Windows.Forms.Timer();
                this.m_ClickTimer.Interval = item.ClickRepeatInterval;
                this.m_ClickTimer.Tick += new EventHandler(this.ClickTimerTick);
                this.m_ClickTimer.Start();
            }
        }

        protected virtual void OnItemMouseUp(BaseItem item, MouseEventArgs e)
        {
            if (this.EventMouseUp != null)
            {
                this.EventMouseUp(item, e);
            }
            if ((this.m_ClickTimer != null) && this.m_ClickTimer.Enabled)
            {
                this.m_ClickTimer.Stop();
                this.m_ClickTimer.Enabled = false;
            }
        }

        protected virtual void OnItemRemoved(BaseItem item, ItemRemovedEventArgs e)
        {
            if (this.ItemRemoved != null)
            {
                this.ItemRemoved(item, e);
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            this.ExKeyDown(e);
            base.OnKeyDown(e);
        }

        protected virtual bool OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            bool designMode = this.GetDesignMode();
            int num = FastReport.DevComponents.DotNetBar.WinApi.ToInt(wParam);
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
                bool flag2 = false;
                if ((parent != null) && (item != null))
                {
                    flag2 = item.IsAnyOnHandle(parent.Handle);
                }
                bool flag3 = ((popupControl == null) || ((parent == null) || (popupControl.Handle != parent.Handle))) ? flag2 : true;
                if (!flag2)
                {
                    Keys keyData = (Keys) NativeFunctions.MapVirtualKey((uint) ((int) wParam), 2);
                    keyData ??= ((Keys) num);
                    item.InternalKeyDown(new KeyEventArgs(keyData));
                }
                return (!flag3 ? !designMode : false);
            }
            if (this.MenuFocus && !designMode)
            {
                bool flag4 = true;
                Control parent = FromChildHandle(hWnd);
                if (parent != null)
                {
                    while (true)
                    {
                        if (parent.Parent == null)
                        {
                            if (((parent is MenuPanel) || ((parent is ItemControl) || ((parent is PopupContainer) || (parent is PopupContainerControl)))) && (parent.Handle != hWnd))
                            {
                                flag4 = false;
                            }
                            break;
                        }
                        parent = parent.Parent;
                    }
                }
                if (flag4)
                {
                    Keys keyData = (Keys) NativeFunctions.MapVirtualKey((uint) ((int) wParam), 2);
                    keyData ??= ((Keys) num);
                    this.ExKeyDown(new KeyEventArgs(keyData));
                    return !designMode;
                }
            }
            if (!this.IsParentFormActive)
            {
                return false;
            }
            if ((num < 0x70) && ((Control.ModifierKeys == Keys.None) && (((FastReport.DevComponents.DotNetBar.WinApi.ToInt(lParam) & 0x1000000000L) == 0L) && ((num != 0x2e) && (num != 0x2d)))))
            {
                return false;
            }
            int num2 = ((int) Control.ModifierKeys) | num;
            return (this.ProcessShortcut((eShortcut) num2) && !designMode);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            this.m_BaseItemContainer.InternalMouseDown(e);
            base.OnMouseDown(e);
        }

        protected virtual void OnMouseDragOverProcessed(int x, int y, DragEventArgs dragArgs)
        {
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            EventHandler eventMouseEnter = this.EventMouseEnter;
            if (eventMouseEnter != null)
            {
                eventMouseEnter(this, e);
            }
            base.OnMouseEnter(e);
        }

        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);
            this.m_BaseItemContainer.InternalMouseHover();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            this.m_BaseItemContainer.InternalMouseLeave();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            this.InternalMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (this.m_DragDropSupport && !this.m_UseNativeDragDrop)
            {
                this.MouseDragDrop(e.X, e.Y, null);
            }
            this.m_BaseItemContainer.InternalMouseUp(e);
        }

        protected virtual bool OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            false;

        protected override void OnPaint(PaintEventArgs e)
        {
            this.OnPaint(e, false);
            if (this.m_KeyTipsCanvas != null)
            {
                this.InvalidateKeyTipsCanvas();
                this.InvalidateKeyTipsDelayed();
            }
            base.OnPaint(e);
        }

        private void OnPaint(PaintEventArgs e, bool cashedPaint)
        {
            SmoothingMode smoothingMode = e.Graphics.SmoothingMode;
            TextRenderingHint textRenderingHint = e.Graphics.TextRenderingHint;
            if (this.BackColor.IsEmpty || (this.BackColor == Color.Transparent))
            {
                base.OnPaintBackground(e);
            }
            if (this.m_BackgroundStyle != null)
            {
                this.m_BackgroundStyle.SetColorScheme(this.GetColorScheme());
            }
            ItemPaintArgs itemPaintArgs = this.GetItemPaintArgs(e.Graphics);
            itemPaintArgs.PaintEventArgs = e;
            itemPaintArgs.ClipRectangle = e.ClipRectangle;
            if (this._CanAnimate)
            {
                itemPaintArgs.AnimationEnabled = true;
                itemPaintArgs.AnimationRequests = new List<AnimationRequest>();
            }
            if (this.m_FirstScrollPaint && (this.AutoScroll && (base.Controls.Count > 0)))
            {
                itemPaintArgs.ClipRectangle = Rectangle.Empty;
                this.m_FirstScrollPaint = false;
            }
            itemPaintArgs.CachedPaint = cashedPaint;
            this.PaintControl(itemPaintArgs);
            e.Graphics.SmoothingMode = smoothingMode;
            e.Graphics.TextRenderingHint = textRenderingHint;
            if (itemPaintArgs.AnimationEnabled && (itemPaintArgs.AnimationRequests.Count > 0))
            {
                AnimationRectangle rectangle = new AnimationRectangle(itemPaintArgs.AnimationRequests.ToArray(), AnimationEasing.EaseOutExpo, 500) {
                    AnimationUpdateControl = this
                };
                this._CanAnimate = false;
                rectangle.AnimationCompleted += new EventHandler(this.AnimationCompleted);
                rectangle.Start();
            }
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if ((base.Parent != null) && ((this.Images != null) || ((this.ImagesLarge != null) || (this.ImagesMedium != null))))
            {
                foreach (BaseItem item in this.m_BaseItemContainer.SubItems)
                {
                    foreach (BaseItem item2 in item.SubItems)
                    {
                        if (item2 is ImageItem)
                        {
                            ((ImageItem) item2).OnImageChanged();
                        }
                    }
                }
            }
            if (base.DesignMode)
            {
                this.m_BaseItemContainer.SetDesignMode(base.DesignMode);
            }
        }

        protected virtual void OnPopupItemRightClick(BaseItem item)
        {
        }

        protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e)
        {
            base.OnQueryContinueDrag(e);
            if ((this.m_DragDropSupport && this.m_DragInProgress) && ((this.m_DragLeft && (e.Action == DragAction.Drop)) || (e.Action == DragAction.Cancel)))
            {
                this.MouseDragDrop(-1, -1, null);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if ((base.Width != 0) && (base.Height != 0))
            {
                Form form = base.FindForm();
                if ((form == null) || (form.WindowState != FormWindowState.Minimized))
                {
                    this.m_BaseItemContainer.NeedRecalcSize = true;
                    this.RecalcSize();
                }
            }
        }

        protected virtual void OnSetFocusItem(BaseItem objFocusItem)
        {
        }

        protected virtual void OnShowKeyTipsChanged()
        {
            this.m_KeyTipsKeysStack = "";
            if (this.ShowKeyTips)
            {
                this.CreateKeyTipCanvas();
            }
            else
            {
                this.DestroyKeyTipCanvas();
            }
        }

        protected virtual bool OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            if (!this.GetDesignMode())
            {
                int num = FastReport.DevComponents.DotNetBar.WinApi.ToInt(wParam);
                if ((num == 0x12) && (Control.ModifierKeys == Keys.Alt))
                {
                    this.ClosePopups();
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
            if ((this.m_RegisteredPopups.Count == 0) || this.GetDesignMode())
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
                        else if (parent is MenuPanel)
                        {
                            flag = true;
                        }
                        else
                        {
                            while (true)
                            {
                                if (parent.Parent != null)
                                {
                                    parent = parent.Parent;
                                    if ((parent.GetType().FullName.IndexOf("DropDownHolder") < 0) && (!(parent is MenuPanel) && !(parent is PopupContainerControl)))
                                    {
                                        continue;
                                    }
                                    flag = true;
                                }
                                flag ??= item.IsAnyOnHandle(parent.Handle);
                                break;
                            }
                        }
                    }
                    if (!flag)
                    {
                        Control popupControl = item.PopupControl;
                        if ((popupControl != null) && (popupControl.Parent != null))
                        {
                            popupControl = popupControl.Parent;
                        }
                        if ((popupControl != null) && popupControl.Bounds.Contains(Control.MousePosition))
                        {
                            flag = true;
                        }
                    }
                    if (!flag && ((!item.Displayed || base.IsDisposed) || !item.DisplayRectangle.Contains(base.PointToClient(Control.MousePosition))))
                    {
                        if (item.PopupControl is IKeyTipsControl)
                        {
                            ((IKeyTipsControl) item.PopupControl).ShowKeyTips = false;
                        }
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

        protected virtual void OnVisualPropertyChanged()
        {
            if (this.GetDesignMode() || ((base.Parent != null) && ((base.Parent.Site != null) && base.Parent.Site.DesignMode)))
            {
                this.RecalcLayout();
            }
        }

        internal virtual void PaintContainerKeyTips(BaseItem container, BaseRenderer renderer, KeyTipsRendererEventArgs e)
        {
            foreach (BaseItem item in container.SubItems)
            {
                this.PaintItemKeyTip(item, renderer, e);
            }
            CaptionItemContainer container2 = container as CaptionItemContainer;
            if ((container2 != null) && ((container2.MoreItems != null) && container2.MoreItems.Visible))
            {
                this.PaintItemKeyTip(container2.MoreItems, renderer, e);
            }
        }

        protected virtual void PaintControl(ItemPaintArgs pa)
        {
            if ((this.m_BaseItemContainer != null) && !base.IsDisposed)
            {
                if (this.m_BaseItemContainer.NeedRecalcSize)
                {
                    this.RecalcSize();
                }
                if (!this.BackColor.IsEmpty && (this.BackColor != Color.Transparent))
                {
                    this.ClearBackground(pa);
                }
                if (this.m_AntiAlias)
                {
                    pa.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    pa.Graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                }
                this.PaintControlBackground(pa);
                Region clip = pa.Graphics.Clip;
                pa.Graphics.SetClip(this.GetPaintClipRectangle(), CombineMode.Intersect);
                this.PaintItemContainer(pa);
                pa.Graphics.Clip = clip;
                if (clip != null)
                {
                    clip.Dispose();
                }
                if ((this.m_BaseItemContainer.SubItems.Count == 0) && this.GetDesignMode())
                {
                    this.PaintDesignTimeEmptyHint(pa);
                }
            }
        }

        protected virtual void PaintControlBackground(ItemPaintArgs pa)
        {
            ElementStyle backgroundStyle = this.GetBackgroundStyle();
            if (backgroundStyle != null)
            {
                Rectangle paintControlBackgroundRectangle = this.GetPaintControlBackgroundRectangle();
                ElementStyleDisplay.Paint(new ElementStyleDisplayInfo(backgroundStyle, pa.Graphics, paintControlBackgroundRectangle));
            }
        }

        protected virtual void PaintDesignTimeEmptyHint(ItemPaintArgs pa)
        {
            string emptyContainerDesignTimeHint = this.m_EmptyContainerDesignTimeHint;
            Rectangle itemContainerRectangle = this.GetItemContainerRectangle();
            itemContainerRectangle.Inflate(-2, -2);
            if ((itemContainerRectangle.Width >= 0) && (itemContainerRectangle.Height >= 0))
            {
                StringFormat format = BarFunctions.CreateStringFormat();
                format.Alignment = StringAlignment.Center;
                format.LineAlignment = StringAlignment.Center;
                pa.Graphics.DrawString(emptyContainerDesignTimeHint, this.Font, SystemBrushes.ControlDark, itemContainerRectangle, format);
            }
        }

        protected virtual void PaintItemContainer(ItemPaintArgs pa)
        {
            this.m_BaseItemContainer.Paint(pa);
        }

        private void PaintItemKeyTip(BaseItem item, BaseRenderer renderer, KeyTipsRendererEventArgs e)
        {
            if (item.Visible && item.Displayed)
            {
                if (item.IsContainer)
                {
                    this.PaintContainerKeyTips(item, renderer, e);
                }
                if (((item.AccessKey != '\0') || (item.KeyTips != "")) && (((this.m_KeyTipsKeysStack == "") || item.KeyTips.StartsWith(this.m_KeyTipsKeysStack)) && ((item.KeyTips != "") || (this.m_KeyTipsKeysStack == ""))))
                {
                    e.KeyTip = (item.KeyTips == "") ? item.AccessKey.ToString().ToUpper() : item.KeyTips;
                    e.Bounds = this.GetKeyTipRectangle(e.Graphics, item, e.Font, e.KeyTip);
                    e.ReferenceObject = item;
                    renderer.DrawKeyTips(e);
                }
            }
        }

        protected virtual void PaintKeyTips(Graphics g)
        {
            if (this.m_ShowKeyTips)
            {
                BaseRenderer renderer = this.GetRenderer();
                this.PaintContainerKeyTips(this.m_BaseItemContainer, renderer, new KeyTipsRendererEventArgs(g, Rectangle.Empty, "", this.GetKeyTipFont(), null));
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

        protected override bool ProcessDialogKey(Keys keyData) => 
            this._ContainerControlProcessDialogKey && base.ProcessDialogKey(keyData);

        protected virtual bool ProcessItemMnemonicKey(BaseItem item)
        {
            switch (item)
            {
                case ((null) || (!item.Visible || !item.GetEnabled())):
                    return false;
                    break;
            }
            if (item is QatOverflowItem)
            {
                ((QatOverflowItem) item).Expanded = true;
            }
            else if ((((item is ButtonItem) && (item.ShowSubItems || ((ButtonItem) item).AutoExpandOnClick)) && (((item.SubItems.Count > 0) && (item.VisibleSubItems > 0)) || (((ButtonItem) item).PopupType == ePopupType.Container))) && !item.Expanded)
            {
                item.Expanded = true;
                PopupItem item2 = item as PopupItem;
                if ((item2.PopupType == ePopupType.Menu) && (item2.PopupControl is MenuPanel))
                {
                    ((MenuPanel) item2.PopupControl).SelectFirstItem();
                }
                if (this.m_BaseItemContainer is GenericItemContainer)
                {
                    this.m_BaseItemContainer.AutoExpand = true;
                }
            }
            else if (item is ComboBoxItem)
            {
                ((ComboBoxItem) item).ComboBoxEx.Focus();
                ((ComboBoxItem) item).ComboBoxEx.DroppedDown = true;
            }
            else if (item is TextBoxItem)
            {
                ((TextBoxItem) item).TextBox.Focus();
            }
            else if ((item is ControlContainerItem) && (((ControlContainerItem) item).Control != null))
            {
                ((ControlContainerItem) item).Control.Focus();
            }
            else if (item is GalleryContainer)
            {
                ((GalleryContainer) item).PopupGallery();
            }
            else
            {
                item.RaiseClick();
            }
            return true;
        }

        protected override bool ProcessMnemonic(char charCode) => 
            (!base.Visible || !this.ProcessMnemonicEx(charCode)) ? base.ProcessMnemonic(charCode) : true;

        protected virtual bool ProcessMnemonic(BaseItem container, char charCode)
        {
            BaseItem item = this.GetItemForMnemonic(container, charCode, true, true);
            return this.ProcessItemMnemonicKey(item);
        }

        public virtual bool ProcessMnemonicEx(char charCode) => 
            this.ProcessMnemonic(this.m_BaseItemContainer, charCode);

        private bool ProcessShortcut(eShortcut key)
        {
            if (!this.m_ShortcutsEnabled || !base.Enabled)
            {
                return false;
            }
            Form objA = base.FindForm();
            try
            {
                if (((objA == null) || (((!ReferenceEquals(objA, Form.ActiveForm) && (objA.MdiParent == null)) || ((objA.MdiParent != null) && !ReferenceEquals(objA.MdiParent.ActiveMdiChild, objA))) && !objA.IsMdiContainer)) || (((Form.ActiveForm != null) && Form.ActiveForm.Modal) && !ReferenceEquals(Form.ActiveForm, objA)))
                {
                    return false;
                }
            }
            catch (NullReferenceException)
            {
                return false;
            }
            bool flag = BarFunctions.ProcessItemsShortcuts(key, this.m_ShortcutTable);
            return (!this.m_DispatchShortcuts && flag);
        }

        public virtual void RecalcLayout()
        {
            MethodInvoker method = null;
            if (base.InvokeRequired)
            {
                if (method == null)
                {
                    method = () => this.RecalcLayout();
                }
                this.BeginInvoke(method);
            }
            else if (!this.m_BaseItemContainer.IsRecalculatingSize && !this.IsUpdateSuspended)
            {
                this.RecalcSize();
                base.Invalidate();
            }
        }

        protected virtual void RecalcSize()
        {
            if ((BarFunctions.IsHandleValid(this) && !this.IsUpdateSuspended) && !this.m_BaseItemContainer.IsRecalculatingSize)
            {
                Form form = base.FindForm();
                if ((form == null) || (form.WindowState != FormWindowState.Minimized))
                {
                    if (this.m_BaseItemContainer.NeedRecalcSize)
                    {
                        Rectangle itemContainerRectangle = this.GetItemContainerRectangle();
                        this.m_BaseItemContainer.SuspendLayout = true;
                        this.m_BaseItemContainer.IsRightToLeft = this.RightToLeft == RightToLeft.Yes;
                        this.m_BaseItemContainer.LeftInternal = itemContainerRectangle.X;
                        this.m_BaseItemContainer.TopInternal = itemContainerRectangle.Y;
                        this.m_BaseItemContainer.WidthInternal = itemContainerRectangle.Width;
                        this.m_BaseItemContainer.HeightInternal = itemContainerRectangle.Height;
                        this.m_BaseItemContainer.SuspendLayout = false;
                        this.m_BaseItemContainer.RecalcSize();
                        this.OnItemLayoutUpdated(EventArgs.Empty);
                    }
                    this.AutoSyncSize();
                }
            }
        }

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

        public void ReleaseFocus()
        {
            if (this.Focused && (this.m_LastFocusWindow != IntPtr.Zero))
            {
                Control control = FromChildHandle(this.m_LastFocusWindow);
                if (control == null)
                {
                    NativeFunctions.SetFocus(this.m_LastFocusWindow);
                }
                else
                {
                    control.Select();
                    if (!control.Focused)
                    {
                        NativeFunctions.SetFocus(this.m_LastFocusWindow);
                    }
                }
                this.m_LastFocusWindow = IntPtr.Zero;
                if (this.m_BaseItemContainer is GenericItemContainer)
                {
                    ((GenericItemContainer) this.m_BaseItemContainer).AutoExpand = false;
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle()
        {
            this.m_BackgroundStyle.StyleChanged -= new EventHandler(this.VisualPropertyChanged);
            this.m_BackgroundStyle = new ElementStyle();
            this.m_BackgroundStyle.StyleChanged += new EventHandler(this.VisualPropertyChanged);
            base.Invalidate();
        }

        protected void SetBaseItemContainer(BaseItem item)
        {
            this.m_BaseItemContainer = item;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void SetDesignMode(bool mode)
        {
            this.m_DesignModeInternal = mode;
            this.m_BaseItemContainer.SetDesignMode(mode);
        }

        public virtual void SetDesignTimeDefaults()
        {
        }

        internal void SetMenuFocus(bool focus)
        {
            this.m_MenuFocus = focus;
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

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColorScheme() => 
            this.m_ColorScheme.SchemeChanged;

        public unsafe void StartItemDrag(BaseItem item)
        {
            if (this.m_DragDropSupport)
            {
                CancelEventArgs e = new CancelEventArgs();
                this.OnBeforeItemDrag(item, e);
                if (!e.Cancel && (this.m_DragItem == null))
                {
                    this.m_DragItem = item;
                    Point point = base.PointToClient(Control.MousePosition);
                    Point* pointPtr1 = &point;
                    pointPtr1.X -= this.m_DragItem.LeftInternal;
                    Point* pointPtr2 = &point;
                    pointPtr2.Y -= this.m_DragItem.TopInternal;
                    if (point.IsEmpty)
                    {
                        point.Offset(1, 1);
                    }
                    this.m_DragItem.DragStartPoint = point;
                    if (!this.m_UseNativeDragDrop)
                    {
                        base.Capture = true;
                        Cursor.Current = (this.m_MoveCursor == null) ? Cursors.Hand : this.m_MoveCursor;
                        this.DragInProgress = true;
                    }
                    else
                    {
                        this.DragInProgress = true;
                        base.DoDragDrop(item, DragDropEffects.Link | DragDropEffects.Move | DragDropEffects.Copy | DragDropEffects.Scroll);
                    }
                }
            }
        }

        internal void UpdateKeyTipsCanvas()
        {
            if (this.m_KeyTipsCanvas != null)
            {
                this.m_KeyTipsCanvas.Refresh();
            }
        }

        private void VisualPropertyChanged(object sender, EventArgs e)
        {
            this.OnVisualPropertyChanged();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 7)
            {
                Control control = FromChildHandle(m.WParam);
                if ((control != null) && (!(control is Bar) && (!(control is MenuPanel) && (!(control is TextBoxX) && !(control is ComboBoxEx)))))
                {
                    Form objA = control.FindForm();
                    if (ReferenceEquals(objA, base.FindForm()))
                    {
                        this.m_LastFocusWindow = m.WParam;
                    }
                    else if (objA != null)
                    {
                        this.m_LastFocusWindow = m.WParam;
                    }
                }
            }
            else if (m.Msg == 0x46b)
            {
                if (this.m_DoDefaultActionItem != null)
                {
                    this.m_DoDefaultActionItem.DoAccesibleDefaultAction();
                    this.m_DoDefaultActionItem = null;
                }
            }
            else if (m.Msg == 0x31a)
            {
                this.RefreshThemes();
            }
            else if ((m.Msg == 0x11aL) && this._EnableGestureNotifyHandler)
            {
                FastReport.DevComponents.DotNetBar.Touch.WinApi.GESTURENOTIFYSTRUCT gesturenotifystruct = (FastReport.DevComponents.DotNetBar.Touch.WinApi.GESTURENOTIFYSTRUCT) Marshal.PtrToStructure(m.LParam, typeof(FastReport.DevComponents.DotNetBar.Touch.WinApi.GESTURENOTIFYSTRUCT));
                Point point = base.PointToClient(new Point(gesturenotifystruct.ptsLocation.x, gesturenotifystruct.ptsLocation.y));
                this.m_BaseItemContainer.InternalMouseMove(new MouseEventArgs(MouseButtons.None, 0, point.X, point.Y, 0));
                this.m_BaseItemContainer.InternalMouseDown(new MouseEventArgs(MouseButtons.Left, 0, point.X, point.Y, 0));
            }
            base.WndProc(ref m);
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

        [DefaultValue(false), Category("Run-time Behavior"), Browsable(true), Description("Indicates whether accelerator letters for buttons are underlined regardless of current Windows settings.")]
        public bool AlwaysDisplayKeyAccelerators
        {
            get => 
                this.m_AlwaysDisplayKeyAccelerators;
            set
            {
                if (this.m_AlwaysDisplayKeyAccelerators != value)
                {
                    this.m_AlwaysDisplayKeyAccelerators = value;
                    base.Invalidate();
                }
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

        [Browsable(false)]
        public bool DragInProgress
        {
            get => 
                this.m_DragInProgress;
            internal set
            {
                if (this.m_DragInProgress != value)
                {
                    this.m_DragInProgress = value;
                    this.OnDragInProgressChanged();
                }
            }
        }

        BaseItem IOwner.DragItem =>
            this.m_DragItem;

        [Description("ImageList for images used on Items. Images specified here will always be used on menu-items and are by default used on all Bars."), Category("Data"), DefaultValue((string) null), Browsable(true)]
        public virtual ImageList Images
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

        [Category("Data"), Browsable(true), DefaultValue((string) null), Description("ImageList for medium-sized images used on Items.")]
        public virtual ImageList ImagesMedium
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

        [Browsable(true), Category("Data"), DefaultValue((string) null), Description("ImageList for large-sized images used on Items.")]
        public virtual ImageList ImagesLarge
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

        [Description("Indicates whether Tooltips are shown on Bars and menus."), DefaultValue(true), Category("Run-time Behavior"), Browsable(true)]
        public bool ShowToolTips
        {
            get => 
                this.m_ShowToolTips;
            set => 
                this.m_ShowToolTips = value;
        }

        [Description("Indicates whether item shortcut is displayed in Tooltips."), Category("Run-time Behavior"), Browsable(true), DefaultValue(false)]
        public virtual bool ShowShortcutKeysInToolTips
        {
            get => 
                this.m_ShowShortcutKeysInToolTips;
            set => 
                this.m_ShowShortcutKeysInToolTips = value;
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

        [Category("Behavior"), Description("Gets or sets whether hooks are used for internal DotNetBar system functionality. Using hooks is recommended only if DotNetBar is used in hybrid environments like Visual Studio designers or IE."), Browsable(false), DefaultValue(false)]
        public bool UseHook
        {
            get => 
                this.m_UseHook;
            set => 
                this.m_UseHook = value;
        }

        bool IOwnerMenuSupport.ShowPopupShadow =>
            true;

        eMenuDropShadow IOwnerMenuSupport.MenuDropShadow
        {
            get => 
                eMenuDropShadow.Hide;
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

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool HasMenuFocus =>
            this.MenuFocus;

        internal virtual bool MenuFocus
        {
            get => 
                this.m_MenuFocus;
            set
            {
                if (this.m_MenuFocus != value)
                {
                    this.SetMenuFocus(value);
                    if (this.m_MenuFocus)
                    {
                        switch (this.m_BaseItemContainer)
                        {
                            case (GenericItemContainer _):
                                ((GenericItemContainer) this.m_BaseItemContainer).SetSystemFocus();
                                break;

                            case (RibbonStripContainerItem _):
                                ((RibbonStripContainerItem) this.m_BaseItemContainer).SetSystemFocus();
                                break;
                        }
                        this.SetupActiveWindowTimer();
                    }
                    else
                    {
                        this.ReleaseActiveWindowTimer();
                        if (this.m_BaseItemContainer is GenericItemContainer)
                        {
                            ((GenericItemContainer) this.m_BaseItemContainer).AutoExpand = false;
                            ((GenericItemContainer) this.m_BaseItemContainer).ReleaseSystemFocus();
                            ((GenericItemContainer) this.m_BaseItemContainer).ContainerLostFocus(false);
                        }
                        else if (this.m_BaseItemContainer is RibbonStripContainerItem)
                        {
                            ((RibbonStripContainerItem) this.m_BaseItemContainer).AutoExpand = false;
                            ((RibbonStripContainerItem) this.m_BaseItemContainer).ReleaseSystemFocus();
                            ((RibbonStripContainerItem) this.m_BaseItemContainer).ContainerLostFocus(false);
                        }
                    }
                    this.Refresh();
                }
            }
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Control LastFocusControl =>
            (!this.Focused || !(this.m_LastFocusWindow != IntPtr.Zero)) ? null : FromChildHandle(this.m_LastFocusWindow);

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
            this.m_RegisteredPopups.Count > 0;

        protected bool IsParentFormActive
        {
            get
            {
                Form objA = base.FindForm();
                return ((objA != null) ? (!objA.IsMdiChild ? ReferenceEquals(objA, Form.ActiveForm) : ((objA.MdiParent != null) ? ReferenceEquals(objA.MdiParent.ActiveMdiChild, objA) : false)) : false);
            }
        }

        [Browsable(false), DefaultValue(false)]
        public bool EnableGestureNotifyHandler
        {
            get => 
                this._EnableGestureNotifyHandler;
            set => 
                this._EnableGestureNotifyHandler = value;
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

        [DefaultValue(false), Browsable(false)]
        public bool ContainerControlProcessDialogKey
        {
            get => 
                this._ContainerControlProcessDialogKey;
            set => 
                this._ContainerControlProcessDialogKey = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool ShortcutsEnabled
        {
            get => 
                this.m_ShortcutsEnabled;
            set => 
                this.m_ShortcutsEnabled = value;
        }

        BaseItem IAccessibilitySupport.DoDefaultActionItem
        {
            get => 
                this.m_DoDefaultActionItem;
            set => 
                this.m_DoDefaultActionItem = value;
        }

        [DefaultValue(false), Category("Layout"), DevCoBrowsable(true), Description("Indicates whether control height is set automatically."), Browsable(true)]
        public override bool AutoSize
        {
            get => 
                this.m_AutoSize;
            set
            {
                this.m_AutoSize = value;
                this.OnAutoSizeChanged();
            }
        }

        protected virtual string EmptyContainerDesignTimeHint
        {
            get => 
                this.m_EmptyContainerDesignTimeHint;
            set => 
                this.m_EmptyContainerDesignTimeHint = value;
        }

        [Category("Style"), DevCoBrowsable(true), Browsable(true), Description("Gets or sets bar background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackgroundStyle =>
            this.m_BackgroundStyle;

        [Category("Behavior"), DefaultValue(false), Description("Indicates whether shortucts handled by items are dispatched to the next handler or control."), Browsable(true)]
        public bool DispatchShortcuts
        {
            get => 
                this.m_DispatchShortcuts;
            set => 
                this.m_DispatchShortcuts = value;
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
                    this.Refresh();
                }
            }
        }

        [Browsable(true), Description("Gets or sets whether anti-aliasing is used while painting."), Category("Appearance"), DefaultValue(true)]
        public bool AntiAlias
        {
            get => 
                this.m_AntiAlias;
            set
            {
                if (this.m_AntiAlias != value)
                {
                    this.m_AntiAlias = value;
                    base.Invalidate();
                }
            }
        }

        protected bool IsThemed =>
            this.m_ThemeAware && ((this.m_BaseItemContainer.EffectiveStyle != eDotNetBarStyle.Office2000) && (BarFunctions.ThemedOS && Themes.ThemesActive));

        [Browsable(true), Category("Appearance"), Description("Gets or sets whether gray-scale algorithm is used to create automatic gray-scale images."), DefaultValue(true)]
        public bool DisabledImagesGrayScale
        {
            get => 
                this.m_DisabledImagesGrayScale;
            set => 
                this.m_DisabledImagesGrayScale = value;
        }

        [Description("Specifies whether SideBar is drawn using Themes when running on OS that supports themes like Windows XP."), Category("Appearance"), Browsable(false), DefaultValue(false)]
        public virtual bool ThemeAware
        {
            get => 
                this.m_ThemeAware;
            set
            {
                this.m_ThemeAware = value;
                this.m_BaseItemContainer.ThemeAware = value;
                if (this.GetDesignMode())
                {
                    this.Refresh();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public bool DesignerSelection
        {
            get => 
                this.m_DesignerSelection;
            set
            {
                if (this.m_DesignerSelection != value)
                {
                    this.m_DesignerSelection = value;
                    this.Refresh();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool ShowKeyTips
        {
            get => 
                this.m_ShowKeyTips;
            set
            {
                if (this.m_ShowKeyTips != value)
                {
                    this.m_ShowKeyTips = value;
                    this.OnShowKeyTipsChanged();
                }
            }
        }

        string IKeyTipsControl.KeyTipsKeysStack
        {
            get => 
                this.m_KeyTipsKeysStack;
            set
            {
                this.m_KeyTipsKeysStack = value;
                if ((this.m_KeyTipsCanvas != null) && (this.m_KeyTipsCanvas.Parent != null))
                {
                    this.m_KeyTipsCanvas.Parent.Invalidate(true);
                }
            }
        }

        [Category("Appearance"), DefaultValue((string) null), Description("Indicates font that is used to display Key Tips (accelerator keys) when they are displayed."), Browsable(true)]
        public virtual Font KeyTipsFont
        {
            get => 
                this.m_KeyTipsFont;
            set => 
                this.m_KeyTipsFont = value;
        }

        internal bool AnimateNextPaintRequest
        {
            get => 
                this._AnimateNextPaintRequest;
            set => 
                this._AnimateNextPaintRequest = value;
        }

        internal virtual bool IsGlassEnabled =>
            !this.GetDesignMode() ? FastReport.DevComponents.DotNetBar.WinApi.IsGlassEnabled : false;

        [DefaultValue(1), Browsable(false)]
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

        [DefaultValue((string) null), Browsable(false)]
        public BaseRenderer Renderer
        {
            get => 
                this.m_Renderer;
            set => 
                this.m_Renderer = value;
        }

        protected virtual bool NeedsTopLevelKeyTipCanvasParent =>
            false;

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether mouse over fade effect is enabled"), Browsable(true)]
        public bool FadeEffect
        {
            get => 
                this.m_FadeEffect;
            set => 
                this.m_FadeEffect = value;
        }

        internal bool IsFadeEnabled =>
            !base.DesignMode && (BarFunctions.IsOffice2007Style(this.m_BaseItemContainer.EffectiveStyle) && ((!this.m_FadeEffect || !NativeFunctions.IsTerminalSession()) && (!TextDrawing.UseTextRenderer && ((this.m_BaseItemContainer.EffectiveStyle != eDotNetBarStyle.Office2010) && (!StyleManager.IsMetro(this.m_BaseItemContainer.EffectiveStyle) && this.m_FadeEffect)))));

        [Browsable(false)]
        public bool IsUpdateSuspended =>
            this.m_UpdateSuspendCount > 0;

        IBarItemDesigner IBarDesignerServices.Designer
        {
            get => 
                this.m_BarDesigner;
            set => 
                this.m_BarDesigner = value;
        }

        [DefaultValue(0), DevCoBrowsable(true), Category("Behavior"), Browsable(true), Description("Specifies the Image size that will be used by items on this bar.")]
        public virtual eBarImageSize ImageSize
        {
            get => 
                this.m_ImageSize;
            set
            {
                this.m_ImageSize = value;
                if (this.m_BaseItemContainer is ImageItem)
                {
                    ((ImageItem) this.m_BaseItemContainer).RefreshImageSize();
                }
                this.RecalcLayout();
            }
        }

        [Browsable(false), DefaultValue(false), Category("Behavior"), Description("Gets or sets whether external ButtonItem object is accepted in drag and drop operation.")]
        public virtual bool AllowExternalDrop
        {
            get => 
                this.m_AllowExternalDrop;
            set => 
                this.m_AllowExternalDrop = value;
        }

        [Browsable(false), Description("Specifies whether native .NET Drag and Drop is used by control to perform drag and drop operations."), DefaultValue(false), Category("Behavior")]
        public virtual bool UseNativeDragDrop
        {
            get => 
                this.m_UseNativeDragDrop;
            set => 
                this.m_UseNativeDragDrop = value;
        }

        [Description("Indicates whether internal automatic drag & drop support is enabled"), Browsable(false), DefaultValue(false), Category("Behavior")]
        public virtual bool DragDropSupport
        {
            get => 
                this.m_DragDropSupport;
            set => 
                this.m_DragDropSupport = value;
        }

        public delegate void ItemRemovedEventHandler(object sender, ItemRemovedEventArgs e);
    }
}

