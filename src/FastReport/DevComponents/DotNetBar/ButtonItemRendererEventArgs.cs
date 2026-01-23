namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class ButtonItemRendererEventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.DotNetBar.ButtonItem ButtonItem;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public ButtonItemRendererEventArgs()
        {
        }

        public ButtonItemRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.ButtonItem button)
        {
            this.Graphics = g;
            this.ButtonItem = button;
        }

        internal ButtonItemRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.ButtonItem button, FastReport.DevComponents.DotNetBar.ItemPaintArgs pa)
        {
            this.Graphics = g;
            this.ButtonItem = button;
            this.ItemPaintArgs = pa;
        }
    }
}

