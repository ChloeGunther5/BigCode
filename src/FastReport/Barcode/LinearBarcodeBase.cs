namespace FastReport.Barcode
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;
    using UW1BjRdDdoMNayvuQCV;

    public class LinearBarcodeBase : BarcodeBase
    {
        private float ym38WEFtFw;
        private float[] Lne8ecMuXs = new float[4];
        private bool UEh8bUBdWw;
        internal RectangleF vnM8wdtnnc;
        internal RectangleF n488h6KPnH;
        internal static Font oj28Fyr4HU = new Font("Arial", 8f);
        internal static Font ihT8DR0rn1 = new Font("Arial", 6f);
        internal bool qUd8qAbpNa;
        internal float ax28KC29df;
        internal float hxb8ax1IyS;
        internal float a3E8mrhagR;
        internal float nAN80HFd7l;
        internal string i5p8P0sHAQ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LinearBarcodeBase()
        {
            this.WideBarRatio = 2f;
            this.UEh8bUBdWw = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string aAy8CWnTZ8(string  , int  ) => 
            !this.CalcCheckSum ? this.t6G8tMB6f1( ) : this.jWo8RMB1fj(this.t6G8tMB6f1(  - 1));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(BarcodeBase source)
        {
            base.Assign(source);
            LinearBarcodeBase base2 = source as LinearBarcodeBase;
            this.WideBarRatio = base2.WideBarRatio;
            this.CalcCheckSum = base2.CalcCheckSum;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override unsafe void Buejwnoa50m(Graphics g, RectangleF displayRect)
        {
            float num = this.N5Pjwc06Otd().Width / 1.25f;
            float num2 = ((base.dU2870Wjbj == 90) || (base.dU2870Wjbj == 270)) ? displayRect.Height : displayRect.Width;
            float num3 = ((base.dU2870Wjbj == 90) || (base.dU2870Wjbj == 270)) ? displayRect.Width : displayRect.Height;
            base.tCf81ZMsRH = num2 / num;
            this.n488h6KPnH.Height = num3 / base.tCf81ZMsRH;
            if (base.VLk843uuAu)
            {
                RectangleF* efPtr1 = &this.n488h6KPnH;
                efPtr1.Height -= 14f;
                if (this.qUd8qAbpNa)
                {
                    this.n488h6KPnH.Y = 14f;
                }
            }
            this.vnM8wdtnnc.Height = num3 / base.tCf81ZMsRH;
            GraphicsState gstate = g.Save();
            try
            {
                g.TranslateTransform(displayRect.Left, displayRect.Top);
                g.RotateTransform((float) base.dU2870Wjbj);
                int num4 = base.dU2870Wjbj;
                if (num4 == 90)
                {
                    g.TranslateTransform(0f, -displayRect.Width);
                }
                else if (num4 == 180)
                {
                    g.TranslateTransform(-displayRect.Width, -displayRect.Height);
                }
                else if (num4 == 270)
                {
                    g.TranslateTransform(-displayRect.Height, 0f);
                }
                g.TranslateTransform(this.n488h6KPnH.Left * base.tCf81ZMsRH, 0f);
                this.Wvb8Nf1CHl(this.i5p8P0sHAQ, g, base.tCf81ZMsRH);
                if (base.VLk843uuAu)
                {
                    this.lu3jw8TZg4y(g, base.q1Z8Sui38C);
                }
            }
            finally
            {
                g.Restore(gstate);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void c6O8vwytdh()
        {
            this.Lne8ecMuXs[0] = 1f;
            this.Lne8ecMuXs[1] = this.Lne8ecMuXs[0] * this.WideBarRatio;
            this.Lne8ecMuXs[2] = this.Lne8ecMuXs[1] * 1.5f;
            this.Lne8ecMuXs[3] = this.Lne8ecMuXs[1] * 2f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float e728UG1YwH(string  )
        {
            float num = 0f;
            foreach (char ch in  )
            {
                float num2;
                sNxv7kduGEJpCpWPOXB pwpoxb;
                this.pV28THAnTW(ch, out num2, out pwpoxb);
                num += num2;
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void F3F89q6X86(Graphics  , float  , float  , string  )
        {
            this.kvA8GbTgJ6( ,  ,  ,  , false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string jWo8RMB1fj(string  ) => 
            this.s188LOWeOA( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal unsafe void kvA8GbTgJ6(Graphics  , float  , float  , string  , bool  )
        {
            if (!string.IsNullOrEmpty( ))
            {
                float num = (14f / ((float) ((int)  .MeasureString( , oj28Fyr4HU).Height))) * base.tCf81ZMsRH;
                Font font =   ? ihT8DR0rn1 : oj28Fyr4HU;
                using (Font font2 = new Font(font.Name, font.Size * num, font.Style))
                {
                    SizeF ef =  .MeasureString( , font2);
                    SizeF* efPtr1 = &ef;
                    efPtr1.Width /= base.tCf81ZMsRH;
                    SizeF* efPtr2 = &ef;
                    efPtr2.Height /= base.tCf81ZMsRH;
                     .DrawString( , font2, Brushes.Black, (float) ((  + (((  -  ) - ef.Width) / 2f)) * base.tCf81ZMsRH), (float) ((this.qUd8qAbpNa ? 0f : (this.vnM8wdtnnc.Height - ef.Height)) * base.tCf81ZMsRH));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void lu3jw8TZg4y(Graphics g, string data)
        {
            data = this.j93jwt3msZ8(data);
            this.F3F89q6X86(g, 0f, this.vnM8wdtnnc.Width, data);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override SizeF N5Pjwc06Otd()
        {
            float width = this.e728UG1YwH(this.Code);
            float x = 0f;
            float num3 = 0f;
            if (base.VLk843uuAu)
            {
                float num4 = 0f;
                using (Bitmap bitmap = new Bitmap(1, 1))
                {
                    num4 = Graphics.FromImage(bitmap).MeasureString(base.q1Z8Sui38C, oj28Fyr4HU, 0x186a0).Width;
                }
                if (width < num4)
                {
                    x = ((num4 - width) / 2f) + 2f;
                    num3 = x;
                }
            }
            if (this.a3E8mrhagR != 0f)
            {
                x = this.a3E8mrhagR;
            }
            if (this.nAN80HFd7l != 0f)
            {
                num3 = this.nAN80HFd7l;
            }
            this.vnM8wdtnnc = new RectangleF(0f, 0f, (width + x) + num3, 0f);
            this.n488h6KPnH = new RectangleF(x, 0f, width, 0f);
            return new SizeF(this.vnM8wdtnnc.Width * 1.25f, 0f);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pV28THAnTW(char  , out float  , out sNxv7kduGEJpCpWPOXB  )
        {
            switch ( )
            {
                case '0':
                      = this.Lne8ecMuXs[0];
                      = (sNxv7kduGEJpCpWPOXB) 0;
                    return;

                case '1':
                      = this.Lne8ecMuXs[1];
                      = (sNxv7kduGEJpCpWPOXB) 0;
                    return;

                case '2':
                      = this.Lne8ecMuXs[2];
                      = (sNxv7kduGEJpCpWPOXB) 0;
                    return;

                case '3':
                      = this.Lne8ecMuXs[3];
                      = (sNxv7kduGEJpCpWPOXB) 0;
                    return;

                case '5':
                      = this.Lne8ecMuXs[0];
                      = (sNxv7kduGEJpCpWPOXB) 1;
                    return;

                case '6':
                      = this.Lne8ecMuXs[1];
                      = (sNxv7kduGEJpCpWPOXB) 1;
                    return;

                case '7':
                      = this.Lne8ecMuXs[2];
                      = (sNxv7kduGEJpCpWPOXB) 1;
                    return;

                case '8':
                      = this.Lne8ecMuXs[3];
                      = (sNxv7kduGEJpCpWPOXB) 1;
                    return;

                case '9':
                      = this.Lne8ecMuXs[0];
                      = (sNxv7kduGEJpCpWPOXB) 2;
                    return;

                case 'A':
                      = this.Lne8ecMuXs[0];
                      = (sNxv7kduGEJpCpWPOXB) 3;
                    return;

                case 'B':
                      = this.Lne8ecMuXs[1];
                      = (sNxv7kduGEJpCpWPOXB) 3;
                    return;

                case 'C':
                      = this.Lne8ecMuXs[2];
                      = (sNxv7kduGEJpCpWPOXB) 3;
                    return;

                case 'D':
                      = this.Lne8ecMuXs[3];
                      = (sNxv7kduGEJpCpWPOXB) 3;
                    return;
            }
            throw new Exception("internal Error");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int rFd8sH3qE0(char  ) => 
            int.Parse(Convert.ToString( ));

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void rOZjwa6v2Am(string text, bool showText, int angle, float zoom)
        {
            text = text.Trim();
            base.rOZjwa6v2Am(text, showText, angle, zoom);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string s188LOWeOA(string  )
        {
            int num = 0;
            int length =  .Length;
            for (int i = 0; i <  .Length; i++)
            {
                num = ((length % 2) != 0) ? (num + (int.Parse( [i].ToString()) * 3)) : (num + int.Parse( [i].ToString()));
                length--;
            }
            return (((num % 10) != 0) ? (  + (10 - (num % 10)).ToString()) : (  + "0"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Serialize(FRWriter writer, string prefix, BarcodeBase diff)
        {
            base.Serialize(writer, prefix, diff);
            LinearBarcodeBase base2 = diff as LinearBarcodeBase;
            if ((base2 == null) || (this.WideBarRatio != base2.WideBarRatio))
            {
                writer.WriteValue(prefix + "WideBarRatio", this.WideBarRatio);
            }
            if ((base2 == null) || (this.CalcCheckSum != base2.CalcCheckSum))
            {
                writer.WriteBool(prefix + "CalcCheckSum", this.CalcCheckSum);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string t6G8tMB6f1(int  )
        {
            string str = "";
            for (int i = 0; i < (  - base.q1Z8Sui38C.Length); i++)
            {
                str = "0" + str;
            }
            return (str + base.q1Z8Sui38C).Substring(0,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string tfc8jroJ6N(string  )
        {
            StringBuilder builder = new StringBuilder( );
            for (int i = 0; i <  .Length; i++)
            {
                int num2 =  [i] - '\x0001';
                if ((i % 2) == 0)
                {
                    num2 += 5;
                }
                builder[i] = (char) num2;
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Wvb8Nf1CHl(string  , Graphics  , float  )
        {
            using (Pen pen = new Pen(Color.Black))
            {
                float num = 0f;
                foreach (char ch in  )
                {
                    float num2;
                    sNxv7kduGEJpCpWPOXB pwpoxb;
                    this.pV28THAnTW(ch, out num2, out pwpoxb);
                    float height = this.n488h6KPnH.Height;
                    if (pwpoxb == ((sNxv7kduGEJpCpWPOXB) 2))
                    {
                        height = (this.n488h6KPnH.Height * 2f) / 5f;
                    }
                    else if ((pwpoxb == ((sNxv7kduGEJpCpWPOXB) 3)) && base.VLk843uuAu)
                    {
                        height += 7f;
                    }
                    num2 *=  ;
                    height *=  ;
                    pen.Width = num2;
                    if (pwpoxb == ((sNxv7kduGEJpCpWPOXB) 2))
                    {
                         .DrawLine(pen, (float) (num + (num2 / 2f)), (float) (this.n488h6KPnH.Bottom *  ), (float) (num + (num2 / 2f)), (float) ((this.n488h6KPnH.Bottom *  ) - height));
                    }
                    else if (pwpoxb != ((sNxv7kduGEJpCpWPOXB) 0))
                    {
                         .DrawLine(pen, (float) (num + (num2 / 2f)), (float) (this.n488h6KPnH.Top *  ), (float) (num + (num2 / 2f)), (float) ((this.n488h6KPnH.Top *  ) + height));
                    }
                    num += num2;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual string WVrjwl3eGOH() => 
            "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ybs8O6vyJm(string  )
        {
            foreach (char ch in  )
            {
                if ((ch < '0') || (ch > '9'))
                {
                    throw new Exception(Res.Get("Messages,InvalidBarcode2"));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string zjn8E2fcRy(string  )
        {
            StringBuilder builder = new StringBuilder( );
            for (int i = 0; i <  .Length; i++)
            {
                char ch = builder[i];
                if ((ch >= '5') && (ch <= '8'))
                {
                    ch = (char) ((ch - '5') + 0x41);
                }
                builder[i] = ch;
            }
            return builder.ToString();
        }

        [DefaultValue(true)]
        public bool CalcCheckSum
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UEh8bUBdWw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.UEh8bUBdWw = value;
        }

        [DefaultValue((float) 2f)]
        public float WideBarRatio
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ym38WEFtFw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.ym38WEFtFw = value;
                if ((this.ax28KC29df != 0f) && (this.ym38WEFtFw < this.ax28KC29df))
                {
                    this.ym38WEFtFw = this.ax28KC29df;
                }
                if ((this.hxb8ax1IyS != 0f) && (this.ym38WEFtFw > this.hxb8ax1IyS))
                {
                    this.ym38WEFtFw = this.hxb8ax1IyS;
                }
            }
        }

        [Browsable(false)]
        public virtual bool IsNumeric =>
            true;

        private string Code
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                this.c6O8vwytdh();
                this.i5p8P0sHAQ = this.WVrjwl3eGOH();
                return this.i5p8P0sHAQ;
            }
        }
    }
}

