namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal class Office2007QatOverflowPainter : QatOverflowPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        protected virtual Office2007ButtonItemColorTable GetColorTable();
        public override void Paint(QatOverflowItemRendererEventArgs e);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

