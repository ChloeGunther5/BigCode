namespace RhLK68f0sV71YpRsTrW
{
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Text;

    [DefaultMember("Item")]
    internal sealed class snJXVYfqLNiXtlrxpp3
    {
        private int[] BSBIsJjf3hV;
        private int Hr6IszsCldo;
        private static readonly int[] FqcItZZ23c5 = new int[] { 
            0x20, 0, 1, 0x1a, 2, 0x17, 0x1b, 0, 3, 0x10, 0x18, 30, 0x1c, 11, 0, 13,
            4, 7, 0x11, 0, 0x19, 0x16, 0x1f, 15, 0x1d, 10, 12, 6, 0, 0x15, 14, 9,
            5, 20, 8, 0x13, 0x12
        };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public snJXVYfqLNiXtlrxpp3()
        {
            this.Hr6IszsCldo = 0;
            this.BSBIsJjf3hV = new int[1];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public snJXVYfqLNiXtlrxpp3(int  )
        {
            if (  < 1)
            {
                throw new ArgumentException("size must be at least 1");
            }
            this.Hr6IszsCldo =  ;
            this.BSBIsJjf3hV = naHIsxCPfFG( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private snJXVYfqLNiXtlrxpp3(int[]  , int  )
        {
            this.BSBIsJjf3hV =  ;
            this.Hr6IszsCldo =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe void AwqIsK6THAE(bool  )
        {
            this.THTIs3DgIcN(this.Hr6IszsCldo + 1);
            if ( )
            {
                int* numPtr1 = &(this.BSBIsJjf3hV[this.Hr6IszsCldo >> 5]);
                numPtr1[0] |= 1 << (this.Hr6IszsCldo & 0x1f);
            }
            this.Hr6IszsCldo++;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int EDsIsdxq6eK() => 
            (this.Hr6IszsCldo + 7) >> 3;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object  )
        {
            snJXVYfqLNiXtlrxpp3 xtlrxpp =   as snJXVYfqLNiXtlrxpp3;
            if (xtlrxpp == null)
            {
                return false;
            }
            if (this.Hr6IszsCldo != xtlrxpp.Hr6IszsCldo)
            {
                return false;
            }
            for (int i = 0; i < this.Hr6IszsCldo; i++)
            {
                if (this.BSBIsJjf3hV[i] != xtlrxpp.BSBIsJjf3hV[i])
                {
                    return false;
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object eu9IsfCc9D2() => 
            new snJXVYfqLNiXtlrxpp3((int[]) this.BSBIsJjf3hV.Clone(), this.Hr6IszsCldo);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode()
        {
            int num = this.Hr6IszsCldo;
            foreach (int num2 in this.BSBIsJjf3hV)
            {
                num = (0x1f * num) + num2.GetHashCode();
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int HEPIseBPvJj(int  )
        {
            int index = (-  &  ) % 0x25;
            if (index < 0)
            {
                index *= -1;
            }
            return FqcItZZ23c5[index];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void hZOIsmW5CLt(snJXVYfqLNiXtlrxpp3  )
        {
            int num =  .Hr6IszsCldo;
            this.THTIs3DgIcN(this.Hr6IszsCldo + num);
            for (int i = 0; i < num; i++)
            {
                this.AwqIsK6THAE( .jaUIsBJUa3o(i));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void iN3IsaE64CD(int  , int  )
        {
            if ((  < 0) || (  > 0x20))
            {
                throw new ArgumentException("Num bits must be between 0 and 32");
            }
            this.THTIs3DgIcN(this.Hr6IszsCldo +  );
            for (int i =  ; i > 0; i--)
            {
                this.AwqIsK6THAE(((  >> ((i - 1) & 0x1f)) & 1) == 1);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool jaUIsBJUa3o(int  ) => 
            (this.BSBIsJjf3hV[  >> 5] & (1 << (  & 0x1f))) != 0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe void MOHIsFsCtmZ(int  , int  )
        {
            if (  <  )
            {
                throw new ArgumentException();
            }
            if (  !=  )
            {
                 --;
                int num =   >> 5;
                int num2 =   >> 5;
                for (int i = num; i <= num2; i++)
                {
                    int num6;
                    int num4 = (i > num) ? 0 : (  & 0x1f);
                    int num5 = (i < num2) ? 0x1f : (  & 0x1f);
                    if ((num4 == 0) && (num5 == 0x1f))
                    {
                        num6 = -1;
                    }
                    else
                    {
                        num6 = 0;
                        for (int j = num4; j <= num5; j++)
                        {
                            num6 |= 1 << (j & 0x1f);
                        }
                    }
                    int* numPtr1 = &(this.BSBIsJjf3hV[i]);
                    numPtr1[0] |= num6;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int msMIsbESkS3(int  )
        {
            if (  >= this.Hr6IszsCldo)
            {
                return this.Hr6IszsCldo;
            }
            int index =   >> 5;
            int num2 = this.BSBIsJjf3hV[index] & ~((1 << (  & 0x1f)) - 1);
            while (num2 == 0)
            {
                if (++index == this.BSBIsJjf3hV.Length)
                {
                    return this.Hr6IszsCldo;
                }
                num2 = this.BSBIsJjf3hV[index];
            }
            int num3 = (index << 5) + HEPIseBPvJj(num2);
            return ((num3 > this.Hr6IszsCldo) ? this.Hr6IszsCldo : num3);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int[] naHIsxCPfFG(int  ) => 
            new int[(  + 0x1f) >> 5];

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int P9VIswIZPLi(int  )
        {
            if (  >= this.Hr6IszsCldo)
            {
                return this.Hr6IszsCldo;
            }
            int index =   >> 5;
            int num2 = ~this.BSBIsJjf3hV[index] & ~((1 << (  & 0x1f)) - 1);
            while (num2 == 0)
            {
                if (++index == this.BSBIsJjf3hV.Length)
                {
                    return this.Hr6IszsCldo;
                }
                num2 = ~this.BSBIsJjf3hV[index];
            }
            int num3 = (index << 5) + HEPIseBPvJj(num2);
            return ((num3 > this.Hr6IszsCldo) ? this.Hr6IszsCldo : num3);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PPKIsHQlEyd()
        {
            int[] numArray = new int[this.BSBIsJjf3hV.Length];
            int num = (this.Hr6IszsCldo - 1) >> 5;
            int num2 = num + 1;
            for (int i = 0; i < num2; i++)
            {
                long num4 = this.BSBIsJjf3hV[i];
                num4 = ((num4 >> 1) & 0x55555555L) | ((num4 & 0x55555555L) << 1);
                num4 = ((num4 >> 2) & 0x33333333L) | ((num4 & 0x33333333L) << 2);
                num4 = ((num4 >> 4) & 0xf0f0f0fL) | ((num4 & 0xf0f0f0fL) << 4);
                num4 = ((num4 >> 8) & 0xff00ffL) | ((num4 & 0xff00ffL) << 8);
                num4 = ((num4 >> 0x10) & 0xffffL) | ((num4 & 0xffffL) << 0x10);
                numArray[num - i] = (int) num4;
            }
            if (this.Hr6IszsCldo != (num2 * 0x20))
            {
                int num5 = (num2 * 0x20) - this.Hr6IszsCldo;
                int num6 = 1;
                int num7 = 0;
                while (true)
                {
                    if (num7 >= (0x1f - num5))
                    {
                        int num8 = (numArray[0] >> (num5 & 0x1f)) & num6;
                        int index = 1;
                        while (true)
                        {
                            if (index >= num2)
                            {
                                numArray[num2 - 1] = num8;
                                break;
                            }
                            int num10 = numArray[index];
                            num8 |= num10 << ((0x20 - num5) & 0x1f);
                            numArray[index - 1] = num8;
                            num8 = (num10 >> (num5 & 0x1f)) & num6;
                            index++;
                        }
                        break;
                    }
                    num6 = (num6 << 1) | 1;
                    num7++;
                }
            }
            this.BSBIsJjf3hV = numArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void q7RIsDvqhZN()
        {
            int length = this.BSBIsJjf3hV.Length;
            for (int i = 0; i < length; i++)
            {
                this.BSBIsJjf3hV[i] = 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe void QnZIsWfeO5j(int  )
        {
            int* numPtr1 = &(this.BSBIsJjf3hV[  >> 5]);
            numPtr1[0] ^= 1 << (  & 0x1f);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void THTIs3DgIcN(int  )
        {
            if (  > (this.BSBIsJjf3hV.Length << 5))
            {
                int[] destinationArray = naHIsxCPfFG( );
                Array.Copy(this.BSBIsJjf3hV, 0, destinationArray, 0, this.BSBIsJjf3hV.Length);
                this.BSBIsJjf3hV = destinationArray;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string ToString()
        {
            StringBuilder builder = new StringBuilder(this.Hr6IszsCldo);
            for (int i = 0; i < this.Hr6IszsCldo; i++)
            {
                if ((i & 7) == 0)
                {
                    builder.Append(' ');
                }
                builder.Append(this.jaUIsBJUa3o(i) ? 'X' : '.');
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool UFrIsqDCiKX(int  , int  , bool  )
        {
            if (  <  )
            {
                throw new ArgumentException();
            }
            if (  !=  )
            {
                 --;
                int num =   >> 5;
                int num2 =   >> 5;
                for (int i = num; i <= num2; i++)
                {
                    int num6;
                    int num4 = (i > num) ? 0 : (  & 0x1f);
                    int num5 = (i < num2) ? 0x1f : (  & 0x1f);
                    if ((num4 == 0) && (num5 == 0x1f))
                    {
                        num6 = -1;
                    }
                    else
                    {
                        num6 = 0;
                        for (int j = num4; j <= num5; j++)
                        {
                            num6 |= 1 << (j & 0x1f);
                        }
                    }
                    if ((this.BSBIsJjf3hV[i] & num6) != (  ? num6 : 0))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void v7HIsh5XiZf(int  , int  )
        {
            this.BSBIsJjf3hV[  >> 5] =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe void VkMIs0wsklF(snJXVYfqLNiXtlrxpp3  )
        {
            if (this.BSBIsJjf3hV.Length !=  .BSBIsJjf3hV.Length)
            {
                throw new ArgumentException("Sizes don't match");
            }
            for (int i = 0; i < this.BSBIsJjf3hV.Length; i++)
            {
                int* numPtr1 = &(this.BSBIsJjf3hV[i]);
                numPtr1[0] ^=  .BSBIsJjf3hV[i];
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int[] WqDIsrVjCAK() => 
            this.BSBIsJjf3hV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void xVUIsPXs9a5(int  , byte[]  , int  , int  )
        {
            int num = 0;
            while (num <  )
            {
                int num2 = 0;
                int num3 = 0;
                while (true)
                {
                    if (num3 >= 8)
                    {
                         [  + num] = (byte) num2;
                        num++;
                        break;
                    }
                    if (this.jaUIsBJUa3o( ))
                    {
                        num2 |= 1 << ((7 - num3) & 0x1f);
                    }
                     ++;
                    num3++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe void y0dIsy1DZHA(int  , bool  )
        {
            if ( )
            {
                int* numPtr1 = &(this.BSBIsJjf3hV[  >> 5]);
                numPtr1[0] |= 1 << (  & 0x1f);
            }
        }

        public int Size =>
            this.Hr6IszsCldo;
    }
}

