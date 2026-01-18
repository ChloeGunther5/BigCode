namespace LYBiVGRfeyxyPIgFk3O
{
    using RhLK68f0sV71YpRsTrW;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Text;

    [DefaultMember("Item")]
    internal sealed class zrGoQ7RJfLjLDPJH0F1
    {
        private readonly int rxpIFJJAt8d;
        private readonly int zVpIFzG6DiT;
        private readonly int xNAIDZGE91Q;
        private readonly int[] ajUID2OM9fk;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public zrGoQ7RJfLjLDPJH0F1(int  ) : this( ,  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public zrGoQ7RJfLjLDPJH0F1(int  , int  )
        {
            if ((  < 1) || (  < 1))
            {
                throw new ArgumentException("Both dimensions must be greater than 0");
            }
            this.rxpIFJJAt8d =  ;
            this.zVpIFzG6DiT =  ;
            this.xNAIDZGE91Q = (  + 0x1f) >> 5;
            this.ajUID2OM9fk = new int[this.xNAIDZGE91Q *  ];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal zrGoQ7RJfLjLDPJH0F1(int  , int  , int[]  )
        {
            this.rxpIFJJAt8d =  ;
            this.zVpIFzG6DiT =  ;
            this.xNAIDZGE91Q = (  + 0x1f) >> 5;
            this.ajUID2OM9fk =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal zrGoQ7RJfLjLDPJH0F1(int  , int  , int  , int[]  )
        {
            this.rxpIFJJAt8d =  ;
            this.zVpIFzG6DiT =  ;
            this.xNAIDZGE91Q =  ;
            this.ajUID2OM9fk =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int[] cNbIFHf3skW()
        {
            int num = this.rxpIFJJAt8d;
            int num2 = this.zVpIFzG6DiT;
            int num3 = -1;
            int num4 = -1;
            int num5 = 0;
            while (num5 < this.zVpIFzG6DiT)
            {
                int num6 = 0;
                while (true)
                {
                    if (num6 >= this.xNAIDZGE91Q)
                    {
                        num5++;
                        break;
                    }
                    int num7 = this.ajUID2OM9fk[(num5 * this.xNAIDZGE91Q) + num6];
                    if (num7 != 0)
                    {
                        if (num5 < num2)
                        {
                            num2 = num5;
                        }
                        if (num5 > num4)
                        {
                            num4 = num5;
                        }
                        if ((num6 * 0x20) < num)
                        {
                            int num8 = 0;
                            while (true)
                            {
                                if ((num7 << ((0x1f - num8) & 0x1f)) != 0)
                                {
                                    if (((num6 * 0x20) + num8) < num)
                                    {
                                        num = (num6 * 0x20) + num8;
                                    }
                                    break;
                                }
                                num8++;
                            }
                        }
                        if (((num6 * 0x20) + 0x1f) > num3)
                        {
                            int num9 = 0x1f;
                            while (true)
                            {
                                if ((num7 >> (num9 & 0x1f)) != 0)
                                {
                                    if (((num6 * 0x20) + num9) > num3)
                                    {
                                        num3 = (num6 * 0x20) + num9;
                                    }
                                    break;
                                }
                                num9--;
                            }
                        }
                    }
                    num6++;
                }
            }
            int num10 = num3 - num;
            int num11 = num4 - num2;
            return (((num10 < 0) || (num11 < 0)) ? null : new int[] { num, num2, num10, num11 });
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object  )
        {
            if (!(  is zrGoQ7RJfLjLDPJH0F1))
            {
                return false;
            }
            zrGoQ7RJfLjLDPJH0F1 jldpjhf = (zrGoQ7RJfLjLDPJH0F1)  ;
            if ((this.rxpIFJJAt8d != jldpjhf.rxpIFJJAt8d) || ((this.zVpIFzG6DiT != jldpjhf.zVpIFzG6DiT) || ((this.xNAIDZGE91Q != jldpjhf.xNAIDZGE91Q) || (this.ajUID2OM9fk.Length != jldpjhf.ajUID2OM9fk.Length))))
            {
                return false;
            }
            for (int i = 0; i < this.ajUID2OM9fk.Length; i++)
            {
                if (this.ajUID2OM9fk[i] != jldpjhf.ajUID2OM9fk[i])
                {
                    return false;
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode()
        {
            int num = (0x1f * ((0x1f * ((0x1f * this.rxpIFJJAt8d) + this.rxpIFJJAt8d)) + this.zVpIFzG6DiT)) + this.xNAIDZGE91Q;
            foreach (int num2 in this.ajUID2OM9fk)
            {
                num = (0x1f * num) + num2.GetHashCode();
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public snJXVYfqLNiXtlrxpp3 JP4IFmnOkAo(int  , snJXVYfqLNiXtlrxpp3  )
        {
            if ((  != null) && ( .Size >= this.rxpIFJJAt8d))
            {
                 .q7RIsDvqhZN();
            }
            else
            {
                  = new snJXVYfqLNiXtlrxpp3(this.rxpIFJJAt8d);
            }
            int num =   * this.xNAIDZGE91Q;
            for (int i = 0; i < this.xNAIDZGE91Q; i++)
            {
                 .v7HIsh5XiZf(i << 5, this.ajUID2OM9fk[num + i]);
            }
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Kf5IFBlqlmS()
        {
            if (this.rxpIFJJAt8d != this.zVpIFzG6DiT)
            {
                throw new ArgumentException("Can't call getDimension() on a non-square matrix");
            }
            return this.rxpIFJJAt8d;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool lXvIFu0vuKK(int  , int  )
        {
            int index = (  * this.xNAIDZGE91Q) + (  >> 5);
            return (((this.ajUID2OM9fk[index] >> (  & 0x1f)) & 1) != 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int[] oDoIFxAo5Hj()
        {
            int index = 0;
            while ((index < this.ajUID2OM9fk.Length) && (this.ajUID2OM9fk[index] == 0))
            {
                index++;
            }
            if (index == this.ajUID2OM9fk.Length)
            {
                return null;
            }
            int num2 = index / this.xNAIDZGE91Q;
            int num3 = (index % this.xNAIDZGE91Q) << 5;
            int num4 = this.ajUID2OM9fk[index];
            int num5 = 0;
            while ((num4 << ((0x1f - num5) & 0x1f)) == 0)
            {
                num5++;
            }
            return new int[] { (num3 + num5), num2 };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe void oqVIFqqbT1e(int  , int  )
        {
            int index = (  * this.xNAIDZGE91Q) + (  >> 5);
            int* numPtr1 = &(this.ajUID2OM9fk[index]);
            numPtr1[0] ^= 1 << (  & 0x1f);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object qRXIFQVrWvN() => 
            new zrGoQ7RJfLjLDPJH0F1(this.rxpIFJJAt8d, this.zVpIFzG6DiT, this.xNAIDZGE91Q, (int[]) this.ajUID2OM9fk.Clone());

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RBZIFPu9h86()
        {
            int width = this.Width;
            int height = this.Height;
            snJXVYfqLNiXtlrxpp3 xtlrxpp = new snJXVYfqLNiXtlrxpp3(width);
            snJXVYfqLNiXtlrxpp3 xtlrxpp2 = new snJXVYfqLNiXtlrxpp3(width);
            for (int i = 0; i < ((height + 1) / 2); i++)
            {
                xtlrxpp = this.JP4IFmnOkAo(i, xtlrxpp);
                xtlrxpp2 = this.JP4IFmnOkAo((height - 1) - i, xtlrxpp2);
                xtlrxpp.PPKIsHQlEyd();
                xtlrxpp2.PPKIsHQlEyd();
                this.T4ZIF0teG0I(i, xtlrxpp2);
                this.T4ZIF0teG0I((height - 1) - i, xtlrxpp);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe void sGBIFalTIK1(int  , int  , int  , int  )
        {
            if ((  < 0) || (  < 0))
            {
                throw new ArgumentException("Left and top must be nonnegative");
            }
            if ((  < 1) || (  < 1))
            {
                throw new ArgumentException("Height and width must be at least 1");
            }
            int num =   +  ;
            int num2 =   +  ;
            if ((num2 > this.zVpIFzG6DiT) || (num > this.rxpIFJJAt8d))
            {
                throw new ArgumentException("The region must fit inside the matrix");
            }
            int num3 =  ;
            while (num3 < num2)
            {
                int num4 = num3 * this.xNAIDZGE91Q;
                int num5 =  ;
                while (true)
                {
                    if (num5 >= num)
                    {
                        num3++;
                        break;
                    }
                    int* numPtr1 = &(this.ajUID2OM9fk[num4 + (num5 >> 5)]);
                    numPtr1[0] |= 1 << (num5 & 0x1f);
                    num5++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void T4ZIF0teG0I(int  , snJXVYfqLNiXtlrxpp3  )
        {
            Array.Copy( .WqDIsrVjCAK(), 0, this.ajUID2OM9fk,   * this.xNAIDZGE91Q, this.xNAIDZGE91Q);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string ToString()
        {
            StringBuilder builder = new StringBuilder(this.zVpIFzG6DiT * (this.rxpIFJJAt8d + 1));
            int num = 0;
            while (num < this.zVpIFzG6DiT)
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.rxpIFJJAt8d)
                    {
                        builder.AppendLine("");
                        num++;
                        break;
                    }
                    builder.Append(this.lXvIFu0vuKK(num2, num) ? "X " : "  ");
                    num2++;
                }
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int[] uqeIFf2rbrb()
        {
            int index = this.ajUID2OM9fk.Length - 1;
            while ((index >= 0) && (this.ajUID2OM9fk[index] == 0))
            {
                index--;
            }
            if (index < 0)
            {
                return null;
            }
            int num2 = index / this.xNAIDZGE91Q;
            int num3 = (index % this.xNAIDZGE91Q) << 5;
            int num4 = this.ajUID2OM9fk[index];
            int num5 = 0x1f;
            while ((num4 >> (num5 & 0x1f)) == 0)
            {
                num5--;
            }
            return new int[] { (num3 + num5), num2 };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void XNYIFKMJRVr()
        {
            int length = this.ajUID2OM9fk.Length;
            for (int i = 0; i < length; i++)
            {
                this.ajUID2OM9fk[i] = 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe void YepIFr8gNYJ(int  , int  , bool  )
        {
            if ( )
            {
                int index = (  * this.xNAIDZGE91Q) + (  >> 5);
                int* numPtr1 = &(this.ajUID2OM9fk[index]);
                numPtr1[0] |= 1 << (  & 0x1f);
            }
        }

        public int Width =>
            this.rxpIFJJAt8d;

        public int Height =>
            this.zVpIFzG6DiT;
    }
}

