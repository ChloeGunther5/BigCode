namespace Li0JGW2y0S78o6YYy2f
{
    using Ag3ECcfz024aU7ijnrx;
    using gqKJ9Yf4fisGTJ6nJtc;
    using System;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using wnE9sZfciCHon8oRXZ9;

    internal class fIq7KT2G3gTlrN86LDI : EUh1iGfkJWVFMvsXfMd
    {
        private ushort[] Qt9IWbkEv9U;
        private uint[] XXNIWw8ACxj;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public fIq7KT2G3gTlrN86LDI(EUh1iGfkJWVFMvsXfMd  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void C2vIWGuQ43a(IntPtr  , aPZ3nOfhvTGv4MsoZpa  )
        {
            int num;
            IntPtr source = edHIGQ3eujh( , (int) base.OfeI3APY2d1.ecqI387y6MF);
            switch ( .OVyI3jITpIf())
            {
                case ((aPZ3nOfhvTGv4MsoZpa.sFYUg02xjMBwyYb9jES) 0):
                {
                    num = (int) (base.OfeI3APY2d1.ObXI35y3Xik / 2);
                    short[] destination = new short[num];
                    Marshal.Copy(source, destination, 0, num);
                    this.Qt9IWbkEv9U = new ushort[num];
                    for (int i = 0; i < num; i++)
                    {
                        this.Qt9IWbkEv9U[i] = zYqIG0xpKMj((ushort) destination[i]);
                    }
                    destination = null;
                    return;
                }
                case ((aPZ3nOfhvTGv4MsoZpa.sFYUg02xjMBwyYb9jES) 1):
                {
                    num = (int) (base.OfeI3APY2d1.ObXI35y3Xik / 4);
                    int[] destination = new int[num];
                    Marshal.Copy(source, destination, 0, num);
                    this.XXNIWw8ACxj = new uint[num];
                    for (int i = 0; i < num; i++)
                    {
                        this.XXNIWw8ACxj[i] = H2CIGHJUaNU((uint) destination[i]);
                    }
                    destination = null;
                    return;
                }
            }
            throw new Exception("Unsupported Index to Location format");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ushort qoTIW3H9YFE(ushort  , aPZ3nOfhvTGv4MsoZpa  , out uint  )
        {
              = 0;
            ushort num = 0;
            switch ( .OVyI3jITpIf())
            {
                case ((aPZ3nOfhvTGv4MsoZpa.sFYUg02xjMBwyYb9jES) 0):
                      = (uint) (2 * this.Qt9IWbkEv9U[ ]);
                    num = (ushort) (2 * (this.Qt9IWbkEv9U[  + 1] - this.Qt9IWbkEv9U[ ]));
                    break;

                case ((aPZ3nOfhvTGv4MsoZpa.sFYUg02xjMBwyYb9jES) 1):
                      = this.XXNIWw8ACxj[ ];
                    num = (ushort) (this.XXNIWw8ACxj[  + 1] - this.XXNIWw8ACxj[ ]);
                    break;

                default:
                    break;
            }
            return num;
        }

        internal ushort[] Short =>
            this.Qt9IWbkEv9U;

        internal uint[] Long =>
            this.XXNIWw8ACxj;
    }
}

