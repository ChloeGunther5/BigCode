namespace FastReport.DevComponents.DotNetBar.Presentation
{
    using System;
    using System.Drawing;

    internal class ShapePaintInfo
    {
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;
        public Region ChildContentClip;

        public ShapePaintInfo(System.Drawing.Graphics g, Rectangle bounds);
    }
}

