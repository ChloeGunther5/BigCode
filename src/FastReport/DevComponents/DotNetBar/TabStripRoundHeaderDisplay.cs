namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class TabStripRoundHeaderDisplay : TabStripBaseDisplay
    {
        protected override LinearGradientBrush CreateTabGradientBrush(Rectangle r, Color color1, Color color2, int gradientAngle);
        protected override void DrawBackground(TabStrip tabStrip, Rectangle tabStripRect, Graphics g, TabColorScheme colors, Region tabsRegion, eTabStripAlignment tabAlignment, Rectangle selectedTabRect);
        protected override GraphicsPath GetTabItemPath(TabItem tab, bool bFirst, bool bLast);
        protected override Region GetTabsRegion(TabsCollection tabs, TabItem lastTab);
        public override void Paint(Graphics g, TabStrip tabStrip);
    }
}

