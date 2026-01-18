namespace rkuhiI0EPKMCFW416FR
{
    using BXOGfgFjve9LrSu4rkC;
    using FastReport;
    using FastReport.Controls;
    using FastReport.Design;
    using FastReport.Forms;
    using FastReport.Utils;
    using QZRtWPyBqsx1PeNvFgN;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class eBQQGC0ZG0kPvFkl40W : BaseDialogForm
    {
        private IContainer KDp26EaxiHf;
        private PageControl TwO26UypVVw;
        private PageControlPage EH3269jwp6J;
        private PageControlPage CoR26GrMNiM;
        private PageControlPage okc263bhSQU;
        private TextBox TKt26WgOJUk;
        private Label pqx26eNjubL;
        private Label hhM26bcQn5D;
        private TextBoxButton XiQ26wlyZAG;
        private Label lXT26hJ7VcH;
        private PageControlPage RD626Fct7iU;
        private Label YCj26DK9fnL;
        private TextBoxButton YuH26q1tckp;
        private Label a2226KcGnpY;
        private PageControlPage NMH26aFAiPf;
        private PageControlPage GFC26mhbRmV;
        private Label BsL260OGjyP;
        private Label WbX26PbZ5dp;
        private GyYYWqyeRmNFlXXkFBl qS626HG4OXK;
        private y7Cd1DF3gYZIe91WiHD PAF26xP7qhj;
        private y7Cd1DF3gYZIe91WiHD eY626fmfBjp;
        private TextBoxButton GMB26Qd4HfM;
        private Label z8v26dbLhIH;
        private Label AKU2660Hic3;
        private CheckBox ttY26BWp5Vi;
        private TextBoxButton HrF26yNruOT;
        private Label NyT26uhnM3P;
        private TextBoxButton k4e26rXkX5d;
        private Label snb26cGJbaA;
        private TextBoxButton jpf26JTQLP8;
        private TextBox GSJ26ziCMXS;
        private Label rUs2BZxRPw9;
        private Label ryO2B2LuaNN;
        private Panel gkU2BIcPeaF;
        private Label Bmy2BgkOGtx;
        private TextBoxButton X002BVfACmq;
        private TextBox yaf2BoAqgLX;
        private Label slV2BplRP10;
        private Label QZE2BYH2A5y;
        private TextBoxButton DFb2BAuRFt3;
        private TextBox PDB2BlJuJrZ;
        private Label wuv2BkbYdUt;
        private Label PpK2B8tEcdF;
        private TextBox EdA2B5I4wLn;
        private ReportComponentBase II22Bn7chBQ;
        private Hyperlink IQQ2BX5UTuG;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public eBQQGC0ZG0kPvFkl40W()
        {
            this.GpD26AF5OhQ();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool a1Y26tcGtFJ() => 
            false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void anU26vAY5Zm(ReportComponentBase  )
        {
            this.II22Bn7chBQ =  ;
            this.IQQ2BX5UTuG =  .Hyperlink;
            this.FxM26lB6POX();
            if (this.II22Bn7chBQ.FlagProvidesHyperlinkValue)
            {
                this.rJW26RcZV2c(true);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ayb268XnZmA(object  , EventArgs  )
        {
            string str = "";
            switch (this.TwO26UypVVw.ActivePageIndex)
            {
                case 0:
                    str = "HintUrl";
                    break;

                case 1:
                    str = "HintPageNumber";
                    break;

                case 2:
                    str = "HintBookmark";
                    break;

                case 3:
                    str = "HintReport";
                    break;

                case 4:
                    str = "HintReportPage";
                    break;

                case 5:
                    str = "HintCustom";
                    break;

                default:
                    break;
            }
            this.z8v26dbLhIH.Text = Res.Get("Forms,HyperlinkEditor," + str);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void C1C26MBbUi8(object  , EventArgs  )
        {
            this.HrF26yNruOT.Text = Editors.EditExpression(this.Report, this.HrF26yNruOT.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.KDp26EaxiHf != null))
            {
                this.KDp26EaxiHf.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FxM26lB6POX()
        {
            this.qS626HG4OXK.VIPgX2pND3Y(this.Report, typeof(ReportPage), this.wlO26OaAPPX().Page);
            this.eY626fmfBjp.Report = this.Report;
            switch (this.uEh26L9KMbf().Kind)
            {
                case HyperlinkKind.URL:
                    this.TwO26UypVVw.ActivePageIndex = 0;
                    this.TKt26WgOJUk.Text = this.uEh26L9KMbf().Value;
                    this.GMB26Qd4HfM.Text = this.uEh26L9KMbf().Expression;
                    return;

                case HyperlinkKind.PageNumber:
                    this.TwO26UypVVw.ActivePageIndex = 1;
                    this.EdA2B5I4wLn.Text = this.uEh26L9KMbf().Value;
                    this.HrF26yNruOT.Text = this.uEh26L9KMbf().Expression;
                    return;

                case HyperlinkKind.Bookmark:
                    this.TwO26UypVVw.ActivePageIndex = 2;
                    this.XiQ26wlyZAG.Text = this.uEh26L9KMbf().Value;
                    this.k4e26rXkX5d.Text = this.uEh26L9KMbf().Expression;
                    return;

                case HyperlinkKind.DetailReport:
                    this.TwO26UypVVw.ActivePageIndex = 3;
                    this.YuH26q1tckp.Text = this.uEh26L9KMbf().DetailReportName;
                    this.PAF26xP7qhj.Text = this.uEh26L9KMbf().ReportParameter;
                    this.yaf2BoAqgLX.Text = this.uEh26L9KMbf().Value;
                    this.X002BVfACmq.Text = this.uEh26L9KMbf().Expression;
                    return;

                case HyperlinkKind.DetailPage:
                    this.TwO26UypVVw.ActivePageIndex = 4;
                    this.qS626HG4OXK.SelectedItem = this.Report.FindObject(this.uEh26L9KMbf().DetailPageName);
                    this.eY626fmfBjp.Text = this.uEh26L9KMbf().ReportParameter;
                    this.PDB2BlJuJrZ.Text = this.uEh26L9KMbf().Value;
                    this.DFb2BAuRFt3.Text = this.uEh26L9KMbf().Expression;
                    return;

                case HyperlinkKind.Custom:
                    this.TwO26UypVVw.ActivePageIndex = 5;
                    this.GSJ26ziCMXS.Text = this.uEh26L9KMbf().Value;
                    this.jpf26JTQLP8.Text = this.uEh26L9KMbf().Expression;
                    return;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GpD26AF5OhQ()
        {
            this.TwO26UypVVw = new PageControl();
            this.EH3269jwp6J = new PageControlPage();
            this.GMB26Qd4HfM = new TextBoxButton();
            this.TKt26WgOJUk = new TextBox();
            this.AKU2660Hic3 = new Label();
            this.pqx26eNjubL = new Label();
            this.CoR26GrMNiM = new PageControlPage();
            this.EdA2B5I4wLn = new TextBox();
            this.HrF26yNruOT = new TextBoxButton();
            this.NyT26uhnM3P = new Label();
            this.hhM26bcQn5D = new Label();
            this.okc263bhSQU = new PageControlPage();
            this.k4e26rXkX5d = new TextBoxButton();
            this.snb26cGJbaA = new Label();
            this.XiQ26wlyZAG = new TextBoxButton();
            this.lXT26hJ7VcH = new Label();
            this.RD626Fct7iU = new PageControlPage();
            this.X002BVfACmq = new TextBoxButton();
            this.yaf2BoAqgLX = new TextBox();
            this.slV2BplRP10 = new Label();
            this.QZE2BYH2A5y = new Label();
            this.PAF26xP7qhj = new y7Cd1DF3gYZIe91WiHD();
            this.YCj26DK9fnL = new Label();
            this.YuH26q1tckp = new TextBoxButton();
            this.a2226KcGnpY = new Label();
            this.NMH26aFAiPf = new PageControlPage();
            this.DFb2BAuRFt3 = new TextBoxButton();
            this.PDB2BlJuJrZ = new TextBox();
            this.wuv2BkbYdUt = new Label();
            this.PpK2B8tEcdF = new Label();
            this.eY626fmfBjp = new y7Cd1DF3gYZIe91WiHD();
            this.qS626HG4OXK = new GyYYWqyeRmNFlXXkFBl();
            this.BsL260OGjyP = new Label();
            this.WbX26PbZ5dp = new Label();
            this.GFC26mhbRmV = new PageControlPage();
            this.jpf26JTQLP8 = new TextBoxButton();
            this.GSJ26ziCMXS = new TextBox();
            this.rUs2BZxRPw9 = new Label();
            this.ryO2B2LuaNN = new Label();
            this.z8v26dbLhIH = new Label();
            this.ttY26BWp5Vi = new CheckBox();
            this.gkU2BIcPeaF = new Panel();
            this.Bmy2BgkOGtx = new Label();
            this.TwO26UypVVw.SuspendLayout();
            this.EH3269jwp6J.SuspendLayout();
            this.CoR26GrMNiM.SuspendLayout();
            this.okc263bhSQU.SuspendLayout();
            this.RD626Fct7iU.SuspendLayout();
            this.NMH26aFAiPf.SuspendLayout();
            this.GFC26mhbRmV.SuspendLayout();
            this.gkU2BIcPeaF.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x18c, 0x16c);
            base.btnCancel.Location = new Point(0x1dc, 0x16c);
            this.TwO26UypVVw.Controls.Add(this.EH3269jwp6J);
            this.TwO26UypVVw.Controls.Add(this.CoR26GrMNiM);
            this.TwO26UypVVw.Controls.Add(this.okc263bhSQU);
            this.TwO26UypVVw.Controls.Add(this.RD626Fct7iU);
            this.TwO26UypVVw.Controls.Add(this.NMH26aFAiPf);
            this.TwO26UypVVw.Controls.Add(this.GFC26mhbRmV);
            this.TwO26UypVVw.Location = new Point(12, 12);
            this.TwO26UypVVw.Name = "pageControl1";
            this.TwO26UypVVw.SelectorWidth = 0x8b;
            this.TwO26UypVVw.Size = new Size(540, 0x13c);
            this.TwO26UypVVw.TabIndex = 1;
            this.TwO26UypVVw.Text = "pageControl1";
            this.TwO26UypVVw.PageSelected += new EventHandler(this.ayb268XnZmA);
            this.EH3269jwp6J.BackColor = SystemColors.Window;
            this.EH3269jwp6J.Controls.Add(this.GMB26Qd4HfM);
            this.EH3269jwp6J.Controls.Add(this.TKt26WgOJUk);
            this.EH3269jwp6J.Controls.Add(this.AKU2660Hic3);
            this.EH3269jwp6J.Controls.Add(this.pqx26eNjubL);
            this.EH3269jwp6J.Dock = DockStyle.Fill;
            this.EH3269jwp6J.Location = new Point(0x8b, 1);
            this.EH3269jwp6J.Name = "pnUrl";
            this.EH3269jwp6J.Size = new Size(400, 0x13a);
            this.EH3269jwp6J.TabIndex = 0;
            this.EH3269jwp6J.Text = "URL";
            this.GMB26Qd4HfM.Image = null;
            this.GMB26Qd4HfM.Location = new Point(0x10, 0x58);
            this.GMB26Qd4HfM.Name = "tbUrlExpression";
            this.GMB26Qd4HfM.Size = new Size(0x170, 0x15);
            this.GMB26Qd4HfM.TabIndex = 2;
            this.GMB26Qd4HfM.ButtonClick += new EventHandler(this.sAS26XtY3GF);
            this.TKt26WgOJUk.Location = new Point(0x10, 0x24);
            this.TKt26WgOJUk.Name = "tbUrlValue";
            this.TKt26WgOJUk.Size = new Size(0x170, 20);
            this.TKt26WgOJUk.TabIndex = 1;
            this.AKU2660Hic3.AutoSize = true;
            this.AKU2660Hic3.Location = new Point(0x10, 0x44);
            this.AKU2660Hic3.Name = "lblUrlExpression";
            this.AKU2660Hic3.Size = new Size(0xde, 13);
            this.AKU2660Hic3.TabIndex = 0;
            this.AKU2660Hic3.Text = "or enter the expression that returns an URL:";
            this.pqx26eNjubL.AutoSize = true;
            this.pqx26eNjubL.Location = new Point(0x10, 0x10);
            this.pqx26eNjubL.Name = "lblUrl";
            this.pqx26eNjubL.Size = new Size(0xec, 13);
            this.pqx26eNjubL.TabIndex = 0;
            this.pqx26eNjubL.Text = "Specify an URL (example: http://www.url.com):";
            this.CoR26GrMNiM.BackColor = SystemColors.Window;
            this.CoR26GrMNiM.Controls.Add(this.EdA2B5I4wLn);
            this.CoR26GrMNiM.Controls.Add(this.HrF26yNruOT);
            this.CoR26GrMNiM.Controls.Add(this.NyT26uhnM3P);
            this.CoR26GrMNiM.Controls.Add(this.hhM26bcQn5D);
            this.CoR26GrMNiM.Dock = DockStyle.Fill;
            this.CoR26GrMNiM.Location = new Point(0x8b, 1);
            this.CoR26GrMNiM.Name = "pnPageNumber";
            this.CoR26GrMNiM.Size = new Size(400, 0x13a);
            this.CoR26GrMNiM.TabIndex = 1;
            this.CoR26GrMNiM.Text = "Page number";
            this.EdA2B5I4wLn.Location = new Point(0x10, 0x24);
            this.EdA2B5I4wLn.Name = "tbPageNumberValue";
            this.EdA2B5I4wLn.Size = new Size(0x70, 20);
            this.EdA2B5I4wLn.TabIndex = 5;
            this.HrF26yNruOT.Image = null;
            this.HrF26yNruOT.Location = new Point(0x10, 0x58);
            this.HrF26yNruOT.Name = "tbPageNumberExpression";
            this.HrF26yNruOT.Size = new Size(0x170, 0x15);
            this.HrF26yNruOT.TabIndex = 4;
            this.HrF26yNruOT.ButtonClick += new EventHandler(this.C1C26MBbUi8);
            this.NyT26uhnM3P.AutoSize = true;
            this.NyT26uhnM3P.Location = new Point(0x10, 0x44);
            this.NyT26uhnM3P.Name = "lblPageNumberExpression";
            this.NyT26uhnM3P.Size = new Size(260, 13);
            this.NyT26uhnM3P.TabIndex = 3;
            this.NyT26uhnM3P.Text = "or enter the expression that returns a page number:";
            this.hhM26bcQn5D.AutoSize = true;
            this.hhM26bcQn5D.Location = new Point(0x10, 0x10);
            this.hhM26bcQn5D.Name = "lblPageNumber";
            this.hhM26bcQn5D.Size = new Size(0x70, 13);
            this.hhM26bcQn5D.TabIndex = 0;
            this.hhM26bcQn5D.Text = "Specify page number:";
            this.okc263bhSQU.BackColor = SystemColors.Window;
            this.okc263bhSQU.Controls.Add(this.k4e26rXkX5d);
            this.okc263bhSQU.Controls.Add(this.snb26cGJbaA);
            this.okc263bhSQU.Controls.Add(this.XiQ26wlyZAG);
            this.okc263bhSQU.Controls.Add(this.lXT26hJ7VcH);
            this.okc263bhSQU.Dock = DockStyle.Fill;
            this.okc263bhSQU.Location = new Point(0x8b, 1);
            this.okc263bhSQU.Name = "pnBookmark";
            this.okc263bhSQU.Size = new Size(400, 0x13a);
            this.okc263bhSQU.TabIndex = 2;
            this.okc263bhSQU.Text = "Bookmark";
            this.k4e26rXkX5d.Image = null;
            this.k4e26rXkX5d.Location = new Point(0x10, 0x58);
            this.k4e26rXkX5d.Name = "tbBookmarkExpression";
            this.k4e26rXkX5d.Size = new Size(0x170, 0x15);
            this.k4e26rXkX5d.TabIndex = 6;
            this.k4e26rXkX5d.ButtonClick += new EventHandler(this.tv326ieC4rQ);
            this.snb26cGJbaA.AutoSize = true;
            this.snb26cGJbaA.Location = new Point(0x10, 0x44);
            this.snb26cGJbaA.Name = "lblBookmarkExpression";
            this.snb26cGJbaA.Size = new Size(0x110, 13);
            this.snb26cGJbaA.TabIndex = 5;
            this.snb26cGJbaA.Text = "or enter the expression that returns a bookmark name:";
            this.XiQ26wlyZAG.Image = null;
            this.XiQ26wlyZAG.Location = new Point(0x10, 0x24);
            this.XiQ26wlyZAG.Name = "tbBookmarkValue";
            this.XiQ26wlyZAG.Size = new Size(0x170, 0x15);
            this.XiQ26wlyZAG.TabIndex = 1;
            this.lXT26hJ7VcH.AutoSize = true;
            this.lXT26hJ7VcH.Location = new Point(0x10, 0x10);
            this.lXT26hJ7VcH.Name = "lblBookmark";
            this.lXT26hJ7VcH.Size = new Size(0x85, 13);
            this.lXT26hJ7VcH.TabIndex = 0;
            this.lXT26hJ7VcH.Text = "Specify a bookmark name:";
            this.RD626Fct7iU.BackColor = SystemColors.Window;
            this.RD626Fct7iU.Controls.Add(this.X002BVfACmq);
            this.RD626Fct7iU.Controls.Add(this.yaf2BoAqgLX);
            this.RD626Fct7iU.Controls.Add(this.slV2BplRP10);
            this.RD626Fct7iU.Controls.Add(this.QZE2BYH2A5y);
            this.RD626Fct7iU.Controls.Add(this.PAF26xP7qhj);
            this.RD626Fct7iU.Controls.Add(this.YCj26DK9fnL);
            this.RD626Fct7iU.Controls.Add(this.YuH26q1tckp);
            this.RD626Fct7iU.Controls.Add(this.a2226KcGnpY);
            this.RD626Fct7iU.Dock = DockStyle.Fill;
            this.RD626Fct7iU.Location = new Point(0x8b, 1);
            this.RD626Fct7iU.Name = "pnReport";
            this.RD626Fct7iU.Size = new Size(400, 0x13a);
            this.RD626Fct7iU.TabIndex = 3;
            this.RD626Fct7iU.Text = "Report";
            this.X002BVfACmq.Image = null;
            this.X002BVfACmq.Location = new Point(0x10, 0xc0);
            this.X002BVfACmq.Name = "tbParameterExpression1";
            this.X002BVfACmq.Size = new Size(0x170, 0x15);
            this.X002BVfACmq.TabIndex = 7;
            this.X002BVfACmq.ButtonClick += new EventHandler(this.LTR26SLsS17);
            this.yaf2BoAqgLX.Location = new Point(0x10, 140);
            this.yaf2BoAqgLX.Name = "tbParameterValue1";
            this.yaf2BoAqgLX.Size = new Size(0x170, 20);
            this.yaf2BoAqgLX.TabIndex = 6;
            this.slV2BplRP10.AutoSize = true;
            this.slV2BplRP10.Location = new Point(0x10, 0xac);
            this.slV2BplRP10.Name = "lblParameterExpression1";
            this.slV2BplRP10.Size = new Size(0x114, 13);
            this.slV2BplRP10.TabIndex = 4;
            this.slV2BplRP10.Text = "or enter the expression that returns a parameter value:";
            this.QZE2BYH2A5y.AutoSize = true;
            this.QZE2BYH2A5y.Location = new Point(0x10, 120);
            this.QZE2BYH2A5y.Name = "lblParameterValue1";
            this.QZE2BYH2A5y.Size = new Size(0x89, 13);
            this.QZE2BYH2A5y.TabIndex = 5;
            this.QZE2BYH2A5y.Text = "Specify a parameter value:";
            this.PAF26xP7qhj.Location = new Point(0x10, 0x58);
            this.PAF26xP7qhj.Name = "cbxReportParameter1";
            this.PAF26xP7qhj.Size = new Size(0x170, 0x15);
            this.PAF26xP7qhj.TabIndex = 3;
            this.PAF26xP7qhj.FYOI5BIbf1s(new EventHandler(this.yVa26nFrrqS));
            this.YCj26DK9fnL.AutoSize = true;
            this.YCj26DK9fnL.Location = new Point(0x10, 0x44);
            this.YCj26DK9fnL.Name = "lblReportParameter1";
            this.YCj26DK9fnL.Size = new Size(0x61, 13);
            this.YCj26DK9fnL.TabIndex = 2;
            this.YCj26DK9fnL.Text = "Report parameter:";
            this.YuH26q1tckp.Image = null;
            this.YuH26q1tckp.Location = new Point(0x10, 0x24);
            this.YuH26q1tckp.Name = "tbReport";
            this.YuH26q1tckp.Size = new Size(0x170, 0x15);
            this.YuH26q1tckp.TabIndex = 1;
            this.YuH26q1tckp.ButtonClick += new EventHandler(this.uIU2656jZ7l);
            this.a2226KcGnpY.AutoSize = true;
            this.a2226KcGnpY.Location = new Point(0x10, 0x10);
            this.a2226KcGnpY.Name = "lblReport";
            this.a2226KcGnpY.Size = new Size(0x2c, 13);
            this.a2226KcGnpY.TabIndex = 0;
            this.a2226KcGnpY.Text = "Report:";
            this.NMH26aFAiPf.BackColor = SystemColors.Window;
            this.NMH26aFAiPf.Controls.Add(this.DFb2BAuRFt3);
            this.NMH26aFAiPf.Controls.Add(this.PDB2BlJuJrZ);
            this.NMH26aFAiPf.Controls.Add(this.wuv2BkbYdUt);
            this.NMH26aFAiPf.Controls.Add(this.PpK2B8tEcdF);
            this.NMH26aFAiPf.Controls.Add(this.eY626fmfBjp);
            this.NMH26aFAiPf.Controls.Add(this.qS626HG4OXK);
            this.NMH26aFAiPf.Controls.Add(this.BsL260OGjyP);
            this.NMH26aFAiPf.Controls.Add(this.WbX26PbZ5dp);
            this.NMH26aFAiPf.Dock = DockStyle.Fill;
            this.NMH26aFAiPf.Location = new Point(0x8b, 1);
            this.NMH26aFAiPf.Name = "pnReportPage";
            this.NMH26aFAiPf.Size = new Size(400, 0x13a);
            this.NMH26aFAiPf.TabIndex = 4;
            this.NMH26aFAiPf.Text = "Page";
            this.DFb2BAuRFt3.Image = null;
            this.DFb2BAuRFt3.Location = new Point(0x10, 0xc0);
            this.DFb2BAuRFt3.Name = "tbParameterExpression2";
            this.DFb2BAuRFt3.Size = new Size(0x170, 0x15);
            this.DFb2BAuRFt3.TabIndex = 11;
            this.DFb2BAuRFt3.ButtonClick += new EventHandler(this.Lug26791mF0);
            this.PDB2BlJuJrZ.Location = new Point(0x10, 140);
            this.PDB2BlJuJrZ.Name = "tbParameterValue2";
            this.PDB2BlJuJrZ.Size = new Size(0x170, 20);
            this.PDB2BlJuJrZ.TabIndex = 10;
            this.wuv2BkbYdUt.AutoSize = true;
            this.wuv2BkbYdUt.Location = new Point(0x10, 0xac);
            this.wuv2BkbYdUt.Name = "lblParameterExpression2";
            this.wuv2BkbYdUt.Size = new Size(0x114, 13);
            this.wuv2BkbYdUt.TabIndex = 8;
            this.wuv2BkbYdUt.Text = "or enter the expression that returns a parameter value:";
            this.PpK2B8tEcdF.AutoSize = true;
            this.PpK2B8tEcdF.Location = new Point(0x10, 120);
            this.PpK2B8tEcdF.Name = "lblParameterValue2";
            this.PpK2B8tEcdF.Size = new Size(0x89, 13);
            this.PpK2B8tEcdF.TabIndex = 9;
            this.PpK2B8tEcdF.Text = "Specify a parameter value:";
            this.eY626fmfBjp.Location = new Point(0x10, 0x58);
            this.eY626fmfBjp.Name = "cbxReportParameter2";
            this.eY626fmfBjp.Size = new Size(0x170, 0x15);
            this.eY626fmfBjp.TabIndex = 4;
            this.qS626HG4OXK.DrawMode = DrawMode.OwnerDrawFixed;
            this.qS626HG4OXK.DropDownStyle = ComboBoxStyle.DropDownList;
            this.qS626HG4OXK.FormattingEnabled = true;
            this.qS626HG4OXK.ItemHeight = 0x13;
            this.qS626HG4OXK.Location = new Point(0x10, 0x24);
            this.qS626HG4OXK.Name = "cbxReportPage";
            this.qS626HG4OXK.Size = new Size(0x170, 0x19);
            this.qS626HG4OXK.TabIndex = 3;
            this.BsL260OGjyP.AutoSize = true;
            this.BsL260OGjyP.Location = new Point(0x10, 0x44);
            this.BsL260OGjyP.Name = "lblReportParameter2";
            this.BsL260OGjyP.Size = new Size(0x61, 13);
            this.BsL260OGjyP.TabIndex = 1;
            this.BsL260OGjyP.Text = "Report parameter:";
            this.WbX26PbZ5dp.AutoSize = true;
            this.WbX26PbZ5dp.Location = new Point(0x10, 0x10);
            this.WbX26PbZ5dp.Name = "lblReportPage";
            this.WbX26PbZ5dp.Size = new Size(0x47, 13);
            this.WbX26PbZ5dp.TabIndex = 0;
            this.WbX26PbZ5dp.Text = "Report page:";
            this.GFC26mhbRmV.BackColor = SystemColors.Window;
            this.GFC26mhbRmV.Controls.Add(this.jpf26JTQLP8);
            this.GFC26mhbRmV.Controls.Add(this.GSJ26ziCMXS);
            this.GFC26mhbRmV.Controls.Add(this.rUs2BZxRPw9);
            this.GFC26mhbRmV.Controls.Add(this.ryO2B2LuaNN);
            this.GFC26mhbRmV.Dock = DockStyle.Fill;
            this.GFC26mhbRmV.Location = new Point(0x8b, 1);
            this.GFC26mhbRmV.Name = "pnCustom";
            this.GFC26mhbRmV.Size = new Size(400, 0x13a);
            this.GFC26mhbRmV.TabIndex = 5;
            this.GFC26mhbRmV.Text = "Custom";
            this.jpf26JTQLP8.Image = null;
            this.jpf26JTQLP8.Location = new Point(0x10, 0x58);
            this.jpf26JTQLP8.Name = "tbCustomExpression";
            this.jpf26JTQLP8.Size = new Size(0x170, 0x15);
            this.jpf26JTQLP8.TabIndex = 6;
            this.jpf26JTQLP8.ButtonClick += new EventHandler(this.qXl2647fAWi);
            this.GSJ26ziCMXS.Location = new Point(0x10, 0x24);
            this.GSJ26ziCMXS.Name = "tbCustomValue";
            this.GSJ26ziCMXS.Size = new Size(0x170, 20);
            this.GSJ26ziCMXS.TabIndex = 5;
            this.rUs2BZxRPw9.AutoSize = true;
            this.rUs2BZxRPw9.Location = new Point(0x10, 0x44);
            this.rUs2BZxRPw9.Name = "lblCustomExpression";
            this.rUs2BZxRPw9.Size = new Size(0xdf, 13);
            this.rUs2BZxRPw9.TabIndex = 3;
            this.rUs2BZxRPw9.Text = "or enter the expression that returns a value:";
            this.ryO2B2LuaNN.AutoSize = true;
            this.ryO2B2LuaNN.Location = new Point(0x10, 0x10);
            this.ryO2B2LuaNN.Name = "lblCustom";
            this.ryO2B2LuaNN.Size = new Size(130, 13);
            this.ryO2B2LuaNN.TabIndex = 4;
            this.ryO2B2LuaNN.Text = "Specify a hyperlink value:";
            this.z8v26dbLhIH.Dock = DockStyle.Fill;
            this.z8v26dbLhIH.Location = new Point(0, 0x1c);
            this.z8v26dbLhIH.Name = "lblHint2";
            this.z8v26dbLhIH.Size = new Size(0x170, 0x1c);
            this.z8v26dbLhIH.TabIndex = 0;
            this.z8v26dbLhIH.Text = "Specified URL will opened.";
            this.z8v26dbLhIH.TextAlign = ContentAlignment.MiddleLeft;
            this.ttY26BWp5Vi.AutoSize = true;
            this.ttY26BWp5Vi.Location = new Point(12, 0x150);
            this.ttY26BWp5Vi.Name = "cbModifyAppearance";
            this.ttY26BWp5Vi.Size = new Size(330, 0x11);
            this.ttY26BWp5Vi.TabIndex = 2;
            this.ttY26BWp5Vi.Text = "Modify the object's appearance so it will look like a clickable link.";
            this.ttY26BWp5Vi.UseVisualStyleBackColor = true;
            this.gkU2BIcPeaF.BackColor = SystemColors.Window;
            this.gkU2BIcPeaF.Controls.Add(this.z8v26dbLhIH);
            this.gkU2BIcPeaF.Controls.Add(this.Bmy2BgkOGtx);
            this.gkU2BIcPeaF.Location = new Point(0xa8, 0xfe);
            this.gkU2BIcPeaF.Name = "panel1";
            this.gkU2BIcPeaF.Size = new Size(0x170, 0x38);
            this.gkU2BIcPeaF.TabIndex = 4;
            this.Bmy2BgkOGtx.Dock = DockStyle.Top;
            this.Bmy2BgkOGtx.Font = new Font("Tahoma", 8f, FontStyle.Bold, GraphicsUnit.Point, 0xcc);
            this.Bmy2BgkOGtx.Location = new Point(0, 0);
            this.Bmy2BgkOGtx.Name = "lblHint1";
            this.Bmy2BgkOGtx.Size = new Size(0x170, 0x1c);
            this.Bmy2BgkOGtx.TabIndex = 0;
            this.Bmy2BgkOGtx.Text = "What will happen if you click this object in the preview window:";
            this.Bmy2BgkOGtx.TextAlign = ContentAlignment.MiddleLeft;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x233, 400);
            base.Controls.Add(this.gkU2BIcPeaF);
            base.Controls.Add(this.ttY26BWp5Vi);
            base.Controls.Add(this.TwO26UypVVw);
            base.Name = "HyperlinkEditorForm";
            this.Text = "Edit Hyperlink";
            base.FormClosed += new FormClosedEventHandler(this.zym261EFEn0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.TwO26UypVVw, 0);
            base.Controls.SetChildIndex(this.ttY26BWp5Vi, 0);
            base.Controls.SetChildIndex(this.gkU2BIcPeaF, 0);
            this.TwO26UypVVw.ResumeLayout(false);
            this.EH3269jwp6J.ResumeLayout(false);
            this.EH3269jwp6J.PerformLayout();
            this.CoR26GrMNiM.ResumeLayout(false);
            this.CoR26GrMNiM.PerformLayout();
            this.okc263bhSQU.ResumeLayout(false);
            this.okc263bhSQU.PerformLayout();
            this.RD626Fct7iU.ResumeLayout(false);
            this.RD626Fct7iU.PerformLayout();
            this.NMH26aFAiPf.ResumeLayout(false);
            this.NMH26aFAiPf.PerformLayout();
            this.GFC26mhbRmV.ResumeLayout(false);
            this.GFC26mhbRmV.PerformLayout();
            this.gkU2BIcPeaF.ResumeLayout(false);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IHw26kcMF9Q()
        {
            switch (this.TwO26UypVVw.ActivePageIndex)
            {
                case 0:
                    this.uEh26L9KMbf().Kind = HyperlinkKind.URL;
                    this.uEh26L9KMbf().Value = this.TKt26WgOJUk.Text;
                    this.uEh26L9KMbf().Expression = this.GMB26Qd4HfM.Text;
                    return;

                case 1:
                    this.uEh26L9KMbf().Kind = HyperlinkKind.PageNumber;
                    this.uEh26L9KMbf().Value = this.EdA2B5I4wLn.Text;
                    this.uEh26L9KMbf().Expression = this.HrF26yNruOT.Text;
                    return;

                case 2:
                    this.uEh26L9KMbf().Kind = HyperlinkKind.Bookmark;
                    this.uEh26L9KMbf().Value = this.XiQ26wlyZAG.Text;
                    this.uEh26L9KMbf().Expression = this.k4e26rXkX5d.Text;
                    return;

                case 3:
                    this.uEh26L9KMbf().Kind = HyperlinkKind.DetailReport;
                    this.uEh26L9KMbf().DetailReportName = this.YuH26q1tckp.Text;
                    this.uEh26L9KMbf().ReportParameter = this.PAF26xP7qhj.Text;
                    this.uEh26L9KMbf().Value = this.yaf2BoAqgLX.Text;
                    this.uEh26L9KMbf().Expression = this.X002BVfACmq.Text;
                    return;

                case 4:
                    this.uEh26L9KMbf().Kind = HyperlinkKind.DetailPage;
                    this.uEh26L9KMbf().DetailPageName = (this.qS626HG4OXK.aOdgXIUaRYe() == null) ? "" : ((ReportPage) this.qS626HG4OXK.SelectedItem).Name;
                    this.uEh26L9KMbf().ReportParameter = this.eY626fmfBjp.Text;
                    this.uEh26L9KMbf().Value = this.PDB2BlJuJrZ.Text;
                    this.uEh26L9KMbf().Expression = this.DFb2BAuRFt3.Text;
                    if (this.qS626HG4OXK.aOdgXIUaRYe() == null)
                    {
                        break;
                    }
                    ((ReportPage) this.qS626HG4OXK.SelectedItem).Visible = false;
                    return;

                case 5:
                    this.uEh26L9KMbf().Kind = HyperlinkKind.Custom;
                    this.uEh26L9KMbf().Value = this.GSJ26ziCMXS.Text;
                    this.uEh26L9KMbf().Expression = this.jpf26JTQLP8.Text;
                    break;

                default:
                    return;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,HyperlinkEditor");
            this.Text = res.Get("");
            this.EH3269jwp6J.Text = res.Get("Url");
            this.pqx26eNjubL.Text = res.Get("UrlValue");
            this.AKU2660Hic3.Text = res.Get("UrlExpression");
            this.CoR26GrMNiM.Text = res.Get("PageNumber");
            this.hhM26bcQn5D.Text = res.Get("PageNumberValue");
            this.NyT26uhnM3P.Text = res.Get("PageNumberExpression");
            this.okc263bhSQU.Text = res.Get("Bookmark");
            this.lXT26hJ7VcH.Text = res.Get("BookmarkValue");
            this.snb26cGJbaA.Text = res.Get("BookmarkExpression");
            this.RD626Fct7iU.Text = res.Get("Report");
            this.a2226KcGnpY.Text = res.Get("ReportName");
            this.YCj26DK9fnL.Text = res.Get("ParameterName");
            this.QZE2BYH2A5y.Text = res.Get("ParameterValue");
            this.slV2BplRP10.Text = res.Get("ParameterExpression");
            this.NMH26aFAiPf.Text = res.Get("ReportPage");
            this.WbX26PbZ5dp.Text = res.Get("PageName");
            this.BsL260OGjyP.Text = res.Get("ParameterName");
            this.PpK2B8tEcdF.Text = res.Get("ParameterValue");
            this.wuv2BkbYdUt.Text = res.Get("ParameterExpression");
            this.GFC26mhbRmV.Text = res.Get("Custom");
            this.ryO2B2LuaNN.Text = res.Get("CustomValue");
            this.rUs2BZxRPw9.Text = res.Get("CustomExpression");
            this.Bmy2BgkOGtx.Text = res.Get("Hint");
            this.ttY26BWp5Vi.Text = res.Get("ModifyAppearance");
            this.GMB26Qd4HfM.Image = Res.GetImage(0x34);
            this.HrF26yNruOT.Image = Res.GetImage(0x34);
            this.k4e26rXkX5d.Image = Res.GetImage(0x34);
            this.YuH26q1tckp.Image = Res.GetImage(1);
            this.X002BVfACmq.Image = Res.GetImage(0x34);
            this.DFb2BAuRFt3.Image = Res.GetImage(0x34);
            this.jpf26JTQLP8.Image = Res.GetImage(0x34);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LTR26SLsS17(object  , EventArgs  )
        {
            this.X002BVfACmq.Text = Editors.EditExpression(this.Report, this.X002BVfACmq.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Lug26791mF0(object  , EventArgs  )
        {
            this.DFb2BAuRFt3.Text = Editors.EditExpression(this.Report, this.DFb2BAuRFt3.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qXl2647fAWi(object  , EventArgs  )
        {
            this.jpf26JTQLP8.Text = Editors.EditExpression(this.Report, this.jpf26JTQLP8.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rJW26RcZV2c(bool  )
        {
            if ( )
            {
                this.X002BVfACmq.Enabled = false;
                this.DFb2BAuRFt3.Enabled = false;
                this.yaf2BoAqgLX.Enabled = false;
                this.PDB2BlJuJrZ.Enabled = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sAS26XtY3GF(object  , EventArgs  )
        {
            this.GMB26Qd4HfM.Text = Editors.EditExpression(this.Report, this.GMB26Qd4HfM.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tv326ieC4rQ(object  , EventArgs  )
        {
            this.k4e26rXkX5d.Text = Editors.EditExpression(this.Report, this.k4e26rXkX5d.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Hyperlink uEh26L9KMbf() => 
            this.IQQ2BX5UTuG;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uIU2656jZ7l(object  , EventArgs  )
        {
            OpenSaveDialogEventArgs args = new OpenSaveDialogEventArgs(this.Report.Designer) {
                FileName = this.YuH26q1tckp.Text
            };
            Config.DesignerSettings.msJmqlWycA(this.Report.Designer, args);
            if (!args.Cancel)
            {
                this.YuH26q1tckp.Text = args.FileName;
                this.PAF26xP7qhj.Text = "";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportComponentBase wlO26OaAPPX() => 
            this.II22Bn7chBQ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yVa26nFrrqS(object  , EventArgs  )
        {
            if (string.IsNullOrEmpty(this.YuH26q1tckp.Text))
            {
                this.PAF26xP7qhj.Report = this.Report;
            }
            else
            {
                using (FastReport.Report report = new FastReport.Report())
                {
                    OpenSaveReportEventArgs args = new OpenSaveReportEventArgs(report, this.YuH26q1tckp.Text, null, false);
                    Config.DesignerSettings.BTlmaXw6E7(this.Report.Designer, args);
                    this.PAF26xP7qhj.Report = report;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zym261EFEn0(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.IHw26kcMF9Q();
            }
        }

        public bool ModifyAppearance =>
            this.ttY26BWp5Vi.Checked;

        private FastReport.Report Report =>
            this.II22Bn7chBQ.Report;
    }
}

