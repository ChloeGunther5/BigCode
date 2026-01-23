namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class TabStripOffice2007DocumentDisplay : TabStripBaseDisplay
    {
        private int m_TopLeftCornerSize;

        public TabStripOffice2007DocumentDisplay();
        protected override void AdjustCloseButtonRectangle(ref Rectangle close, bool closeOnLeftSide, bool vertical);
        protected override void AdjustTextRectangle(ref Rectangle rText, eTabStripAlignment tabAlignment);
        protected override void DrawBackground(TabStrip tabStrip, Rectangle tabStripRect, Graphics g, TabColorScheme colors, Region tabsRegion, eTabStripAlignment tabAlignment, Rectangle selectedTabRect);
        protected override void DrawTabBorder(TabItem tab, GraphicsPath path, TabColors colors, Graphics g);
        private Rectangle GetAdjustedRect(TabItem item);
        protected override GraphicsPath GetTabItemPath(TabItem tab, bool bFirst, bool bLast);
        private GraphicsPath GetTabPath(Rectangle tabDisplayRectangle, eTabStripAlignment align, bool closePath);
        public override void Paint(Graphics g, TabStrip tabStrip);
    }
}

