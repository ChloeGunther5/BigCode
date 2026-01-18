namespace v9Kctq0q5Qc4cX0kov5
{
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class SaOZxM0AgLrdun7HiqD
    {
        private PageUnits HR02ficBPdf = PageUnits.Centimeters;
        private bool VoP2fSjkFjU = true;
        private float SAp2f7W9cdC = 2.5f;
        private float UKE2f4qQxP1 = 0.25f;
        private float aBa2f1YLEhO = 0.1f;
        private float fHc2fO2Mv7B = 10f;
        private float y0C2fvKDYcM;
        private Bitmap OgD2fNEMdaF;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SaOZxM0AgLrdun7HiqD()
        {
            this.P3K2xrCjZP7();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PageUnits BrR2f22USlx() => 
            this.HR02ficBPdf;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void J862xcRxckY()
        {
            this.OgD2fNEMdaF = new Bitmap(1, 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jCB2xJh3RLY(Graphics  , RectangleF  , float  )
        {
            Pen pen;
            int num3;
            Pen pen2 = new Pen(Color.FromArgb(0xff, 0xf8, 0xf8, 0xf8));
            Pen pen3 = new Pen(Color.FromArgb(0xff, 0xe8, 0xe8, 0xe8));
            float num = ((this.BrR2f22USlx() == PageUnits.Millimeters) || (this.BrR2f22USlx() == PageUnits.Centimeters)) ? (Units.Millimeters *  ) : (Units.TenthsOfInch *  );
            float left =  .Left;
            for (num3 = 0; left <  .Right; num3++)
            {
                pen = ((num3 % 10) != 0) ? (((num3 % 5) != 0) ? null : pen2) : pen3;
                if (pen != null)
                {
                     .DrawLine(pen, left,  .Top, left,  .Bottom);
                }
                left += num;
            }
            left =  .Top;
            for (num3 = 0; left <  .Bottom; num3++)
            {
                pen = ((num3 % 10) != 0) ? (((num3 % 5) != 0) ? null : pen2) : pen3;
                if (pen != null)
                {
                     .DrawLine(pen,  .Left, left,  .Right, left);
                }
                left += num;
            }
            pen2.Dispose();
            pen3.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JXp2xzQUKHx(Graphics  , RectangleF  , float  )
        {
            float num = this.y0C2fvKDYcM *  ;
            float num2 = num;
            if (( .Width > 0f) && (( .Height > 0f) && ((num > 2f) && (num2 > 2f))))
            {
                float num3 = 0f;
                if (this.OgD2fNEMdaF.Width != ((int)  .Width))
                {
                    this.OgD2fNEMdaF = new Bitmap((int)  .Width, 1);
                    num3 = 0f;
                    while (num3 < (((int)  .Width) - 1))
                    {
                        this.OgD2fNEMdaF.SetPixel((int) Math.Round((double) num3), 0, Color.Silver);
                        num3 += num;
                    }
                }
                for (num3 =  .Top; num3 < ( .Bottom - 1f); num3 += num2)
                {
                     .DrawImage(this.OgD2fNEMdaF, (int) Math.Round((double)  .Left), (int) Math.Round((double) num3));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void nAh2fZHIITE(Graphics  , RectangleF  , float  )
        {
            if (this.VoP2fSjkFjU)
            {
                this.JXp2xzQUKHx( ,  ,  );
            }
            else
            {
                this.jCB2xJh3RLY( ,  ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void P3K2xrCjZP7()
        {
            switch (this.HR02ficBPdf)
            {
                case PageUnits.Millimeters:
                    this.y0C2fvKDYcM = this.SAp2f7W9cdC * Units.Millimeters;
                    break;

                case PageUnits.Centimeters:
                    this.y0C2fvKDYcM = this.UKE2f4qQxP1 * Units.Centimeters;
                    break;

                case PageUnits.Inches:
                    this.y0C2fvKDYcM = this.aBa2f1YLEhO * Units.Inches;
                    break;

                case PageUnits.HundrethsOfInch:
                    this.y0C2fvKDYcM = this.fHc2fO2Mv7B * Units.HundrethsOfInch;
                    break;

                default:
                    break;
            }
            this.J862xcRxckY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void VYt2fIR7EeG(PageUnits  )
        {
            this.HR02ficBPdf =  ;
            this.P3K2xrCjZP7();
        }

        public bool Dotted
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VoP2fSjkFjU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VoP2fSjkFjU = value;
        }

        public float SnapSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.y0C2fvKDYcM;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                switch (this.BrR2f22USlx())
                {
                    case PageUnits.Millimeters:
                        this.SnapSizeMillimeters = value;
                        return;

                    case PageUnits.Centimeters:
                        this.SnapSizeCentimeters = value;
                        return;

                    case PageUnits.Inches:
                        this.SnapSizeInches = value;
                        return;

                    case PageUnits.HundrethsOfInch:
                        this.SnapSizeHundrethsOfInch = value;
                        return;
                }
            }
        }

        public float SnapSizeMillimeters
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.SAp2f7W9cdC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.SAp2f7W9cdC = value;
                this.P3K2xrCjZP7();
            }
        }

        public float SnapSizeCentimeters
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UKE2f4qQxP1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.UKE2f4qQxP1 = value;
                this.P3K2xrCjZP7();
            }
        }

        public float SnapSizeInches
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aBa2f1YLEhO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.aBa2f1YLEhO = value;
                this.P3K2xrCjZP7();
            }
        }

        public float SnapSizeHundrethsOfInch
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fHc2fO2Mv7B;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.fHc2fO2Mv7B = value;
                this.P3K2xrCjZP7();
            }
        }
    }
}

