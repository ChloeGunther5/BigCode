namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class ListBoxItemRendererEventArgs : EventArgs
    {
        public ListBoxItem Item;
        public System.Drawing.Graphics Graphics;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public ListBoxItemRendererEventArgs(ListBoxItem item, System.Drawing.Graphics g);
    }
}

