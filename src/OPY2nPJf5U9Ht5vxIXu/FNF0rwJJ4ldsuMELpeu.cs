namespace OPY2nPJf5U9Ht5vxIXu
{
    using System;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal static class FNF0rwJJ4ldsuMELpeu
    {
        private static Font S34ISmhET9a;
        private static Font oJQIS0ECdvD;
        private static Font y6BISPLgARe;
        private static Font wvUISHPqbeY;
        private static Font RxsISxuoO1e;
        private static int YHkISf1IBMj;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int anfISLAv4eq()
        {
            int dpiX;
            using (Bitmap bitmap = new Bitmap(1, 1))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    dpiX = (int) graphics.DpiX;
                }
            }
            return dpiX;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static SizeF dbIISTBLakE(string  ) => 
            dOFISsYl01Y( , zbAISGfteaM());

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static SizeF dOFISsYl01Y(string  , Font  )
        {
            SizeF ef;
            using (Bitmap bitmap = new Bitmap(1, 1))
            {
                using (StringFormat format = new StringFormat())
                {
                    ef = vmKISt8IH2o(Graphics.FromImage(bitmap),  ,  , format);
                }
            }
            return ef;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Font iPKISbLDwwr()
        {
            wvUISHPqbeY ??= new Font("Arial", 10f);
            return wvUISHPqbeY;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void iZ0ISC4DgOP(Bitmap  , int  , int  , Color  , Color  )
        {
            if ((  >= 0) && ((  >= 0) && ((  <  .Width) && ((  <  .Height) && ( .GetPixel( ,  ) ==  )))))
            {
                 .SetPixel( ,  ,  );
                iZ0ISC4DgOP( ,   - 1,  ,  ,  );
                iZ0ISC4DgOP( ,   + 1,  ,  ,  );
                iZ0ISC4DgOP( ,  ,   - 1,  ,  );
                iZ0ISC4DgOP( ,  ,   + 1,  ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int QudISKcRn2i()
        {
            int num;
            using (Bitmap bitmap = new Bitmap(1, 1))
            {
                using (Graphics.FromImage(bitmap))
                {
                    num = (int) Math.Round((double) dOFISsYl01Y("Wg", zbAISGfteaM()).Height);
                }
            }
            return num;
        }

        [DllImport("user32.dll", EntryPoint="SendMessage")]
        private static extern IntPtr VkKISjIHIPT(IntPtr  , int  , IntPtr  , QQhkljJ2riM28olRbdC  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static SizeF vmKISt8IH2o(Graphics  , string  , Font  , StringFormat  ) => 
            xrpISRc09fX( ,  ,  , new RectangleF(0f, 0f, 10000f, 10000f),  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Font wwSISDcYX9q()
        {
            if (oJQIS0ECdvD == null)
            {
                float num = 96f / ((float) zb3ISUQC81X());
                string twoLetterISOLanguageName = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
                if (twoLetterISOLanguageName != null)
                {
                    if (twoLetterISOLanguageName == "ja")
                    {
                        oJQIS0ECdvD = new Font("MS UI Gothic", 9f * num);
                        goto TR_0000;
                    }
                    else if (twoLetterISOLanguageName == "zh")
                    {
                        oJQIS0ECdvD = new Font("SimSun", 9f * num);
                        goto TR_0000;
                    }
                }
                oJQIS0ECdvD = new Font("Tahoma", 8f * num);
            }
        TR_0000:
            return oJQIS0ECdvD;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Font Xn2ISWyvYbI()
        {
            if (y6BISPLgARe == null)
            {
                string twoLetterISOLanguageName = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
                if (twoLetterISOLanguageName != null)
                {
                    if (twoLetterISOLanguageName == "ja")
                    {
                        y6BISPLgARe = new Font("MS UI Gothic", 9f);
                        goto TR_0000;
                    }
                    else if (twoLetterISOLanguageName == "zh")
                    {
                        y6BISPLgARe = new Font("SimSun", 9f);
                        goto TR_0000;
                    }
                }
                y6BISPLgARe = new Font("Arial", 10f);
            }
        TR_0000:
            return y6BISPLgARe;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static SizeF xrpISRc09fX(Graphics  , string  , Font  , RectangleF  , StringFormat  )
        {
            if (string.IsNullOrEmpty( ))
            {
                return new SizeF(0f, 0f);
            }
            CharacterRange[] ranges = new CharacterRange[] { new CharacterRange(0,  .Length) };
            StringFormatFlags formatFlags =  .FormatFlags;
             .FormatFlags |= StringFormatFlags.MeasureTrailingSpaces;
             .SetMeasurableCharacterRanges(ranges);
            Region[] regionArray =  .MeasureCharacterRanges( ,  ,  ,  );
             .FormatFlags = formatFlags;
            RectangleF bounds = regionArray[0].GetBounds( );
            regionArray[0].Dispose();
            return bounds.Size;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Font ycjISh2EnHK()
        {
            RxsISxuoO1e ??= new Font("Courier New", 10f);
            return RxsISxuoO1e;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Bitmap z63ISE3uU4q(Control  , bool  )
        {
            Bitmap image = new Bitmap( .Width,  .Height);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                IntPtr hdc = graphics.GetHdc();
                QQhkljJ2riM28olRbdC dc = 14;
                if ( )
                {
                    dc |= (QQhkljJ2riM28olRbdC) 0x10;
                }
                VkKISjIHIPT( .Handle, 0x317, hdc, dc);
                graphics.ReleaseHdc(hdc);
            }
            return image;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int zb3ISUQC81X()
        {
            YHkISf1IBMj ??= anfISLAv4eq();
            return YHkISf1IBMj;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Font zbAISGfteaM()
        {
            if (S34ISmhET9a == null)
            {
                string twoLetterISOLanguageName = CultureInfo.CurrentCulture.TwoLetterISOLanguageName;
                if (twoLetterISOLanguageName != null)
                {
                    if (twoLetterISOLanguageName == "ja")
                    {
                        S34ISmhET9a = new Font("MS UI Gothic", 9f);
                        goto TR_0000;
                    }
                    else if (twoLetterISOLanguageName == "zh")
                    {
                        S34ISmhET9a = new Font("SimSun", 9f);
                        goto TR_0000;
                    }
                }
                S34ISmhET9a = new Font("Tahoma", 8f);
            }
        TR_0000:
            return S34ISmhET9a;
        }

        [Flags]
        private enum QQhkljJ2riM28olRbdC
        {
        }
    }
}

