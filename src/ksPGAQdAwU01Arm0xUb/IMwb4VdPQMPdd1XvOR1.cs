namespace ksPGAQdAwU01Arm0xUb
{
    using BvhK1nP5wGFNfbTyi6x;
    using CMdOsNAH0iithXYlDHs;
    using eDkmJ2AqoIBHL9kXQ1o;
    using FastReport;
    using FastReport.Table;
    using FastReport.Utils;
    using kEUBsQGmxeV7HQxOXVZ;
    using OPY2nPJf5U9Ht5vxIXu;
    using R5qM3URhxtB6d8NEXgu;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;
    using System.Windows.Forms;
    using SZWkQRAPI5ytg7sENgd;
    using U6KO41RFWkMhjknj31R;
    using UDVCqqf7l4GPQkmaFZk;

    internal class IMwb4VdPQMPdd1XvOR1 : IDisposable
    {
        private Font dkTEfxOTLY = new Font("Arial", 1f);
        private List<F2sCl6Pmk3QkymV57UT> dMGEQy0nfR = new List<F2sCl6Pmk3QkymV57UT>();
        private List<C418fcGle5B61VhHYFl> VNeEdMsQW0 = new List<C418fcGle5B61VhHYFl>();
        private IaoJJkRYt4OMtNCJH9Z RouE6gRA04 = new IaoJJkRYt4OMtNCJH9Z();
        private IaoJJkRYt4OMtNCJH9Z vT9EBObbII = new IaoJJkRYt4OMtNCJH9Z();
        private List<KPFhLwRam8KBVMXLOqs> cylEyHg96d = new List<KPFhLwRam8KBVMXLOqs>();
        private int ocsEuC1wcB;
        private int Ta6ErPi6M4;
        private float QqBEcBLSaX = 0f;
        private float R7lEJFmnJF = 0f;
        private float gYbEzVQCU2 = 99999f;
        private float cn4UZqfFPW = 99999f;
        private int[] c3LU2DJ5Sm;
        private float WvRUIMcq2L = 0f;
        private bool jKcUgxHGy8;
        private float YxtUVqMgen = 0.5f;
        private bool nF3UoafqDI = false;
        private bool zQaUpvUEGA = true;
        private bool RTUUYf3V8Z = false;
        private bool iRkUAb8ZSv = false;
        private bool JVZUlLa7el = false;
        private float te9UksE0rR = 0f;
        private bool jKHU8SC7xo = true;
        private bool D0vU5OZCyw = true;
        private bool mRBUnVkHA1 = false;
        private bool dsGUXer2Ly = true;
        private List<string> mURUMZl64c = new List<string>();
        private bool R1lUiaJ9hy;
        private FastReport.Report nMyUSITQ9n;
        private MyRes Ax5U7TaJ93 = new MyRes("Export,Misc");
        private KPFhLwRam8KBVMXLOqs SjdU4iH73F;
        private float cNyU1hlGLl = 1f;
        private bool kKRUOnVgvo = Config.FullTrust;
        private bool vf9UvEmILe = false;
        private System.Drawing.Imaging.ImageFormat iEhUNTW6FT = System.Drawing.Imaging.ImageFormat.Png;
        private int dscULBPPcH = 100;
        private bool t1hUTpP11F = false;
        private bool iMHUsolj48 = false;
        private bool pXBUt6542Q = false;
        private IDictionary F7DURcLvvD = new Dictionary<string, MemoryStream>();
        private string pRoUCguW2d = "exact";
        private bool UB4Uj953Py = false;
        private bool t8kUE7STfc = true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a4SjppM9bF(Graphics  , ReportComponentBase  )
        {
            using (GraphicCache cache = new GraphicCache())
            {
                if (  is TextObjectBase)
                {
                     .Clear(Color.White);
                }
                float num = ( .Width >= 0f) ?  .AbsLeft : ( .AbsLeft +  .Width);
                float num2 = ( .Height >= 0f) ?  .AbsTop : ( .AbsTop +  .Height);
                if (!this.iMHUsolj48)
                {
                     .TranslateTransform(-num * this.cNyU1hlGLl, -num2 * this.cNyU1hlGLl);
                }
                else
                {
                    float num3 = (( .Border.Lines & BorderLines.Left) != BorderLines.None) ?  .Border.LeftLine.Width : 0f;
                    float num4 = (( .Border.Lines & BorderLines.Top) != BorderLines.None) ?  .Border.TopLine.Width : 0f;
                     .TranslateTransform((-num - num3) * this.cNyU1hlGLl, (-num2 - num4) * this.cNyU1hlGLl);
                }
                BorderLines lines =  .Border.Lines;
                 .Border.Lines = BorderLines.None;
                 .Draw(new FRPaintEventArgs( , this.cNyU1hlGLl, this.cNyU1hlGLl, cache));
                 .Border.Lines = lines;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float AAAjTeV9yl(int  ) => 
            (  >= this.cylEyHg96d.Count) ? 0f : this.cylEyHg96d[ ].BottomMargin;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool aHaCKEWoYN(ReportComponentBase  ) => 
            (  is TextObject) && ((((  as TextObject).Angle == 0) || !this.nF3UoafqDI) && (((  as TextObject).FontWidthRatio == 1f) && !(  as TextObject).TextOutline.Enabled));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool aUbE1VnYvl() => 
            this.iRkUAb8ZSv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool awijkkEoQf(ReportComponentBase  ) => 
            (( .AbsLeft +  .Width) >= 0f) && ((( .AbsTop +  .Height) >= 0f) && (( .AbsLeft <= ((this.SjdU4iH73F.Width / this.cNyU1hlGLl) * Units.Millimeters)) && ( .AbsTop <= ((this.SjdU4iH73F.Height / this.cNyU1hlGLl) * Units.Millimeters))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void BxFEt1udJA(bool  )
        {
            this.JVZUlLa7el =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool ccaCaiLrtN(ReportComponentBase  ) => 
            (  is LineObject) && (( .Width == 0f) || ( .Height == 0f));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float chXjzpn5Dg() => 
            this.vT9EBObbII.d80IHLngNms();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.dkTEfxOTLY.Dispose();
            this.dkTEfxOTLY = null;
            this.Fdsj24Fems();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dn5E5wQpQW(float  )
        {
            this.RouE6gRA04.OqdIH9f8Ffv( );
            this.vT9EBObbII.OqdIH9f8Ffv( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int dspEoEZIk2() => 
            this.cylEyHg96d.Count;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dw2CdZHKjD(F2sCl6Pmk3QkymV57UT  , F2sCl6Pmk3QkymV57UT  , int  , int  , BorderLines  )
        {
            if ((  ==  ) && (((  &  .Style.Border.Lines) == BorderLines.None) && ((  &  .Style.Border.Lines) != BorderLines.None)))
            {
                C418fcGle5B61VhHYFl fl = new C418fcGle5B61VhHYFl();
                fl.ecHg2ba51Vx( .Style);
                fl.Border.Lines =  .Style.Border.Lines |  ;
                if (  == BorderLines.Bottom)
                {
                    fl.Border.BottomLine =  .Style.Border.BottomLine;
                }
                else if (  == BorderLines.Top)
                {
                    fl.Border.TopLine =  .Style.Border.TopLine;
                }
                else if (  == BorderLines.Left)
                {
                    fl.Border.LeftLine =  .Style.Border.LeftLine;
                }
                else if (  == BorderLines.Right)
                {
                    fl.Border.RightLine =  .Style.Border.RightLine;
                }
                 .f8H2Ce012ZE(this.h8dCF8FHEB(fl));
                 .Style = this.VNeEdMsQW0[ .H8C2CWsRuQF()];
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void E8XELO11wh(bool  )
        {
            this.RTUUYf3V8Z =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ehwjYc6PwU(ReportComponentBase  )
        {
            F2sCl6Pmk3QkymV57UT mvut;
            if (!this.awijkkEoQf( ))
            {
                return;
            }
            else
            {
                mvut = new F2sCl6Pmk3QkymV57UT();
                Padding padding = new Padding();
                if (  is TextObject)
                {
                    padding = (  as TextObject).Padding;
                    Padding padding2 = new Padding();
                    (  as TextObject).Padding = padding2;
                }
                mvut.f8H2Ce012ZE(this.sTuCDZkCJd( ));
                if (  is TextObject)
                {
                    (  as TextObject).Padding = padding;
                }
                if (mvut.H8C2CWsRuQF() != -1)
                {
                    mvut.Style = this.VNeEdMsQW0[mvut.H8C2CWsRuQF()];
                }
                mvut.Nnh2Ch9hgS8(false);
                this.KKNCyVFWYy( , ref mvut);
                mvut.KeJ2j2QinyU(new MemoryStream());
                using (Bitmap bitmap = new Bitmap(1, 1))
                {
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        IntPtr hdc = graphics.GetHdc();
                        try
                        {
                            mvut.Metafile = new Metafile(mvut.mYu2jZYknf1(), hdc, new Rectangle(new Point(0, 0), this.jxojodRIn7(mvut,  )), MetafileFrameUnit.Pixel);
                        }
                        finally
                        {
                            graphics.ReleaseHdc(hdc);
                        }
                    }
                }
            }
            using (Graphics graphics2 = Graphics.FromImage(mvut.Metafile))
            {
                this.a4SjppM9bF(graphics2,  );
            }
            mvut.mYu2jZYknf1().Position = 0L;
            this.Xn0jMeLlQ5(mvut);
            this.HZJj8Lvq6Z( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<string> EPgj5DE24h(TextObject  )
        {
            float num = 96f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X());
            List<string> list = new List<string>();
            LbnWiWAdQpt6TdTApct apct = new LbnWiWAdQpt6TdTApct();
            using (Bitmap bitmap = new Bitmap(1, 1))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    using (Font font = new Font( .Font.Name,  .Font.Size * num,  .Font.Style))
                    {
                        int height = font.Height;
                        int num5 = font.Height / 4;
                        apct.lZo29RtDVMs( .Text, graphics, font,  .Width -  .Padding.Horizontal,  .Height -  .Padding.Vertical,  .HorzAlign,  .LineHeight,  .ForceJustify,  .RightToLeft,  .WordWrap,  .Trimming);
                        float num4 = 0f;
                        StringBuilder builder = new StringBuilder(0x100);
                        foreach (HQ1pYlA6f9tswgLsWVC swvc in apct.jhh29jIyF6I())
                        {
                            foreach (pY2SJNAAsjmeIPdQYqM qm in swvc.N7K29biPB52())
                            {
                                if (!qm.xJA290GjDmr)
                                {
                                    break;
                                }
                                float num3 = qm.L0o29KXAy72 + 1f;
                                if (num4 == 0f)
                                {
                                    num4 = num3;
                                }
                                if (num3 != num4)
                                {
                                    list.Add(builder.ToString());
                                    builder.Length = 0;
                                    num4 = num3;
                                }
                                builder.Append(qm.pli29DNN7Ye).Append(' ');
                            }
                        }
                        list.Add(builder.ToString());
                    }
                }
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float Euoj4Mi808(int  ) => 
            (  >= this.cylEyHg96d.Count) ? 0f : this.cylEyHg96d[ ].Width;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Fdsj24Fems()
        {
            foreach (KeyValuePair<string, MemoryStream> pair in (Dictionary<string, MemoryStream>) this.F7DURcLvvD)
            {
                pair.Value.Dispose();
            }
            this.F7DURcLvvD.Clear();
            this.dMGEQy0nfR.Clear();
            this.RouE6gRA04.o8uIHNUnvqi();
            this.vT9EBObbII.o8uIHNUnvqi();
            this.cylEyHg96d.Clear();
            foreach (C418fcGle5B61VhHYFl fl in this.Styles)
            {
                if (!fl.Font.Equals(FNF0rwJJ4ldsuMELpeu.zbAISGfteaM()))
                {
                    fl.Font.Dispose();
                    fl.Font = null;
                }
            }
            this.VNeEdMsQW0.Clear();
            this.mURUMZl64c.Clear();
            this.WvRUIMcq2L = 0f;
            this.t8kUE7STfc = true;
            if (this.dspEoEZIk2() > 100)
            {
                GC.Collect();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public C418fcGle5B61VhHYFl fkECuOZTD5(int  ) => 
            this.VNeEdMsQW0[ ];

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float fM7j64pp88() => 
            this.gYbEzVQCU2;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool FSljUXSRjA() => 
            this.pXBUt6542Q;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int fT4EYtH1cq() => 
            this.VNeEdMsQW0.Count;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void g9FCHkMq0I(int  , int  , out int  , out int  )
        {
            int num = this.c3LU2DJ5Sm[(this.ocsEuC1wcB *  ) +  ];
            int num2 =  ;
            int num3 =  ;
              = 0;
            while (true)
            {
                if (this.c3LU2DJ5Sm[(this.ocsEuC1wcB * num3) + num2] != num)
                {
                    break;
                }
                int num4 = this.ocsEuC1wcB * num3;
                while (true)
                {
                    if (this.c3LU2DJ5Sm[num4 + num2] == num)
                    {
                        num2++;
                        continue;
                    }
                    if (  != 0)
                    {
                        if ((num2 -  ) <  )
                        {
                            break;
                        }
                    }
                    else
                    {
                          = num2 -  ;
                    }
                    num3++;
                    num2 =  ;
                    break;
                }
            }
              = num3 -  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool GQPjrmyH79() => 
            this.jKcUgxHGy8;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gVPjgCVL2w(LineObject  )
        {
            F2sCl6Pmk3QkymV57UT mvut = new F2sCl6Pmk3QkymV57UT();
            mvut.f8H2Ce012ZE(this.sTuCDZkCJd( ));
            if (mvut.H8C2CWsRuQF() != -1)
            {
                mvut.Style = this.VNeEdMsQW0[mvut.H8C2CWsRuQF()];
            }
            mvut.Nnh2Ch9hgS8(true);
            this.KKNCyVFWYy( , ref mvut);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int h8dCF8FHEB(C418fcGle5B61VhHYFl  )
        {
            for (int i = this.VNeEdMsQW0.Count - 1; i >= 0; i--)
            {
                if ( .wXug2eu7nDa(this.VNeEdMsQW0[i]))
                {
                    return i;
                }
            }
            this.VNeEdMsQW0.Add( );
            return (this.VNeEdMsQW0.Count - 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void HkME9FpnIx(bool  )
        {
            this.D0vU5OZCyw =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool HSFEX8lJTn() => 
            this.nF3UoafqDI;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool huujaexLaq() => 
            this.kKRUOnVgvo;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float HwXjN3GqYN(int  ) => 
            (  >= this.cylEyHg96d.Count) ? 0f : this.cylEyHg96d[ ].TopMargin;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HZJj8Lvq6Z(ReportComponentBase  )
        {
            if ( .Border.Shadow)
            {
                using (TextObject obj2 = new TextObject())
                {
                    obj2.Left =  .AbsLeft +  .Width;
                    obj2.Width =  .Border.ShadowWidth;
                    obj2.Top =  .AbsTop +  .Border.ShadowWidth;
                    obj2.Height =  .Height;
                    obj2.Fill = new SolidFill( .Border.ShadowColor);
                    this.KlWjlm5P16(obj2);
                }
                using (TextObject obj3 = new TextObject())
                {
                    obj3.Left =  .AbsLeft +  .Border.ShadowWidth;
                    obj3.Width =  .Width -  .Border.ShadowWidth;
                    obj3.Top =  .AbsTop +  .Height;
                    obj3.Height =  .Border.ShadowWidth;
                    obj3.Fill = new SolidFill( .Border.ShadowColor);
                    this.KlWjlm5P16(obj3);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool hZWj3oS8CY() => 
            this.iMHUsolj48;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float I5FCJIribH(int  ) => 
            this.RouE6gRA04.Ri7IHjjvNRS()[ ].t3vIHKKItDx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool ibZEFGFsPE() => 
            this.R1lUiaJ9hy;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IkXjOd8lmV(int  ) => 
            (  >= this.cylEyHg96d.Count) ? 0 : this.cylEyHg96d[ ].RawPaperSize;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float JQfj1bQGhv(int  ) => 
            (  >= this.cylEyHg96d.Count) ? 0f : this.cylEyHg96d[ ].Height;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool JRAES4hmBI() => 
            this.zQaUpvUEGA;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool jtBENnekbh() => 
            this.RTUUYf3V8Z;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void jvmEOeK7D5(bool  )
        {
            this.iRkUAb8ZSv =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Size jxojodRIn7(F2sCl6Pmk3QkymV57UT  , ReportComponentBase  )
        {
            float width =  .Width;
            float height =  .Height;
            if (this.iMHUsolj48)
            {
                if (( .Border.Lines & BorderLines.Left) != BorderLines.None)
                {
                    width -=  .Border.LeftLine.Width * this.cNyU1hlGLl;
                }
                if (( .Border.Lines & BorderLines.Right) != BorderLines.None)
                {
                    width -=  .Border.RightLine.Width * this.cNyU1hlGLl;
                }
                if (( .Border.Lines & BorderLines.Top) != BorderLines.None)
                {
                    height -=  .Border.TopLine.Width * this.cNyU1hlGLl;
                }
                if (( .Border.Lines & BorderLines.Bottom) != BorderLines.None)
                {
                    height -=  .Border.BottomLine.Width * this.cNyU1hlGLl;
                }
            }
            width = (width >= 1f) ? width : 1f;
            height = (height >= 1f) ? height : 1f;
            return new Size((int) Math.Round((double) width), (int) Math.Round((double) height));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float khGjynbeNJ() => 
            this.cn4UZqfFPW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int kjCCrGAU8g(int  , int  ) => 
            ((  >= this.ocsEuC1wcB) || ((  >= this.Ta6ErPi6M4) || ((  < 0) || (  < 0)))) ? -1 : this.c3LU2DJ5Sm[(this.ocsEuC1wcB *  ) +  ];

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KKNCyVFWYy(ReportComponentBase  , ref F2sCl6Pmk3QkymV57UT  )
        {
            float absLeft =  .AbsLeft;
            float absTop =  .AbsTop;
            float width =  .Width;
            float height =  .Height;
             .Left = (absLeft < 0f) ? 0f : ((width > 0f) ? (absLeft * this.cNyU1hlGLl) : ((absLeft + width) * this.cNyU1hlGLl));
             .Top = (absTop < 0f) ? this.WvRUIMcq2L : ((height > 0f) ? (this.WvRUIMcq2L + (absTop * this.cNyU1hlGLl)) : (this.WvRUIMcq2L + ((absTop + height) * this.cNyU1hlGLl)));
            if (this.ccaCaiLrtN( ))
            {
                 .Width = (Math.Abs(width) > 0f) ? (Math.Abs(width) * this.cNyU1hlGLl) : ( .Border.Width * this.cNyU1hlGLl);
                 .Height = (Math.Abs(height) > 0f) ? (Math.Abs(height) * this.cNyU1hlGLl) : ( .Border.Width * this.cNyU1hlGLl);
            }
            else
            {
                 .Width = Math.Abs(width) * this.cNyU1hlGLl;
                 .Height = Math.Abs(height) * this.cNyU1hlGLl;
            }
            if (( .Left +  .Width) > (((this.SjdU4iH73F.Width - this.SjdU4iH73F.LeftMargin) - this.SjdU4iH73F.RightMargin) * Units.Millimeters))
            {
                 .Width = (((this.SjdU4iH73F.Width - this.SjdU4iH73F.LeftMargin) - this.SjdU4iH73F.RightMargin) * Units.Millimeters) -  .Left;
            }
            if (( .Top +  .Height) > this.R7lEJFmnJF)
            {
                this.R7lEJFmnJF =  .Top +  .Height;
            }
            if (( .Left +  .Width) > this.QqBEcBLSaX)
            {
                this.QqBEcBLSaX =  .Left +  .Width;
            }
            if ( .Left < this.gYbEzVQCU2)
            {
                this.gYbEzVQCU2 =  .Left;
            }
            if ( .Top < this.cn4UZqfFPW)
            {
                this.cn4UZqfFPW =  .Top;
            }
            if (( .Left < this.te9UksE0rR) || (this.te9UksE0rR == 0f))
            {
                this.te9UksE0rR =  .Left;
            }
            float num5 =  .Top +  .Height;
            this.RouE6gRA04.LbHIHS32ca9( .Left);
            this.RouE6gRA04.LbHIHS32ca9( .Left +  .Width);
            this.vT9EBObbII.LbHIHS32ca9( .Top);
            this.vT9EBObbII.LbHIHS32ca9(num5);
            this.zgrCqM0DXd( , 0, 0, 1, 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void KlWjlm5P16(TextObject  )
        {
            if (this.awijkkEoQf( ))
            {
                F2sCl6Pmk3QkymV57UT mvut = new F2sCl6Pmk3QkymV57UT();
                mvut.f8H2Ce012ZE(this.sTuCDZkCJd( ));
                if (mvut.H8C2CWsRuQF() != -1)
                {
                    mvut.Style = this.VNeEdMsQW0[mvut.H8C2CWsRuQF()];
                }
                mvut.Text =  .Text;
                decimal num = 0M;
                mvut.DgL2jlDJXAc(w263TxfTVOCeGs55XTA.VJCIESUOhVd(mvut.Text, mvut.Style.Format, out num));
                if (mvut.HpJ2jAgdZfd())
                {
                    mvut.Value = num;
                }
                else
                {
                    DateTime time;
                    mvut.fWe2j5ht9JX(w263TxfTVOCeGs55XTA.G9PIE7bnAQd(mvut.Text, mvut.Style.Format, out time));
                    if (mvut.LL92j8ZRUA2())
                    {
                        mvut.Value = time;
                    }
                }
                mvut.HtmlTags =  .HtmlTags;
                mvut.URL = ( .Hyperlink.Kind == HyperlinkKind.URL) ?  .Hyperlink.Value : "";
                mvut.Nnh2Ch9hgS8(true);
                mvut.x5l2CqE6YWf(false);
                if (this.mRBUnVkHA1)
                {
                    mvut.qOQ2CUXFgbd(this.EPgj5DE24h( ));
                }
                this.KKNCyVFWYy( , ref mvut);
                this.HZJj8Lvq6Z( );
                if (this.t1hUTpP11F && !(mvut.Style.Fill is SolidFill))
                {
                    float width = mvut.Width;
                    float height = mvut.Height;
                    width = (width >= 1f) ? width : 1f;
                    height = (height >= 1f) ? height : 1f;
                    Image image = new Bitmap((int) width, (int) height);
                    using (Graphics graphics = Graphics.FromImage(image))
                    {
                        graphics.Clear(Color.Transparent);
                        graphics.TranslateTransform(- .AbsLeft * this.cNyU1hlGLl, - .AbsTop * this.cNyU1hlGLl);
                        BorderLines lines =  .Border.Lines;
                         .Border.Lines = BorderLines.None;
                        string text =  .Text;
                         .Text = string.Empty;
                         .Draw(new FRPaintEventArgs(graphics, this.cNyU1hlGLl, this.cNyU1hlGLl, this.Report.GraphicCache));
                         .Text = text;
                         .Border.Lines = lines;
                        mvut.KeJ2j2QinyU(new MemoryStream());
                        image.Save(mvut.mYu2jZYknf1(), this.iEhUNTW6FT);
                        this.Xn0jMeLlQ5(mvut);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void KX4jc6U37C(bool  )
        {
            this.jKcUgxHGy8 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LAJjiqjpD5()
        {
            if (this.iRkUAb8ZSv)
            {
                int num3;
                C418fcGle5B61VhHYFl fl = new C418fcGle5B61VhHYFl {
                    Fill = new SolidFill(Color.Transparent)
                };
                F2sCl6Pmk3QkymV57UT mvut = new F2sCl6Pmk3QkymV57UT();
                mvut.f8H2Ce012ZE(this.h8dCF8FHEB(fl));
                mvut.Style = fl;
                if (this.RTUUYf3V8Z)
                {
                    mvut.Left = this.gYbEzVQCU2;
                    mvut.Top = this.cn4UZqfFPW;
                }
                else
                {
                    mvut.Left = mvut.Top = 0f;
                }
                mvut.Width = this.MaxWidth;
                mvut.Height = this.MaxHeight;
                mvut.Nnh2Ch9hgS8(true);
                this.RouE6gRA04.LbHIHS32ca9(0f);
                this.vT9EBObbII.LbHIHS32ca9(0f);
                F2sCl6Pmk3QkymV57UT item = mvut;
                item.x = item.y = 0;
                item.dy = num3 = 1;
                item.UkN2j40H7L8(num3);
                this.dMGEQy0nfR.Insert(0, item);
            }
            if (this.jKcUgxHGy8)
            {
                Config.ReportSettings.s4q23deTZ5J(this.nMyUSITQ9n, this.Ax5U7TaJ93.Get("OrderByCells"));
            }
            Application.DoEvents();
            this.n9uCQDGnRq();
            if (this.jKcUgxHGy8)
            {
                Config.ReportSettings.s4q23deTZ5J(this.nMyUSITQ9n, this.Ax5U7TaJ93.Get("AnalyzeObjects"));
            }
            Application.DoEvents();
            this.otfC6PBSVi();
            if (this.JVZUlLa7el)
            {
                this.Mn5CBg9W7n();
            }
            if (this.jKcUgxHGy8)
            {
                Config.ReportSettings.s4q23deTZ5J(this.nMyUSITQ9n, this.Ax5U7TaJ93.Get("SaveFile"));
            }
            Application.DoEvents();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool leHjbA6Gv3() => 
            this.t1hUTpP11F;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LkijmO49Lp(bool  )
        {
            this.kKRUOnVgvo =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float m8NEIUP2Dn() => 
            this.RouE6gRA04.d80IHLngNms();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Me0ElL6jYP() => 
            this.dMGEQy0nfR.Count;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Mn5CBg9W7n()
        {
            int num2 = 0;
            while (num2 < this.Height)
            {
                int num = 0;
                while (true)
                {
                    if (num >= this.Width)
                    {
                        if ((num2 % 0x3e8) == 0)
                        {
                            Application.DoEvents();
                        }
                        num2++;
                        break;
                    }
                    F2sCl6Pmk3QkymV57UT objB = this.qcJjZ5qcnx(num, num2);
                    if ((objB != null) && ((objB.Style != null) && (objB.Style.Border.Lines != BorderLines.None)))
                    {
                        F2sCl6Pmk3QkymV57UT mvut2;
                        C418fcGle5B61VhHYFl fl;
                        BorderLines lines = objB.Style.Border.Lines;
                        if (((BorderLines.Top & lines) > BorderLines.None) && (num2 > 0))
                        {
                            mvut2 = this.qcJjZ5qcnx(num, num2 - 1);
                            if ((mvut2 != null) && (!ReferenceEquals(mvut2, objB) && ((mvut2.Style != null) && (((BorderLines.Bottom & mvut2.Style.Border.Lines) > BorderLines.None) && ((mvut2.Style.Border.BottomLine.Width == objB.Style.Border.TopLine.Width) && (mvut2.Style.Border.BottomLine.Color == objB.Style.Border.TopLine.Color))))))
                            {
                                lines &= ~BorderLines.Top;
                                fl = new C418fcGle5B61VhHYFl();
                                fl.ecHg2ba51Vx(objB.Style);
                                fl.Border.Lines = lines;
                                objB.f8H2Ce012ZE(this.h8dCF8FHEB(fl));
                                objB.Style = this.VNeEdMsQW0[objB.H8C2CWsRuQF()];
                            }
                        }
                        if (((BorderLines.Left & lines) > BorderLines.None) && (num > 0))
                        {
                            mvut2 = this.qcJjZ5qcnx(num - 1, num2);
                            if ((mvut2 != null) && (!ReferenceEquals(mvut2, objB) && ((mvut2.Style != null) && (((BorderLines.Right & mvut2.Style.Border.Lines) > BorderLines.None) && ((mvut2.Style.Border.RightLine.Width == objB.Style.Border.LeftLine.Width) && (mvut2.Style.Border.RightLine.Color == objB.Style.Border.LeftLine.Color))))))
                            {
                                lines &= ~BorderLines.Left;
                                fl = new C418fcGle5B61VhHYFl();
                                fl.ecHg2ba51Vx(objB.Style);
                                fl.Border.Lines = lines;
                                objB.f8H2Ce012ZE(this.h8dCF8FHEB(fl));
                                objB.Style = this.VNeEdMsQW0[objB.H8C2CWsRuQF()];
                            }
                        }
                    }
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void N9UCfxiFMa(int  , int  )
        {
            F2sCl6Pmk3QkymV57UT mvut = this.dMGEQy0nfR[ ];
            F2sCl6Pmk3QkymV57UT mvut2 = this.dMGEQy0nfR[ ];
            if ((mvut.Style != null) && (mvut2.Style != null))
            {
                BorderLines none = BorderLines.None;
                if (((BorderLines.Top & mvut.Style.Border.Lines) != BorderLines.None) && (Math.Abs((float) (mvut.Top - mvut2.Top)) <= this.YxtUVqMgen))
                {
                    none |= BorderLines.Top;
                }
                if (((BorderLines.Left & mvut.Style.Border.Lines) != BorderLines.None) && (Math.Abs((float) (mvut.Left - mvut2.Left)) <= this.YxtUVqMgen))
                {
                    none |= BorderLines.Left;
                }
                if (((BorderLines.Bottom & mvut.Style.Border.Lines) != BorderLines.None) && (Math.Abs((float) ((mvut.Top + mvut.Height) - (mvut2.Top + mvut2.Height))) <= this.YxtUVqMgen))
                {
                    none |= BorderLines.Bottom;
                }
                if (((BorderLines.Right & mvut.Style.Border.Lines) != BorderLines.None) && (Math.Abs((float) ((mvut.Left + mvut.Width) - (mvut2.Left + mvut2.Width))) <= this.YxtUVqMgen))
                {
                    none |= BorderLines.Right;
                }
                if (none != mvut2.Style.Border.Lines)
                {
                    C418fcGle5B61VhHYFl fl = new C418fcGle5B61VhHYFl();
                    fl.ecHg2ba51Vx(mvut.Style);
                    fl.Border.Lines = none;
                    mvut2.f8H2Ce012ZE(this.h8dCF8FHEB(fl));
                    mvut2.Style = this.VNeEdMsQW0[mvut2.H8C2CWsRuQF()];
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void n9uCQDGnRq()
        {
            int num;
            this.RouE6gRA04.ARCIH7nEsHd();
            this.vT9EBObbII.ARCIH7nEsHd();
            this.ocsEuC1wcB = this.RouE6gRA04.Count;
            this.Ta6ErPi6M4 = this.vT9EBObbII.Count;
            int num2 = this.ocsEuC1wcB * this.Ta6ErPi6M4;
            this.c3LU2DJ5Sm = new int[num2];
            for (num = 0; num < num2; num++)
            {
                this.c3LU2DJ5Sm[num] = -1;
            }
            for (num = 0; num < this.dMGEQy0nfR.Count; num++)
            {
                F2sCl6Pmk3QkymV57UT mvut = this.dMGEQy0nfR[num];
                int index = this.RouE6gRA04.reyIH4gUogi(mvut.Left);
                if (index != -1)
                {
                    this.dMGEQy0nfR[num].x = index;
                    mvut.Left = this.RouE6gRA04.Ri7IHjjvNRS()[index].t3vIHKKItDx;
                    num2 = this.RouE6gRA04.reyIH4gUogi(mvut.Left + mvut.Width);
                    this.dMGEQy0nfR[num].UkN2j40H7L8(num2 - index);
                }
                int num5 = this.vT9EBObbII.reyIH4gUogi(mvut.Top);
                if (num5 != -1)
                {
                    this.dMGEQy0nfR[num].y = num5;
                    mvut.Top = this.vT9EBObbII.Ri7IHjjvNRS()[num5].t3vIHKKItDx;
                    num2 = this.vT9EBObbII.reyIH4gUogi(mvut.Top + mvut.Height);
                    this.dMGEQy0nfR[num].dy = num2 - num5;
                }
                if ((mvut.Style != null) && (mvut.Style.FillColor == Color.Transparent))
                {
                    int num3 = this.c3LU2DJ5Sm[(this.ocsEuC1wcB * mvut.y) + mvut.x];
                    if ((num3 != -1) && (this.dMGEQy0nfR[num3].Style != null))
                    {
                        FillBase fill = this.dMGEQy0nfR[num3].Style.Fill;
                        if ((w263TxfTVOCeGs55XTA.FaTIEqwDCjK(fill) != mvut.Style.FillColor) && (w263TxfTVOCeGs55XTA.FaTIEqwDCjK(fill) != mvut.Style.TextColor))
                        {
                            C418fcGle5B61VhHYFl fl = new C418fcGle5B61VhHYFl();
                            fl.ecHg2ba51Vx(mvut.Style);
                            fl.Fill = fill;
                            mvut.f8H2Ce012ZE(this.h8dCF8FHEB(fl));
                            mvut.Style = this.VNeEdMsQW0[mvut.H8C2CWsRuQF()];
                        }
                    }
                }
                int num6 = this.c3LU2DJ5Sm[(this.ocsEuC1wcB * mvut.y) + mvut.x];
                if (num6 != -1)
                {
                    F2sCl6Pmk3QkymV57UT mvut2 = this.dMGEQy0nfR[num6];
                    if ((mvut.Style != null) && (mvut2.Style != null))
                    {
                        this.dw2CdZHKjD(mvut, mvut2, mvut.y + mvut.dy, mvut2.y + mvut2.dy, BorderLines.Bottom);
                        this.dw2CdZHKjD(mvut, mvut2, mvut.x + mvut.uv82j7LF8mK(), mvut2.x + mvut2.uv82j7LF8mK(), BorderLines.Right);
                        this.dw2CdZHKjD(mvut, mvut2, mvut.x, mvut2.x, BorderLines.Left);
                        this.dw2CdZHKjD(mvut, mvut2, mvut.y, mvut2.y, BorderLines.Top);
                    }
                }
                if ((!mvut.xG52jgUr0Wk() || ((mvut.Style == null) || ((mvut.Style.FillColor != Color.White) && (mvut.Style.FillColor != Color.Transparent)))) || (mvut.Style.Border.Lines != BorderLines.None))
                {
                    this.tSIC01KuLv(mvut.x, mvut.y, mvut.uv82j7LF8mK(), mvut.dy, num);
                }
                if ((num % 0x3e8) == 0)
                {
                    Application.DoEvents();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Nf7E7QlLaI(bool  )
        {
            this.zQaUpvUEGA =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void niTEgbP5Dk(float  )
        {
            this.RouE6gRA04.uRkIHTm9RYA( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void nrpEZO2i7v(float  )
        {
            this.vT9EBObbII.uRkIHTm9RYA( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void otfC6PBSVi()
        {
            int num = 0;
            while (num < (this.Ta6ErPi6M4 - 1))
            {
                int num2 = this.ocsEuC1wcB * num;
                int num3 = 0;
                while (true)
                {
                    if (num3 >= (this.ocsEuC1wcB - 1))
                    {
                        if ((num % 0x3e8) == 0)
                        {
                            Application.DoEvents();
                        }
                        num++;
                        break;
                    }
                    int num4 = this.c3LU2DJ5Sm[num2 + num3];
                    if (num4 != -1)
                    {
                        F2sCl6Pmk3QkymV57UT mvut = this.dMGEQy0nfR[num4];
                        if (!mvut.lbA2jNETTK8())
                        {
                            int num5;
                            int num6;
                            this.g9FCHkMq0I(num3, num, out num5, out num6);
                            if ((num3 + num5) >= this.RouE6gRA04.Count)
                            {
                                num5 = (this.RouE6gRA04.Count - num3) - 1;
                            }
                            if ((num + num6) >= this.vT9EBObbII.Count)
                            {
                                num6 = (this.vT9EBObbII.Count - num) - 1;
                            }
                            if ((mvut.x == num3) && ((mvut.y == num) && ((mvut.uv82j7LF8mK() == num5) && (mvut.dy == num6))))
                            {
                                mvut.f2C2jL05wSO(true);
                            }
                            else if (!mvut.lbA2jNETTK8())
                            {
                                this.sCVCxZIDAx(num4, num3, num, num5, num6);
                            }
                            else
                            {
                                mvut.f2C2jL05wSO(true);
                            }
                        }
                    }
                    num3++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OUijVT6dch(ShapeObject  )
        {
            F2sCl6Pmk3QkymV57UT mvut = new F2sCl6Pmk3QkymV57UT();
            mvut.f8H2Ce012ZE(this.sTuCDZkCJd( ));
            if (mvut.H8C2CWsRuQF() != -1)
            {
                mvut.Style = this.VNeEdMsQW0[mvut.H8C2CWsRuQF()];
            }
            mvut.Nnh2Ch9hgS8(true);
            this.KKNCyVFWYy( , ref mvut);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OyQjntXh2l(ReportPage  )
        {
            this.SjdU4iH73F = new KPFhLwRam8KBVMXLOqs();
            this.SjdU4iH73F.Landscape =  .Landscape;
            this.SjdU4iH73F.Width =  .PaperWidth * this.cNyU1hlGLl;
            this.SjdU4iH73F.Height =  .PaperHeight * this.cNyU1hlGLl;
            this.SjdU4iH73F.RawPaperSize =  .RawPaperSize;
            this.SjdU4iH73F.LeftMargin =  .LeftMargin * this.cNyU1hlGLl;
            this.SjdU4iH73F.TopMargin =  .TopMargin * this.cNyU1hlGLl;
            this.SjdU4iH73F.RightMargin =  .RightMargin * this.cNyU1hlGLl;
            this.SjdU4iH73F.BottomMargin =  .BottomMargin * this.cNyU1hlGLl;
            bool flag = false;
            foreach (Base base2 in  .AllObjects)
            {
                switch (base2)
                {
                    case (ReportComponentBase _):
                    {
                        ReportComponentBase base3 = base2 as ReportComponentBase;
                        if (base3 is CellularTextObject)
                        {
                            base3 = (base3 as CellularTextObject).EXf22UbSxIM();
                        }
                        if (((!this.vf9UvEmILe || ((base3.Parent != null) && (base3.Parent is DataBand))) && (!this.UB4Uj953Py || ((!(base3.Parent is PageFooterBand) && !(base3 is PageFooterBand)) && ((!(base3.Parent is PageHeaderBand) && !(base3 is PageHeaderBand)) || this.t8kUE7STfc)))) && !(base3 is TableCell))
                        {
                            if (!(base3 is TableBase))
                            {
                                if (this.aHaCKEWoYN(base3))
                                {
                                    this.KlWjlm5P16(base3 as TextObject);
                                }
                                else if (base3 is BandBase)
                                {
                                    if (!flag)
                                    {
                                        this.RW1jIBFfcZ(base3 as BandBase);
                                    }
                                    flag = false;
                                }
                                else if (this.ccaCaiLrtN(base3))
                                {
                                    this.gVPjgCVL2w(base3 as LineObject);
                                }
                                else if (this.YUMCmNEibg(base3))
                                {
                                    this.OUijVT6dch(base3 as ShapeObject);
                                }
                                else if (this.D0vU5OZCyw)
                                {
                                    if (this.kKRUOnVgvo)
                                    {
                                        this.ehwjYc6PwU(base3);
                                    }
                                    else
                                    {
                                        this.wSAjA6h9VM(base3);
                                    }
                                }
                            }
                            else
                            {
                                TableBase base4 = base3 as TableBase;
                                if ((base4.ColumnCount > 0) && (base4.RowCount > 0))
                                {
                                    base4.h7a28aft7pQ();
                                    using (TextObject obj2 = new TextObject())
                                    {
                                        obj2.Border = base4.Border;
                                        obj2.Fill = base4.Fill;
                                        obj2.Left = base4.AbsLeft;
                                        obj2.Top = base4.AbsTop;
                                        float num = 0f;
                                        int num2 = 0;
                                        while (true)
                                        {
                                            if (num2 >= base4.ColumnCount)
                                            {
                                                float num3 = 0f;
                                                int num4 = 0;
                                                while (true)
                                                {
                                                    if (num4 >= base4.RowCount)
                                                    {
                                                        obj2.Width = num;
                                                        obj2.Height = num3;
                                                        this.KlWjlm5P16(obj2);
                                                        break;
                                                    }
                                                    num3 += base4.Rows[num4].Height;
                                                    num4++;
                                                }
                                                break;
                                            }
                                            num += base4.Columns[num2].Width;
                                            num2++;
                                        }
                                    }
                                    float num5 = 0f;
                                    int num6 = 0;
                                    while (num6 < base4.RowCount)
                                    {
                                        float num7 = 0f;
                                        int num8 = 0;
                                        while (true)
                                        {
                                            if (num8 >= base4.ColumnCount)
                                            {
                                                num5 += base4.Rows[num6].Height;
                                                num6++;
                                                break;
                                            }
                                            if (!base4.N9128DmGeAF(base4[num8, num6]))
                                            {
                                                TableCell cell = base4[num8, num6];
                                                cell.Left = num7;
                                                cell.Top = num5;
                                                if (this.aHaCKEWoYN(cell))
                                                {
                                                    this.KlWjlm5P16(cell);
                                                }
                                                else if (this.D0vU5OZCyw)
                                                {
                                                    if (this.kKRUOnVgvo)
                                                    {
                                                        this.ehwjYc6PwU(cell);
                                                    }
                                                    else
                                                    {
                                                        this.wSAjA6h9VM(cell);
                                                    }
                                                }
                                            }
                                            num7 += base4.Columns[num8].Width;
                                            num8++;
                                        }
                                    }
                                }
                                flag = true;
                            }
                        }
                        break;
                    }
                }
            }
            if (this.pXBUt6542Q)
            {
                this.SJnjX4Kgbt( , this.SjdU4iH73F);
            }
            this.WvRUIMcq2L = this.R7lEJFmnJF;
            this.SjdU4iH73F.Value = this.R7lEJFmnJF;
            this.cylEyHg96d.Add(this.SjdU4iH73F);
            this.t8kUE7STfc = false;
            ObjectCollection allObjects =  .AllObjects;
            for (int i = 0; i < allObjects.Count; i++)
            {
                ReportComponentBase base5 = allObjects[i] as ReportComponentBase;
                if (base5 != null)
                {
                    base5.Dispose();
                    base5 = null;
                }
            }
            if ((this.cylEyHg96d.Count % 10) == 0)
            {
                Application.DoEvents();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PhlCPfqC8t(int  , int  , int  , int  , int  , int  )
        {
            int num2 =   +  ;
            int num3 =   +  ;
            int num4 =  ;
            while (num4 < num3)
            {
                int num = this.ocsEuC1wcB * num4;
                int num5 =  ;
                while (true)
                {
                    if (num5 >= num2)
                    {
                        num4++;
                        break;
                    }
                    if (this.c3LU2DJ5Sm[num + num5] ==  )
                    {
                        this.c3LU2DJ5Sm[num + num5] =  ;
                    }
                    num5++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float pHpjvybLni(int  ) => 
            (  >= this.cylEyHg96d.Count) ? 0f : this.cylEyHg96d[ ].LeftMargin;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PTPEDf3ffE(bool  )
        {
            this.R1lUiaJ9hy =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PXWjSlHW1M(int  , out int  , out int  , out int  , out int  )
        {
              = this.dMGEQy0nfR[ ].x;
              = this.dMGEQy0nfR[ ].y;
              = this.dMGEQy0nfR[ ].uv82j7LF8mK();
              = this.dMGEQy0nfR[ ].dy;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float Q98j7SuLZV(int  ) => 
            (  >= this.cylEyHg96d.Count) ? 0f : this.cylEyHg96d[ ].Value;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public F2sCl6Pmk3QkymV57UT qcJjZ5qcnx(int  , int  )
        {
            int num = this.c3LU2DJ5Sm[(this.ocsEuC1wcB *  ) +  ];
            return ((num != -1) ? this.dMGEQy0nfR[num] : null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RD7EwP0CW5(bool  )
        {
            this.dsGUXer2Ly =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rLNjWQHCtm(bool  )
        {
            this.iMHUsolj48 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RW1jIBFfcZ(BandBase  )
        {
            if ( .u9D2oJZvhsp() ||  .edP2orWUhn6())
            {
                F2sCl6Pmk3QkymV57UT mvut = new F2sCl6Pmk3QkymV57UT();
                mvut.f8H2Ce012ZE(this.sTuCDZkCJd( ));
                if (mvut.H8C2CWsRuQF() != -1)
                {
                    mvut.Style = this.VNeEdMsQW0[mvut.H8C2CWsRuQF()];
                }
                mvut.Nnh2Ch9hgS8(true);
                mvut.WgH2jVs07wS(true);
                this.KKNCyVFWYy( , ref mvut);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float SAhCzPVACK(int  ) => 
            this.vT9EBObbII.Ri7IHjjvNRS()[ ].t3vIHKKItDx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sCVCxZIDAx(int  , int  , int  , int  , int  )
        {
            F2sCl6Pmk3QkymV57UT mvut = this.dMGEQy0nfR[ ];
            F2sCl6Pmk3QkymV57UT mvut2 = new F2sCl6Pmk3QkymV57UT();
            mvut2.f8H2Ce012ZE(mvut.H8C2CWsRuQF());
            mvut2.Style = mvut.Style;
            mvut2.Left = this.RouE6gRA04.Ri7IHjjvNRS()[ ].t3vIHKKItDx;
            mvut2.Top = this.vT9EBObbII.Ri7IHjjvNRS()[ ].t3vIHKKItDx;
            mvut2.Width = this.RouE6gRA04.Ri7IHjjvNRS()[  +  ].t3vIHKKItDx - this.RouE6gRA04.Ri7IHjjvNRS()[ ].t3vIHKKItDx;
            mvut2.Height = this.vT9EBObbII.Ri7IHjjvNRS()[  +  ].t3vIHKKItDx - this.vT9EBObbII.Ri7IHjjvNRS()[ ].t3vIHKKItDx;
            mvut2.Parent = mvut;
            mvut2.Nnh2Ch9hgS8(mvut.KKD2Cwmfk3E());
            mvut2.x5l2CqE6YWf(mvut.ayC2CDdp7Xi());
            mvut2.Metafile = mvut.Metafile;
            mvut2.KeJ2j2QinyU(mvut.mYu2jZYknf1());
            mvut2.TDe2Cv7MMXo(mvut.jgw2COgBMQH());
            mvut2.zxm2CTgDe1A(mvut.wwQ2CLvFhWC());
            float num2 = (mvut.Left + mvut.Width) - mvut2.Left;
            if ((((mvut.Top + mvut.Height) - mvut2.Top) > (mvut.Height / 3f)) && (num2 > (mvut.Width / 3f)))
            {
                mvut2.Nnh2Ch9hgS8(mvut.KKD2Cwmfk3E());
                mvut2.Text = mvut.Text;
                mvut2.Value = mvut.Value;
                mvut2.DgL2jlDJXAc(mvut.HpJ2jAgdZfd());
                mvut2.fWe2j5ht9JX(mvut.LL92j8ZRUA2());
                mvut2.HtmlTags = mvut.HtmlTags;
                mvut.Text = string.Empty;
                mvut.Value = null;
                mvut.Nnh2Ch9hgS8(true);
            }
            int num3 = this.zgrCqM0DXd(mvut2,  ,  ,  ,  );
            this.PhlCPfqC8t( ,  ,  ,  ,  , num3);
            this.N9UCfxiFMa( , num3);
            this.dMGEQy0nfR[num3].f2C2jL05wSO(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SJnjX4Kgbt(ReportPage  , KPFhLwRam8KBVMXLOqs  )
        {
            if ( .Watermark.Enabled)
            {
                int width = (int) (( .PaperWidth * Units.Millimeters) * this.cNyU1hlGLl);
                int height = (int) (( .PaperHeight * Units.Millimeters) * this.cNyU1hlGLl);
                using (Image image = new Bitmap(width, height))
                {
                     .YYOIhauvHwA(new MemoryStream());
                    using (Graphics graphics = Graphics.FromImage(image))
                    {
                        graphics.Clear(Color.White);
                         .Watermark.qwX22fd3AV9(new FRPaintEventArgs(graphics, 1f, 1f,  .Report.GraphicCache), new Rectangle(0, 0, width, height), this.Report, true);
                         .Watermark.dOR22QY6Opw(new FRPaintEventArgs(graphics, 1f, 1f,  .Report.GraphicCache), new Rectangle(0, 0, width, height), this.Report, true);
                    }
                    if (ReferenceEquals(this.iEhUNTW6FT, System.Drawing.Imaging.ImageFormat.Jpeg))
                    {
                        w263TxfTVOCeGs55XTA.TD4IE01O0rT(image,  .eeNIhKjnGmr(), this.dscULBPPcH);
                    }
                    else
                    {
                        image.Save( .eeNIhKjnGmr(), this.iEhUNTW6FT);
                    }
                     .eeNIhKjnGmr().Position = 0L;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int sTuCDZkCJd(ReportComponentBase  )
        {
            C418fcGle5B61VhHYFl fl = new C418fcGle5B61VhHYFl();
            if (  is TextObject)
            {
                TextObject obj2 =   as TextObject;
                fl.Font = new Font(obj2.Font.FontFamily, obj2.Font.Size * this.cNyU1hlGLl, obj2.Font.Style, obj2.Font.Unit, obj2.Font.GdiCharSet, obj2.Font.GdiVerticalFont);
                fl.TextFill = obj2.TextFill;
                fl.ccig2DkAcT0(obj2.RightToLeft);
                fl.WordWrap = obj2.WordWrap;
                fl.Fill = obj2.Fill;
                fl.Format = obj2.Format;
                fl.Jx3g20Xh3uu(obj2.VertAlign);
                if (fl.yffg2FL3MOw())
                {
                    fl.geig2xdCw06((obj2.HorzAlign == HorzAlign.Left) ? HorzAlign.Right : ((obj2.HorzAlign == HorzAlign.Right) ? HorzAlign.Left : obj2.HorzAlign));
                }
                else
                {
                    fl.geig2xdCw06(obj2.HorzAlign);
                }
                fl.Padding = new Padding((int) Math.Round((double) (obj2.Padding.Left * this.cNyU1hlGLl)), (int) Math.Round((double) (obj2.Padding.Top * this.cNyU1hlGLl)), (int) Math.Round((double) (obj2.Padding.Right * this.cNyU1hlGLl)), (int) Math.Round((double) (obj2.Padding.Bottom * this.cNyU1hlGLl)));
                fl.FirstTabOffset = obj2.FirstTabOffset;
                fl.Border = obj2.Border.Clone();
                BorderLine leftLine = fl.Border.LeftLine;
                leftLine.Width *= this.cNyU1hlGLl;
                if ((fl.Border.LeftLine.Width > 0f) && (fl.Border.LeftLine.Width < 1f))
                {
                    fl.Border.LeftLine.Width = 1f;
                }
                BorderLine rightLine = fl.Border.RightLine;
                rightLine.Width *= this.cNyU1hlGLl;
                if ((fl.Border.RightLine.Width > 0f) && (fl.Border.RightLine.Width < 1f))
                {
                    fl.Border.RightLine.Width = 1f;
                }
                BorderLine topLine = fl.Border.TopLine;
                topLine.Width *= this.cNyU1hlGLl;
                if ((fl.Border.TopLine.Width > 0f) && (fl.Border.TopLine.Width < 1f))
                {
                    fl.Border.TopLine.Width = 1f;
                }
                BorderLine bottomLine = fl.Border.BottomLine;
                bottomLine.Width *= this.cNyU1hlGLl;
                if ((fl.Border.BottomLine.Width > 0f) && (fl.Border.BottomLine.Width < 1f))
                {
                    fl.Border.BottomLine.Width = 1f;
                }
                fl.Angle = obj2.Angle;
                fl.LineHeight = obj2.LineHeight;
            }
            else if (  is BandBase)
            {
                BandBase base2 =   as BandBase;
                fl.Fill = base2.Fill;
                fl.Border = base2.Border;
            }
            else if (this.ccaCaiLrtN( ))
            {
                fl.Border =  .Border;
                if ( .Width == 0f)
                {
                    fl.Border.Lines = BorderLines.Left;
                }
                else if ( .Height == 0f)
                {
                    fl.Border.Lines = BorderLines.Top;
                }
                fl.Font = this.dkTEfxOTLY;
            }
            else if (this.YUMCmNEibg( ))
            {
                fl.Border = (  as ShapeObject).Border;
                fl.Border.Lines = BorderLines.All;
                fl.Fill = (  as ShapeObject).Fill;
            }
            else
            {
                fl.Border =  .Border;
                fl.Fill =  .Fill;
                fl.Font = this.dkTEfxOTLY;
                fl.Border.LeftLine.Width = (fl.Border.LeftLine.Width > 1f) ? (fl.Border.LeftLine.Width * this.cNyU1hlGLl) : fl.Border.LeftLine.Width;
                fl.Border.RightLine.Width = (fl.Border.RightLine.Width > 1f) ? (fl.Border.RightLine.Width * this.cNyU1hlGLl) : fl.Border.RightLine.Width;
                fl.Border.TopLine.Width = (fl.Border.TopLine.Width > 1f) ? (fl.Border.TopLine.Width * this.cNyU1hlGLl) : fl.Border.TopLine.Width;
                fl.Border.BottomLine.Width = (fl.Border.BottomLine.Width > 1f) ? (fl.Border.BottomLine.Width * this.cNyU1hlGLl) : fl.Border.BottomLine.Width;
            }
            return this.h8dCF8FHEB(fl);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string T9dEPlPueM() => 
            this.pRoUCguW2d;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tSIC01KuLv(int  , int  , int  , int  , int  )
        {
            int num2 =   +  ;
            int num3 =   +  ;
            int num4 =  ;
            while (num4 < num3)
            {
                int num = this.ocsEuC1wcB * num4;
                int num5 =  ;
                while (true)
                {
                    if (num5 >= num2)
                    {
                        num4++;
                        break;
                    }
                    this.c3LU2DJ5Sm[num + num5] =  ;
                    num5++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void U0OEW5UOjv(bool  )
        {
            this.mRBUnVkHA1 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float U6djLU8vtV(int  ) => 
            (  >= this.cylEyHg96d.Count) ? 0f : this.cylEyHg96d[ ].RightMargin;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void u7vEMDljGI(bool  )
        {
            this.nF3UoafqDI =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public F2sCl6Pmk3QkymV57UT Ua7Cc2bBei(int  ) => 
            (  >= this.dMGEQy0nfR.Count) ? null : this.dMGEQy0nfR[ ];

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UrLjwuAvL8(bool  )
        {
            this.t1hUTpP11F =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float UVtE8vgwyy() => 
            this.RouE6gRA04.NnwIHUi0R5Y();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool UWLjsOGxxV(int  ) => 
            (  < this.cylEyHg96d.Count) && this.cylEyHg96d[ ].Landscape;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void uxKj9Xr25m(bool  )
        {
            this.pXBUt6542Q =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool vipEUTutQU() => 
            this.D0vU5OZCyw;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void wSAjA6h9VM(ReportComponentBase  )
        {
            if (this.awijkkEoQf( ))
            {
                F2sCl6Pmk3QkymV57UT mvut = new F2sCl6Pmk3QkymV57UT();
                Padding padding = new Padding();
                if (  is TextObject)
                {
                    padding = (  as TextObject).Padding;
                    Padding padding2 = new Padding();
                    (  as TextObject).Padding = padding2;
                }
                mvut.f8H2Ce012ZE(this.sTuCDZkCJd( ));
                if (  is TextObject)
                {
                    (  as TextObject).Padding = padding;
                }
                if (mvut.H8C2CWsRuQF() != -1)
                {
                    mvut.Style = this.VNeEdMsQW0[mvut.H8C2CWsRuQF()];
                }
                mvut.Nnh2Ch9hgS8(false);
                this.KKNCyVFWYy( , ref mvut);
                mvut.KeJ2j2QinyU(new MemoryStream());
                Size size = this.jxojodRIn7(mvut,  );
                using (Image image = new Bitmap(size.Width, size.Height))
                {
                    using (Graphics graphics = Graphics.FromImage(image))
                    {
                        this.a4SjppM9bF(graphics,  );
                    }
                    if (ReferenceEquals(this.iEhUNTW6FT, System.Drawing.Imaging.ImageFormat.Jpeg))
                    {
                        w263TxfTVOCeGs55XTA.TD4IE01O0rT(image, mvut.mYu2jZYknf1(), this.dscULBPPcH);
                    }
                    else
                    {
                        image.Save(mvut.mYu2jZYknf1(), this.iEhUNTW6FT);
                    }
                }
                mvut.mYu2jZYknf1().Position = 0L;
                this.Xn0jMeLlQ5(mvut);
                this.HZJj8Lvq6Z( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Xn0jMeLlQ5(F2sCl6Pmk3QkymV57UT  )
        {
             .zxm2CTgDe1A(Crypter.ComputeHash( .mYu2jZYknf1()));
             .TDe2Cv7MMXo(!((Dictionary<string, MemoryStream>) this.F7DURcLvvD).ContainsKey( .wwQ2CLvFhWC()));
            if ( .jgw2COgBMQH())
            {
                this.F7DURcLvvD.Add( .wwQ2CLvFhWC(),  .mYu2jZYknf1());
            }
            else
            {
                 .KeJ2j2QinyU(((Dictionary<string, MemoryStream>) this.F7DURcLvvD)[ .wwQ2CLvFhWC()]);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void xYpEHa5OMS(string  )
        {
            this.pRoUCguW2d =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool YF4EsNWlOp() => 
            this.JVZUlLa7el;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool YOeEbQUK4X() => 
            this.dsGUXer2Ly;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool YqCE3spNlG() => 
            this.mRBUnVkHA1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool YUMCmNEibg(ReportComponentBase  ) => 
            (  is ShapeObject) && ((  as ShapeObject).Shape == ShapeKind.Rectangle);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int zgrCqM0DXd(F2sCl6Pmk3QkymV57UT  , int  , int  , int  , int  )
        {
             .x =  ;
             .y =  ;
             .UkN2j40H7L8( );
             .dy =  ;
            this.dMGEQy0nfR.Add( );
            return (this.dMGEQy0nfR.Count - 1);
        }

        public bool Seamless
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UB4Uj953Py;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.UB4Uj953Py = value;
        }

        public List<C418fcGle5B61VhHYFl> Styles
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VNeEdMsQW0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VNeEdMsQW0 = value;
        }

        public List<KPFhLwRam8KBVMXLOqs> Pages =>
            this.cylEyHg96d;

        public int JpegQuality
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dscULBPPcH;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dscULBPPcH = value;
        }

        public System.Drawing.Imaging.ImageFormat ImageFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iEhUNTW6FT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.iEhUNTW6FT = value;
        }

        public float Zoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cNyU1hlGLl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.cNyU1hlGLl = value;
        }

        public int Width =>
            this.ocsEuC1wcB;

        public int Height =>
            this.Ta6ErPi6M4;

        public float MaxWidth =>
            this.QqBEcBLSaX;

        public float MaxHeight =>
            this.R7lEJFmnJF;

        public float Left =>
            this.te9UksE0rR;

        public bool Printable
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jKHU8SC7xo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jKHU8SC7xo = value;
        }

        public bool DataOnly
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vf9UvEmILe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vf9UvEmILe = value;
        }

        public FastReport.Report Report
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nMyUSITQ9n;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.nMyUSITQ9n = value;
        }
    }
}

