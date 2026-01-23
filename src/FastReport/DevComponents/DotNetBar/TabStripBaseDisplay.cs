namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class TabStripBaseDisplay
    {
        private bool m_AntiAlias;
        private bool m_HorizontalText;
        private bool m_CloseButtonOnTabs;
        private Size m_TabCloseButtonSize;
        private int m_TabCloseButtonSpacing;

        public TabStripBaseDisplay();
        protected virtual void AdjustCloseButtonRectangle(ref Rectangle close, bool closeOnLeftSide, bool vertical);
        protected virtual void AdjustTextRectangle(ref Rectangle rText, eTabStripAlignment tabAlignment);
        protected virtual LinearGradientBrush CreateTabGradientBrush(Rectangle r, Color color1, Color color2, int gradientAngle);
        protected virtual void DrawBackground(TabStrip tabStrip, Rectangle tabStripRect, Graphics g, TabColorScheme colors, Region tabsRegion, eTabStripAlignment tabAlignment, Rectangle selectedTabRect);
        private Rectangle DrawCloseButton(Graphics g, bool vertical, bool mouseOver, bool isSelected, ref Rectangle tabRect, TabStrip tabStrip);
        private Rectangle DrawCloseButton(Graphics g, bool vertical, bool mouseOver, bool isSelected, ref Rectangle tabRect, TabStrip tabStrip, bool performPaint);
        protected virtual void DrawTabBorder(TabItem tab, GraphicsPath path, TabColors colors, Graphics g);
        protected virtual void DrawTabItemBackground(TabItem tab, GraphicsPath path, TabColors colors, Graphics g);
        protected virtual void DrawTabText(TabItem tab, TabColors colors, Graphics g);
        protected virtual ArcData GetCornerArc(Rectangle bounds, int cornerDiameter, eCornerArc corner);
        protected virtual Rectangle GetFocusRectangle(Rectangle rText);
        protected virtual TabItem GetLastVisibleTab(TabsCollection tabs);
        protected virtual CompositeImage GetTabImage(TabItem tab);
        protected virtual GraphicsPath GetTabItemPath(TabItem tab, bool bFirst, bool bLast);
        protected virtual Region GetTabsRegion(TabsCollection tabs, TabItem lastTab);
        public virtual void Paint(Graphics g, TabStrip tabStrip);
        protected virtual void PaintTab(Graphics g, TabItem tab, bool first, bool last);
        public static void PaintTabItemCloseButton(Graphics g, Rectangle r, bool mouseOver, bool isSelected, TabStrip tabStrip);

        public virtual bool AntiAlias { get; set; }

        public bool HorizontalText { get; set; }

        public bool CloseButtonOnTabs { get; set; }

        public int TabCloseButtonSpacing { get; set; }
    }
}

