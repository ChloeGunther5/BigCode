namespace FastReport.DevComponents.DotNetBar
{
    using System;

    internal abstract class ItemContainerPainter
    {
        protected ItemContainerPainter()
        {
        }

        public abstract void PaintBackground(ItemContainerRendererEventArgs e);
        public abstract void PaintItemSeparator(ItemContainerSeparatorRendererEventArgs e);
    }
}

