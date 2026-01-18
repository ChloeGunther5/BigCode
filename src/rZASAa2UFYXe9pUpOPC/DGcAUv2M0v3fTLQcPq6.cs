namespace rZASAa2UFYXe9pUpOPC
{
    using gqKJ9Yf4fisGTJ6nJtc;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using wnE9sZfciCHon8oRXZ9;

    [DefaultMember("Item")]
    internal class DGcAUv2M0v3fTLQcPq6 : EUh1iGfkJWVFMvsXfMd
    {
        private Jh2DVd2iefbXKMWoapn[] SWGIbATV35T;
        public ushort v02IblS8EYL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DGcAUv2M0v3fTLQcPq6(EUh1iGfkJWVFMvsXfMd  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void nGJjFFTEQWl(IntPtr  )
        {
            this.SWGIbATV35T = new Jh2DVd2iefbXKMWoapn[this.v02IblS8EYL];
            IntPtr ptr = edHIGQ3eujh( , (int) base.OfeI3APY2d1.ecqI387y6MF);
            for (int i = 0; i < this.v02IblS8EYL; i++)
            {
                this.SWGIbATV35T[i] = (Jh2DVd2iefbXKMWoapn) Marshal.PtrToStructure(ptr, typeof(Jh2DVd2iefbXKMWoapn));
                this.SWGIbATV35T[i].YFZIbkLD3WS = zYqIG0xpKMj(this.SWGIbATV35T[i].YFZIbkLD3WS);
                this.SWGIbATV35T[i].QrcIb8YLIAJ = PESIGPGgT4i(this.SWGIbATV35T[i].QrcIb8YLIAJ);
                ptr = edHIGQ3eujh(ptr, 4);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Jh2DVd2iefbXKMWoapn wvtIbp1aSu6(int  )
        {
            if (  >= this.SWGIbATV35T.Length)
            {
                  = 0;
            }
            return this.SWGIbATV35T[ ];
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct Jh2DVd2iefbXKMWoapn
        {
            [FieldOffset(0)]
            public ushort YFZIbkLD3WS;
            [FieldOffset(2)]
            public short QrcIb8YLIAJ;
        }
    }
}

