namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal class SideBarPainter
    {
        public virtual void PaintSideBar(SideBarRendererEventArgs e);
        public virtual void PaintSideBarPanelItem(SideBarPanelItemRendererEventArgs e);
    }
}

