namespace riwF6PRsJPFgs5e6FOj
{
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    internal static class dA3kah2zDOSA6ZAW4TX
    {
        [DllImport("Gdi32.dll", EntryPoint="GetGlyphOutline")]
        private static extern uint DEAIhivLJFZ(IntPtr  , uint  , uint  , out ckLiUARP3WGaP4eYiYV  , uint  , IntPtr  , ref fg9xejRdVD7i2Y49g2v  );
        [DllImport("Gdi32.dll", EntryPoint="SelectObject", SetLastError=true, ExactSpelling=true)]
        private static extern IntPtr uTfIhSyAqPv(IntPtr  , IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static hbnESmR0fHig5Ray3qk[] wxvIh7I05NO(Font  , string  )
        {
            List<hbnESmR0fHig5Ray3qk> list = new List<hbnESmR0fHig5Ray3qk>();
            ckLiUARP3WGaP4eYiYV iyv = new ckLiUARP3WGaP4eYiYV();
            fg9xejRdVD7i2Y49g2v dvdiygv = new fg9xejRdVD7i2Y49g2v {
                hr9IhOv0YXP = { OimIh1x2pHw = 1 },
                rmoIhvB7EeJ = { OimIh1x2pHw = 0 },
                QEgIhN1EMVe = { OimIh1x2pHw = 0 },
                gVhIhLDkk1E = { OimIh1x2pHw = 1 }
            };
            short num = 0;
            using (Bitmap bitmap = new Bitmap(1, 1))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    IntPtr hdc = graphics.GetHdc();
                    uTfIhSyAqPv(hdc,  .ToHfont());
                    string str =  ;
                    int num20 = 0;
                    while (true)
                    {
                        if (num20 >= str.Length)
                        {
                            graphics.ReleaseHdc(hdc);
                            break;
                        }
                        char ch = str[num20];
                        int cb = (int) DEAIhivLJFZ(hdc, ch, 2, out iyv, 0, IntPtr.Zero, ref dvdiygv);
                        IntPtr ptr2 = Marshal.AllocHGlobal(cb);
                        try
                        {
                            uint num3 = DEAIhivLJFZ(hdc, ch, 2, out iyv, (uint) cb, ptr2, ref dvdiygv);
                            if (num3 <= 0)
                            {
                                throw new Exception("Could not retrieve glyph (GDI Error: 0x" + num3.ToString("X") + ")");
                            }
                            int num4 = Marshal.SizeOf(typeof(qv34qlRAvTmpxbpYWYg));
                            int num5 = Marshal.SizeOf(typeof(Q2YSO6RqV0D9hwqmtAQ));
                            int num6 = Marshal.SizeOf(typeof(KxfVq8R6vS8RSIB2BA7));
                            int num7 = 0;
                            while (true)
                            {
                                if (num7 >= cb)
                                {
                                    num = (short) (num + ((short) (iyv.f8ZIhCxhB2q + iyv.ODXIhEld8tU.WZBIhTg4hUr)));
                                    break;
                                }
                                qv34qlRAvTmpxbpYWYg yg = (qv34qlRAvTmpxbpYWYg) Marshal.PtrToStructure(new IntPtr(ptr2.ToInt32() + num7), typeof(qv34qlRAvTmpxbpYWYg));
                                int num8 = yg.QInIhe6oAOt.zrPIhthw0Um.OimIh1x2pHw;
                                int num9 = -yg.QInIhe6oAOt.MqfIhRBTTRh.OimIh1x2pHw;
                                int num10 = num7 + yg.kfJIh3wlEvc;
                                num7 += num4;
                                PointF tf = new PointF((float) (num + num8), (float) num9);
                                while (num7 < num10)
                                {
                                    Q2YSO6RqV0D9hwqmtAQ taq = (Q2YSO6RqV0D9hwqmtAQ) Marshal.PtrToStructure(new IntPtr(ptr2.ToInt32() + num7), typeof(Q2YSO6RqV0D9hwqmtAQ));
                                    num7 += num5;
                                    KxfVq8R6vS8RSIB2BA7[] vsrsibbaArray = new KxfVq8R6vS8RSIB2BA7[taq.JsDIhwXm4Gp];
                                    int index = 0;
                                    while (true)
                                    {
                                        if (index >= taq.JsDIhwXm4Gp)
                                        {
                                            if (taq.agIIhbfImkD == 1)
                                            {
                                                for (int i = 0; i < taq.JsDIhwXm4Gp; i++)
                                                {
                                                    short num13 = vsrsibbaArray[i].zrPIhthw0Um.OimIh1x2pHw;
                                                    short num14 = -vsrsibbaArray[i].MqfIhRBTTRh.OimIh1x2pHw;
                                                    PointF tf2 = new PointF((float) (num + num13), (float) num14);
                                                    list.Add(new hbnESmR0fHig5Ray3qk(false, tf, tf2, tf2));
                                                    tf = tf2;
                                                }
                                            }
                                            else
                                            {
                                                for (int i = 0; i < (taq.JsDIhwXm4Gp - 1); i++)
                                                {
                                                    short num18;
                                                    short num19;
                                                    KxfVq8R6vS8RSIB2BA7 vsrsibba = vsrsibbaArray[i];
                                                    KxfVq8R6vS8RSIB2BA7 vsrsibba2 = vsrsibbaArray[i + 1];
                                                    short num16 = vsrsibba.zrPIhthw0Um.OimIh1x2pHw;
                                                    short num17 = -vsrsibba.MqfIhRBTTRh.OimIh1x2pHw;
                                                    if (i < (taq.JsDIhwXm4Gp - 2))
                                                    {
                                                        num18 = (short) ((vsrsibba.zrPIhthw0Um.OimIh1x2pHw + vsrsibba2.zrPIhthw0Um.OimIh1x2pHw) / 2);
                                                        num19 = (short) -((vsrsibba.MqfIhRBTTRh.OimIh1x2pHw + vsrsibba2.MqfIhRBTTRh.OimIh1x2pHw) / 2);
                                                    }
                                                    else
                                                    {
                                                        num18 = vsrsibba2.zrPIhthw0Um.OimIh1x2pHw;
                                                        num19 = -vsrsibba2.MqfIhRBTTRh.OimIh1x2pHw;
                                                    }
                                                    PointF tf3 = new PointF((float) (num + num18), (float) num19);
                                                    PointF tf4 = new PointF((float) (num + num16), (float) num17);
                                                    list.Add(new hbnESmR0fHig5Ray3qk(true, tf, tf4, tf3));
                                                    tf = tf3;
                                                }
                                            }
                                            break;
                                        }
                                        vsrsibbaArray[index] = (KxfVq8R6vS8RSIB2BA7) Marshal.PtrToStructure(new IntPtr(ptr2.ToInt32() + num7), typeof(KxfVq8R6vS8RSIB2BA7));
                                        num7 += num6;
                                        index++;
                                    }
                                }
                            }
                        }
                        finally
                        {
                            Marshal.FreeHGlobal(ptr2);
                        }
                        num20++;
                    }
                }
            }
            return list.ToArray();
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct ckLiUARP3WGaP4eYiYV
        {
            public int f8ZIhCxhB2q;
            public int SvIIhjEvqqE;
            [MarshalAs(UnmanagedType.Struct)]
            public dA3kah2zDOSA6ZAW4TX.Jf2h1pRHyZoGbgAWWPY ODXIhEld8tU;
            [MarshalAs(UnmanagedType.Struct)]
            public dA3kah2zDOSA6ZAW4TX.KxfVq8R6vS8RSIB2BA7 XKAIhU3kGKl;
            public short KX8Ih9QEMUA;
            public short lCyIhGv46qU;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct fg9xejRdVD7i2Y49g2v
        {
            [MarshalAs(UnmanagedType.Struct)]
            public dA3kah2zDOSA6ZAW4TX.YXqRDlRxiXB8KohOnuM hr9IhOv0YXP;
            [MarshalAs(UnmanagedType.Struct)]
            public dA3kah2zDOSA6ZAW4TX.YXqRDlRxiXB8KohOnuM rmoIhvB7EeJ;
            [MarshalAs(UnmanagedType.Struct)]
            public dA3kah2zDOSA6ZAW4TX.YXqRDlRxiXB8KohOnuM QEgIhN1EMVe;
            [MarshalAs(UnmanagedType.Struct)]
            public dA3kah2zDOSA6ZAW4TX.YXqRDlRxiXB8KohOnuM gVhIhLDkk1E;
        }

        public class hbnESmR0fHig5Ray3qk
        {
            public bool YJiIhhOx8fS;
            public PointF NmnIhFf17dB;
            public PointF ueLIhDbteLf;
            public PointF PhjIhqLtsO6;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public hbnESmR0fHig5Ray3qk(bool  , PointF  , PointF  , PointF  )
            {
                this.YJiIhhOx8fS =  ;
                this.NmnIhFf17dB =  ;
                this.ueLIhDbteLf =  ;
                this.PhjIhqLtsO6 =  ;
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct Jf2h1pRHyZoGbgAWWPY
        {
            public int WZBIhTg4hUr;
            public int mLeIhsp37U3;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KxfVq8R6vS8RSIB2BA7
        {
            [MarshalAs(UnmanagedType.Struct)]
            public dA3kah2zDOSA6ZAW4TX.YXqRDlRxiXB8KohOnuM zrPIhthw0Um;
            [MarshalAs(UnmanagedType.Struct)]
            public dA3kah2zDOSA6ZAW4TX.YXqRDlRxiXB8KohOnuM MqfIhRBTTRh;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct Q2YSO6RqV0D9hwqmtAQ
        {
            public short agIIhbfImkD;
            public short JsDIhwXm4Gp;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct qv34qlRAvTmpxbpYWYg
        {
            public int kfJIh3wlEvc;
            public int EfGIhWGg78v;
            public dA3kah2zDOSA6ZAW4TX.KxfVq8R6vS8RSIB2BA7 QInIhe6oAOt;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct YXqRDlRxiXB8KohOnuM
        {
            public short U0dIh46g0w1;
            public short OimIh1x2pHw;
        }
    }
}

