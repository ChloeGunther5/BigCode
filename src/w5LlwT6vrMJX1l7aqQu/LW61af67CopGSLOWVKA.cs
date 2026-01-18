namespace w5LlwT6vrMJX1l7aqQu
{
    using FastReport;
    using FastReport.Code;
    using FastReport.Controls;
    using FastReport.Data;
    using FastReport.Utils;
    using heTk2u65rjIm4n4REtR;
    using lpIIMxJ7blKU5gW64Xv;
    using mR4gFoqEDJu9gGjwChl;
    using NMW8oxPAZCngxwxw9ee;
    using NT8I08qNLb5eFlK7At0;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;
    using w1EpnJffyTMk8oemHTr;

    internal class LW61af67CopGSLOWVKA : Form
    {
        private RichObject J1o2nuu5s2j;
        private bool q6d2nr3XlUe;
        private static List<string> xuZ2ncRTX6M;
        private IContainer aQ12nJTMCHw;
        private ToolStrip obr2nzSquIr;
        private hyxOHXqZBjv4M8giCsW BKQ2XZf4Ckg;
        private ToolStripButton lpy2X25IbK6;
        private ToolStripButton eW52XI7DGg1;
        private ToolStripSeparator KHx2XgKeS3T;
        private ToolStripButton YFq2XV2tEAF;
        private ToolStripButton Ojj2XoGkRgK;
        private jtoaK8PPcoCMR582fGw rbq2Xp6TkJe;
        private EC9wUXfJJjYeJgQcxsN O8t2XYON1iT;
        private ToolStripButton iFK2XAyfxe1;
        private ToolStripButton A0B2XlKeVVg;
        private ToolStripButton sVH2XkXB67i;
        private ToolStripSeparator TGv2X8IM8Hn;
        private ToolStripButton agX2X5YpBIV;
        private ToolStripButton faq2XnshynT;
        private ToolStripButton xeF2XXmw9Wk;
        private ToolStripButton ivK2XMVIfEP;
        private ToolStripSeparator EFY2Xil7Ixh;
        private ToolStripButton FvH2XSKOYyI;
        private ToolStripButton A132X7YYqJ4;
        private ToolStripButton AFt2X4BCIku;
        private M6knF8JTJPWrOiK2dZC tr22X1TJSCr;
        private SplitContainer MJw2XOeuE26;
        private DataTreeView xp02XvV47em;
        private ToolStripButton fYd2XN3MYUQ;
        private ToolStripButton PsT2XLPKXB4;
        private ToolStripSeparator slw2XTx9YMU;
        private Splitter nFp2XsuEbbj;
        private XA1aFc6m8GysbpRiq0q eWx2Xt00oth;
        private ToolStripComboBox Yjk2XR85exc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LW61af67CopGSLOWVKA(RichObject  )
        {
            this.J1o2nuu5s2j =  ;
            this.h982nyN9dLQ();
            this.VEh2ndginN5();
            this.K6U2n6rq12F();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void abk2njwHHLn(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.mYG2myNfmIT(this.rbq2Xp6TkJe.vpB2v7g3gEs);
                this.gA82nvKQObl();
                this.BKQ2XZf4Ckg.Focus();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aji2nUyD7QR(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.Rq72mrRp4HY(this.iFK2XAyfxe1.Checked);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ayh2ntbWRok(object  , EventArgs  )
        {
            this.BKQ2XZf4Ckg.Undo();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BuR2nRwa5cR(object  , EventArgs  )
        {
            this.BKQ2XZf4Ckg.Redo();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CQd2nPOwe8U(object  , DragEventArgs  )
        {
            this.BKQ2XZf4Ckg.SelectedText = this.rRe2n1NLKG5(this.xp02XvV47em.SelectedItem);
            this.BKQ2XZf4Ckg.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CXX2nE63RY0(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.y8D2mu48e1v((int) this.O8t2XYON1iT.FontSize);
                this.BKQ2XZf4Ckg.Focus();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.aQ12nJTMCHw != null))
            {
                this.aQ12nJTMCHw.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FnD2nakgS4a(object  , TreeViewEventArgs  )
        {
            bool flag = (this.xp02XvV47em.SelectedNode != null) && ((this.xp02XvV47em.SelectedNode.Tag is MethodInfo) || (this.xp02XvV47em.SelectedNode.Tag is SystemVariable));
            this.nFp2XsuEbbj.Visible = flag;
            this.eWx2Xt00oth.Visible = flag;
            if (flag)
            {
                this.eWx2Xt00oth.zNq21VmuxV5(this.J1o2nuu5s2j.Report, this.xp02XvV47em.SelectedNode.Tag);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gA82nvKQObl()
        {
            if (!this.q6d2nr3XlUe)
            {
                this.q6d2nr3XlUe = true;
                Font selectionFont = this.BKQ2XZf4Ckg.SelectionFont;
                if (selectionFont == null)
                {
                    this.rbq2Xp6TkJe.vpB2v7g3gEs = "Microsoft Sans Serif";
                    this.O8t2XYON1iT.FontSize = 8.5f;
                }
                else
                {
                    this.rbq2Xp6TkJe.vpB2v7g3gEs = selectionFont.Name;
                    this.O8t2XYON1iT.FontSize = selectionFont.Size;
                    this.iFK2XAyfxe1.Checked = selectionFont.Bold;
                    this.A0B2XlKeVVg.Checked = selectionFont.Italic;
                    this.sVH2XkXB67i.Checked = selectionFont.Underline;
                }
                zNGIuxqXoYaNGENp68R npr = this.BKQ2XZf4Ckg.djf2028hCns;
                this.agX2X5YpBIV.Checked = npr == ((zNGIuxqXoYaNGENp68R) 1);
                this.faq2XnshynT.Checked = npr == ((zNGIuxqXoYaNGENp68R) 3);
                this.xeF2XXmw9Wk.Checked = npr == ((zNGIuxqXoYaNGENp68R) 2);
                this.ivK2XMVIfEP.Checked = npr == ((zNGIuxqXoYaNGENp68R) 4);
                this.tr22X1TJSCr.Color = this.BKQ2XZf4Ckg.SelectionColor;
                this.FvH2XSKOYyI.Checked = this.BKQ2XZf4Ckg.SelectionCharOffset == -4;
                this.A132X7YYqJ4.Checked = this.BKQ2XZf4Ckg.SelectionCharOffset == 4;
                this.AFt2X4BCIku.Checked = this.BKQ2XZf4Ckg.SelectionBullet;
                this.q6d2nr3XlUe = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gok2nwTCoCD(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.SelectionColor = this.tr22X1TJSCr.MSGI7aAgjYX;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GSl2nKqbWod(object  , SplitterEventArgs  )
        {
            this.BKQ2XZf4Ckg.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GWj2n0Sq8Qf(object  , DragEventArgs  )
        {
             .Effect =  .AllowedEffect;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void h982nyN9dLQ()
        {
            this.aQ12nJTMCHw = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(LW61af67CopGSLOWVKA));
            this.obr2nzSquIr = new ToolStrip();
            this.fYd2XN3MYUQ = new ToolStripButton();
            this.PsT2XLPKXB4 = new ToolStripButton();
            this.slw2XTx9YMU = new ToolStripSeparator();
            this.lpy2X25IbK6 = new ToolStripButton();
            this.eW52XI7DGg1 = new ToolStripButton();
            this.YFq2XV2tEAF = new ToolStripButton();
            this.Ojj2XoGkRgK = new ToolStripButton();
            this.Yjk2XR85exc = new ToolStripComboBox();
            this.KHx2XgKeS3T = new ToolStripSeparator();
            this.rbq2Xp6TkJe = new jtoaK8PPcoCMR582fGw();
            this.O8t2XYON1iT = new EC9wUXfJJjYeJgQcxsN();
            this.iFK2XAyfxe1 = new ToolStripButton();
            this.A0B2XlKeVVg = new ToolStripButton();
            this.sVH2XkXB67i = new ToolStripButton();
            this.TGv2X8IM8Hn = new ToolStripSeparator();
            this.agX2X5YpBIV = new ToolStripButton();
            this.faq2XnshynT = new ToolStripButton();
            this.xeF2XXmw9Wk = new ToolStripButton();
            this.ivK2XMVIfEP = new ToolStripButton();
            this.EFY2Xil7Ixh = new ToolStripSeparator();
            this.tr22X1TJSCr = new M6knF8JTJPWrOiK2dZC();
            this.FvH2XSKOYyI = new ToolStripButton();
            this.A132X7YYqJ4 = new ToolStripButton();
            this.AFt2X4BCIku = new ToolStripButton();
            this.MJw2XOeuE26 = new SplitContainer();
            this.BKQ2XZf4Ckg = new hyxOHXqZBjv4M8giCsW();
            this.xp02XvV47em = new DataTreeView();
            this.nFp2XsuEbbj = new Splitter();
            this.eWx2Xt00oth = new XA1aFc6m8GysbpRiq0q();
            this.obr2nzSquIr.SuspendLayout();
            this.MJw2XOeuE26.Panel1.SuspendLayout();
            this.MJw2XOeuE26.Panel2.SuspendLayout();
            this.MJw2XOeuE26.SuspendLayout();
            base.SuspendLayout();
            ToolStripItem[] toolStripItems = new ToolStripItem[] { this.fYd2XN3MYUQ, this.PsT2XLPKXB4, this.slw2XTx9YMU, this.lpy2X25IbK6, this.eW52XI7DGg1, this.YFq2XV2tEAF, this.Ojj2XoGkRgK, this.Yjk2XR85exc, this.KHx2XgKeS3T };
            toolStripItems[9] = this.rbq2Xp6TkJe;
            toolStripItems[10] = this.O8t2XYON1iT;
            toolStripItems[11] = this.iFK2XAyfxe1;
            toolStripItems[12] = this.A0B2XlKeVVg;
            toolStripItems[13] = this.sVH2XkXB67i;
            toolStripItems[14] = this.TGv2X8IM8Hn;
            toolStripItems[15] = this.agX2X5YpBIV;
            toolStripItems[0x10] = this.faq2XnshynT;
            toolStripItems[0x11] = this.xeF2XXmw9Wk;
            toolStripItems[0x12] = this.ivK2XMVIfEP;
            toolStripItems[0x13] = this.EFY2Xil7Ixh;
            toolStripItems[20] = this.tr22X1TJSCr;
            toolStripItems[0x15] = this.FvH2XSKOYyI;
            toolStripItems[0x16] = this.A132X7YYqJ4;
            toolStripItems[0x17] = this.AFt2X4BCIku;
            this.obr2nzSquIr.Items.AddRange(toolStripItems);
            this.obr2nzSquIr.Location = new Point(0, 0);
            this.obr2nzSquIr.Name = "ts1";
            this.obr2nzSquIr.Size = new Size(0x2fc, 0x19);
            this.obr2nzSquIr.TabIndex = 0;
            this.obr2nzSquIr.Text = "toolStrip1";
            this.fYd2XN3MYUQ.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.fYd2XN3MYUQ.Image = (Image) manager.GetObject("btnOk.Image");
            this.fYd2XN3MYUQ.ImageTransparentColor = Color.Magenta;
            this.fYd2XN3MYUQ.Name = "btnOk";
            this.fYd2XN3MYUQ.Size = new Size(0x17, 0x16);
            this.fYd2XN3MYUQ.Click += new EventHandler(this.XP42nNEUNcb);
            this.PsT2XLPKXB4.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.PsT2XLPKXB4.Image = (Image) manager.GetObject("btnCancel.Image");
            this.PsT2XLPKXB4.ImageTransparentColor = Color.Magenta;
            this.PsT2XLPKXB4.Name = "btnCancel";
            this.PsT2XLPKXB4.Size = new Size(0x17, 0x16);
            this.PsT2XLPKXB4.Click += new EventHandler(this.t412nLI6g6V);
            this.slw2XTx9YMU.Name = "toolStripSeparator1";
            this.slw2XTx9YMU.Size = new Size(6, 0x19);
            this.lpy2X25IbK6.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.lpy2X25IbK6.Image = (Image) manager.GetObject("btnOpen.Image");
            this.lpy2X25IbK6.ImageTransparentColor = Color.Magenta;
            this.lpy2X25IbK6.Name = "btnOpen";
            this.lpy2X25IbK6.Size = new Size(0x17, 0x16);
            this.lpy2X25IbK6.Click += new EventHandler(this.T7q2nTiCWi3);
            this.eW52XI7DGg1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.eW52XI7DGg1.Image = (Image) manager.GetObject("btnSave.Image");
            this.eW52XI7DGg1.ImageTransparentColor = Color.Magenta;
            this.eW52XI7DGg1.Name = "btnSave";
            this.eW52XI7DGg1.Size = new Size(0x17, 0x16);
            this.eW52XI7DGg1.Click += new EventHandler(this.WDd2nsWFh3o);
            this.YFq2XV2tEAF.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.YFq2XV2tEAF.Image = (Image) manager.GetObject("btnUndo.Image");
            this.YFq2XV2tEAF.ImageTransparentColor = Color.Magenta;
            this.YFq2XV2tEAF.Name = "btnUndo";
            this.YFq2XV2tEAF.Size = new Size(0x17, 0x16);
            this.YFq2XV2tEAF.Click += new EventHandler(this.ayh2ntbWRok);
            this.Ojj2XoGkRgK.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.Ojj2XoGkRgK.Image = (Image) manager.GetObject("btnRedo.Image");
            this.Ojj2XoGkRgK.ImageTransparentColor = Color.Magenta;
            this.Ojj2XoGkRgK.Name = "btnRedo";
            this.Ojj2XoGkRgK.Size = new Size(0x17, 0x16);
            this.Ojj2XoGkRgK.Click += new EventHandler(this.BuR2nRwa5cR);
            this.Yjk2XR85exc.AutoSize = false;
            this.Yjk2XR85exc.DropDownStyle = ComboBoxStyle.DropDownList;
            object[] items = new object[] { "25%", "50%", "75%", "100%", "200%", "500%" };
            this.Yjk2XR85exc.Items.AddRange(items);
            this.Yjk2XR85exc.Name = "cbxZoom";
            this.Yjk2XR85exc.Size = new Size(60, 0x15);
            this.Yjk2XR85exc.SelectedIndexChanged += new EventHandler(this.pGL2nCpLQh8);
            this.KHx2XgKeS3T.Name = "sep1";
            this.KHx2XgKeS3T.Size = new Size(6, 0x19);
            this.rbq2Xp6TkJe.AutoSize = false;
            this.rbq2Xp6TkJe.DropDownHeight = 0x12e;
            this.rbq2Xp6TkJe.DropDownStyle = ComboBoxStyle.DropDownList;
            this.rbq2Xp6TkJe.DropDownWidth = 270;
            this.rbq2Xp6TkJe.IntegralHeight = false;
            this.rbq2Xp6TkJe.Name = "cbxFontName";
            this.rbq2Xp6TkJe.Size = new Size(0x83, 0x19);
            this.rbq2Xp6TkJe.sPx2vNSxYho(new EventHandler(this.abk2njwHHLn));
            this.O8t2XYON1iT.AutoSize = false;
            this.O8t2XYON1iT.Name = "cbxFontSize";
            this.O8t2XYON1iT.Size = new Size(40, 0x19);
            this.O8t2XYON1iT.Text = "0";
            this.O8t2XYON1iT.uxuIt0K2aJo(new EventHandler(this.CXX2nE63RY0));
            this.iFK2XAyfxe1.CheckOnClick = true;
            this.iFK2XAyfxe1.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.iFK2XAyfxe1.Image = (Image) manager.GetObject("btnBold.Image");
            this.iFK2XAyfxe1.ImageTransparentColor = Color.Magenta;
            this.iFK2XAyfxe1.Name = "btnBold";
            this.iFK2XAyfxe1.Size = new Size(0x17, 0x16);
            this.iFK2XAyfxe1.Click += new EventHandler(this.aji2nUyD7QR);
            this.A0B2XlKeVVg.CheckOnClick = true;
            this.A0B2XlKeVVg.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.A0B2XlKeVVg.Image = (Image) manager.GetObject("btnItalic.Image");
            this.A0B2XlKeVVg.ImageTransparentColor = Color.Magenta;
            this.A0B2XlKeVVg.Name = "btnItalic";
            this.A0B2XlKeVVg.Size = new Size(0x17, 0x16);
            this.A0B2XlKeVVg.Click += new EventHandler(this.uWp2n9ZJswL);
            this.sVH2XkXB67i.CheckOnClick = true;
            this.sVH2XkXB67i.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.sVH2XkXB67i.Image = (Image) manager.GetObject("btnUnderline.Image");
            this.sVH2XkXB67i.ImageTransparentColor = Color.Magenta;
            this.sVH2XkXB67i.Name = "btnUnderline";
            this.sVH2XkXB67i.Size = new Size(0x17, 0x16);
            this.sVH2XkXB67i.Click += new EventHandler(this.rS52nGrneTK);
            this.TGv2X8IM8Hn.Name = "sep2";
            this.TGv2X8IM8Hn.Size = new Size(6, 0x19);
            this.agX2X5YpBIV.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.agX2X5YpBIV.Image = (Image) manager.GetObject("btnAlignLeft.Image");
            this.agX2X5YpBIV.ImageTransparentColor = Color.Magenta;
            this.agX2X5YpBIV.Name = "btnAlignLeft";
            this.agX2X5YpBIV.Size = new Size(0x17, 0x16);
            this.agX2X5YpBIV.Click += new EventHandler(this.WGL2n3NKVFJ);
            this.faq2XnshynT.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.faq2XnshynT.Image = (Image) manager.GetObject("btnAlignCenter.Image");
            this.faq2XnshynT.ImageTransparentColor = Color.Magenta;
            this.faq2XnshynT.Name = "btnAlignCenter";
            this.faq2XnshynT.Size = new Size(0x17, 0x16);
            this.faq2XnshynT.Click += new EventHandler(this.MU12nWpPvor);
            this.xeF2XXmw9Wk.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.xeF2XXmw9Wk.Image = (Image) manager.GetObject("btnAlignRight.Image");
            this.xeF2XXmw9Wk.ImageTransparentColor = Color.Magenta;
            this.xeF2XXmw9Wk.Name = "btnAlignRight";
            this.xeF2XXmw9Wk.Size = new Size(0x17, 0x16);
            this.xeF2XXmw9Wk.Click += new EventHandler(this.kt22neHqruE);
            this.ivK2XMVIfEP.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.ivK2XMVIfEP.Image = (Image) manager.GetObject("btnAlignJustify.Image");
            this.ivK2XMVIfEP.ImageTransparentColor = Color.Magenta;
            this.ivK2XMVIfEP.Name = "btnAlignJustify";
            this.ivK2XMVIfEP.Size = new Size(0x17, 0x16);
            this.ivK2XMVIfEP.Click += new EventHandler(this.pZe2nb7JVT8);
            this.EFY2Xil7Ixh.Name = "sep3";
            this.EFY2Xil7Ixh.Size = new Size(6, 0x19);
            this.tr22X1TJSCr.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.tr22X1TJSCr.Image = (Image) manager.GetObject("btnColor.Image");
            this.tr22X1TJSCr.ImageTransparentColor = Color.Magenta;
            this.tr22X1TJSCr.Name = "btnColor";
            this.tr22X1TJSCr.Size = new Size(0x20, 0x16);
            this.tr22X1TJSCr.Text = "toolStripColorButton1";
            this.tr22X1TJSCr.ButtonClick += new EventHandler(this.gok2nwTCoCD);
            this.FvH2XSKOYyI.CheckOnClick = true;
            this.FvH2XSKOYyI.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.FvH2XSKOYyI.Image = (Image) manager.GetObject("btnSubscript.Image");
            this.FvH2XSKOYyI.ImageTransparentColor = Color.Magenta;
            this.FvH2XSKOYyI.Name = "btnSubscript";
            this.FvH2XSKOYyI.Size = new Size(0x17, 0x16);
            this.FvH2XSKOYyI.Click += new EventHandler(this.pjR2nhkXEZB);
            this.A132X7YYqJ4.CheckOnClick = true;
            this.A132X7YYqJ4.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.A132X7YYqJ4.Image = (Image) manager.GetObject("btnSuperscript.Image");
            this.A132X7YYqJ4.ImageTransparentColor = Color.Magenta;
            this.A132X7YYqJ4.Name = "btnSuperscript";
            this.A132X7YYqJ4.Size = new Size(0x17, 0x16);
            this.A132X7YYqJ4.Click += new EventHandler(this.XcB2nFThk37);
            this.AFt2X4BCIku.CheckOnClick = true;
            this.AFt2X4BCIku.DisplayStyle = ToolStripItemDisplayStyle.Image;
            this.AFt2X4BCIku.Image = (Image) manager.GetObject("btnBullets.Image");
            this.AFt2X4BCIku.ImageTransparentColor = Color.Magenta;
            this.AFt2X4BCIku.Name = "btnBullets";
            this.AFt2X4BCIku.Size = new Size(0x17, 0x16);
            this.AFt2X4BCIku.Click += new EventHandler(this.k9B2nDMPkvN);
            this.MJw2XOeuE26.Dock = DockStyle.Fill;
            this.MJw2XOeuE26.FixedPanel = FixedPanel.Panel2;
            this.MJw2XOeuE26.Location = new Point(0, 0x19);
            this.MJw2XOeuE26.Name = "splitContainer1";
            this.MJw2XOeuE26.Panel1.Controls.Add(this.BKQ2XZf4Ckg);
            this.MJw2XOeuE26.Panel2.Controls.Add(this.xp02XvV47em);
            this.MJw2XOeuE26.Panel2.Controls.Add(this.nFp2XsuEbbj);
            this.MJw2XOeuE26.Panel2.Controls.Add(this.eWx2Xt00oth);
            this.MJw2XOeuE26.Size = new Size(0x2fc, 0x11c);
            this.MJw2XOeuE26.SplitterDistance = 0x24f;
            this.MJw2XOeuE26.TabIndex = 2;
            this.MJw2XOeuE26.SplitterMoved += new SplitterEventHandler(this.GSl2nKqbWod);
            this.BKQ2XZf4Ckg.AcceptsTab = true;
            this.BKQ2XZf4Ckg.BorderStyle = BorderStyle.None;
            this.BKQ2XZf4Ckg.BulletIndent = 4;
            this.BKQ2XZf4Ckg.DetectUrls = false;
            this.BKQ2XZf4Ckg.Dock = DockStyle.Fill;
            this.BKQ2XZf4Ckg.HideSelection = false;
            this.BKQ2XZf4Ckg.Location = new Point(0, 0);
            this.BKQ2XZf4Ckg.Name = "rtbText";
            this.BKQ2XZf4Ckg.Size = new Size(0x24f, 0x11c);
            this.BKQ2XZf4Ckg.TabIndex = 1;
            this.BKQ2XZf4Ckg.Text = "";
            this.BKQ2XZf4Ckg.SelectionChanged += new EventHandler(this.jBf2nqoENod);
            this.xp02XvV47em.AllowDrop = true;
            this.xp02XvV47em.BorderStyle = BorderStyle.None;
            this.xp02XvV47em.Dock = DockStyle.Fill;
            this.xp02XvV47em.ExpandedNodes = (List<string>) manager.GetObject("tvData.ExpandedNodes");
            this.xp02XvV47em.ImageIndex = 0;
            this.xp02XvV47em.Location = new Point(0, 0);
            this.xp02XvV47em.Name = "tvData";
            this.xp02XvV47em.SelectedImageIndex = 0;
            this.xp02XvV47em.ShowColumns = true;
            this.xp02XvV47em.ShowDataSources = true;
            this.xp02XvV47em.ShowDialogs = true;
            this.xp02XvV47em.ShowEnabledOnly = true;
            this.xp02XvV47em.ShowFunctions = true;
            this.xp02XvV47em.ShowNone = false;
            this.xp02XvV47em.ShowParameters = true;
            this.xp02XvV47em.ShowRelations = true;
            this.xp02XvV47em.ShowTotals = true;
            this.xp02XvV47em.ShowVariables = true;
            this.xp02XvV47em.Size = new Size(0xa9, 0xcd);
            this.xp02XvV47em.TabIndex = 1;
            this.xp02XvV47em.NodeMouseDoubleClick += new TreeNodeMouseClickEventHandler(this.i3l2nH0Yk2o);
            this.xp02XvV47em.AfterSelect += new TreeViewEventHandler(this.FnD2nakgS4a);
            this.xp02XvV47em.ItemDrag += new ItemDragEventHandler(this.U9e2nmX11y2);
            this.nFp2XsuEbbj.Dock = DockStyle.Bottom;
            this.nFp2XsuEbbj.Location = new Point(0, 0xcd);
            this.nFp2XsuEbbj.Name = "expandableSplitter1";
            this.nFp2XsuEbbj.Size = new Size(0xa9, 3);
            this.nFp2XsuEbbj.TabIndex = 3;
            this.nFp2XsuEbbj.TabStop = false;
            this.nFp2XsuEbbj.Visible = false;
            this.eWx2Xt00oth.AutoScroll = true;
            this.eWx2Xt00oth.BackColor = SystemColors.Window;
            this.eWx2Xt00oth.Dock = DockStyle.Bottom;
            this.eWx2Xt00oth.Location = new Point(0, 0xd0);
            this.eWx2Xt00oth.Name = "lblDescription";
            this.eWx2Xt00oth.Size = new Size(0xa9, 0x4c);
            this.eWx2Xt00oth.TabIndex = 2;
            this.eWx2Xt00oth.Visible = false;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = SystemColors.Control;
            base.ClientSize = new Size(0x2fc, 0x135);
            base.Controls.Add(this.MJw2XOeuE26);
            base.Controls.Add(this.obr2nzSquIr);
            this.Font = new Font("Tahoma", 8f);
            base.MinimizeBox = false;
            base.Name = "RichEditorForm";
            base.ShowIcon = false;
            base.ShowInTaskbar = false;
            base.StartPosition = FormStartPosition.Manual;
            this.Text = "RichText Editor";
            base.Shown += new EventHandler(this.R2j2nxqkx6s);
            base.FormClosed += new FormClosedEventHandler(this.Tmy2nQo4dyk);
            base.FormClosing += new FormClosingEventHandler(this.Ld62nfET46A);
            this.obr2nzSquIr.ResumeLayout(false);
            this.obr2nzSquIr.PerformLayout();
            this.MJw2XOeuE26.Panel1.ResumeLayout(false);
            this.MJw2XOeuE26.Panel2.ResumeLayout(false);
            this.MJw2XOeuE26.ResumeLayout(false);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i3l2nH0Yk2o(object  , TreeNodeMouseClickEventArgs  )
        {
            if (this.xp02XvV47em.SelectedItem != "")
            {
                this.BKQ2XZf4Ckg.SelectedText = this.rRe2n1NLKG5(this.xp02XvV47em.SelectedItem);
                this.BKQ2XZf4Ckg.Focus();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jBf2nqoENod(object  , EventArgs  )
        {
            this.gA82nvKQObl();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void K6U2n6rq12F()
        {
            this.obr2nzSquIr.Font = FNF0rwJJ4ldsuMELpeu.wwSISDcYX9q();
            this.rbq2Xp6TkJe.Font = this.obr2nzSquIr.Font;
            this.O8t2XYON1iT.Font = this.obr2nzSquIr.Font;
            this.tr22X1TJSCr.MSGI7aAgjYX = Color.Black;
            this.obr2nzSquIr.Renderer = Config.DesignerSettings.ToolStripRenderer;
            this.xp02XvV47em.CreateNodes(this.J1o2nuu5s2j.Report.Dictionary);
            if (xuZ2ncRTX6M != null)
            {
                this.xp02XvV47em.ExpandedNodes = xuZ2ncRTX6M;
            }
            if ((this.J1o2nuu5s2j.Text != null) && this.J1o2nuu5s2j.Text.StartsWith(@"{\rtf"))
            {
                this.BKQ2XZf4Ckg.Rtf = this.J1o2nuu5s2j.Text;
            }
            else
            {
                this.BKQ2XZf4Ckg.Text = this.J1o2nuu5s2j.Text;
            }
            if (this.BKQ2XZf4Ckg.TextLength == 0)
            {
                this.BKQ2XZf4Ckg.SelectAll();
                this.BKQ2XZf4Ckg.SelectionFont = Config.DesignerSettings.DefaultFont;
            }
            this.BKQ2XZf4Ckg.Modified = false;
            this.BKQ2XZf4Ckg.AllowDrop = true;
            this.BKQ2XZf4Ckg.DragEnter += new DragEventHandler(this.GWj2n0Sq8Qf);
            this.BKQ2XZf4Ckg.DragDrop += new DragEventHandler(this.CQd2nPOwe8U);
            Config.RestoreFormState(this);
            XmlItem item = Config.Root.FindItem("Forms").FindItem("RichEditorForm");
            string prop = item.GetProp("Splitter");
            if (prop != "")
            {
                this.MJw2XOeuE26.SplitterDistance = int.Parse(prop);
            }
            prop = item.GetProp("DescriptionHeight");
            if (prop != "")
            {
                this.eWx2Xt00oth.Height = int.Parse(prop);
            }
            prop = item.GetProp("Zoom");
            if (prop == "")
            {
                prop = "100%";
            }
            this.Yjk2XR85exc.SelectedIndex = this.Yjk2XR85exc.Items.IndexOf(prop);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void k9B2nDMPkvN(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.SelectionBullet = this.AFt2X4BCIku.Checked;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kt22neHqruE(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.djf2028hCns = (zNGIuxqXoYaNGENp68R) 2;
                this.gA82nvKQObl();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ld62nfET46A(object  , FormClosingEventArgs  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MU12nWpPvor(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.djf2028hCns = (zNGIuxqXoYaNGENp68R) 3;
                this.gA82nvKQObl();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pGL2nCpLQh8(object  , EventArgs  )
        {
            string selectedItem = (string) this.Yjk2XR85exc.SelectedItem;
            selectedItem = selectedItem.Substring(0, selectedItem.Length - 1);
            this.BKQ2XZf4Ckg.ZoomFactor = ((float) int.Parse(selectedItem)) / 100f;
            this.BKQ2XZf4Ckg.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pjR2nhkXEZB(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.SelectionCharOffset = this.FvH2XSKOYyI.Checked ? -4 : 0;
                this.gA82nvKQObl();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pZe2nb7JVT8(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.djf2028hCns = (zNGIuxqXoYaNGENp68R) 4;
                this.gA82nvKQObl();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void R2j2nxqkx6s(object  , EventArgs  )
        {
            this.gA82nvKQObl();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string rRe2n1NLKG5(string  )
        {
            string[] strArray = this.J1o2nuu5s2j.Brackets.Split(new char[] { ',' });
            return (!this.WlW2nOdVjyj(this.BKQ2XZf4Ckg.SelectionStart) ? (strArray[0] +   + strArray[1]) : ("[" +   + "]"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rS52nGrneTK(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.u372mJb0VEC(this.sVH2XkXB67i.Checked);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void t412nLI6g6V(object  , EventArgs  )
        {
            base.DialogResult = DialogResult.Cancel;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void T7q2nTiCWi3(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,RtfFile");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.BKQ2XZf4Ckg.LoadFile(dialog.FileName);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Tmy2nQo4dyk(object  , FormClosedEventArgs  )
        {
            this.W8q2nBi3S9G();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void U9e2nmX11y2(object  , ItemDragEventArgs  )
        {
            this.xp02XvV47em.SelectedNode =  .Item as TreeNode;
            if (this.xp02XvV47em.SelectedItem != "")
            {
                this.xp02XvV47em.DoDragDrop( .Item, DragDropEffects.Move);
            }
            else
            {
                this.xp02XvV47em.DoDragDrop( .Item, DragDropEffects.None);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uWp2n9ZJswL(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.rGV2mc0mLKh(this.A0B2XlKeVVg.Checked);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VEh2ndginN5()
        {
            this.Text = Res.Get("Forms,RichTextEditor");
            MyRes res = new MyRes("Designer,Toolbar,Standard");
            this.YFq2XV2tEAF.ToolTipText = res.Get("Undo");
            this.Ojj2XoGkRgK.ToolTipText = res.Get("Redo");
            this.Yjk2XR85exc.ToolTipText = Res.Get("Designer,Toolbar,Zoom");
            res = new MyRes("Designer,Toolbar,Text");
            this.rbq2Xp6TkJe.ToolTipText = res.Get("Name");
            this.O8t2XYON1iT.ToolTipText = res.Get("Size");
            this.iFK2XAyfxe1.ToolTipText = res.Get("Bold");
            this.A0B2XlKeVVg.ToolTipText = res.Get("Italic");
            this.sVH2XkXB67i.ToolTipText = res.Get("Underline");
            this.agX2X5YpBIV.ToolTipText = res.Get("Left");
            this.faq2XnshynT.ToolTipText = res.Get("Center");
            this.xeF2XXmw9Wk.ToolTipText = res.Get("Right");
            this.ivK2XMVIfEP.ToolTipText = res.Get("Justify");
            this.tr22X1TJSCr.ToolTipText = res.Get("Color");
            res = new MyRes("Forms,RichTextEditor");
            this.fYd2XN3MYUQ.ToolTipText = Res.Get("Buttons,OK");
            this.PsT2XLPKXB4.ToolTipText = Res.Get("Buttons,Cancel");
            this.lpy2X25IbK6.ToolTipText = res.Get("Open");
            this.eW52XI7DGg1.ToolTipText = res.Get("Save");
            this.FvH2XSKOYyI.ToolTipText = res.Get("Subscript");
            this.A132X7YYqJ4.ToolTipText = res.Get("Superscript");
            this.AFt2X4BCIku.ToolTipText = res.Get("Bullets");
            this.fYd2XN3MYUQ.Image = Res.GetImage(210);
            this.PsT2XLPKXB4.Image = Res.GetImage(0xd4);
            this.lpy2X25IbK6.Image = Res.GetImage(1);
            this.eW52XI7DGg1.Image = Res.GetImage(2);
            this.YFq2XV2tEAF.Image = Res.GetImage(8);
            this.Ojj2XoGkRgK.Image = Res.GetImage(9);
            this.iFK2XAyfxe1.Image = Res.GetImage(20);
            this.A0B2XlKeVVg.Image = Res.GetImage(0x15);
            this.sVH2XkXB67i.Image = Res.GetImage(0x16);
            this.agX2X5YpBIV.Image = Res.GetImage(0x19);
            this.faq2XnshynT.Image = Res.GetImage(0x1a);
            this.xeF2XXmw9Wk.Image = Res.GetImage(0x1b);
            this.ivK2XMVIfEP.Image = Res.GetImage(0x1c);
            this.FvH2XSKOYyI.Image = Res.GetImage(0xab);
            this.A132X7YYqJ4.Image = Res.GetImage(0xac);
            this.AFt2X4BCIku.Image = Res.GetImage(170);
            this.tr22X1TJSCr.ImageIndex = 0x17;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void W8q2nBi3S9G()
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.J1o2nuu5s2j.Text = this.BKQ2XZf4Ckg.Rtf;
            }
            xuZ2ncRTX6M = this.xp02XvV47em.ExpandedNodes;
            Config.SaveFormState(this);
            XmlItem item = Config.Root.FindItem("Forms").FindItem("RichEditorForm");
            item.SetProp("Splitter", this.MJw2XOeuE26.SplitterDistance.ToString());
            item.SetProp("DescriptionHeight", this.eWx2Xt00oth.Height.ToString());
            item.SetProp("Zoom", this.Yjk2XR85exc.SelectedItem.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WDd2nsWFh3o(object  , EventArgs  )
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,RtfFile");
                dialog.DefaultExt = "rtf";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.BKQ2XZf4Ckg.SaveFile(dialog.FileName);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WGL2n3NKVFJ(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.djf2028hCns = (zNGIuxqXoYaNGENp68R) 1;
                this.gA82nvKQObl();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool WlW2nOdVjyj(int  )
        {
            string[] strArray = this.J1o2nuu5s2j.Brackets.Split(new char[] { ',' });
            FindTextArgs args = new FindTextArgs {
                Text = new StringBuilder(this.BKQ2XZf4Ckg.Rtf),
                OpenBracket = strArray[0],
                CloseBracket = strArray[1],
                StartIndex =  
            };
            return CodeUtils.HNP2cLmbu1D(args);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XcB2nFThk37(object  , EventArgs  )
        {
            if (!this.q6d2nr3XlUe)
            {
                this.BKQ2XZf4Ckg.SelectionCharOffset = this.A132X7YYqJ4.Checked ? 4 : 0;
                this.gA82nvKQObl();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XP42nNEUNcb(object  , EventArgs  )
        {
            base.DialogResult = DialogResult.OK;
        }
    }
}

