namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class Office2007SliderPainter : SliderPainter, IOffice2007Painter
    {
        private Office2007ColorTable m_ColorTable;

        protected virtual Office2007SliderColorTable GetColorTable(SliderItem item, Control container);
        private string GetText(SliderItem item);
        public override void Paint(SliderItemRendererEventArgs e);
        private void PaintSliderPart(Office2007SliderStateColorTable ct, Rectangle r, Graphics g, eSliderPart part, eOrientation orientation, eDotNetBarStyle effectiveStyle);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

