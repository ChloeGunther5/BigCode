namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class RenderTabItemEventArgs : EventArgs
    {
        public readonly FastReport.DevComponents.DotNetBar.TabItem TabItem;
        public bool Cancel;
        public readonly System.Drawing.Graphics Graphics;

        public RenderTabItemEventArgs(FastReport.DevComponents.DotNetBar.TabItem tab, System.Drawing.Graphics g);
    }
}

