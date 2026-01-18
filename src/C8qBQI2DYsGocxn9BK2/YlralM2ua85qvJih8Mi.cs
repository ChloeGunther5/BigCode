namespace C8qBQI2DYsGocxn9BK2
{
    using gqKJ9Yf4fisGTJ6nJtc;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using wnE9sZfciCHon8oRXZ9;

    [DefaultMember("Item")]
    internal class YlralM2ua85qvJih8Mi : EUh1iGfkJWVFMvsXfMd
    {
        private pa3Avm2oyFB53HOaTKI G96IeH41ZNs;
        private ArrayList VIyIexsng43;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public YlralM2ua85qvJih8Mi(EUh1iGfkJWVFMvsXfMd  ) : base( )
        {
            this.VIyIexsng43 = new ArrayList();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Im1IemnyCJ7()
        {
            this.G96IeH41ZNs.gfCIeQuIFYX = zYqIG0xpKMj(this.G96IeH41ZNs.gfCIeQuIFYX);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public short JT4Ie0Csndy(uint  ) => 
            (this.VIyIexsng43[0] as ODbwaq2wSuNEpKCx4mE).dykIe6pqy2R( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void nGJjFFTEQWl(IntPtr  )
        {
            IntPtr ptr = edHIGQ3eujh( , (int) base.OfeI3APY2d1.ecqI387y6MF);
            this.G96IeH41ZNs = (pa3Avm2oyFB53HOaTKI) Marshal.PtrToStructure(ptr, typeof(pa3Avm2oyFB53HOaTKI));
            this.Im1IemnyCJ7();
            IntPtr ptr2 = edHIGQ3eujh(ptr, Marshal.SizeOf(this.G96IeH41ZNs));
            for (int i = 0; i < this.G96IeH41ZNs.gfCIeQuIFYX; i++)
            {
                ODbwaq2wSuNEpKCx4mE me = new ODbwaq2wSuNEpKCx4mE(ptr2);
                this.VIyIexsng43.Add(me);
                ptr2 = edHIGQ3eujh(ptr2, me.Length);
            }
        }

        [DefaultMember("Item")]
        internal class ODbwaq2wSuNEpKCx4mE : umfSWof8Mwla1bdnFij
        {
            private QO4XdG2L8ne8KN2jd4H Fp4IeyaNbmT;
            private RNJcXQ29bFfsEfUTN3s YboIeudHllI;
            private Hashtable CSGIerd4mCQ = new Hashtable();

            [MethodImpl(MethodImplOptions.NoInlining)]
            public ODbwaq2wSuNEpKCx4mE(IntPtr  )
            {
                this.Fp4IeyaNbmT = (QO4XdG2L8ne8KN2jd4H) Marshal.PtrToStructure( , typeof(QO4XdG2L8ne8KN2jd4H));
                this.Fp4IeyaNbmT.dJaIeJ5jOBq = zYqIG0xpKMj(this.Fp4IeyaNbmT.dJaIeJ5jOBq);
                this.Fp4IeyaNbmT.nR3IezPbkBa = zYqIG0xpKMj(this.Fp4IeyaNbmT.nR3IezPbkBa);
                  = edHIGQ3eujh( , Marshal.SizeOf(this.Fp4IeyaNbmT));
                if (this.Fp4IeyaNbmT.nR3IezPbkBa != 1)
                {
                    throw new Exception("Second format of kerning subtable is not supported");
                }
                this.YboIeudHllI = (RNJcXQ29bFfsEfUTN3s) Marshal.PtrToStructure( , typeof(RNJcXQ29bFfsEfUTN3s));
                this.YboIeudHllI.sEHIbZFRiP2 = zYqIG0xpKMj(this.YboIeudHllI.sEHIbZFRiP2);
                this.YboIeudHllI.zPoIb2nibdo = zYqIG0xpKMj(this.YboIeudHllI.zPoIb2nibdo);
                this.YboIeudHllI.XseIbIkWthC = zYqIG0xpKMj(this.YboIeudHllI.XseIbIkWthC);
                this.YboIeudHllI.ymEIbgIcvoT = zYqIG0xpKMj(this.YboIeudHllI.ymEIbgIcvoT);
                  = edHIGQ3eujh( , Marshal.SizeOf(this.YboIeudHllI));
                for (int i = 0; i < this.YboIeudHllI.sEHIbZFRiP2; i++)
                {
                    aKlDA62p8Ig0vXXD0ur structure = (aKlDA62p8Ig0vXXD0ur) Marshal.PtrToStructure( , typeof(aKlDA62p8Ig0vXXD0ur));
                    this.CSGIerd4mCQ[H2CIGHJUaNU(structure.wqTIbViFYGS)] = PESIGPGgT4i(structure.sEcIbowTdHl);
                      = edHIGQ3eujh( , Marshal.SizeOf(structure));
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public short dykIe6pqy2R(uint  ) => 
                this.CSGIerd4mCQ.Contains( ) ? ((short) this.CSGIerd4mCQ[ ]) : ((short) 0);

            public int Length =>
                this.Fp4IeyaNbmT.dJaIeJ5jOBq;

            [StructLayout(LayoutKind.Sequential, Pack=1)]
            public struct aKlDA62p8Ig0vXXD0ur
            {
                public uint wqTIbViFYGS;
                public short sEcIbowTdHl;
            }

            [StructLayout(LayoutKind.Sequential, Pack=1)]
            public struct QO4XdG2L8ne8KN2jd4H
            {
                public ushort TonIecxSd7Z;
                public ushort dJaIeJ5jOBq;
                public ushort nR3IezPbkBa;
            }

            [StructLayout(LayoutKind.Sequential, Pack=1)]
            public struct RNJcXQ29bFfsEfUTN3s
            {
                public ushort sEHIbZFRiP2;
                public ushort zPoIb2nibdo;
                public ushort XseIbIkWthC;
                public ushort ymEIbgIcvoT;
            }
        }

        [StructLayout(LayoutKind.Sequential, Pack=1)]
        public struct pa3Avm2oyFB53HOaTKI
        {
            public ushort llUIefZpdnA;
            public ushort gfCIeQuIFYX;
        }
    }
}

