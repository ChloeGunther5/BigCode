namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class ColorPreviewEventArgs : EventArgs
    {
        public System.Drawing.Color Color;
        public FastReport.DevComponents.DotNetBar.ColorItem ColorItem;

        public ColorPreviewEventArgs(System.Drawing.Color c, FastReport.DevComponents.DotNetBar.ColorItem ci);
    }
}

