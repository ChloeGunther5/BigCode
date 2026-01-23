namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class SliderItemRendererEventArgs : EventArgs
    {
        public FastReport.DevComponents.DotNetBar.SliderItem SliderItem;
        public System.Drawing.Graphics Graphics;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public SliderItemRendererEventArgs(FastReport.DevComponents.DotNetBar.SliderItem item, System.Drawing.Graphics g);
    }
}

