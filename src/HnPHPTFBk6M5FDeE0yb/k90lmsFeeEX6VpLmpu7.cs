namespace HnPHPTFBk6M5FDeE0yb
{
    using CKIeCBFuLJi9DniutsX;
    using FastReport;
    using FastReport.Design;
    using FastReport.Design.StandardDesigner;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Forms;
    using FastReport.Utils;
    using l3A2VG0aJCyPp8rDfoU;
    using MdgETwqrOUXnU0ApFmc;
    using n4RD3KHmo5SVOGUsul6;
    using NsBvDvq9yqqmlar8hD0;
    using System;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using VJJxdEdrBUy1gd7nso7;

    internal class k90lmsFeeEX6VpLmpu7 : GP1vqyHlpY8WBAOSwum
    {
        private qFbgOpdi6hHQJew3WwL VEaIlFT9seG;
        private ButtonItem uBGIlDm13Fh;
        private ButtonItem iFpIlqU4owZ;
        private ButtonItem gy2IlKiciFR;
        private ButtonItem umHIlaSyqHT;
        private ButtonItem NvTIlm8Kkax;
        private ButtonItem jk3Il0jP3Iw;
        private ButtonItem BjCIlPuL7Hg;
        private ButtonItem c2MIlH1qo0P;
        private ButtonItem aSHIlxjLgvD;
        private ButtonItem JVkIlf0KXb5;
        private ButtonItem A5OIlQp4ymm;
        private ButtonItem qFBIldsAROT;
        private ButtonItem mMSIl6q1a7U;
        private ButtonItem eVpIlBx3J2W;
        private ButtonItem IEUIlyNFLcm;
        private ButtonItem SDlIlui0EIy;
        private ButtonItem uNoIlr7i0JT;
        private ButtonItem PrgIlcywCia;
        private ButtonItem iZ9IlJchwqv;
        private ButtonItem jf7Ilzy2vNA;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public k90lmsFeeEX6VpLmpu7(Designer  ) : base( )
        {
            base.Name = "Report";
            this.VEaIlFT9seG = new qFbgOpdi6hHQJew3WwL(this);
            this.VEaIlFT9seG.Dock = DockStyle.Fill;
            base.Controls.Add(this.VEaIlFT9seG);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AGIIl973tUM(object  , EventArgs  )
        {
            ReportPage page = base.Page as ReportPage;
            if (!(  as ButtonItem).get_Checked())
            {
                page.PageFooter = null;
            }
            else
            {
                page.PageFooter = new PageFooterBand();
                this.HUmIl7nyR73(page.PageFooter);
            }
            this.K5tIl4RsWmX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void avUIlESETN9(object  , EventArgs  )
        {
            ReportPage page = base.Page as ReportPage;
            if (!(  as ButtonItem).get_Checked())
            {
                page.ReportSummary = null;
            }
            else
            {
                page.ReportSummary = new ReportSummaryBand();
                this.HUmIl7nyR73(page.ReportSummary);
            }
            this.K5tIl4RsWmX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ayGIlSr22sv()
        {
            if (this.uBGIlDm13Fh != null)
            {
                MyRes res = new MyRes("Designer,Menu,View");
                this.uBGIlDm13Fh.set_Text(res.Get("Grid"));
                this.iFpIlqU4owZ.set_Text(res.Get("Guides"));
                this.NvTIlm8Kkax.set_Text(res.Get("AutoGuides"));
                this.gy2IlKiciFR.set_Text(res.Get("DeleteHGuides"));
                this.umHIlaSyqHT.set_Text(res.Get("DeleteVGuides"));
                this.jk3Il0jP3Iw.set_Text(res.Get("Units"));
                res = new MyRes("Forms,ReportPageOptions");
                this.BjCIlPuL7Hg.set_Text(res.Get("Millimeters"));
                this.c2MIlH1qo0P.set_Text(res.Get("Centimeters"));
                this.aSHIlxjLgvD.set_Text(res.Get("Inches"));
                this.JVkIlf0KXb5.set_Text(res.Get("HundrethsOfInch"));
                res = new MyRes("Designer,Menu,Report");
                this.PrgIlcywCia.set_Text(res.Get("Bands"));
                this.iZ9IlJchwqv.set_Text(res.Get("GroupExpert"));
                this.jf7Ilzy2vNA.set_Text(res.Get("Styles"));
                res = new MyRes("Objects,Bands");
                this.A5OIlQp4ymm.set_Text(res.Get("ReportTitle"));
                this.qFBIldsAROT.set_Text(res.Get("ReportSummary"));
                this.mMSIl6q1a7U.set_Text(res.Get("PageHeader"));
                this.eVpIlBx3J2W.set_Text(res.Get("PageFooter"));
                this.IEUIlyNFLcm.set_Text(res.Get("ColumnHeader"));
                this.SDlIlui0EIy.set_Text(res.Get("ColumnFooter"));
                this.uNoIlr7i0JT.set_Text(res.Get("Overlay"));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aZZIl3uwHwt(object  , EventArgs  )
        {
            ReportPage page = base.Page as ReportPage;
            if (!(  as ButtonItem).get_Checked())
            {
                page.ColumnFooter = null;
            }
            else
            {
                page.ColumnFooter = new ColumnFooterBand();
                this.HUmIl7nyR73(page.ColumnFooter);
            }
            this.K5tIl4RsWmX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void CancelPaste()
        {
            this.YRsIlePsjST().Jf82KIXBrhX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cjCIlR20iWF(object  , EventArgs  )
        {
            using (FmvSKnFQmVGWNh4sHiD id = new FmvSKnFQmVGWNh4sHiD(base.Designer))
            {
                id.Page = base.Page as ReportPage;
                id.ShowDialog();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void drSIl1LBoc9(object  , PopupOpenEventArgs  )
        {
            bool enabled = base.Designer.cmdInsertBand.Enabled;
            this.PrgIlcywCia.set_Enabled(enabled);
            this.iZ9IlJchwqv.set_Enabled(enabled);
            ReportPage page = base.Page as ReportPage;
            bool flag2 = !ReferenceEquals(page.Subreport, null);
            this.A5OIlQp4ymm.set_Enabled(enabled && !flag2);
            this.qFBIldsAROT.set_Enabled(enabled && !flag2);
            this.mMSIl6q1a7U.set_Enabled(enabled && !flag2);
            this.eVpIlBx3J2W.set_Enabled(enabled && !flag2);
            this.IEUIlyNFLcm.set_Enabled(enabled && !flag2);
            this.SDlIlui0EIy.set_Enabled(enabled && !flag2);
            this.uNoIlr7i0JT.set_Enabled(enabled && !flag2);
            this.A5OIlQp4ymm.set_Checked(!ReferenceEquals(page.ReportTitle, null));
            this.qFBIldsAROT.set_Checked(!ReferenceEquals(page.ReportSummary, null));
            this.mMSIl6q1a7U.set_Checked(!ReferenceEquals(page.PageHeader, null));
            this.eVpIlBx3J2W.set_Checked(!ReferenceEquals(page.PageFooter, null));
            this.IEUIlyNFLcm.set_Checked(!ReferenceEquals(page.ColumnHeader, null));
            this.SDlIlui0EIy.set_Checked(!ReferenceEquals(page.ColumnFooter, null));
            this.uNoIlr7i0JT.set_Checked(!ReferenceEquals(page.Overlay, null));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eYaIlWnZ85E(object  , EventArgs  )
        {
            ReportPage page = base.Page as ReportPage;
            if (!(  as ButtonItem).get_Checked())
            {
                page.Overlay = null;
            }
            else
            {
                page.Overlay = new OverlayBand();
                this.HUmIl7nyR73(page.Overlay);
            }
            this.K5tIl4RsWmX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gB3IlOXq7hX(object  , PopupOpenEventArgs  )
        {
            this.uBGIlDm13Fh.set_Checked(gUg4C6qLiXjp1Emnhq7.doP2Kehajyr);
            this.iFpIlqU4owZ.set_Checked(gUg4C6qLiXjp1Emnhq7.npk2KwJpjKg);
            bool flag = gUg4C6qLiXjp1Emnhq7.H0l2KDC1dJV;
            this.NvTIlm8Kkax.set_Checked(flag);
            this.gy2IlKiciFR.set_Enabled(!flag);
            this.umHIlaSyqHT.set_Enabled(!flag);
            this.BjCIlPuL7Hg.set_Checked(gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.Millimeters);
            this.c2MIlH1qo0P.set_Checked(gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.Centimeters);
            this.aSHIlxjLgvD.set_Checked(gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.Inches);
            this.JVkIlf0KXb5.set_Checked(gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.HundrethsOfInch);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gbQIlXwit2Q()
        {
            if (base.Page.Name == "")
            {
                this.Text = base.Page.ClassName + (base.Page.ZOrder + 1).ToString();
            }
            else
            {
                this.Text = base.Page.Name;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GcBIlT2mPEn(object  , EventArgs  )
        {
            this.YRsIlePsjST().dvS2KV7sxdH();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override DesignerOptionsPage GetOptionsPage() => 
            new e9Mx0y001uBCy5CZdeT(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Base GetParentForPastedObjects() => 
            this.YRsIlePsjST().eth2K5wSlxr();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void H8hIltj6Gm2(object  , EventArgs  )
        {
            if (  == this.BjCIlPuL7Hg)
            {
                gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.VYt2fIR7EeG(PageUnits.Millimeters);
            }
            else if (  == this.c2MIlH1qo0P)
            {
                gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.VYt2fIR7EeG(PageUnits.Centimeters);
            }
            else if (  == this.aSHIlxjLgvD)
            {
                gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.VYt2fIR7EeG(PageUnits.Inches);
            }
            else
            {
                gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.VYt2fIR7EeG(PageUnits.HundrethsOfInch);
            }
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HJoIliXN4rM()
        {
            if (base.Designer is DesignerControl)
            {
                DesignerMenu mainMenu = (base.Designer as DesignerControl).MainMenu;
                mainMenu.miView.remove_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.gB3IlOXq7hX));
                mainMenu.miReport.remove_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.drSIl1LBoc9));
                if (this.uBGIlDm13Fh != null)
                {
                    mainMenu.miView.get_SubItems().Remove(this.uBGIlDm13Fh);
                    mainMenu.miView.get_SubItems().Remove(this.iFpIlqU4owZ);
                    mainMenu.miView.get_SubItems().Remove(this.NvTIlm8Kkax);
                    mainMenu.miView.get_SubItems().Remove(this.gy2IlKiciFR);
                    mainMenu.miView.get_SubItems().Remove(this.umHIlaSyqHT);
                    mainMenu.miView.get_SubItems().Remove(this.jk3Il0jP3Iw);
                    this.uBGIlDm13Fh.Dispose();
                    this.iFpIlqU4owZ.Dispose();
                    this.NvTIlm8Kkax.Dispose();
                    this.gy2IlKiciFR.Dispose();
                    this.umHIlaSyqHT.Dispose();
                    this.jk3Il0jP3Iw.Dispose();
                    mainMenu.miReport.get_SubItems().Remove(this.PrgIlcywCia);
                    mainMenu.miReport.get_SubItems().Remove(this.jf7Ilzy2vNA);
                    mainMenu.miReport.get_SubItems().Remove(this.iZ9IlJchwqv);
                    mainMenu.miReport.get_SubItems().Remove(this.A5OIlQp4ymm);
                    mainMenu.miReport.get_SubItems().Remove(this.mMSIl6q1a7U);
                    mainMenu.miReport.get_SubItems().Remove(this.IEUIlyNFLcm);
                    mainMenu.miReport.get_SubItems().Remove(this.SDlIlui0EIy);
                    mainMenu.miReport.get_SubItems().Remove(this.qFBIldsAROT);
                    mainMenu.miReport.get_SubItems().Remove(this.eVpIlBx3J2W);
                    mainMenu.miReport.get_SubItems().Remove(this.uNoIlr7i0JT);
                    this.PrgIlcywCia.Dispose();
                    this.jf7Ilzy2vNA.Dispose();
                    this.iZ9IlJchwqv.Dispose();
                    this.A5OIlQp4ymm.Dispose();
                    this.mMSIl6q1a7U.Dispose();
                    this.IEUIlyNFLcm.Dispose();
                    this.SDlIlui0EIy.Dispose();
                    this.qFBIldsAROT.Dispose();
                    this.eVpIlBx3J2W.Dispose();
                    this.uNoIlr7i0JT.Dispose();
                }
                this.uBGIlDm13Fh = null;
                this.iFpIlqU4owZ = null;
                this.NvTIlm8Kkax = null;
                this.gy2IlKiciFR = null;
                this.umHIlaSyqHT = null;
                this.jk3Il0jP3Iw = null;
                this.PrgIlcywCia = null;
                this.jf7Ilzy2vNA = null;
                this.iZ9IlJchwqv = null;
                this.A5OIlQp4ymm = null;
                this.mMSIl6q1a7U = null;
                this.IEUIlyNFLcm = null;
                this.SDlIlui0EIy = null;
                this.qFBIldsAROT = null;
                this.eVpIlBx3J2W = null;
                this.uNoIlr7i0JT = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void HUmIl7nyR73(BandBase  )
        {
             .CreateUniqueName();
             .Height =  .GetPreferredSize().Height;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HZYIlMAQgFH()
        {
            if (base.Designer is DesignerControl)
            {
                DesignerMenu mainMenu = (base.Designer as DesignerControl).MainMenu;
                this.uBGIlDm13Fh = mainMenu.CreateMenuItem(new EventHandler(this.ShfIlvrRULT));
                this.uBGIlDm13Fh.set_AutoCheckOnClick(true);
                this.uBGIlDm13Fh.set_BeginGroup(true);
                this.iFpIlqU4owZ = mainMenu.CreateMenuItem(new EventHandler(this.q8tIlNMQAdi));
                this.iFpIlqU4owZ.set_AutoCheckOnClick(true);
                this.NvTIlm8Kkax = mainMenu.CreateMenuItem(new EventHandler(this.tFvIlLS9urX));
                this.NvTIlm8Kkax.set_AutoCheckOnClick(true);
                this.gy2IlKiciFR = mainMenu.CreateMenuItem(new EventHandler(this.GcBIlT2mPEn));
                this.umHIlaSyqHT = mainMenu.CreateMenuItem(new EventHandler(this.yUoIlsIulVd));
                this.jk3Il0jP3Iw = mainMenu.CreateMenuItem();
                this.jk3Il0jP3Iw.set_BeginGroup(true);
                this.BjCIlPuL7Hg = mainMenu.CreateMenuItem(new EventHandler(this.H8hIltj6Gm2));
                this.BjCIlPuL7Hg.set_AutoCheckOnClick(true);
                this.c2MIlH1qo0P = mainMenu.CreateMenuItem(new EventHandler(this.H8hIltj6Gm2));
                this.c2MIlH1qo0P.set_AutoCheckOnClick(true);
                this.aSHIlxjLgvD = mainMenu.CreateMenuItem(new EventHandler(this.H8hIltj6Gm2));
                this.aSHIlxjLgvD.set_AutoCheckOnClick(true);
                this.JVkIlf0KXb5 = mainMenu.CreateMenuItem(new EventHandler(this.H8hIltj6Gm2));
                this.JVkIlf0KXb5.set_AutoCheckOnClick(true);
                BaseItem[] itemArray = new BaseItem[] { this.BjCIlPuL7Hg, this.c2MIlH1qo0P, this.aSHIlxjLgvD, this.JVkIlf0KXb5 };
                this.jk3Il0jP3Iw.get_SubItems().AddRange(itemArray);
                this.PrgIlcywCia = mainMenu.CreateMenuItem(new EventHandler(this.cjCIlR20iWF));
                this.PrgIlcywCia.set_BeginGroup(true);
                this.iZ9IlJchwqv = mainMenu.CreateMenuItem(Res.GetImage(0x56), new EventHandler(this.OicIlCYfGIv));
                this.jf7Ilzy2vNA = mainMenu.CreateMenuItem(Res.GetImage(0x57), new EventHandler(base.Designer.cmdReportStyles.Invoke));
                this.A5OIlQp4ymm = mainMenu.CreateMenuItem(Res.GetImage(0x9a), new EventHandler(this.kHKIlj3X4jJ));
                this.A5OIlQp4ymm.set_AutoCheckOnClick(true);
                this.qFBIldsAROT = mainMenu.CreateMenuItem(Res.GetImage(0x9b), new EventHandler(this.avUIlESETN9));
                this.qFBIldsAROT.set_AutoCheckOnClick(true);
                this.mMSIl6q1a7U = mainMenu.CreateMenuItem(Res.GetImage(0x9c), new EventHandler(this.Q6ZIlU0NZp7));
                this.mMSIl6q1a7U.set_AutoCheckOnClick(true);
                this.eVpIlBx3J2W = mainMenu.CreateMenuItem(Res.GetImage(0x9d), new EventHandler(this.AGIIl973tUM));
                this.eVpIlBx3J2W.set_AutoCheckOnClick(true);
                this.IEUIlyNFLcm = mainMenu.CreateMenuItem(Res.GetImage(0x9e), new EventHandler(this.VKMIlGwo8GH));
                this.IEUIlyNFLcm.set_AutoCheckOnClick(true);
                this.SDlIlui0EIy = mainMenu.CreateMenuItem(Res.GetImage(0x9f), new EventHandler(this.aZZIl3uwHwt));
                this.SDlIlui0EIy.set_AutoCheckOnClick(true);
                this.uNoIlr7i0JT = mainMenu.CreateMenuItem(Res.GetImage(0xa6), new EventHandler(this.eYaIlWnZ85E));
                this.uNoIlr7i0JT.set_AutoCheckOnClick(true);
                int index = mainMenu.miView.get_SubItems().IndexOf(mainMenu.miViewOptions);
                mainMenu.miView.get_SubItems().Insert(index, this.uBGIlDm13Fh);
                mainMenu.miView.get_SubItems().Insert(index + 1, this.iFpIlqU4owZ);
                mainMenu.miView.get_SubItems().Insert(index + 2, this.NvTIlm8Kkax);
                mainMenu.miView.get_SubItems().Insert(index + 3, this.gy2IlKiciFR);
                mainMenu.miView.get_SubItems().Insert(index + 4, this.umHIlaSyqHT);
                mainMenu.miView.get_SubItems().Insert(index + 5, this.jk3Il0jP3Iw);
                index = 0;
                mainMenu.miReport.get_SubItems().Insert(index, this.A5OIlQp4ymm);
                mainMenu.miReport.get_SubItems().Insert(index + 1, this.qFBIldsAROT);
                mainMenu.miReport.get_SubItems().Insert(index + 2, this.mMSIl6q1a7U);
                mainMenu.miReport.get_SubItems().Insert(index + 3, this.eVpIlBx3J2W);
                mainMenu.miReport.get_SubItems().Insert(index + 4, this.IEUIlyNFLcm);
                mainMenu.miReport.get_SubItems().Insert(index + 5, this.SDlIlui0EIy);
                mainMenu.miReport.get_SubItems().Insert(index + 6, this.uNoIlr7i0JT);
                mainMenu.miReport.get_SubItems().Insert(index + 7, this.PrgIlcywCia);
                mainMenu.miReport.get_SubItems().Insert(index + 8, this.iZ9IlJchwqv);
                mainMenu.miReport.get_SubItems().Insert(index + 9, this.jf7Ilzy2vNA);
                mainMenu.miView.add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.gB3IlOXq7hX));
                mainMenu.miReport.add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.drSIl1LBoc9));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void K5tIl4RsWmX()
        {
            base.Designer.SetModified(null, "ChangeReport");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kHKIlj3X4jJ(object  , EventArgs  )
        {
            ReportPage page = base.Page as ReportPage;
            if (!(  as ButtonItem).get_Checked())
            {
                page.ReportTitle = null;
            }
            else
            {
                page.ReportTitle = new ReportTitleBand();
                this.HUmIl7nyR73(page.ReportTitle);
            }
            this.K5tIl4RsWmX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.uhrIlwWTHwG().Structure.po729IXsKLC();
            this.ayGIlSr22sv();
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OicIlCYfGIv(object  , EventArgs  )
        {
            using (thsubTqi45gTE3F4qmR mr = new thsubTqi45gTE3F4qmR(base.Designer))
            {
                if (mr.ShowDialog() == DialogResult.OK)
                {
                    base.Designer.SetModified(null, "ChangeReport");
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void PageActivated()
        {
            base.PageActivated();
            this.HJoIliXN4rM();
            this.HZYIlMAQgFH();
            this.ayGIlSr22sv();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void PageDeactivated()
        {
            base.PageDeactivated();
            this.HJoIliXN4rM();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Paste(ObjectCollection  , InsertFrom  )
        {
            this.YRsIlePsjST().IUD2K2fd8Co( ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Q6ZIlU0NZp7(object  , EventArgs  )
        {
            ReportPage page = base.Page as ReportPage;
            if (!(  as ButtonItem).get_Checked())
            {
                page.PageHeader = null;
            }
            else
            {
                page.PageHeader = new PageHeaderBand();
                this.HUmIl7nyR73(page.PageHeader);
            }
            this.K5tIl4RsWmX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q8tIlNMQAdi(object  , EventArgs  )
        {
            gUg4C6qLiXjp1Emnhq7.npk2KwJpjKg = this.iFpIlqU4owZ.get_Checked();
            this.YRsIlePsjST().Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            string prop = Config.Root.FindItem("Designer").FindItem(base.Name).GetProp("BandStructureSplitter");
            if (prop != "")
            {
                this.uhrIlwWTHwG().SplitterDistance = int.Parse(prop);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            XmlItem item = Config.Root.FindItem("Designer").FindItem(base.Name);
            string str = "";
            switch (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx())
            {
                case PageUnits.Millimeters:
                    str = "Millimeters";
                    break;

                case PageUnits.Centimeters:
                    str = "Centimeters";
                    break;

                case PageUnits.Inches:
                    str = "Inches";
                    break;

                case PageUnits.HundrethsOfInch:
                    str = "HundrethsOfInch";
                    break;

                default:
                    break;
            }
            item.SetProp("Units", str);
            item.SetProp("SnapSizeMillimeters", gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSizeMillimeters.ToString(CultureInfo.InvariantCulture.NumberFormat));
            item.SetProp("SnapSizeCentimeters", gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSizeCentimeters.ToString(CultureInfo.InvariantCulture.NumberFormat));
            item.SetProp("SnapSizeInches", gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSizeInches.ToString(CultureInfo.InvariantCulture.NumberFormat));
            item.SetProp("SnapSizeHundrethsOfInch", gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSizeHundrethsOfInch.ToString(CultureInfo.InvariantCulture.NumberFormat));
            item.SetProp("ShowGrid", gUg4C6qLiXjp1Emnhq7.doP2Kehajyr ? "1" : "0");
            item.SetProp("SnapToGrid", gUg4C6qLiXjp1Emnhq7.SBA2KbOi1Tm ? "1" : "0");
            item.SetProp("DottedGrid", gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.Dotted ? "1" : "0");
            item.SetProp("MarkerStyle", gUg4C6qLiXjp1Emnhq7.vhr2KF8YKOj.ToString());
            item.SetProp("BandStructureSplitter", this.uhrIlwWTHwG().SplitterDistance.ToString());
            item.SetProp("Scale", gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx.ToString());
            item.SetProp("AutoGuides", gUg4C6qLiXjp1Emnhq7.H0l2KDC1dJV ? "1" : "0");
            item.SetProp("ClassicView", gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM ? "1" : "0");
            item.SetProp("EditAfterInsert", gUg4C6qLiXjp1Emnhq7.lr52KKwGX83 ? "1" : "0");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SelectAll()
        {
            this.YRsIlePsjST().hG02K8Iri0W();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SelectionChanged()
        {
            base.SelectionChanged();
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ShfIlvrRULT(object  , EventArgs  )
        {
            gUg4C6qLiXjp1Emnhq7.doP2Kehajyr = this.uBGIlDm13Fh.get_Checked();
            this.YRsIlePsjST().Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tFvIlLS9urX(object  , EventArgs  )
        {
            gUg4C6qLiXjp1Emnhq7.H0l2KDC1dJV = this.NvTIlm8Kkax.get_Checked();
            this.YRsIlePsjST().Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public qFbgOpdi6hHQJew3WwL uhrIlwWTHwG() => 
            this.VEaIlFT9seG;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateContent()
        {
            if (!base.JEw2oejS3TK())
            {
                base.UpdateContent();
                this.gbQIlXwit2Q();
                this.uhrIlwWTHwG().Structure.Pda29kIAYxr.Enabled = base.Designer.cmdInsertBand.Enabled;
                this.uhrIlwWTHwG().L9ywFniowg(!gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM);
                this.uhrIlwWTHwG().Refresh();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateUIStyle()
        {
            this.VEaIlFT9seG.o26wDl7XrQ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VKMIlGwo8GH(object  , EventArgs  )
        {
            ReportPage page = base.Page as ReportPage;
            if (!(  as ButtonItem).get_Checked())
            {
                page.ColumnHeader = null;
            }
            else
            {
                page.ColumnHeader = new ColumnHeaderBand();
                this.HUmIl7nyR73(page.ColumnHeader);
            }
            this.K5tIl4RsWmX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public gUg4C6qLiXjp1Emnhq7 YRsIlePsjST() => 
            this.VEaIlFT9seG.hXXwPRPmX8();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yUoIlsIulVd(object  , EventArgs  )
        {
            this.YRsIlePsjST().DHv2KoXqeXf();
        }
    }
}

