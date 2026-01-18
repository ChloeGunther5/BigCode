namespace axx0cWaAHM4cH2g3eLf
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Utils;
    using HnPHPTFBk6M5FDeE0yb;
    using NsBvDvq9yqqmlar8hD0;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    internal class uPQ4GLaP2IhnpGCMkDD
    {
        private k90lmsFeeEX6VpLmpu7 hbg2JChbbGr;
        private SortedList<float, ComponentBase> s6C2Jj25TEE;
        private SortedList<float, ComponentBase> AhL2JEfNbDl;
        private List<RectangleF> swY2JUxrZHZ;
        private List<VFDfvwa0hbARM5yN0Fu> m002J913Zyq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uPQ4GLaP2IhnpGCMkDD(k90lmsFeeEX6VpLmpu7  )
        {
            this.hbg2JChbbGr =  ;
            this.s6C2Jj25TEE = new SortedList<float, ComponentBase>();
            this.AhL2JEfNbDl = new SortedList<float, ComponentBase>();
            this.swY2JUxrZHZ = new List<RectangleF>();
            this.m002J913Zyq = new List<VFDfvwa0hbARM5yN0Fu>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ajR2J8se4YK(float  , ComponentBase  )
        {
              = Converter.DecreasePrecision( , 2);
            int num = this.AhL2JEfNbDl.IndexOfKey( );
            if (num != -1)
            {
                float num2 = gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                this.swY2JUxrZHZ.Add(new RectangleF( .AbsLeft * num2,   * num2, this.AhL2JEfNbDl.Values[num].AbsLeft * num2,   * num2));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aN72JAoviwW(ref float  , float  )
        {
            if (this.Page.Guides != null)
            {
                float positiveInfinity = float.PositiveInfinity;
                foreach (float num2 in this.Page.Guides)
                {
                    if (Math.Abs((float) ((  +  ) - num2)) < Math.Abs((float) ((  +  ) - positiveInfinity)))
                    {
                        positiveInfinity = num2;
                    }
                }
                if (Math.Abs((float) ((  +  ) - positiveInfinity)) < (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize * 2f))
                {
                      = positiveInfinity -  ;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DeC2J7cSleL()
        {
            this.swY2JUxrZHZ.Clear();
            foreach (Base base2 in this.Designer.SelectedObjects)
            {
                if ((base2 is ComponentBase) && !(base2 is BandBase))
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    this.EDx2JkZ6HBG(base3.AbsLeft, base3);
                    this.EDx2JkZ6HBG(base3.AbsRight, base3);
                    this.ajR2J8se4YK(base3.AbsTop, base3);
                    this.ajR2J8se4YK(base3.AbsBottom, base3);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EDx2JkZ6HBG(float  , ComponentBase  )
        {
              = Converter.DecreasePrecision( , 2);
            int num = this.s6C2Jj25TEE.IndexOfKey( );
            if (num != -1)
            {
                float num2 = gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                this.swY2JUxrZHZ.Add(new RectangleF(  * num2,  .AbsTop * num2,   * num2, this.s6C2Jj25TEE.Values[num].AbsTop * num2));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void egd2JLXtH55(int  , float  )
        {
            foreach (VFDfvwa0hbARM5yN0Fu fu in this.m002J913Zyq)
            {
                if (!fu.MbX2JWnNv7s)
                {
                    fu.cFY2JGdIWKu.Left +=  ;
                    continue;
                }
                if (fu.IeT2J3HFIII == ((VDcDh4aqKOlaOji59ap) 1))
                {
                    fu.cFY2JGdIWKu.Left +=  ;
                    fu.cFY2JGdIWKu.Width -=  ;
                    continue;
                }
                if (fu.IeT2J3HFIII == ((VDcDh4aqKOlaOji59ap) 3))
                {
                    fu.cFY2JGdIWKu.Width +=  ;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EGv2Jl2a64M(ref float  , float  , ComponentBase  )
        {
            BandBase parent =  .Parent as BandBase;
            if ((parent != null) && (parent.Guides != null))
            {
                float positiveInfinity = float.PositiveInfinity;
                foreach (float num2 in parent.Guides)
                {
                    if (Math.Abs((float) ((  +  ) - num2)) < Math.Abs((float) ((  +  ) - positiveInfinity)))
                    {
                        positiveInfinity = num2;
                    }
                }
                if (Math.Abs((float) ((  +  ) - positiveInfinity)) < (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize * 2f))
                {
                      = positiveInfinity -  ;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Fr02JnP6OGd(float  , ComponentBase  )
        {
              = Converter.DecreasePrecision( , 2);
            if (!this.AhL2JEfNbDl.ContainsKey( ))
            {
                this.AhL2JEfNbDl.Add( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void h5y2JvFBRcM(BandBase  , int  , float  )
        {
            foreach (VFDfvwa0hbARM5yN0Fu fu in this.m002J913Zyq)
            {
                if (!fu.MbX2JWnNv7s)
                {
                    fu.cFY2JGdIWKu.Top +=  ;
                    continue;
                }
                if (fu.IeT2J3HFIII == ((VDcDh4aqKOlaOji59ap) 2))
                {
                    fu.cFY2JGdIWKu.Top +=  ;
                    fu.cFY2JGdIWKu.Height -=  ;
                    continue;
                }
                if (fu.IeT2J3HFIII == ((VDcDh4aqKOlaOji59ap) 4))
                {
                    fu.cFY2JGdIWKu.Height +=  ;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void HWR2JNN28y7(int  )
        {
            this.m002J913Zyq.Clear();
            foreach (Base base2 in this.Designer.Objects)
            {
                if ((base2 is ReportComponentBase) && !(base2 is BandBase))
                {
                    ReportComponentBase base3 = base2 as ReportComponentBase;
                    VDcDh4aqKOlaOji59ap ojiap = (VDcDh4aqKOlaOji59ap) 0;
                    if (Math.Abs((float) (base3.Left - this.Page.Guides[ ])) < 0.01)
                    {
                        ojiap = (VDcDh4aqKOlaOji59ap) 1;
                    }
                    else if (Math.Abs((float) (base3.Right - this.Page.Guides[ ])) < 0.01)
                    {
                        ojiap = (VDcDh4aqKOlaOji59ap) 3;
                    }
                    if (ojiap != ((VDcDh4aqKOlaOji59ap) 0))
                    {
                        VFDfvwa0hbARM5yN0Fu item = new VFDfvwa0hbARM5yN0Fu {
                            cFY2JGdIWKu = base3,
                            IeT2J3HFIII = ojiap
                        };
                        int index = this.Page.Guides.IndexOf(base3.Left);
                        if ((index != -1) && (index !=  ))
                        {
                            item.MbX2JWnNv7s = true;
                        }
                        index = this.Page.Guides.IndexOf(base3.Right);
                        if ((index != -1) && (index !=  ))
                        {
                            item.MbX2JWnNv7s = true;
                        }
                        this.m002J913Zyq.Add(item);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IvH2J5WoBB0(float  , ComponentBase  )
        {
              = Converter.DecreasePrecision( , 2);
            if (!this.s6C2Jj25TEE.ContainsKey( ))
            {
                this.s6C2Jj25TEE.Add( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JDd2JMcQ8Yr(Graphics  )
        {
            Pen pen = new Pen(Color.CornflowerBlue) {
                DashStyle = DashStyle.Dot
            };
            foreach (RectangleF ef in this.swY2JUxrZHZ)
            {
                 .DrawLine(pen, ef.Left, ef.Top, ef.Width, ef.Height);
            }
            pen.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public gUg4C6qLiXjp1Emnhq7 KJq2JsabHTq() => 
            this.hbg2JChbbGr.YRsIlePsjST();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void nyo2J1eaRd2(ref float  , ref float  )
        {
            foreach (Base base2 in this.Designer.SelectedObjects)
            {
                if ((base2 is ComponentBase) && !(base2 is BandBase))
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    this.aN72JAoviwW(ref  , base3.Left);
                    this.aN72JAoviwW(ref  , base3.Right);
                    this.EGv2Jl2a64M(ref  , base3.Top, base3);
                    this.EGv2Jl2a64M(ref  , base3.Bottom, base3);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void o3D2JXfKatf(Graphics  , object  )
        {
            FloatCollection guides = null;
            bool flag = false;
            float top = 0f;
            if (  is ReportPage)
            {
                guides = (  as ReportPage).Guides;
                flag = true;
            }
            else if (  is BandBase)
            {
                guides = (  as BandBase).Guides;
                top = (  as BandBase).Top;
            }
            if (guides != null)
            {
                Pen pen = new Pen(Color.CornflowerBlue) {
                    DashStyle = DashStyle.Dot
                };
                foreach (float num2 in guides)
                {
                    float num3 = gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
                    if (flag)
                    {
                         .DrawLine(pen, num2 * num3, 0f, num2 * num3, (float) this.KJq2JsabHTq().Height);
                        continue;
                    }
                    if ((num2 > 0f) && (num2 < (  as BandBase).Height))
                    {
                         .DrawLine(pen, 0f, (num2 + top) * num3, (float) this.KJq2JsabHTq().Width, (num2 + top) * num3);
                    }
                }
                pen.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void o642JO14x53(BandBase  , int  )
        {
            this.m002J913Zyq.Clear();
            foreach (Base base2 in this.Designer.Objects)
            {
                if ((base2 is ReportComponentBase) && (!(base2 is BandBase) && ReferenceEquals(base2.Parent,  )))
                {
                    ReportComponentBase base3 = base2 as ReportComponentBase;
                    VDcDh4aqKOlaOji59ap ojiap = (VDcDh4aqKOlaOji59ap) 0;
                    if (Math.Abs((float) (base3.Top -  .Guides[ ])) < 0.01)
                    {
                        ojiap = (VDcDh4aqKOlaOji59ap) 2;
                    }
                    else if (Math.Abs((float) (base3.Bottom -  .Guides[ ])) < 0.01)
                    {
                        ojiap = (VDcDh4aqKOlaOji59ap) 4;
                    }
                    if (ojiap != ((VDcDh4aqKOlaOji59ap) 0))
                    {
                        VFDfvwa0hbARM5yN0Fu item = new VFDfvwa0hbARM5yN0Fu {
                            cFY2JGdIWKu = base3,
                            IeT2J3HFIII = ojiap
                        };
                        int index =  .Guides.IndexOf(base3.Top);
                        if ((index != -1) && (index !=  ))
                        {
                            item.MbX2JWnNv7s = true;
                        }
                        index =  .Guides.IndexOf(base3.Bottom);
                        if ((index != -1) && (index !=  ))
                        {
                            item.MbX2JWnNv7s = true;
                        }
                        this.m002J913Zyq.Add(item);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void sLF2JSH3YEv()
        {
            this.s6C2Jj25TEE.Clear();
            this.AhL2JEfNbDl.Clear();
            foreach (Base base2 in this.Designer.Objects)
            {
                if ((base2 is ComponentBase) && (!(base2 is BandBase) && !this.Designer.SelectedObjects.Contains(base2)))
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    this.IvH2J5WoBB0(base3.AbsLeft, base3);
                    this.IvH2J5WoBB0(base3.AbsRight, base3);
                    this.Fr02JnP6OGd(base3.AbsTop, base3);
                    this.Fr02JnP6OGd(base3.AbsBottom, base3);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Tkt2Ji80kVa(Graphics  )
        {
            this.o3D2JXfKatf( , this.Page);
            foreach (Base base2 in this.Designer.Objects)
            {
                if (base2 is BandBase)
                {
                    this.o3D2JXfKatf( , base2);
                }
            }
            this.JDd2JMcQ8Yr( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Vv62J4Xqt9w()
        {
            this.swY2JUxrZHZ.Clear();
        }

        public ReportPage Page =>
            this.hbg2JChbbGr.Page as ReportPage;

        public FastReport.Design.Designer Designer =>
            this.hbg2JChbbGr.Designer;

        private enum VDcDh4aqKOlaOji59ap
        {
        }

        private class VFDfvwa0hbARM5yN0Fu
        {
            public ReportComponentBase cFY2JGdIWKu;
            public uPQ4GLaP2IhnpGCMkDD.VDcDh4aqKOlaOji59ap IeT2J3HFIII;
            public bool MbX2JWnNv7s;
        }
    }
}

