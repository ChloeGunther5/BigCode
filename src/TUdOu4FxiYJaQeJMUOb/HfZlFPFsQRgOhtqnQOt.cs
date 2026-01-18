namespace TUdOu4FxiYJaQeJMUOb
{
    using NS4Z51dQOYwCL8PFr0W;
    using System;
    using System.Runtime.CompilerServices;

    internal sealed class HfZlFPFsQRgOhtqnQOt
    {
        private ALxjdndB4L61wG9jUKF Hu9IYSHyAjx;
        private int[] V15IY7vxhQf;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HfZlFPFsQRgOhtqnQOt(ALxjdndB4L61wG9jUKF  , int[]  )
        {
            if ((  == null) || ( .Length == 0))
            {
                throw new ArgumentException();
            }
            this.Hu9IYSHyAjx =  ;
            int length =  .Length;
            if ((length <= 1) || ( [0] != 0))
            {
                this.V15IY7vxhQf =  ;
            }
            else
            {
                int index = 1;
                while ((index < length) && ( [index] == 0))
                {
                    index++;
                }
                if (index == length)
                {
                    this.V15IY7vxhQf =  .hRdezG5mJa().V15IY7vxhQf;
                }
                else
                {
                    this.V15IY7vxhQf = new int[length - index];
                    Array.Copy( , index, this.V15IY7vxhQf, 0, this.V15IY7vxhQf.Length);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HfZlFPFsQRgOhtqnQOt as9IYlxOEvA(int  , int  )
        {
            if (  < 0)
            {
                throw new ArgumentException();
            }
            if (  == 0)
            {
                return this.Hu9IYSHyAjx.hRdezG5mJa();
            }
            int length = this.V15IY7vxhQf.Length;
            int[] numArray = new int[length +  ];
            for (int i = 0; i < length; i++)
            {
                numArray[i] = this.Hu9IYSHyAjx.rQOeJvuKur(this.V15IY7vxhQf[i],  );
            }
            return new HfZlFPFsQRgOhtqnQOt(this.Hu9IYSHyAjx, numArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int FF2IYpFfwBI(int  ) => 
            this.V15IY7vxhQf[(this.V15IY7vxhQf.Length - 1) -  ];

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HfZlFPFsQRgOhtqnQOt kwXIYADG0Vy(HfZlFPFsQRgOhtqnQOt  )
        {
            if (!this.Hu9IYSHyAjx.Equals( .Hu9IYSHyAjx))
            {
                throw new ArgumentException("GF256Polys do not have same GF256 field");
            }
            if (this.TVeIYM3WSAt() ||  .TVeIYM3WSAt())
            {
                return this.Hu9IYSHyAjx.hRdezG5mJa();
            }
            int[] numArray = this.V15IY7vxhQf;
            int length = numArray.Length;
            int[] numArray2 =  .V15IY7vxhQf;
            int num2 = numArray2.Length;
            int[] numArray3 = new int[(length + num2) - 1];
            int index = 0;
            while (index < length)
            {
                int num4 = numArray[index];
                int num5 = 0;
                while (true)
                {
                    if (num5 >= num2)
                    {
                        index++;
                        break;
                    }
                    numArray3[index + num5] = ALxjdndB4L61wG9jUKF.SiceyVK0sD(numArray3[index + num5], this.Hu9IYSHyAjx.rQOeJvuKur(num4, numArray2[num5]));
                    num5++;
                }
            }
            return new HfZlFPFsQRgOhtqnQOt(this.Hu9IYSHyAjx, numArray3);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool TVeIYM3WSAt() => 
            this.V15IY7vxhQf[0] == 0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HfZlFPFsQRgOhtqnQOt uQ2IYYnl29j(HfZlFPFsQRgOhtqnQOt  )
        {
            if (!this.Hu9IYSHyAjx.Equals( .Hu9IYSHyAjx))
            {
                throw new ArgumentException("GF256Polys do not have same GF256 field");
            }
            if (this.TVeIYM3WSAt())
            {
                return  ;
            }
            if ( .TVeIYM3WSAt())
            {
                return this;
            }
            int[] numArray = this.V15IY7vxhQf;
            int[] sourceArray =  .V15IY7vxhQf;
            if (numArray.Length > sourceArray.Length)
            {
                numArray = sourceArray;
                sourceArray = numArray;
            }
            int[] destinationArray = new int[sourceArray.Length];
            int length = sourceArray.Length - numArray.Length;
            Array.Copy(sourceArray, 0, destinationArray, 0, length);
            for (int i = length; i < sourceArray.Length; i++)
            {
                destinationArray[i] = ALxjdndB4L61wG9jUKF.SiceyVK0sD(numArray[i - length], sourceArray[i]);
            }
            return new HfZlFPFsQRgOhtqnQOt(this.Hu9IYSHyAjx, destinationArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int[] VEhIY8UpeIZ() => 
            this.V15IY7vxhQf;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HfZlFPFsQRgOhtqnQOt[] XnEIYk3uUip(HfZlFPFsQRgOhtqnQOt  )
        {
            if (!this.Hu9IYSHyAjx.Equals( .Hu9IYSHyAjx))
            {
                throw new ArgumentException("GF256Polys do not have same GF256 field");
            }
            if ( .TVeIYM3WSAt())
            {
                throw new ArgumentException("Divide by 0");
            }
            HfZlFPFsQRgOhtqnQOt ot = this.Hu9IYSHyAjx.hRdezG5mJa();
            HfZlFPFsQRgOhtqnQOt ot2 = this;
            int num =  .FF2IYpFfwBI( .YMJIYn6dDOQ());
            int num2 = this.Hu9IYSHyAjx.s43ecrPaZM(num);
            while ((ot2.YMJIYn6dDOQ() >=  .YMJIYn6dDOQ()) && !ot2.TVeIYM3WSAt())
            {
                int num3 = ot2.YMJIYn6dDOQ() -  .YMJIYn6dDOQ();
                int num4 = this.Hu9IYSHyAjx.rQOeJvuKur(ot2.FF2IYpFfwBI(ot2.YMJIYn6dDOQ()), num2);
                ot = ot.uQ2IYYnl29j(this.Hu9IYSHyAjx.GhkeB7e5AZ(num3, num4));
                ot2 = ot2.uQ2IYYnl29j( .as9IYlxOEvA(num3, num4));
            }
            return new HfZlFPFsQRgOhtqnQOt[] { ot, ot2 };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int YMJIYn6dDOQ() => 
            this.V15IY7vxhQf.Length - 1;
    }
}

