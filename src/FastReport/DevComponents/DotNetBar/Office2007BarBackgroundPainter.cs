namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;

    internal class Office2007BarBackgroundPainter : BarBackgroundPainter, IOffice2007Painter
    {
        private float m_TopSplit;
        private Office2007ColorTable m_ColorTable;

        public Office2007BarBackgroundPainter();
        private bool IsGradientBackground(Bar bar);
        public override void PaintDockedBackground(ToolbarRendererEventArgs e);
        public override void PaintFloatingBackground(ToolbarRendererEventArgs e);
        public override void PaintPopupBackground(ToolbarRendererEventArgs e);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

