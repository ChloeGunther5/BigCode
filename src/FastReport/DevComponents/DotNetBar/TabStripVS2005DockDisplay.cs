namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class TabStripVS2005DockDisplay : TabStripBaseDisplay
    {
        private int m_xTabOffset;

        public TabStripVS2005DockDisplay();
        protected override void DrawBackground(TabStrip tabStrip, Rectangle tabStripRect, Graphics g, TabColorScheme colors, Region tabsRegion, eTabStripAlignment tabAlignment, Rectangle selectedTabRect);
        private GraphicsPath GetLeftLine(Rectangle r);
        private GraphicsPath GetRightLine(Rectangle r);
        protected override GraphicsPath GetTabItemPath(TabItem tab, bool bFirst, bool bLast);
        public override void Paint(Graphics g, TabStrip tabStrip);
    }
}

