namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class RangeSliderItemRendererEventArgs : EventArgs
    {
        public RangeSliderItem SliderItem;
        public System.Drawing.Graphics Graphics;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public RangeSliderItemRendererEventArgs(RangeSliderItem item, System.Drawing.Graphics g);
    }
}

