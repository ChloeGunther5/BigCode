namespace hbd0LbWHgPTX2D3wwZ3
{
    using DZmHi7az5nlAEDjLlv9;
    using System;
    using System.Runtime.CompilerServices;

    internal sealed class Krc04pWdVZCSetTDtdU
    {
        public static Krc04pWdVZCSetTDtdU jGeIxYwvSEj = new Krc04pWdVZCSetTDtdU(0x1069, 0x1000, 1);
        public static Krc04pWdVZCSetTDtdU YSAIxAx7vBU = new Krc04pWdVZCSetTDtdU(0x409, 0x400, 1);
        public static Krc04pWdVZCSetTDtdU ci2IxlkNdYU = new Krc04pWdVZCSetTDtdU(0x43, 0x40, 1);
        public static Krc04pWdVZCSetTDtdU mvXIxktHcfd = new Krc04pWdVZCSetTDtdU(0x13, 0x10, 1);
        public static Krc04pWdVZCSetTDtdU srGIx88Nd5y = new Krc04pWdVZCSetTDtdU(0x11d, 0x100, 0);
        public static Krc04pWdVZCSetTDtdU sfZIx5xWsY2 = new Krc04pWdVZCSetTDtdU(0x12d, 0x100, 1);
        public static Krc04pWdVZCSetTDtdU uwHIxnhyXVg = sfZIx5xWsY2;
        public static Krc04pWdVZCSetTDtdU sowIxXbp8G1 = ci2IxlkNdYU;
        private int[] M6aIxM0RX59;
        private int[] OfXIxiJuaRy;
        private CMEF2uahEur0c2LLqq4 huwIxSjTNqZ;
        private CMEF2uahEur0c2LLqq4 LJUIx7yO3xV;
        private readonly int XT0Ix4JDTjZ;
        private readonly int TIOIx19Lmwu;
        private readonly int EXHIxOdgF1J;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Krc04pWdVZCSetTDtdU(int  , int  , int  )
        {
            this.TIOIx19Lmwu =  ;
            this.XT0Ix4JDTjZ =  ;
            this.EXHIxOdgF1J =  ;
            this.M6aIxM0RX59 = new int[ ];
            this.OfXIxiJuaRy = new int[ ];
            int num = 1;
            for (int i = 0; i <  ; i++)
            {
                this.M6aIxM0RX59[i] = num;
                num = num << 1;
                if (num >=  )
                {
                    num = (num ^  ) & (  - 1);
                }
            }
            for (int j = 0; j < (  - 1); j++)
            {
                this.OfXIxiJuaRy[this.M6aIxM0RX59[j]] = j;
            }
            this.huwIxSjTNqZ = new CMEF2uahEur0c2LLqq4(this, new int[1]);
            this.LJUIx7yO3xV = new CMEF2uahEur0c2LLqq4(this, new int[] { 1 });
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int akTIHJmOtv0(int  )
        {
            if (  == 0)
            {
                throw new ArithmeticException();
            }
            return this.M6aIxM0RX59[(this.XT0Ix4JDTjZ - this.OfXIxiJuaRy[ ]) - 1];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int awdIxobJYJ6() => 
            this.EXHIxOdgF1J;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int Ed3IHzEn361(int  , int  ) => 
            ((  == 0) || (  == 0)) ? 0 : this.M6aIxM0RX59[(this.OfXIxiJuaRy[ ] + this.OfXIxiJuaRy[ ]) % (this.XT0Ix4JDTjZ - 1)];

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int EePIHcKqA4r(int  )
        {
            if (  == 0)
            {
                throw new ArgumentException();
            }
            return this.OfXIxiJuaRy[ ];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static int I8yIHuujMj4(int  , int  ) => 
              ^  ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CMEF2uahEur0c2LLqq4 lYWIxZapc74() => 
            this.huwIxSjTNqZ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int Ny0IHryAmJr(int  ) => 
            this.M6aIxM0RX59[ ];

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string ToString()
        {
            object[] objArray = new object[] { "GF(0x", this.TIOIx19Lmwu.ToString("X"), ',', this.XT0Ix4JDTjZ, ')' };
            return string.Concat(objArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CMEF2uahEur0c2LLqq4 tv0IxIVyEkA() => 
            this.LJUIx7yO3xV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CMEF2uahEur0c2LLqq4 VcTIHy1sfeZ(int  , int  )
        {
            if (  < 0)
            {
                throw new ArgumentException();
            }
            if (  == 0)
            {
                return this.huwIxSjTNqZ;
            }
            return new CMEF2uahEur0c2LLqq4(this, new int[] {   });
        }

        public int Size =>
            this.XT0Ix4JDTjZ;
    }
}

