namespace mEfKh4GJBLID1wako1p
{
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    [DefaultMember("Item")]
    internal class kyMLZWGFAoWGfmpX7TG : CollectionBase
    {
        private int H9cIcmWOrfR;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int DUxIc3AhoFf(int  , bool  )
        {
            int num = 0;
            int num2 = base.Count - 1;
            while (num <= num2)
            {
                int num3 = (num + num2) / 2;
                int num4 =   ? (this.tdZIcKErcNW(num3).jgcIc0lrgHT / 5) : 0;
                if (this.tdZIcKErcNW(num3).ek0IcxMTAhU <= (  + num4))
                {
                    num = num3 + 1;
                    continue;
                }
                num2 = num3 - 1;
            }
            if (num2 < 0)
            {
                num2 = 0;
            }
            return num2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void FDYIc99IqMV(SizeF  , float  )
        {
            WrA2ehGfgQKvbPjYrdW dw = new WrA2ehGfgQKvbPjYrdW {
                atvIcP2ATpN = (int) Math.Round((double) ( .Width *  )),
                jgcIc0lrgHT = (int) Math.Round((double) ( .Height *  ))
            };
            this.iEXIcUWiG9J(dw);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int gOPIcbhZMWV(int  )
        {
            int num = this.DUxIc3AhoFf( , false);
            return this.jwAIcWwZgYQ(num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int h4LIcw583OQ(int  ) => 
            this.DUxIc3AhoFf( , false);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int iEXIcUWiG9J(WrA2ehGfgQKvbPjYrdW  ) => 
            base.List.Add( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void JkRIcGfrKrl(int  , Point  )
        {
            this.H9cIcmWOrfR = 0;
            int y =  .Y;
            int num2 = 0;
            while (num2 < base.Count)
            {
                int num3 = num2;
                int num4 = 0;
                int num5 = 0;
                while (true)
                {
                    if (num3 < base.Count)
                    {
                        WrA2ehGfgQKvbPjYrdW dw = this.tdZIcKErcNW(num3);
                        if ((num4 <= 0) || ((num4 + dw.atvIcP2ATpN) <=  ))
                        {
                            dw.QBbIcHcMvlr = num4;
                            dw.ek0IcxMTAhU = y;
                            num4 += dw.atvIcP2ATpN + 15;
                            if (dw.jgcIc0lrgHT > num5)
                            {
                                num5 = dw.jgcIc0lrgHT;
                            }
                            num3++;
                            continue;
                        }
                    }
                    if (num4 > this.H9cIcmWOrfR)
                    {
                        this.H9cIcmWOrfR = num4;
                    }
                    int x = ((  - num4) + 15) / 2;
                    if (x <  .X)
                    {
                        x =  .X;
                    }
                    while (true)
                    {
                        if (num2 >= num3)
                        {
                            y += num5 + 15;
                            break;
                        }
                        WrA2ehGfgQKvbPjYrdW dw1 = this.tdZIcKErcNW(num2);
                        dw1.QBbIcHcMvlr += x;
                        num2++;
                    }
                    break;
                }
            }
            this.H9cIcmWOrfR -= 15 -  .X;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int jwAIcWwZgYQ(int  )
        {
            int num = this.tdZIcKErcNW( ).ek0IcxMTAhU;
            while ((  > 0) && (this.tdZIcKErcNW(  - 1).ek0IcxMTAhU == num))
            {
                 --;
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int QaJIceiA8qe(int  )
        {
            int num = this.DUxIc3AhoFf( , true);
            return this.jwAIcWwZgYQ(num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private WrA2ehGfgQKvbPjYrdW tdZIcKErcNW(int  ) => 
            base.List[ ] as WrA2ehGfgQKvbPjYrdW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int UQiIchyiNBs(int  , int  )
        {
            int num = this.DUxIc3AhoFf( , false);
            int num2 = this.jwAIcWwZgYQ(num);
            for (int i = num2; i <= num; i++)
            {
                WrA2ehGfgQKvbPjYrdW dw = this.tdZIcKErcNW(i);
                Rectangle rectangle = new Rectangle(dw.QBbIcHcMvlr, dw.ek0IcxMTAhU, dw.atvIcP2ATpN, dw.jgcIc0lrgHT);
                if (rectangle.Contains(new Point( ,  )))
                {
                    return i;
                }
            }
            return num2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Rectangle yVgIcFaoyrd(int  )
        {
            WrA2ehGfgQKvbPjYrdW dw = this.tdZIcKErcNW( );
            return new Rectangle(dw.QBbIcHcMvlr, dw.ek0IcxMTAhU, dw.atvIcP2ATpN, dw.jgcIc0lrgHT);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool zHuIcquX6Rx(int  , int  ) => 
            (  >= 0) && ((  >= 0) && ((  < base.Count) && ((  < base.Count) && (this.tdZIcKErcNW( ).ek0IcxMTAhU == this.tdZIcKErcNW( ).ek0IcxMTAhU))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Size zjrIcDeGJGv(Point  )
        {
            if (base.Count == 0)
            {
                return Size.Empty;
            }
            int num = 0;
            for (int i = base.Count - 1; (i >= 0) && this.zHuIcquX6Rx(i, base.Count - 1); i--)
            {
                int num3 = this.tdZIcKErcNW(i).ek0IcxMTAhU + this.tdZIcKErcNW(i).jgcIc0lrgHT;
                if (num3 > num)
                {
                    num = num3;
                }
            }
            return new Size(this.H9cIcmWOrfR +  .X, num +  .Y);
        }

        private class WrA2ehGfgQKvbPjYrdW
        {
            public int jgcIc0lrgHT;
            public int atvIcP2ATpN;
            public int QBbIcHcMvlr;
            public int ek0IcxMTAhU;
        }
    }
}

