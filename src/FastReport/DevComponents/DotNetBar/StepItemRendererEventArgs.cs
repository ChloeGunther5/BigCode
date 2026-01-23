namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class StepItemRendererEventArgs : EventArgs
    {
        public StepItem Item;
        public System.Drawing.Graphics Graphics;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public StepItemRendererEventArgs(StepItem item, System.Drawing.Graphics g)
        {
            this.Item = item;
            this.Graphics = g;
        }
    }
}

