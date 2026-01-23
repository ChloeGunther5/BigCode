namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class RibbonTabGroupRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.DotNetBar.RibbonTabItemGroup RibbonTabItemGroup;
        public Rectangle Bounds = Rectangle.Empty;
        public Font GroupFont;
        public Rectangle GroupBounds = Rectangle.Empty;
        public eDotNetBarStyle EffectiveStyle = eDotNetBarStyle.Office2007;
        public FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public RibbonTabGroupRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.RibbonTabItemGroup group, Rectangle bounds, Rectangle groupBounds, Font font, FastReport.DevComponents.DotNetBar.ItemPaintArgs pa, eDotNetBarStyle effectiveStyle)
        {
            this.Graphics = g;
            this.RibbonTabItemGroup = group;
            this.Bounds = bounds;
            this.GroupBounds = groupBounds;
            this.GroupFont = font;
            this.ItemPaintArgs = pa;
            this.EffectiveStyle = effectiveStyle;
        }
    }
}

