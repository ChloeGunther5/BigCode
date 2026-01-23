namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class CheckBoxItemRenderEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.DotNetBar.CheckBoxItem CheckBoxItem;
        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme;
        public bool RightToLeft;
        public System.Drawing.Font Font;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public CheckBoxItemRenderEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.CheckBoxItem item, FastReport.DevComponents.DotNetBar.ColorScheme cs, System.Drawing.Font f, bool rtl);
    }
}

