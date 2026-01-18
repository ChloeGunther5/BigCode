namespace FastReport.Gauge.Simple
{
    using FastReport.Gauge;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class SimpleScale : GaugeScale
    {
        private float SWL2r8LkI11;
        private float mcr2r55OEcm;
        private float m5g2rngpjwF;
        private float ctR2rXkSEt9;
        private ScaleTicks unk2rMNp60f;
        private ScaleTicks tfF2ri7KJL8;
        private int BGd2rSDoLEd;
        private SimpleSubScale gIo2r7ftuFw;
        private SimpleSubScale Rmh2r4eHNEB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SimpleScale(GaugeObject parent) : base(parent)
        {
            this.unk2rMNp60f = new ScaleTicks(10f, 2, Color.Black);
            this.tfF2ri7KJL8 = new ScaleTicks(6f, 1, Color.Black);
            this.BGd2rSDoLEd = 6;
            this.gIo2r7ftuFw = new SimpleSubScale();
            this.Rmh2r4eHNEB = new SimpleSubScale();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(GaugeScale src)
        {
            base.Assign(src);
            SimpleScale scale = src as SimpleScale;
            this.MajorTicks.Assign(scale.MajorTicks);
            this.MinorTicks.Assign(scale.MinorTicks);
            this.FirstSubScale.Assign(scale.FirstSubScale);
            this.SecondSubScale.Assign(scale.SecondSubScale);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            if (base.Parent.Vertical)
            {
                this.SWL2r8LkI11 = (base.Parent.AbsLeft + (0.7f * Units.Centimeters)) * e.ScaleX;
                this.mcr2r55OEcm = (base.Parent.AbsTop + (0.5f * Units.Centimeters)) * e.ScaleY;
                this.m5g2rngpjwF = (base.Parent.Height - (1f * Units.Centimeters)) * e.ScaleY;
                this.ctR2rXkSEt9 = (base.Parent.Width - (1.4f * Units.Centimeters)) * e.ScaleX;
                this.TfU2rlNabgI(e);
                this.g9X2rkLPb2M(e);
            }
            else
            {
                this.SWL2r8LkI11 = (base.Parent.AbsLeft + (0.5f * Units.Centimeters)) * e.ScaleX;
                this.mcr2r55OEcm = (base.Parent.AbsTop + (0.6f * Units.Centimeters)) * e.ScaleY;
                this.m5g2rngpjwF = (base.Parent.Height - (1.2f * Units.Centimeters)) * e.ScaleY;
                this.ctR2rXkSEt9 = (base.Parent.Width - (1f * Units.Centimeters)) * e.ScaleX;
                this.L722rYFOjhq(e);
                this.XNy2rAjCqxi(e);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void g9X2rkLPb2M(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen =  .Cache.GetPen(this.tfF2ri7KJL8.Color, this.tfF2ri7KJL8.Width *  .ScaleY, DashStyle.Solid);
            float num = this.mcr2r55OEcm + this.m5g2rngpjwF;
            float num2 = this.SWL2r8LkI11 + (this.ctR2rXkSEt9 * 0.15f);
            float num3 = (this.SWL2r8LkI11 + (this.ctR2rXkSEt9 / 2f)) - (6f *  .ScaleX);
            float num4 = (this.SWL2r8LkI11 + (this.ctR2rXkSEt9 / 2f)) + (6f *  .ScaleX);
            float num5 = (this.SWL2r8LkI11 + this.ctR2rXkSEt9) - (this.ctR2rXkSEt9 * 0.15f);
            float num6 = (this.m5g2rngpjwF / ((float) (this.BGd2rSDoLEd - 1))) / 4f;
            if (this.gIo2r7ftuFw.Enabled)
            {
                int num7 = 0;
                while (num7 < (this.BGd2rSDoLEd - 1))
                {
                    num -= num6;
                    int num8 = 0;
                    while (true)
                    {
                        if (num8 >= 3)
                        {
                            num7++;
                            break;
                        }
                        graphics.DrawLine(pen, num2, num, num3, num);
                        num -= num6;
                        num8++;
                    }
                }
            }
            num = this.mcr2r55OEcm + this.m5g2rngpjwF;
            if (this.Rmh2r4eHNEB.Enabled)
            {
                int num9 = 0;
                while (num9 < (this.BGd2rSDoLEd - 1))
                {
                    num -= num6;
                    int num10 = 0;
                    while (true)
                    {
                        if (num10 >= 3)
                        {
                            num9++;
                            break;
                        }
                        graphics.DrawLine(pen, num4, num, num5, num);
                        num -= num6;
                        num10++;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void L722rYFOjhq(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen =  .Cache.GetPen(this.unk2rMNp60f.Color, this.unk2rMNp60f.Width *  .ScaleX, DashStyle.Solid);
            Brush brush =  .Cache.GetBrush(Color.Black);
            float num = this.SWL2r8LkI11;
            float num2 = this.mcr2r55OEcm;
            float num3 = (this.mcr2r55OEcm + (this.m5g2rngpjwF / 2f)) - (6f *  .ScaleY);
            float num4 = (this.mcr2r55OEcm + (this.m5g2rngpjwF / 2f)) + (6f *  .ScaleY);
            float num5 = this.mcr2r55OEcm + this.m5g2rngpjwF;
            float num6 = this.ctR2rXkSEt9 / ((float) (this.BGd2rSDoLEd - 1));
            int num7 = (int) ((base.Parent.Maximum - base.Parent.Minimum) / ((double) (this.BGd2rSDoLEd - 1)));
            Font font =  .Cache.GetFont(base.Font.Name, base.Parent.IsPrinting ? base.Font.Size : (((base.Font.Size *  .ScaleX) * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())), base.Font.Style);
            string text = base.Parent.Minimum.ToString();
            if (this.gIo2r7ftuFw.Enabled)
            {
                for (int i = 0; i < this.BGd2rSDoLEd; i++)
                {
                    graphics.DrawLine(pen, num, num2, num, num3);
                    if (this.gIo2r7ftuFw.ShowCaption)
                    {
                        SizeF ef = graphics.MeasureString(text, base.Font);
                        graphics.DrawString(text, font, brush, (float) (num - ((ef.Width / 2f) *  .ScaleX)), (float) (num2 - ((0.4f * Units.Centimeters) *  .ScaleY)));
                        text = Convert.ToString((double) ((num7 * (i + 1)) + base.Parent.Minimum));
                    }
                    num += num6;
                }
            }
            num = this.SWL2r8LkI11;
            text = base.Parent.Minimum.ToString();
            if (this.Rmh2r4eHNEB.Enabled)
            {
                for (int i = 0; i < this.BGd2rSDoLEd; i++)
                {
                    graphics.DrawLine(pen, num, num4, num, num5);
                    if (this.Rmh2r4eHNEB.ShowCaption)
                    {
                        SizeF ef2 = graphics.MeasureString(text, base.Font);
                        graphics.DrawString(text, font, brush, (float) (num - ((ef2.Width / 2f) *  .ScaleX)), (float) (num5 + ((0.08f * Units.Centimeters) *  .ScaleY)));
                        text = Convert.ToString((double) ((num7 * (i + 1)) + base.Parent.Minimum));
                    }
                    num += num6;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer, string prefix, GaugeScale diff)
        {
            base.Serialize(writer, prefix, diff);
            SimpleScale scale = diff as SimpleScale;
            this.MajorTicks.Serialize(writer, prefix + ".MajorTicks", scale.MajorTicks);
            this.MinorTicks.Serialize(writer, prefix + ".MinorTicks", scale.MinorTicks);
            this.FirstSubScale.Serialize(writer, prefix + ".FirstSubScale", scale.FirstSubScale);
            this.SecondSubScale.Serialize(writer, prefix + ".SecondSubScale", scale.SecondSubScale);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TfU2rlNabgI(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen =  .Cache.GetPen(this.unk2rMNp60f.Color, this.unk2rMNp60f.Width *  .ScaleY, DashStyle.Solid);
            Brush brush =  .Cache.GetBrush(Color.Black);
            float num = this.mcr2r55OEcm + this.m5g2rngpjwF;
            float num2 = this.SWL2r8LkI11;
            float num3 = (this.SWL2r8LkI11 + (this.ctR2rXkSEt9 / 2f)) - (6f *  .ScaleX);
            float num4 = (this.SWL2r8LkI11 + (this.ctR2rXkSEt9 / 2f)) + (6f *  .ScaleX);
            float num5 = this.SWL2r8LkI11 + this.ctR2rXkSEt9;
            float num6 = this.m5g2rngpjwF / ((float) (this.BGd2rSDoLEd - 1));
            int num7 = (int) ((base.Parent.Maximum - base.Parent.Minimum) / ((double) (this.BGd2rSDoLEd - 1)));
            Font font =  .Cache.GetFont(base.Font.Name, base.Parent.IsPrinting ? base.Font.Size : (((base.Font.Size *  .ScaleX) * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X())), base.Font.Style);
            string text = base.Parent.Minimum.ToString();
            if (this.gIo2r7ftuFw.Enabled)
            {
                for (int i = 0; i < this.BGd2rSDoLEd; i++)
                {
                    graphics.DrawLine(pen, num2, num, num3, num);
                    if (this.gIo2r7ftuFw.ShowCaption)
                    {
                        SizeF ef = graphics.MeasureString(text, base.Font);
                        graphics.DrawString(text, font, brush, (float) ((num2 - (ef.Width *  .ScaleX)) - ((0.04f * Units.Centimeters) *  .ScaleX)), (float) (num - ((ef.Height / 2f) *  .ScaleY)));
                        text = Convert.ToString((double) ((num7 * (i + 1)) + base.Parent.Minimum));
                    }
                    num -= num6;
                }
            }
            num = this.mcr2r55OEcm + this.m5g2rngpjwF;
            text = base.Parent.Minimum.ToString();
            if (this.Rmh2r4eHNEB.Enabled)
            {
                for (int i = 0; i < this.BGd2rSDoLEd; i++)
                {
                    graphics.DrawLine(pen, num4, num, num5, num);
                    if (this.Rmh2r4eHNEB.ShowCaption)
                    {
                        SizeF ef2 = graphics.MeasureString(text, base.Font);
                        graphics.DrawString(text, font, brush, (float) (num5 + ((0.04f * Units.Centimeters) *  .ScaleX)), (float) (num - ((ef2.Height / 2f) *  .ScaleY)));
                        text = Convert.ToString((double) ((num7 * (i + 1)) + base.Parent.Minimum));
                    }
                    num -= num6;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XNy2rAjCqxi(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            Pen pen =  .Cache.GetPen(this.tfF2ri7KJL8.Color, this.tfF2ri7KJL8.Width *  .ScaleX, DashStyle.Solid);
            float num = this.SWL2r8LkI11;
            float num2 = this.mcr2r55OEcm + (this.m5g2rngpjwF * 0.15f);
            float num3 = (this.mcr2r55OEcm + (this.m5g2rngpjwF / 2f)) - (6f *  .ScaleY);
            float num4 = (this.mcr2r55OEcm + (this.m5g2rngpjwF / 2f)) + (6f *  .ScaleY);
            float num5 = (this.mcr2r55OEcm + this.m5g2rngpjwF) - (this.m5g2rngpjwF * 0.15f);
            float num6 = (this.ctR2rXkSEt9 / ((float) (this.BGd2rSDoLEd - 1))) / 4f;
            if (this.gIo2r7ftuFw.Enabled)
            {
                int num7 = 0;
                while (num7 < (this.BGd2rSDoLEd - 1))
                {
                    num += num6;
                    int num8 = 0;
                    while (true)
                    {
                        if (num8 >= 3)
                        {
                            num7++;
                            break;
                        }
                        graphics.DrawLine(pen, num, num2, num, num3);
                        num += num6;
                        num8++;
                    }
                }
            }
            num = this.SWL2r8LkI11;
            if (this.Rmh2r4eHNEB.Enabled)
            {
                int num9 = 0;
                while (num9 < (this.BGd2rSDoLEd - 1))
                {
                    num += num6;
                    int num10 = 0;
                    while (true)
                    {
                        if (num10 >= 3)
                        {
                            num9++;
                            break;
                        }
                        graphics.DrawLine(pen, num, num4, num, num5);
                        num += num6;
                        num10++;
                    }
                }
            }
        }

        [Browsable(true)]
        public ScaleTicks MajorTicks
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.unk2rMNp60f;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.unk2rMNp60f = value;
        }

        [Browsable(true)]
        public ScaleTicks MinorTicks
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tfF2ri7KJL8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tfF2ri7KJL8 = value;
        }

        [Browsable(true)]
        public SimpleSubScale FirstSubScale
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gIo2r7ftuFw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gIo2r7ftuFw = value;
        }

        [Browsable(true)]
        public SimpleSubScale SecondSubScale
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Rmh2r4eHNEB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Rmh2r4eHNEB = value;
        }
    }
}

