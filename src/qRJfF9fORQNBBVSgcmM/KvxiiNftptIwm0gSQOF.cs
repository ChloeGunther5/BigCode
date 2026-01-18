namespace qRJfF9fORQNBBVSgcmM
{
    using GMgt4Jfg2wvkGqNcpHK;
    using gqKJ9Yf4fisGTJ6nJtc;
    using IQbmht2t0gioqtv3bMj;
    using mKNEVn2PEIZOdYcYye9;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    [DefaultMember("Item")]
    internal class KvxiiNftptIwm0gSQOF : umfSWof8Mwla1bdnFij, IDisposable
    {
        private ArrayList WtSI3OOwUkF;
        private IntPtr JsVI3vWlCSW;
        private A3chhgf1DmRn4EoHlcu RmgI3NDOvgB;
        private uint ippI3LhPbCl;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public KvxiiNftptIwm0gSQOF(Font  )
        {
            Bitmap image = new Bitmap(1, 1);
            this.JsVI3vWlCSW = IntPtr.Zero;
            this.WtSI3OOwUkF = new ArrayList();
            using (Graphics graphics = Graphics.FromImage(image))
            {
                IntPtr hdc = graphics.GetHdc();
                NpFI3nqIvZJ(hdc,  .ToHfont());
                try
                {
                    this.RmgI3NDOvgB = (A3chhgf1DmRn4EoHlcu) 0x66637474;
                    this.ippI3LhPbCl = xb9I3MmHUlb(hdc, (uint) this.RmgI3NDOvgB, 0, IntPtr.Zero, 0);
                    if (this.ippI3LhPbCl == uint.MaxValue)
                    {
                        this.RmgI3NDOvgB = (A3chhgf1DmRn4EoHlcu) 0;
                        this.ippI3LhPbCl = xb9I3MmHUlb(hdc, (uint) this.RmgI3NDOvgB, 0, IntPtr.Zero, 0);
                    }
                    this.JsVI3vWlCSW = Marshal.AllocHGlobal((int) this.ippI3LhPbCl);
                    xb9I3MmHUlb(hdc, (uint) this.RmgI3NDOvgB, 0, this.JsVI3vWlCSW, this.ippI3LhPbCl);
                    if (this.RmgI3NDOvgB == ((A3chhgf1DmRn4EoHlcu) 0))
                    {
                        this.WtSI3OOwUkF.Add(new zy2u1s2CEikIeA49DXs(this.JsVI3vWlCSW, this.JsVI3vWlCSW, (zy2u1s2CEikIeA49DXs.PyQr8r2hrgkdLPpa35d) 2));
                    }
                    else
                    {
                        ENqpC3fYRA2YvxswA2F structure = (ENqpC3fYRA2YvxswA2F) Marshal.PtrToStructure(this.JsVI3vWlCSW, typeof(ENqpC3fYRA2YvxswA2F));
                        structure.vFdI3sGY3Un = H2CIGHJUaNU(structure.vFdI3sGY3Un);
                        structure.IxII3tP9bBg = H2CIGHJUaNU(structure.IxII3tP9bBg);
                        IntPtr ptr = edHIGQ3eujh(this.JsVI3vWlCSW, Marshal.SizeOf(structure));
                        for (int i = 0; i < structure.IxII3tP9bBg; i++)
                        {
                            uint num2 = H2CIGHJUaNU((uint) Marshal.ReadInt32(ptr, i * 4));
                            IntPtr ptr4 = edHIGQ3eujh(this.JsVI3vWlCSW, (int) num2);
                            this.WtSI3OOwUkF.Add(new zy2u1s2CEikIeA49DXs(this.JsVI3vWlCSW, ptr4, (zy2u1s2CEikIeA49DXs.PyQr8r2hrgkdLPpa35d) 2));
                        }
                    }
                }
                finally
                {
                    IntPtr ptr2;
                    pdNI3XK2BDp(ptr2);
                    graphics.ReleaseHdc(hdc);
                    image.Dispose();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            if (this.JsVI3vWlCSW != IntPtr.Zero)
            {
                Marshal.FreeHGlobal(this.JsVI3vWlCSW);
            }
            this.JsVI3vWlCSW = IntPtr.Zero;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public zy2u1s2CEikIeA49DXs FqwI34iEWwj(Font  )
        {
            zy2u1s2CEikIeA49DXs xs2;
            using (IEnumerator enumerator = this.WtSI3OOwUkF.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        zy2u1s2CEikIeA49DXs current = (zy2u1s2CEikIeA49DXs) enumerator.Current;
                        ySVt1u26egcp7w3nmmd vtuegcpwnmmd = current.S3fIwdO4Ya4();
                        if (vtuegcpwnmmd.hmCI3Joj4EH((ySVt1u26egcp7w3nmmd.fy7jiR2Ajx1khGVPfWw) 1) !=  .Name)
                        {
                            continue;
                        }
                        xs2 = current;
                    }
                    else
                    {
                        return (zy2u1s2CEikIeA49DXs) this.WtSI3OOwUkF[0];
                    }
                    break;
                }
            }
            return xs2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public IList lAhI3SnOME3() => 
            this.WtSI3OOwUkF;

        [DllImport("Gdi32.dll", EntryPoint="SelectObject")]
        private static extern IntPtr NpFI3nqIvZJ(IntPtr  , IntPtr  );
        [DllImport("Gdi32.dll", EntryPoint="DeleteObject")]
        private static extern IntPtr pdNI3XK2BDp(IntPtr  );
        [DllImport("Gdi32.dll", EntryPoint="GetFontData", CharSet=CharSet.Auto)]
        private static extern uint xb9I3MmHUlb(IntPtr  , uint  , uint  , [In, Out] IntPtr  , uint  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal byte[] xwYI3iaaCqR()
        {
            byte[] destination = new byte[this.ippI3LhPbCl];
            Marshal.Copy(this.JsVI3vWlCSW, destination, 0, (int) this.ippI3LhPbCl);
            return destination;
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct ENqpC3fYRA2YvxswA2F
        {
            [FieldOffset(0)]
            public uint QcBI3ThRhOj;
            [FieldOffset(4)]
            public uint vFdI3sGY3Un;
            [FieldOffset(8)]
            public uint IxII3tP9bBg;
        }
    }
}

