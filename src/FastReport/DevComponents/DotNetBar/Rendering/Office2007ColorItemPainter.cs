namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal class Office2007ColorItemPainter : ColorItemPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        public override void PaintColorItem(ColorItemRendererEventArgs e);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

