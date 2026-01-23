namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;

    internal class Office2007FormCaptionPainter : FormCaptionPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        public override void PaintCaptionBackground(FormCaptionRendererEventArgs e);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

