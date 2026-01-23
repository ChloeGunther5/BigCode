namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class RenderBarEventArgs : EventArgs
    {
        public readonly FastReport.DevComponents.DotNetBar.Bar Bar;
        public Rectangle Bounds;
        public readonly eBarRenderPart Part;
        public bool Cancel;
        public readonly System.Drawing.Graphics Graphics;

        public RenderBarEventArgs(FastReport.DevComponents.DotNetBar.Bar bar, System.Drawing.Graphics g, eBarRenderPart part, Rectangle bounds);
    }
}

