namespace AArxQqJQnH8NlhHfLTi
{
    using FastReport;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Export.Email;
    using FastReport.Preview;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using RUBZS80LQJG8GPdJ4g9;
    using System;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using W8ghEbFIOQHnqMeZ2fa;
    using x1jdgraLLetYcoBEfqs;
    using ycPcqsGbu0eoVo85PQ4;
    using z6il8UJDuUg5UuMFniN;

    internal class hcMVmmJBpyXeaqwvuhv : TabItem
    {
        private KTaaTUGj19YiVEHsF0P oLbI1Nnp9YL;
        private PreviewControl IE0I1LKDmfT;
        private PreparedPages dq8I1TX8fll;
        private bool WBmI1sOL2gC;
        private UIStyle WtpI1t6AkAj;
        private FastReport.Report AStI1RtXmPk;
        private ReportPage a1NI1CMhrVM;
        private string TR3I1jKOEEc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public hcMVmmJBpyXeaqwvuhv(PreviewControl  , FastReport.Report  , string  , Hyperlink  )
        {
            this.IE0I1LKDmfT =  ;
            this.AStI1RtXmPk =  ;
            this.dq8I1TX8fll = (this.AStI1RtXmPk == null) ? new PreparedPages(null) : this.AStI1RtXmPk.PreparedPages;
            this.oLbI1Nnp9YL = new KTaaTUGj19YiVEHsF0P(this);
            this.oLbI1Nnp9YL.Dock = DockStyle.Fill;
            base.set_AttachedControl(this.oLbI1Nnp9YL);
            this.UbSI4TFBsGG( );
            base.set_Text( );
            this.Zoom =  .Zoom;
            this.Style =  .UIStyle;
            this.VFbI4q9g1Kh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void amNI4eUCKqA(string  )
        {
            if (!this.WqLI1iP4mqQ())
            {
                this.dq8I1TX8fll.Save( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void aogI4a9waci()
        {
            this.MD5I1kZ0FXN(this.LHxI1leobLy() + 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void BoqI4DKvLTC()
        {
            EmailExport export = new EmailExport(this.Report) {
                Account = Config.EmailSettings,
                Address = this.Report.EmailSettings.kNG2EVFWHKq(),
                CC = this.Report.EmailSettings.pEa2Ept76VV(),
                Subject = this.Report.EmailSettings.Subject,
                MessageBody = this.Report.EmailSettings.Message
            };
            if (export.ShowDialog() == DialogResult.OK)
            {
                Application.DoEvents();
                try
                {
                    export.SendEmail(this.Report);
                }
                catch (Exception exception1)
                {
                    Dyta3Wx934djXSeCRgt.trRSE409WX(exception1.Message);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CHvI4hqHikf(string  )
        {
            using (FileStream stream = new FileStream( , FileMode.Open, FileAccess.Read))
            {
                this.Yh8I4FHb5GR(stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            base.Dispose( );
            if ( )
            {
                this.oLbI1Nnp9YL.Dispose();
                this.dq8I1TX8fll.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Em1I4RQojyg()
        {
            this.HNWI1VbA7Of().FFEgZhWNl5r();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void eY1I4tCJuYQ()
        {
            this.AStI1RtXmPk.tUtgMUC21mD(this.dq8I1TX8fll);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void G0mI4HR7FZd()
        {
            if (!this.WqLI1iP4mqQ())
            {
                this.HNWI1VbA7Of().Ks3gZaagORu();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void gFJI4uVphsd()
        {
            if (!this.WqLI1iP4mqQ())
            {
                using (CHxyQEFKZ498KFRlOBQ lobq = new CHxyQEFKZ498KFRlOBQ())
                {
                    ReportPage newPage = this.dq8I1TX8fll.GetPage(this.LHxI1leobLy() - 1);
                    lobq.Page = newPage;
                    ReportPage originalComponent = newPage.OriginalComponent.OriginalComponent as ReportPage;
                    if (originalComponent == null)
                    {
                        lobq.t7hI57sNbjC(false);
                    }
                    if (lobq.ShowDialog() == DialogResult.OK)
                    {
                        this.Lv0I49XnZ0D();
                        if (!lobq.ApplyToAll)
                        {
                            this.dq8I1TX8fll.ModifyPage(this.LHxI1leobLy() - 1, newPage);
                            this.Em1I4RQojyg();
                        }
                        else
                        {
                            originalComponent.Landscape = newPage.Landscape;
                            originalComponent.PaperWidth = newPage.PaperWidth;
                            originalComponent.PaperHeight = newPage.PaperHeight;
                            originalComponent.LeftMargin = newPage.LeftMargin;
                            originalComponent.TopMargin = newPage.TopMargin;
                            originalComponent.RightMargin = newPage.RightMargin;
                            originalComponent.BottomMargin = newPage.BottomMargin;
                            this.k2eI4jxxJ3l();
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool GhCI46JHh3o() => 
            !this.WqLI1iP4mqQ() ? ((this.weNI12JPRlR() != null) && this.weNI12JPRlR().fsSI19iam2G()) : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void h6fI4s3kDxQ(object  , FormClosedEventArgs  )
        {
            (  as QvWJLFawjMjZcKYOGFC).Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private KTaaTUGj19YiVEHsF0P HNWI1VbA7Of() => 
            this.oLbI1Nnp9YL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void hwRI1IQi3kc(myZkrMJuwQDuJN1oD0q  )
        {
            this.HNWI1VbA7Of().qyMg22bcr7X( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void IlaI4bnWPJ1(Stream  )
        {
            if (!this.WqLI1iP4mqQ())
            {
                this.dq8I1TX8fll.Save( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void jHhI4xc5L0U()
        {
            if (!this.WqLI1iP4mqQ())
            {
                this.HNWI1VbA7Of().pOtgZmWqwyt();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void k2eI4jxxJ3l()
        {
            this.HNWI1VbA7Of().cbfgZqnc2NU();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void kunI4GHsxWY()
        {
            this.HNWI1VbA7Of().n4NgZKiVpB7();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int LHxI1leobLy() => 
            this.HNWI1VbA7Of().rJtgZBO6nGq();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Lv0I49XnZ0D()
        {
            this.HNWI1VbA7Of().Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void MD5I1kZ0FXN(int  )
        {
            this.HNWI1VbA7Of().uwwgZyC8hNi( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool mUEI43Jw2no() => 
            !this.WqLI1iP4mqQ() ? this.dq8I1TX8fll.LbbI29j7jeT(this.LHxI1leobLy()) : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool NodI17Yy81E() => 
            this.WBmI1sOL2gC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void O2mI4UdteXT()
        {
            this.HNWI1VbA7Of().Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool OklI4dXrFse(string  , bool  , bool  ) => 
            !this.WqLI1iP4mqQ() ? ((this.weNI12JPRlR() != null) && this.weNI12JPRlR().NiAI1UqxvUC( ,  ,  )) : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void pd7I4wZC801()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,PreparedReport");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.CHvI4hqHikf(dialog.FileName);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PdiI4fXjBK7()
        {
            if (!this.WqLI1iP4mqQ())
            {
                QvWJLFawjMjZcKYOGFC ckyogfc = new QvWJLFawjMjZcKYOGFC {
                    Owner = this.IE0I1LKDmfT.FindForm()
                };
                ckyogfc.af4IISiynmW(this);
                ckyogfc.FormClosed += new FormClosedEventHandler(this.h6fI4s3kDxQ);
                ckyogfc.Show();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void qtpI4BMVd15()
        {
            if (!this.WqLI1iP4mqQ())
            {
                using (FastReport.Report report = new FastReport.Report())
                {
                    ReportPage page = this.dq8I1TX8fll.GetPage(this.LHxI1leobLy() - 1);
                    OverlayBand band = new OverlayBand {
                        Name = "Overlay",
                        Width = ((page.PaperWidth - page.LeftMargin) - page.RightMargin) * Units.Millimeters,
                        Height = ((page.PaperHeight - page.TopMargin) - page.BottomMargin) * Units.Millimeters
                    };
                    foreach (Base base2 in page.AllObjects)
                    {
                        if (base2 is BandBase)
                        {
                            BandBase base3 = base2 as BandBase;
                            if (base3.edP2orWUhn6() || base3.u9D2oJZvhsp())
                            {
                                TextObject obj2 = new TextObject {
                                    Bounds = base3.Bounds,
                                    Border = base3.Border.Clone(),
                                    Fill = base3.Fill.Clone()
                                };
                                band.Objects.Add(obj2);
                            }
                            for (int i = 0; i < base3.Objects.Count; i++)
                            {
                                ReportComponentBase base4 = base3.Objects[i];
                                if (!(base4 is BandBase))
                                {
                                    base4.Anchor = AnchorStyles.Left | AnchorStyles.Top;
                                    base4.Dock = DockStyle.None;
                                    base4.Left = base4.AbsLeft;
                                    base4.Top = base4.AbsTop;
                                    band.Objects.Add(base4);
                                    i--;
                                }
                            }
                        }
                    }
                    page.Clear();
                    page.Overlay = band;
                    report.Pages.Add(page);
                    page.SetReport(report);
                    page.M4BMDHRdt(false);
                    if (report.vyMgMWgCfGN())
                    {
                        page = report.Pages[0] as ReportPage;
                        this.dq8I1TX8fll.ModifyPage(this.LHxI1leobLy() - 1, page);
                        this.Lv0I49XnZ0D();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void R7OI4mGObav()
        {
            this.MD5I1kZ0FXN(this.uKkI15hY6S6());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RUyI4P20b3d()
        {
            if (!this.WqLI1iP4mqQ())
            {
                this.Zoom -= 0.25f;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void t5wI4y7RaWE()
        {
            if (!this.WqLI1iP4mqQ())
            {
                ReportPage newPage = this.dq8I1TX8fll.GetPage(this.LHxI1leobLy() - 1);
                using (KrcFSW0wJoTlv5Idbmd idbmd = new KrcFSW0wJoTlv5Idbmd())
                {
                    idbmd.Watermark = newPage.Watermark;
                    if (idbmd.ShowDialog() == DialogResult.OK)
                    {
                        if (!idbmd.ApplyToAll)
                        {
                            newPage.Watermark = idbmd.Watermark;
                            this.dq8I1TX8fll.ModifyPage(this.LHxI1leobLy() - 1, newPage);
                            this.Lv0I49XnZ0D();
                        }
                        else
                        {
                            ReportPage originalComponent = newPage.OriginalComponent.OriginalComponent as ReportPage;
                            if (originalComponent == null)
                            {
                                this.dq8I1TX8fll.j6JI2Lv9qne(idbmd.Watermark);
                                this.Lv0I49XnZ0D();
                            }
                            else
                            {
                                originalComponent.Watermark = idbmd.Watermark.Clone();
                                this.k2eI4jxxJ3l();
                            }
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void tDsI4WaLhWy()
        {
            if (!this.WqLI1iP4mqQ())
            {
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.FileName = Path.GetFileNameWithoutExtension(Path.GetFileName(this.Report.FileName)) + ".fpx";
                    dialog.Filter = Res.Get("FileFilters,PreparedReport");
                    dialog.DefaultExt = "fpx";
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        this.amNI4eUCKqA(dialog.FileName);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void TnII40Emujb()
        {
            if (!this.WqLI1iP4mqQ())
            {
                this.Zoom += 0.25f;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PreparedPages tQDI1YSqcOq() => 
            this.dq8I1TX8fll;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UbSI4TFBsGG(Hyperlink  )
        {
            if (  != null)
            {
                this.TR3I1jKOEEc =  .Value;
                if ( .Kind == HyperlinkKind.DetailPage)
                {
                    this.a1NI1CMhrVM = this.Report.FindObject( .DetailPageName) as ReportPage;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int uKkI15hY6S6() => 
            this.HNWI1VbA7Of().GOKgZr5aOgb();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool VayI4QZlLf2(string  , bool  , bool  )
        {
            if (this.WqLI1iP4mqQ())
            {
                return false;
            }
            this.hwRI1IQi3kc(new myZkrMJuwQDuJN1oD0q(this));
            return this.weNI12JPRlR().ByOI1EroqdG( ,  ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void VFbI4q9g1Kh()
        {
            this.MD5I1kZ0FXN(1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportPage vnRI4cJXVLn() => 
            this.a1NI1CMhrVM;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public myZkrMJuwQDuJN1oD0q weNI12JPRlR() => 
            this.HNWI1VbA7Of().KeOg2ZTVjHb();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool WqLI1iP4mqQ() => 
            this.HNWI1VbA7Of().LLvg2Y7U5i9();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void XbcI4CcFJ4e(int  , PointF  )
        {
            this.HNWI1VbA7Of().XRogZDKWUbw( ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void yasI14k9q4r(bool  )
        {
            this.WBmI1sOL2gC =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Yh8I4FHb5GR(Stream  )
        {
            this.dq8I1TX8fll.Load( );
            this.Em1I4RQojyg();
            this.VFbI4q9g1Kh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void YHQI4EDKFdp(TabControl  )
        {
             .Controls.Add(this.HNWI1VbA7Of());
             .get_Tabs().Add(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void zcPI4KedxAR()
        {
            this.MD5I1kZ0FXN(this.LHxI1leobLy() - 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string zOFI4ziuwWu() => 
            this.TR3I1jKOEEc;

        public FastReport.Report Report =>
            this.AStI1RtXmPk;

        public PreviewControl Preview =>
            this.IE0I1LKDmfT;

        public float Zoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HNWI1VbA7Of().Zoom;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HNWI1VbA7Of().Zoom = value;
        }

        public UIStyle Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WtpI1t6AkAj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.WtpI1t6AkAj = value;
                this.HNWI1VbA7Of().set_ColorSchemeStyle(UIStyleUtils.GetDotNetBarStyle(value));
                this.HNWI1VbA7Of().set_Office2007ColorTable(UIStyleUtils.GetOffice2007ColorScheme(value));
                this.HNWI1VbA7Of().BackColor = this.Preview.BackColor;
            }
        }
    }
}

