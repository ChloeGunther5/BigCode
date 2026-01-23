namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal class Office2007SideBarPainter : SideBarPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        public override void PaintSideBar(SideBarRendererEventArgs e);
        public override void PaintSideBarPanelItem(SideBarPanelItemRendererEventArgs e);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

