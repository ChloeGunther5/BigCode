namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal class Office2007NavigationPanePainter : NavigationPanePainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        public override void PaintButtonBackground(NavPaneRenderEventArgs e);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

