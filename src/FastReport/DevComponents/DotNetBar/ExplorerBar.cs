namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;
    using System.Xml;

    [ToolboxItem(true), ComVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.ExplorerBarDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class ExplorerBar : Control, IOwnerItemEvents, IOwner, IThemeCache, IMessageHandlerClient, IOwnerMenuSupport, ISupportInitialize, IBarDesignerServices, ICustomSerialization, IAccessibilitySupport
    {
        private const string INFO_EMPTYEXPLORERBAR = "Right-click and choose Add New Group or use Groups collection to create new groups.";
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
        private OptionGroupChangingEventHandler OptionGroupChanging;
        private EventHandler ToolTipShowing;
        private SerializeItemEventHandler SerializeItem;
        private SerializeItemEventHandler DeserializeItem;
        private ExplorerBarContainerItem m_ItemContainer;
        private System.Windows.Forms.Timer m_ClickTimer;
        private BaseItem m_ClickRepeatItem;
        private BaseItem m_ExpandedItem;
        private BaseItem m_FocusItem;
        private ImageList m_ImageList;
        private ImageList m_ImageListMedium;
        private ImageList m_ImageListLarge;
        private bool m_ShowToolTips = true;
        private bool m_ShowShortcutKeysInToolTips;
        private Hashtable m_ShortcutTable = new Hashtable();
        private eBorderType m_BorderStyle;
        private ExplorerBarGroupItem m_DelayedExpandedPanel;
        private BaseItem m_DragItem;
        private bool m_DragInProgress;
        private Cursor m_MoveCursor;
        private Cursor m_CopyCursor;
        private Cursor m_NACursor;
        private IDesignTimeProvider m_DesignTimeProvider;
        private int m_InsertPosition;
        private bool m_InsertBefore;
        private bool m_AllowUserCustomize = true;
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
        private VScrollBar m_ScrollBar;
        private int m_Margin = 4;
        private ItemStyleMapper m_BackgroundStyle;
        private ElementStyle m_BackStyle = new ElementStyle();
        private eExplorerBarStockStyle m_StockStyle = eExplorerBarStockStyle.Custom;
        private bool m_AnimationEnabled = true;
        private int m_AnimationTime = 100;
        private bool m_DispatchShortcuts;
        private bool m_FilterInstalled;
        private bool m_MenuEventSupport;
        private bool m_VisualPropertyChanged;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private bool m_AntiAlias = true;
        private IBarItemDesigner m_BarDesigner;
        private bool m_SuspendLayout;
        private Image m_GroupButtonExpandNormal;
        private Image m_GroupButtonExpandHot;
        private Image m_GroupButtonExpandPressed;
        private Image m_GroupButtonCollapseNormal;
        private Image m_GroupButtonCollapseHot;
        private Image m_GroupButtonCollapsePressed;
        private BaseItem m_DoDefaultActionItem;
        private bool m_DesignerSelection;
        private EventHandler ItemLayoutUpdated;
        private bool m_DisabledImagesGrayScale = true;
        private Hook m_Hook;
        private ArrayList m_RegisteredPopups = new ArrayList();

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

        public event SerializeItemEventHandler DeserializeItem
        {
            add
            {
                SerializeItemEventHandler deserializeItem = this.DeserializeItem;
                while (true)
                {
                    SerializeItemEventHandler comparand = deserializeItem;
                    SerializeItemEventHandler handler3 = comparand + value;
                    deserializeItem = Interlocked.CompareExchange<SerializeItemEventHandler>(ref this.DeserializeItem, handler3, comparand);
                    if (ReferenceEquals(deserializeItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SerializeItemEventHandler deserializeItem = this.DeserializeItem;
                while (true)
                {
                    SerializeItemEventHandler comparand = deserializeItem;
                    SerializeItemEventHandler handler3 = comparand - value;
                    deserializeItem = Interlocked.CompareExchange<SerializeItemEventHandler>(ref this.DeserializeItem, handler3, comparand);
                    if (ReferenceEquals(deserializeItem, comparand))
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

        public event SerializeItemEventHandler SerializeItem
        {
            add
            {
                SerializeItemEventHandler serializeItem = this.SerializeItem;
                while (true)
                {
                    SerializeItemEventHandler comparand = serializeItem;
                    SerializeItemEventHandler handler3 = comparand + value;
                    serializeItem = Interlocked.CompareExchange<SerializeItemEventHandler>(ref this.SerializeItem, handler3, comparand);
                    if (ReferenceEquals(serializeItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SerializeItemEventHandler serializeItem = this.SerializeItem;
                while (true)
                {
                    SerializeItemEventHandler comparand = serializeItem;
                    SerializeItemEventHandler handler3 = comparand - value;
                    serializeItem = Interlocked.CompareExchange<SerializeItemEventHandler>(ref this.SerializeItem, handler3, comparand);
                    if (ReferenceEquals(serializeItem, comparand))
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

        public ExplorerBar()
        {
            if (!ColorFunctions.ColorsLoaded)
            {
                NativeFunctions.RefreshSettings();
                NativeFunctions.OnDisplayChange();
                ColorFunctions.LoadColors();
            }
            this.m_ColorScheme = new FastReport.DevComponents.DotNetBar.ColorScheme(eDotNetBarStyle.Office2003);
            this.m_ItemContainer = new ExplorerBarContainerItem();
            this.m_ItemContainer.GlobalItem = false;
            this.m_ItemContainer.ContainerControl = this;
            this.m_ItemContainer.Stretch = false;
            this.m_ItemContainer.Displayed = true;
            this.m_ItemContainer.SetOwner(this);
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.ContainerControl, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            base.TabStop = true;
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
            this.ApplyDefaultSettings();
            this.m_BackStyle.StyleChanged += new EventHandler(this.VisualPropertyChanged);
            base.AccessibleRole = AccessibleRole.ToolBar;
            this.m_BackgroundStyle = new ItemStyleMapper(this.m_BackStyle);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ApplyDefaultSettings()
        {
            FastReport.DevComponents.DotNetBar.ColorScheme colorScheme = this.ColorScheme;
            this.m_BackStyle.BackColorSchemePart = eColorSchemePart.ExplorerBarBackground;
            this.m_BackStyle.BackColor2SchemePart = eColorSchemePart.ExplorerBarBackground2;
            this.m_BackStyle.BackColorGradientAngle = colorScheme.ExplorerBarBackgroundGradientAngle;
            this.m_BackStyle.SetColorScheme(colorScheme);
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

        internal void ContainerSizeChanged()
        {
            if (this.m_ItemContainer.HeightInternal > base.ClientRectangle.Height)
            {
                this.CreateScrollBar();
                if (this.m_BorderStyle == eBorderType.None)
                {
                    this.m_ItemContainer.LeftInternal = this.m_Margin;
                    this.m_ItemContainer.TopInternal = this.m_Margin;
                    this.m_ItemContainer.WidthInternal = (base.Width - this.m_ScrollBar.Width) - (this.m_Margin * 2);
                    this.m_ItemContainer.HeightInternal = base.Height - this.m_Margin;
                }
                else
                {
                    this.m_ItemContainer.LeftInternal = this.m_Margin;
                    this.m_ItemContainer.TopInternal = this.m_Margin;
                    this.m_ItemContainer.WidthInternal = ((base.Width - 4) - this.m_ScrollBar.Width) - (this.m_Margin * 2);
                    this.m_ItemContainer.HeightInternal = (base.Height - this.m_Margin) - 2;
                }
                this.m_ItemContainer.RecalcSize();
                this.CreateScrollBar();
                this.m_ItemContainer.TopInternal = -this.m_ScrollBar.Value + this.m_Margin;
            }
            else if (this.m_ScrollBar != null)
            {
                base.Controls.Remove(this.m_ScrollBar);
                this.m_ScrollBar.Dispose();
                this.m_ScrollBar = null;
                if (this.m_BorderStyle == eBorderType.None)
                {
                    this.m_ItemContainer.LeftInternal = this.m_Margin;
                    this.m_ItemContainer.TopInternal = this.m_Margin;
                    this.m_ItemContainer.WidthInternal = base.Width - (this.m_Margin * 2);
                    this.m_ItemContainer.HeightInternal = base.Height - this.m_Margin;
                }
                else
                {
                    this.m_ItemContainer.LeftInternal = this.m_Margin;
                    this.m_ItemContainer.TopInternal = this.m_Margin;
                    this.m_ItemContainer.WidthInternal = (base.Width - 4) - (this.m_Margin * 2);
                    this.m_ItemContainer.HeightInternal = (base.Height - this.m_Margin) - 2;
                }
                this.m_ItemContainer.RecalcSize();
            }
        }

        protected override AccessibleObject CreateAccessibilityInstance() => 
            new ExplorerBarAccessibleObject(this);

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

        private void CreateScrollBar()
        {
            if (this.m_ScrollBar == null)
            {
                this.m_ScrollBar = new VScrollBar();
                this.m_ScrollBar.Width = SystemInformation.VerticalScrollBarWidth;
                this.m_ScrollBar.Dock = DockStyle.Right;
                this.m_ScrollBar.Visible = true;
                base.Controls.Add(this.m_ScrollBar);
                this.m_ScrollBar.Scroll += new ScrollEventHandler(this.ScrollBarValueChanged);
                this.m_ScrollBar.Site = null;
            }
            this.m_ScrollBar.Maximum = this.m_ItemContainer.HeightInternal;
            this.m_ScrollBar.LargeChange = base.Height / 2;
            this.m_ScrollBar.SmallChange = this.m_ScrollBar.LargeChange / 5;
            int num = ((this.m_ItemContainer.HeightInternal - base.Height) + this.m_ScrollBar.LargeChange) + this.m_ScrollBar.SmallChange;
            if ((this.m_ScrollBar.SmallChange > 0) && (Math.Ceiling((double) (((float) num) / ((float) this.m_ScrollBar.SmallChange))) > (num / this.m_ScrollBar.SmallChange)))
            {
                num = ((int) Math.Ceiling((double) (((float) num) / ((float) this.m_ScrollBar.SmallChange)))) * this.m_ScrollBar.SmallChange;
            }
            if (this.m_ScrollBar.Maximum != num)
            {
                this.m_ScrollBar.Maximum = num;
            }
        }

        internal void Deserialize(XmlElement xmlThisBar)
        {
            ItemSerializationContext context = new ItemSerializationContext {
                Serializer = this,
                HasDeserializeItemHandlers = ((ICustomSerialization) this).HasDeserializeItemHandlers,
                HasSerializeItemHandlers = ((ICustomSerialization) this).HasSerializeItemHandlers
            };
            this.m_ShortcutTable.Clear();
            base.Name = xmlThisBar.GetAttribute("name");
            base.Size = new Size(XmlConvert.ToInt32(xmlThisBar.GetAttribute("width")), XmlConvert.ToInt32(xmlThisBar.GetAttribute("height")));
            this.m_AnimationEnabled = !xmlThisBar.HasAttribute("animate") || XmlConvert.ToBoolean(xmlThisBar.GetAttribute("animate"));
            if (xmlThisBar.HasAttribute("fontname"))
            {
                string attribute = xmlThisBar.GetAttribute("fontname");
                float emSize = XmlConvert.ToSingle(xmlThisBar.GetAttribute("fontemsize"));
                FontStyle style = (FontStyle) XmlConvert.ToInt32(xmlThisBar.GetAttribute("fontstyle"));
                try
                {
                    this.Font = new Font(attribute, emSize, style);
                }
                catch (Exception)
                {
                    this.Font = SystemFonts.DefaultFont;
                }
            }
            foreach (XmlElement element in xmlThisBar.ChildNodes)
            {
                string name = element.Name;
                if (name != null)
                {
                    if (name != "items")
                    {
                        if (name != "backstyle")
                        {
                            continue;
                        }
                        this.DeserializeElementStyle(this.m_BackStyle, element);
                        this.m_VisualPropertyChanged = true;
                        continue;
                    }
                    foreach (XmlElement element2 in element.ChildNodes)
                    {
                        BaseItem item = BarFunctions.CreateItemFromXml(element2);
                        this.m_ItemContainer.SubItems.Add(item);
                        context.ItemXmlElement = element2;
                        item.Deserialize(context);
                    }
                }
            }
        }

        private void DeserializeElementStyle(ElementStyle style, XmlElement xmlElement)
        {
            ElementSerializer.Deserialize(style, xmlElement);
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
                if (this.m_ItemContainer != null)
                {
                    this.m_ItemContainer.Dispose();
                }
                this.m_ItemContainer = null;
                this.DisposeCursor(ref this.m_MoveCursor);
                this.DisposeCursor(ref this.m_CopyCursor);
                this.DisposeCursor(ref this.m_NACursor);
            }
            if (BarUtilities.DisposeItemImages && !base.DesignMode)
            {
                BarUtilities.DisposeImage(ref this.m_GroupButtonCollapseHot);
                BarUtilities.DisposeImage(ref this.m_GroupButtonCollapseNormal);
                BarUtilities.DisposeImage(ref this.m_GroupButtonCollapsePressed);
                BarUtilities.DisposeImage(ref this.m_GroupButtonExpandHot);
                BarUtilities.DisposeImage(ref this.m_GroupButtonExpandNormal);
                BarUtilities.DisposeImage(ref this.m_GroupButtonExpandPressed);
            }
            base.Dispose(disposing);
        }

        private void DisposeCursor(ref Cursor cursor)
        {
            if (cursor != null)
            {
                cursor.Dispose();
                cursor = null;
            }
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
            if (this.m_ThemeButton != null)
            {
                this.m_ThemeButton.Dispose();
                this.m_ThemeButton = null;
            }
        }

        public void EnsureVisible(BaseItem item)
        {
            if ((item != null) && (item.ContainerControl == this))
            {
                if (item.Parent is ExplorerBarGroupItem)
                {
                    if (!item.Parent.Visible)
                    {
                        return;
                    }
                    item.Parent.Expanded ??= true;
                }
                if ((this.m_ScrollBar != null) && this.m_ScrollBar.Visible)
                {
                    Rectangle clientRectangle = base.ClientRectangle;
                    Rectangle displayRectangle = item.DisplayRectangle;
                    if (item is ExplorerBarGroupItem)
                    {
                        displayRectangle = ((ExplorerBarGroupItem) item).PanelRect;
                        displayRectangle.Y = item.TopInternal;
                    }
                    if (!clientRectangle.Contains(displayRectangle))
                    {
                        int num = 0;
                        if (displayRectangle.Top >= 0)
                        {
                            num = ((Math.Abs(this.m_ItemContainer.TopInternal) + displayRectangle.Bottom) - clientRectangle.Height) + this.m_Margin;
                        }
                        else
                        {
                            num = (this.m_ScrollBar.Value + displayRectangle.Top) - this.m_Margin;
                            if (num < 0)
                            {
                                num = 0;
                            }
                        }
                        this.m_ScrollBar.Value = num;
                        this.UpdateScrollValue(this.m_ScrollBar.Value);
                    }
                }
            }
        }

        internal void ExKeyDown(KeyEventArgs e)
        {
            this.m_ItemContainer.InternalKeyDown(e);
        }

        void ICustomSerialization.InvokeDeserializeItem(SerializeItemEventArgs e)
        {
            if (this.DeserializeItem != null)
            {
                this.DeserializeItem(this, e);
            }
        }

        void ICustomSerialization.InvokeSerializeItem(SerializeItemEventArgs e)
        {
            if (this.SerializeItem != null)
            {
                this.SerializeItem(this, e);
            }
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
            if (!base.DesignMode)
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
            if (base.DesignMode && this.Groups.Contains(objFocusItem))
            {
                foreach (BaseItem item in this.Groups)
                {
                    BaseItem.CollapseSubItems(item);
                }
            }
            this.m_FocusItem = objFocusItem;
            if (this.m_FocusItem != null)
            {
                this.m_FocusItem.OnGotFocus();
            }
            if (!base.DesignMode)
            {
                this.EnsureVisible(this.m_FocusItem);
            }
        }

        void IOwner.StartItemDrag(BaseItem item)
        {
            if (this.m_DragItem == null)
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
                if (base.DesignMode)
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

        private void FireOnImageChanged(ImageItem item)
        {
            if (item != null)
            {
                item.OnImageChanged();
                foreach (BaseItem item2 in item.SubItems)
                {
                    this.FireOnImageChanged(item2 as ImageItem);
                }
            }
        }

        public BaseItem GetItem(string ItemName)
        {
            BaseItem subItemByName = BarFunctions.GetSubItemByName(this.m_ItemContainer, ItemName);
            return ((subItemByName == null) ? null : subItemByName);
        }

        public ArrayList GetItems(string ItemName)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByName(this.m_ItemContainer, ItemName, list);
            return list;
        }

        public ArrayList GetItems(string ItemName, System.Type itemType)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByNameAndType(this.m_ItemContainer, ItemName, list, itemType);
            return list;
        }

        public ArrayList GetItems(string ItemName, System.Type itemType, bool useGlobalName)
        {
            ArrayList list = new ArrayList(15);
            BarFunctions.GetSubItemsByNameAndType(this.m_ItemContainer, ItemName, list, itemType, useGlobalName);
            return list;
        }

        private BaseRenderer GetRenderer() => 
            GlobalManager.Renderer;

        private eExplorerBarStockStyle GetSpecialStyle(eExplorerBarStockStyle style)
        {
            eExplorerBarStockStyle custom = eExplorerBarStockStyle.Custom;
            switch (style)
            {
                case eExplorerBarStockStyle.Blue:
                    custom = eExplorerBarStockStyle.BlueSpecial;
                    break;

                case eExplorerBarStockStyle.BlueSpecial:
                case eExplorerBarStockStyle.OliveGreenSpecial:
                case eExplorerBarStockStyle.SilverSpecial:
                    custom = style;
                    break;

                case eExplorerBarStockStyle.OliveGreen:
                    custom = eExplorerBarStockStyle.OliveGreenSpecial;
                    break;

                case eExplorerBarStockStyle.Silver:
                    custom = eExplorerBarStockStyle.SilverSpecial;
                    break;

                default:
                    break;
            }
            return custom;
        }

        public BaseItem HitTest(int clientX, int clientY)
        {
            BaseItem item = null;
            foreach (BaseItem item2 in this.m_ItemContainer.SubItems)
            {
                Rectangle displayRectangle = item2.DisplayRectangle;
                if (displayRectangle.Contains(clientX, clientY))
                {
                    item = item2;
                    foreach (BaseItem item3 in item2.SubItems)
                    {
                        Rectangle rectangle2 = item3.DisplayRectangle;
                        if (rectangle2.Contains(clientX, clientY))
                        {
                            item = item3;
                            break;
                        }
                    }
                }
            }
            return item;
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

        private bool IsStyleSpecial(eExplorerBarStockStyle style) => 
            (style == eExplorerBarStockStyle.BlueSpecial) || ((style == eExplorerBarStockStyle.OliveGreenSpecial) || (style == eExplorerBarStockStyle.SilverSpecial));

        public void LoadDefinition(string FileName)
        {
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(FileName);
            this.LoadDefinition(xmlDoc);
            this.Refresh();
        }

        internal void LoadDefinition(XmlDocument xmlDoc)
        {
            if (xmlDoc.FirstChild.Name != "ExplorerBar")
            {
                throw new InvalidOperationException("XML Format not recognized");
            }
            this.m_ItemContainer.SubItems.Clear();
            this.Deserialize(xmlDoc.FirstChild as XmlElement);
            IOwner owner = this;
            if (owner != null)
            {
                owner.AddShortcutsFromItem(this.m_ItemContainer);
            }
            ((IOwner) this).InvokeDefinitionLoaded(this, new EventArgs());
            this.RecalcSize();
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

        private void MouseDragDrop(int x, int y, DragEventArgs dragArgs)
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
                this.m_ItemContainer.InternalMouseUp(new MouseEventArgs(MouseButtons.Left, 0, x, y, 0));
                if (dragItem != null)
                {
                    dragItem._IgnoreClick = false;
                }
                this.m_DragItem = null;
                this.RecalcLayout();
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
                    foreach (ExplorerBarGroupItem item2 in this.m_ItemContainer.SubItems)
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
            if (this.m_ItemContainer != null)
            {
                this.m_ItemContainer.UpdateBindings();
            }
        }

        protected override void OnClick(EventArgs e)
        {
            this.m_ItemContainer.InternalClick(Control.MouseButtons, Control.MousePosition);
            base.OnClick(e);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            this.m_ItemContainer.InternalDoubleClick(Control.MouseButtons, Control.MousePosition);
            base.OnDoubleClick(e);
        }

        protected override void OnDragDrop(DragEventArgs e)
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
            base.OnDragDrop(e);
        }

        protected override void OnDragEnter(DragEventArgs e)
        {
            base.OnDragEnter(e);
            if (!this.m_DragInProgress && this.m_AllowExternalDrop)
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
            if (this.m_DragInProgress || this.m_ExternalDragInProgress)
            {
                this.MouseDragOver(-1, -1, null);
            }
            this.m_DragLeft = true;
            this.m_ExternalDragInProgress = false;
            base.OnDragLeave(e);
        }

        protected override void OnDragOver(DragEventArgs e)
        {
            if (this.m_DragInProgress || this.m_ExternalDragInProgress)
            {
                Point point = base.PointToClient(new Point(e.X, e.Y));
                this.MouseDragOver(point.X, point.Y, e);
                this.m_DragLeft = false;
            }
            base.OnDragOver(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            if (this.m_ItemContainer != null)
            {
                this.m_ItemContainer.FocusNextItem();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (base.DesignMode)
            {
                this.SetDesignMode();
            }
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

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            ((IOwner) this).SetFocusItem(null);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            this.m_ItemContainer.InternalMouseDown(e);
            base.OnMouseDown(e);
        }

        protected override void OnMouseHover(EventArgs e)
        {
            base.OnMouseHover(e);
            this.m_ItemContainer.InternalMouseHover();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (this.Cursor != Cursors.Arrow)
            {
                this.Cursor = Cursors.Arrow;
            }
            this.m_ItemContainer.InternalMouseLeave();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!this.m_DragInProgress)
            {
                this.m_ItemContainer.InternalMouseMove(e);
            }
            else if (!this.m_UseNativeDragDrop)
            {
                this.MouseDragOver(e.X, e.Y, null);
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (!this.m_UseNativeDragDrop)
            {
                this.MouseDragDrop(e.X, e.Y, null);
            }
            this.m_ItemContainer.InternalMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (this.m_ScrollBar != null)
            {
                int num = (Math.Abs(e.Delta) / 120) * this.m_ScrollBar.SmallChange;
                if (e.Delta < 0)
                {
                    int maximum = this.m_ScrollBar.Value + num;
                    if (maximum > this.m_ScrollBar.Maximum)
                    {
                        maximum = this.m_ScrollBar.Maximum;
                    }
                    this.m_ScrollBar.Value = maximum;
                }
                else
                {
                    int num3 = this.m_ScrollBar.Value - num;
                    if (num3 < 0)
                    {
                        num3 = 0;
                    }
                    this.m_ScrollBar.Value = num3;
                }
                this.UpdateScrollValue(this.m_ScrollBar.Value);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if ((this.m_ItemContainer != null) && (!base.IsDisposed && !this.m_SuspendLayout))
            {
                using (SolidBrush brush = new SolidBrush(Color.White))
                {
                    e.Graphics.FillRectangle(brush, this.DisplayRectangle);
                }
                Graphics g = e.Graphics;
                SmoothingMode smoothingMode = g.SmoothingMode;
                TextRenderingHint textRenderingHint = g.TextRenderingHint;
                if (this.m_AntiAlias)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                }
                g.PageUnit = GraphicsUnit.Pixel;
                Rectangle clientRectangle = base.ClientRectangle;
                FastReport.DevComponents.DotNetBar.ColorScheme colorScheme = this.ColorScheme;
                if (this.m_VisualPropertyChanged)
                {
                    this.m_BackStyle.SetColorScheme(colorScheme);
                    this.m_VisualPropertyChanged = false;
                }
                Rectangle bounds = clientRectangle;
                bounds.Inflate(1, 1);
                ElementStyleDisplay.Paint(new ElementStyleDisplayInfo(this.m_BackStyle, g, bounds));
                if (this.m_BorderStyle == eBorderType.SingleLine)
                {
                    clientRectangle.Inflate(-1, -1);
                }
                else if (this.m_BorderStyle != eBorderType.None)
                {
                    clientRectangle.Inflate(-2, -2);
                }
                if (this.IsTransparentBackground)
                {
                    base.OnPaintBackground(e);
                }
                Region clip = e.Graphics.Clip;
                e.Graphics.SetClip(clientRectangle);
                ItemPaintArgs p = new ItemPaintArgs(this, this, e.Graphics, colorScheme) {
                    Renderer = this.GetRenderer(),
                    DesignerSelection = this.m_DesignerSelection,
                    GlassEnabled = !base.DesignMode && WinApi.IsGlassEnabled
                };
                this.m_ItemContainer.Paint(p);
                if (clip != null)
                {
                    e.Graphics.SetClip(clip, CombineMode.Replace);
                }
                else
                {
                    e.Graphics.ResetClip();
                }
                clip.Dispose();
                if ((this.m_ItemContainer.SubItems.Count == 0) && base.DesignMode)
                {
                    Rectangle rectangle3 = base.ClientRectangle;
                    clientRectangle.Inflate(-2, -2);
                    Font font = new Font(this.Font.FontFamily, 7f);
                    TextDrawing.DrawString(g, "Right-click and choose Add New Group or use Groups collection to create new groups.", font, SystemColors.ControlText, rectangle3, eTextFormat.WordBreak | eTextFormat.VerticalCenter | eTextFormat.HorizontalCenter);
                    font.Dispose();
                }
                g.SmoothingMode = smoothingMode;
                g.TextRenderingHint = textRenderingHint;
            }
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (this.m_DelayedExpandedPanel != null)
            {
                if (this.m_ItemContainer.SubItems.Contains(this.m_DelayedExpandedPanel))
                {
                    this.m_DelayedExpandedPanel.Expanded = true;
                }
                this.m_DelayedExpandedPanel = null;
            }
            if ((this.Images != null) || ((((IOwner) this).ImagesLarge != null) || (((IOwner) this).ImagesMedium != null)))
            {
                foreach (ExplorerBarGroupItem item in this.m_ItemContainer.SubItems)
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
            this.RecalcLayout();
        }

        protected override void OnQueryContinueDrag(QueryContinueDragEventArgs e)
        {
            if (this.m_DragInProgress && ((this.m_DragLeft && (e.Action == DragAction.Drop)) || (e.Action == DragAction.Cancel)))
            {
                this.MouseDragDrop(-1, -1, null);
            }
            base.OnQueryContinueDrag(e);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if ((base.Width != 0) && (base.Height != 0))
            {
                this.RecalcSize();
            }
        }

        protected override void OnSystemColorsChanged(EventArgs e)
        {
            base.OnSystemColorsChanged(e);
            Application.DoEvents();
            this.RefreshThemes();
            this.ColorScheme.Refresh(null, true);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (base.Visible)
            {
                this.SyncGroupColors();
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

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (this.Focused)
            {
                if (keyData == Keys.Down)
                {
                    if (this.m_ItemContainer != null)
                    {
                        this.m_ItemContainer.FocusNextItem();
                    }
                    if (((IOwner) this).GetFocusItem() != null)
                    {
                        return true;
                    }
                }
                else if (keyData == Keys.Up)
                {
                    if (this.m_ItemContainer != null)
                    {
                        this.m_ItemContainer.FocusPreviousItem();
                    }
                    if (((IOwner) this).GetFocusItem() != null)
                    {
                        return true;
                    }
                }
                else if ((keyData == Keys.Enter) && (((IOwner) this).GetFocusItem() != null))
                {
                    BaseItem focusItem = ((IOwner) this).GetFocusItem();
                    if (focusItem is ExplorerBarGroupItem)
                    {
                        focusItem.Expanded = !focusItem.Expanded;
                    }
                    else
                    {
                        focusItem.RaiseClick();
                    }
                    return true;
                }
            }
            return base.ProcessDialogKey(keyData);
        }

        private bool ProcessShortcut(eShortcut key)
        {
            bool flag = BarFunctions.ProcessItemsShortcuts(key, this.m_ShortcutTable);
            return (!this.m_DispatchShortcuts && flag);
        }

        public void RecalcLayout()
        {
            if (!this.m_SuspendLayout)
            {
                this.RecalcSize();
                this.Refresh();
            }
        }

        protected virtual void RecalcSize()
        {
            if (!this.m_SuspendLayout && BarFunctions.IsHandleValid(this))
            {
                if (this.RightToLeft == RightToLeft.Yes)
                {
                    this.m_ItemContainer.IsRightToLeft = this.RightToLeft == RightToLeft.Yes;
                }
                if (this.m_BorderStyle == eBorderType.None)
                {
                    this.m_ItemContainer.LeftInternal = this.m_Margin;
                    this.m_ItemContainer.TopInternal = this.m_Margin;
                    this.m_ItemContainer.WidthInternal = base.Width - (this.m_Margin * 2);
                    this.m_ItemContainer.HeightInternal = base.Height - this.m_Margin;
                }
                else
                {
                    this.m_ItemContainer.LeftInternal = this.m_Margin;
                    this.m_ItemContainer.TopInternal = this.m_Margin;
                    this.m_ItemContainer.WidthInternal = (base.Width - 4) - (this.m_Margin * 2);
                    this.m_ItemContainer.HeightInternal = (base.Height - this.m_Margin) - 2;
                }
                this.m_ItemContainer.RecalcSize();
                if ((this.m_ItemContainer.HeightInternal > base.ClientRectangle.Height) || ((this.m_ItemContainer.HeightInternal <= base.ClientRectangle.Height) && (this.m_ScrollBar != null)))
                {
                    this.ContainerSizeChanged();
                }
                this.OnItemLayoutUpdated(EventArgs.Empty);
            }
        }

        private void RefreshThemes()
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
            if (this.m_ThemeExplorerBar != null)
            {
                this.m_ThemeExplorerBar.Dispose();
                this.m_ThemeExplorerBar = new ThemeExplorerBar(this);
            }
            if (this.m_ThemeProgress != null)
            {
                this.m_ThemeProgress.Dispose();
                this.m_ThemeProgress = new ThemeProgress(this);
            }
            if (this.m_ThemeButton != null)
            {
                this.m_ThemeButton.Dispose();
                this.m_ThemeButton = new ThemeButton(this);
            }
            this.SyncGroupColors();
        }

        public void ResetColorScheme()
        {
            this.m_ColorScheme = new FastReport.DevComponents.DotNetBar.ColorScheme(eDotNetBarStyle.Office2003);
        }

        public void SaveDefinition(string FileName)
        {
            XmlDocument xmlDoc = new XmlDocument();
            this.SaveDefinition(xmlDoc);
            xmlDoc.Save(FileName);
        }

        internal void SaveDefinition(XmlDocument xmlDoc)
        {
            XmlElement newChild = xmlDoc.CreateElement("ExplorerBar");
            xmlDoc.AppendChild(newChild);
            this.Serialize(newChild);
        }

        private void ScrollBarValueChanged(object sender, ScrollEventArgs e)
        {
            this.UpdateScrollValue(e.NewValue);
        }

        internal void Serialize(XmlElement xmlThisBar)
        {
            ItemSerializationContext context = new ItemSerializationContext {
                Serializer = this,
                HasDeserializeItemHandlers = ((ICustomSerialization) this).HasDeserializeItemHandlers,
                HasSerializeItemHandlers = ((ICustomSerialization) this).HasSerializeItemHandlers
            };
            xmlThisBar.SetAttribute("name", base.Name);
            if ((this.Font != null) && ((this.Font.Name != SystemInformation.MenuFont.Name) || ((this.Font.Size != SystemInformation.MenuFont.Size) || (this.Font.Style != SystemInformation.MenuFont.Style))))
            {
                xmlThisBar.SetAttribute("fontname", this.Font.Name);
                xmlThisBar.SetAttribute("fontemsize", XmlConvert.ToString(this.Font.Size));
                xmlThisBar.SetAttribute("fontstyle", XmlConvert.ToString((int) this.Font.Style));
            }
            xmlThisBar.SetAttribute("width", XmlConvert.ToString(base.Width));
            xmlThisBar.SetAttribute("height", XmlConvert.ToString(base.Height));
            if (!this.m_AnimationEnabled)
            {
                xmlThisBar.SetAttribute("animate", XmlConvert.ToString(this.m_AnimationEnabled));
            }
            XmlElement newChild = xmlThisBar.OwnerDocument.CreateElement("items");
            xmlThisBar.AppendChild(newChild);
            foreach (BaseItem item in this.m_ItemContainer.SubItems)
            {
                if (item.ShouldSerialize)
                {
                    XmlElement element2 = xmlThisBar.OwnerDocument.CreateElement("item");
                    newChild.AppendChild(element2);
                    context.ItemXmlElement = element2;
                    item.Serialize(context);
                }
            }
            XmlElement element3 = xmlThisBar.OwnerDocument.CreateElement("backstyle");
            xmlThisBar.AppendChild(element3);
            this.SerializeElementStyle(this.m_BackStyle, element3);
        }

        private void SerializeElementStyle(ElementStyle style, XmlElement xmlElement)
        {
            ElementSerializer.Serialize(style, xmlElement);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetDesignMode()
        {
            this.m_ItemContainer.SetDesignMode(true);
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeColorScheme() => 
            this.m_ColorScheme.SchemeChanged;

        private void SyncGroupColors()
        {
            foreach (BaseItem item in this.m_ItemContainer.SubItems)
            {
                ExplorerBarGroupItem item2 = item as ExplorerBarGroupItem;
                if ((item2 != null) && (item2.StockStyle == eExplorerBarStockStyle.SystemColors))
                {
                    item2.StockStyle = eExplorerBarStockStyle.SystemColors;
                }
            }
        }

        void ISupportInitialize.BeginInit()
        {
        }

        void ISupportInitialize.EndInit()
        {
            if (this.Images != null)
            {
                foreach (BaseItem item in this.m_ItemContainer.SubItems)
                {
                    this.FireOnImageChanged(item as ImageItem);
                }
            }
            this.RecalcLayout();
        }

        private void UpdateScrollValue(int iScrollValue)
        {
            this.m_ItemContainer.TopInternal = -iScrollValue + this.m_Margin;
            base.Invalidate(base.ClientRectangle, false);
        }

        private void VisualPropertyChanged(object sender, EventArgs e)
        {
            this.m_VisualPropertyChanged = true;
            FastReport.DevComponents.DotNetBar.ColorScheme colorScheme = this.ColorScheme;
            this.m_BackStyle.SetColorScheme(colorScheme);
            this.BackColor = !this.IsTransparentBackground ? SystemColors.Control : Color.Transparent;
            if (base.DesignMode)
            {
                this.Refresh();
            }
        }

        protected override void WndProc(ref Message m)
        {
            if ((m.Msg == 0x46b) && (this.m_DoDefaultActionItem != null))
            {
                this.m_DoDefaultActionItem.DoAccesibleDefaultAction();
                this.m_DoDefaultActionItem = null;
            }
            base.WndProc(ref m);
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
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

        [Browsable(false), DefaultValue(false)]
        public bool SuspendLayoutDisplay
        {
            get => 
                this.m_SuspendLayout;
            set => 
                this.m_SuspendLayout = value;
        }

        [DevCoBrowsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Appearance"), Description("Gets or sets Color Scheme."), Editor(typeof(ColorSchemeVSEditor), typeof(UITypeEditor)), Browsable(true)]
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
                this.m_VisualPropertyChanged = true;
                foreach (ExplorerBarGroupItem item in this.Groups)
                {
                    item.VisualPropertyChanged();
                }
                if (base.Visible)
                {
                    this.Refresh();
                }
            }
        }

        private bool IsTransparentBackground =>
            (!this.m_BackStyle.BackColor.IsEmpty || !this.m_BackStyle.BackColor2.IsEmpty) ? ((this.m_BackStyle.BackColor == Color.Transparent) && (this.m_BackStyle.BackColor2 == Color.Transparent)) : true;

        protected bool IsThemed =>
            this.m_ThemeAware && (((this.m_ItemContainer.EffectiveStyle == eDotNetBarStyle.OfficeXP) || (this.m_ItemContainer.EffectiveStyle == eDotNetBarStyle.Office2003)) && (BarFunctions.ThemedOS && Themes.ThemesActive));

        [DefaultValue(false), Browsable(true), Description("Specifies whether ExplorerBar is drawn using Themes when running on OS that supports themes like Windows XP."), Category("Appearance"), DevCoBrowsable(true)]
        public virtual bool ThemeAware
        {
            get => 
                this.m_ThemeAware;
            set
            {
                this.m_ThemeAware = value;
                this.m_ItemContainer.ThemeAware = value;
                if (base.DesignMode)
                {
                    this.Refresh();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), Category("Style"), Description("Gets or sets bar background style.")]
        public ElementStyle BackStyle =>
            this.m_BackStyle;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Obsolete("This property is obsolete. Use BackStyle property instead"), Browsable(false), DevCoBrowsable(false)]
        public ItemStyleMapper BackgroundStyle =>
            this.m_BackgroundStyle;

        [DefaultValue(15), DevCoBrowsable(true), Description("Specifies the vertical spacing between the group items."), Browsable(true), Category("Appearance")]
        public int GroupSpacing
        {
            get => 
                this.m_ItemContainer.m_ItemSpacing;
            set
            {
                this.m_ItemContainer.m_ItemSpacing = value;
                this.RecalcLayout();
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

        [Description("Gets or sets whether anti-aliasing is used while painting."), DefaultValue(true), Category("Appearance"), Browsable(true)]
        public bool AntiAlias
        {
            get => 
                this.m_AntiAlias;
            set
            {
                if (this.m_AntiAlias != value)
                {
                    this.m_AntiAlias = value;
                    this.Refresh();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Returns the collection of Explorer Bar Groups."), Editor("FastReport.DevComponents.DotNetBar.Design.ExplorerBarPanelsEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Data")]
        public SubItemsCollection Groups =>
            this.m_ItemContainer.SubItems;

        Form IOwner.ParentForm
        {
            get => 
                base.FindForm();
            set
            {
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

        [Browsable(true), DefaultValue(4), Category("Layout"), Description("Indicates margin in pixels between the explorer bar groups and the edge of the control.")]
        public int ContentMargin
        {
            get => 
                this.m_Margin;
            set
            {
                this.m_Margin = value;
                this.RecalcLayout();
            }
        }

        [Browsable(true), DefaultValue(true), Category("Behavior"), Description("Specifies whether end-user can rearrange the items inside the panels.")]
        public bool AllowUserCustomize
        {
            get => 
                this.m_AllowUserCustomize;
            set => 
                this.m_AllowUserCustomize = value;
        }

        [Description("Specifies whether animation is enabled."), Category("Behavior"), DefaultValue(true), Browsable(true)]
        public bool AnimationEnabled
        {
            get => 
                this.m_AnimationEnabled;
            set => 
                this.m_AnimationEnabled = value;
        }

        [DevCoBrowsable(true), DefaultValue(100), Description("Indicates maximum animation time in milliseconds, default value is 100."), Browsable(true), Category("Behavior")]
        public int AnimationTime
        {
            get => 
                this.m_AnimationTime;
            set
            {
                if (this.m_AnimationTime > 0)
                {
                    this.m_AnimationTime = value;
                }
            }
        }

        [Browsable(true), Description("Specifies whether native .NET Drag and Drop is used by side-bar to perform drag and drop operations."), DefaultValue(false), Category("Behavior")]
        public bool UseNativeDragDrop
        {
            get => 
                this.m_UseNativeDragDrop;
            set => 
                this.m_UseNativeDragDrop = value;
        }

        [Browsable(true), DefaultValue(false), Category("Behavior"), Description("Gets or sets whether external ButtonItem object is accepted in drag and drop operation.")]
        public bool AllowExternalDrop
        {
            get => 
                this.m_AllowExternalDrop;
            set => 
                this.m_AllowExternalDrop = value;
        }

        [DefaultValue(0x63), Browsable(true), Category("Style"), Description("Applies the stock style to the object."), DevCoBrowsable(true)]
        public eExplorerBarStockStyle StockStyle
        {
            get => 
                this.m_StockStyle;
            set
            {
                BarFunctions.SetExplorerBarStyle(this, this.m_StockStyle);
                foreach (BaseItem item in this.m_ItemContainer.SubItems)
                {
                    if ((item is ExplorerBarGroupItem) && (((ExplorerBarGroupItem) item).StockStyle != eExplorerBarStockStyle.Custom))
                    {
                        ((ExplorerBarGroupItem) item).StockStyle = value;
                    }
                }
                this.m_StockStyle = value;
                this.Refresh();
            }
        }

        [Category("Appearance"), Description("Gets or sets whether gray-scale algorithm is used to create automatic gray-scale images."), DefaultValue(true), Browsable(true)]
        public bool DisabledImagesGrayScale
        {
            get => 
                this.m_DisabledImagesGrayScale;
            set => 
                this.m_DisabledImagesGrayScale = value;
        }

        [Browsable(true), Description("Specifies custom image to be used as button on ExplorerBarGroup item to expand the group."), DefaultValue((string) null), Category("Group Expand Button")]
        public Image GroupButtonExpandNormal
        {
            get => 
                this.m_GroupButtonExpandNormal;
            set
            {
                this.m_GroupButtonExpandNormal = value;
                this.Refresh();
            }
        }

        [Category("Group Expand Button"), Browsable(true), DefaultValue((string) null), Description("Specifies custom image to be used as button on ExplorerBarGroup item to expand the group.")]
        public Image GroupButtonExpandHot
        {
            get => 
                this.m_GroupButtonExpandHot;
            set => 
                this.m_GroupButtonExpandHot = value;
        }

        [DefaultValue((string) null), Browsable(true), Description("Specifies custom image to be used as button on ExplorerBarGroup item to expand the group."), Category("Group Expand Button")]
        public Image GroupButtonExpandPressed
        {
            get => 
                this.m_GroupButtonExpandPressed;
            set => 
                this.m_GroupButtonExpandPressed = value;
        }

        [DefaultValue((string) null), Category("Group Expand Button"), Browsable(true), Description("Specifies custom image to be used as button on ExplorerBarGroup item to collapse the group.")]
        public Image GroupButtonCollapseNormal
        {
            get => 
                this.m_GroupButtonCollapseNormal;
            set
            {
                this.m_GroupButtonCollapseNormal = value;
                this.Refresh();
            }
        }

        [Browsable(true), Category("Group Expand Button"), DefaultValue((string) null), Description("Specifies custom image to be used as button on ExplorerBarGroup item to collapse the group.")]
        public Image GroupButtonCollapseHot
        {
            get => 
                this.m_GroupButtonCollapseHot;
            set => 
                this.m_GroupButtonCollapseHot = value;
        }

        [Browsable(true), Category("Group Expand Button"), DefaultValue((string) null), Description("Specifies custom image to be used as button on ExplorerBarGroup item to collapse the group.")]
        public Image GroupButtonCollapsePressed
        {
            get => 
                this.m_GroupButtonCollapsePressed;
            set => 
                this.m_GroupButtonCollapsePressed = value;
        }

        [Browsable(true), Description("ImageList for images used on Items. Images specified here will always be used on menu-items and are by default used on all Bars."), Category("Data")]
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

        [Description("ImageList for images displayed on the Group Item."), Browsable(true), Category("Data")]
        public ImageList GroupImages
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

        ImageList IOwner.ImagesMedium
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

        ImageList IOwner.ImagesLarge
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

        bool IOwner.DragInProgress =>
            this.m_DragInProgress;

        BaseItem IOwner.DragItem =>
            this.m_DragItem;

        [Browsable(true), Description("Indicates whether Tooltips are shown on Bars and menus."), DefaultValue(true), Category("Run-time Behavior")]
        public bool ShowToolTips
        {
            get => 
                this.m_ShowToolTips;
            set => 
                this.m_ShowToolTips = value;
        }

        [Browsable(true), DefaultValue(false), Category("Run-time Behavior"), Description("Indicates whether item shortcut is displayed in Tooltips.")]
        public bool ShowShortcutKeysInToolTips
        {
            get => 
                this.m_ShowShortcutKeysInToolTips;
            set => 
                this.m_ShowShortcutKeysInToolTips = value;
        }

        BaseItem IAccessibilitySupport.DoDefaultActionItem
        {
            get => 
                this.m_DoDefaultActionItem;
            set => 
                this.m_DoDefaultActionItem = value;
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

        bool IOwner.DesignMode =>
            base.DesignMode;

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
            }
        }

        [Browsable(false)]
        public ExplorerBarContainerItem ItemsContainer =>
            this.m_ItemContainer;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Image BackgroundImage
        {
            get => 
                base.BackgroundImage;
            set => 
                base.BackgroundImage = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Color BackColor
        {
            get => 
                base.BackColor;
            set => 
                base.BackColor = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override Color ForeColor
        {
            get => 
                base.ForeColor;
            set => 
                base.ForeColor = value;
        }

        bool ICustomSerialization.HasSerializeItemHandlers =>
            !ReferenceEquals(this.SerializeItem, null);

        bool ICustomSerialization.HasDeserializeItemHandlers =>
            !ReferenceEquals(this.DeserializeItem, null);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Definition
        {
            get
            {
                XmlDocument xmlDoc = new XmlDocument();
                this.SaveDefinition(xmlDoc);
                return xmlDoc.OuterXml;
            }
            set
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(value);
                this.LoadDefinition(xmlDoc);
                this.Refresh();
            }
        }

        [Category("Behavior"), DefaultValue(false), Browsable(true), Description("Indicates whether shortucts handled by items are dispatched to the next handler or control.")]
        public bool DispatchShortcuts
        {
            get => 
                this.m_DispatchShortcuts;
            set => 
                this.m_DispatchShortcuts = value;
        }

        private bool IsParentFormActive
        {
            get
            {
                Form objA = base.FindForm();
                return ((objA != null) ? (!objA.IsMdiChild ? ReferenceEquals(objA, Form.ActiveForm) : ((objA.MdiParent != null) ? ReferenceEquals(objA.MdiParent.ActiveMdiChild, objA) : false)) : false);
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

        IBarItemDesigner IBarDesignerServices.Designer
        {
            get => 
                this.m_BarDesigner;
            set => 
                this.m_BarDesigner = value;
        }

        public class ExplorerBarAccessibleObject : AccessibleObject
        {
            private ExplorerBar m_Owner;

            public ExplorerBarAccessibleObject(ExplorerBar owner)
            {
                this.m_Owner = owner;
            }

            internal void GenerateEvent(BaseItem sender, AccessibleEvents e)
            {
                int index = this.m_Owner.Groups.IndexOf(sender);
                if (index >= 0)
                {
                    this.m_Owner.AccessibilityNotifyClients(e, index);
                }
            }

            public override AccessibleObject GetChild(int iIndex) => 
                this.m_Owner.Groups[iIndex].AccessibleObject;

            public override int GetChildCount() => 
                this.m_Owner.Groups.Count;

            public override string Name
            {
                get => 
                    this.m_Owner.AccessibleName;
                set => 
                    this.m_Owner.AccessibleName = value;
            }

            public override string Description =>
                this.m_Owner.AccessibleDescription;

            public override AccessibleRole Role =>
                this.m_Owner.AccessibleRole;

            public override AccessibleObject Parent =>
                this.m_Owner.Parent?.AccessibilityObject;

            public override Rectangle Bounds =>
                (this.m_Owner.Parent == null) ? this.m_Owner.DisplayRectangle : this.m_Owner.Parent.RectangleToScreen(this.m_Owner.Bounds);

            public override AccessibleStates State
            {
                get
                {
                    AccessibleStates focused = AccessibleStates.Default;
                    if (this.m_Owner.Focused)
                    {
                        focused = AccessibleStates.Focused;
                    }
                    return focused;
                }
            }
        }

        public delegate void ItemRemovedEventHandler(object sender, ItemRemovedEventArgs e);
    }
}

