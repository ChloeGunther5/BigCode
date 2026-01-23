namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class ItemContainerSeparatorRendererEventArgs : ItemContainerRendererEventArgs
    {
        public BaseItem Item;

        public ItemContainerSeparatorRendererEventArgs(Graphics g, ItemContainer container, BaseItem item);
    }
}

