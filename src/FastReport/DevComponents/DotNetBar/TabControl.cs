namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.TabControlDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true)]
    public class TabControl : Control, ISupportInitialize
    {
        private FastReport.DevComponents.DotNetBar.TabStrip.SelectedTabChangedEventHandler SelectedTabChanged;
        private FastReport.DevComponents.DotNetBar.TabStrip.SelectedTabChangingEventHandler SelectedTabChanging;
        private FastReport.DevComponents.DotNetBar.TabStrip.TabMovedEventHandler TabMoved;
        private FastReport.DevComponents.DotNetBar.TabStrip.UserActionEventHandler NavigateBack;
        private FastReport.DevComponents.DotNetBar.TabStrip.UserActionEventHandler NavigateForward;
        private FastReport.DevComponents.DotNetBar.TabStrip.UserActionEventHandler TabItemClose;
        private EventHandler TabItemOpen;
        private EventHandler BeforeTabDisplay;
        private EventHandler TabRemoved;
        private FastReport.DevComponents.DotNetBar.TabStrip tabStrip1;
        private Timer m_ClickTimer;
        private bool m_AutoCloseTabs;
        private bool m_TabStripVisible;
        private int m_LoadSelectedTabIndex;
        private bool m_SyncingTabStripSize;
        private Container components;
        private bool m_DelayedSync;
        private bool _ControlTabNavigationEnabled;
        private bool m_Initializing;

        public event EventHandler BeforeTabDisplay;

        public event FastReport.DevComponents.DotNetBar.TabStrip.UserActionEventHandler NavigateBack;

        public event FastReport.DevComponents.DotNetBar.TabStrip.UserActionEventHandler NavigateForward;

        public event FastReport.DevComponents.DotNetBar.TabStrip.SelectedTabChangedEventHandler SelectedTabChanged;

        public event FastReport.DevComponents.DotNetBar.TabStrip.SelectedTabChangingEventHandler SelectedTabChanging;

        public event FastReport.DevComponents.DotNetBar.TabStrip.UserActionEventHandler TabItemClose;

        public event EventHandler TabItemOpen;

        public event FastReport.DevComponents.DotNetBar.TabStrip.TabMovedEventHandler TabMoved;

        public event EventHandler TabRemoved;

        public TabControl();
        public void ApplyDefaultPanelStyle(TabControlPanel panel);
        private void CreateSyncSizeTimer();
        public TabItem CreateTab(string tabText);
        public TabItem CreateTab(string tabText, int insertAt);
        private void DelayedInvokeTimerTick(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        private void InitializeComponent();
        protected virtual void InvokeBeforeTabDisplay(EventArgs e);
        private void InvokeDelayed(MethodInvoker method);
        protected virtual void InvokeNavigateBack(TabStripActionEventArgs e);
        protected virtual void InvokeNavigateForward(TabStripActionEventArgs e);
        protected virtual void InvokeSelectedTabChanged(TabStripTabChangedEventArgs e);
        protected virtual void InvokeSelectedTabChanging(TabStripTabChangingEventArgs e);
        protected virtual void InvokeTabItemClose(TabStripActionEventArgs e);
        protected virtual void InvokeTabItemOpen(EventArgs e);
        protected virtual void InvokeTabMoved(TabStripTabMovedEventArgs e);
        protected virtual void InvokeTabRemoved(EventArgs e);
        protected override void OnControlAdded(ControlEventArgs e);
        protected override void OnControlRemoved(ControlEventArgs e);
        protected override void OnGotFocus(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnParentChanged(EventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnSystemColorsChanged(EventArgs e);
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        public void RecalcLayout();
        private void RefreshPanelsStyle();
        public void ResetColorScheme();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFixedTabSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectedTabFont();
        public void ResumeLayout(bool performLayout);
        public bool SelectNextTab();
        public bool SelectPreviousTab();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeColorScheme();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFixedTabSize();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        private void SyncSizeTimerTick(object sender, EventArgs e);
        public void SyncTabStripSize();
        void ISupportInitialize.BeginInit();
        void ISupportInitialize.EndInit();
        private void tabStrip1_BeforeTabDisplay(object sender, EventArgs e);
        private void tabStrip1_NavigateBack(object sender, TabStripActionEventArgs e);
        private void tabStrip1_NavigateForward(object sender, TabStripActionEventArgs e);
        private void tabStrip1_SelectedTabChanged(object sender, TabStripTabChangedEventArgs e);
        private void tabStrip1_SelectedTabChanging(object sender, TabStripTabChangingEventArgs e);
        private void tabStrip1_TabItemAdded(object sender, EventArgs e);
        private void tabStrip1_TabItemClose(object sender, TabStripActionEventArgs e);
        private void tabStrip1_TabItemOpen(object sender, EventArgs e);
        private void tabStrip1_TabMoved(object sender, TabStripTabMovedEventArgs e);
        private void tabStrip1_TabRemoved(object sender, EventArgs e);
        private void tabStrip1_TabsCleared(object sender, EventArgs e);
        private void TabStripSizeRecalculated(object sender, EventArgs e);
        private void UpdateTabPanelStyle();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public virtual bool ValidateChildren();
        [Browsable(false)]
        public virtual bool ValidateChildren(ValidationConstraints validationConstraints);

        [Browsable(true), Description("Indicates the background color."), Category("Style")]
        public override Color BackColor { get; set; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.TabStripTabsEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Data"), Description("Returns the collection of Tabs.")]
        public TabsCollection Tabs { get; }

        [Description("Indicates whether tabs are visible"), Category("Appearance"), DefaultValue(true)]
        public bool TabsVisible { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.DevComponents.DotNetBar.TabStrip TabStrip { get; }

        [DefaultValue(false), Category("Behavior"), Description("Gets or sets whether TabStrip will get focus when Tab key is used.")]
        public bool TabStripTabStop { get; set; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Image BackgroundImage { get; set; }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether pressing Ctrl+Tab keys will cycle through the selected tabs.")]
        public bool ControlTabNavigationEnabled { get; set; }

        [Category("Appearance"), Browsable(true), DefaultValue(false), Description("Gets or sets whether tabs use anti-aliasing when painted.")]
        public bool AntiAlias { get; set; }

        [Browsable(true), DevCoBrowsable(true), Description("Indicates whether the tab scrolling is animanted."), Category("Behavior"), DefaultValue(true)]
        public bool Animate { get; set; }

        [Category("Behavior"), DefaultValue(true), Browsable(true), Description("Indicates whether system box that enables scrolling and closing of the tabs is automatically hidden when tab items size does not exceed the size of the control.")]
        public bool AutoHideSystemBox { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Behavior"), Description("Specifes whether end-user can reorder the tabs.")]
        public bool CanReorderTabs { get; set; }

        [Browsable(true), DefaultValue(false), Category("Close Button"), Description("Indicates whether tab is automatically closed when close button is clicked.")]
        public bool AutoCloseTabs { get; set; }

        [Browsable(true), DevCoBrowsable(true), Category("Close Button"), Description("Indicates whether the Close button that closes the active tab is visible."), DefaultValue(false)]
        public bool CloseButtonVisible { get; set; }

        [DevCoBrowsable(true), Description("Indicates whether close button is visible on each tab instead of in system box."), Browsable(true), DefaultValue(false), Category("Close Button")]
        public bool CloseButtonOnTabsVisible { get; set; }

        [Description("Indicates whether close button on tabs when visible is displayed for every tab state."), Browsable(true), DefaultValue(true), DevCoBrowsable(true), Category("Close Button")]
        public bool CloseButtonOnTabsAlwaysDisplayed { get; set; }

        [Browsable(true), Description("Indicates position of the close button displayed on each tab."), DefaultValue(0), DevCoBrowsable(true), Category("Close Button")]
        public eTabCloseButtonPosition CloseButtonPosition { get; set; }

        [Browsable(true), Description("Indicates custom image that is used on tabs as Close button that allows user to close the tab."), DefaultValue((string) null), Category("Close Button")]
        public Image TabCloseButtonNormal { get; set; }

        [Description("Indicates custom image that is used on tabs as Close button whem mouse is over the close button."), Browsable(true), DefaultValue((string) null), Category("Close Button")]
        public Image TabCloseButtonHot { get; set; }

        [DefaultValue(false), Description("Specifes whether only selected tab is displaying it's text."), Browsable(true), DevCoBrowsable(true), Category("Behavior")]
        public bool DisplaySelectedTextOnly { get; set; }

        [DevCoBrowsable(true), DefaultValue((string) null), Browsable(true), Category("Appearance")]
        public System.Windows.Forms.ImageList ImageList { get; set; }

        [Browsable(false), DevCoBrowsable(false), DefaultValue(0), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ScrollOffset { get; set; }

        [Description("Specifies the Tab Control style."), Category("Appearance"), Browsable(true), DefaultValue(3), DevCoBrowsable(true)]
        public eTabStripStyle Style { get; set; }

        [DevCoBrowsable(true), DefaultValue(false), Category("Appearance"), Description("Specifies whether tab is drawn using Themes when running on OS that supports themes like Windows XP."), Browsable(true)]
        public virtual bool ThemeAware { get; set; }

        [DevCoBrowsable(true), Browsable(true), Category("Behavior"), Description("Indicates whether tabs are scrolled continuously while mouse is pressed over the scroll tab button."), DefaultValue(false)]
        public virtual bool TabScrollAutoRepeat { get; set; }

        [DevCoBrowsable(true), DefaultValue(300), Category("Behavior"), Description("Indicates auto-repeat interval for the tab scrolling while mouse button is kept pressed over the scroll tab button."), Browsable(true)]
        public virtual int TabScrollRepeatInterval { get; set; }

        [Category("Style"), Browsable(true), DevCoBrowsable(true), Description("Gets or sets Tab Color Scheme."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public TabColorScheme ColorScheme { get; set; }

        [Category("Appearance"), Browsable(true), DevCoBrowsable(true), DefaultValue(2), Description("Indicates the tab alignment within the Tab-Strip control.")]
        public eTabStripAlignment TabAlignment { get; set; }

        [DevCoBrowsable(false), Category("Behavior"), Description("Indicates selected tab."), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TabItem SelectedTab { get; set; }

        [DevCoBrowsable(true), Description("Gets or sets the selected tab Font"), Browsable(true), DefaultValue((string) null), Category("Style")]
        public Font SelectedTabFont { get; set; }

        [DefaultValue(true), Description("Indicates whether focus rectangle is displayed on the tab when tab has input focus."), Category("Behavior"), Browsable(true)]
        public bool ShowFocusRectangle { get; set; }

        [DefaultValue(true), Description("Indicates whether keyboard navigation using Left and Right arrow keys to select tabs is enabled."), Category("Behavior")]
        public bool KeyboardNavigationEnabled { get; set; }

        [DevCoBrowsable(true), Category("Behavior"), Description("Indicates the index of selected tab."), Browsable(true)]
        public int SelectedTabIndex { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false)]
        public TabControlPanel SelectedPanel { get; set; }

        [Description("Indicates the type of the tab layout."), Category("Appearance"), Browsable(true), DefaultValue(0)]
        public eTabLayoutType TabLayoutType { get; set; }

        [Category("Appearance"), Description("Gets or sets the fixed tab size in pixels. Either Height or Width can be set or both."), Browsable(true)]
        public Size FixedTabSize { get; set; }
    }
}

