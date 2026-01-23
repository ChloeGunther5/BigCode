namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    internal class Office2010RangeSliderPainter : RangeSliderPainter, IOffice2007Painter
    {
        private Office2007ColorTable _ColorTable;

        private GraphicsPath CreateMaxSlider(Rectangle r, eTicksPosition position, eOrientation sliderOrientation);
        private GraphicsPath CreateMinSlider(Rectangle r, eTicksPosition position, eOrientation sliderOrientation);
        private static void DrawHTicks(Graphics g, Office2010RangeSliderColorTable table, int min, int max, Rectangle ticksBounds, int steps);
        private static void DrawVTicks(Graphics g, Office2010RangeSliderColorTable table, int min, int max, Rectangle ticksBounds, int steps);
        protected virtual Office2010RangeSliderColorTable GetColorTable(RangeSliderItem item, Control container);
        public override void Paint(RangeSliderItemRendererEventArgs e);

        public Office2007ColorTable ColorTable { get; set; }
    }
}

