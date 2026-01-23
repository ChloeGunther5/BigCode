namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class RibbonTabItemRendererEventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.DotNetBar.RibbonTabItem RibbonTabItem;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public RibbonTabItemRendererEventArgs();
        public RibbonTabItemRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.RibbonTabItem button);
        internal RibbonTabItemRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.RibbonTabItem button, FastReport.DevComponents.DotNetBar.ItemPaintArgs pa);
    }
}

