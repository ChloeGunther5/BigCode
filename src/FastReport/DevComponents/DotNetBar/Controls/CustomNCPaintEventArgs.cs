namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.Drawing;

    internal class CustomNCPaintEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;

        public CustomNCPaintEventArgs(System.Drawing.Graphics g, Rectangle r);
    }
}

