namespace xl8wtC2F4CT3bGTNJon
{
    using gqKJ9Yf4fisGTJ6nJtc;
    using System;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using wnE9sZfciCHon8oRXZ9;

    internal class z5hU042aSui9xPquGHQ : EUh1iGfkJWVFMvsXfMd
    {
        private int xZQIWi96OQt;
        private ushort[] gEyIWSLBiLn;
        private ushort[] orHIW7tKBnZ;
        private short[] CHpIW4ryAFs;
        private ushort[] FuLIW1ChYx7;
        private ushort[] RGPIWOBY0dC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public z5hU042aSui9xPquGHQ(EUh1iGfkJWVFMvsXfMd  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void d43IWX00ryE(IntPtr  )
        {
            IntPtr ptr = edHIGQ3eujh( , (int) base.OfeI3APY2d1.ecqI387y6MF);
            VRT4h22JRPqOOY2yruJ structure = (VRT4h22JRPqOOY2yruJ) Marshal.PtrToStructure(ptr, typeof(VRT4h22JRPqOOY2yruJ));
            int num = zYqIG0xpKMj(structure.C53IWNTUQBj);
            IntPtr ptr2 = edHIGQ3eujh(ptr, Marshal.SizeOf(structure));
            for (int i = 0; i < num; i++)
            {
                nJcUWs2fnXqoXqvN4hL hl = (nJcUWs2fnXqoXqvN4hL) Marshal.PtrToStructure(ptr2, typeof(nJcUWs2fnXqoXqvN4hL));
                ptr2 = edHIGQ3eujh(ptr2, Marshal.SizeOf(hl));
                hl.SktIWLIVWR6 = zYqIG0xpKMj(hl.SktIWLIVWR6);
                hl.E4UIWTkH4sQ = zYqIG0xpKMj(hl.E4UIWTkH4sQ);
                hl.XNRIWsQwfkO = H2CIGHJUaNU(hl.XNRIWsQwfkO);
                if ((hl.SktIWLIVWR6 == 3) && (hl.E4UIWTkH4sQ == 1))
                {
                    IntPtr ptr3 = edHIGQ3eujh(ptr, (int) hl.XNRIWsQwfkO);
                    UPFMVw22RMEi8bMwoPR opr = (UPFMVw22RMEi8bMwoPR) Marshal.PtrToStructure(ptr3, typeof(UPFMVw22RMEi8bMwoPR));
                    opr.oq7IWtvwDOI = zYqIG0xpKMj(opr.oq7IWtvwDOI);
                    opr.HyPIWRL4s7O = zYqIG0xpKMj(opr.HyPIWRL4s7O);
                    opr.tAiIWCAPCBd = zYqIG0xpKMj(opr.tAiIWCAPCBd);
                    switch (opr.oq7IWtvwDOI)
                    {
                        case 0:
                            throw new Exception("TO DO: ByteEncoding cmap format not implemented");

                        case 2:
                            throw new Exception("TO DO: HighByteMapping cmap format not implemented");

                        case 4:
                        {
                            ptr3 = edHIGQ3eujh(ptr3, Marshal.SizeOf(opr));
                            i5TGxj2Ra1lUXOhakJx jx = (i5TGxj2Ra1lUXOhakJx) Marshal.PtrToStructure(ptr3, typeof(i5TGxj2Ra1lUXOhakJx));
                            jx.SHoIWjR2q9I = zYqIG0xpKMj(jx.SHoIWjR2q9I);
                            jx.BoPIWEkmaUM = zYqIG0xpKMj(jx.BoPIWEkmaUM);
                            jx.hvEIWUMTOIW = zYqIG0xpKMj(jx.hvEIWUMTOIW);
                            jx.RMrIW9DxlIe = zYqIG0xpKMj(jx.RMrIW9DxlIe);
                            this.xZQIWi96OQt = jx.SHoIWjR2q9I / 2;
                            short[] numArray = new short[this.xZQIWi96OQt];
                            ptr3 = edHIGQ3eujh(ptr3, Marshal.SizeOf(jx));
                            this.gEyIWSLBiLn = this.xKyIW5x8sba(ptr3, this.xZQIWi96OQt, numArray);
                            ptr3 = edHIGQ3eujh(ptr3, jx.SHoIWjR2q9I + 2);
                            this.orHIW7tKBnZ = this.xKyIW5x8sba(ptr3, this.xZQIWi96OQt, numArray);
                            ptr3 = edHIGQ3eujh(ptr3, jx.SHoIWjR2q9I);
                            this.CHpIW4ryAFs = this.DroIWn7qtmJ(ptr3, this.xZQIWi96OQt, numArray);
                            ptr3 = edHIGQ3eujh(ptr3, jx.SHoIWjR2q9I);
                            this.FuLIW1ChYx7 = this.xKyIW5x8sba(ptr3, this.xZQIWi96OQt, numArray);
                            numArray = null;
                            uint num3 = (uint) ((8 + (4 * this.xZQIWi96OQt)) * 2);
                            num3 = (base.KVfIGJZddQU() - num3) / 2;
                            ptr3 = edHIGQ3eujh(ptr3, jx.SHoIWjR2q9I);
                            this.RGPIWOBY0dC = this.xKyIW5x8sba(ptr3, (int) num3, new short[num3]);
                            numArray = null;
                            break;
                        }
                        case 6:
                            throw new Exception("TO DO: TrimmedTable cmap format not implemented");

                        default:
                            break;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private short[] DroIWn7qtmJ(IntPtr  , int  , short[]  )
        {
            short[] numArray = new short[ ];
            Marshal.Copy( ,  , 0,  );
            for (int i = 0; i <  ; i++)
            {
                numArray[i] = PESIGPGgT4i( [i]);
            }
            return numArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ushort tOAIWMA6ASW(ushort  )
        {
            ushort num = 0;
            int index = 0;
            while (true)
            {
                if (index < this.xZQIWi96OQt)
                {
                    if (this.gEyIWSLBiLn[index] <  )
                    {
                        index++;
                        continue;
                    }
                    if (this.orHIW7tKBnZ[index] <=  )
                    {
                        if (this.FuLIW1ChYx7[index] == 0)
                        {
                            num = (ushort) ((  + this.CHpIW4ryAFs[index]) % 0x10000);
                        }
                        else
                        {
                            int num3 = (ushort) (((this.FuLIW1ChYx7[index] / 2) + (  - this.orHIW7tKBnZ[index])) - (this.xZQIWi96OQt - index));
                            num = this.RGPIWOBY0dC[num3];
                        }
                    }
                }
                return num;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ushort[] xKyIW5x8sba(IntPtr  , int  , short[]  )
        {
            ushort[] numArray = new ushort[ ];
            Marshal.Copy( ,  , 0,  );
            for (int i = 0; i <  ; i++)
            {
                numArray[i] = zYqIG0xpKMj((ushort)  [i]);
            }
            return numArray;
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct i5TGxj2Ra1lUXOhakJx
        {
            [FieldOffset(0)]
            public ushort SHoIWjR2q9I;
            [FieldOffset(2)]
            public ushort BoPIWEkmaUM;
            [FieldOffset(4)]
            public ushort hvEIWUMTOIW;
            [FieldOffset(6)]
            public ushort RMrIW9DxlIe;
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct nJcUWs2fnXqoXqvN4hL
        {
            [FieldOffset(0)]
            public ushort SktIWLIVWR6;
            [FieldOffset(2)]
            public ushort E4UIWTkH4sQ;
            [FieldOffset(4)]
            public uint XNRIWsQwfkO;
        }

        public enum tYe7V42W3B2mUmtKYK0
        {
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct UPFMVw22RMEi8bMwoPR
        {
            [FieldOffset(0)]
            public ushort oq7IWtvwDOI;
            [FieldOffset(2)]
            public ushort HyPIWRL4s7O;
            [FieldOffset(4)]
            public ushort tAiIWCAPCBd;
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct VRT4h22JRPqOOY2yruJ
        {
            [FieldOffset(0)]
            public ushort QhLIWvirFrf;
            [FieldOffset(2)]
            public ushort C53IWNTUQBj;
        }
    }
}

