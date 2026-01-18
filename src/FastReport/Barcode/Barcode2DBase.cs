namespace FastReport.Barcode
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public abstract class Barcode2DBase : BarcodeBase
    {
        private static Font jQUbljjuVW = new Font("Arial", 8f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected Barcode2DBase()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Buejwnoa50m(Graphics g, RectangleF displayRect)
        {
            float num = ((base.dU2870Wjbj == 90) || (base.dU2870Wjbj == 270)) ? displayRect.Height : displayRect.Width;
            float num2 = ((base.dU2870Wjbj == 90) || (base.dU2870Wjbj == 270)) ? displayRect.Width : displayRect.Height;
            GraphicsState gstate = g.Save();
            try
            {
                g.TranslateTransform(displayRect.Left, displayRect.Top);
                g.RotateTransform((float) base.dU2870Wjbj);
                int num3 = base.dU2870Wjbj;
                if (num3 == 90)
                {
                    g.TranslateTransform(0f, -displayRect.Width);
                }
                else if (num3 == 180)
                {
                    g.TranslateTransform(-displayRect.Width, -displayRect.Height);
                }
                else if (num3 == 270)
                {
                    g.TranslateTransform(-displayRect.Height, 0f);
                }
                this.kQybAKTPaT(g, num, num2);
            }
            finally
            {
                g.Restore(gstate);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void H5Jj0Jg4DOF(Graphics g, float kx, float ky)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kQybAKTPaT(Graphics  , float  , float  )
        {
            SizeF ef = this.N5Pjwc06Otd();
            float kx =   / ef.Width;
            float ky =   / ef.Height;
            this.H5Jj0Jg4DOF( , kx, ky);
            if (base.VLk843uuAu)
            {
                string text = this.j93jwt3msZ8(base.q1Z8Sui38C);
                float num3 = (18f / ((float) ((int)  .MeasureString(text, jQUbljjuVW).Height))) * ky;
                using (Font font = new Font(jQUbljjuVW.Name, jQUbljjuVW.Size * num3, jQUbljjuVW.Style))
                {
                     .DrawString(text, font, Brushes.Black, new RectangleF(0f,   - (18f * ky),  , 18f * ky));
                }
            }
        }
    }
}

