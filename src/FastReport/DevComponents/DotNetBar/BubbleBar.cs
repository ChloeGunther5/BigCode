namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.BubbleBarDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultEvent("ButtonClick"), ComVisible(false), ToolboxItem(true)]
    public class BubbleBar : Control, ISupportInitialize, IMessageHandlerClient
    {
        private const float _falloffFactor = 0.3f;
        private ImageList m_Images;
        private ImageList m_ImagesLarge;
        private bool m_ShowTooltips;
        private eOrientation m_Orientation;
        private Size m_ImageSizeLarge;
        private Size m_ImageSizeNormal;
        private BubbleContentManager m_ContentManager;
        private BubbleButtonLayoutManager m_ButtonLayoutManager;
        private BubbleButton m_MouseOverButton;
        private BubbleButton m_MouseDownButton;
        private int m_AnimationTime;
        private BubbleButtonDisplayInfo m_BubbleButtonDisplayInfo;
        private bool m_AntiAlias;
        private BubbleBarOverlay m_Overlay;
        private bool m_Animation;
        private bool m_AnimationEnabled;
        private bool m_IgnoreMouseMove;
        private bool m_EnableOverlay;
        private eBubbleButtonAlignment m_ButtonAlignment;
        private int m_ButtonMargin;
        private Font m_TooltipFont;
        private int m_MagTooltipIncrease;
        private Rectangle m_ButtonBounds;
        private BubbleBarTab m_SelectedTab;
        private BubbleBarTab m_MouseOverTab;
        private TabColors m_SelectedTabColors;
        private TabColors m_MouseOverTabColors;
        private BubbleBarTabCollection m_Tabs;
        private bool m_TabsVisible;
        private Rectangle m_TabsBounds;
        private SimpleTabLayoutManager m_TabLayoutManager;
        private SimpleTabDisplay m_TabDisplay;
        private SerialContentLayoutManager m_TabContentManager;
        private Point m_LastMouseOverPosition;
        private BubbleButton m_IgnoreButtonMouseMove;
        private ElementStyle m_ButtonBackAreaStyle;
        private ElementStyle m_BackgroundStyle;
        private bool m_ButtonBackgroundStretch;
        private bool m_FilterInstalled;
        private bool m_HasShortcuts;
        private Color m_TooltipTextColor;
        private Color m_TooltipOutlineColor;
        private BubbleBarTabChangingEventHadler TabChanging;
        private ClickEventHandler ButtonClick;
        private EventHandler BubbleStart;
        private EventHandler BubbleEnd;
        private EventHandler ItemLayoutUpdated;
        private Timer m_MouseLeaveTimer;
        private BubbleBarTab m_DragTab;
        private int m_DragTabOriginalIndex;
        private int m_DragButtonOriginalIndex;
        private BubbleButton m_DragButton;
        private bool m_DragInProgress;
        private string m_LicenseKey;

        public event EventHandler BubbleEnd;

        public event EventHandler BubbleStart;

        public event ClickEventHandler ButtonClick;

        public event EventHandler ItemLayoutUpdated;

        public event BubbleBarTabChangingEventHadler TabChanging;

        public BubbleBar();
        private void AnimateButton(BubbleButton button, Point mousePosition, bool animateGrow);
        private void ApplyButtonAlignment();
        private void CreateOverlay();
        private void DestroyOverlay();
        internal void DragCancel();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void DragMouseMove(Point mousePosition);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void DragMouseUp(Point mousePosition);
        private void ElementStyleChanged(object sender, EventArgs e);
        bool IMessageHandlerClient.OnKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnMouseDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnMouseMove(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnMouseWheel(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnSysKeyDown(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        bool IMessageHandlerClient.OnSysKeyUp(IntPtr hWnd, IntPtr wParam, IntPtr lParam);
        private BubbleButtonDisplayInfo GetBubbleButtonDisplayInfo();
        private BubbleBar.BubbleFactors GetBubbleFactors(Rectangle buttonMouseOver, Point mousePosition);
        private BubbleBar.BubbleFactors GetBubbleFactors(Rectangle buttonMouseOver, Point mousePosition, Size finalSize);
        public BubbleButton GetButtonAt(Point p);
        public BubbleButton GetButtonAt(int x, int y);
        private Rectangle GetButtonDisplayArea();
        private Rectangle GetButtonsBackground();
        internal BubbleBarTab GetMouseOverTab();
        private Rectangle GetOverlayBounds();
        public BubbleBarTab GetTabAt(Point p);
        public BubbleBarTab GetTabAt(int x, int y);
        private Rectangle GetTabBounds();
        private Rectangle GetTabDisplayArea();
        private void ImageListDisposed(object sender, EventArgs e);
        private void InstallIMessageHandlerClient();
        internal void InvokeButtonClick(BubbleButton button, ClickEventArgs e);
        private bool IsParentFormActive();
        private void LayoutButtons();
        private void LayoutTabs();
        private void MouseDownMessage(MouseEventArgs e);
        internal void MouseLeaveMessage(EventArgs e);
        private void MouseLeaveTimerTick(object sender, EventArgs e);
        internal void MouseMoveMessage(MouseEventArgs e);
        private void MouseUpMessage(MouseEventArgs e);
        protected virtual void OnBubbleEnd(EventArgs e);
        protected virtual void OnBubbleStart(EventArgs e);
        internal void OnButtonInserted(BubbleBarTab tab, BubbleButton button);
        internal void OnButtonRemoved(BubbleBarTab tab, BubbleButton button);
        internal void OnButtonsCollectionClear(BubbleBarTab tab);
        internal void OnButtonVisibleChanged(BubbleButton button);
        protected override void OnCursorChanged(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected virtual void OnItemLayoutUpdated(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseEnter(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        internal void OnPaintOverlay(PaintEventArgs e);
        protected override void OnResize(EventArgs e);
        private void OnSelectedTabChanged();
        protected override void OnSystemColorsChanged(EventArgs e);
        internal void OnTabAdded(BubbleBarTab tab);
        internal void OnTabRemoved(BubbleBarTab tab);
        internal void OnTabsCleared();
        internal void OnTabTextChanged(BubbleBarTab tab);
        internal void OnTabVisibleChanged(BubbleBarTab tab);
        internal void OverlayInactive();
        internal void OverlayMouseDownMessage(MouseEventArgs e);
        internal void OverlayMouseUpMessage(MouseEventArgs e);
        protected virtual void PaintBackground(PaintEventArgs e);
        protected virtual void PaintControl(PaintEventArgs e);
        protected override bool ProcessMnemonic(char charCode);
        private bool ProcessShortcut(eShortcut key);
        public void RecalcLayout();
        internal void RefreshHasShortcut();
        private void RepaintAll();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTooltipOutlineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTooltipTextColor();
        private void SelectNextVisible(BubbleBarTab reference, eEventSource source, bool bCanCancel);
        private void SetMouseDown(BubbleButton mouseDown);
        private void SetMouseOver(BubbleButton mouseOver);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetMouseOverTab(BubbleBarTab tab);
        private void SetSelectedTab(BubbleBarTab tab, eEventSource source, bool bCanCancel);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImageSizeLarge();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImageSizeNormal();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTooltipOutlineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTooltipTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StartDrag(BubbleBarTab tab);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StartDrag(BubbleButton button);
        private void StartMouseLeaveTimer();
        public void StopBubbleEffect();
        private void StopMouseLeaveTimer();
        void ISupportInitialize.BeginInit();
        void ISupportInitialize.EndInit();
        private void UninstallIMessageHandlerClient();

        [Browsable(true), Description("Indicates bubble button tooltip text color."), Category("Appearance")]
        public Color TooltipTextColor { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates bubble button tooltip text outline color.")]
        public Color TooltipOutlineColor { get; set; }

        [Category("Appearance"), Browsable(true), DefaultValue(0), Description("Indicates spacing in pixels between buttons.")]
        public int ButtonSpacing { get; set; }

        [Description("Indicates whether background for the buttons is stretched to consume complete width of the control."), DefaultValue(true), Browsable(true), Category("Button Background")]
        public bool ButtonBackgroundStretch { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Appearance"), Description("Gets the style for the background of the control.")]
        public ElementStyle BackgroundStyle { get; }

        [Description("Gets the style for the background of the buttons."), Category("Button Background"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle ButtonBackAreaStyle { get; }

        [Browsable(false)]
        public Rectangle ButtonBackAreaBounds { get; }

        [Browsable(false)]
        public Rectangle TabAreaBounds { get; }

        [Browsable(true), DefaultValue(100), Description("Indicates duration of animatio."), Category("Appearance")]
        public int AnimationTime { get; set; }

        [Browsable(false), Description("Indicates whether animation is enabled."), DefaultValue(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AnimationEnabled { get; set; }

        [Description("Gets or sets whether anti-aliasing is used while painting."), DefaultValue(false), Browsable(true), Category("Appearance")]
        public bool AntiAlias { get; set; }

        [Browsable(true), Description("ImageList for images used on buttons."), Category("Button Images"), DefaultValue((string) null)]
        public ImageList Images { get; set; }

        [Browsable(true), DefaultValue((string) null), Category("Button Images"), Description("ImageList for large-sized images used on buttons when button is magnified.")]
        public ImageList ImagesLarge { get; set; }

        [Browsable(true), DefaultValue(true), Description("Indicates whether tooltips are displayed for the buttons."), Category("Appearance")]
        public bool ShowTooltips { get; set; }

        [Browsable(true), Category("Button Images"), Description("Indicates size of the images when button is enlarged.")]
        public Size ImageSizeLarge { get; set; }

        [Category("Button Images"), Description("Indicates size of the images when button is enlarged."), Browsable(true)]
        public Size ImageSizeNormal { get; set; }

        [DefaultValue((string) null), Category("Appearance"), Browsable(true)]
        public Font TooltipFont { get; set; }

        [DefaultValue((string) null), Browsable(false)]
        public BubbleBarTab SelectedTab { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Description("Gets the reference to the colors that are used when tab is selected."), Category("Tabs")]
        public TabColors SelectedTabColors { get; }

        [Category("Tabs"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Description("Gets the reference to the colors that are used when mouse is over the tab.")]
        public TabColors MouseOverTabColors { get; }

        [Category("Tabs"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Returns the collection of Tabs."), Editor("FastReport.DevComponents.DotNetBar.Design.BubbleBarTabCollectionEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public BubbleBarTabCollection Tabs { get; }

        [Description("Indicates button alignment."), Browsable(true), Category("Appearance")]
        public eBubbleButtonAlignment Alignment { get; set; }

        [Description("Indicates whether tabs are visible."), Browsable(true), DefaultValue(true), Category("Tabs")]
        public bool TabsVisible { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool DragInProgress { get; }

        bool IMessageHandlerClient.IsModal { get; }

        [DefaultValue(""), Browsable(false)]
        public string LicenseKey { get; set; }

        private class BubbleFactors
        {
            public int x;
            public int y;
            public float Factor1;
            public float Factor2;
            public float Factor3;
            public float Factor4;
        }
    }
}

