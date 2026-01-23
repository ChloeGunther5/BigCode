namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class NavPaneRenderEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;

        public NavPaneRenderEventArgs(System.Drawing.Graphics g, Rectangle bounds);
    }
}

