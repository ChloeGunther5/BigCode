namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxItem(false)]
    public abstract class BarBaseControl : Control, IOwner, IOwnerMenuSupport, IMessageHandlerClient, IOwnerItemEvents, IThemeCache, IOwnerLocalize, IBarDesignerServices, IRenderingSupport, IAccessibilitySupport
    {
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
        private EventHandler ApplicationActivate;
        private EventHandler ApplicationDeactivate;
        private HandlerMessageEventHandler ApplicationMouseDown;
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
        private Cursor m_CopyCursor;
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
        private ItemStyle m_BackgroundStyle = new ItemStyle();
        private bool m_DesignModeInternal;
        private IBarItemDesigner m_BarDesigner;
        private BaseItem m_DoDefaultActionItem;
        private bool m_AntiAlias;
        private Hook m_Hook;
        private ArrayList m_RegisteredPopups = new ArrayList();
        private bool m_DisabledImagesGrayScale = true;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode = eRenderMode.Global;
        private EventHandler ItemLayoutUpdated;

        internal event EventHandler ApplicationActivate
        {
            add
            {
                EventHandler applicationActivate = this.ApplicationActivate;
                while (true)
                {
                    EventHandler comparand = applicationActivate;
                    EventHandler handler3 = comparand + value;
                    applicationActivate = Interlocked.CompareExchange<EventHandler>(ref this.ApplicationActivate, handler3, comparand);
                    if (ReferenceEquals(applicationActivate, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler applicationActivate = this.ApplicationActivate;
                while (true)
                {
                    EventHandler comparand = applicationActivate;
                    EventHandler handler3 = comparand - value;
                    applicationActivate = Interlocked.CompareExchange<EventHandler>(ref this.ApplicationActivate, handler3, comparand);
                    if (ReferenceEquals(applicationActivate, comparand))
                    {
                        return;
                    }
                }
            }
        }

        internal event EventHandler ApplicationDeactivate
        {
            add
            {
                EventHandler applicationDeactivate = this.ApplicationDeactivate;
                while (true)
                {
                    EventHandler comparand = applicationDeactivate;
                    EventHandler handler3 = comparand + value;
                    applicationDeactivate = Interlocked.CompareExchange<EventHandler>(ref this.ApplicationDeactivate, handler3, comparand);
                    if (ReferenceEquals(applicationDeactivate, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler applicationDeactivate = this.ApplicationDeactivate;
                while (true)
                {
                    EventHandler comparand = applicationDeactivate;
                    EventHandler handler3 = comparand - value;
                    applicationDeactivate = Interlocked.CompareExchange<EventHandler>(ref this.ApplicationDeactivate, handler3, comparand);
                    if (ReferenceEquals(applicationDeactivate, comparand))
                    {
                        return;
                    }
                }
            }
        }

        internal event HandlerMessageEventHandler ApplicationMouseDown
        {
            add
            {
                HandlerMessageEventHandler applicationMouseDown = this.ApplicationMouseDown;
                while (true)
                {
                    HandlerMessageEventHandler comparand = applicationMouseDown;
                    HandlerMessageEventHandler handler3 = comparand + value;
                    applicationMouseDown = Interlocked.CompareExchange<HandlerMessageEventHandler>(ref this.ApplicationMouseDown, handler3, comparand);
                    if (ReferenceEquals(applicationMouseDown, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                HandlerMessageEventHandler applicationMouseDown = this.ApplicationMouseDown;
                while (true)
                {
                    HandlerMessageEventHandler comparand = applicationMouseDown;
                    HandlerMessageEventHandler handler3 = comparand - value;
                    applicationMouseDown = Interlocked.CompareExchange<HandlerMessageEventHandler>(ref this.ApplicationMouseDown, handler3, comparand);
                    if (ReferenceEquals(applicationMouseDown, comparand))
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

        public BarBaseControl()
        {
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
            try
            {
                this.m_MoveCursor = new Cursor(typeof(DotNetBarManager), "DRAGMOVE.CUR");
                this.m_CopyCursor = new Cursor(typeof(DotNetBarManager), "DRAGCOPY.CUR");
                this.m_NACursor = new Cursor(typeof(DotNetBarManager), "DRAGNONE.CUR");
            }
            catch (Exception)
            {
                this.m_MoveCursor = null;
                this.m_CopyCursor = null;
                this.m_NACursor = null;
            }
            this.m_ColorScheme = new FastReport.DevComponents.DotNetBar.ColorScheme(eDotNetBarStyle.Office2003);
            this.m_BackgroundStyle.BackColor1.Color = SystemColors.Control;
            this.m_BackgroundStyle.VisualPropertyChanged += new EventHandler(this.VisualPropertyChanged);
            base.IsAccessible = true;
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

        private void ClosePopups()
        {
            foreach (PopupItem item in new ArrayList(this.m_RegisteredPopups))
            {
                item.ClosePopup();
            }
        }

        protected override AccessibleObject CreateAccessibilityInstance() => 
            new BarBaseControlAccessibleObject(this);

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

        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.m_ClickTimer != null))
            {
                this.m_ClickTimer.Stop();
                this.m_ClickTimer.Dispose();
                this.m_ClickTimer = null;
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

        internal void ExKeyDown(KeyEventArgs e)
        {
            this.m_BaseItemContainer.InternalKeyDown(e);
        }

        bool IMessageHandlerClient.OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            int num = WinApi.ToInt(wParam);
            if ((this.m_RegisteredPopups.Count <= 0) || (((BaseItem) this.m_RegisteredPopups[this.m_RegisteredPopups.Count - 1]).Parent != null))
            {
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
                Keys keyData = (Keys) NativeFunctions.MapVirtualKey((uint) ((int) wParam), 2);
                keyData ??= ((Keys) num);
                item.InternalKeyDown(new KeyEventArgs(keyData));
            }
            return !flag2;
        }

        bool IMessageHandlerClient.OnMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
        {
            if (this.ApplicationMouseDown != null)
            {
                this.ApplicationMouseDown(this, new HandlerMessageEventArgs(hWnd, wParam, lParam));
            }
            if (this.m_RegisteredPopups.Count == 0)
            {
                return false;
            }
            int num = this.m_RegisteredPopups.Count - 1;
            while (true)
            {
                if (num >= 0)
                {
                    PopupItem item = this.m_RegisteredPopups[num] as PopupItem;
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
                        item.ClosePopup();
                        if (this.m_RegisteredPopups.Count != 0)
                        {
                            num--;
                            continue;
                        }
                    }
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
            false;

        bool IMessageHandlerClient.OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam)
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

        bool IMessageHandlerClient.OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam) => 
            false;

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
            if (this.ApplicationActivate != null)
            {
                this.ApplicationActivate(this, new EventArgs());
            }
        }

        void IOwner.OnApplicationDeactivate()
        {
            this.ClosePopups();
            if (this.ApplicationDeactivate != null)
            {
                this.ApplicationDeactivate(this, new EventArgs());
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

        void IOwner.StartItemDrag(BaseItem item)
        {
            if (this.m_DragDropSupport && (this.m_DragItem == null))
            {
                this.m_DragItem = item;
                if (!this.m_UseNativeDragDrop)
                {
                    base.Capture = true;
                    Cursor.Current = (this.m_MoveCursor == null) ? Cursors.Hand : this.m_MoveCursor;
                    this.m_DragInProgress = true;
                }
                else
                {
                    this.m_DragInProgress = true;
                    base.DoDragDrop(item, DragDropEffects.Move | DragDropEffects.Copy | DragDropEffects.Scroll);
                    if (this.m_DragInProgress)
                    {
                        this.MouseDragDrop(-1, -1, null);
                    }
                }
            }
        }

        void IOwnerItemEvents.InvokeCheckedChanged(ButtonItem item, EventArgs e)
        {
            if (this.ButtonCheckedChanged != null)
            {
                this.ButtonCheckedChanged(item, e);
            }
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
            if (this.ItemAdded != null)
            {
                this.ItemAdded(item, e);
            }
        }

        void IOwnerItemEvents.InvokeItemClick(BaseItem objItem)
        {
            if (this.ItemClick != null)
            {
                this.ItemClick(objItem, new EventArgs());
            }
        }

        void IOwnerItemEvents.InvokeItemDoubleClick(BaseItem objItem, MouseEventArgs e)
        {
            this.OnItemDoubleClick(objItem, e);
        }

        void IOwnerItemEvents.InvokeItemRemoved(BaseItem item, BaseItem parent)
        {
            if (this.ItemRemoved != null)
            {
                this.ItemRemoved(item, new ItemRemovedEventArgs(parent));
            }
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
                if (this.GetDesignMode())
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
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public BaseItem GetBaseItemContainer() => 
            this.m_BaseItemContainer;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public FastReport.DevComponents.DotNetBar.ColorScheme GetColorScheme()
        {
            if (BarFunctions.IsOffice2007Style(this.m_BaseItemContainer.EffectiveStyle))
            {
                Office2007Renderer renderer = this.GetRenderer() as Office2007Renderer;
                if ((renderer != null) && (renderer.ColorTable.LegacyColors != null))
                {
                    return renderer.ColorTable.LegacyColors;
                }
            }
            return this.m_ColorScheme;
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
            if (this.m_BackgroundStyle == null)
            {
                return base.ClientRectangle;
            }
            Rectangle clientRectangle = base.ClientRectangle;
            if (this.m_BackgroundStyle.Border == eBorderType.SingleLine)
            {
                if (this.m_BackgroundStyle.BorderSide == FastReport.DevComponents.DotNetBar.eBorderSide.All)
                {
                    clientRectangle.Inflate(-1, -1);
                }
                else
                {
                    if ((this.m_BackgroundStyle.BorderSide & FastReport.DevComponents.DotNetBar.eBorderSide.Left) != FastReport.DevComponents.DotNetBar.eBorderSide.None)
                    {
                        Rectangle* rectanglePtr1 = &clientRectangle;
                        rectanglePtr1.X++;
                    }
                    if ((this.m_BackgroundStyle.BorderSide & FastReport.DevComponents.DotNetBar.eBorderSide.Right) != FastReport.DevComponents.DotNetBar.eBorderSide.None)
                    {
                        Rectangle* rectanglePtr2 = &clientRectangle;
                        rectanglePtr2.Width--;
                    }
                    if ((this.m_BackgroundStyle.BorderSide & FastReport.DevComponents.DotNetBar.eBorderSide.Top) != FastReport.DevComponents.DotNetBar.eBorderSide.None)
                    {
                        Rectangle* rectanglePtr3 = &clientRectangle;
                        rectanglePtr3.Y++;
                    }
                    if ((this.m_BackgroundStyle.BorderSide & FastReport.DevComponents.DotNetBar.eBorderSide.Bottom) != FastReport.DevComponents.DotNetBar.eBorderSide.None)
                    {
                        Rectangle* rectanglePtr4 = &clientRectangle;
                        rectanglePtr4.Height--;
                    }
                }
            }
            else if (this.m_BackgroundStyle.Border != eBorderType.None)
            {
                if (this.m_BackgroundStyle.BorderSide == FastReport.DevComponents.DotNetBar.eBorderSide.All)
                {
                    clientRectangle.Inflate(-2, -2);
                }
                else
                {
                    if ((this.m_BackgroundStyle.BorderSide & FastReport.DevComponents.DotNetBar.eBorderSide.Left) != FastReport.DevComponents.DotNetBar.eBorderSide.None)
                    {
                        Rectangle* rectanglePtr5 = &clientRectangle;
                        rectanglePtr5.X += 2;
                    }
                    if ((this.m_BackgroundStyle.BorderSide & FastReport.DevComponents.DotNetBar.eBorderSide.Right) != FastReport.DevComponents.DotNetBar.eBorderSide.None)
                    {
                        Rectangle* rectanglePtr6 = &clientRectangle;
                        rectanglePtr6.Width -= 2;
                    }
                    if ((this.m_BackgroundStyle.BorderSide & FastReport.DevComponents.DotNetBar.eBorderSide.Top) != FastReport.DevComponents.DotNetBar.eBorderSide.None)
                    {
                        Rectangle* rectanglePtr7 = &clientRectangle;
                        rectanglePtr7.Y += 2;
                    }
                    if ((this.m_BackgroundStyle.BorderSide & FastReport.DevComponents.DotNetBar.eBorderSide.Bottom) != FastReport.DevComponents.DotNetBar.eBorderSide.None)
                    {
                        Rectangle* rectanglePtr8 = &clientRectangle;
                        rectanglePtr8.Height -= 2;
                    }
                }
            }
            return clientRectangle;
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
                                object containerControl = parent.ContainerControl;
                                parent.Refresh();
                            }
                            this.m_DesignTimeProvider.InsertItemAt(dragItem, this.m_InsertPosition, this.m_InsertBefore);
                            this.m_DesignTimeProvider = null;
                            ((IOwner) this).InvokeUserCustomize(dragItem, new EventArgs());
                        }
                    }
                }
                this.m_DesignTimeProvider = null;
                this.m_DragInProgress = false;
                this.m_ExternalDragInProgress = false;
                if (!this.m_UseNativeDragDrop)
                {
                    Cursor.Current = Cursors.Default;
                }
                base.Capture = false;
                if (dragItem != null)
                {
                    dragItem._IgnoreClick = true;
                }
                this.m_BaseItemContainer.InternalMouseUp(new MouseEventArgs(MouseButtons.Left, 0, x, y, 0));
                if (dragItem != null)
                {
                    dragItem._IgnoreClick = false;
                }
                this.m_DragItem = null;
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
                    foreach (SideBarPanelItem item2 in this.m_BaseItemContainer.SubItems)
                    {
                        if (item2.Visible)
                        {
                            InsertPosition insertPosition = ((IDesignTimeProvider) item2).GetInsertPosition(pScreen, dragItem);
                            if (insertPosition != null)
                            {
                                if (insertPosition.TargetProvider == null)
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
                                break;
                            }
                            if (!this.m_UseNativeDragDrop)
                            {
                                Cursor.Current = (this.m_NACursor == null) ? Cursors.No : this.m_NACursor;
                                continue;
                            }
                            if (dragArgs != null)
                            {
                                dragArgs.Effect = DragDropEffects.None;
                            }
                        }
                    }
                }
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

        protected override void OnClick(EventArgs e)
        {
            this.m_BaseItemContainer.InternalClick(Control.MouseButtons, Control.MousePosition);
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

        protected override void OnDragLeave(EventArgs e)
        {
            if (this.m_DragDropSupport)
            {
                if (this.m_DragInProgress || this.m_ExternalDragInProgress)
                {
                    this.MouseDragOver(-1, -1, null);
                }
                this.m_DragLeft = true;
                this.m_ExternalDragInProgress = false;
            }
            base.OnDragLeave(e);
        }

        protected override void OnDragOver(DragEventArgs e)
        {
            if (this.m_DragDropSupport && (this.m_DragInProgress || this.m_ExternalDragInProgress))
            {
                Point point = base.PointToClient(new Point(e.X, e.Y));
                this.MouseDragOver(point.X, point.Y, e);
                this.m_DragLeft = false;
            }
            base.OnDragOver(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (!this.m_FilterInstalled && !base.DesignMode)
            {
                MessageHandler.RegisterMessageClient(this);
                this.m_FilterInstalled = true;
            }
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

        protected override void OnKeyDown(KeyEventArgs e)
        {
            this.ExKeyDown(e);
            base.OnKeyDown(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            this.m_BaseItemContainer.InternalMouseDown(e);
            base.OnMouseDown(e);
        }

        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);
            this.m_BaseItemContainer.InternalMouseHover();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (this.Cursor != Cursors.Arrow)
            {
                this.Cursor = Cursors.Arrow;
            }
            this.m_BaseItemContainer.InternalMouseLeave();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!this.m_DragDropSupport || !this.m_DragInProgress)
            {
                this.m_BaseItemContainer.InternalMouseMove(e);
            }
            else if (!this.m_UseNativeDragDrop)
            {
                this.MouseDragOver(e.X, e.Y, null);
            }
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

        protected override void OnPaint(PaintEventArgs e)
        {
            if ((this.m_BaseItemContainer != null) && !base.IsDisposed)
            {
                ItemPaintArgs pa = new ItemPaintArgs(this, this, e.Graphics, this.GetColorScheme()) {
                    Renderer = this.GetRenderer()
                };
                if (this.m_AntiAlias)
                {
                    pa.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    pa.Graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                }
                this.PaintControlBackground(pa);
                pa.Graphics.SetClip(this.GetItemContainerRectangle());
                this.PaintItemContainer(pa);
                pa.Graphics.ResetClip();
                if ((this.m_BaseItemContainer.SubItems.Count == 0) && this.GetDesignMode())
                {
                    this.PaintDesignTimeEmptyHint(pa);
                }
                this.PaintContentOnTop(pa);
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

        protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e)
        {
            if ((this.m_DragDropSupport && this.m_DragInProgress) && ((this.m_DragLeft && (e.Action == DragAction.Drop)) || (e.Action == DragAction.Cancel)))
            {
                this.MouseDragDrop(-1, -1, null);
            }
            base.OnQueryContinueDrag(e);
        }

        protected virtual void OnSetFocusItem(BaseItem objFocusItem)
        {
        }

        protected virtual void PaintContentOnTop(ItemPaintArgs pa)
        {
        }

        protected virtual void PaintControlBackground(ItemPaintArgs pa)
        {
            if (this.m_BackgroundStyle != null)
            {
                this.m_BackgroundStyle.ApplyColorScheme(pa.Colors);
                this.m_BackgroundStyle.Paint(pa.Graphics, base.ClientRectangle);
            }
        }

        protected virtual void PaintDesignTimeEmptyHint(ItemPaintArgs pa)
        {
            string emptyContainerDesignTimeHint = this.m_EmptyContainerDesignTimeHint;
            Rectangle itemContainerRectangle = this.GetItemContainerRectangle();
            itemContainerRectangle.Inflate(-2, -2);
            if ((itemContainerRectangle.Width >= 0) && (itemContainerRectangle.Height >= 0))
            {
                TextDrawing.DrawString(pa.Graphics, emptyContainerDesignTimeHint, this.Font, SystemColors.ControlDark, itemContainerRectangle, eTextFormat.WordBreak | eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter);
            }
        }

        protected virtual void PaintItemContainer(ItemPaintArgs pa)
        {
            this.m_BaseItemContainer.Paint(pa);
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
            bool flag = BarFunctions.ProcessItemsShortcuts(key, this.m_ShortcutTable);
            return (!this.m_DispatchShortcuts && flag);
        }

        public virtual void RecalcLayout()
        {
            if (!this.m_BaseItemContainer.IsRecalculatingSize)
            {
                this.RecalcSize();
                base.Invalidate();
            }
        }

        protected virtual void RecalcSize()
        {
            if (!this.m_BaseItemContainer.IsRecalculatingSize)
            {
                Rectangle itemContainerRectangle = this.GetItemContainerRectangle();
                this.m_BaseItemContainer.IsRightToLeft = this.RightToLeft == RightToLeft.Yes;
                this.m_BaseItemContainer.LeftInternal = itemContainerRectangle.X;
                this.m_BaseItemContainer.TopInternal = itemContainerRectangle.Y;
                this.m_BaseItemContainer.WidthInternal = itemContainerRectangle.Width;
                this.m_BaseItemContainer.HeightInternal = itemContainerRectangle.Height;
                this.m_BaseItemContainer.RecalcSize();
                this.OnItemLayoutUpdated(EventArgs.Empty);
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

        public void ResetBackgroundStyle()
        {
            this.m_BackgroundStyle.VisualPropertyChanged -= new EventHandler(this.VisualPropertyChanged);
            this.m_BackgroundStyle = new ItemStyle();
            this.m_BackgroundStyle.VisualPropertyChanged += new EventHandler(this.VisualPropertyChanged);
        }

        protected void SetBaseItemContainer(BaseItem item)
        {
            this.m_BaseItemContainer = item;
        }

        internal void SetDesignMode(bool mode)
        {
            this.m_DesignModeInternal = mode;
            this.m_BaseItemContainer.SetDesignMode(mode);
        }

        public virtual void SetDesignTimeDefaults()
        {
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColorScheme() => 
            this.m_ColorScheme.SchemeChanged;

        private void VisualPropertyChanged(object sender, EventArgs e)
        {
            if (this.m_BackgroundStyle != null)
            {
                this.m_BackgroundStyle.ApplyColorScheme(this.ColorScheme);
            }
            if (this.GetDesignMode())
            {
                this.Refresh();
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x31a)
            {
                this.RefreshThemes();
            }
            else if ((m.Msg == 0x46b) && (this.m_DoDefaultActionItem != null))
            {
                this.m_DoDefaultActionItem.DoAccesibleDefaultAction();
                this.m_DoDefaultActionItem = null;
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

        bool IOwner.AlwaysDisplayKeyAccelerators
        {
            get => 
                false;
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
            this.m_DragInProgress;

        BaseItem IOwner.DragItem =>
            this.m_DragItem;

        [DefaultValue((string) null), Description("ImageList for images used on Items. Images specified here will always be used on menu-items and are by default used on all Bars."), Browsable(true), Category("Data")]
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

        [Category("Data"), Browsable(true), Description("ImageList for medium-sized images used on Items."), DefaultValue((string) null)]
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

        [Browsable(true), Description("ImageList for large-sized images used on Items."), Category("Data"), DefaultValue((string) null)]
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

        [DefaultValue(true), Browsable(true), Category("Run-time Behavior"), Description("Indicates whether Tooltips are shown on Bars and menus.")]
        public bool ShowToolTips
        {
            get => 
                this.m_ShowToolTips;
            set => 
                this.m_ShowToolTips = value;
        }

        [Description("Indicates whether item shortcut is displayed in Tooltips."), Browsable(true), DefaultValue(false), Category("Run-time Behavior")]
        public bool ShowShortcutKeysInToolTips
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

        bool IOwnerMenuSupport.ShowPopupShadow =>
            false;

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

        bool IMessageHandlerClient.IsModal
        {
            get
            {
                Form form = base.FindForm();
                return ((form != null) && form.Modal);
            }
        }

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

        BaseItem IAccessibilitySupport.DoDefaultActionItem
        {
            get => 
                this.m_DoDefaultActionItem;
            set => 
                this.m_DoDefaultActionItem = value;
        }

        protected virtual string EmptyContainerDesignTimeHint
        {
            get => 
                this.m_EmptyContainerDesignTimeHint;
            set => 
                this.m_EmptyContainerDesignTimeHint = value;
        }

        [DevCoBrowsable(true), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Style"), Description("Gets or sets bar background style.")]
        public ItemStyle BackgroundStyle =>
            this.m_BackgroundStyle;

        [Description("Indicates whether shortucts handled by items are dispatched to the next handler or control."), Browsable(true), DefaultValue(false), Category("Behavior")]
        public bool DispatchShortcuts
        {
            get => 
                this.m_DispatchShortcuts;
            set => 
                this.m_DispatchShortcuts = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(false), Category("Appearance"), Description("Gets or sets Bar Color Scheme.")]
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

        protected bool IsThemed =>
            this.m_ThemeAware && ((this.m_BaseItemContainer.EffectiveStyle != eDotNetBarStyle.Office2000) && (BarFunctions.ThemedOS && Themes.ThemesActive));

        [DefaultValue(true), Browsable(true), Description("Gets or sets whether gray-scale algorithm is used to create automatic gray-scale images."), Category("Appearance")]
        public bool DisabledImagesGrayScale
        {
            get => 
                this.m_DisabledImagesGrayScale;
            set => 
                this.m_DisabledImagesGrayScale = value;
        }

        [Description("Specifies whether SideBar is drawn using Themes when running on OS that supports themes like Windows XP."), Browsable(true), DevCoBrowsable(true), DefaultValue(false), Category("Appearance")]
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

        [DefaultValue(false), Category("Appearance"), Description("Gets or sets whether anti-aliasing is used while painting."), Browsable(true)]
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

        IBarItemDesigner IBarDesignerServices.Designer
        {
            get => 
                this.m_BarDesigner;
            set => 
                this.m_BarDesigner = value;
        }

        public delegate void ItemRemovedEventHandler(object sender, ItemRemovedEventArgs e);
    }
}

