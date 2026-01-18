namespace FastReport.Gauge.Linear
{
    using FastReport.Gauge;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class LinearPointer : GaugePointer
    {
        private float iNp2iwLWo9D;
        private float Bks2ihukA2y;
        private float pMB2iF0wi2E;
        private float IQo2iDANu0C;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LinearPointer(GaugeObject parent) : base(parent)
        {
            this.pMB2iF0wi2E = 4f;
            this.IQo2iDANu0C = 8f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(GaugePointer src)
        {
            base.Assign(src);
            LinearPointer pointer = src as LinearPointer;
            this.Height = pointer.Height;
            this.Width = pointer.Width;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            if (base.Parent.Vertical)
            {
                this.txo2ibebqkY(e);
            }
            else
            {
                this.UEg2ie3uHGD(e);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer, string prefix, GaugePointer diff)
        {
            base.Serialize(writer, prefix, diff);
            LinearPointer pointer = diff as LinearPointer;
            if (this.Height != pointer.Height)
            {
                writer.WriteFloat(prefix + ".Height", this.Height);
            }
            if (this.Width != pointer.Width)
            {
                writer.WriteFloat(prefix + ".Width", this.Width);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void txo2ibebqkY(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen =  .Cache.GetPen(base.BorderColor, base.BorderWidth *  .ScaleX, DashStyle.Solid);
            Brush brush =  .Cache.GetBrush(base.Color);
            this.iNp2iwLWo9D = (base.Parent.AbsLeft + (base.Parent.Width / 2f)) *  .ScaleX;
            this.Bks2ihukA2y = (((base.Parent.AbsTop + base.Parent.Height) - (0.5f * Units.Centimeters)) - ((float) (((base.Parent.Height - (1f * Units.Centimeters)) * (base.Parent.Value - base.Parent.Minimum)) / (base.Parent.Maximum - base.Parent.Minimum)))) *  .ScaleY;
            this.pMB2iF0wi2E = (base.Parent.Height * 0.036f) *  .ScaleY;
            this.IQo2iDANu0C = (base.Parent.Width * 0.4f) *  .ScaleX;
            float num = this.IQo2iDANu0C * 0.3f;
            float num2 = this.pMB2iF0wi2E / 2f;
            PointF[] points = new PointF[] { new PointF(this.iNp2iwLWo9D, this.Bks2ihukA2y), new PointF(this.iNp2iwLWo9D + num, this.Bks2ihukA2y - num2), new PointF(this.iNp2iwLWo9D + this.IQo2iDANu0C, this.Bks2ihukA2y - num2), new PointF(this.iNp2iwLWo9D + this.IQo2iDANu0C, this.Bks2ihukA2y + num2), new PointF(this.iNp2iwLWo9D + num, this.Bks2ihukA2y + num2) };
            if ((base.Parent as LinearGauge).Inverted)
            {
                points[1].X = this.iNp2iwLWo9D - num;
                points[2].X = this.iNp2iwLWo9D - this.IQo2iDANu0C;
                points[3].X = this.iNp2iwLWo9D - this.IQo2iDANu0C;
                points[4].X = this.iNp2iwLWo9D - num;
            }
            GraphicsPath path = new GraphicsPath();
            path.AddLines(points);
            path.AddLine(points[4], points[0]);
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UEg2ie3uHGD(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen =  .Cache.GetPen(base.BorderColor, base.BorderWidth *  .ScaleX, DashStyle.Solid);
            Brush brush =  .Cache.GetBrush(base.Color);
            this.iNp2iwLWo9D = ((base.Parent.AbsLeft + (0.5f * Units.Centimeters)) + ((float) (((base.Parent.Width - (1f * Units.Centimeters)) * (base.Parent.Value - base.Parent.Minimum)) / (base.Parent.Maximum - base.Parent.Minimum)))) *  .ScaleX;
            this.Bks2ihukA2y = (base.Parent.AbsTop + (base.Parent.Height / 2f)) *  .ScaleY;
            this.pMB2iF0wi2E = (base.Parent.Height * 0.4f) *  .ScaleY;
            this.IQo2iDANu0C = (base.Parent.Width * 0.036f) *  .ScaleX;
            float num = this.IQo2iDANu0C / 2f;
            float num2 = this.pMB2iF0wi2E * 0.3f;
            PointF[] points = new PointF[] { new PointF(this.iNp2iwLWo9D, this.Bks2ihukA2y), new PointF(this.iNp2iwLWo9D + num, this.Bks2ihukA2y + num2), new PointF(this.iNp2iwLWo9D + num, this.Bks2ihukA2y + this.pMB2iF0wi2E), new PointF(this.iNp2iwLWo9D - num, this.Bks2ihukA2y + this.pMB2iF0wi2E), new PointF(this.iNp2iwLWo9D - num, this.Bks2ihukA2y + num2) };
            if ((base.Parent as LinearGauge).Inverted)
            {
                points[1].Y = this.Bks2ihukA2y - num2;
                points[2].Y = this.Bks2ihukA2y - this.pMB2iF0wi2E;
                points[3].Y = this.Bks2ihukA2y - this.pMB2iF0wi2E;
                points[4].Y = this.Bks2ihukA2y - num2;
            }
            GraphicsPath path = new GraphicsPath();
            path.AddLines(points);
            path.AddLine(points[4], points[0]);
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        [Browsable(false)]
        public float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pMB2iF0wi2E;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pMB2iF0wi2E = value;
        }

        [Browsable(false)]
        public float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.IQo2iDANu0C;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.IQo2iDANu0C = value;
        }
    }
}

