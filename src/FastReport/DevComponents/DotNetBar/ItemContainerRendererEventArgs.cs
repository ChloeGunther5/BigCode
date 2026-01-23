namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class ItemContainerRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.DotNetBar.ItemContainer ItemContainer;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public ItemContainerRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.ItemContainer container);
    }
}

