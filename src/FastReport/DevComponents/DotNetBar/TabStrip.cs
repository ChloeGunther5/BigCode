namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [DefaultEvent("SelectedTabChanged"), Designer("FastReport.DevComponents.DotNetBar.Design.TabStripDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ComVisible(false), ToolboxItem(true)]
    public class TabStrip : Control
    {
        private TabStrip.SelectedTabChangedEventHandler SelectedTabChanged;
        private TabStrip.SelectedTabChangingEventHandler SelectedTabChanging;
        private TabStrip.TabMovedEventHandler TabMoved;
        private TabStrip.UserActionEventHandler NavigateBack;
        private TabStrip.UserActionEventHandler NavigateForward;
        private TabStrip.UserActionEventHandler TabItemClose;
        private EventHandler TabItemOpen;
        private EventHandler BeforeTabDisplay;
        private EventHandler TabRemoved;
        private EventHandler TabsCleared;
        private EventHandler SizeRecalculated;
        private MeasureTabItemEventHandler MeasureTabItem;
        private RenderTabItemEventHandler PreRenderTabItem;
        private RenderTabItemEventHandler PostRenderTabItem;
        private eTabStripAlignment m_Alignment;
        private TabsCollection m_Tabs;
        private System.Windows.Forms.ImageList m_ImageList;
        private TabItem m_SelectedTab;
        private bool m_NeedRecalcSize;
        private bool m_TabDrag;
        private Bar m_DragBar;
        private bool m_IsDragging;
        private bool m_CanReorderTabs;
        private bool m_VariableTabWidth;
        private int m_ScrollOffset;
        private TabSystemBox m_TabSystemBox;
        private bool m_Animate;
        private bool m_MdiTabbedDocuments;
        private Form m_MdiForm;
        private bool m_MdiInitialized;
        private int m_MaxMdiCaptionLength;
        private bool m_ShowMdiChildIcon;
        private bool m_MdiAutoHide;
        private bool m_MdiNoFormActivateFlicker;
        private Font m_SelectedTabFont;
        private bool m_SelectedTabFontCustom;
        private bool m_DisplaySelectedTextOnly;
        private ThemeTab m_ThemeTab;
        private TabItem m_HotTab;
        private eTabStripStyle m_Style;
        private Color m_SelectedTabTextColor;
        private Color m_HotTextColor;
        private Color m_SeparatorColor;
        private Color m_SeparatorShadeColor;
        private bool m_TabScrollAutoRepeat;
        private int m_TabScrollRepeatInterval;
        private TabColorScheme m_ColorScheme;
        private TabItem m_DesignTimeSelection;
        private bool m_ShowFocusRectangle;
        private bool m_AutoHideSystemBox;
        private int MIN_TEXT_WIDTH;
        private int m_MultiLineSpacing;
        private eTabLayoutType m_TabLayoutType;
        private ToolTip m_ToolTip;
        private TabItem m_TooltipTab;
        private bool m_ThemeAware;
        private Rectangle m_TabItemsBounds;
        private Size m_FixedTabSize;
        private bool m_CloseButtonOnTabs;
        private eTabCloseButtonPosition m_CloseButtonPosition;
        private static Size default_close_button_size;
        private Size m_CloseButtonSize;
        private Image m_TabCloseButtonNormal;
        private Image m_TabCloseButtonHot;
        private bool m_CloseButtonOnTabsAlwaysDisplayed;
        private bool m_AntiAlias;
        private bool m_AutoSelectAttachedControl;
        private int m_TabHeight;
        private bool _KeyboardNavigationEnabled;
        private Point _MouseDownPoint;
        private bool m_MovingTab;
        private Cursor _OldCursor;
        private Cursor _TabDragCursor;
        internal bool _IgnoreBeforeTabDisplayEvent;

        public event EventHandler BeforeTabDisplay;

        public event MeasureTabItemEventHandler MeasureTabItem;

        public event TabStrip.UserActionEventHandler NavigateBack;

        public event TabStrip.UserActionEventHandler NavigateForward;

        public event RenderTabItemEventHandler PostRenderTabItem;

        public event RenderTabItemEventHandler PreRenderTabItem;

        public event TabStrip.SelectedTabChangedEventHandler SelectedTabChanged;

        public event TabStrip.SelectedTabChangingEventHandler SelectedTabChanging;

        internal event EventHandler SizeRecalculated;

        public event TabStrip.UserActionEventHandler TabItemClose;

        public event EventHandler TabItemOpen;

        public event TabStrip.TabMovedEventHandler TabMoved;

        public event EventHandler TabRemoved;

        public event EventHandler TabsCleared;

        static TabStrip();
        public TabStrip();
        internal void ClipExcludeSystemBox(Graphics g);
        private void CloseSelectedTab();
        private void ColorSchemeChanged(object sender, EventArgs e);
        protected override AccessibleObject CreateAccessibilityInstance();
        protected override void Dispose(bool disposing);
        private void DisposeThemes();
        private void DrawThemedTab(Graphics g, Rectangle tabRect, TabItem tab, eTextFormat strFormat, Rectangle rClip, bool drawBack, bool drawInner);
        public void EnsureVisible(TabItem tab);
        private void FormTextChanged(object sender, EventArgs e);
        private void FormVisibleChanged(object sender, EventArgs e);
        internal Color GetBackColorFlat();
        private Rectangle GetBackgroundArea(Rectangle r);
        private bool GetDesignMode();
        private TabItem GetFirstVisibleTabItem();
        private Rectangle GetFocusRectangle(Rectangle rText);
        private string GetFormText(Form form);
        private MdiClient GetMdiClient(Form MdiForm);
        private Rectangle GetSelectedTabRectangle();
        private int GetSingleTabHeight();
        public Rectangle GetSystemBoxRectangle();
        internal Rectangle GetTabClientArea(Rectangle r, bool bExcludeSystemBox, bool bPaintArea);
        internal TabColors GetTabColors(TabItem tab);
        private Cursor GetTabDragCursor();
        private int GetTabHeight(Graphics g);
        private CompositeImage GetTabImage(TabItem tab);
        private GraphicsPath GetTabPath(Rectangle r, int rightCornerSize, eTabStripAlignment align, bool bCloseFigure);
        public void HideToolTip();
        public TabItem HitTest(int x, int y);
        private void InitializeMdiForm();
        private void InternalMouseHover();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalOnMouseDown(MouseEventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalOnMouseLeave(EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalOnMouseMove(MouseEventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void InternalOnMouseUp(MouseEventArgs e);
        internal void InternalTabsCleared();
        private void InvalidateHotTab();
        internal void InvokeBeforeTabDisplay(TabItem item);
        internal void InvokeMeasureTabItem(MeasureTabItemEventArgs e);
        internal void InvokePostRenderTabItem(RenderTabItemEventArgs e);
        internal void InvokePreRenderTabItem(RenderTabItemEventArgs e);
        private void InvokeSizeRecalculated();
        internal void InvokeTabRemoved(TabItem tab);
        private bool IsLastVisibleTab(TabItem tab);
        private void MdiFormActivated(object sender, EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void MdiFormAdded(object sender, ControlEventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void MdiFormRemoved(object sender, ControlEventArgs e);
        protected override void OnClick(EventArgs e);
        protected override void OnFontChanged(EventArgs e);
        protected override void OnGotFocus(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected override void OnLostFocus(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnMouseWheel(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnParentChanged(EventArgs e);
        protected override void OnResize(EventArgs e);
        internal void OnSelectedTabRemoved(int index, TabItem item);
        protected override void OnSystemColorsChanged(EventArgs e);
        internal void OnTabAdded(TabItem item);
        private void OnTabBack(object sender, EventArgs e);
        private void OnTabClose(object sender, EventArgs e);
        private void OnTabForward(object sender, EventArgs e);
        protected virtual void OnTabsCleared(EventArgs e);
        private void OnTabStyleChanged();
        internal void OnTabVisibleChanged(TabItem tab);
        private void PaintFlat(Graphics g);
        private void PaintOneNote(Graphics g);
        private Rectangle PaintTabItemCloseButton(Graphics g, bool vertical, bool mouseOver, bool isTabHotOrSelected, ref Rectangle tabRect);
        internal void PaintTabSystemBox(Graphics g);
        private void PaintThemed(Graphics g);
        private void PaintVS2005(Graphics g);
        private void ParentFormLoaded(object sender, EventArgs e);
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        protected override bool ProcessMnemonic(char charCode);
        public void RecalcSize();
        private void RecalcSize(Graphics g, Rectangle dispRect);
        private void RecalcSizeContentManager(Graphics g, Rectangle dispRect);
        private void RecalcSizeLegacy(Graphics g, Rectangle dispRect);
        internal void RecalcSizeTabSystemBox(Rectangle displayRect, Rectangle tabsBounds);
        public void RefreshColorScheme();
        private void RefreshMdiTabItems();
        private void RefreshThemes();
        private void ReleaseMdiForm();
        public void ResetColorScheme();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFixedTabSize();
        private void ResetHover();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectedTabFont();
        internal void ResetTabHeight();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ScrollBackwards();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ScrollForward();
        public bool SelectNextTab();
        internal bool SelectNextTab(eEventSource eventSource, bool cycle);
        public bool SelectPreviousTab();
        internal bool SelectPreviousTab(eEventSource eventSource, bool cycle);
        private void SelectTab(TabItem value, eEventSource eventSource);
        private void SetHotTab(TabItem tab, int x, int y);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeColorScheme();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFixedTabSize();
        private void ShowToolTip(TabItem tab);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void StyleManagerStyleChanged(eDotNetBarStyle newStyle);
        protected override void WndProc(ref Message m);

        [DefaultValue(false), Browsable(true), Description("Gets or sets whether anti-aliasing is used while painting."), Category("Appearance")]
        public bool AntiAlias { get; set; }

        [Browsable(false)]
        public int MinTabStripHeight { get; }

        private int TabHeight { get; }

        private bool IsVertical { get; }

        internal Rectangle TabItemsBounds { get; }

        private bool IsRightToLeft { get; }

        private bool IsContentManagedStyle { get; }

        internal bool HasMeasureTabItem { get; }

        internal bool HasPreRenderTabItem { get; }

        internal bool HasPostRenderTabItem { get; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TabItem DesignTimeSelection { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DevCoBrowsable(false)]
        public int SelectedTabIndex { get; set; }

        [Browsable(true), Description("Indicates selected tab."), DevCoBrowsable(true), Category("Behavior")]
        public TabItem SelectedTab { get; set; }

        [Browsable(true), Description("Indicates whether tabs are scrolled continuously while mouse is pressed over the scroll tab button."), DevCoBrowsable(true), DefaultValue(false), Category("Behavior")]
        public virtual bool TabScrollAutoRepeat { get; set; }

        [Browsable(true), Description("Indicates auto-repeat interval for the tab scrolling while mouse button is kept pressed over the scroll tab button."), DevCoBrowsable(true), DefaultValue(300), Category("Behavior")]
        public virtual int TabScrollRepeatInterval { get; set; }

        [Category("Close Button"), Description("Indicates whether the Close button that closes the active tab is visible."), Browsable(true), DevCoBrowsable(true)]
        public bool CloseButtonVisible { get; set; }

        [DefaultValue(false), Category("Close Button"), Description("Indicates whether close button is visible on each tab instead of in system box."), DevCoBrowsable(true), Browsable(true)]
        public bool CloseButtonOnTabsVisible { get; set; }

        [Browsable(true), DefaultValue(true), DevCoBrowsable(true), Description("Indicates whether close button on tabs when visible is displayed for every tab state."), Category("Close Button")]
        public bool CloseButtonOnTabsAlwaysDisplayed { get; set; }

        [Category("Close Button"), Description("Indicates position of the close button displayed on each tab."), Browsable(true), DefaultValue(0), DevCoBrowsable(true)]
        public eTabCloseButtonPosition CloseButtonPosition { get; set; }

        [Browsable(true), Category("Close Button"), Description("Indicates custom image that is used on tabs as Close button that allows user to close the tab."), DefaultValue((string) null)]
        public Image TabCloseButtonNormal { get; set; }

        [Browsable(true), DefaultValue((string) null), Category("Close Button"), Description("Indicates custom image that is used on tabs as Close button whem mouse is over the close button.")]
        public Image TabCloseButtonHot { get; set; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.TabStripTabsEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Data"), Description("Returns the collection of Tabs."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public TabsCollection Tabs { get; }

        [Browsable(false)]
        public bool AutoSelectAttachedControl { get; set; }

        [DefaultValue((string) null), Browsable(true), Category("Appearance"), DevCoBrowsable(true)]
        public System.Windows.Forms.ImageList ImageList { get; set; }

        [Description("Indicates the type of the tab layout."), Category("Appearance"), DefaultValue(0), Browsable(true)]
        public eTabLayoutType TabLayoutType { get; set; }

        [Obsolete("Please use TabLayoutType property instead.", true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DevCoBrowsable(false)]
        public bool VariableTabWidth { get; set; }

        [Browsable(false), DevCoBrowsable(false), DefaultValue(0), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ScrollOffset { get; set; }

        internal bool IsDesignMode { get; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TabSystemBox _TabSystemBox { get; }

        [DefaultValue(true), Description("Indicates whether keyboard navigation using Left and Right arrow keys to select tabs is enabled."), Category("Behavior")]
        public bool KeyboardNavigationEnabled { get; set; }

        internal bool HasNavigationBox { get; }

        internal bool IsMultiLine { get; }

        private bool TabDrag { get; set; }

        [Category("Appearance"), DefaultValue((string) null), Browsable(true), Description("Specifies the mouse cursor that is displayed when tab is dragged.")]
        public Cursor TabDragCursor { get; set; }

        private bool IsDockTab { get; }

        internal TabItem MouseOverTab { get; }

        internal int VisibleTabCount { get; }

        internal bool IsDraggingBar { get; }

        [DevCoBrowsable(true), Description("Gets or sets the selected tab Font"), Browsable(true), Category("Style"), DefaultValue((string) null)]
        public Font SelectedTabFont { get; set; }

        [Description("Indicates the tab alignment within the Tab-Strip control."), DefaultValue(3), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public eTabStripAlignment TabAlignment { get; set; }

        internal bool NeedRecalcSize { get; set; }

        [Description("Specifes whether end-user can reorder the tabs."), Browsable(true), DevCoBrowsable(true), Category("Behavior")]
        public bool CanReorderTabs { get; set; }

        [Browsable(true), DefaultValue(false), Category("Behavior"), Description("Indicates whether system box that enables scrolling and closing of the tabs is automatically hidden when tab items size does not exceed the size of the control.")]
        public bool AutoHideSystemBox { get; set; }

        [Browsable(false), Obsolete("This property is obsolete. Please use ColorScheme property to change all tab colors."), Description("Indicates the background color."), Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override Color BackColor { get; set; }

        [Browsable(true), DefaultValue(false), DevCoBrowsable(true), Category("Behavior"), Description("Specifes whether only selected tab is displaying it's text.")]
        public bool DisplaySelectedTextOnly { get; set; }

        [Browsable(true), DefaultValue(0), DevCoBrowsable(true), Category("Appearance"), Description("Specifes the TabStrip style.")]
        public eTabStripStyle Style { get; set; }

        [Description("Specifies whether tab is drawn using Themes when running on OS that supports themes like Windows XP."), Browsable(true), DevCoBrowsable(true), DefaultValue(false), Category("Appearance")]
        public virtual bool ThemeAware { get; set; }

        internal bool IsThemed { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), Category("Style"), Description("Gets or sets Tab Color Scheme.")]
        public TabColorScheme ColorScheme { get; set; }

        [DefaultValue(true), Browsable(true), DevCoBrowsable(true), Description("Indicates whether the tab scrolling is animanted."), Category("Behavior")]
        public bool Animate { get; set; }

        [Description("Gets or sets the fixed tab size in pixels. Either Height or Width can be set or both."), Browsable(true), Category("Appearance")]
        public Size FixedTabSize { get; set; }

        [DefaultValue(true), Browsable(true), Description("Indicates whether focus rectangle is displayed when tab has input focus."), Category("Behavior")]
        public bool ShowFocusRectangle { get; set; }

        [Browsable(true), DefaultValue(false), Description("Indicates whether Tab-Strip control provides Tabbed MDI Child form support."), Category("Mdi Support")]
        public bool MdiTabbedDocuments { get; set; }

        [DefaultValue(0x20), Browsable(true), DevCoBrowsable(true), Description("Indicates the maximum number of characters that will be used as Tab text from Mdi Child caption."), Category("Mdi Support")]
        public int MaxMdiCaptionLength { get; set; }

        [Description("Indicates whether the Mdi Child Icon is displayed on Tab."), DevCoBrowsable(true), Browsable(true), Category("Mdi Support"), DefaultValue(true)]
        public bool ShowMdiChildIcon { get; set; }

        [Browsable(true), DevCoBrowsable(true), Description("Indicates whether the Tab-strip is automatically hidden when there are not Mdi Child forms open."), Category("Mdi Support"), DefaultValue(true)]
        public bool MdiAutoHide { get; set; }

        [Browsable(true), DevCoBrowsable(true), Description("Indicates whether flicker associated with switching maximized Mdi child forms is attempted to eliminate."), Category("Mdi Support"), DefaultValue(true)]
        public bool MdiNoFormActivateFlicker { get; set; }

        [Browsable(true), DefaultValue((string) null), Description("Indicates Mdi Container form for which Tab-Strip is providing Tabbed MDI Child support.")]
        public Form MdiForm { get; set; }

        public delegate void SelectedTabChangedEventHandler(object sender, TabStripTabChangedEventArgs e);

        public delegate void SelectedTabChangingEventHandler(object sender, TabStripTabChangingEventArgs e);

        public delegate void TabMovedEventHandler(object sender, TabStripTabMovedEventArgs e);

        public delegate void UserActionEventHandler(object sender, TabStripActionEventArgs e);
    }
}

