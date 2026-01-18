namespace FastReport.Gauge.Linear
{
    using FastReport.Gauge;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class LinearScale : GaugeScale
    {
        private float FqiIVfMV02S;
        private float s7IIVQSFsI5;
        private float LrCIVdjZC6c;
        private float K1yIV6q7Hbv;
        private ScaleTicks xgfIVBO8Q1b;
        private ScaleTicks lbqIVy8dyHe;
        private int YUnIVusdcun;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LinearScale(GaugeObject parent) : base(parent)
        {
            this.xgfIVBO8Q1b = new ScaleTicks(10f, 2, Color.Black);
            this.lbqIVy8dyHe = new ScaleTicks(6f, 1, Color.Black);
            this.YUnIVusdcun = 6;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void arEIV0wJOPH(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen =  .Cache.GetPen(this.xgfIVBO8Q1b.Color, this.xgfIVBO8Q1b.Width *  .ScaleX, DashStyle.Solid);
            Brush brush =  .Cache.GetBrush(Color.Black);
            float num = this.FqiIVfMV02S;
            float num2 = this.s7IIVQSFsI5;
            float num3 = this.s7IIVQSFsI5 + this.LrCIVdjZC6c;
            float num4 = this.K1yIV6q7Hbv / ((float) (this.YUnIVusdcun - 1));
            int num5 = (int) ((base.Parent.Maximum - base.Parent.Minimum) / ((double) (this.YUnIVusdcun - 1)));
            Font font =  .Cache.GetFont(base.Font.Name, base.Parent.IsPrinting ? base.Font.Size : (((base.Font.Size *  .ScaleX) * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())), base.Font.Style);
            string text = base.Parent.Minimum.ToString();
            float y = num2 - ((0.4f * Units.Centimeters) *  .ScaleY);
            if ((base.Parent as LinearGauge).Inverted)
            {
                y = (num3 - graphics.MeasureString(text, base.Font).Height) + ((0.4f * Units.Centimeters) *  .ScaleY);
            }
            for (int i = 0; i < this.YUnIVusdcun; i++)
            {
                graphics.DrawLine(pen, num, num2, num, num3);
                SizeF ef = graphics.MeasureString(text, base.Font);
                graphics.DrawString(text, font, brush, num - ((ef.Width / 2f) *  .ScaleX), y);
                text = Convert.ToString((double) ((num5 * (i + 1)) + base.Parent.Minimum));
                num += num4;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(GaugeScale src)
        {
            base.Assign(src);
            LinearScale scale = src as LinearScale;
            this.MajorTicks.Assign(scale.MajorTicks);
            this.MinorTicks.Assign(scale.MinorTicks);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            if (base.Parent.Vertical)
            {
                this.FqiIVfMV02S = (base.Parent.AbsLeft + (0.7f * Units.Centimeters)) * e.ScaleX;
                this.s7IIVQSFsI5 = (base.Parent.AbsTop + (0.5f * Units.Centimeters)) * e.ScaleY;
                this.LrCIVdjZC6c = (base.Parent.Height - (1f * Units.Centimeters)) * e.ScaleY;
                this.K1yIV6q7Hbv = (base.Parent.Width - (1.4f * Units.Centimeters)) * e.ScaleX;
                this.nnkIVHPRhQZ(e);
                this.gQ2IVxWPeWw(e);
            }
            else
            {
                this.FqiIVfMV02S = (base.Parent.AbsLeft + (0.5f * Units.Centimeters)) * e.ScaleX;
                this.s7IIVQSFsI5 = (base.Parent.AbsTop + (0.6f * Units.Centimeters)) * e.ScaleY;
                this.LrCIVdjZC6c = (base.Parent.Height - (1.2f * Units.Centimeters)) * e.ScaleY;
                this.K1yIV6q7Hbv = (base.Parent.Width - (1f * Units.Centimeters)) * e.ScaleX;
                this.arEIV0wJOPH(e);
                this.n77IVPcce5o(e);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gQ2IVxWPeWw(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen =  .Cache.GetPen(this.lbqIVy8dyHe.Color, this.lbqIVy8dyHe.Width *  .ScaleX, DashStyle.Solid);
            float num = this.s7IIVQSFsI5 + this.LrCIVdjZC6c;
            float num2 = this.FqiIVfMV02S + (this.K1yIV6q7Hbv * 0.2f);
            float num3 = (this.FqiIVfMV02S + this.K1yIV6q7Hbv) - (this.K1yIV6q7Hbv * 0.2f);
            float num4 = (this.LrCIVdjZC6c / ((float) (this.YUnIVusdcun - 1))) / 4f;
            int num5 = 0;
            while (num5 < (this.YUnIVusdcun - 1))
            {
                num -= num4;
                int num6 = 0;
                while (true)
                {
                    if (num6 >= 3)
                    {
                        num5++;
                        break;
                    }
                    graphics.DrawLine(pen, num2, num, num3, num);
                    num -= num4;
                    num6++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void n77IVPcce5o(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen =  .Cache.GetPen(this.lbqIVy8dyHe.Color, this.lbqIVy8dyHe.Width *  .ScaleX, DashStyle.Solid);
            float num = this.FqiIVfMV02S;
            float num2 = this.s7IIVQSFsI5 + (this.LrCIVdjZC6c * 0.2f);
            float num3 = (this.s7IIVQSFsI5 + this.LrCIVdjZC6c) - (this.LrCIVdjZC6c * 0.2f);
            float num4 = (this.K1yIV6q7Hbv / ((float) (this.YUnIVusdcun - 1))) / 4f;
            int num5 = 0;
            while (num5 < (this.YUnIVusdcun - 1))
            {
                num += num4;
                int num6 = 0;
                while (true)
                {
                    if (num6 >= 3)
                    {
                        num5++;
                        break;
                    }
                    graphics.DrawLine(pen, num, num2, num, num3);
                    num += num4;
                    num6++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nnkIVHPRhQZ(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen =  .Cache.GetPen(this.xgfIVBO8Q1b.Color, this.xgfIVBO8Q1b.Width *  .ScaleX, DashStyle.Solid);
            Brush brush =  .Cache.GetBrush(Color.Black);
            float num = this.s7IIVQSFsI5 + this.LrCIVdjZC6c;
            float num2 = this.FqiIVfMV02S;
            float num3 = this.FqiIVfMV02S + this.K1yIV6q7Hbv;
            float num4 = this.LrCIVdjZC6c / ((float) (this.YUnIVusdcun - 1));
            int num5 = (int) ((base.Parent.Maximum - base.Parent.Minimum) / ((double) (this.YUnIVusdcun - 1)));
            Font font =  .Cache.GetFont(base.Font.Name, base.Parent.IsPrinting ? base.Font.Size : (((base.Font.Size *  .ScaleX) * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())), base.Font.Style);
            string text = base.Parent.Minimum.ToString();
            for (int i = 0; i < this.YUnIVusdcun; i++)
            {
                graphics.DrawLine(pen, num2, num, num3, num);
                SizeF ef = graphics.MeasureString(text, base.Font);
                float x = (num2 - (ef.Width *  .ScaleX)) - ((0.04f * Units.Centimeters) *  .ScaleX);
                if ((base.Parent as LinearGauge).Inverted)
                {
                    x = num3 + ((0.04f * Units.Centimeters) *  .ScaleX);
                }
                graphics.DrawString(text, font, brush, x, num - ((ef.Height / 2f) *  .ScaleY));
                text = Convert.ToString((double) ((num5 * (i + 1)) + base.Parent.Minimum));
                num -= num4;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer, string prefix, GaugeScale diff)
        {
            base.Serialize(writer, prefix, diff);
            LinearScale scale = diff as LinearScale;
            this.MajorTicks.Serialize(writer, prefix + ".MajorTicks", scale.MajorTicks);
            this.MinorTicks.Serialize(writer, prefix + ".MinorTicks", scale.MinorTicks);
        }

        [Browsable(true)]
        public ScaleTicks MajorTicks
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xgfIVBO8Q1b;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xgfIVBO8Q1b = value;
        }

        [Browsable(true)]
        public ScaleTicks MinorTicks
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lbqIVy8dyHe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lbqIVy8dyHe = value;
        }
    }
}

