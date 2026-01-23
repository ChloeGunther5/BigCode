namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class ToolbarRendererEventArgs
    {
        public FastReport.DevComponents.DotNetBar.Bar Bar;
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public ToolbarRendererEventArgs(FastReport.DevComponents.DotNetBar.Bar bar, System.Drawing.Graphics g, Rectangle bounds);
    }
}

