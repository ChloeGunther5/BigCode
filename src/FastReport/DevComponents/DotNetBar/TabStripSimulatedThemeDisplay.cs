namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class TabStripSimulatedThemeDisplay : TabStripBaseDisplay
    {
        public TabStripSimulatedThemeDisplay();
        private void DrawBackgroundInternal(Rectangle tabStripRect, Graphics g, TabColorScheme colors, Region tabsRegion, eTabStripAlignment tabAlignment, Rectangle tabItemsBounds);
        protected override void DrawTabItemBackground(TabItem tab, GraphicsPath path, TabColors colors, Graphics g);
        private GraphicsPath GetTabEdge(TabItem tab);
        protected override GraphicsPath GetTabItemPath(TabItem tab, bool bFirst, bool bLast);
        public override void Paint(Graphics g, TabStrip tabStrip);
    }
}

