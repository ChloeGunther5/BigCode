namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class TabStripOffice2007DockDisplay : TabStripBaseDisplay
    {
        private int m_CornerSize;

        public TabStripOffice2007DockDisplay();
        protected override void DrawBackground(TabStrip tabStrip, Rectangle tabStripRect, Graphics g, TabColorScheme colors, Region tabsRegion, eTabStripAlignment tabAlignment, Rectangle selectedTabRect);
        protected override void DrawTabBorder(TabItem tab, GraphicsPath path, TabColors colors, Graphics g);
        protected override GraphicsPath GetTabItemPath(TabItem tab, bool bFirst, bool bLast);
        private GraphicsPath GetTabItemPath(Rectangle tabRect, eTabStripAlignment align, bool closePath);
        public override void Paint(Graphics g, TabStrip tabStrip);
    }
}

