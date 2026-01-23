namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class SideBarPanelItemRendererEventArgs : EventArgs
    {
        public readonly FastReport.DevComponents.DotNetBar.SideBarPanelItem SideBarPanelItem;
        public System.Drawing.Graphics Graphics;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public SideBarPanelItemRendererEventArgs(FastReport.DevComponents.DotNetBar.SideBarPanelItem sideBarPanelItem, System.Drawing.Graphics graphics)
        {
            this.SideBarPanelItem = sideBarPanelItem;
            this.Graphics = graphics;
        }
    }
}

