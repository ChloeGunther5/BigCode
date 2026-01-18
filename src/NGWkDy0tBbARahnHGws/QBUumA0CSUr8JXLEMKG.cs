namespace NGWkDy0tBbARahnHGws
{
    using FastReport.Export.OoXML;
    using LZiA8HA591HYXOLRBMy;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;
    using UDVCqqf7l4GPQkmaFZk;
    using XNihsMTRUkWiRSI1kiy;

    internal class QBUumA0CSUr8JXLEMKG : GZQpuwAmKu9xibXG3C2, IDisposable
    {
        private Hashtable lMq2rbG43qO;
        private FontFamily JMA2rwoXMk1;
        private YhMPniT2ZCnq4JAUQCP Lfm2rhx3T7r;
        internal float JHG2rFXGg58;
        internal FontStyle Nyh2rDRgTM4;
        internal float RN92rq3D8bb;
        public Guid hWF2rKWIDc5;
        public string Cic2rag5ttV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public QBUumA0CSUr8JXLEMKG(Font  )
        {
            this.JMA2rwoXMk1 =  .FontFamily;
            this.JHG2rFXGg58 =  .Size;
            this.Nyh2rDRgTM4 =  .Style;
            this.hWF2rKWIDc5 = Guid.NewGuid();
            this.Lfm2rhx3T7r = new YhMPniT2ZCnq4JAUQCP( );
            this.lMq2rbG43qO = new Hashtable();
            string str = this.hWF2rKWIDc5.ToString("N");
            this.Cic2rag5ttV = "";
            int num = 0;
            while (num < 8)
            {
                this.Cic2rag5ttV = this.Cic2rag5ttV + str[num];
                num++;
            }
            this.Cic2rag5ttV = this.Cic2rag5ttV + '-';
            int num2 = 0;
            while (num2 < 4)
            {
                this.Cic2rag5ttV = this.Cic2rag5ttV + str[num];
                num2++;
                num++;
            }
            this.Cic2rag5ttV = this.Cic2rag5ttV + '-';
            num2 = 0;
            while (num2 < 4)
            {
                this.Cic2rag5ttV = this.Cic2rag5ttV + str[num];
                num2++;
                num++;
            }
            this.Cic2rag5ttV = this.Cic2rag5ttV + '-';
            num2 = 0;
            while (num2 < 4)
            {
                this.Cic2rag5ttV = this.Cic2rag5ttV + str[num];
                num2++;
                num++;
            }
            this.Cic2rag5ttV = this.Cic2rag5ttV + '-';
            num2 = 0;
            while (num2 < 12)
            {
                this.Cic2rag5ttV = this.Cic2rag5ttV + str[num];
                num2++;
                num++;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string auw2r9NFnN2(string  , bool  )
        {
              = this.Lfm2rhx3T7r.mrYg4u03MuV( ,  );
            foreach (char ch in  )
            {
                this.kT32rGMpM5I(ch);
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.Lfm2rhx3T7r.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal unsafe void GWI2rENRqQN(byte[]  )
        {
            if ( .Length < 0x20)
            {
                throw new Exception("Font header error");
            }
            byte[] buffer = new byte[0x10];
            string str = this.hWF2rKWIDc5.ToString("N");
            for (int i = 0; i < buffer.Length; i++)
            {
                buffer[i] = Convert.ToByte(str.Substring(i * 2, 2), 0x10);
            }
            int num2 = 0;
            while (num2 < 2)
            {
                int num3 = 0;
                while (true)
                {
                    if (num3 >= 0x10)
                    {
                        num2++;
                        break;
                    }
                    byte* numPtr1 = &( [num3 + (num2 * 0x10)]);
                    numPtr1[0] = (byte) (numPtr1[0] ^ buffer[15 - num3]);
                    num3++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kT32rGMpM5I(char  )
        {
            ushort key =  ;
            if (!this.lMq2rbG43qO.ContainsKey(key))
            {
                int count = this.lMq2rbG43qO.Count;
                this.lMq2rbG43qO.Add(key, count);
            }
        }

        [DllImport("Gdi32.dll", EntryPoint="SelectObject")]
        private static extern IntPtr lit2rtunHtr(IntPtr  , IntPtr  );
        [DllImport("Gdi32.dll", EntryPoint="GetFontData", CharSet=CharSet.Auto)]
        private static extern uint td92rjfDSn6(IntPtr  , uint  , uint  , [In, Out] IntPtr  , uint  );
        [DllImport("Gdi32.dll", EntryPoint="DeleteObject")]
        private static extern IntPtr Tkq2rRIh5ru(IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string tuf2r3jwZXH(string  )
        {
            StringBuilder builder = new StringBuilder( .Length * 4);
            builder.Append("Indices=\"");
            for (int i = 0; i <  .Length; i++)
            {
                int num2 =  [i];
                builder.Append(num2.ToString()).Append(';');
            }
            builder.Remove(builder.Length - 1, 1);
            builder.Append("\" ");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Vod2rWmuSuq(Font  )
        {
            this.JMA2rwoXMk1 =  .FontFamily;
            this.JHG2rFXGg58 =  .Size;
            this.Nyh2rDRgTM4 =  .Style;
            this.RN92rq3D8bb =  .Height;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.microsoft.com/xps/2005/06/required-resource";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public byte[] X1t2rUPY0wD(XPSExport  )
        {
            float num = 96f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X());
            byte[] buffer = null;
            using (new Font(this.JMA2rwoXMk1, this.JHG2rFXGg58 * num, this.Nyh2rDRgTM4))
            {
                buffer = this.Lfm2rhx3T7r.DUQg4yAdcxg();
                this.GWI2rENRqQN(buffer);
                MemoryStream stream = new MemoryStream();
                stream.Write(buffer, 0, buffer.Length);
                stream.Position = 0L;
                 .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J(this.FileName), stream);
            }
            return buffer;
        }

        [DllImport("Gdi32.dll", EntryPoint="GetFontData", CharSet=CharSet.Auto)]
        private static extern uint YNr2rCAj1Rm(IntPtr  , uint  , uint  , [In, Out] byte[]  , uint  );

        public override string FileName =>
            "/Resources/" + this.Cic2rag5ttV + ".odttf";
    }
}

