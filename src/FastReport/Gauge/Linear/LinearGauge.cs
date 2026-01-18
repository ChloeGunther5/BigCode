namespace FastReport.Gauge.Linear
{
    using FastReport;
    using FastReport.Gauge;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class LinearGauge : GaugeObject
    {
        private bool XCjIs51t8cQ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LinearGauge()
        {
            this.InitializeComponent();
            base.Scale = new LinearScale(this);
            base.Pointer = new LinearPointer(this);
            this.Height = 2f * Units.Centimeters;
            this.Width = 8f * Units.Centimeters;
            this.XCjIs51t8cQ = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            LinearGauge gauge = source as LinearGauge;
            this.Inverted = gauge.Inverted;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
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

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            LinearGauge diffObject = writer.DiffObject as LinearGauge;
            base.Serialize(writer);
            if (this.Inverted != diffObject.Inverted)
            {
                writer.WriteBool("Inverted", this.Inverted);
            }
        }

        [Category("Appearance")]
        public bool Inverted
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.XCjIs51t8cQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.XCjIs51t8cQ = value;
        }
    }
}

