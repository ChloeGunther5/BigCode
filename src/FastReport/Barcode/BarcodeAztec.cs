namespace FastReport.Barcode
{
    using FastReport.Utils;
    using FoEVA3yZO78Tm2sQ6io;
    using LYBiVGRfeyxyPIgFk3O;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Text;

    public class BarcodeAztec : Barcode2DBase
    {
        private zrGoQ7RJfLjLDPJH0F1 XnAIrM8EXHX;
        private int a2dIrigIITc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeAztec()
        {
            this.ErrorCorrectionPercent = 0x21;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(BarcodeBase source)
        {
            base.Assign(source);
            BarcodeAztec aztec = source as BarcodeAztec;
            this.ErrorCorrectionPercent = aztec.ErrorCorrectionPercent;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void H5Jj0Jg4DOF(Graphics g, float kx, float ky)
        {
            int num = 0;
            while (num < this.XnAIrM8EXHX.Height)
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.XnAIrM8EXHX.Width)
                    {
                        num++;
                        break;
                    }
                    bool flag = this.XnAIrM8EXHX.JP4IFmnOkAo(num, null).jaUIsBJUa3o(num2);
                    Brush brush = flag ? Brushes.Black : Brushes.White;
                    g.FillRectangle(brush, (float) ((num2 * 4) * kx), (float) ((num * 4) * ky), (float) (4f * kx), (float) (4f * ky));
                    num2++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override SizeF N5Pjwc06Otd()
        {
            int num = base.VLk843uuAu ? 0x12 : 0;
            return new SizeF((float) (this.XnAIrM8EXHX.Width * 4), (float) ((this.XnAIrM8EXHX.Height * 4) + num));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void rOZjwa6v2Am(string text, bool showText, int angle, float zoom)
        {
            base.rOZjwa6v2Am(text, showText, angle, zoom);
            this.XnAIrM8EXHX = YTKFbqyNaFpS9OplXbq.Hp8gM2bqAWg(Encoding.ASCII.GetBytes(text), this.ErrorCorrectionPercent, 0).Matrix;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Serialize(FRWriter writer, string prefix, BarcodeBase diff)
        {
            base.Serialize(writer, prefix, diff);
            BarcodeAztec aztec = diff as BarcodeAztec;
            if ((aztec == null) || (this.ErrorCorrectionPercent != aztec.ErrorCorrectionPercent))
            {
                writer.WriteInt(prefix + "ErrorCorrection", this.ErrorCorrectionPercent);
            }
        }

        [DefaultValue(0x21)]
        public int ErrorCorrectionPercent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a2dIrigIITc;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.a2dIrigIITc = (value < 5) ? 5 : ((value > 0x5f) ? 0x5f : value);
        }
    }
}

