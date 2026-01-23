namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class MdiSystemItemRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public MDISystemItem MdiSystemItem;

        public MdiSystemItemRendererEventArgs(System.Drawing.Graphics g, MDISystemItem mdi)
        {
            this.Graphics = g;
            this.MdiSystemItem = mdi;
        }
    }
}

