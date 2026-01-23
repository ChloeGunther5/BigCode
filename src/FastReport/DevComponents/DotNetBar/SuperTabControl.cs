namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Threading;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.SuperTabControlDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultEvent("SelectedTabChanged"), ToolboxItem(true)]
    public class SuperTabControl : Control, ISupportInitialize
    {
        private EventHandler<SuperTabStripTabItemOpenEventArgs> TabItemOpen;
        private EventHandler<SuperTabStripTabItemCloseEventArgs> TabItemClose;
        private EventHandler<SuperTabStripTabRemovedEventArgs> TabRemoved;
        private EventHandler<SuperTabStripBeforeTabDisplayEventArgs> BeforeTabDisplay;
        private EventHandler<SuperTabStripTabMovingEventArgs> TabMoving;
        private EventHandler<SuperTabStripTabMovedEventArgs> TabMoved;
        private EventHandler<SuperTabStripSelectedTabChangingEventArgs> SelectedTabChanging;
        private EventHandler<SuperTabStripSelectedTabChangedEventArgs> SelectedTabChanged;
        private EventHandler<SuperTabGetTabItemPathEventArgs> GetTabItemPath;
        private EventHandler<SuperTabGetTabItemContentRectangleEventArgs> GetTabItemContentRectangle;
        private EventHandler<SuperTabMeasureTabItemEventArgs> MeasureTabItem;
        private EventHandler<SuperTabPreRenderTabItemEventArgs> PreRenderTabItem;
        private EventHandler<SuperTabPostRenderTabItemEventArgs> PostRenderTabItem;
        private EventHandler<SuperTabGetTabTextBoundsEventArgs> GetTabTextBounds;
        private EventHandler<SuperTabGetTabImageBoundsEventArgs> GetTabImageBounds;
        private EventHandler<SuperTabGetTabCloseBoundsEventArgs> GetTabCloseBounds;
        private EventHandler<SuperTabStripPaintBackgroundEventArgs> TabStripPaintBackground;
        private EventHandler<MouseEventArgs> TabStripMouseUp;
        private EventHandler<MouseEventArgs> TabStripMouseDown;
        private EventHandler<MouseEventArgs> TabStripMouseMove;
        private EventHandler<MouseEventArgs> TabStripMouseClick;
        private EventHandler<MouseEventArgs> TabStripMouseDoubleClick;
        private EventHandler<EventArgs> TabStripMouseEnter;
        private EventHandler<EventArgs> TabStripMouseHover;
        private EventHandler<EventArgs> TabStripMouseLeave;
        private readonly SuperTabStrip _TabStrip = new SuperTabStrip();
        private bool _Initializing;
        private bool _TabsVisible = true;
        private int _LoadSelectedTabIndex = -1;
        private bool _ValidateFormOnTabSelection = true;

        [Description("Occurs when a tab is about to be displayed.")]
        public event EventHandler<SuperTabStripBeforeTabDisplayEventArgs> BeforeTabDisplay
        {
            add
            {
                EventHandler<SuperTabStripBeforeTabDisplayEventArgs> beforeTabDisplay = this.BeforeTabDisplay;
                while (true)
                {
                    EventHandler<SuperTabStripBeforeTabDisplayEventArgs> comparand = beforeTabDisplay;
                    EventHandler<SuperTabStripBeforeTabDisplayEventArgs> handler3 = comparand + value;
                    beforeTabDisplay = Interlocked.CompareExchange<EventHandler<SuperTabStripBeforeTabDisplayEventArgs>>(ref this.BeforeTabDisplay, handler3, comparand);
                    if (ReferenceEquals(beforeTabDisplay, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabStripBeforeTabDisplayEventArgs> beforeTabDisplay = this.BeforeTabDisplay;
                while (true)
                {
                    EventHandler<SuperTabStripBeforeTabDisplayEventArgs> comparand = beforeTabDisplay;
                    EventHandler<SuperTabStripBeforeTabDisplayEventArgs> handler3 = comparand - value;
                    beforeTabDisplay = Interlocked.CompareExchange<EventHandler<SuperTabStripBeforeTabDisplayEventArgs>>(ref this.BeforeTabDisplay, handler3, comparand);
                    if (ReferenceEquals(beforeTabDisplay, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the control needs to get the tab's Close Button Bounds.")]
        public event EventHandler<SuperTabGetTabCloseBoundsEventArgs> GetTabCloseBounds
        {
            add
            {
                EventHandler<SuperTabGetTabCloseBoundsEventArgs> getTabCloseBounds = this.GetTabCloseBounds;
                while (true)
                {
                    EventHandler<SuperTabGetTabCloseBoundsEventArgs> comparand = getTabCloseBounds;
                    EventHandler<SuperTabGetTabCloseBoundsEventArgs> handler3 = comparand + value;
                    getTabCloseBounds = Interlocked.CompareExchange<EventHandler<SuperTabGetTabCloseBoundsEventArgs>>(ref this.GetTabCloseBounds, handler3, comparand);
                    if (ReferenceEquals(getTabCloseBounds, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabGetTabCloseBoundsEventArgs> getTabCloseBounds = this.GetTabCloseBounds;
                while (true)
                {
                    EventHandler<SuperTabGetTabCloseBoundsEventArgs> comparand = getTabCloseBounds;
                    EventHandler<SuperTabGetTabCloseBoundsEventArgs> handler3 = comparand - value;
                    getTabCloseBounds = Interlocked.CompareExchange<EventHandler<SuperTabGetTabCloseBoundsEventArgs>>(ref this.GetTabCloseBounds, handler3, comparand);
                    if (ReferenceEquals(getTabCloseBounds, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the control needs to get the tab's Image Bounds.")]
        public event EventHandler<SuperTabGetTabImageBoundsEventArgs> GetTabImageBounds
        {
            add
            {
                EventHandler<SuperTabGetTabImageBoundsEventArgs> getTabImageBounds = this.GetTabImageBounds;
                while (true)
                {
                    EventHandler<SuperTabGetTabImageBoundsEventArgs> comparand = getTabImageBounds;
                    EventHandler<SuperTabGetTabImageBoundsEventArgs> handler3 = comparand + value;
                    getTabImageBounds = Interlocked.CompareExchange<EventHandler<SuperTabGetTabImageBoundsEventArgs>>(ref this.GetTabImageBounds, handler3, comparand);
                    if (ReferenceEquals(getTabImageBounds, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabGetTabImageBoundsEventArgs> getTabImageBounds = this.GetTabImageBounds;
                while (true)
                {
                    EventHandler<SuperTabGetTabImageBoundsEventArgs> comparand = getTabImageBounds;
                    EventHandler<SuperTabGetTabImageBoundsEventArgs> handler3 = comparand - value;
                    getTabImageBounds = Interlocked.CompareExchange<EventHandler<SuperTabGetTabImageBoundsEventArgs>>(ref this.GetTabImageBounds, handler3, comparand);
                    if (ReferenceEquals(getTabImageBounds, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the control needs a tab's Content Rectangle.")]
        public event EventHandler<SuperTabGetTabItemContentRectangleEventArgs> GetTabItemContentRectangle
        {
            add
            {
                EventHandler<SuperTabGetTabItemContentRectangleEventArgs> getTabItemContentRectangle = this.GetTabItemContentRectangle;
                while (true)
                {
                    EventHandler<SuperTabGetTabItemContentRectangleEventArgs> comparand = getTabItemContentRectangle;
                    EventHandler<SuperTabGetTabItemContentRectangleEventArgs> handler3 = comparand + value;
                    getTabItemContentRectangle = Interlocked.CompareExchange<EventHandler<SuperTabGetTabItemContentRectangleEventArgs>>(ref this.GetTabItemContentRectangle, handler3, comparand);
                    if (ReferenceEquals(getTabItemContentRectangle, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabGetTabItemContentRectangleEventArgs> getTabItemContentRectangle = this.GetTabItemContentRectangle;
                while (true)
                {
                    EventHandler<SuperTabGetTabItemContentRectangleEventArgs> comparand = getTabItemContentRectangle;
                    EventHandler<SuperTabGetTabItemContentRectangleEventArgs> handler3 = comparand - value;
                    getTabItemContentRectangle = Interlocked.CompareExchange<EventHandler<SuperTabGetTabItemContentRectangleEventArgs>>(ref this.GetTabItemContentRectangle, handler3, comparand);
                    if (ReferenceEquals(getTabItemContentRectangle, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the control needs a tab's bordering path.")]
        public event EventHandler<SuperTabGetTabItemPathEventArgs> GetTabItemPath
        {
            add
            {
                EventHandler<SuperTabGetTabItemPathEventArgs> getTabItemPath = this.GetTabItemPath;
                while (true)
                {
                    EventHandler<SuperTabGetTabItemPathEventArgs> comparand = getTabItemPath;
                    EventHandler<SuperTabGetTabItemPathEventArgs> handler3 = comparand + value;
                    getTabItemPath = Interlocked.CompareExchange<EventHandler<SuperTabGetTabItemPathEventArgs>>(ref this.GetTabItemPath, handler3, comparand);
                    if (ReferenceEquals(getTabItemPath, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabGetTabItemPathEventArgs> getTabItemPath = this.GetTabItemPath;
                while (true)
                {
                    EventHandler<SuperTabGetTabItemPathEventArgs> comparand = getTabItemPath;
                    EventHandler<SuperTabGetTabItemPathEventArgs> handler3 = comparand - value;
                    getTabItemPath = Interlocked.CompareExchange<EventHandler<SuperTabGetTabItemPathEventArgs>>(ref this.GetTabItemPath, handler3, comparand);
                    if (ReferenceEquals(getTabItemPath, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the control needs to get the tab's Text Bounds.")]
        public event EventHandler<SuperTabGetTabTextBoundsEventArgs> GetTabTextBounds
        {
            add
            {
                EventHandler<SuperTabGetTabTextBoundsEventArgs> getTabTextBounds = this.GetTabTextBounds;
                while (true)
                {
                    EventHandler<SuperTabGetTabTextBoundsEventArgs> comparand = getTabTextBounds;
                    EventHandler<SuperTabGetTabTextBoundsEventArgs> handler3 = comparand + value;
                    getTabTextBounds = Interlocked.CompareExchange<EventHandler<SuperTabGetTabTextBoundsEventArgs>>(ref this.GetTabTextBounds, handler3, comparand);
                    if (ReferenceEquals(getTabTextBounds, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabGetTabTextBoundsEventArgs> getTabTextBounds = this.GetTabTextBounds;
                while (true)
                {
                    EventHandler<SuperTabGetTabTextBoundsEventArgs> comparand = getTabTextBounds;
                    EventHandler<SuperTabGetTabTextBoundsEventArgs> handler3 = comparand - value;
                    getTabTextBounds = Interlocked.CompareExchange<EventHandler<SuperTabGetTabTextBoundsEventArgs>>(ref this.GetTabTextBounds, handler3, comparand);
                    if (ReferenceEquals(getTabTextBounds, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the control needs to measure a tab.")]
        public event EventHandler<SuperTabMeasureTabItemEventArgs> MeasureTabItem
        {
            add
            {
                EventHandler<SuperTabMeasureTabItemEventArgs> measureTabItem = this.MeasureTabItem;
                while (true)
                {
                    EventHandler<SuperTabMeasureTabItemEventArgs> comparand = measureTabItem;
                    EventHandler<SuperTabMeasureTabItemEventArgs> handler3 = comparand + value;
                    measureTabItem = Interlocked.CompareExchange<EventHandler<SuperTabMeasureTabItemEventArgs>>(ref this.MeasureTabItem, handler3, comparand);
                    if (ReferenceEquals(measureTabItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabMeasureTabItemEventArgs> measureTabItem = this.MeasureTabItem;
                while (true)
                {
                    EventHandler<SuperTabMeasureTabItemEventArgs> comparand = measureTabItem;
                    EventHandler<SuperTabMeasureTabItemEventArgs> handler3 = comparand - value;
                    measureTabItem = Interlocked.CompareExchange<EventHandler<SuperTabMeasureTabItemEventArgs>>(ref this.MeasureTabItem, handler3, comparand);
                    if (ReferenceEquals(measureTabItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs After all tab rendering is complete.")]
        public event EventHandler<SuperTabPostRenderTabItemEventArgs> PostRenderTabItem
        {
            add
            {
                EventHandler<SuperTabPostRenderTabItemEventArgs> postRenderTabItem = this.PostRenderTabItem;
                while (true)
                {
                    EventHandler<SuperTabPostRenderTabItemEventArgs> comparand = postRenderTabItem;
                    EventHandler<SuperTabPostRenderTabItemEventArgs> handler3 = comparand + value;
                    postRenderTabItem = Interlocked.CompareExchange<EventHandler<SuperTabPostRenderTabItemEventArgs>>(ref this.PostRenderTabItem, handler3, comparand);
                    if (ReferenceEquals(postRenderTabItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabPostRenderTabItemEventArgs> postRenderTabItem = this.PostRenderTabItem;
                while (true)
                {
                    EventHandler<SuperTabPostRenderTabItemEventArgs> comparand = postRenderTabItem;
                    EventHandler<SuperTabPostRenderTabItemEventArgs> handler3 = comparand - value;
                    postRenderTabItem = Interlocked.CompareExchange<EventHandler<SuperTabPostRenderTabItemEventArgs>>(ref this.PostRenderTabItem, handler3, comparand);
                    if (ReferenceEquals(postRenderTabItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs before any tab rendering is done.")]
        public event EventHandler<SuperTabPreRenderTabItemEventArgs> PreRenderTabItem
        {
            add
            {
                EventHandler<SuperTabPreRenderTabItemEventArgs> preRenderTabItem = this.PreRenderTabItem;
                while (true)
                {
                    EventHandler<SuperTabPreRenderTabItemEventArgs> comparand = preRenderTabItem;
                    EventHandler<SuperTabPreRenderTabItemEventArgs> handler3 = comparand + value;
                    preRenderTabItem = Interlocked.CompareExchange<EventHandler<SuperTabPreRenderTabItemEventArgs>>(ref this.PreRenderTabItem, handler3, comparand);
                    if (ReferenceEquals(preRenderTabItem, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabPreRenderTabItemEventArgs> preRenderTabItem = this.PreRenderTabItem;
                while (true)
                {
                    EventHandler<SuperTabPreRenderTabItemEventArgs> comparand = preRenderTabItem;
                    EventHandler<SuperTabPreRenderTabItemEventArgs> handler3 = comparand - value;
                    preRenderTabItem = Interlocked.CompareExchange<EventHandler<SuperTabPreRenderTabItemEventArgs>>(ref this.PreRenderTabItem, handler3, comparand);
                    if (ReferenceEquals(preRenderTabItem, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the Selected tab has changed.")]
        public event EventHandler<SuperTabStripSelectedTabChangedEventArgs> SelectedTabChanged
        {
            add
            {
                EventHandler<SuperTabStripSelectedTabChangedEventArgs> selectedTabChanged = this.SelectedTabChanged;
                while (true)
                {
                    EventHandler<SuperTabStripSelectedTabChangedEventArgs> comparand = selectedTabChanged;
                    EventHandler<SuperTabStripSelectedTabChangedEventArgs> handler3 = comparand + value;
                    selectedTabChanged = Interlocked.CompareExchange<EventHandler<SuperTabStripSelectedTabChangedEventArgs>>(ref this.SelectedTabChanged, handler3, comparand);
                    if (ReferenceEquals(selectedTabChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabStripSelectedTabChangedEventArgs> selectedTabChanged = this.SelectedTabChanged;
                while (true)
                {
                    EventHandler<SuperTabStripSelectedTabChangedEventArgs> comparand = selectedTabChanged;
                    EventHandler<SuperTabStripSelectedTabChangedEventArgs> handler3 = comparand - value;
                    selectedTabChanged = Interlocked.CompareExchange<EventHandler<SuperTabStripSelectedTabChangedEventArgs>>(ref this.SelectedTabChanged, handler3, comparand);
                    if (ReferenceEquals(selectedTabChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the Selected tab is changing.")]
        public event EventHandler<SuperTabStripSelectedTabChangingEventArgs> SelectedTabChanging
        {
            add
            {
                EventHandler<SuperTabStripSelectedTabChangingEventArgs> selectedTabChanging = this.SelectedTabChanging;
                while (true)
                {
                    EventHandler<SuperTabStripSelectedTabChangingEventArgs> comparand = selectedTabChanging;
                    EventHandler<SuperTabStripSelectedTabChangingEventArgs> handler3 = comparand + value;
                    selectedTabChanging = Interlocked.CompareExchange<EventHandler<SuperTabStripSelectedTabChangingEventArgs>>(ref this.SelectedTabChanging, handler3, comparand);
                    if (ReferenceEquals(selectedTabChanging, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabStripSelectedTabChangingEventArgs> selectedTabChanging = this.SelectedTabChanging;
                while (true)
                {
                    EventHandler<SuperTabStripSelectedTabChangingEventArgs> comparand = selectedTabChanging;
                    EventHandler<SuperTabStripSelectedTabChangingEventArgs> handler3 = comparand - value;
                    selectedTabChanging = Interlocked.CompareExchange<EventHandler<SuperTabStripSelectedTabChangingEventArgs>>(ref this.SelectedTabChanging, handler3, comparand);
                    if (ReferenceEquals(selectedTabChanging, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a tab is about to Close.")]
        public event EventHandler<SuperTabStripTabItemCloseEventArgs> TabItemClose
        {
            add
            {
                EventHandler<SuperTabStripTabItemCloseEventArgs> tabItemClose = this.TabItemClose;
                while (true)
                {
                    EventHandler<SuperTabStripTabItemCloseEventArgs> comparand = tabItemClose;
                    EventHandler<SuperTabStripTabItemCloseEventArgs> handler3 = comparand + value;
                    tabItemClose = Interlocked.CompareExchange<EventHandler<SuperTabStripTabItemCloseEventArgs>>(ref this.TabItemClose, handler3, comparand);
                    if (ReferenceEquals(tabItemClose, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabStripTabItemCloseEventArgs> tabItemClose = this.TabItemClose;
                while (true)
                {
                    EventHandler<SuperTabStripTabItemCloseEventArgs> comparand = tabItemClose;
                    EventHandler<SuperTabStripTabItemCloseEventArgs> handler3 = comparand - value;
                    tabItemClose = Interlocked.CompareExchange<EventHandler<SuperTabStripTabItemCloseEventArgs>>(ref this.TabItemClose, handler3, comparand);
                    if (ReferenceEquals(tabItemClose, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a tab is added to the Tabs collection.")]
        public event EventHandler<SuperTabStripTabItemOpenEventArgs> TabItemOpen
        {
            add
            {
                EventHandler<SuperTabStripTabItemOpenEventArgs> tabItemOpen = this.TabItemOpen;
                while (true)
                {
                    EventHandler<SuperTabStripTabItemOpenEventArgs> comparand = tabItemOpen;
                    EventHandler<SuperTabStripTabItemOpenEventArgs> handler3 = comparand + value;
                    tabItemOpen = Interlocked.CompareExchange<EventHandler<SuperTabStripTabItemOpenEventArgs>>(ref this.TabItemOpen, handler3, comparand);
                    if (ReferenceEquals(tabItemOpen, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabStripTabItemOpenEventArgs> tabItemOpen = this.TabItemOpen;
                while (true)
                {
                    EventHandler<SuperTabStripTabItemOpenEventArgs> comparand = tabItemOpen;
                    EventHandler<SuperTabStripTabItemOpenEventArgs> handler3 = comparand - value;
                    tabItemOpen = Interlocked.CompareExchange<EventHandler<SuperTabStripTabItemOpenEventArgs>>(ref this.TabItemOpen, handler3, comparand);
                    if (ReferenceEquals(tabItemOpen, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a tab has been moved or dragged by the user.")]
        public event EventHandler<SuperTabStripTabMovedEventArgs> TabMoved
        {
            add
            {
                EventHandler<SuperTabStripTabMovedEventArgs> tabMoved = this.TabMoved;
                while (true)
                {
                    EventHandler<SuperTabStripTabMovedEventArgs> comparand = tabMoved;
                    EventHandler<SuperTabStripTabMovedEventArgs> handler3 = comparand + value;
                    tabMoved = Interlocked.CompareExchange<EventHandler<SuperTabStripTabMovedEventArgs>>(ref this.TabMoved, handler3, comparand);
                    if (ReferenceEquals(tabMoved, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabStripTabMovedEventArgs> tabMoved = this.TabMoved;
                while (true)
                {
                    EventHandler<SuperTabStripTabMovedEventArgs> comparand = tabMoved;
                    EventHandler<SuperTabStripTabMovedEventArgs> handler3 = comparand - value;
                    tabMoved = Interlocked.CompareExchange<EventHandler<SuperTabStripTabMovedEventArgs>>(ref this.TabMoved, handler3, comparand);
                    if (ReferenceEquals(tabMoved, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a tab is being moved or dragged by the user.")]
        public event EventHandler<SuperTabStripTabMovingEventArgs> TabMoving
        {
            add
            {
                EventHandler<SuperTabStripTabMovingEventArgs> tabMoving = this.TabMoving;
                while (true)
                {
                    EventHandler<SuperTabStripTabMovingEventArgs> comparand = tabMoving;
                    EventHandler<SuperTabStripTabMovingEventArgs> handler3 = comparand + value;
                    tabMoving = Interlocked.CompareExchange<EventHandler<SuperTabStripTabMovingEventArgs>>(ref this.TabMoving, handler3, comparand);
                    if (ReferenceEquals(tabMoving, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabStripTabMovingEventArgs> tabMoving = this.TabMoving;
                while (true)
                {
                    EventHandler<SuperTabStripTabMovingEventArgs> comparand = tabMoving;
                    EventHandler<SuperTabStripTabMovingEventArgs> handler3 = comparand - value;
                    tabMoving = Interlocked.CompareExchange<EventHandler<SuperTabStripTabMovingEventArgs>>(ref this.TabMoving, handler3, comparand);
                    if (ReferenceEquals(tabMoving, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a tab is removed from the Tabs collection.")]
        public event EventHandler<SuperTabStripTabRemovedEventArgs> TabRemoved
        {
            add
            {
                EventHandler<SuperTabStripTabRemovedEventArgs> tabRemoved = this.TabRemoved;
                while (true)
                {
                    EventHandler<SuperTabStripTabRemovedEventArgs> comparand = tabRemoved;
                    EventHandler<SuperTabStripTabRemovedEventArgs> handler3 = comparand + value;
                    tabRemoved = Interlocked.CompareExchange<EventHandler<SuperTabStripTabRemovedEventArgs>>(ref this.TabRemoved, handler3, comparand);
                    if (ReferenceEquals(tabRemoved, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabStripTabRemovedEventArgs> tabRemoved = this.TabRemoved;
                while (true)
                {
                    EventHandler<SuperTabStripTabRemovedEventArgs> comparand = tabRemoved;
                    EventHandler<SuperTabStripTabRemovedEventArgs> handler3 = comparand - value;
                    tabRemoved = Interlocked.CompareExchange<EventHandler<SuperTabStripTabRemovedEventArgs>>(ref this.TabRemoved, handler3, comparand);
                    if (ReferenceEquals(tabRemoved, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a TabStrip MouseClick event is raised.")]
        public event EventHandler<MouseEventArgs> TabStripMouseClick
        {
            add
            {
                EventHandler<MouseEventArgs> tabStripMouseClick = this.TabStripMouseClick;
                while (true)
                {
                    EventHandler<MouseEventArgs> comparand = tabStripMouseClick;
                    EventHandler<MouseEventArgs> handler3 = comparand + value;
                    tabStripMouseClick = Interlocked.CompareExchange<EventHandler<MouseEventArgs>>(ref this.TabStripMouseClick, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<MouseEventArgs> tabStripMouseClick = this.TabStripMouseClick;
                while (true)
                {
                    EventHandler<MouseEventArgs> comparand = tabStripMouseClick;
                    EventHandler<MouseEventArgs> handler3 = comparand - value;
                    tabStripMouseClick = Interlocked.CompareExchange<EventHandler<MouseEventArgs>>(ref this.TabStripMouseClick, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a TabStrip MouseDoubleClick event is raised.")]
        public event EventHandler<MouseEventArgs> TabStripMouseDoubleClick
        {
            add
            {
                EventHandler<MouseEventArgs> tabStripMouseDoubleClick = this.TabStripMouseDoubleClick;
                while (true)
                {
                    EventHandler<MouseEventArgs> comparand = tabStripMouseDoubleClick;
                    EventHandler<MouseEventArgs> handler3 = comparand + value;
                    tabStripMouseDoubleClick = Interlocked.CompareExchange<EventHandler<MouseEventArgs>>(ref this.TabStripMouseDoubleClick, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseDoubleClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<MouseEventArgs> tabStripMouseDoubleClick = this.TabStripMouseDoubleClick;
                while (true)
                {
                    EventHandler<MouseEventArgs> comparand = tabStripMouseDoubleClick;
                    EventHandler<MouseEventArgs> handler3 = comparand - value;
                    tabStripMouseDoubleClick = Interlocked.CompareExchange<EventHandler<MouseEventArgs>>(ref this.TabStripMouseDoubleClick, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseDoubleClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a TabStrip MouseDown event is raised.")]
        public event EventHandler<MouseEventArgs> TabStripMouseDown
        {
            add
            {
                EventHandler<MouseEventArgs> tabStripMouseDown = this.TabStripMouseDown;
                while (true)
                {
                    EventHandler<MouseEventArgs> comparand = tabStripMouseDown;
                    EventHandler<MouseEventArgs> handler3 = comparand + value;
                    tabStripMouseDown = Interlocked.CompareExchange<EventHandler<MouseEventArgs>>(ref this.TabStripMouseDown, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseDown, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<MouseEventArgs> tabStripMouseDown = this.TabStripMouseDown;
                while (true)
                {
                    EventHandler<MouseEventArgs> comparand = tabStripMouseDown;
                    EventHandler<MouseEventArgs> handler3 = comparand - value;
                    tabStripMouseDown = Interlocked.CompareExchange<EventHandler<MouseEventArgs>>(ref this.TabStripMouseDown, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseDown, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a TabStrip MouseEnter event is raised.")]
        public event EventHandler<EventArgs> TabStripMouseEnter
        {
            add
            {
                EventHandler<EventArgs> tabStripMouseEnter = this.TabStripMouseEnter;
                while (true)
                {
                    EventHandler<EventArgs> comparand = tabStripMouseEnter;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    tabStripMouseEnter = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.TabStripMouseEnter, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseEnter, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> tabStripMouseEnter = this.TabStripMouseEnter;
                while (true)
                {
                    EventHandler<EventArgs> comparand = tabStripMouseEnter;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    tabStripMouseEnter = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.TabStripMouseEnter, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseEnter, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a TabStrip MouseHover event is raised.")]
        public event EventHandler<EventArgs> TabStripMouseHover
        {
            add
            {
                EventHandler<EventArgs> tabStripMouseHover = this.TabStripMouseHover;
                while (true)
                {
                    EventHandler<EventArgs> comparand = tabStripMouseHover;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    tabStripMouseHover = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.TabStripMouseHover, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseHover, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> tabStripMouseHover = this.TabStripMouseHover;
                while (true)
                {
                    EventHandler<EventArgs> comparand = tabStripMouseHover;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    tabStripMouseHover = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.TabStripMouseHover, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseHover, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a TabStrip MouseLeave event is raised.")]
        public event EventHandler<EventArgs> TabStripMouseLeave
        {
            add
            {
                EventHandler<EventArgs> tabStripMouseLeave = this.TabStripMouseLeave;
                while (true)
                {
                    EventHandler<EventArgs> comparand = tabStripMouseLeave;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    tabStripMouseLeave = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.TabStripMouseLeave, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseLeave, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> tabStripMouseLeave = this.TabStripMouseLeave;
                while (true)
                {
                    EventHandler<EventArgs> comparand = tabStripMouseLeave;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    tabStripMouseLeave = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.TabStripMouseLeave, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseLeave, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a TabStrip MouseMove event is raised.")]
        public event EventHandler<MouseEventArgs> TabStripMouseMove
        {
            add
            {
                EventHandler<MouseEventArgs> tabStripMouseMove = this.TabStripMouseMove;
                while (true)
                {
                    EventHandler<MouseEventArgs> comparand = tabStripMouseMove;
                    EventHandler<MouseEventArgs> handler3 = comparand + value;
                    tabStripMouseMove = Interlocked.CompareExchange<EventHandler<MouseEventArgs>>(ref this.TabStripMouseMove, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseMove, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<MouseEventArgs> tabStripMouseMove = this.TabStripMouseMove;
                while (true)
                {
                    EventHandler<MouseEventArgs> comparand = tabStripMouseMove;
                    EventHandler<MouseEventArgs> handler3 = comparand - value;
                    tabStripMouseMove = Interlocked.CompareExchange<EventHandler<MouseEventArgs>>(ref this.TabStripMouseMove, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseMove, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when a TabStrip MouseUp event is raised.")]
        public event EventHandler<MouseEventArgs> TabStripMouseUp
        {
            add
            {
                EventHandler<MouseEventArgs> tabStripMouseUp = this.TabStripMouseUp;
                while (true)
                {
                    EventHandler<MouseEventArgs> comparand = tabStripMouseUp;
                    EventHandler<MouseEventArgs> handler3 = comparand + value;
                    tabStripMouseUp = Interlocked.CompareExchange<EventHandler<MouseEventArgs>>(ref this.TabStripMouseUp, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseUp, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<MouseEventArgs> tabStripMouseUp = this.TabStripMouseUp;
                while (true)
                {
                    EventHandler<MouseEventArgs> comparand = tabStripMouseUp;
                    EventHandler<MouseEventArgs> handler3 = comparand - value;
                    tabStripMouseUp = Interlocked.CompareExchange<EventHandler<MouseEventArgs>>(ref this.TabStripMouseUp, handler3, comparand);
                    if (ReferenceEquals(tabStripMouseUp, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when the TabStrip background needs painted.")]
        public event EventHandler<SuperTabStripPaintBackgroundEventArgs> TabStripPaintBackground
        {
            add
            {
                EventHandler<SuperTabStripPaintBackgroundEventArgs> tabStripPaintBackground = this.TabStripPaintBackground;
                while (true)
                {
                    EventHandler<SuperTabStripPaintBackgroundEventArgs> comparand = tabStripPaintBackground;
                    EventHandler<SuperTabStripPaintBackgroundEventArgs> handler3 = comparand + value;
                    tabStripPaintBackground = Interlocked.CompareExchange<EventHandler<SuperTabStripPaintBackgroundEventArgs>>(ref this.TabStripPaintBackground, handler3, comparand);
                    if (ReferenceEquals(tabStripPaintBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<SuperTabStripPaintBackgroundEventArgs> tabStripPaintBackground = this.TabStripPaintBackground;
                while (true)
                {
                    EventHandler<SuperTabStripPaintBackgroundEventArgs> comparand = tabStripPaintBackground;
                    EventHandler<SuperTabStripPaintBackgroundEventArgs> handler3 = comparand - value;
                    tabStripPaintBackground = Interlocked.CompareExchange<EventHandler<SuperTabStripPaintBackgroundEventArgs>>(ref this.TabStripPaintBackground, handler3, comparand);
                    if (ReferenceEquals(tabStripPaintBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public SuperTabControl()
        {
            base.Controls.Add(this._TabStrip);
            this._TabStrip.Dock = DockStyle.Top;
            this._TabStrip.AutoSelectAttachedControl = true;
            this._TabStrip.SendToBack();
            this.HookEvents(true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            StyleManager.Register(this);
        }

        private void ApplyPanelBorder(ElementStyle style)
        {
            if (!this.TabsVisible)
            {
                style.Border = eStyleBorderType.None;
            }
            else
            {
                style.BorderWidth = 0;
                if (!style.BorderColor.IsEmpty)
                {
                    style.BorderWidth++;
                }
                style.Border = (style.BorderWidth != 0) ? (!style.BorderColorLight.IsEmpty ? eStyleBorderType.Double : eStyleBorderType.Solid) : eStyleBorderType.None;
                if (this._TabStrip.Available)
                {
                    switch (this._TabStrip.TabAlignment)
                    {
                        case eTabStripAlignment.Left:
                            style.BorderLeft = eStyleBorderType.None;
                            return;

                        case eTabStripAlignment.Right:
                            style.BorderRight = eStyleBorderType.None;
                            return;

                        case eTabStripAlignment.Top:
                            style.BorderTop = eStyleBorderType.None;
                            return;

                        case eTabStripAlignment.Bottom:
                            style.BorderBottom = eStyleBorderType.None;
                            return;
                    }
                }
            }
        }

        private void ApplyPanelColor(SuperTabControlPanel panel, ElementStyle style)
        {
            int gradientAngle;
            bool? adaptiveGradient;
            SuperTabPanelItemColorTable panelColorTable = panel.TabItem.GetPanelColorTable();
            SuperTabItemStateColorTable tabColorTable = panel.TabItem.GetTabColorTable(eTabState.Selected);
            if (panelColorTable.Background.IsEmpty)
            {
                gradientAngle = tabColorTable.Background.GradientAngle;
                adaptiveGradient = tabColorTable.Background.AdaptiveGradient;
                if (tabColorTable.Background.Colors != null)
                {
                    style.BackColor = tabColorTable.Background.Colors[0];
                    style.BackColor2 = (tabColorTable.Background.Colors.Length == 1) ? tabColorTable.Background.Colors[0] : tabColorTable.Background.Colors[1];
                }
            }
            else
            {
                gradientAngle = panelColorTable.Background.GradientAngle;
                bool? adaptiveGradient = panelColorTable.Background.AdaptiveGradient;
                adaptiveGradient = (adaptiveGradient != null) ? new bool?(adaptiveGradient.GetValueOrDefault()) : tabColorTable.Background.AdaptiveGradient;
                style.BackColorBlend.Clear();
                if (panelColorTable.Background.Colors != null)
                {
                    if (panelColorTable.Background.Colors.Length > 2)
                    {
                        style.BackColorBlend.CopyFrom(panelColorTable.Background.GetColorBlendCollection());
                    }
                    else
                    {
                        style.BackColor = panelColorTable.Background.Colors[0];
                        style.BackColor2 = (panelColorTable.Background.Colors.Length == 1) ? panelColorTable.Background.Colors[0] : panelColorTable.Background.Colors[1];
                    }
                }
            }
            bool? nullable3 = adaptiveGradient;
            if (nullable3.GetValueOrDefault() || (nullable3 == null))
            {
                switch (this._TabStrip.TabAlignment)
                {
                    case eTabStripAlignment.Left:
                        style.BackColorGradientAngle = gradientAngle + 90;
                        break;

                    case eTabStripAlignment.Right:
                        style.BackColorGradientAngle = gradientAngle - 90;
                        break;

                    case eTabStripAlignment.Top:
                        style.BackColorGradientAngle = gradientAngle - 180;
                        break;

                    case eTabStripAlignment.Bottom:
                        style.BackColorGradientAngle = gradientAngle;
                        break;

                    default:
                        break;
                }
            }
            style.BorderColor = panelColorTable.OuterBorder;
            style.BorderColorLight = panelColorTable.InnerBorder;
        }

        public void ApplyPanelStyle(SuperTabControlPanel panel)
        {
            if ((panel != null) && ((panel.TabItem != null) && (panel.TabItem.TabStripItem != null)))
            {
                ElementStyle style = new ElementStyle();
                this.ApplyPanelColor(panel, style);
                this.ApplyPanelBorder(style);
                style.BackgroundImage = panel.BackgroundImage;
                style.BackgroundImagePosition = panel.BackgroundImagePosition;
                panel.PanelStyle = style;
            }
        }

        public void CloseTab(SuperTabItem tab)
        {
            this._TabStrip.CloseTab(tab);
        }

        public SuperTabItem CreateTab(string tabText) => 
            this.CreateTab(tabText, -1);

        public SuperTabItem CreateTab(string tabText, int insertAt)
        {
            SuperTabItem tab = new SuperTabItem {
                Text = tabText
            };
            return this.CreateTab(tab, new SuperTabControlPanel(), insertAt);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public SuperTabItem CreateTab(SuperTabItem tab, SuperTabControlPanel panel, int insertAt)
        {
            base.SuspendLayout();
            tab.AttachedControl = panel;
            panel.TabItem = tab;
            base.Controls.Add(panel);
            if ((insertAt >= 0) && (insertAt < this.Tabs.Count))
            {
                this.Tabs.Insert(insertAt, tab);
            }
            else
            {
                this.Tabs.Add(tab);
            }
            this.ApplyPanelStyle(panel);
            panel.Size = Size.Empty;
            panel.Dock = DockStyle.Fill;
            panel.BringToFront();
            base.ResumeLayout();
            return tab;
        }

        public BaseItem GetItemFromPoint(Point pt) => 
            this._TabStrip.GetItemFromPoint(pt);

        public SuperTabItem GetTabFromPoint(Point pt) => 
            this._TabStrip.GetTabFromPoint(pt);

        private void HookEvents(bool hook)
        {
            if (hook)
            {
                this._TabStrip.TabItemOpen += new EventHandler<SuperTabStripTabItemOpenEventArgs>(this.TabStripTabItemOpen);
                this._TabStrip.TabItemClose += new EventHandler<SuperTabStripTabItemCloseEventArgs>(this.TabStripTabItemClose);
                this._TabStrip.TabRemoved += new EventHandler<SuperTabStripTabRemovedEventArgs>(this.TabStripTabRemoved);
                this._TabStrip.TabMoving += new EventHandler<SuperTabStripTabMovingEventArgs>(this.TabStripTabMoving);
                this._TabStrip.TabMoved += new EventHandler<SuperTabStripTabMovedEventArgs>(this.TabStripTabMoved);
                this._TabStrip.SelectedTabChanging += new EventHandler<SuperTabStripSelectedTabChangingEventArgs>(this.TabStripSelectedTabChanging);
                this._TabStrip.SelectedTabChanged += new EventHandler<SuperTabStripSelectedTabChangedEventArgs>(this.TabStripSelectedTabChanged);
                this._TabStrip.GetTabItemPath += new EventHandler<SuperTabGetTabItemPathEventArgs>(this.TabStripItemGetTabItemPath);
                this._TabStrip.GetTabItemContentRectangle += new EventHandler<SuperTabGetTabItemContentRectangleEventArgs>(this.TabStripItemGetTabItemContentRectangle);
                this._TabStrip.BeforeTabDisplay += new EventHandler<SuperTabStripBeforeTabDisplayEventArgs>(this.TabStripBeforeTabDisplay);
                this._TabStrip.MeasureTabItem += new EventHandler<SuperTabMeasureTabItemEventArgs>(this.TabStripMeasureTabItem);
                this._TabStrip.PreRenderTabItem += new EventHandler<SuperTabPreRenderTabItemEventArgs>(this.TabStripPreRenderTabItem);
                this._TabStrip.PostRenderTabItem += new EventHandler<SuperTabPostRenderTabItemEventArgs>(this.TabStripPostRenderTabItem);
                this._TabStrip.GetTabTextBounds += new EventHandler<SuperTabGetTabTextBoundsEventArgs>(this.TabStripGetTabTextBounds);
                this._TabStrip.GetTabImageBounds += new EventHandler<SuperTabGetTabImageBoundsEventArgs>(this.TabStripGetTabImageBounds);
                this._TabStrip.GetTabCloseBounds += new EventHandler<SuperTabGetTabCloseBoundsEventArgs>(this.TabStripGetTabCloseBounds);
                this._TabStrip.TabStripPaintBackground += new EventHandler<SuperTabStripPaintBackgroundEventArgs>(this.TabStripTabStripPaintBackground);
                this._TabStrip.TabStripTabColorChanged += new EventHandler<SuperTabStripTabColorChangedEventArgs>(this.TabStripTabColorChanged);
                this._TabStrip.MouseUp += new MouseEventHandler(this.TabStrip_MouseUp);
                this._TabStrip.MouseDown += new MouseEventHandler(this.TabStrip_MouseDown);
                this._TabStrip.MouseMove += new MouseEventHandler(this.TabStrip_MouseMove);
                this._TabStrip.MouseClick += new MouseEventHandler(this.TabStrip_MouseClick);
                this._TabStrip.MouseDoubleClick += new MouseEventHandler(this.TabStrip_MouseDoubleClick);
                this._TabStrip.MouseEnter += new EventHandler(this.TabStrip_MouseEnter);
                this._TabStrip.MouseHover += new EventHandler(this.TabStrip_MouseHover);
                this._TabStrip.MouseLeave += new EventHandler(this.TabStrip_MouseLeave);
            }
            else
            {
                this._TabStrip.TabItemOpen -= new EventHandler<SuperTabStripTabItemOpenEventArgs>(this.TabStripTabItemOpen);
                this._TabStrip.TabItemClose -= new EventHandler<SuperTabStripTabItemCloseEventArgs>(this.TabStripTabItemClose);
                this._TabStrip.TabRemoved -= new EventHandler<SuperTabStripTabRemovedEventArgs>(this.TabStripTabRemoved);
                this._TabStrip.TabMoving -= new EventHandler<SuperTabStripTabMovingEventArgs>(this.TabStripTabMoving);
                this._TabStrip.TabMoved -= new EventHandler<SuperTabStripTabMovedEventArgs>(this.TabStripTabMoved);
                this._TabStrip.SelectedTabChanging -= new EventHandler<SuperTabStripSelectedTabChangingEventArgs>(this.TabStripSelectedTabChanging);
                this._TabStrip.SelectedTabChanged -= new EventHandler<SuperTabStripSelectedTabChangedEventArgs>(this.TabStripSelectedTabChanged);
                this._TabStrip.GetTabItemPath -= new EventHandler<SuperTabGetTabItemPathEventArgs>(this.TabStripItemGetTabItemPath);
                this._TabStrip.GetTabItemContentRectangle -= new EventHandler<SuperTabGetTabItemContentRectangleEventArgs>(this.TabStripItemGetTabItemContentRectangle);
                this._TabStrip.BeforeTabDisplay -= new EventHandler<SuperTabStripBeforeTabDisplayEventArgs>(this.TabStripBeforeTabDisplay);
                this._TabStrip.MeasureTabItem -= new EventHandler<SuperTabMeasureTabItemEventArgs>(this.TabStripMeasureTabItem);
                this._TabStrip.PreRenderTabItem -= new EventHandler<SuperTabPreRenderTabItemEventArgs>(this.TabStripPreRenderTabItem);
                this._TabStrip.PostRenderTabItem -= new EventHandler<SuperTabPostRenderTabItemEventArgs>(this.TabStripPostRenderTabItem);
                this._TabStrip.GetTabTextBounds -= new EventHandler<SuperTabGetTabTextBoundsEventArgs>(this.TabStripGetTabTextBounds);
                this._TabStrip.GetTabImageBounds -= new EventHandler<SuperTabGetTabImageBoundsEventArgs>(this.TabStripGetTabImageBounds);
                this._TabStrip.GetTabCloseBounds -= new EventHandler<SuperTabGetTabCloseBoundsEventArgs>(this.TabStripGetTabCloseBounds);
                this._TabStrip.TabStripPaintBackground -= new EventHandler<SuperTabStripPaintBackgroundEventArgs>(this.TabStripTabStripPaintBackground);
                this._TabStrip.TabStripTabColorChanged -= new EventHandler<SuperTabStripTabColorChangedEventArgs>(this.TabStripTabColorChanged);
                this._TabStrip.MouseUp -= new MouseEventHandler(this.TabStrip_MouseUp);
                this._TabStrip.MouseDown -= new MouseEventHandler(this.TabStrip_MouseDown);
                this._TabStrip.MouseMove -= new MouseEventHandler(this.TabStrip_MouseMove);
                this._TabStrip.MouseClick -= new MouseEventHandler(this.TabStrip_MouseClick);
                this._TabStrip.MouseDoubleClick -= new MouseEventHandler(this.TabStrip_MouseDoubleClick);
                this._TabStrip.MouseEnter -= new EventHandler(this.TabStrip_MouseEnter);
                this._TabStrip.MouseHover -= new EventHandler(this.TabStrip_MouseHover);
                this._TabStrip.MouseLeave -= new EventHandler(this.TabStrip_MouseLeave);
            }
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (!base.DesignMode)
            {
                SuperTabControlPanel control = e.Control as SuperTabControlPanel;
                if (control != null)
                {
                    if (control.TabItem != null)
                    {
                        if (!this.Tabs.Contains(control.TabItem) || !ReferenceEquals(this.SelectedTab, control.TabItem))
                        {
                            control.Visible = false;
                        }
                        else
                        {
                            control.Visible = true;
                            control.BringToFront();
                        }
                    }
                    else
                    {
                        control.Visible = false;
                    }
                }
            }
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);
            SuperTabControlPanel control = e.Control as SuperTabControlPanel;
            if ((control != null) && ((control.TabItem != null) && this.Tabs.Contains(control.TabItem)))
            {
                this.Tabs.Remove(control.TabItem);
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            if (this.TabStripTabStop)
            {
                this.TabStrip.Focus();
            }
            base.OnGotFocus(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            BarUtilities.InvokeDelayed(delegate {
                if ((this._TabStrip.Dock == DockStyle.Top) || (this._TabStrip.Dock == DockStyle.Bottom))
                {
                    this._TabStrip.Width = base.ClientRectangle.Width;
                }
                else if ((this._TabStrip.Dock == DockStyle.Left) || (this._TabStrip.Dock == DockStyle.Right))
                {
                    this._TabStrip.Height = base.ClientRectangle.Height;
                }
            }, 100);
            base.OnHandleCreated(e);
        }

        protected override void OnSystemColorsChanged(EventArgs e)
        {
            base.OnSystemColorsChanged(e);
            Application.DoEvents();
            this.RefreshPanelsStyle();
        }

        public void RecalcLayout()
        {
            this._TabStrip.RecalcLayout();
        }

        internal void RefreshPanelsStyle()
        {
            if (!this._Initializing)
            {
                foreach (Control control in base.Controls)
                {
                    if (control is SuperTabControlPanel)
                    {
                        this.ApplyPanelStyle(control as SuperTabControlPanel);
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFixedTabSize()
        {
            TypeDescriptor.GetProperties(this)["FixedTabSize"].SetValue(this, Size.Empty);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectedTabFont()
        {
            this._TabStrip.ResetSelectedTabFont();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTabFont()
        {
            this._TabStrip.ResetTabFont();
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTabStripColor()
        {
            this._TabStrip.TabStripColor = new SuperTabColorTable();
        }

        public bool SelectNextTab() => 
            this._TabStrip.SelectNextTab();

        public bool SelectPreviousTab() => 
            this._TabStrip.SelectPreviousTab();

        private void SetTabDocking(eTabStripAlignment value)
        {
            this._TabStrip.SuspendLayout();
            try
            {
                switch (value)
                {
                    case eTabStripAlignment.Left:
                        this._TabStrip.Dock = DockStyle.Left;
                        break;

                    case eTabStripAlignment.Right:
                        this._TabStrip.Dock = DockStyle.Right;
                        break;

                    case eTabStripAlignment.Top:
                        this._TabStrip.Dock = DockStyle.Top;
                        break;

                    case eTabStripAlignment.Bottom:
                        this._TabStrip.Dock = DockStyle.Bottom;
                        break;

                    default:
                        break;
                }
                this._TabStrip.SendToBack();
            }
            finally
            {
                this._TabStrip.ResumeLayout(true);
            }
            this.RefreshPanelsStyle();
            this.RecalcLayout();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFixedTabSize() => 
            this._TabStrip.ShouldSerializeFixedTabSize();

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeSelectedTabFont() => 
            this._TabStrip.ShouldSerializeSelectedTabFont();

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabFont() => 
            this._TabStrip.ShouldSerializeTabFont();

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTabStripColor() => 
            !this._TabStrip.TabStripColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
        {
            this.RefreshPanelsStyle();
        }

        void ISupportInitialize.BeginInit()
        {
            this._Initializing = true;
        }

        void ISupportInitialize.EndInit()
        {
            this._Initializing = false;
            this.RefreshPanelsStyle();
            SuperTabItem newSelectTab = this._TabStrip.TabStripItem.GetNewSelectTab(this._LoadSelectedTabIndex);
            if (newSelectTab != null)
            {
                this.SelectedTab = newSelectTab;
                if ((this._TabStrip.SelectedTab != null) && (this._TabStrip.SelectedTab.AttachedControl != null))
                {
                    this._TabStrip.SelectedTab.AttachedControl.Visible = true;
                    this._TabStrip.SelectedTab.AttachedControl.BringToFront();
                }
            }
            if (base.DesignMode && (this.SelectedTab != null))
            {
                foreach (BaseItem item2 in this._TabStrip.Tabs)
                {
                    SuperTabItem objA = item2 as SuperTabItem;
                    if ((objA != null) && (!ReferenceEquals(objA, this.SelectedTab) && (objA.AttachedControl != null)))
                    {
                        objA.AttachedControl.Visible = false;
                    }
                }
            }
            this._LoadSelectedTabIndex = -1;
        }

        private void TabStrip_MouseClick(object sender, MouseEventArgs e)
        {
            if (this.TabStripMouseClick != null)
            {
                this.TabStripMouseClick(sender, e);
            }
        }

        private void TabStrip_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (this.TabStripMouseDoubleClick != null)
            {
                this.TabStripMouseDoubleClick(sender, e);
            }
        }

        private void TabStrip_MouseDown(object sender, MouseEventArgs e)
        {
            if (this.TabStripMouseDown != null)
            {
                this.TabStripMouseDown(sender, e);
            }
        }

        private void TabStrip_MouseEnter(object sender, EventArgs e)
        {
            if (this.TabStripMouseEnter != null)
            {
                this.TabStripMouseEnter(sender, e);
            }
        }

        private void TabStrip_MouseHover(object sender, EventArgs e)
        {
            if (this.TabStripMouseHover != null)
            {
                this.TabStripMouseHover(sender, e);
            }
        }

        private void TabStrip_MouseLeave(object sender, EventArgs e)
        {
            if (this.TabStripMouseLeave != null)
            {
                this.TabStripMouseLeave(sender, e);
            }
        }

        private void TabStrip_MouseMove(object sender, MouseEventArgs e)
        {
            if (this.TabStripMouseMove != null)
            {
                this.TabStripMouseMove(sender, e);
            }
        }

        private void TabStrip_MouseUp(object sender, MouseEventArgs e)
        {
            if (this.TabStripMouseUp != null)
            {
                this.TabStripMouseUp(sender, e);
            }
        }

        private void TabStripBeforeTabDisplay(object sender, SuperTabStripBeforeTabDisplayEventArgs e)
        {
            if (this.BeforeTabDisplay != null)
            {
                this.BeforeTabDisplay(this, e);
            }
        }

        private void TabStripGetTabCloseBounds(object sender, SuperTabGetTabCloseBoundsEventArgs e)
        {
            if (this.GetTabCloseBounds != null)
            {
                this.GetTabCloseBounds(this, e);
            }
        }

        private void TabStripGetTabImageBounds(object sender, SuperTabGetTabImageBoundsEventArgs e)
        {
            if (this.GetTabImageBounds != null)
            {
                this.GetTabImageBounds(this, e);
            }
        }

        private void TabStripGetTabTextBounds(object sender, SuperTabGetTabTextBoundsEventArgs e)
        {
            if (this.GetTabTextBounds != null)
            {
                this.GetTabTextBounds(this, e);
            }
        }

        private void TabStripItemGetTabItemContentRectangle(object sender, SuperTabGetTabItemContentRectangleEventArgs e)
        {
            if (this.GetTabItemContentRectangle != null)
            {
                this.GetTabItemContentRectangle(this, e);
            }
        }

        private void TabStripItemGetTabItemPath(object sender, SuperTabGetTabItemPathEventArgs e)
        {
            if (this.GetTabItemPath != null)
            {
                this.GetTabItemPath(this, e);
            }
        }

        private void TabStripMeasureTabItem(object sender, SuperTabMeasureTabItemEventArgs e)
        {
            if (this.MeasureTabItem != null)
            {
                this.MeasureTabItem(this, e);
            }
        }

        private void TabStripPostRenderTabItem(object sender, SuperTabPostRenderTabItemEventArgs e)
        {
            if (this.PostRenderTabItem != null)
            {
                this.PostRenderTabItem(this, e);
            }
        }

        private void TabStripPreRenderTabItem(object sender, SuperTabPreRenderTabItemEventArgs e)
        {
            if (this.PreRenderTabItem != null)
            {
                this.PreRenderTabItem(this, e);
            }
        }

        private void TabStripSelectedTabChanged(object sender, SuperTabStripSelectedTabChangedEventArgs e)
        {
            if (this.SelectedTabChanged != null)
            {
                this.SelectedTabChanged(this, e);
            }
        }

        private void TabStripSelectedTabChanging(object sender, SuperTabStripSelectedTabChangingEventArgs e)
        {
            if (this.SelectedTabChanging != null)
            {
                this.SelectedTabChanging(this, e);
            }
        }

        private void TabStripTabColorChanged(object sender, SuperTabStripTabColorChangedEventArgs e)
        {
            SuperTabControlPanel attachedControl = e.Tab.AttachedControl as SuperTabControlPanel;
            if (attachedControl != null)
            {
                this.ApplyPanelStyle(attachedControl);
            }
        }

        private void TabStripTabItemClose(object sender, SuperTabStripTabItemCloseEventArgs e)
        {
            if (this.TabItemClose != null)
            {
                this.TabItemClose(this, e);
            }
        }

        private void TabStripTabItemOpen(object sender, SuperTabStripTabItemOpenEventArgs e)
        {
            if (this.TabItemOpen != null)
            {
                this.TabItemOpen(this, e);
            }
        }

        private void TabStripTabMoved(object sender, SuperTabStripTabMovedEventArgs e)
        {
            if (this.TabMoved != null)
            {
                this.TabMoved(this, e);
            }
        }

        private void TabStripTabMoving(object sender, SuperTabStripTabMovingEventArgs e)
        {
            if (this.TabMoving != null)
            {
                this.TabMoving(this, e);
            }
        }

        private void TabStripTabRemoved(object sender, SuperTabStripTabRemovedEventArgs e)
        {
            if (this.TabRemoved != null)
            {
                this.TabRemoved(this, e);
            }
        }

        private void TabStripTabStripPaintBackground(object sender, SuperTabStripPaintBackgroundEventArgs e)
        {
            if (this.TabStripPaintBackground != null)
            {
                this.TabStripPaintBackground(this, e);
            }
        }

        [Category("Behavior"), DefaultValue(true), Description("Gets or sets whether TabStrip will get focus when Tab key is used.")]
        public bool TabStripTabStop
        {
            get => 
                this.TabStrip.TabStop;
            set => 
                this.TabStrip.TabStop = value;
        }

        [Description("Gets or sets whether anti-aliasing is used while painting."), Browsable(true), DefaultValue(true), Category("Appearance")]
        public bool AntiAlias
        {
            get => 
                this._TabStrip.AntiAlias;
            set => 
                this._TabStrip.AntiAlias = value;
        }

        [DefaultValue(true), Description("Indicates whether tab is automatically closed when close button is clicked."), Browsable(true), Category("Close Button")]
        public bool AutoCloseTabs
        {
            get => 
                this._TabStrip.AutoCloseTabs;
            set => 
                this._TabStrip.AutoCloseTabs = value;
        }

        [DevCoBrowsable(true), Browsable(true), DefaultValue(true), Description("Indicates whether the tab's visible close button is displayed for every tab state."), Category("Close Button")]
        public bool CloseButtonOnTabsAlwaysDisplayed
        {
            get => 
                this._TabStrip.CloseButtonOnTabsAlwaysDisplayed;
            set => 
                this._TabStrip.CloseButtonOnTabsAlwaysDisplayed = value;
        }

        [Description("Indicates whether close button is visible on each tab."), Browsable(true), DefaultValue(false), DevCoBrowsable(true), Category("Close Button")]
        public bool CloseButtonOnTabsVisible
        {
            get => 
                this._TabStrip.CloseButtonOnTabsVisible;
            set => 
                this._TabStrip.CloseButtonOnTabsVisible = value;
        }

        [Browsable(true), Description("Indicates the position of the tab close button."), DefaultValue(1), DevCoBrowsable(true), Category("Close Button")]
        public eTabCloseButtonPosition CloseButtonPosition
        {
            get => 
                this._TabStrip.CloseButtonPosition;
            set => 
                this._TabStrip.CloseButtonPosition = value;
        }

        [Category("Close Button"), Description("Indicates the custom tab Close button image."), Browsable(true), DefaultValue((string) null)]
        public Image TabCloseButtonNormal
        {
            get => 
                this._TabStrip.TabCloseButtonNormal;
            set => 
                this._TabStrip.TabCloseButtonNormal = value;
        }

        [Browsable(true), Category("Close Button"), Description("Indicates custom Close button image that is used on tabs when the mouse is over the close button."), DefaultValue((string) null)]
        public Image TabCloseButtonHot
        {
            get => 
                this._TabStrip.TabCloseButtonHot;
            set => 
                this._TabStrip.TabCloseButtonHot = value;
        }

        [Description("Indicates custom Close button image that is used on tabs when the button has been pressed."), Browsable(true), DefaultValue((string) null), Category("Close Button")]
        public Image TabCloseButtonPressed
        {
            get => 
                this._TabStrip.TabCloseButtonPressed;
            set => 
                this._TabStrip.TabCloseButtonPressed = value;
        }

        [Description("Gets the TabStrip ControlBox."), Browsable(true), Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SuperTabControlBox ControlBox =>
            this._TabStrip.ControlBox;

        [Category("Behavior"), Browsable(true), DevCoBrowsable(true), Description("Specifies whether the only Text displayed is for the SelectedTab."), DefaultValue(false)]
        public bool DisplaySelectedTextOnly
        {
            get => 
                this._TabStrip.DisplaySelectedTextOnly;
            set => 
                this._TabStrip.DisplaySelectedTextOnly = value;
        }

        [Browsable(true), DefaultValue(true), Category("Appearance"), Description("Indicates whether text is drawn horizontally regardless of tab orientation.")]
        public bool HorizontalText
        {
            get => 
                this._TabStrip.HorizontalText;
            set => 
                this._TabStrip.HorizontalText = value;
        }

        [Description("Indicates the default alignment of the Image within the tab."), Category("Appearance"), DefaultValue(-1)]
        public FastReport.DevComponents.DotNetBar.ImageAlignment ImageAlignment
        {
            get => 
                this._TabStrip.ImageAlignment;
            set => 
                this._TabStrip.ImageAlignment = value;
        }

        [Description("Indicates the ImageList used by the TabStrip and its tab items."), Category("Appearance"), DefaultValue((string) null), Browsable(true), DevCoBrowsable(true)]
        public System.Windows.Forms.ImageList ImageList
        {
            get => 
                this._TabStrip.ImageList;
            set => 
                this._TabStrip.ImageList = value;
        }

        [Category("Layout"), Browsable(true), Description("Indicates BaseItem tab padding in pixels."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public FastReport.DevComponents.DotNetBar.Padding ItemPadding
        {
            get => 
                this._TabStrip.ItemPadding;
            set => 
                this._TabStrip.ItemPadding = value;
        }

        [Browsable(true), DefaultValue(false), Category("Layout"), Description("Indicates whether vertical tab text is rotated 180 degrees.")]
        public bool RotateVerticalText
        {
            get => 
                this._TabStrip.RotateVerticalText;
            set => 
                this._TabStrip.RotateVerticalText = value;
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SuperTabControlPanel SelectedPanel
        {
            get => 
                (this._TabStrip.SelectedTab == null) ? null : (this._TabStrip.SelectedTab.AttachedControl as SuperTabControlPanel);
            set
            {
                if ((value != null) && (base.Controls.Contains(value) && ((value.TabItem != null) && this.Tabs.Contains(value.TabItem))))
                {
                    this._TabStrip.SelectedTab = value.TabItem;
                }
            }
        }

        [Browsable(true), Description("Indicates whether a focus rectangle is displayed when tab has input focus."), DefaultValue(false), Category("Behavior")]
        public bool ShowFocusRectangle
        {
            get => 
                this._TabStrip.ShowFocusRectangle;
            set => 
                this._TabStrip.ShowFocusRectangle = value;
        }

        [Browsable(true), Category("Appearance"), Description("Indicates the fixed tab size in pixels. Either Height, Width, or both can be set.")]
        public Size FixedTabSize
        {
            get => 
                this._TabStrip.FixedTabSize;
            set => 
                this._TabStrip.FixedTabSize = value;
        }

        [Browsable(false)]
        public bool IsTabDragging =>
            this._TabStrip.IsTabDragging;

        [Category("Behavior"), Description("Indicates whether the control tabs can be reordered through the user interface."), Browsable(true), DevCoBrowsable(true)]
        public bool ReorderTabsEnabled
        {
            get => 
                this._TabStrip.ReorderTabsEnabled;
            set => 
                this._TabStrip.ReorderTabsEnabled = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DevCoBrowsable(false), Category("Behavior")]
        public SuperTabItem SelectedTab
        {
            get => 
                this._TabStrip.SelectedTab;
            set => 
                this._TabStrip.SelectedTab = value;
        }

        [Localizable(true), DefaultValue((string) null), Description("Indicates the selected tab Font"), DevCoBrowsable(true), Browsable(true), Category("Style")]
        public Font SelectedTabFont
        {
            get => 
                this._TabStrip.SelectedTabFont;
            set => 
                this._TabStrip.SelectedTabFont = value;
        }

        [Browsable(true), DevCoBrowsable(true), Category("Behavior"), Description("Indicates the index of the selected tab.")]
        public int SelectedTabIndex
        {
            get => 
                this._TabStrip.SelectedTabIndex;
            set
            {
                if (this._Initializing)
                {
                    this._LoadSelectedTabIndex = value;
                }
                else
                {
                    this._TabStrip.SelectedTabIndex = value;
                }
            }
        }

        [Browsable(true), DefaultValue(2), DevCoBrowsable(true), Category("Appearance"), Description("Indicates the tab alignment within the Tab-Strip control.")]
        public eTabStripAlignment TabAlignment
        {
            get => 
                this._TabStrip.TabAlignment;
            set
            {
                if (this._TabStrip.TabAlignment != value)
                {
                    this._TabStrip.TabAlignment = value;
                    this.SetTabDocking(value);
                }
            }
        }

        [Localizable(true), DefaultValue((string) null), Description("Indicates the tab Font"), DevCoBrowsable(true), Category("Style"), Browsable(true)]
        public Font TabFont
        {
            get => 
                this._TabStrip.TabFont;
            set => 
                this._TabStrip.TabFont = value;
        }

        [Description("Indicates the Horizontal spacing around tab elements."), Browsable(true), DefaultValue(5), Category("Appearance")]
        public int TabHorizontalSpacing
        {
            get => 
                this._TabStrip.TabHorizontalSpacing;
            set => 
                this._TabStrip.TabHorizontalSpacing = value;
        }

        [DefaultValue(0), Browsable(true), Category("Appearance"), Description("Indicates the type of the tab layout.")]
        public eSuperTabLayoutType TabLayoutType
        {
            get => 
                this._TabStrip.TabLayoutType;
            set => 
                this._TabStrip.TabLayoutType = value;
        }

        [Category("Data"), Editor("FastReport.DevComponents.DotNetBar.Design.SuperTabControlTabsEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Indicates the collection of Tabs.")]
        public SubItemsCollection Tabs =>
            this._TabStrip.Tabs;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SuperTabStrip TabStrip =>
            this._TabStrip;

        [Browsable(true), Category("Appearance"), Description("Indicates the Color of the TabStrip.")]
        public SuperTabColorTable TabStripColor
        {
            get => 
                this._TabStrip.TabStripColor;
            set => 
                this._TabStrip.TabStripColor = value;
        }

        [Browsable(true), DefaultValue(0), Category("Appearance"), Description("Indicates the tab style."), DevCoBrowsable(true)]
        public eSuperTabStyle TabStyle
        {
            get => 
                this._TabStrip.TabStyle;
            set
            {
                if (this._TabStrip.TabStyle != value)
                {
                    this._TabStrip.TabStyle = value;
                    this.RefreshPanelsStyle();
                }
            }
        }

        [Category("Appearance"), DefaultValue(4), Description("Indicates the Vertical spacing around tab elements."), Browsable(true)]
        public int TabVerticalSpacing
        {
            get => 
                this._TabStrip.TabVerticalSpacing;
            set => 
                this._TabStrip.TabVerticalSpacing = value;
        }

        [DefaultValue(true), Description("Indicates whether tabs are visible"), Category("Appearance")]
        public bool TabsVisible
        {
            get => 
                this._TabsVisible;
            set
            {
                if (this._TabsVisible != value)
                {
                    this._TabsVisible = value;
                    this._TabStrip.Visible = value;
                    this.RefreshPanelsStyle();
                }
            }
        }

        [Browsable(true), DevCoBrowsable(true), Category("Layout"), Description("Indicates tab text alignment."), DefaultValue(0)]
        public eItemAlignment TextAlignment
        {
            get => 
                this._TabStrip.TextAlignment;
            set => 
                this._TabStrip.TextAlignment = value;
        }

        protected override Size DefaultSize =>
            new Size(200, 100);

        [Category("Behavior"), Description("Indicates whether Form.Validate is called and checked before selected tab is changed."), DefaultValue(true)]
        public bool ValidateFormOnTabSelection
        {
            get => 
                this._ValidateFormOnTabSelection;
            set => 
                this._ValidateFormOnTabSelection = value;
        }
    }
}

