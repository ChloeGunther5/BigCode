namespace DZmHi7az5nlAEDjLlv9
{
    using hbd0LbWHgPTX2D3wwZ3;
    using System;
    using System.Runtime.CompilerServices;
    using System.Text;

    internal sealed class CMEF2uahEur0c2LLqq4
    {
        private readonly Krc04pWdVZCSetTDtdU cXRIYVQASca;
        private readonly int[] w2WIYoDfxYW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CMEF2uahEur0c2LLqq4(Krc04pWdVZCSetTDtdU  , int[]  )
        {
            if ( .Length == 0)
            {
                throw new ArgumentException();
            }
            this.cXRIYVQASca =  ;
            int length =  .Length;
            if ((length <= 1) || ( [0] != 0))
            {
                this.w2WIYoDfxYW =  ;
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
                    this.w2WIYoDfxYW = new int[1];
                }
                else
                {
                    this.w2WIYoDfxYW = new int[length - index];
                    Array.Copy( , index, this.w2WIYoDfxYW, 0, this.w2WIYoDfxYW.Length);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool AFlIYIgpx6Z() => 
            this.w2WIYoDfxYW[0] == 0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CMEF2uahEur0c2LLqq4 DEqIpuZ8vI4(int  )
        {
            if (  == 0)
            {
                return this.cXRIYVQASca.lYWIxZapc74();
            }
            if (  == 1)
            {
                return this;
            }
            int length = this.w2WIYoDfxYW.Length;
            int[] numArray = new int[length];
            for (int i = 0; i < length; i++)
            {
                numArray[i] = this.cXRIYVQASca.Ed3IHzEn361(this.w2WIYoDfxYW[i],  );
            }
            return new CMEF2uahEur0c2LLqq4(this.cXRIYVQASca, numArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int FAfIp69EGqY(int  )
        {
            int num = 0;
            if (  == 0)
            {
                return this.Yb7IpdVf6ni(0);
            }
            int length = this.w2WIYoDfxYW.Length;
            if (  != 1)
            {
                num = this.w2WIYoDfxYW[0];
                for (int i = 1; i < length; i++)
                {
                    num = Krc04pWdVZCSetTDtdU.I8yIHuujMj4(this.cXRIYVQASca.Ed3IHzEn361( , num), this.w2WIYoDfxYW[i]);
                }
                return num;
            }
            foreach (int num3 in this.w2WIYoDfxYW)
            {
                num = Krc04pWdVZCSetTDtdU.I8yIHuujMj4(num, num3);
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CMEF2uahEur0c2LLqq4 J03IpBRiXYX(CMEF2uahEur0c2LLqq4  )
        {
            if (!this.cXRIYVQASca.Equals( .cXRIYVQASca))
            {
                throw new ArgumentException("GenericGFPolys do not have same GenericGF field");
            }
            if (this.AFlIYIgpx6Z())
            {
                return  ;
            }
            if ( .AFlIYIgpx6Z())
            {
                return this;
            }
            int[] numArray = this.w2WIYoDfxYW;
            int[] sourceArray =  .w2WIYoDfxYW;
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
                destinationArray[i] = Krc04pWdVZCSetTDtdU.I8yIHuujMj4(numArray[i - length], sourceArray[i]);
            }
            return new CMEF2uahEur0c2LLqq4(this.cXRIYVQASca, destinationArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int[] KohIpJdX6og() => 
            this.w2WIYoDfxYW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CMEF2uahEur0c2LLqq4 OYxIpyJEgnf(CMEF2uahEur0c2LLqq4  )
        {
            if (!this.cXRIYVQASca.Equals( .cXRIYVQASca))
            {
                throw new ArgumentException("GenericGFPolys do not have same GenericGF field");
            }
            if (this.AFlIYIgpx6Z() ||  .AFlIYIgpx6Z())
            {
                return this.cXRIYVQASca.lYWIxZapc74();
            }
            int[] numArray = this.w2WIYoDfxYW;
            int length = numArray.Length;
            int[] numArray2 =  .w2WIYoDfxYW;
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
                    numArray3[index + num5] = Krc04pWdVZCSetTDtdU.I8yIHuujMj4(numArray3[index + num5], this.cXRIYVQASca.Ed3IHzEn361(num4, numArray2[num5]));
                    num5++;
                }
            }
            return new CMEF2uahEur0c2LLqq4(this.cXRIYVQASca, numArray3);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CMEF2uahEur0c2LLqq4 pIUIprZBhsG(int  , int  )
        {
            if (  < 0)
            {
                throw new ArgumentException();
            }
            if (  == 0)
            {
                return this.cXRIYVQASca.lYWIxZapc74();
            }
            int length = this.w2WIYoDfxYW.Length;
            int[] numArray = new int[length +  ];
            for (int i = 0; i < length; i++)
            {
                numArray[i] = this.cXRIYVQASca.Ed3IHzEn361(this.w2WIYoDfxYW[i],  );
            }
            return new CMEF2uahEur0c2LLqq4(this.cXRIYVQASca, numArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CMEF2uahEur0c2LLqq4[] SNVIpcsSTm9(CMEF2uahEur0c2LLqq4  )
        {
            if (!this.cXRIYVQASca.Equals( .cXRIYVQASca))
            {
                throw new ArgumentException("GenericGFPolys do not have same GenericGF field");
            }
            if ( .AFlIYIgpx6Z())
            {
                throw new ArgumentException("Divide by 0");
            }
            CMEF2uahEur0c2LLqq4 lqq = this.cXRIYVQASca.lYWIxZapc74();
            CMEF2uahEur0c2LLqq4 lqq2 = this;
            int num =  .Yb7IpdVf6ni( .yN9IYZJ46gh());
            int num2 = this.cXRIYVQASca.akTIHJmOtv0(num);
            while ((lqq2.yN9IYZJ46gh() >=  .yN9IYZJ46gh()) && !lqq2.AFlIYIgpx6Z())
            {
                int num3 = lqq2.yN9IYZJ46gh() -  .yN9IYZJ46gh();
                int num4 = this.cXRIYVQASca.Ed3IHzEn361(lqq2.Yb7IpdVf6ni(lqq2.yN9IYZJ46gh()), num2);
                lqq = lqq.J03IpBRiXYX(this.cXRIYVQASca.VcTIHy1sfeZ(num3, num4));
                lqq2 = lqq2.J03IpBRiXYX( .pIUIprZBhsG(num3, num4));
            }
            return new CMEF2uahEur0c2LLqq4[] { lqq, lqq2 };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string ToString()
        {
            StringBuilder builder = new StringBuilder(8 * this.yN9IYZJ46gh());
            for (int i = this.yN9IYZJ46gh(); i >= 0; i--)
            {
                int num2 = this.Yb7IpdVf6ni(i);
                if (num2 != 0)
                {
                    if (num2 < 0)
                    {
                        builder.Append(" - ");
                        num2 = -num2;
                    }
                    else if (builder.Length > 0)
                    {
                        builder.Append(" + ");
                    }
                    if ((i == 0) || (num2 != 1))
                    {
                        int num3 = this.cXRIYVQASca.EePIHcKqA4r(num2);
                        if (num3 == 0)
                        {
                            builder.Append('1');
                        }
                        else if (num3 == 1)
                        {
                            builder.Append('a');
                        }
                        else
                        {
                            builder.Append("a^");
                            builder.Append(num3);
                        }
                    }
                    if (i != 0)
                    {
                        if (i == 1)
                        {
                            builder.Append('x');
                        }
                        else
                        {
                            builder.Append("x^");
                            builder.Append(i);
                        }
                    }
                }
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int Yb7IpdVf6ni(int  ) => 
            this.w2WIYoDfxYW[(this.w2WIYoDfxYW.Length - 1) -  ];

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int yN9IYZJ46gh() => 
            this.w2WIYoDfxYW.Length - 1;
    }
}

