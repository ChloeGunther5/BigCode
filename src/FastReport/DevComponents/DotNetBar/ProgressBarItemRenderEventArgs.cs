namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class ProgressBarItemRenderEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.DotNetBar.ProgressBarItem ProgressBarItem;
        public bool RightToLeft;
        public System.Drawing.Font Font;

        public ProgressBarItemRenderEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.DotNetBar.ProgressBarItem item, System.Drawing.Font f, bool rtl);
    }
}

