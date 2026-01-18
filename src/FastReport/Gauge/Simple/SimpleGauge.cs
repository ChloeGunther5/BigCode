namespace FastReport.Gauge.Simple
{
    using FastReport;
    using FastReport.Gauge;
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class SimpleGauge : GaugeObject
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public SimpleGauge()
        {
            this.InitializeComponent();
            base.Value = 75.0;
            base.Scale = new SimpleScale(this);
            base.Pointer = new SimplePointer(this);
            this.Height = 2f * Units.Centimeters;
            this.Width = 8f * Units.Centimeters;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            Graphics graphics = e.Graphics;
            float x = (this.AbsLeft + (this.Border.Width / 2f)) * e.ScaleX;
            float y = (this.AbsTop + (this.Border.Width / 2f)) * e.ScaleY;
            float width = ((this.Width - this.Border.Width) * e.ScaleX) - 1f;
            float height = ((this.Height - this.Border.Width) * e.ScaleY) - 1f;
            DashStyle[] styleArray2 = new DashStyle[6];
            styleArray2[1] = DashStyle.Dash;
            styleArray2[2] = DashStyle.Dot;
            styleArray2[3] = DashStyle.DashDot;
            styleArray2[4] = DashStyle.DashDotDot;
            DashStyle[] styleArray = styleArray2;
            Pen pen = e.Cache.GetPen(this.Border.Color, this.Border.Width * e.ScaleX, styleArray[(int) this.Border.Style]);
            Brush brush = null;
            brush = !(this.Fill is SolidFill) ? this.Fill.CreateBrush(new RectangleF(x, y, width, height)) : e.Cache.GetBrush((this.Fill as SolidFill).Color);
            graphics.FillRectangle(brush, x, y, width, height);
            graphics.DrawRectangle(pen, x, y, width, height);
            if (!(this.Fill is SolidFill))
            {
                brush.Dispose();
            }
            if ((base.Report != null) && base.Report.SmoothGraphics)
            {
                graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
            }
            base.Scale.Draw(e);
            base.Pointer.Draw(e);
        }
    }
}

