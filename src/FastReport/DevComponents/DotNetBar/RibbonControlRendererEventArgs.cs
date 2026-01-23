namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class RibbonControlRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.DotNetBar.RibbonControl RibbonControl;
        public bool GlassEnabled;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public RibbonControlRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.RibbonControl rc, bool glassEnabled);
    }
}

