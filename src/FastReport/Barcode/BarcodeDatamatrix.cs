namespace FastReport.Barcode
{
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Text;

    public class BarcodeDatamatrix : Barcode2DBase
    {
        private static readonly LkwV9mdo5h8RAyciEY7[] djCbL0RFeW;
        private short[] aXpbTCXBpB;
        private byte[] NZibskEbun;
        private int d85btLGUbS;
        private int I9BbRxbIEx;
        private DatamatrixSymbolSize vVZbC9yc1B;
        private DatamatrixEncoding IO1bjkjHHt;
        private int YLDbELwUQO;
        private int YKpbUkytgZ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static BarcodeDatamatrix()
        {
            LkwV9mdo5h8RAyciEY7[] ieyArray = new LkwV9mdo5h8RAyciEY7[] { new LkwV9mdo5h8RAyciEY7(10, 10, 10, 10, 3, 3, 5), new LkwV9mdo5h8RAyciEY7(12, 12, 12, 12, 5, 5, 7), new LkwV9mdo5h8RAyciEY7(8, 0x12, 8, 0x12, 5, 5, 7), new LkwV9mdo5h8RAyciEY7(14, 14, 14, 14, 8, 8, 10), new LkwV9mdo5h8RAyciEY7(8, 0x20, 8, 0x10, 10, 10, 11), new LkwV9mdo5h8RAyciEY7(0x10, 0x10, 0x10, 0x10, 12, 12, 12), new LkwV9mdo5h8RAyciEY7(12, 0x1a, 12, 0x1a, 0x10, 0x10, 14), new LkwV9mdo5h8RAyciEY7(0x12, 0x12, 0x12, 0x12, 0x12, 0x12, 14), new LkwV9mdo5h8RAyciEY7(20, 20, 20, 20, 0x16, 0x16, 0x12) };
            ieyArray[9] = new LkwV9mdo5h8RAyciEY7(12, 0x24, 12, 0x12, 0x16, 0x16, 0x12);
            ieyArray[10] = new LkwV9mdo5h8RAyciEY7(0x16, 0x16, 0x16, 0x16, 30, 30, 20);
            ieyArray[11] = new LkwV9mdo5h8RAyciEY7(0x10, 0x24, 0x10, 0x12, 0x20, 0x20, 0x18);
            ieyArray[12] = new LkwV9mdo5h8RAyciEY7(0x18, 0x18, 0x18, 0x18, 0x24, 0x24, 0x18);
            ieyArray[13] = new LkwV9mdo5h8RAyciEY7(0x1a, 0x1a, 0x1a, 0x1a, 0x2c, 0x2c, 0x1c);
            ieyArray[14] = new LkwV9mdo5h8RAyciEY7(0x10, 0x30, 0x10, 0x18, 0x31, 0x31, 0x1c);
            ieyArray[15] = new LkwV9mdo5h8RAyciEY7(0x20, 0x20, 0x10, 0x10, 0x3e, 0x3e, 0x24);
            ieyArray[0x10] = new LkwV9mdo5h8RAyciEY7(0x24, 0x24, 0x12, 0x12, 0x56, 0x56, 0x2a);
            ieyArray[0x11] = new LkwV9mdo5h8RAyciEY7(40, 40, 20, 20, 0x72, 0x72, 0x30);
            ieyArray[0x12] = new LkwV9mdo5h8RAyciEY7(0x2c, 0x2c, 0x16, 0x16, 0x90, 0x90, 0x38);
            ieyArray[0x13] = new LkwV9mdo5h8RAyciEY7(0x30, 0x30, 0x18, 0x18, 0xae, 0xae, 0x44);
            ieyArray[20] = new LkwV9mdo5h8RAyciEY7(0x34, 0x34, 0x1a, 0x1a, 0xcc, 0x66, 0x2a);
            ieyArray[0x15] = new LkwV9mdo5h8RAyciEY7(0x40, 0x40, 0x10, 0x10, 280, 140, 0x38);
            ieyArray[0x16] = new LkwV9mdo5h8RAyciEY7(0x48, 0x48, 0x12, 0x12, 0x170, 0x5c, 0x24);
            ieyArray[0x17] = new LkwV9mdo5h8RAyciEY7(80, 80, 20, 20, 0x1c8, 0x72, 0x30);
            ieyArray[0x18] = new LkwV9mdo5h8RAyciEY7(0x58, 0x58, 0x16, 0x16, 0x240, 0x90, 0x38);
            ieyArray[0x19] = new LkwV9mdo5h8RAyciEY7(0x60, 0x60, 0x18, 0x18, 0x2b8, 0xae, 0x44);
            ieyArray[0x1a] = new LkwV9mdo5h8RAyciEY7(0x68, 0x68, 0x1a, 0x1a, 0x330, 0x88, 0x38);
            ieyArray[0x1b] = new LkwV9mdo5h8RAyciEY7(120, 120, 20, 20, 0x41a, 0xaf, 0x44);
            ieyArray[0x1c] = new LkwV9mdo5h8RAyciEY7(0x84, 0x84, 0x16, 0x16, 0x518, 0xa3, 0x3e);
            ieyArray[0x1d] = new LkwV9mdo5h8RAyciEY7(0x90, 0x90, 0x18, 0x18, 0x616, 0x9c, 0x3e);
            djCbL0RFeW = ieyArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeDatamatrix()
        {
            this.CodePage = 0x4e4;
            this.PixelSize = 3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int apEbS4Tj84(byte[]  , int  , int  , byte[]  , int  , int  )
        {
            if (  == 0)
            {
                return 0;
            }
            int num = 0;
            int num2 = 0;
            int num3 = 0;
            int num4 = 0x12;
            bool flag = true;
            goto TR_0028;
        TR_000D:
            num++;
        TR_0028:
            while (true)
            {
                if (num >=  )
                {
                    break;
                }
                int num5 =  [num +  ] & 0xff;
                if ((((num5 & 0xe0) == 0x40) || ((num5 & 0xe0) == 0x20)) && (num5 != 0x5f))
                {
                    if (flag)
                    {
                        if ((num2 + 1) >  )
                        {
                            break;
                        }
                         [  + num2++] = 240;
                        flag = false;
                    }
                    num3 |= (num5 & 0x3f) << (num4 & 0x1f);
                    if (num4 != 0)
                    {
                        num4 -= 6;
                        goto TR_000D;
                    }
                    else if ((num2 + 3) <=  )
                    {
                         [  + num2++] = (byte) (num3 >> 0x10);
                         [  + num2++] = (byte) (num3 >> 8);
                         [  + num2++] = (byte) num3;
                        num3 = 0;
                        num4 = 0x12;
                        goto TR_000D;
                    }
                    break;
                }
                else
                {
                    if (!flag)
                    {
                        num3 |= 0x1f << (num4 & 0x1f);
                        if ((num2 + (3 - (num4 / 8))) >  )
                        {
                            break;
                        }
                         [  + num2++] = (byte) (num3 >> 0x10);
                        if (num4 <= 12)
                        {
                             [  + num2++] = (byte) (num3 >> 8);
                        }
                        if (num4 <= 6)
                        {
                             [  + num2++] = (byte) num3;
                        }
                        flag = true;
                        num4 = 0x12;
                        num3 = 0;
                    }
                    if (num5 > 0x7f)
                    {
                        if (num2 >=  )
                        {
                            break;
                        }
                         [  + num2++] = 0xeb;
                        num5 -= 0x80;
                    }
                    if (num2 >=  )
                    {
                        break;
                    }
                     [  + num2++] = (byte) (num5 + 1);
                }
                goto TR_000D;
            }
            if (num !=  )
            {
                return -1;
            }
            if (!flag)
            {
                num3 |= 0x1f << (num4 & 0x1f);
                if ((num2 + (3 - (num4 / 8))) >  )
                {
                    return -1;
                }
                 [  + num2++] = (byte) (num3 >> 0x10);
                if (num4 <= 12)
                {
                     [  + num2++] = (byte) (num3 >> 8);
                }
                if (num4 <= 6)
                {
                     [  + num2++] = (byte) num3;
                }
            }
            return num2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(BarcodeBase source)
        {
            base.Assign(source);
            BarcodeDatamatrix datamatrix = source as BarcodeDatamatrix;
            this.SymbolSize = datamatrix.SymbolSize;
            this.Encoding = datamatrix.Encoding;
            this.CodePage = datamatrix.CodePage;
            this.PixelSize = datamatrix.PixelSize;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dwrbv5PpL4(string  )
        {
              = this.OOEbOwRFfg( );
            byte[] bytes = System.Text.Encoding.GetEncoding(this.CodePage).GetBytes( );
            this.V94bNqhuwT(bytes, 0, bytes.Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void H5Jj0Jg4DOF(Graphics g, float kx, float ky)
        {
            if (this.NZibskEbun != null)
            {
                int num = (this.I9BbRxbIEx + 7) / 8;
                int num2 = 0;
                while (num2 < this.d85btLGUbS)
                {
                    int num3 = num2 * num;
                    int num4 = 0;
                    while (true)
                    {
                        if (num4 >= this.I9BbRxbIEx)
                        {
                            num2++;
                            break;
                        }
                        int num5 = (this.NZibskEbun[num3 + (num4 / 8)] & 0xff) << ((num4 % 8) & 0x1f);
                        Brush brush = ((num5 & 0x80) == 0) ? Brushes.White : Brushes.Black;
                        g.FillRectangle(brush, (float) ((num4 * this.PixelSize) * kx), (float) ((num2 * this.PixelSize) * ky), (float) (this.PixelSize * kx), (float) (this.PixelSize * ky));
                        num4++;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string j93jwt3msZ8(string data)
        {
            if (data.StartsWith("&1;"))
            {
                data = data.Remove(0, 3);
            }
            data = data.Replace("&1;", " ");
            return data;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool kk9bnEr3n7(int  ) => 
            (  >= 0x30) && (  <= 0x39);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe void l9qbkPJBxD(int  , int  , int  )
        {
            byte* numPtr1 = &(this.NZibskEbun[(  *  ) + (  / 8)]);
            numPtr1[0] = (byte) (numPtr1[0] | ((byte) (0x80 >> ((  & 7) & 0x1f))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override SizeF N5Pjwc06Otd()
        {
            int num = base.VLk843uuAu ? 0x12 : 0;
            return new SizeF((float) (this.I9BbRxbIEx * this.PixelSize), (float) ((this.d85btLGUbS * this.PixelSize) + num));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string OOEbOwRFfg(string  )
        {
            if ( .StartsWith("&1;"))
            {
                  = '\x00e8'.ToString() +  .Remove(0, 3);
            }
              =  .Replace("&1;", '\x001d'.ToString());
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Repb5O32MF(byte[]  , int  , int  )
        {
            if (  > 0)
            {
                 [ ++] = 0x81;
                while (--  > 0)
                {
                    int num = (0x81 + (((  + 1) * 0x95) % 0xfd)) + 1;
                    if (num > 0xfe)
                    {
                        num -= 0xfe;
                    }
                     [ ++] = (byte) num;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void rOZjwa6v2Am(string text, bool showText, int angle, float zoom)
        {
            base.rOZjwa6v2Am(text, showText, angle, zoom);
            if (this.SymbolSize == DatamatrixSymbolSize.Auto)
            {
                this.I9BbRxbIEx = 0;
                this.d85btLGUbS = 0;
            }
            else
            {
                LkwV9mdo5h8RAyciEY7 iey = djCbL0RFeW[((int) this.SymbolSize) - 1];
                this.I9BbRxbIEx = iey.wSabG1Pq0c;
                this.d85btLGUbS = iey.hEeb9HpsdN;
            }
            this.dwrbv5PpL4(base.q1Z8Sui38C);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int RumbMtY3Ef(byte[]  , int  , int  , byte[]  , int  , int  )
        {
            int num;
            if (  == 0)
            {
                return 0;
            }
            if ((  < 250) && ((  + 2) >  ))
            {
                return -1;
            }
            if ((  >= 250) && ((  + 3) >  ))
            {
                return -1;
            }
             [ ] = 0xe7;
            if (  < 250)
            {
                 [  + 1] = (byte)  ;
                num = 2;
            }
            else
            {
                 [  + 1] = (byte) ((  / 250) + 0xf9);
                 [  + 2] = (byte) (  % 250);
                num = 3;
            }
            Array.Copy( ,  ,  , num +  ,  );
            num +=   +  ;
            for (int i =   + 1; i < num; i++)
            {
                int num5 =  [i] & 0xff;
                int num3 = ((0x95 * (i + 1)) % 0xff) + 1;
                int num4 = num5 + num3;
                if (num4 > 0xff)
                {
                    num4 -= 0x100;
                }
                 [i] = (byte) num4;
            }
            return (num -  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Serialize(FRWriter writer, string prefix, BarcodeBase diff)
        {
            base.Serialize(writer, prefix, diff);
            BarcodeDatamatrix datamatrix = diff as BarcodeDatamatrix;
            if ((datamatrix == null) || (this.SymbolSize != datamatrix.SymbolSize))
            {
                writer.WriteValue(prefix + "SymbolSize", this.SymbolSize);
            }
            if ((datamatrix == null) || (this.Encoding != datamatrix.Encoding))
            {
                writer.WriteValue(prefix + "Encoding", this.Encoding);
            }
            if ((datamatrix == null) || (this.CodePage != datamatrix.CodePage))
            {
                writer.WriteInt(prefix + "CodePage", this.CodePage);
            }
            if ((datamatrix == null) || (this.PixelSize != datamatrix.PixelSize))
            {
                writer.WriteInt(prefix + "PixelSize", this.PixelSize);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int sSCb4agp23(byte[]  , int  , int  , byte[]  , int  , int  , bool  )
        {
            int[] numArray = new int[6];
            if (  < 0)
            {
                return -1;
            }
            int num = -1;
            if (this.IO1bjkjHHt != DatamatrixEncoding.Auto)
            {
                switch (this.IO1bjkjHHt)
                {
                    case DatamatrixEncoding.Ascii:
                        return wNPbXtOowc( ,  ,  ,  ,  ,  );

                    case DatamatrixEncoding.C40:
                        return tpKb7GrAms( ,  ,  ,  ,  ,  , true);

                    case DatamatrixEncoding.Text:
                        return tpKb7GrAms( ,  ,  ,  ,  ,  , false);

                    case DatamatrixEncoding.Base256:
                        return RumbMtY3Ef( ,  ,  ,  ,  ,  );

                    case DatamatrixEncoding.X12:
                        return wcEbiVpv1k( ,  ,  ,  ,  ,  );

                    case DatamatrixEncoding.Edifact:
                        return apEbS4Tj84( ,  ,  ,  ,  ,  );
                }
                return -1;
            }
            numArray[0] = wNPbXtOowc( ,  ,  ,  ,  ,  );
            if (  && (numArray[0] >= 0))
            {
                return numArray[0];
            }
            numArray[1] = tpKb7GrAms( ,  ,  ,  ,  ,  , false);
            if (  && (numArray[1] >= 0))
            {
                return numArray[1];
            }
            numArray[2] = tpKb7GrAms( ,  ,  ,  ,  ,  , true);
            if (  && (numArray[2] >= 0))
            {
                return numArray[2];
            }
            numArray[3] = RumbMtY3Ef( ,  ,  ,  ,  ,  );
            if (  && (numArray[3] >= 0))
            {
                return numArray[3];
            }
            numArray[4] = wcEbiVpv1k( ,  ,  ,  ,  ,  );
            if (  && (numArray[4] >= 0))
            {
                return numArray[4];
            }
            numArray[5] = apEbS4Tj84( ,  ,  ,  ,  ,  );
            if (  && (numArray[5] >= 0))
            {
                return numArray[5];
            }
            if ((numArray[0] < 0) && ((numArray[1] < 0) && ((numArray[2] < 0) && ((numArray[3] < 0) && ((numArray[4] < 0) && (numArray[5] < 0))))))
            {
                return -1;
            }
            int num2 = 0;
            num = 0x1869f;
            for (int i = 0; i < 6; i++)
            {
                if ((numArray[i] >= 0) && (numArray[i] < num))
                {
                    num = numArray[i];
                    num2 = i;
                }
            }
            if (num2 == 0)
            {
                num = wNPbXtOowc( ,  ,  ,  ,  ,  );
            }
            else if (num2 == 1)
            {
                num = tpKb7GrAms( ,  ,  ,  ,  ,  , false);
            }
            else if (num2 == 2)
            {
                num = tpKb7GrAms( ,  ,  ,  ,  ,  , true);
            }
            else if (num2 == 3)
            {
                num = RumbMtY3Ef( ,  ,  ,  ,  ,  );
            }
            else if (num2 == 4)
            {
                num = wcEbiVpv1k( ,  ,  ,  ,  ,  );
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int tpKb7GrAms(byte[]  , int  , int  , byte[]  , int  , int  , bool  )
        {
            int num6;
            string str;
            string str3;
            if (  == 0)
            {
                return 0;
            }
            int num = 0;
            int num2 = 0;
             [  + num2++] = !  ? ((byte) 0xef) : ((byte) 230);
            string str2 = "!\"#$%&'()*+,-./:;<=>?@[\\]^_";
            if ( )
            {
                str = " 0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ";
                str3 = "`abcdefghijklmnopqrstuvwxyz{|}~\x007f";
            }
            else
            {
                str = " 0123456789abcdefghijklmnopqrstuvwxyz";
                str3 = "`ABCDEFGHIJKLMNOPQRSTUVWXYZ{|}~\x007f";
            }
            int[] numArray = new int[(  * 4) + 10];
            int num3 = 0;
            int num4 = 0;
            int num5 = 0;
            while (num <  )
            {
                if ((num3 % 3) == 0)
                {
                    num4 = num;
                    num5 = num3;
                }
                int num8 =  [  + num++] & 0xff;
                if (num8 > 0x7f)
                {
                    num8 -= 0x80;
                    numArray[num3++] = 1;
                    numArray[num3++] = 30;
                }
                int index = str.IndexOf((char) num8);
                if (index >= 0)
                {
                    numArray[num3++] = index + 3;
                }
                else if (num8 < 0x20)
                {
                    numArray[num3++] = 0;
                    numArray[num3++] = num8;
                }
                else
                {
                    index = str2.IndexOf((char) num8);
                    if (index >= 0)
                    {
                        numArray[num3++] = 1;
                        numArray[num3++] = index;
                    }
                    else
                    {
                        index = str3.IndexOf((char) num8);
                        if (index >= 0)
                        {
                            numArray[num3++] = 2;
                            numArray[num3++] = index;
                        }
                    }
                }
            }
            if ((num3 % 3) != 0)
            {
                num = num4;
                num3 = num5;
            }
            if (((num3 / 3) * 2) > (  - 2))
            {
                return -1;
            }
            for (num6 = 0; num6 < num3; num6 += 3)
            {
                int num7 = (((0x640 * numArray[num6]) + (40 * numArray[num6 + 1])) + numArray[num6 + 2]) + 1;
                 [  + num2++] = (byte) (num7 / 0x100);
                 [  + num2++] = (byte) num7;
            }
             [num2++] = 0xfe;
            num6 = wNPbXtOowc( , num,   - num,  , num2,   - num2);
            return ((num6 >= 0) ? (num2 + num6) : num6);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UJrb8aRrph(byte[]  , int  , LkwV9mdo5h8RAyciEY7  )
        {
            int num2;
            int num9 = ( .wSabG1Pq0c + 7) / 8;
            for (int i = 0; i < this.NZibskEbun.Length; i++)
            {
                this.NZibskEbun[i] = 0;
            }
            int num = 0;
            while (num <  .hEeb9HpsdN)
            {
                num2 = 0;
                while (true)
                {
                    if (num2 >=  .wSabG1Pq0c)
                    {
                        num +=  .fFPb3tMSvf;
                        break;
                    }
                    this.l9qbkPJBxD(num2, num, num9);
                    num2 += 2;
                }
            }
            num =  .fFPb3tMSvf - 1;
            while (num <  .hEeb9HpsdN)
            {
                num2 = 0;
                while (true)
                {
                    if (num2 >=  .wSabG1Pq0c)
                    {
                        num +=  .fFPb3tMSvf;
                        break;
                    }
                    this.l9qbkPJBxD(num2, num, num9);
                    num2++;
                }
            }
            num = 0;
            while (num <  .wSabG1Pq0c)
            {
                num2 = 0;
                while (true)
                {
                    if (num2 >=  .hEeb9HpsdN)
                    {
                        num +=  .yWcbWikwyK;
                        break;
                    }
                    this.l9qbkPJBxD(num, num2, num9);
                    num2++;
                }
            }
            num =  .yWcbWikwyK - 1;
            while (num <  .wSabG1Pq0c)
            {
                num2 = 1;
                while (true)
                {
                    if (num2 >=  .hEeb9HpsdN)
                    {
                        num +=  .yWcbWikwyK;
                        break;
                    }
                    this.l9qbkPJBxD(num, num2, num9);
                    num2 += 2;
                }
            }
            int num3 = 0;
            int num7 = 0;
            while (num7 <  .hEeb9HpsdN)
            {
                int num5 = 1;
                while (true)
                {
                    if (num5 >= ( .fFPb3tMSvf - 1))
                    {
                        num7 +=  .fFPb3tMSvf;
                        break;
                    }
                    int num6 = 0;
                    while (true)
                    {
                        if (num6 >=  .wSabG1Pq0c)
                        {
                            num5++;
                            break;
                        }
                        int num4 = 1;
                        while (true)
                        {
                            if (num4 >= ( .yWcbWikwyK - 1))
                            {
                                num6 +=  .yWcbWikwyK;
                                break;
                            }
                            int num8 = this.aXpbTCXBpB[num3++];
                            if ((num8 == 1) || ((num8 > 1) && ((( [(num8 / 8) - 1] & 0xff) & (0x80 >> ((num8 % 8) & 0x1f))) != 0)))
                            {
                                this.l9qbkPJBxD(num4 + num6, num5 + num7, num9);
                            }
                            num4++;
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void V94bNqhuwT(byte[]  , int  , int  )
        {
            int num2;
            LkwV9mdo5h8RAyciEY7 iey;
            byte[] buffer = new byte[0x9c4];
            int num = -1;
            int num4 = 0;
            if (( .Length > 0) && ( [0] == 0xe8))
            {
                buffer[0] = 0xe8;
                 ++;
                 --;
                num4 = 1;
            }
            if ((this.d85btLGUbS == 0) || (this.I9BbRxbIEx == 0))
            {
                num = this.sSCb4agp23( ,  ,  , buffer, num4, djCbL0RFeW[djCbL0RFeW.Length - 1].ncqbetGfEf, false);
                if (num < 0)
                {
                    throw new Exception("The text is too big.");
                }
                num += num4;
                num2 = 0;
                while (true)
                {
                    if ((num2 >= djCbL0RFeW.Length) || (djCbL0RFeW[num2].ncqbetGfEf >= num))
                    {
                        iey = djCbL0RFeW[num2];
                        this.d85btLGUbS = iey.hEeb9HpsdN;
                        this.I9BbRxbIEx = iey.wSabG1Pq0c;
                        break;
                    }
                    num2++;
                }
            }
            else
            {
                num2 = 0;
                while (true)
                {
                    if ((num2 >= djCbL0RFeW.Length) || ((this.d85btLGUbS == djCbL0RFeW[num2].hEeb9HpsdN) && (this.I9BbRxbIEx == djCbL0RFeW[num2].wSabG1Pq0c)))
                    {
                        if (num2 == djCbL0RFeW.Length)
                        {
                            throw new Exception("Invalid symbol size.");
                        }
                        iey = djCbL0RFeW[num2];
                        num = this.sSCb4agp23( ,  ,  , buffer, num4, iey.ncqbetGfEf, true);
                        if (num < 0)
                        {
                            throw new Exception("The text is too big.");
                        }
                        num += num4;
                        break;
                    }
                    num2++;
                }
            }
            this.NZibskEbun = new byte[((iey.wSabG1Pq0c + 7) / 8) * iey.hEeb9HpsdN];
            Repb5O32MF(buffer, num, iey.ncqbetGfEf - num);
            this.aXpbTCXBpB = QrTpnFdwK2rUJDh9J5h.cf6bhElURh(iey.hEeb9HpsdN - ((iey.hEeb9HpsdN / iey.fFPb3tMSvf) * 2), iey.wSabG1Pq0c - ((iey.wSabG1Pq0c / iey.yWcbWikwyK) * 2));
            TU2HjXdLSCJgIrjOSBZ.iwCb64ZO0C(buffer, iey.ncqbetGfEf, iey.xJqbbLMwml, iey.zRCbwx42AU);
            this.UJrb8aRrph(buffer, iey.ncqbetGfEf + (((iey.ncqbetGfEf + 2) / iey.xJqbbLMwml) * iey.zRCbwx42AU), iey);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int vORb1JMrdw(byte[]  , int  , int  )
        {
            int num = 0;
            for (int i = 0; i <  ; i++)
            {
                int num3 =  [ ++] & 0xff;
                if ((num3 < 0x30) || (num3 > 0x39))
                {
                    return -1;
                }
                num = ((num * 10) + num3) - 0x30;
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int wcEbiVpv1k(byte[]  , int  , int  , byte[]  , int  , int  )
        {
            byte num7;
            if (  == 0)
            {
                return 0;
            }
            int index = 0;
            int num2 = 0;
            byte[] buffer = new byte[ ];
            int num3 = 0;
            while (true)
            {
                int num4;
                if (index >=  )
                {
                    if (num3 >= 6)
                    {
                        num3 -= (num3 / 3) * 3;
                    }
                    num4 = 0;
                    while (true)
                    {
                        if (num4 >= num3)
                        {
                            index = 0;
                            num7 = 0;
                            break;
                        }
                        buffer[(index - num4) - 1] = 100;
                        num4++;
                    }
                    break;
                }
                int num8 = "\r*> 0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ".IndexOf((char)  [index +  ]);
                if (num8 >= 0)
                {
                    buffer[index] = (byte) num8;
                    num3++;
                }
                else
                {
                    buffer[index] = 100;
                    if (num3 >= 6)
                    {
                        num3 -= (num3 / 3) * 3;
                    }
                    num4 = 0;
                    while (true)
                    {
                        if (num4 >= num3)
                        {
                            num3 = 0;
                            break;
                        }
                        buffer[(index - num4) - 1] = 100;
                        num4++;
                    }
                }
                index++;
            }
            while (true)
            {
                if (index >=  )
                {
                    break;
                }
                num7 = buffer[index];
                if (num2 >=  )
                {
                    break;
                }
                if (num7 < 40)
                {
                    if ((index == 0) || ((index > 0) && (buffer[index - 1] > 40)))
                    {
                         [  + num2++] = 0xee;
                    }
                    if ((num2 + 2) >  )
                    {
                        break;
                    }
                    int num5 = (((0x640 * buffer[index]) + (40 * buffer[index + 1])) + buffer[index + 2]) + 1;
                     [  + num2++] = (byte) (num5 / 0x100);
                     [  + num2++] = (byte) num5;
                    index += 2;
                }
                else
                {
                    if ((index > 0) && (buffer[index - 1] < 40))
                    {
                         [  + num2++] = 0xfe;
                    }
                    int num6 =  [index +  ] & 0xff;
                    if (num6 > 0x7f)
                    {
                         [  + num2++] = 0xeb;
                        num6 -= 0x80;
                    }
                    if (num2 >=  )
                    {
                        break;
                    }
                     [  + num2++] = (byte) (num6 + 1);
                }
                index++;
            }
            num7 = 100;
            if (  > 0)
            {
                num7 = buffer[  - 1];
            }
            if ((index !=  ) || ((num7 < 40) && (num2 >=  )))
            {
                return -1;
            }
            if (num7 < 40)
            {
                 [  + num2++] = 0xfe;
            }
            return num2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int wNPbXtOowc(byte[]  , int  , int  , byte[]  , int  , int  )
        {
            int index =  ;
            int num2 =  ;
              +=  ;
              +=  ;
            while (index <  )
            {
                if (num2 >=  )
                {
                    return -1;
                }
                int num3 =  [index++] & 0xff;
                if (kk9bnEr3n7(num3) && ((index <  ) && kk9bnEr3n7( [index] & 0xff)))
                {
                     [num2++] = (byte) (((((num3 - 0x30) * 10) + ( [index++] & 0xff)) - 0x30) + 130);
                    continue;
                }
                if (num3 <= 0x7f)
                {
                     [num2++] = (byte) (num3 + 1);
                    continue;
                }
                if ((num2 + 1) >=  )
                {
                    return -1;
                }
                 [num2++] = 0xeb;
                 [num2++] = (byte) ((num3 - 0x80) + 1);
            }
            return (num2 -  );
        }

        [DefaultValue(0)]
        public DatamatrixSymbolSize SymbolSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vVZbC9yc1B;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vVZbC9yc1B = value;
        }

        [DefaultValue(0)]
        public DatamatrixEncoding Encoding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.IO1bjkjHHt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.IO1bjkjHHt = value;
        }

        [DefaultValue(0x4e4)]
        public int CodePage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.YLDbELwUQO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.YLDbELwUQO = value;
        }

        [DefaultValue(3)]
        public int PixelSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.YKpbUkytgZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.YKpbUkytgZ = value;
        }

        private class LkwV9mdo5h8RAyciEY7
        {
            internal int hEeb9HpsdN;
            internal int wSabG1Pq0c;
            internal int fFPb3tMSvf;
            internal int yWcbWikwyK;
            internal int ncqbetGfEf;
            internal int xJqbbLMwml;
            internal int zRCbwx42AU;

            [MethodImpl(MethodImplOptions.NoInlining)]
            internal LkwV9mdo5h8RAyciEY7(int  , int  , int  , int  , int  , int  , int  )
            {
                this.hEeb9HpsdN =  ;
                this.wSabG1Pq0c =  ;
                this.fFPb3tMSvf =  ;
                this.yWcbWikwyK =  ;
                this.ncqbetGfEf =  ;
                this.xJqbbLMwml =  ;
                this.zRCbwx42AU =  ;
            }
        }

        private class QrTpnFdwK2rUJDh9J5h
        {
            private int NMBbPcm4Z8;
            private int RNRbHlSNOR;
            private short[] EwFbx48vwD;
            private static Hashtable hwibf9jEiP = Hashtable.Synchronized(new Hashtable());

            [MethodImpl(MethodImplOptions.NoInlining)]
            private QrTpnFdwK2rUJDh9J5h()
            {
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            internal static short[] cf6bhElURh(int  , int  )
            {
                int num = (  * 0x3e8) +  ;
                short[] numArray = (short[]) hwibf9jEiP[num];
                if (numArray != null)
                {
                    return numArray;
                }
                BarcodeDatamatrix.QrTpnFdwK2rUJDh9J5h dhjh = new BarcodeDatamatrix.QrTpnFdwK2rUJDh9J5h {
                    NMBbPcm4Z8 =  ,
                    RNRbHlSNOR =  ,
                    EwFbx48vwD = new short[  *  ]
                };
                dhjh.mSBb01ghg6();
                hwibf9jEiP[num] = dhjh.EwFbx48vwD;
                return dhjh.EwFbx48vwD;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void IRMbaWZwAI(int  )
            {
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 3, 0,  , 0);
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 2, 0,  , 1);
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 1, 0,  , 2);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 2,  , 3);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 1,  , 4);
                this.yLcbF0aVgV(1, this.RNRbHlSNOR - 1,  , 5);
                this.yLcbF0aVgV(2, this.RNRbHlSNOR - 1,  , 6);
                this.yLcbF0aVgV(3, this.RNRbHlSNOR - 1,  , 7);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void J9XbmZvB7V(int  )
            {
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 1, 0,  , 0);
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 1, this.RNRbHlSNOR - 1,  , 1);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 3,  , 2);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 2,  , 3);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 1,  , 4);
                this.yLcbF0aVgV(1, this.RNRbHlSNOR - 3,  , 5);
                this.yLcbF0aVgV(1, this.RNRbHlSNOR - 2,  , 6);
                this.yLcbF0aVgV(1, this.RNRbHlSNOR - 1,  , 7);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void mSBb01ghg6()
            {
                for (int i = 0; i < this.EwFbx48vwD.Length; i++)
                {
                    this.EwFbx48vwD[i] = 0;
                }
                int num3 = 1;
                int num = 4;
                int num2 = 0;
                while (true)
                {
                    if ((num == this.NMBbPcm4Z8) && (num2 == 0))
                    {
                        this.sTJbqZ64Rc(num3++);
                    }
                    if ((num == (this.NMBbPcm4Z8 - 2)) && ((num2 == 0) && ((this.RNRbHlSNOR % 4) != 0)))
                    {
                        this.VgGbKsNAM4(num3++);
                    }
                    if ((num == (this.NMBbPcm4Z8 - 2)) && ((num2 == 0) && ((this.RNRbHlSNOR % 8) == 4)))
                    {
                        this.IRMbaWZwAI(num3++);
                    }
                    if ((num == (this.NMBbPcm4Z8 + 4)) && ((num2 == 2) && ((this.RNRbHlSNOR % 8) == 0)))
                    {
                        this.J9XbmZvB7V(num3++);
                    }
                    while (true)
                    {
                        if ((num < this.NMBbPcm4Z8) && ((num2 >= 0) && (this.EwFbx48vwD[(num * this.RNRbHlSNOR) + num2] == 0)))
                        {
                            this.z7gbDUTwOj(num, num2, num3++);
                        }
                        num -= 2;
                        num2 += 2;
                        if ((num < 0) || (num2 >= this.RNRbHlSNOR))
                        {
                            num++;
                            num2 += 3;
                            while (true)
                            {
                                if ((num >= 0) && ((num2 < this.RNRbHlSNOR) && (this.EwFbx48vwD[(num * this.RNRbHlSNOR) + num2] == 0)))
                                {
                                    this.z7gbDUTwOj(num, num2, num3++);
                                }
                                num += 2;
                                num2 -= 2;
                                if ((num >= this.NMBbPcm4Z8) || (num2 < 0))
                                {
                                    num += 3;
                                    num2++;
                                    if ((num < this.NMBbPcm4Z8) || (num2 < this.RNRbHlSNOR))
                                    {
                                        break;
                                    }
                                    if (this.EwFbx48vwD[(this.NMBbPcm4Z8 * this.RNRbHlSNOR) - 1] == 0)
                                    {
                                        this.EwFbx48vwD[(this.NMBbPcm4Z8 * this.RNRbHlSNOR) - 1] = this.EwFbx48vwD[((this.NMBbPcm4Z8 * this.RNRbHlSNOR) - this.RNRbHlSNOR) - 2] = 1;
                                    }
                                    return;
                                }
                            }
                            break;
                        }
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void sTJbqZ64Rc(int  )
            {
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 1, 0,  , 0);
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 1, 1,  , 1);
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 1, 2,  , 2);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 2,  , 3);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 1,  , 4);
                this.yLcbF0aVgV(1, this.RNRbHlSNOR - 1,  , 5);
                this.yLcbF0aVgV(2, this.RNRbHlSNOR - 1,  , 6);
                this.yLcbF0aVgV(3, this.RNRbHlSNOR - 1,  , 7);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void VgGbKsNAM4(int  )
            {
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 3, 0,  , 0);
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 2, 0,  , 1);
                this.yLcbF0aVgV(this.NMBbPcm4Z8 - 1, 0,  , 2);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 4,  , 3);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 3,  , 4);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 2,  , 5);
                this.yLcbF0aVgV(0, this.RNRbHlSNOR - 1,  , 6);
                this.yLcbF0aVgV(1, this.RNRbHlSNOR - 1,  , 7);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void yLcbF0aVgV(int  , int  , int  , int  )
            {
                if (  < 0)
                {
                      += this.NMBbPcm4Z8;
                      += 4 - ((this.NMBbPcm4Z8 + 4) % 8);
                }
                if (  < 0)
                {
                      += this.RNRbHlSNOR;
                      += 4 - ((this.RNRbHlSNOR + 4) % 8);
                }
                this.EwFbx48vwD[(  * this.RNRbHlSNOR) +  ] = (short) ((8 *  ) +  );
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void z7gbDUTwOj(int  , int  , int  )
            {
                this.yLcbF0aVgV(  - 2,   - 2,  , 0);
                this.yLcbF0aVgV(  - 2,   - 1,  , 1);
                this.yLcbF0aVgV(  - 1,   - 2,  , 2);
                this.yLcbF0aVgV(  - 1,   - 1,  , 3);
                this.yLcbF0aVgV(  - 1,  ,  , 4);
                this.yLcbF0aVgV( ,   - 2,  , 5);
                this.yLcbF0aVgV( ,   - 1,  , 6);
                this.yLcbF0aVgV( ,  ,  , 7);
            }
        }

        private class TU2HjXdLSCJgIrjOSBZ
        {
            private static readonly int[] aP1bBc7BSZ = new int[] { 
                0, 0xff, 1, 240, 2, 0xe1, 0xf1, 0x35, 3, 0x26, 0xe2, 0x85, 0xf2, 0x2b, 0x36, 210,
                4, 0xc3, 0x27, 0x72, 0xe3, 0x6a, 0x86, 0x1c, 0xf3, 140, 0x2c, 0x17, 0x37, 0x76, 0xd3, 0xea,
                5, 0xdb, 0xc4, 0x60, 40, 0xde, 0x73, 0x67, 0xe4, 0x4e, 0x6b, 0x7d, 0x87, 8, 0x1d, 0xa2,
                0xf4, 0xba, 0x8d, 180, 0x2d, 0x63, 0x18, 0x31, 0x38, 13, 0x77, 0x99, 0xd4, 0xc7, 0xeb, 0x5b,
                6, 0x4c, 220, 0xd9, 0xc5, 11, 0x61, 0xb8, 0x29, 0x24, 0xdf, 0xfd, 0x74, 0x8a, 0x68, 0xc1,
                0xe5, 0x56, 0x4f, 0xab, 0x6c, 0xa5, 0x7e, 0x91, 0x88, 0x22, 9, 0x4a, 30, 0x20, 0xa3, 0x54,
                0xf5, 0xad, 0xbb, 0xcc, 0x8e, 0x51, 0xb5, 190, 0x2e, 0x58, 100, 0x9f, 0x19, 0xe7, 50, 0xcf,
                0x39, 0x93, 14, 0x43, 120, 0x80, 0x9a, 0xf8, 0xd5, 0xa7, 200, 0x3f, 0xec, 110, 0x5c, 0xb0,
                7, 0xa1, 0x4d, 0x7c, 0xdd, 0x66, 0xda, 0x5f, 0xc6, 90, 12, 0x98, 0x62, 0x30, 0xb9, 0xb3,
                0x2a, 0xd1, 0x25, 0x84, 0xe0, 0x34, 0xfe, 0xef, 0x75, 0xe9, 0x8b, 0x16, 0x69, 0x1b, 0xc2, 0x71,
                230, 0xce, 0x57, 0x9e, 80, 0xbd, 0xac, 0xcb, 0x6d, 0xaf, 0xa6, 0x3e, 0x7f, 0xf7, 0x92, 0x42,
                0x89, 0xc0, 0x23, 0xfc, 10, 0xb7, 0x4b, 0xd8, 0x1f, 0x53, 0x21, 0x49, 0xa4, 0x90, 0x55, 170,
                0xf6, 0x41, 0xae, 0x3d, 0xbc, 0xca, 0xcd, 0x9d, 0x8f, 0xa9, 0x52, 0x48, 0xb6, 0xd7, 0xbf, 0xfb,
                0x2f, 0xb2, 0x59, 0x97, 0x65, 0x5e, 160, 0x7b, 0x1a, 0x70, 0xe8, 0x15, 0x33, 0xee, 0xd0, 0x83,
                0x3a, 0x45, 0x94, 0x12, 15, 0x10, 0x44, 0x11, 0x79, 0x95, 0x81, 0x13, 0x9b, 0x3b, 0xf9, 70,
                0xd6, 250, 0xa8, 0x47, 0xc9, 0x9c, 0x40, 60, 0xed, 130, 0x6f, 20, 0x5d, 0x7a, 0xb1, 150
            };
            private static readonly int[] BWtbyfA7XE = new int[] { 
                1, 2, 4, 8, 0x10, 0x20, 0x40, 0x80, 0x2d, 90, 180, 0x45, 0x8a, 0x39, 0x72, 0xe4,
                0xe5, 0xe7, 0xe3, 0xeb, 0xfb, 0xdb, 0x9b, 0x1b, 0x36, 0x6c, 0xd8, 0x9d, 0x17, 0x2e, 0x5c, 0xb8,
                0x5d, 0xba, 0x59, 0xb2, 0x49, 0x92, 9, 0x12, 0x24, 0x48, 0x90, 13, 0x1a, 0x34, 0x68, 0xd0,
                0x8d, 0x37, 110, 220, 0x95, 7, 14, 0x1c, 0x38, 0x70, 0xe0, 0xed, 0xf7, 0xc3, 0xab, 0x7b,
                0xf6, 0xc1, 0xaf, 0x73, 230, 0xe1, 0xef, 0xf3, 0xcb, 0xbb, 0x5b, 0xb6, 0x41, 130, 0x29, 0x52,
                0xa4, 0x65, 0xca, 0xb9, 0x5f, 190, 0x51, 0xa2, 0x69, 210, 0x89, 0x3f, 0x7e, 0xfc, 0xd5, 0x87,
                0x23, 70, 140, 0x35, 0x6a, 0xd4, 0x85, 0x27, 0x4e, 0x9c, 0x15, 0x2a, 0x54, 0xa8, 0x7d, 250,
                0xd9, 0x9f, 0x13, 0x26, 0x4c, 0x98, 0x1d, 0x3a, 0x74, 0xe8, 0xfd, 0xd7, 0x83, 0x2b, 0x56, 0xac,
                0x75, 0xea, 0xf9, 0xdf, 0x93, 11, 0x16, 0x2c, 0x58, 0xb0, 0x4d, 0x9a, 0x19, 50, 100, 200,
                0xbd, 0x57, 0xae, 0x71, 0xe2, 0xe9, 0xff, 0xd3, 0x8b, 0x3b, 0x76, 0xec, 0xf5, 0xc7, 0xa3, 0x6b,
                0xd6, 0x81, 0x2f, 0x5e, 0xbc, 0x55, 170, 0x79, 0xf2, 0xc9, 0xbf, 0x53, 0xa6, 0x61, 0xc2, 0xa9,
                0x7f, 0xfe, 0xd1, 0x8f, 0x33, 0x66, 0xcc, 0xb5, 0x47, 0x8e, 0x31, 0x62, 0xc4, 0xa5, 0x67, 0xce,
                0xb1, 0x4f, 0x9e, 0x11, 0x22, 0x44, 0x88, 0x3d, 0x7a, 0xf4, 0xc5, 0xa7, 0x63, 0xc6, 0xa1, 0x6f,
                0xde, 0x91, 15, 30, 60, 120, 240, 0xcd, 0xb7, 0x43, 0x86, 0x21, 0x42, 0x84, 0x25, 0x4a,
                0x94, 5, 10, 20, 40, 80, 160, 0x6d, 0xda, 0x99, 0x1f, 0x3e, 0x7c, 0xf8, 0xdd, 0x97,
                3, 6, 12, 0x18, 0x30, 0x60, 0xc0, 0xad, 0x77, 0xee, 0xf1, 0xcf, 0xb3, 0x4b, 150, 1
            };
            private static readonly int[] EN2buWaQyI = new int[] { 0xe4, 0x30, 15, 0x6f, 0x3e };
            private static readonly int[] svrbr4toCE = new int[] { 0x17, 0x44, 0x90, 0x86, 240, 0x5c, 0xfe };
            private static readonly int[] g6IbceFg5X = new int[] { 0x1c, 0x18, 0xb9, 0xa6, 0xdf, 0xf8, 0x74, 0xff, 110, 0x3d };
            private static readonly int[] c6JbJDcpw4 = new int[] { 0xaf, 0x8a, 0xcd, 12, 0xc2, 0xa8, 0x27, 0xf5, 60, 0x61, 120 };
            private static readonly int[] KCObzQaTWs = new int[] { 0x29, 0x99, 0x9e, 0x5b, 0x3d, 0x2a, 0x8e, 0xd5, 0x61, 0xb2, 100, 0xf2 };
            private static readonly int[] KqjwZVfti3 = new int[] { 0x9c, 0x61, 0xc0, 0xfc, 0x5f, 9, 0x9d, 0x77, 0x8a, 0x2d, 0x12, 0xba, 0x53, 0xb9 };
            private static readonly int[] l3kw2ij7by = new int[] { 
                0x53, 0xc3, 100, 0x27, 0xbc, 0x4b, 0x42, 0x3d, 0xf1, 0xd5, 0x6d, 0x81, 0x5e, 0xfe, 0xe1, 0x30,
                90, 0xbc
            };
            private static readonly int[] v0qwI69ISq = new int[] { 
                15, 0xc3, 0xf4, 9, 0xe9, 0x47, 0xa8, 2, 0xbc, 160, 0x99, 0x91, 0xfd, 0x4f, 0x6c, 0x52,
                0x1b, 0xae, 0xba, 0xac
            };
            private static readonly int[] gwrwgaQV1l = new int[] { 
                0x34, 190, 0x58, 0xcd, 0x6d, 0x27, 0xb0, 0x15, 0x9b, 0xc5, 0xfb, 0xdf, 0x9b, 0x15, 5, 0xac,
                0xfe, 0x7c, 12, 0xb5, 0xb8, 0x60, 50, 0xc1
            };
            private static readonly int[] oMlwVc0sXg = new int[] { 
                0xd3, 0xe7, 0x2b, 0x61, 0x47, 0x60, 0x67, 0xae, 0x25, 0x97, 170, 0x35, 0x4b, 0x22, 0xf9, 0x79,
                0x11, 0x8a, 110, 0xd5, 0x8d, 0x88, 120, 0x97, 0xe9, 0xa8, 0x5d, 0xff
            };
            private static readonly int[] JfOwovw1xf = new int[] { 
                0xf5, 0x7f, 0xf2, 0xda, 130, 250, 0xa2, 0xb5, 0x66, 120, 0x54, 0xb3, 220, 0xfb, 80, 0xb6,
                0xe5, 0x12, 2, 4, 0x44, 0x21, 0x65, 0x89, 0x5f, 0x77, 0x73, 0x2c, 0xaf, 0xb8, 0x3b, 0x19,
                0xe1, 0x62, 0x51, 0x70
            };
            private static readonly int[] NP2wpD1t2r = new int[] { 
                0x4d, 0xc1, 0x89, 0x1f, 0x13, 0x26, 0x16, 0x99, 0xf7, 0x69, 0x7a, 2, 0xf5, 0x85, 0xf2, 8,
                0xaf, 0x5f, 100, 9, 0xa7, 0x69, 0xd6, 0x6f, 0x39, 0x79, 0x15, 1, 0xfd, 0x39, 0x36, 0x65,
                0xf8, 0xca, 0x45, 50, 150, 0xb1, 0xe2, 5, 9, 5
            };
            private static readonly int[] U0DwYASHQv = new int[] { 
                0xf5, 0x84, 0xac, 0xdf, 0x60, 0x20, 0x75, 0x16, 0xee, 0x85, 0xee, 0xe7, 0xcd, 0xbc, 0xed, 0x57,
                0xbf, 0x6a, 0x10, 0x93, 0x76, 0x17, 0x25, 90, 170, 0xcd, 0x83, 0x58, 120, 100, 0x42, 0x8a,
                0xba, 240, 0x52, 0x2c, 0xb0, 0x57, 0xbb, 0x93, 160, 0xaf, 0x45, 0xd5, 0x5c, 0xfd, 0xe1, 0x13
            };
            private static readonly int[] GyrwAMUSRi = new int[] { 
                0xaf, 9, 0xdf, 0xee, 12, 0x11, 220, 0xd0, 100, 0x1d, 0xaf, 170, 230, 0xc0, 0xd7, 0xeb,
                150, 0x9f, 0x24, 0xdf, 0x26, 200, 0x84, 0x36, 0xe4, 0x92, 0xda, 0xea, 0x75, 0xcb, 0x1d, 0xe8,
                0x90, 0xee, 0x16, 150, 0xc9, 0x75, 0x3e, 0xcf, 0xa4, 13, 0x89, 0xf5, 0x7f, 0x43, 0xf7, 0x1c,
                0x9b, 0x2b, 0xcb, 0x6b, 0xe9, 0x35, 0x8f, 0x2e
            };
            private static readonly int[] naqwliLh9C = new int[] { 
                0xf2, 0x5d, 0xa9, 50, 0x90, 210, 0x27, 0x76, 0xca, 0xbc, 0xc9, 0xbd, 0x8f, 0x6c, 0xc4, 0x25,
                0xb9, 0x70, 0x86, 230, 0xf5, 0x3f, 0xc5, 190, 250, 0x6a, 0xb9, 0xdd, 0xaf, 0x40, 0x72, 0x47,
                0xa1, 0x2c, 0x93, 6, 0x1b, 0xda, 0x33, 0x3f, 0x57, 10, 40, 130, 0xbc, 0x11, 0xa3, 0x1f,
                0xb0, 170, 4, 0x6b, 0xe8, 7, 0x5e, 0xa6, 0xe0, 0x7c, 0x56, 0x2f, 11, 0xcc
            };
            private static readonly int[] Wn7wkfNmqG = new int[] { 
                220, 0xe4, 0xad, 0x59, 0xfb, 0x95, 0x9f, 0x38, 0x59, 0x21, 0x93, 0xf4, 0x9a, 0x24, 0x49, 0x7f,
                0xd5, 0x88, 0xf8, 180, 0xea, 0xc5, 0x9e, 0xb1, 0x44, 0x7a, 0x5d, 0xd5, 15, 160, 0xe3, 0xec,
                0x42, 0x8b, 0x99, 0xb9, 0xca, 0xa7, 0xb3, 0x19, 220, 0xe8, 0x60, 210, 0xe7, 0x88, 0xdf, 0xef,
                0xb5, 0xf1, 0x3b, 0x34, 0xac, 0x19, 0x31, 0xe8, 0xd3, 0xbd, 0x40, 0x36, 0x6c, 0x99, 0x84, 0x3f,
                0x60, 0x67, 0x52, 0xba
            };

            [MethodImpl(MethodImplOptions.NoInlining)]
            private static int[] aRPbQ60eAG(int  )
            {
                int num =  ;
                if (num > 0x24)
                {
                    if (num <= 0x30)
                    {
                        if (num == 0x2a)
                        {
                            return NP2wpD1t2r;
                        }
                        if (num == 0x30)
                        {
                            return U0DwYASHQv;
                        }
                    }
                    else
                    {
                        if (num == 0x38)
                        {
                            return GyrwAMUSRi;
                        }
                        if (num == 0x3e)
                        {
                            return naqwliLh9C;
                        }
                        if (num == 0x44)
                        {
                            return Wn7wkfNmqG;
                        }
                    }
                }
                else if (num > 20)
                {
                    if (num == 0x18)
                    {
                        return gwrwgaQV1l;
                    }
                    if (num == 0x1c)
                    {
                        return oMlwVc0sXg;
                    }
                    if (num == 0x24)
                    {
                        return JfOwovw1xf;
                    }
                }
                else
                {
                    switch (num)
                    {
                        case 5:
                            return EN2buWaQyI;

                        case 6:
                        case 8:
                        case 9:
                        case 13:
                            break;

                        case 7:
                            return svrbr4toCE;

                        case 10:
                            return g6IbceFg5X;

                        case 11:
                            return c6JbJDcpw4;

                        case 12:
                            return KCObzQaTWs;

                        case 14:
                            return KqjwZVfti3;

                        default:
                            switch (num)
                            {
                                case 0x12:
                                    return l3kw2ij7by;

                                case 20:
                                    return v0qwI69ISq;

                                default:
                                    break;
                            }
                            break;
                    }
                }
                return null;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private static void BMcbdEw14e(byte[]  , int  , byte[]  , int  , int[]  )
            {
                int num;
                for (num = 0; num <=  ; num++)
                {
                     [num] = 0;
                }
                num = 0;
                while (num <  )
                {
                    int index = ( [0] ^  [num]) & 0xff;
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 >=  )
                        {
                            num++;
                            break;
                        }
                         [num2] = (byte) ( [num2 + 1] ^ ((index == 0) ? 0 : ((byte) BWtbyfA7XE[(aP1bBc7BSZ[index] + aP1bBc7BSZ[ [(  - num2) - 1]]) % 0xff])));
                        num2++;
                    }
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            internal static void iwCb64ZO0C(byte[]  , int  , int  , int  )
            {
                int num = (  + 2) /  ;
                byte[] buffer = new byte[0x100];
                byte[] buffer2 = new byte[0x100];
                int[] numArray = aRPbQ60eAG( );
                int num2 = 0;
                while (num2 < num)
                {
                    int num4 = 0;
                    int index = num2;
                    while (true)
                    {
                        if (index >=  )
                        {
                            BMcbdEw14e(buffer, num4, buffer2,  , numArray);
                            num4 = 0;
                            index = num2;
                            while (true)
                            {
                                if (index >= (  * num))
                                {
                                    num2++;
                                    break;
                                }
                                 [  + index] = buffer2[num4++];
                                index += num;
                            }
                            break;
                        }
                        buffer[num4++] =  [index];
                        index += num;
                    }
                }
            }
        }
    }
}

