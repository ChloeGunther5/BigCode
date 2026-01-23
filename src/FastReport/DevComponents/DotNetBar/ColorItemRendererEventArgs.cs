namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class ColorItemRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.DotNetBar.ColorItem ColorItem;

        public ColorItemRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.ColorItem item);
    }
}

