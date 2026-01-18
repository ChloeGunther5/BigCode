namespace XaBNLt0gsRPdFXfyKuQ
{
    using FastReport.Controls;
    using FastReport.Map;
    using FastReport.Utils;
    using QOImPG2qJOUuAZbmB0;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;
    using U2Us3faFSM1Q21s8Ouf;

    internal class JM6xf001qkt52oaATna : UserControl
    {
        private MapObject Jhp2uSvMAx5;
        private bool Egd2u7qACuS;
        private EventHandler k3V2u4huIMv;
        private IContainer evI2u1CEgwL;
        private PageControl I912uOHdraa;
        private PageControlPage K6W2uvsXkT0;
        private PageControlPage jFM2uNlna8T;
        private CheckBox KVB2uL1O2wm;
        private Button Esk2uTl4Tp5;
        private CheckBox QVL2usu1Xff;
        private Button Lbl2utkEGCI;
        private CheckBox rmq2uRQYFZZ;
        private Button Yh82uCsaGTI;
        private Button HGU2ujs9va6;
        private Button PAY2uEFC8Ju;
        private Button jaU2uUa0gtX;
        private Button rXs2u96dE4X;
        private Button wFi2uGsokZQ;
        private Button wBk2u3eCR74;
        private Button DIL2uWgA5P1;
        private Label QVy2ueV1sAG;
        private TabControl QSK2ubscn7K;
        private TabPage AYf2uwbhruw;
        private TabPage BJ52uhRhFGw;
        private LabelLine rHw2uFGd6Ts;
        private LabelLine QsR2uDlXSrP;
        private Label LHx2uqB6IKY;
        private Label VhY2uKR4ZNX;
        private Label eqG2uagVrQP;
        private TextBoxButton CLZ2umN8982;
        private ColorComboBox wnv2u0EfAC8;
        private TextBox EGh2uPatoYp;
        private TabPage Gij2uHpPRr5;
        private Label h5w2uxQV3Tb;
        private Label uRO2ufg0D4f;
        private TextBoxButton YSd2uQIwtUZ;
        private Label moC2udPrNdC;
        private Label ul12u6IlqAA;
        private ColorComboBox yjt2uBl8wuQ;
        private Label GCV2uyrSIsy;
        private ColorComboBox gMX2uuyUbLd;
        private TextBox hxo2urhCQfQ;
        private TextBox aWM2ucYKYyv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public JM6xf001qkt52oaATna()
        {
            this.GK02ukAJheX();
            this.rby2yumKr0W();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a3X2uYKLfim(object  , EventArgs  )
        {
            if (!this.Egd2u7qACuS)
            {
                this.VRU2u8jl1Z1().ColorScale.BorderColor = this.gMX2uuyUbLd.Color;
                this.X0H2y63bwgw();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ad32yrIMF8b(object  , EventArgs  )
        {
            if (!this.Egd2u7qACuS)
            {
                this.VRU2u8jl1Z1().MercatorProjection = this.KVB2uL1O2wm.Checked;
                this.X0H2y63bwgw();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Bml2uASY6h7(object  , EventArgs  )
        {
            this.VRU2u8jl1Z1().ColorScale.Format = this.hxo2urhCQfQ.Text;
            this.X0H2y63bwgw();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.evI2u1CEgwL != null))
            {
                this.evI2u1CEgwL.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void f2c2yy0k2CN()
        {
            Button[] buttonArray = new Button[] { this.DIL2uWgA5P1, this.wBk2u3eCR74, this.wFi2uGsokZQ, this.Yh82uCsaGTI, this.rXs2u96dE4X, this.HGU2ujs9va6, this.PAY2uEFC8Ju, this.jaU2uUa0gtX };
            int dock = (int) this.VRU2u8jl1Z1().ColorScale.Dock;
            for (int i = 0; i < buttonArray.Length; i++)
            {
                buttonArray[i].BackColor = (dock == ((int) buttonArray[i].Tag)) ? Color.Orange : SystemColors.ButtonFace;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GK02ukAJheX()
        {
            this.I912uOHdraa = new PageControl();
            this.K6W2uvsXkT0 = new PageControlPage();
            this.KVB2uL1O2wm = new CheckBox();
            this.jFM2uNlna8T = new PageControlPage();
            this.rHw2uFGd6Ts = new LabelLine();
            this.QSK2ubscn7K = new TabControl();
            this.AYf2uwbhruw = new TabPage();
            this.Lbl2utkEGCI = new Button();
            this.Esk2uTl4Tp5 = new Button();
            this.QsR2uDlXSrP = new LabelLine();
            this.Yh82uCsaGTI = new Button();
            this.QVy2ueV1sAG = new Label();
            this.HGU2ujs9va6 = new Button();
            this.DIL2uWgA5P1 = new Button();
            this.PAY2uEFC8Ju = new Button();
            this.wBk2u3eCR74 = new Button();
            this.jaU2uUa0gtX = new Button();
            this.wFi2uGsokZQ = new Button();
            this.rXs2u96dE4X = new Button();
            this.BJ52uhRhFGw = new TabPage();
            this.LHx2uqB6IKY = new Label();
            this.VhY2uKR4ZNX = new Label();
            this.eqG2uagVrQP = new Label();
            this.CLZ2umN8982 = new TextBoxButton();
            this.wnv2u0EfAC8 = new ColorComboBox();
            this.EGh2uPatoYp = new TextBox();
            this.Gij2uHpPRr5 = new TabPage();
            this.h5w2uxQV3Tb = new Label();
            this.uRO2ufg0D4f = new Label();
            this.YSd2uQIwtUZ = new TextBoxButton();
            this.moC2udPrNdC = new Label();
            this.ul12u6IlqAA = new Label();
            this.yjt2uBl8wuQ = new ColorComboBox();
            this.GCV2uyrSIsy = new Label();
            this.gMX2uuyUbLd = new ColorComboBox();
            this.hxo2urhCQfQ = new TextBox();
            this.aWM2ucYKYyv = new TextBox();
            this.QVL2usu1Xff = new CheckBox();
            this.rmq2uRQYFZZ = new CheckBox();
            this.I912uOHdraa.SuspendLayout();
            this.K6W2uvsXkT0.SuspendLayout();
            this.jFM2uNlna8T.SuspendLayout();
            this.QSK2ubscn7K.SuspendLayout();
            this.AYf2uwbhruw.SuspendLayout();
            this.BJ52uhRhFGw.SuspendLayout();
            this.Gij2uHpPRr5.SuspendLayout();
            base.SuspendLayout();
            this.I912uOHdraa.Controls.Add(this.K6W2uvsXkT0);
            this.I912uOHdraa.Controls.Add(this.jFM2uNlna8T);
            this.I912uOHdraa.Dock = DockStyle.Fill;
            this.I912uOHdraa.HighlightPageIndex = -1;
            this.I912uOHdraa.Location = new Point(0, 0);
            this.I912uOHdraa.Name = "pageControl1";
            this.I912uOHdraa.SelectorWidth = 120;
            this.I912uOHdraa.Size = new Size(0x1b4, 0x1f8);
            this.I912uOHdraa.TabIndex = 0;
            this.I912uOHdraa.Text = "pageControl1";
            this.K6W2uvsXkT0.BackColor = SystemColors.Window;
            this.K6W2uvsXkT0.Controls.Add(this.KVB2uL1O2wm);
            this.K6W2uvsXkT0.Dock = DockStyle.Fill;
            this.K6W2uvsXkT0.Location = new Point(120, 1);
            this.K6W2uvsXkT0.Name = "pgGeneral";
            this.K6W2uvsXkT0.Size = new Size(0x13b, 0x1f6);
            this.K6W2uvsXkT0.TabIndex = 0;
            this.K6W2uvsXkT0.Text = "General";
            this.KVB2uL1O2wm.AutoSize = true;
            this.KVB2uL1O2wm.Location = new Point(0x10, 20);
            this.KVB2uL1O2wm.Name = "cbMercator";
            this.KVB2uL1O2wm.Size = new Size(0x75, 0x11);
            this.KVB2uL1O2wm.TabIndex = 0;
            this.KVB2uL1O2wm.Text = "Mercator projection";
            this.KVB2uL1O2wm.UseVisualStyleBackColor = true;
            this.KVB2uL1O2wm.CheckedChanged += new EventHandler(this.Ad32yrIMF8b);
            this.jFM2uNlna8T.BackColor = SystemColors.Window;
            this.jFM2uNlna8T.Controls.Add(this.rHw2uFGd6Ts);
            this.jFM2uNlna8T.Controls.Add(this.QSK2ubscn7K);
            this.jFM2uNlna8T.Controls.Add(this.QVL2usu1Xff);
            this.jFM2uNlna8T.Controls.Add(this.rmq2uRQYFZZ);
            this.jFM2uNlna8T.Dock = DockStyle.Fill;
            this.jFM2uNlna8T.Location = new Point(120, 1);
            this.jFM2uNlna8T.Name = "pgColorScale";
            this.jFM2uNlna8T.Size = new Size(0x13b, 0x1f6);
            this.jFM2uNlna8T.TabIndex = 1;
            this.jFM2uNlna8T.Text = "Color scale";
            this.rHw2uFGd6Ts.Location = new Point(0x10, 0x40);
            this.rHw2uFGd6Ts.Name = "labelLine1";
            this.rHw2uFGd6Ts.Size = new Size(0x11c, 12);
            this.rHw2uFGd6Ts.TabIndex = 11;
            this.QSK2ubscn7K.Controls.Add(this.AYf2uwbhruw);
            this.QSK2ubscn7K.Controls.Add(this.BJ52uhRhFGw);
            this.QSK2ubscn7K.Controls.Add(this.Gij2uHpPRr5);
            this.QSK2ubscn7K.Location = new Point(0x10, 0x54);
            this.QSK2ubscn7K.Name = "tabControl1";
            this.QSK2ubscn7K.SelectedIndex = 0;
            this.QSK2ubscn7K.Size = new Size(0x11c, 400);
            this.QSK2ubscn7K.TabIndex = 10;
            this.AYf2uwbhruw.Controls.Add(this.Lbl2utkEGCI);
            this.AYf2uwbhruw.Controls.Add(this.Esk2uTl4Tp5);
            this.AYf2uwbhruw.Controls.Add(this.QsR2uDlXSrP);
            this.AYf2uwbhruw.Controls.Add(this.Yh82uCsaGTI);
            this.AYf2uwbhruw.Controls.Add(this.QVy2ueV1sAG);
            this.AYf2uwbhruw.Controls.Add(this.HGU2ujs9va6);
            this.AYf2uwbhruw.Controls.Add(this.DIL2uWgA5P1);
            this.AYf2uwbhruw.Controls.Add(this.PAY2uEFC8Ju);
            this.AYf2uwbhruw.Controls.Add(this.wBk2u3eCR74);
            this.AYf2uwbhruw.Controls.Add(this.jaU2uUa0gtX);
            this.AYf2uwbhruw.Controls.Add(this.wFi2uGsokZQ);
            this.AYf2uwbhruw.Controls.Add(this.rXs2u96dE4X);
            this.AYf2uwbhruw.Location = new Point(4, 0x16);
            this.AYf2uwbhruw.Name = "tabGeneral";
            this.AYf2uwbhruw.Padding = new Padding(3);
            this.AYf2uwbhruw.Size = new Size(0x114, 0x176);
            this.AYf2uwbhruw.TabIndex = 0;
            this.AYf2uwbhruw.Text = "General";
            this.AYf2uwbhruw.UseVisualStyleBackColor = true;
            this.Lbl2utkEGCI.Location = new Point(140, 0x10);
            this.Lbl2utkEGCI.Name = "btnFill";
            this.Lbl2utkEGCI.Size = new Size(120, 0x17);
            this.Lbl2utkEGCI.TabIndex = 1;
            this.Lbl2utkEGCI.Text = "Fill...";
            this.Lbl2utkEGCI.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Lbl2utkEGCI.UseVisualStyleBackColor = true;
            this.Lbl2utkEGCI.Click += new EventHandler(this.YkZ2uZSCT5I);
            this.Esk2uTl4Tp5.Location = new Point(0x10, 0x10);
            this.Esk2uTl4Tp5.Name = "btnBorder";
            this.Esk2uTl4Tp5.Size = new Size(120, 0x17);
            this.Esk2uTl4Tp5.TabIndex = 1;
            this.Esk2uTl4Tp5.Text = "Border...";
            this.Esk2uTl4Tp5.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Esk2uTl4Tp5.UseVisualStyleBackColor = true;
            this.Esk2uTl4Tp5.Click += new EventHandler(this.Kog2yzWikra);
            this.QsR2uDlXSrP.Location = new Point(0x10, 0x30);
            this.QsR2uDlXSrP.Name = "labelLine2";
            this.QsR2uDlXSrP.Size = new Size(0xf4, 0x10);
            this.QsR2uDlXSrP.TabIndex = 10;
            this.Yh82uCsaGTI.Location = new Point(200, 0x5c);
            this.Yh82uCsaGTI.Name = "btnD4";
            this.Yh82uCsaGTI.Size = new Size(20, 20);
            this.Yh82uCsaGTI.TabIndex = 9;
            this.Yh82uCsaGTI.UseVisualStyleBackColor = true;
            this.Yh82uCsaGTI.Click += new EventHandler(this.poM2u2sTi7t);
            this.QVy2ueV1sAG.AutoSize = true;
            this.QVy2ueV1sAG.Location = new Point(12, 0x60);
            this.QVy2ueV1sAG.Name = "lblDock";
            this.QVy2ueV1sAG.Size = new Size(0x24, 13);
            this.QVy2ueV1sAG.TabIndex = 2;
            this.QVy2ueV1sAG.Text = "Dock:";
            this.HGU2ujs9va6.Location = new Point(200, 0x70);
            this.HGU2ujs9va6.Name = "btnD6";
            this.HGU2ujs9va6.Size = new Size(20, 20);
            this.HGU2ujs9va6.TabIndex = 9;
            this.HGU2ujs9va6.UseVisualStyleBackColor = true;
            this.HGU2ujs9va6.Click += new EventHandler(this.poM2u2sTi7t);
            this.DIL2uWgA5P1.Location = new Point(200, 0x48);
            this.DIL2uWgA5P1.Name = "btnD1";
            this.DIL2uWgA5P1.Size = new Size(20, 20);
            this.DIL2uWgA5P1.TabIndex = 9;
            this.DIL2uWgA5P1.Tag = "";
            this.DIL2uWgA5P1.UseVisualStyleBackColor = true;
            this.DIL2uWgA5P1.Click += new EventHandler(this.poM2u2sTi7t);
            this.PAY2uEFC8Ju.Location = new Point(220, 0x70);
            this.PAY2uEFC8Ju.Name = "btnD7";
            this.PAY2uEFC8Ju.Size = new Size(20, 20);
            this.PAY2uEFC8Ju.TabIndex = 9;
            this.PAY2uEFC8Ju.UseVisualStyleBackColor = true;
            this.PAY2uEFC8Ju.Click += new EventHandler(this.poM2u2sTi7t);
            this.wBk2u3eCR74.Location = new Point(220, 0x48);
            this.wBk2u3eCR74.Name = "btnD2";
            this.wBk2u3eCR74.Size = new Size(20, 20);
            this.wBk2u3eCR74.TabIndex = 9;
            this.wBk2u3eCR74.UseVisualStyleBackColor = true;
            this.wBk2u3eCR74.Click += new EventHandler(this.poM2u2sTi7t);
            this.jaU2uUa0gtX.Location = new Point(240, 0x70);
            this.jaU2uUa0gtX.Name = "btnD8";
            this.jaU2uUa0gtX.Size = new Size(20, 20);
            this.jaU2uUa0gtX.TabIndex = 9;
            this.jaU2uUa0gtX.UseVisualStyleBackColor = true;
            this.jaU2uUa0gtX.Click += new EventHandler(this.poM2u2sTi7t);
            this.wFi2uGsokZQ.Location = new Point(240, 0x48);
            this.wFi2uGsokZQ.Name = "btnD3";
            this.wFi2uGsokZQ.Size = new Size(20, 20);
            this.wFi2uGsokZQ.TabIndex = 9;
            this.wFi2uGsokZQ.UseVisualStyleBackColor = true;
            this.wFi2uGsokZQ.Click += new EventHandler(this.poM2u2sTi7t);
            this.rXs2u96dE4X.Location = new Point(240, 0x5c);
            this.rXs2u96dE4X.Name = "btnD5";
            this.rXs2u96dE4X.Size = new Size(20, 20);
            this.rXs2u96dE4X.TabIndex = 9;
            this.rXs2u96dE4X.UseVisualStyleBackColor = true;
            this.rXs2u96dE4X.Click += new EventHandler(this.poM2u2sTi7t);
            this.BJ52uhRhFGw.Controls.Add(this.LHx2uqB6IKY);
            this.BJ52uhRhFGw.Controls.Add(this.VhY2uKR4ZNX);
            this.BJ52uhRhFGw.Controls.Add(this.eqG2uagVrQP);
            this.BJ52uhRhFGw.Controls.Add(this.CLZ2umN8982);
            this.BJ52uhRhFGw.Controls.Add(this.wnv2u0EfAC8);
            this.BJ52uhRhFGw.Controls.Add(this.EGh2uPatoYp);
            this.BJ52uhRhFGw.Location = new Point(4, 0x16);
            this.BJ52uhRhFGw.Name = "tabTitle";
            this.BJ52uhRhFGw.Padding = new Padding(3);
            this.BJ52uhRhFGw.Size = new Size(0x114, 0x176);
            this.BJ52uhRhFGw.TabIndex = 2;
            this.BJ52uhRhFGw.Text = "Title";
            this.BJ52uhRhFGw.UseVisualStyleBackColor = true;
            this.LHx2uqB6IKY.AutoSize = true;
            this.LHx2uqB6IKY.Location = new Point(12, 20);
            this.LHx2uqB6IKY.Name = "lblTitleText";
            this.LHx2uqB6IKY.Size = new Size(0x1f, 13);
            this.LHx2uqB6IKY.TabIndex = 11;
            this.LHx2uqB6IKY.Text = "Text:";
            this.VhY2uKR4ZNX.AutoSize = true;
            this.VhY2uKR4ZNX.Location = new Point(12, 0x30);
            this.VhY2uKR4ZNX.Name = "lblTitleFont";
            this.VhY2uKR4ZNX.Size = new Size(0x1f, 13);
            this.VhY2uKR4ZNX.TabIndex = 10;
            this.VhY2uKR4ZNX.Text = "Font:";
            this.eqG2uagVrQP.AutoSize = true;
            this.eqG2uagVrQP.Location = new Point(12, 0x4c);
            this.eqG2uagVrQP.Name = "lblTitleColor";
            this.eqG2uagVrQP.Size = new Size(0x39, 13);
            this.eqG2uagVrQP.TabIndex = 9;
            this.eqG2uagVrQP.Text = "Text color:";
            this.CLZ2umN8982.Image = null;
            this.CLZ2umN8982.Location = new Point(0x80, 0x2c);
            this.CLZ2umN8982.Name = "tbTitleFont";
            this.CLZ2umN8982.Size = new Size(0x84, 0x15);
            this.CLZ2umN8982.TabIndex = 12;
            this.CLZ2umN8982.ButtonClick += new EventHandler(this.jKP2ugX8PLX);
            this.wnv2u0EfAC8.Color = Color.Transparent;
            this.wnv2u0EfAC8.Location = new Point(0x80, 0x48);
            this.wnv2u0EfAC8.Name = "cbxTitleColor";
            this.wnv2u0EfAC8.ShowColorName = true;
            this.wnv2u0EfAC8.Size = new Size(0x84, 0x15);
            this.wnv2u0EfAC8.TabIndex = 13;
            this.wnv2u0EfAC8.ColorSelected += new EventHandler(this.SIT2uVybYaf);
            this.EGh2uPatoYp.Location = new Point(0x80, 0x10);
            this.EGh2uPatoYp.Name = "tbTitleText";
            this.EGh2uPatoYp.Size = new Size(0x84, 20);
            this.EGh2uPatoYp.TabIndex = 14;
            this.EGh2uPatoYp.Leave += new EventHandler(this.YqT2uI2yTgY);
            this.Gij2uHpPRr5.Controls.Add(this.h5w2uxQV3Tb);
            this.Gij2uHpPRr5.Controls.Add(this.uRO2ufg0D4f);
            this.Gij2uHpPRr5.Controls.Add(this.YSd2uQIwtUZ);
            this.Gij2uHpPRr5.Controls.Add(this.moC2udPrNdC);
            this.Gij2uHpPRr5.Controls.Add(this.ul12u6IlqAA);
            this.Gij2uHpPRr5.Controls.Add(this.yjt2uBl8wuQ);
            this.Gij2uHpPRr5.Controls.Add(this.GCV2uyrSIsy);
            this.Gij2uHpPRr5.Controls.Add(this.gMX2uuyUbLd);
            this.Gij2uHpPRr5.Controls.Add(this.hxo2urhCQfQ);
            this.Gij2uHpPRr5.Controls.Add(this.aWM2ucYKYyv);
            this.Gij2uHpPRr5.Location = new Point(4, 0x16);
            this.Gij2uHpPRr5.Name = "tabValues";
            this.Gij2uHpPRr5.Padding = new Padding(3);
            this.Gij2uHpPRr5.Size = new Size(0x114, 0x176);
            this.Gij2uHpPRr5.TabIndex = 3;
            this.Gij2uHpPRr5.Text = "Values";
            this.Gij2uHpPRr5.UseVisualStyleBackColor = true;
            this.h5w2uxQV3Tb.AutoSize = true;
            this.h5w2uxQV3Tb.Location = new Point(12, 20);
            this.h5w2uxQV3Tb.Name = "lblFont";
            this.h5w2uxQV3Tb.Size = new Size(0x1f, 13);
            this.h5w2uxQV3Tb.TabIndex = 13;
            this.h5w2uxQV3Tb.Text = "Font:";
            this.uRO2ufg0D4f.AutoSize = true;
            this.uRO2ufg0D4f.Location = new Point(12, 0x30);
            this.uRO2ufg0D4f.Name = "lblTextColor";
            this.uRO2ufg0D4f.Size = new Size(0x39, 13);
            this.uRO2ufg0D4f.TabIndex = 12;
            this.uRO2ufg0D4f.Text = "Text color:";
            this.YSd2uQIwtUZ.Image = null;
            this.YSd2uQIwtUZ.Location = new Point(0x80, 0x10);
            this.YSd2uQIwtUZ.Name = "tbFont";
            this.YSd2uQIwtUZ.Size = new Size(0x84, 0x15);
            this.YSd2uQIwtUZ.TabIndex = 14;
            this.YSd2uQIwtUZ.ButtonClick += new EventHandler(this.soq2uol5cMN);
            this.moC2udPrNdC.AutoSize = true;
            this.moC2udPrNdC.Location = new Point(12, 0x4c);
            this.moC2udPrNdC.Name = "lblBorderColor";
            this.moC2udPrNdC.Size = new Size(0x43, 13);
            this.moC2udPrNdC.TabIndex = 9;
            this.moC2udPrNdC.Text = "Border color:";
            this.ul12u6IlqAA.AutoSize = true;
            this.ul12u6IlqAA.Location = new Point(12, 0x68);
            this.ul12u6IlqAA.Name = "lblFormat";
            this.ul12u6IlqAA.Size = new Size(0x2a, 13);
            this.ul12u6IlqAA.TabIndex = 10;
            this.ul12u6IlqAA.Text = "Format:";
            this.yjt2uBl8wuQ.Color = Color.Transparent;
            this.yjt2uBl8wuQ.Location = new Point(0x80, 0x2c);
            this.yjt2uBl8wuQ.Name = "cbxTextColor";
            this.yjt2uBl8wuQ.ShowColorName = true;
            this.yjt2uBl8wuQ.Size = new Size(0x84, 0x15);
            this.yjt2uBl8wuQ.TabIndex = 0x10;
            this.yjt2uBl8wuQ.ColorSelected += new EventHandler(this.hP52up4rYZA);
            this.GCV2uyrSIsy.AutoSize = true;
            this.GCV2uyrSIsy.Location = new Point(12, 0x84);
            this.GCV2uyrSIsy.Name = "lblNoDataText";
            this.GCV2uyrSIsy.Size = new Size(0x44, 13);
            this.GCV2uyrSIsy.TabIndex = 11;
            this.GCV2uyrSIsy.Text = "No data text:";
            this.gMX2uuyUbLd.Color = Color.Transparent;
            this.gMX2uuyUbLd.Location = new Point(0x80, 0x48);
            this.gMX2uuyUbLd.Name = "cbxBorderColor";
            this.gMX2uuyUbLd.ShowColorName = true;
            this.gMX2uuyUbLd.Size = new Size(0x84, 0x15);
            this.gMX2uuyUbLd.TabIndex = 15;
            this.gMX2uuyUbLd.ColorSelected += new EventHandler(this.a3X2uYKLfim);
            this.hxo2urhCQfQ.Location = new Point(0x80, 100);
            this.hxo2urhCQfQ.Name = "tbFormat";
            this.hxo2urhCQfQ.Size = new Size(0x84, 20);
            this.hxo2urhCQfQ.TabIndex = 0x12;
            this.hxo2urhCQfQ.Leave += new EventHandler(this.Bml2uASY6h7);
            this.aWM2ucYKYyv.Location = new Point(0x80, 0x80);
            this.aWM2ucYKYyv.Name = "tbNoDataText";
            this.aWM2ucYKYyv.Size = new Size(0x84, 20);
            this.aWM2ucYKYyv.TabIndex = 0x11;
            this.aWM2ucYKYyv.Leave += new EventHandler(this.WEl2ulXbmSf);
            this.QVL2usu1Xff.AutoSize = true;
            this.QVL2usu1Xff.Location = new Point(0x10, 0x10);
            this.QVL2usu1Xff.Name = "cbVisible";
            this.QVL2usu1Xff.Size = new Size(0x38, 0x11);
            this.QVL2usu1Xff.TabIndex = 6;
            this.QVL2usu1Xff.Text = "Visible";
            this.QVL2usu1Xff.UseVisualStyleBackColor = true;
            this.QVL2usu1Xff.CheckedChanged += new EventHandler(this.IKY2ycZB4K1);
            this.rmq2uRQYFZZ.AutoSize = true;
            this.rmq2uRQYFZZ.Location = new Point(0x10, 40);
            this.rmq2uRQYFZZ.Name = "cbHideIfNoData";
            this.rmq2uRQYFZZ.Size = new Size(0x5f, 0x11);
            this.rmq2uRQYFZZ.TabIndex = 6;
            this.rmq2uRQYFZZ.Text = "Hide if no data";
            this.rmq2uRQYFZZ.UseVisualStyleBackColor = true;
            this.rmq2uRQYFZZ.CheckedChanged += new EventHandler(this.JbG2yJe5MiZ);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = SystemColors.Control;
            base.Controls.Add(this.I912uOHdraa);
            base.Name = "MapEditorControl";
            base.Size = new Size(0x1b4, 0x1f8);
            this.I912uOHdraa.ResumeLayout(false);
            this.K6W2uvsXkT0.ResumeLayout(false);
            this.K6W2uvsXkT0.PerformLayout();
            this.jFM2uNlna8T.ResumeLayout(false);
            this.jFM2uNlna8T.PerformLayout();
            this.QSK2ubscn7K.ResumeLayout(false);
            this.AYf2uwbhruw.ResumeLayout(false);
            this.AYf2uwbhruw.PerformLayout();
            this.BJ52uhRhFGw.ResumeLayout(false);
            this.BJ52uhRhFGw.PerformLayout();
            this.Gij2uHpPRr5.ResumeLayout(false);
            this.Gij2uHpPRr5.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hP52up4rYZA(object  , EventArgs  )
        {
            if (!this.Egd2u7qACuS)
            {
                this.VRU2u8jl1Z1().ColorScale.TextColor = this.yjt2uBl8wuQ.Color;
                this.X0H2y63bwgw();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IKY2ycZB4K1(object  , EventArgs  )
        {
            if (!this.Egd2u7qACuS)
            {
                this.VRU2u8jl1Z1().ColorScale.Visible = this.QVL2usu1Xff.Checked;
                this.X0H2y63bwgw();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JbG2yJe5MiZ(object  , EventArgs  )
        {
            if (!this.Egd2u7qACuS)
            {
                this.VRU2u8jl1Z1().ColorScale.HideIfNoData = this.rmq2uRQYFZZ.Checked;
                this.X0H2y63bwgw();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jKP2ugX8PLX(object  , EventArgs  )
        {
            using (FontDialog dialog = new FontDialog())
            {
                dialog.Font = this.VRU2u8jl1Z1().ColorScale.TitleFont;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.VRU2u8jl1Z1().ColorScale.TitleFont = dialog.Font;
                    this.CLZ2umN8982.Text = Converter.ToString(dialog.Font);
                }
            }
            this.X0H2y63bwgw();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Kog2yzWikra(object  , EventArgs  )
        {
            using (DqhDBLftZcAcrBtYfp yfp = new DqhDBLftZcAcrBtYfp())
            {
                yfp.Border = this.VRU2u8jl1Z1().ColorScale.Border;
                if (yfp.ShowDialog() == DialogResult.OK)
                {
                    this.VRU2u8jl1Z1().ColorScale.Border = yfp.Border;
                }
            }
            this.X0H2y63bwgw();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void l3f2uMQoKIK(EventHandler  )
        {
            EventHandler objA = this.k3V2u4huIMv;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.k3V2u4huIMv, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void poM2u2sTi7t(object  , EventArgs  )
        {
            int tag = (int) (  as Button).Tag;
            this.VRU2u8jl1Z1().ColorScale.Dock = (ScaleDock) tag;
            this.f2c2yy0k2CN();
            this.X0H2y63bwgw();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rby2yumKr0W()
        {
            MyRes res = null;
            MyRes res2 = new MyRes("Forms,MapEditor,Common");
            res = new MyRes("Forms,MapEditor,MapEditorControl,General");
            this.K6W2uvsXkT0.Text = res.Get("");
            this.KVB2uL1O2wm.Text = res.Get("Mercator");
            res = new MyRes("Forms,MapEditor,MapEditorControl,ColorScale");
            this.jFM2uNlna8T.Text = res.Get("");
            this.QVL2usu1Xff.Text = res2.Get("Visible");
            this.rmq2uRQYFZZ.Text = res.Get("HideIfNoData");
            this.AYf2uwbhruw.Text = res.Get("General");
            this.Esk2uTl4Tp5.Text = res.Get("Border");
            this.Esk2uTl4Tp5.Image = Res.GetImage(0x24);
            this.Lbl2utkEGCI.Text = res.Get("Fill");
            this.Lbl2utkEGCI.Image = Res.GetImage(0x26);
            this.QVy2ueV1sAG.Text = res2.Get("Dock");
            Button[] buttonArray = new Button[] { this.DIL2uWgA5P1, this.wBk2u3eCR74, this.wFi2uGsokZQ, this.Yh82uCsaGTI, this.rXs2u96dE4X, this.HGU2ujs9va6, this.PAY2uEFC8Ju, this.jaU2uUa0gtX };
            for (int i = 0; i < buttonArray.Length; i++)
            {
                buttonArray[i].Tag = i;
            }
            this.BJ52uhRhFGw.Text = res.Get("Title");
            this.LHx2uqB6IKY.Text = res2.Get("Text");
            this.VhY2uKR4ZNX.Text = res2.Get("Font");
            this.eqG2uagVrQP.Text = res2.Get("TextColor");
            this.CLZ2umN8982.Image = Res.GetImage(0x3b);
            this.Gij2uHpPRr5.Text = res.Get("Values");
            this.YSd2uQIwtUZ.Image = Res.GetImage(0x3b);
            this.h5w2uxQV3Tb.Text = res2.Get("Font");
            this.uRO2ufg0D4f.Text = res2.Get("TextColor");
            this.moC2udPrNdC.Text = res2.Get("BorderColor");
            this.ul12u6IlqAA.Text = res2.Get("Format");
            this.GCV2uyrSIsy.Text = res.Get("NoDataText");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RrG2uXkMbii(EventHandler  )
        {
            EventHandler objA = this.k3V2u4huIMv;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.k3V2u4huIMv, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SIT2uVybYaf(object  , EventArgs  )
        {
            if (!this.Egd2u7qACuS)
            {
                this.VRU2u8jl1Z1().ColorScale.TitleColor = this.wnv2u0EfAC8.Color;
                this.X0H2y63bwgw();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void soq2uol5cMN(object  , EventArgs  )
        {
            using (FontDialog dialog = new FontDialog())
            {
                dialog.Font = this.VRU2u8jl1Z1().ColorScale.Font;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.VRU2u8jl1Z1().ColorScale.Font = dialog.Font;
                    this.YSd2uQIwtUZ.Text = Converter.ToString(dialog.Font);
                }
            }
            this.X0H2y63bwgw();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void TaN2u5kCglS(MapObject  )
        {
            this.Jhp2uSvMAx5 =  ;
            this.TQf2yB3vRJw();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TQf2yB3vRJw()
        {
            this.Egd2u7qACuS = true;
            this.KVB2uL1O2wm.Checked = this.VRU2u8jl1Z1().MercatorProjection;
            ColorScale colorScale = this.VRU2u8jl1Z1().ColorScale;
            this.QVL2usu1Xff.Checked = colorScale.Visible;
            this.rmq2uRQYFZZ.Checked = colorScale.HideIfNoData;
            this.f2c2yy0k2CN();
            this.EGh2uPatoYp.Text = colorScale.TitleText;
            this.CLZ2umN8982.Text = Converter.ToString(colorScale.TitleFont);
            this.wnv2u0EfAC8.Color = colorScale.TitleColor;
            this.YSd2uQIwtUZ.Text = Converter.ToString(colorScale.Font);
            this.yjt2uBl8wuQ.Color = colorScale.TextColor;
            this.gMX2uuyUbLd.Color = colorScale.BorderColor;
            this.hxo2urhCQfQ.Text = colorScale.Format;
            this.aWM2ucYKYyv.Text = colorScale.NoDataText;
            this.Egd2u7qACuS = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MapObject VRU2u8jl1Z1() => 
            this.Jhp2uSvMAx5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WEl2ulXbmSf(object  , EventArgs  )
        {
            this.VRU2u8jl1Z1().ColorScale.NoDataText = this.aWM2ucYKYyv.Text;
            this.X0H2y63bwgw();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void X0H2y63bwgw()
        {
            if (this.k3V2u4huIMv != null)
            {
                this.k3V2u4huIMv(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YkZ2uZSCT5I(object  , EventArgs  )
        {
            using (z7A8E2aao4X1kZcjLSv sv = new z7A8E2aao4X1kZcjLSv())
            {
                sv.Fill = this.VRU2u8jl1Z1().ColorScale.Fill;
                if (sv.ShowDialog() == DialogResult.OK)
                {
                    this.VRU2u8jl1Z1().ColorScale.Fill = sv.Fill;
                }
            }
            this.X0H2y63bwgw();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YqT2uI2yTgY(object  , EventArgs  )
        {
            this.VRU2u8jl1Z1().ColorScale.TitleText = this.EGh2uPatoYp.Text;
            this.X0H2y63bwgw();
        }
    }
}

