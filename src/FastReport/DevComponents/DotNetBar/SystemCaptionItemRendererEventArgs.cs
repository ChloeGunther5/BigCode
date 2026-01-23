namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class SystemCaptionItemRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.DotNetBar.SystemCaptionItem SystemCaptionItem;
        public bool GlassEnabled;

        public SystemCaptionItemRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.SystemCaptionItem item, bool glassEnabled);
    }
}

