namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.SuperTabStripDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class SuperTabStrip : ItemControl, ISupportInitialize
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
        private EventHandler<SuperTabStripTabColorChangedEventArgs> TabStripTabColorChanged;
        private BaseItem _DesignTimeSelection;
        private SuperTabStripItem _TabStripItem;
        private bool _IsInitializing;
        private bool _Available;
        private BaseItem _ApplicationButton;
        private bool _RecalcLayoutInProgress;

        [Description("Occurs when a tab is about to be displayed.")]
        public event EventHandler<SuperTabStripBeforeTabDisplayEventArgs> BeforeTabDisplay;

        [Description("Occurs when the control needs to get the tab's Close Button Bounds.")]
        public event EventHandler<SuperTabGetTabCloseBoundsEventArgs> GetTabCloseBounds;

        [Description("Occurs when the control needs to get the tab's Image Bounds.")]
        public event EventHandler<SuperTabGetTabImageBoundsEventArgs> GetTabImageBounds;

        [Description("Occurs when the control needs a tab's Content Rectangle.")]
        public event EventHandler<SuperTabGetTabItemContentRectangleEventArgs> GetTabItemContentRectangle;

        [Description("Occurs when the control needs a tab's bordering path.")]
        public event EventHandler<SuperTabGetTabItemPathEventArgs> GetTabItemPath;

        [Description("Occurs when the control needs to get the tab's Text Bounds.")]
        public event EventHandler<SuperTabGetTabTextBoundsEventArgs> GetTabTextBounds;

        [Description("Occurs when the control needs to measure a tab.")]
        public event EventHandler<SuperTabMeasureTabItemEventArgs> MeasureTabItem;

        [Description("Occurs After all tab rendering is complete.")]
        public event EventHandler<SuperTabPostRenderTabItemEventArgs> PostRenderTabItem;

        [Description("Occurs before any tab rendering is done.")]
        public event EventHandler<SuperTabPreRenderTabItemEventArgs> PreRenderTabItem;

        [Description("Occurs when the Selected tab has changed.")]
        public event EventHandler<SuperTabStripSelectedTabChangedEventArgs> SelectedTabChanged;

        [Description("Occurs when the Selected tab is changing.")]
        public event EventHandler<SuperTabStripSelectedTabChangingEventArgs> SelectedTabChanging;

        [Description("Occurs when a tab is about to Close.")]
        public event EventHandler<SuperTabStripTabItemCloseEventArgs> TabItemClose;

        [Description("Occurs when a tab is added to the Tabs collection.")]
        public event EventHandler<SuperTabStripTabItemOpenEventArgs> TabItemOpen;

        [Description("Occurs when a tab has been moved or dragged by the user.")]
        public event EventHandler<SuperTabStripTabMovedEventArgs> TabMoved;

        [Description("Occurs when a tab is being moved or dragged by the user.")]
        public event EventHandler<SuperTabStripTabMovingEventArgs> TabMoving;

        [Description("Occurs when a tab is removed from the Tabs collection.")]
        public event EventHandler<SuperTabStripTabRemovedEventArgs> TabRemoved;

        [Description("Occurs when the TabStrip background needs painted.")]
        public event EventHandler<SuperTabStripPaintBackgroundEventArgs> TabStripPaintBackground;

        [Description("Occurs when the TabStrip TabColor has changed.")]
        public event EventHandler<SuperTabStripTabColorChangedEventArgs> TabStripTabColorChanged;

        public SuperTabStrip();
        public void CloseTab(SuperTabItem tab);
        protected override void Dispose(bool disposing);
        public void EnsureVisible(SuperTabItem tab);
        public BaseItem GetItemFromPoint(Point pt);
        private SuperTabStrip.KeyDir GetKeyDir(Keys keys);
        protected override Rectangle GetKeyTipRectangle(Graphics g, BaseItem item, Font font, string keyTip);
        public SuperTabItem GetTabFromPoint(Point pt);
        private void HookEvents(bool hook);
        protected override bool IsInputKey(Keys keyData);
        protected override void OnGotFocus(EventArgs e);
        protected override void OnKeyDown(KeyEventArgs e);
        protected override void OnLostFocus(EventArgs e);
        protected override void OnResize(EventArgs e);
        protected override bool ProcessItemMnemonicKey(BaseItem item);
        public override bool ProcessMnemonicEx(char charCode);
        public override void RecalcLayout();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFixedTabSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectedTabFont();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTabFont();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetTabStripColor();
        public bool SelectNextTab();
        public bool SelectPreviousTab();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFixedTabSize();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeSelectedTabFont();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeTabFont();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeTabStripColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        void ISupportInitialize.BeginInit();
        void ISupportInitialize.EndInit();
        private void TabStripItem_BeforeTabDisplay(object sender, SuperTabStripBeforeTabDisplayEventArgs e);
        private void TabStripItem_GetTabCloseBounds(object sender, SuperTabGetTabCloseBoundsEventArgs e);
        private void TabStripItem_GetTabImageBounds(object sender, SuperTabGetTabImageBoundsEventArgs e);
        private void TabStripItem_GetTabItemContentRectangle(object sender, SuperTabGetTabItemContentRectangleEventArgs e);
        private void TabStripItem_GetTabItemPath(object sender, SuperTabGetTabItemPathEventArgs e);
        private void TabStripItem_GetTabTextBounds(object sender, SuperTabGetTabTextBoundsEventArgs e);
        private void TabStripItem_MeasureTabItem(object sender, SuperTabMeasureTabItemEventArgs e);
        private void TabStripItem_PostRenderTabItem(object sender, SuperTabPostRenderTabItemEventArgs e);
        private void TabStripItem_PreRenderTabItem(object sender, SuperTabPreRenderTabItemEventArgs e);
        private void TabStripItem_SelectedTabChanged(object sender, SuperTabStripSelectedTabChangedEventArgs e);
        private void TabStripItem_SelectedTabChanging(object sender, SuperTabStripSelectedTabChangingEventArgs e);
        private void TabStripItem_TabItemClose(object sender, SuperTabStripTabItemCloseEventArgs e);
        private void TabStripItem_TabMoved(object sender, SuperTabStripTabMovedEventArgs e);
        private void TabStripItem_TabMoving(object sender, SuperTabStripTabMovingEventArgs e);
        private void TabStripItem_TabRemoved(object sender, SuperTabStripTabRemovedEventArgs e);
        private void TabStripItem_TabStripPaintBackground(object sender, SuperTabStripPaintBackgroundEventArgs e);
        private void TabStripItem_TabStripTabColorChanged(object sender, SuperTabStripTabColorChangedEventArgs e);
        private void TabStripItemTabItemOpen(object sender, SuperTabStripTabItemOpenEventArgs e);

        [Browsable(false)]
        public bool AutoSelectAttachedControl { get; set; }

        [Description("Indicates whether tab is automatically closed when close button is clicked."), Browsable(true), DefaultValue(true), Category("Close Button")]
        public bool AutoCloseTabs { get; set; }

        [Category("Close Button"), DevCoBrowsable(true), Browsable(true), Description("Indicates whether the tab's visible close button is displayed for every tab state."), DefaultValue(true)]
        public bool CloseButtonOnTabsAlwaysDisplayed { get; set; }

        [Category("Close Button"), Description("Indicates whether close button is visible on each tab."), DefaultValue(false), DevCoBrowsable(true), Browsable(true)]
        public bool CloseButtonOnTabsVisible { get; set; }

        [Browsable(true), Description("Indicates the position of the tab close button."), DefaultValue(1), DevCoBrowsable(true), Category("Close Button")]
        public eTabCloseButtonPosition CloseButtonPosition { get; set; }

        [Browsable(true), Category("Close Button"), Description("Indicates the custom tab Close button image."), DefaultValue((string) null)]
        public Image TabCloseButtonNormal { get; set; }

        public Image TabCloseButtonHot { get; set; }

        [Description("Indicates custom Close button image that is used on tabs when the button has been pressed."), Browsable(true), Category("Close Button"), DefaultValue((string) null)]
        public Image TabCloseButtonPressed { get; set; }

        public bool Visible { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets the TabStrip ControlBox."), Category("Appearance"), Browsable(true)]
        public SuperTabControlBox ControlBox { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public BaseItem DesignTimeSelection { get; set; }

        [DefaultValue(false), Category("Behavior"), Browsable(true), Description("Specifies whether the only Text displayed is for the SelectedTab."), DevCoBrowsable(true)]
        public bool DisplaySelectedTextOnly { get; set; }

        [Category("Appearance"), DefaultValue(true), Browsable(true), Description("Indicates whether text is drawn horizontally regardless of tab orientation.")]
        public bool HorizontalText { get; set; }

        [Description("Indicates the default alignment of the Image within the tab."), DefaultValue(-1), Category("Appearance")]
        public FastReport.DevComponents.DotNetBar.ImageAlignment ImageAlignment { get; set; }

        [DevCoBrowsable(true), Category("Appearance"), DefaultValue((string) null), Browsable(true)]
        public System.Windows.Forms.ImageList ImageList { get; set; }

        [Description("Indicates BaseItem tab padding in pixels."), Category("Layout"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public Padding ItemPadding { get; set; }

        [Description("Indicates whether vertical tab text is rotated 180 degrees."), Category("Layout"), Browsable(true), DefaultValue(false)]
        public bool RotateVerticalText { get; set; }

        [Description("Indicates whether focus rectangle is displayed when tab has input focus."), Category("Behavior"), Browsable(true), DefaultValue(false)]
        public bool ShowFocusRectangle { get; set; }

        [Description("Indicates the fixed tab size in pixels. Either Height, Width, or both can be set."), Category("Appearance"), Browsable(true)]
        public Size FixedTabSize { get; set; }

        [Browsable(false)]
        public bool IsTabDragging { get; }

        [Category("Behavior"), Browsable(true), Description("Indicates whether the control tabs can be reordered through the user interface."), DevCoBrowsable(true)]
        public bool ReorderTabsEnabled { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), Category("Behavior"), DevCoBrowsable(false)]
        public SuperTabItem SelectedTab { get; set; }

        [Localizable(true), DefaultValue((string) null), Description("Indicates the selected tab Font"), DevCoBrowsable(true), Browsable(true), Category("Style")]
        public Font SelectedTabFont { get; set; }

        [Browsable(true), Description("Indicates the index of the selected tab."), DevCoBrowsable(true), Category("Behavior")]
        public int SelectedTabIndex { get; set; }

        [Category("Appearance"), Description("Indicates the tab alignment within the Tab-Strip control."), DevCoBrowsable(true), DefaultValue(2), Browsable(true)]
        public eTabStripAlignment TabAlignment { get; set; }

        [DevCoBrowsable(true), DefaultValue((string) null), Description("Indicates the tab Font"), Browsable(true), Localizable(true), Category("Style")]
        public Font TabFont { get; set; }

        [Description("Indicates the Horizontal spacing around tab elements."), Category("Appearance"), Browsable(true), DefaultValue(5)]
        public int TabHorizontalSpacing { get; set; }

        [Description("Indicates the type of the tab layout."), Browsable(true), Category("Appearance"), DefaultValue(0)]
        public eSuperTabLayoutType TabLayoutType { get; set; }

        [Category("Data"), Description("Returns the collection of Tabs."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Editor("FastReport.DevComponents.DotNetBar.Design.SuperTabStripTabsEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public SubItemsCollection Tabs { get; }

        [Browsable(true), Description("Indicates the Color of the TabStrip."), Category("Appearance")]
        public SuperTabColorTable TabStripColor { get; set; }

        [Browsable(true), DevCoBrowsable(true), DefaultValue(0), Category("Appearance"), Description("Indicates the tab style.")]
        public eSuperTabStyle TabStyle { get; set; }

        [Description("Indicates the Vertical spacing around tab elements."), DefaultValue(4), Category("Appearance"), Browsable(true)]
        public int TabVerticalSpacing { get; set; }

        [Browsable(false)]
        public SuperTabStripItem TabStripItem { get; }

        [Browsable(true), Description("Indicates tab text alignment."), DefaultValue(0), DevCoBrowsable(true), Category("Layout")]
        public eItemAlignment TextAlignment { get; set; }

        internal bool Available { get; }

        internal bool IsDesignMode { get; }

        internal bool IsInitializing { get; }

        internal SuperTabStripBaseDisplay TabDisplay { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BaseItem ApplicationButton { get; set; }

        protected override Size DefaultSize { get; }

        private enum KeyDir
        {
            public const SuperTabStrip.KeyDir None = SuperTabStrip.KeyDir.None;,
            public const SuperTabStrip.KeyDir Previous = SuperTabStrip.KeyDir.Previous;,
            public const SuperTabStrip.KeyDir Next = SuperTabStrip.KeyDir.Next;
        }
    }
}

