namespace mKNEVn2PEIZOdYcYye9
{
    using gqKJ9Yf4fisGTJ6nJtc;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;
    using wnE9sZfciCHon8oRXZ9;

    [DefaultMember("Item")]
    internal class ySVt1u26egcp7w3nmmd : EUh1iGfkJWVFMvsXfMd
    {
        private tRYZAQ2qWU83dp0b4if BB1IWZ6YL8s;
        private IntPtr QRFIW2RG9hx;
        private IntPtr WCKIWInZg8U;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ySVt1u26egcp7w3nmmd(EUh1iGfkJWVFMvsXfMd  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dHsI3conlBw()
        {
            this.BB1IWZ6YL8s.MPdIWg3rKNZ = zYqIG0xpKMj(this.BB1IWZ6YL8s.MPdIWg3rKNZ);
            this.BB1IWZ6YL8s.kOVIWVE3wsV = zYqIG0xpKMj(this.BB1IWZ6YL8s.kOVIWVE3wsV);
            this.BB1IWZ6YL8s.DUnIWoBEBW1 = zYqIG0xpKMj(this.BB1IWZ6YL8s.DUnIWoBEBW1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string hmCI3Joj4EH(fy7jiR2Ajx1khGVPfWw  )
        {
            IntPtr ptr = this.QRFIW2RG9hx;
            for (int i = 0; i < this.BB1IWZ6YL8s.kOVIWVE3wsV; i++)
            {
                kWva1M20pA4CVRITd7E structure = (kWva1M20pA4CVRITd7E) Marshal.PtrToStructure(ptr, typeof(kWva1M20pA4CVRITd7E));
                ptr = edHIGQ3eujh(ptr, Marshal.SizeOf(structure));
                structure.l2NIWpNA4m7 = zYqIG0xpKMj(structure.l2NIWpNA4m7);
                structure.lOnIWYHvCVe = zYqIG0xpKMj(structure.lOnIWYHvCVe);
                structure.fogIWAAMo0w = zYqIG0xpKMj(structure.fogIWAAMo0w);
                structure.OALIWlvXBkB = zYqIG0xpKMj(structure.OALIWlvXBkB);
                structure.yngIWkCW6cx = zYqIG0xpKMj(structure.yngIWkCW6cx);
                structure.pWoIW8MmC4t = zYqIG0xpKMj(structure.pWoIW8MmC4t);
                if ((((structure.l2NIWpNA4m7 == 3) && (structure.lOnIWYHvCVe == 1)) || (structure.l2NIWpNA4m7 == 0)) && (((fy7jiR2Ajx1khGVPfWw) structure.OALIWlvXBkB) ==  ))
                {
                    byte[] destination = new byte[structure.yngIWkCW6cx];
                    Marshal.Copy(edHIGQ3eujh(this.WCKIWInZg8U, structure.pWoIW8MmC4t), destination, 0, destination.Length);
                    return Encoding.GetEncoding(0x4b1).GetString(destination);
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void nGJjFFTEQWl(IntPtr  )
        {
            IntPtr ptr = edHIGQ3eujh( , (int) base.OfeI3APY2d1.ecqI387y6MF);
            this.BB1IWZ6YL8s = (tRYZAQ2qWU83dp0b4if) Marshal.PtrToStructure(ptr, typeof(tRYZAQ2qWU83dp0b4if));
            this.dHsI3conlBw();
            this.QRFIW2RG9hx = edHIGQ3eujh(ptr, Marshal.SizeOf(this.BB1IWZ6YL8s));
            this.WCKIWInZg8U = edHIGQ3eujh(ptr, this.BB1IWZ6YL8s.DUnIWoBEBW1);
        }

        public enum fy7jiR2Ajx1khGVPfWw
        {
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct kWva1M20pA4CVRITd7E
        {
            [FieldOffset(0)]
            public ushort l2NIWpNA4m7;
            [FieldOffset(2)]
            public ushort lOnIWYHvCVe;
            [FieldOffset(4)]
            public ushort fogIWAAMo0w;
            [FieldOffset(6)]
            public ushort OALIWlvXBkB;
            [FieldOffset(8)]
            public ushort yngIWkCW6cx;
            [FieldOffset(10)]
            public ushort pWoIW8MmC4t;
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct tRYZAQ2qWU83dp0b4if
        {
            [FieldOffset(0)]
            public ushort MPdIWg3rKNZ;
            [FieldOffset(2)]
            public ushort kOVIWVE3wsV;
            [FieldOffset(4)]
            public ushort DUnIWoBEBW1;
        }
    }
}

