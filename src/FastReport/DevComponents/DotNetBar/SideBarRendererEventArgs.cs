namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class SideBarRendererEventArgs : EventArgs
    {
        public readonly FastReport.DevComponents.DotNetBar.SideBar SideBar;
        public System.Drawing.Graphics Graphics;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public SideBarRendererEventArgs(FastReport.DevComponents.DotNetBar.SideBar sideBar, System.Drawing.Graphics graphics);
    }
}

