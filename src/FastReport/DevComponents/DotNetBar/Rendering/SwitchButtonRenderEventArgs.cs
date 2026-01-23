namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public class SwitchButtonRenderEventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.DotNetBar.SwitchButtonItem SwitchButtonItem;
        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme;
        public bool RightToLeft;
        public System.Drawing.Font Font;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public SwitchButtonRenderEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.SwitchButtonItem item, FastReport.DevComponents.DotNetBar.ColorScheme cs, System.Drawing.Font f, bool rtl);
    }
}

