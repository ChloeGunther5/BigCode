namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class RibbonBarRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;
        public FastReport.DevComponents.DotNetBar.RibbonBar RibbonBar;
        public bool MouseOver;
        public bool Pressed;
        public Region ContentClip;

        public RibbonBarRendererEventArgs(System.Drawing.Graphics g, Rectangle bounds, FastReport.DevComponents.DotNetBar.RibbonBar ribbon);
    }
}

