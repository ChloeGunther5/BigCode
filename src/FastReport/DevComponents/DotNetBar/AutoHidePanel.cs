namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ComVisible(false), DesignTimeVisible(false), ToolboxItem(false)]
    public class AutoHidePanel : Control
    {
        private ArrayList m_Panels;
        private Timer m_Timer;
        private eDotNetBarStyle m_Style;
        private bool m_EnableHoverExpand;
        private bool m_EnableFocusCollapse;
        private int m_AutoHideShowTimeout;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private DotNetBarManager m_Owner;
        private Size _FixedSize;
        private bool m_AntiAlias;
        private AutoHidePanel.DockItemTab _MouseOverTab;

        public AutoHidePanel();
        public void AddBar(Bar bar);
        private bool AnimateHide(Bar bar);
        private bool AnimateShow(Bar bar);
        private void CreateTimer();
        private void DestroyTimer();
        protected override void Dispose(bool disposing);
        internal void HideBar(Bar bar);
        public DockContainerItem HitTest(int x, int y);
        private AutoHidePanel.DockItemTab HitTestTab(int x, int y);
        private bool IsBarActive(Bar bar);
        protected override void OnFontChanged(EventArgs e);
        protected override void OnHandleDestroyed(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseEnter(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs p);
        protected override void OnResize(EventArgs e);
        protected override void OnSystemColorsChanged(EventArgs e);
        public void RefreshBar(Bar bar);
        private void RefreshPanels();
        public void RemoveBar(Bar bar);
        public void SelectPanel(int x, int y);
        public void SetBarPosition(Bar bar, int iIndex);
        private void SetMouseOverTab(AutoHidePanel.DockItemTab tab);
        internal void SetOwner(DotNetBarManager owner);
        internal void ShowBar(Bar bar);
        internal void StartTimer();
        internal void StopTimer();
        private void TimerTick(object sender, EventArgs e);

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Size FixedSize { get; set; }

        [Browsable(true), Category("Appearance"), DefaultValue(false), Description("Gets or sets whether anti-aliasing is used while painting.")]
        public bool AntiAlias { get; set; }

        private bool IsGradientStyle { get; }

        [Description("Indicates timeout in milliseconds for auto hide/show action."), DefaultValue(800), Category("Behavior")]
        public int AutoHideShowTimeout { get; set; }

        internal DockContainerItem SelectedDockContainerItem { get; set; }

        [Description("Indicates whether bars on auto-hide panel are displayed when mouse hovers over the tab."), DefaultValue(true), Browsable(true)]
        public bool EnableHoverExpand { get; set; }

        [DefaultValue(true), Browsable(true), Description("Indicates whether bars that have focus are collapsed automatically or not.")]
        public bool EnableFocusCollapse { get; set; }

        private AutoHidePanel.PanelBar ActivePanelBar { get; }

        public eDotNetBarStyle Style { get; set; }

        [Browsable(false), DefaultValue((string) null)]
        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme { get; set; }

        private class DockItemTab : IDisposable
        {
            public Rectangle DisplayRectangle;
            public DockContainerItem Item;
            public Size TextSize;
            public Size IconSize;
            private string m_Text;
            private AutoHidePanel.PanelBar m_Parent;
            private bool _IsMouseOver;

            public DockItemTab(AutoHidePanel.PanelBar parent, DockContainerItem item);
            public DockItemTab(AutoHidePanel.PanelBar parent, string text);
            public void Dispose();
            private void ItemTextChanged(object sender, EventArgs e);

            public string Text { get; }

            public CompositeImage Icon { get; }

            public bool IsMouseOver { get; set; }
        }

        private class PanelBar : IDisposable
        {
            public ArrayList Tabs;
            public int ActiveTab;
            public Bar BoundBar;
            private AutoHidePanel m_Parent;
            public static int TabPadding;
            public static int TabTextVPadding;
            public static int TabIconVPadding;
            private Size m_PanelSize;
            private int m_MaxTextWidth;

            static PanelBar();
            public PanelBar(AutoHidePanel parent, Bar bar);
            private Size CalcPanelSize();
            public void Dispose();
            public void Refresh();
            public void ReloadDockItems();

            public AutoHidePanel Parent { get; }

            public Size PanelSize { get; }

            public int MaxTextWidth { get; }
        }

        private class VS2005TabDisplay
        {
            protected AutoHidePanel m_AutoHidePanel;
            private ColorScheme m_ColorScheme;
            private int m_xTabOffset;
            private bool m_DisplayTextForActiveTabOnly;

            public VS2005TabDisplay(AutoHidePanel autoHidePanel, ColorScheme colorScheme);
            protected virtual LinearGradientBrush CreateTabGradientBrush(Rectangle r, Color color1, Color color2, int gradientAngle);
            protected virtual void DrawTabItemBackground(AutoHidePanel.DockItemTab tab, GraphicsPath path, TabColors colors, Graphics g);
            protected virtual void DrawTabText(AutoHidePanel.DockItemTab tab, TabColors colors, Graphics g, bool selected);
            private GraphicsPath GetLeftLine(Rectangle r);
            private GraphicsPath GetRightLine(Rectangle r);
            protected virtual TabColors GetTabColors(AutoHidePanel.DockItemTab tab, bool selected);
            protected virtual GraphicsPath GetTabItemPath(AutoHidePanel.DockItemTab tab);
            public void Paint(Graphics g, ArrayList m_Panels);
            protected virtual void PaintTab(Graphics g, AutoHidePanel.DockItemTab tab, bool selected);

            public bool DisplayTextForActiveTabOnly { get; set; }
        }

        private class VS2012TabDisplay : AutoHidePanel.VS2005TabDisplay
        {
            private const int BorderSize = 6;

            public VS2012TabDisplay(AutoHidePanel autoHidePanel, ColorScheme colorScheme);
            protected override void DrawTabItemBackground(AutoHidePanel.DockItemTab tab, GraphicsPath path, TabColors colors, Graphics g);
            protected override TabColors GetTabColors(AutoHidePanel.DockItemTab tab, bool selected);
            protected override GraphicsPath GetTabItemPath(AutoHidePanel.DockItemTab tab);
        }
    }
}

