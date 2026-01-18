namespace S8o6Unx5fnSkGSAba4w
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Format;
    using FastReport.Forms;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class wGEqpPxmAghDutr63FL : BaseDialogForm
    {
        private TextObjectBase FLHLi7I50C;
        private int vOGLSrITSO;
        private List<FormatBase[]> lFwL7S5iYt;
        private List<int> KrcL4vrj51;
        private IContainer dtaL1q099g;
        private PageControl IaiLOFicSZ;
        private PageControlPage LToLvu636m;
        private PageControlPage CuvLNFk80W;
        private PageControlPage aLQLLwSffH;
        private PageControlPage Q1PLT2LQRT;
        private PageControlPage pw0LsV499s;
        private PageControlPage kqSLtMvkmY;
        private PageControlPage aKMLRqSPRq;
        private PageControlPage sflLCYWA96;
        private GroupBox GKtLjlGW76;
        private Label pS8LEsTJWe;
        private Label h80LU092BP;
        private Label LmjL90gwcj;
        private CheckBox JEWLGLNnn0;
        private Label BATL3gD5iW;
        private Label l5FLWUMBNc;
        private ComboBox X35LeVNFcW;
        private ComboBox NgbLbL6rIo;
        private ComboBox XF0LwclX50;
        private NumericUpDown XgWLhA2rXx;
        private ComboBox O1aLF3LMgc;
        private ComboBox yxmLDE4CJN;
        private ComboBox ML5Lqjdubq;
        private ComboBox KkALKUdIML;
        private NumericUpDown ASgLar4PTa;
        private Label M0CLmZv7Am;
        private Label DijL0CB1Ir;
        private Label cSMLPVEHwl;
        private Label wFPLHXHLaL;
        private Label CERLxd2SlJ;
        private CheckBox EHwLfOdOPe;
        private ListBox aVPLQjlsYu;
        private ListBox OjeLdZBbtT;
        private ComboBox UujL6oFA6i;
        private Label Nu4LBjk2nx;
        private ComboBox wNYLycAcpE;
        private ComboBox CadLujRoAr;
        private ComboBox p4WLrjQ2uO;
        private NumericUpDown WTXLc6hmgP;
        private Label zNwLJs9eOP;
        private Label f4wLznpBFs;
        private Label tikTZoDeoY;
        private Label cklT2lirDP;
        private CheckBox Qm6TIXnV6I;
        private ComboBox CKUTgExhG7;
        private Label MKuTVR7QfE;
        private ComboBox mTaToGgkG0;
        private ComboBox e8dTpTKIUM;
        private Label iAQTYGodZk;
        private Label qASTAqlEY9;
        private ListBox hduTlvKFZp;
        private TextBox IPsTkmq1aj;
        private ComboBox V6GT8Cypnf;
        private Label qWNT5FEDAh;
        private Label wJLTneeF2a;
        private ComboBox PEnTXgPFdC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public wGEqpPxmAghDutr63FL()
        {
            this.emZNyT16Bs();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AATNmWNAWY(object  , EventArgs  )
        {
            this.SBOL8YMRu5().PercentSymbol = this.CKUTgExhG7.Text;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BfTNqivfWE(object  , EventArgs  )
        {
            this.SBOL8YMRu5().GroupSeparator = (this.CadLujRoAr.Text != Res.Get("Misc,None")) ? this.CadLujRoAr.Text : "";
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ciTNTMbFu2()
        {
            this.JEWLGLNnn0.Checked = this.wyMLgId7G9().UseLocale;
            if (!this.wyMLgId7G9().UseLocale)
            {
                this.XgWLhA2rXx.Value = this.wyMLgId7G9().DecimalDigits;
                this.XF0LwclX50.Text = this.wyMLgId7G9().DecimalSeparator;
                this.NgbLbL6rIo.Text = this.wyMLgId7G9().GroupSeparator;
                this.X35LeVNFcW.SelectedIndex = this.wyMLgId7G9().NegativePattern;
            }
            this.EHwLfOdOPe.Checked = this.e1ZLoQQ1g2().UseLocale;
            if (!this.e1ZLoQQ1g2().UseLocale)
            {
                this.ASgLar4PTa.Value = this.e1ZLoQQ1g2().DecimalDigits;
                this.KkALKUdIML.Text = this.e1ZLoQQ1g2().DecimalSeparator;
                this.ML5Lqjdubq.Text = this.e1ZLoQQ1g2().GroupSeparator;
                this.yxmLDE4CJN.SelectedIndex = this.e1ZLoQQ1g2().PositivePattern;
                this.O1aLF3LMgc.SelectedIndex = this.e1ZLoQQ1g2().NegativePattern;
                this.UujL6oFA6i.Text = this.e1ZLoQQ1g2().CurrencySymbol;
            }
            this.aVPLQjlsYu.SelectedItem = this.XDcLYhZOv8().Format;
            this.OjeLdZBbtT.SelectedItem = this.pdYLlr6qHj().Format;
            this.Qm6TIXnV6I.Checked = this.SBOL8YMRu5().UseLocale;
            if (!this.SBOL8YMRu5().UseLocale)
            {
                this.WTXLc6hmgP.Value = this.SBOL8YMRu5().DecimalDigits;
                this.p4WLrjQ2uO.Text = this.SBOL8YMRu5().DecimalSeparator;
                this.CadLujRoAr.Text = this.SBOL8YMRu5().GroupSeparator;
                this.V6GT8Cypnf.SelectedIndex = this.SBOL8YMRu5().PositivePattern;
                this.wNYLycAcpE.SelectedIndex = this.SBOL8YMRu5().NegativePattern;
                this.CKUTgExhG7.Text = this.SBOL8YMRu5().PercentSymbol;
            }
            this.e8dTpTKIUM.Text = this.giELnPpxIt().FalseText;
            this.mTaToGgkG0.Text = this.giELnPpxIt().TrueText;
            this.IPsTkmq1aj.Text = this.CustomFormat.Format;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Cv6NDZQE5i(object  , EventArgs  )
        {
            this.SBOL8YMRu5().DecimalSeparator = this.p4WLrjQ2uO.Text;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.dtaL1q099g != null))
            {
                this.dtaL1q099g.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private CurrencyFormat e1ZLoQQ1g2() => 
            this.lFwL7S5iYt[this.vOGLSrITSO][2] as CurrencyFormat;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EanLZ7hw4D(int  )
        {
            this.vOGLSrITSO =  ;
            this.IaiLOFicSZ.ActivePageIndex = this.KrcL4vrj51[this.vOGLSrITSO];
            this.ciTNTMbFu2();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void emZNyT16Bs()
        {
            this.IaiLOFicSZ = new PageControl();
            this.LToLvu636m = new PageControlPage();
            this.CuvLNFk80W = new PageControlPage();
            this.X35LeVNFcW = new ComboBox();
            this.NgbLbL6rIo = new ComboBox();
            this.JEWLGLNnn0 = new CheckBox();
            this.XF0LwclX50 = new ComboBox();
            this.LmjL90gwcj = new Label();
            this.XgWLhA2rXx = new NumericUpDown();
            this.h80LU092BP = new Label();
            this.BATL3gD5iW = new Label();
            this.l5FLWUMBNc = new Label();
            this.aLQLLwSffH = new PageControlPage();
            this.UujL6oFA6i = new ComboBox();
            this.O1aLF3LMgc = new ComboBox();
            this.EHwLfOdOPe = new CheckBox();
            this.yxmLDE4CJN = new ComboBox();
            this.CERLxd2SlJ = new Label();
            this.ML5Lqjdubq = new ComboBox();
            this.wFPLHXHLaL = new Label();
            this.KkALKUdIML = new ComboBox();
            this.cSMLPVEHwl = new Label();
            this.ASgLar4PTa = new NumericUpDown();
            this.DijL0CB1Ir = new Label();
            this.Nu4LBjk2nx = new Label();
            this.M0CLmZv7Am = new Label();
            this.Q1PLT2LQRT = new PageControlPage();
            this.aVPLQjlsYu = new ListBox();
            this.pw0LsV499s = new PageControlPage();
            this.OjeLdZBbtT = new ListBox();
            this.kqSLtMvkmY = new PageControlPage();
            this.V6GT8Cypnf = new ComboBox();
            this.qWNT5FEDAh = new Label();
            this.Qm6TIXnV6I = new CheckBox();
            this.CKUTgExhG7 = new ComboBox();
            this.cklT2lirDP = new Label();
            this.wNYLycAcpE = new ComboBox();
            this.tikTZoDeoY = new Label();
            this.CadLujRoAr = new ComboBox();
            this.f4wLznpBFs = new Label();
            this.p4WLrjQ2uO = new ComboBox();
            this.zNwLJs9eOP = new Label();
            this.WTXLc6hmgP = new NumericUpDown();
            this.MKuTVR7QfE = new Label();
            this.aKMLRqSPRq = new PageControlPage();
            this.mTaToGgkG0 = new ComboBox();
            this.e8dTpTKIUM = new ComboBox();
            this.qASTAqlEY9 = new Label();
            this.iAQTYGodZk = new Label();
            this.sflLCYWA96 = new PageControlPage();
            this.hduTlvKFZp = new ListBox();
            this.IPsTkmq1aj = new TextBox();
            this.GKtLjlGW76 = new GroupBox();
            this.pS8LEsTJWe = new Label();
            this.wJLTneeF2a = new Label();
            this.PEnTXgPFdC = new ComboBox();
            this.IaiLOFicSZ.SuspendLayout();
            this.CuvLNFk80W.SuspendLayout();
            this.XgWLhA2rXx.BeginInit();
            this.aLQLLwSffH.SuspendLayout();
            this.ASgLar4PTa.BeginInit();
            this.Q1PLT2LQRT.SuspendLayout();
            this.pw0LsV499s.SuspendLayout();
            this.kqSLtMvkmY.SuspendLayout();
            this.WTXLc6hmgP.BeginInit();
            this.aKMLRqSPRq.SuspendLayout();
            this.sflLCYWA96.SuspendLayout();
            this.GKtLjlGW76.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0xe8, 0x15c);
            base.btnCancel.Location = new Point(0x138, 0x15c);
            this.IaiLOFicSZ.Controls.Add(this.LToLvu636m);
            this.IaiLOFicSZ.Controls.Add(this.CuvLNFk80W);
            this.IaiLOFicSZ.Controls.Add(this.aLQLLwSffH);
            this.IaiLOFicSZ.Controls.Add(this.Q1PLT2LQRT);
            this.IaiLOFicSZ.Controls.Add(this.pw0LsV499s);
            this.IaiLOFicSZ.Controls.Add(this.kqSLtMvkmY);
            this.IaiLOFicSZ.Controls.Add(this.aKMLRqSPRq);
            this.IaiLOFicSZ.Controls.Add(this.sflLCYWA96);
            this.IaiLOFicSZ.Location = new Point(12, 0x2c);
            this.IaiLOFicSZ.Name = "pc1";
            this.IaiLOFicSZ.SelectorWidth = 0x80;
            this.IaiLOFicSZ.Size = new Size(0x178, 0x124);
            this.IaiLOFicSZ.TabIndex = 1;
            this.IaiLOFicSZ.Text = "pageControl1";
            this.IaiLOFicSZ.PageSelected += new EventHandler(this.hNpNQJvMDo);
            this.LToLvu636m.BackColor = SystemColors.Window;
            this.LToLvu636m.Dock = DockStyle.Fill;
            this.LToLvu636m.Location = new Point(0x80, 1);
            this.LToLvu636m.Name = "pnGeneral";
            this.LToLvu636m.Size = new Size(0xf7, 290);
            this.LToLvu636m.TabIndex = 0;
            this.LToLvu636m.Text = "General";
            this.CuvLNFk80W.BackColor = SystemColors.Window;
            this.CuvLNFk80W.Controls.Add(this.X35LeVNFcW);
            this.CuvLNFk80W.Controls.Add(this.NgbLbL6rIo);
            this.CuvLNFk80W.Controls.Add(this.JEWLGLNnn0);
            this.CuvLNFk80W.Controls.Add(this.XF0LwclX50);
            this.CuvLNFk80W.Controls.Add(this.LmjL90gwcj);
            this.CuvLNFk80W.Controls.Add(this.XgWLhA2rXx);
            this.CuvLNFk80W.Controls.Add(this.h80LU092BP);
            this.CuvLNFk80W.Controls.Add(this.BATL3gD5iW);
            this.CuvLNFk80W.Controls.Add(this.l5FLWUMBNc);
            this.CuvLNFk80W.Dock = DockStyle.Fill;
            this.CuvLNFk80W.Location = new Point(0x80, 1);
            this.CuvLNFk80W.Name = "pnNumber";
            this.CuvLNFk80W.Size = new Size(0xf7, 290);
            this.CuvLNFk80W.TabIndex = 1;
            this.CuvLNFk80W.Text = "Number";
            this.X35LeVNFcW.DropDownStyle = ComboBoxStyle.DropDownList;
            this.X35LeVNFcW.FormattingEnabled = true;
            this.X35LeVNFcW.Location = new Point(0xb0, 0x70);
            this.X35LeVNFcW.Name = "cbxNumberNegativePattern";
            this.X35LeVNFcW.Size = new Size(0x38, 0x15);
            this.X35LeVNFcW.TabIndex = 10;
            this.X35LeVNFcW.SelectedValueChanged += new EventHandler(this.WY8NjLtU8e);
            this.NgbLbL6rIo.FormattingEnabled = true;
            this.NgbLbL6rIo.Location = new Point(0xb0, 0x58);
            this.NgbLbL6rIo.Name = "cbxNumberGroupSeparator";
            this.NgbLbL6rIo.Size = new Size(0x38, 0x15);
            this.NgbLbL6rIo.TabIndex = 9;
            this.NgbLbL6rIo.TextChanged += new EventHandler(this.vJSNCxJh2x);
            this.JEWLGLNnn0.AutoSize = true;
            this.JEWLGLNnn0.Location = new Point(0x10, 0x10);
            this.JEWLGLNnn0.Name = "cbNumberUseLocale";
            this.JEWLGLNnn0.Size = new Size(0x73, 0x11);
            this.JEWLGLNnn0.TabIndex = 0;
            this.JEWLGLNnn0.Text = "Use locale settings";
            this.JEWLGLNnn0.UseVisualStyleBackColor = true;
            this.JEWLGLNnn0.CheckedChanged += new EventHandler(this.T3gNsUZ0m9);
            this.XF0LwclX50.FormattingEnabled = true;
            this.XF0LwclX50.Location = new Point(0xb0, 0x40);
            this.XF0LwclX50.Name = "cbxNumberDecimalSeparator";
            this.XF0LwclX50.Size = new Size(0x38, 0x15);
            this.XF0LwclX50.TabIndex = 7;
            this.XF0LwclX50.TextChanged += new EventHandler(this.ka9NRrmNs5);
            this.LmjL90gwcj.AutoSize = true;
            this.LmjL90gwcj.Location = new Point(0x10, 0x2c);
            this.LmjL90gwcj.Name = "lblNumberDecimalDigits";
            this.LmjL90gwcj.Size = new Size(0x4b, 13);
            this.LmjL90gwcj.TabIndex = 1;
            this.LmjL90gwcj.Text = "Decimal digits:";
            this.XgWLhA2rXx.Location = new Point(0xb0, 40);
            this.XgWLhA2rXx.Name = "udNumberDecimalDigits";
            this.XgWLhA2rXx.Size = new Size(0x38, 20);
            this.XgWLhA2rXx.TabIndex = 6;
            this.XgWLhA2rXx.ValueChanged += new EventHandler(this.To1Nt6jlFt);
            this.h80LU092BP.AutoSize = true;
            this.h80LU092BP.Location = new Point(0x10, 0x44);
            this.h80LU092BP.Name = "lblNumberDecimalSeparator";
            this.h80LU092BP.Size = new Size(0x61, 13);
            this.h80LU092BP.TabIndex = 2;
            this.h80LU092BP.Text = "Decimal separator:";
            this.BATL3gD5iW.AutoSize = true;
            this.BATL3gD5iW.Location = new Point(0x10, 0x74);
            this.BATL3gD5iW.Name = "lblNumberNegativePattern";
            this.BATL3gD5iW.Size = new Size(0x5d, 13);
            this.BATL3gD5iW.TabIndex = 5;
            this.BATL3gD5iW.Text = "Negative pattern:";
            this.l5FLWUMBNc.AutoSize = true;
            this.l5FLWUMBNc.Location = new Point(0x10, 0x5c);
            this.l5FLWUMBNc.Name = "lblNumberGroupSeparator";
            this.l5FLWUMBNc.Size = new Size(90, 13);
            this.l5FLWUMBNc.TabIndex = 4;
            this.l5FLWUMBNc.Text = "Group separator:";
            this.aLQLLwSffH.BackColor = SystemColors.Window;
            this.aLQLLwSffH.Controls.Add(this.UujL6oFA6i);
            this.aLQLLwSffH.Controls.Add(this.O1aLF3LMgc);
            this.aLQLLwSffH.Controls.Add(this.EHwLfOdOPe);
            this.aLQLLwSffH.Controls.Add(this.yxmLDE4CJN);
            this.aLQLLwSffH.Controls.Add(this.CERLxd2SlJ);
            this.aLQLLwSffH.Controls.Add(this.ML5Lqjdubq);
            this.aLQLLwSffH.Controls.Add(this.wFPLHXHLaL);
            this.aLQLLwSffH.Controls.Add(this.KkALKUdIML);
            this.aLQLLwSffH.Controls.Add(this.cSMLPVEHwl);
            this.aLQLLwSffH.Controls.Add(this.ASgLar4PTa);
            this.aLQLLwSffH.Controls.Add(this.DijL0CB1Ir);
            this.aLQLLwSffH.Controls.Add(this.Nu4LBjk2nx);
            this.aLQLLwSffH.Controls.Add(this.M0CLmZv7Am);
            this.aLQLLwSffH.Dock = DockStyle.Fill;
            this.aLQLLwSffH.Location = new Point(0x80, 1);
            this.aLQLLwSffH.Name = "pnCurrency";
            this.aLQLLwSffH.Size = new Size(0xf7, 290);
            this.aLQLLwSffH.TabIndex = 2;
            this.aLQLLwSffH.Text = "Currency";
            this.UujL6oFA6i.FormattingEnabled = true;
            this.UujL6oFA6i.Location = new Point(0xb0, 160);
            this.UujL6oFA6i.Name = "cbxCurrencySymbol";
            this.UujL6oFA6i.Size = new Size(0x38, 0x15);
            this.UujL6oFA6i.TabIndex = 10;
            this.UujL6oFA6i.TextChanged += new EventHandler(this.RcmNeX83Z4);
            this.O1aLF3LMgc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.O1aLF3LMgc.FormattingEnabled = true;
            this.O1aLF3LMgc.Location = new Point(0xb0, 0x88);
            this.O1aLF3LMgc.Name = "cbxCurrencyNegativePattern";
            this.O1aLF3LMgc.Size = new Size(0x38, 0x15);
            this.O1aLF3LMgc.TabIndex = 10;
            this.O1aLF3LMgc.SelectedValueChanged += new EventHandler(this.Jj8NWEoxFW);
            this.EHwLfOdOPe.AutoSize = true;
            this.EHwLfOdOPe.Location = new Point(0x10, 0x10);
            this.EHwLfOdOPe.Name = "cbCurrencyUseLocale";
            this.EHwLfOdOPe.Size = new Size(0x73, 0x11);
            this.EHwLfOdOPe.TabIndex = 0;
            this.EHwLfOdOPe.Text = "Use locale settings";
            this.EHwLfOdOPe.UseVisualStyleBackColor = true;
            this.EHwLfOdOPe.CheckedChanged += new EventHandler(this.GkxNEJoEHh);
            this.yxmLDE4CJN.DropDownStyle = ComboBoxStyle.DropDownList;
            this.yxmLDE4CJN.FormattingEnabled = true;
            this.yxmLDE4CJN.Location = new Point(0xb0, 0x70);
            this.yxmLDE4CJN.Name = "cbxCurrencyPositivePattern";
            this.yxmLDE4CJN.Size = new Size(0x38, 0x15);
            this.yxmLDE4CJN.TabIndex = 10;
            this.yxmLDE4CJN.SelectedValueChanged += new EventHandler(this.Q6fN3Z2V0B);
            this.CERLxd2SlJ.AutoSize = true;
            this.CERLxd2SlJ.Location = new Point(0x10, 0x2c);
            this.CERLxd2SlJ.Name = "lblCurrencyDecimalDigits";
            this.CERLxd2SlJ.Size = new Size(0x4b, 13);
            this.CERLxd2SlJ.TabIndex = 1;
            this.CERLxd2SlJ.Text = "Decimal digits:";
            this.ML5Lqjdubq.FormattingEnabled = true;
            this.ML5Lqjdubq.Location = new Point(0xb0, 0x58);
            this.ML5Lqjdubq.Name = "cbxCurrencyGroupSeparator";
            this.ML5Lqjdubq.Size = new Size(0x38, 0x15);
            this.ML5Lqjdubq.TabIndex = 9;
            this.ML5Lqjdubq.TextChanged += new EventHandler(this.G10NGngMnq);
            this.wFPLHXHLaL.AutoSize = true;
            this.wFPLHXHLaL.Location = new Point(0x10, 0x44);
            this.wFPLHXHLaL.Name = "lblCurrencyDecimalSeparator";
            this.wFPLHXHLaL.Size = new Size(0x61, 13);
            this.wFPLHXHLaL.TabIndex = 2;
            this.wFPLHXHLaL.Text = "Decimal separator:";
            this.KkALKUdIML.FormattingEnabled = true;
            this.KkALKUdIML.Location = new Point(0xb0, 0x40);
            this.KkALKUdIML.Name = "cbxCurrencyDecimalSeparator";
            this.KkALKUdIML.Size = new Size(0x38, 0x15);
            this.KkALKUdIML.TabIndex = 7;
            this.KkALKUdIML.TextChanged += new EventHandler(this.Fx7N9OixOT);
            this.cSMLPVEHwl.AutoSize = true;
            this.cSMLPVEHwl.Location = new Point(0x10, 0x5c);
            this.cSMLPVEHwl.Name = "lblCurrencyGroupSeparator";
            this.cSMLPVEHwl.Size = new Size(90, 13);
            this.cSMLPVEHwl.TabIndex = 4;
            this.cSMLPVEHwl.Text = "Group separator:";
            this.ASgLar4PTa.Location = new Point(0xb0, 40);
            this.ASgLar4PTa.Name = "udCurrencyDecimalDigits";
            this.ASgLar4PTa.Size = new Size(0x38, 20);
            this.ASgLar4PTa.TabIndex = 6;
            this.ASgLar4PTa.ValueChanged += new EventHandler(this.kd6NUHCbSv);
            this.DijL0CB1Ir.AutoSize = true;
            this.DijL0CB1Ir.Location = new Point(0x10, 0x74);
            this.DijL0CB1Ir.Name = "lblCurrencyPositivePattern";
            this.DijL0CB1Ir.Size = new Size(0x57, 13);
            this.DijL0CB1Ir.TabIndex = 5;
            this.DijL0CB1Ir.Text = "Positive pattern:";
            this.Nu4LBjk2nx.AutoSize = true;
            this.Nu4LBjk2nx.Location = new Point(0x10, 0xa4);
            this.Nu4LBjk2nx.Name = "lblCurrencySymbol";
            this.Nu4LBjk2nx.Size = new Size(0x5b, 13);
            this.Nu4LBjk2nx.TabIndex = 5;
            this.Nu4LBjk2nx.Text = "Currency symbol:";
            this.M0CLmZv7Am.AutoSize = true;
            this.M0CLmZv7Am.Location = new Point(0x10, 140);
            this.M0CLmZv7Am.Name = "lblCurrencyNegativePattern";
            this.M0CLmZv7Am.Size = new Size(0x5d, 13);
            this.M0CLmZv7Am.TabIndex = 5;
            this.M0CLmZv7Am.Text = "Negative pattern:";
            this.Q1PLT2LQRT.BackColor = SystemColors.Window;
            this.Q1PLT2LQRT.Controls.Add(this.aVPLQjlsYu);
            this.Q1PLT2LQRT.Dock = DockStyle.Fill;
            this.Q1PLT2LQRT.Location = new Point(0x80, 1);
            this.Q1PLT2LQRT.Name = "pnDate";
            this.Q1PLT2LQRT.Size = new Size(0xf7, 290);
            this.Q1PLT2LQRT.TabIndex = 3;
            this.Q1PLT2LQRT.Text = "Date";
            this.aVPLQjlsYu.DrawMode = DrawMode.OwnerDrawFixed;
            this.aVPLQjlsYu.FormattingEnabled = true;
            this.aVPLQjlsYu.IntegralHeight = false;
            this.aVPLQjlsYu.Location = new Point(0x10, 0x10);
            this.aVPLQjlsYu.Name = "lbxDates";
            this.aVPLQjlsYu.Size = new Size(0xd8, 0xc0);
            this.aVPLQjlsYu.TabIndex = 0;
            this.aVPLQjlsYu.DrawItem += new DrawItemEventHandler(this.IyiNdPamcP);
            this.aVPLQjlsYu.SelectedIndexChanged += new EventHandler(this.mEsNbMLAvx);
            this.pw0LsV499s.BackColor = SystemColors.Window;
            this.pw0LsV499s.Controls.Add(this.OjeLdZBbtT);
            this.pw0LsV499s.Dock = DockStyle.Fill;
            this.pw0LsV499s.Location = new Point(0x80, 1);
            this.pw0LsV499s.Name = "pnTime";
            this.pw0LsV499s.Size = new Size(0xf7, 290);
            this.pw0LsV499s.TabIndex = 4;
            this.pw0LsV499s.Text = "Time";
            this.OjeLdZBbtT.DrawMode = DrawMode.OwnerDrawFixed;
            this.OjeLdZBbtT.FormattingEnabled = true;
            this.OjeLdZBbtT.IntegralHeight = false;
            this.OjeLdZBbtT.Location = new Point(0x10, 0x10);
            this.OjeLdZBbtT.Name = "lbxTimes";
            this.OjeLdZBbtT.Size = new Size(0xd8, 0xc0);
            this.OjeLdZBbtT.TabIndex = 0;
            this.OjeLdZBbtT.DrawItem += new DrawItemEventHandler(this.IyiNdPamcP);
            this.OjeLdZBbtT.SelectedIndexChanged += new EventHandler(this.VBZNwd4Hit);
            this.kqSLtMvkmY.BackColor = SystemColors.Window;
            this.kqSLtMvkmY.Controls.Add(this.V6GT8Cypnf);
            this.kqSLtMvkmY.Controls.Add(this.qWNT5FEDAh);
            this.kqSLtMvkmY.Controls.Add(this.Qm6TIXnV6I);
            this.kqSLtMvkmY.Controls.Add(this.CKUTgExhG7);
            this.kqSLtMvkmY.Controls.Add(this.cklT2lirDP);
            this.kqSLtMvkmY.Controls.Add(this.wNYLycAcpE);
            this.kqSLtMvkmY.Controls.Add(this.tikTZoDeoY);
            this.kqSLtMvkmY.Controls.Add(this.CadLujRoAr);
            this.kqSLtMvkmY.Controls.Add(this.f4wLznpBFs);
            this.kqSLtMvkmY.Controls.Add(this.p4WLrjQ2uO);
            this.kqSLtMvkmY.Controls.Add(this.zNwLJs9eOP);
            this.kqSLtMvkmY.Controls.Add(this.WTXLc6hmgP);
            this.kqSLtMvkmY.Controls.Add(this.MKuTVR7QfE);
            this.kqSLtMvkmY.Dock = DockStyle.Fill;
            this.kqSLtMvkmY.Location = new Point(0x80, 1);
            this.kqSLtMvkmY.Name = "pnPercent";
            this.kqSLtMvkmY.Size = new Size(0xf7, 290);
            this.kqSLtMvkmY.TabIndex = 5;
            this.kqSLtMvkmY.Text = "Percent";
            this.V6GT8Cypnf.DropDownStyle = ComboBoxStyle.DropDownList;
            this.V6GT8Cypnf.FormattingEnabled = true;
            this.V6GT8Cypnf.Location = new Point(0xb0, 0x70);
            this.V6GT8Cypnf.Name = "cbxPercentPositivePattern";
            this.V6GT8Cypnf.Size = new Size(0x38, 0x15);
            this.V6GT8Cypnf.TabIndex = 12;
            this.V6GT8Cypnf.SelectedValueChanged += new EventHandler(this.fj1NKiUvqc);
            this.qWNT5FEDAh.AutoSize = true;
            this.qWNT5FEDAh.Location = new Point(0x10, 0x74);
            this.qWNT5FEDAh.Name = "lblPercentPositivePattern";
            this.qWNT5FEDAh.Size = new Size(0x57, 13);
            this.qWNT5FEDAh.TabIndex = 11;
            this.qWNT5FEDAh.Text = "Positive pattern:";
            this.Qm6TIXnV6I.AutoSize = true;
            this.Qm6TIXnV6I.Location = new Point(0x10, 0x10);
            this.Qm6TIXnV6I.Name = "cbPercentUseLocale";
            this.Qm6TIXnV6I.Size = new Size(0x73, 0x11);
            this.Qm6TIXnV6I.TabIndex = 0;
            this.Qm6TIXnV6I.Text = "Use locale settings";
            this.Qm6TIXnV6I.UseVisualStyleBackColor = true;
            this.Qm6TIXnV6I.CheckedChanged += new EventHandler(this.KaFNh20YTX);
            this.CKUTgExhG7.FormattingEnabled = true;
            this.CKUTgExhG7.Location = new Point(0xb0, 160);
            this.CKUTgExhG7.Name = "cbxPercentSymbol";
            this.CKUTgExhG7.Size = new Size(0x38, 0x15);
            this.CKUTgExhG7.TabIndex = 10;
            this.CKUTgExhG7.TextChanged += new EventHandler(this.AATNmWNAWY);
            this.cklT2lirDP.AutoSize = true;
            this.cklT2lirDP.Location = new Point(0x10, 0x2c);
            this.cklT2lirDP.Name = "lblPercentDecimalDigits";
            this.cklT2lirDP.Size = new Size(0x4b, 13);
            this.cklT2lirDP.TabIndex = 1;
            this.cklT2lirDP.Text = "Decimal digits:";
            this.wNYLycAcpE.DropDownStyle = ComboBoxStyle.DropDownList;
            this.wNYLycAcpE.FormattingEnabled = true;
            this.wNYLycAcpE.Location = new Point(0xb0, 0x88);
            this.wNYLycAcpE.Name = "cbxPercentNegativePattern";
            this.wNYLycAcpE.Size = new Size(0x38, 0x15);
            this.wNYLycAcpE.TabIndex = 10;
            this.wNYLycAcpE.SelectedValueChanged += new EventHandler(this.jFeNaHV9Ob);
            this.tikTZoDeoY.AutoSize = true;
            this.tikTZoDeoY.Location = new Point(0x10, 0x44);
            this.tikTZoDeoY.Name = "lblPercentDecimalSeparator";
            this.tikTZoDeoY.Size = new Size(0x61, 13);
            this.tikTZoDeoY.TabIndex = 2;
            this.tikTZoDeoY.Text = "Decimal separator:";
            this.CadLujRoAr.FormattingEnabled = true;
            this.CadLujRoAr.Location = new Point(0xb0, 0x58);
            this.CadLujRoAr.Name = "cbxPercentGroupSeparator";
            this.CadLujRoAr.Size = new Size(0x38, 0x15);
            this.CadLujRoAr.TabIndex = 9;
            this.CadLujRoAr.TextChanged += new EventHandler(this.BfTNqivfWE);
            this.f4wLznpBFs.AutoSize = true;
            this.f4wLznpBFs.Location = new Point(0x10, 0x5c);
            this.f4wLznpBFs.Name = "lblPercentGroupSeparator";
            this.f4wLznpBFs.Size = new Size(90, 13);
            this.f4wLznpBFs.TabIndex = 4;
            this.f4wLznpBFs.Text = "Group separator:";
            this.p4WLrjQ2uO.FormattingEnabled = true;
            this.p4WLrjQ2uO.Location = new Point(0xb0, 0x40);
            this.p4WLrjQ2uO.Name = "cbxPercentDecimalSeparator";
            this.p4WLrjQ2uO.Size = new Size(0x38, 0x15);
            this.p4WLrjQ2uO.TabIndex = 7;
            this.p4WLrjQ2uO.TextChanged += new EventHandler(this.Cv6NDZQE5i);
            this.zNwLJs9eOP.AutoSize = true;
            this.zNwLJs9eOP.Location = new Point(0x10, 140);
            this.zNwLJs9eOP.Name = "lblPercentNegativePattern";
            this.zNwLJs9eOP.Size = new Size(0x5d, 13);
            this.zNwLJs9eOP.TabIndex = 5;
            this.zNwLJs9eOP.Text = "Negative pattern:";
            this.WTXLc6hmgP.Location = new Point(0xb0, 40);
            this.WTXLc6hmgP.Name = "udPercentDecimalDigits";
            this.WTXLc6hmgP.Size = new Size(0x38, 20);
            this.WTXLc6hmgP.TabIndex = 6;
            this.WTXLc6hmgP.ValueChanged += new EventHandler(this.k10NFRW7bU);
            this.MKuTVR7QfE.AutoSize = true;
            this.MKuTVR7QfE.Location = new Point(0x10, 0xa4);
            this.MKuTVR7QfE.Name = "lblPercentSymbol";
            this.MKuTVR7QfE.Size = new Size(0x54, 13);
            this.MKuTVR7QfE.TabIndex = 5;
            this.MKuTVR7QfE.Text = "Percent symbol:";
            this.aKMLRqSPRq.BackColor = SystemColors.Window;
            this.aKMLRqSPRq.Controls.Add(this.mTaToGgkG0);
            this.aKMLRqSPRq.Controls.Add(this.e8dTpTKIUM);
            this.aKMLRqSPRq.Controls.Add(this.qASTAqlEY9);
            this.aKMLRqSPRq.Controls.Add(this.iAQTYGodZk);
            this.aKMLRqSPRq.Dock = DockStyle.Fill;
            this.aKMLRqSPRq.Location = new Point(0x80, 1);
            this.aKMLRqSPRq.Name = "pnBoolean";
            this.aKMLRqSPRq.Size = new Size(0xf7, 290);
            this.aKMLRqSPRq.TabIndex = 6;
            this.aKMLRqSPRq.Text = "Boolean";
            this.mTaToGgkG0.FormattingEnabled = true;
            this.mTaToGgkG0.Location = new Point(0x98, 40);
            this.mTaToGgkG0.Name = "cbxBooleanTrue";
            this.mTaToGgkG0.Size = new Size(80, 0x15);
            this.mTaToGgkG0.TabIndex = 3;
            this.mTaToGgkG0.TextChanged += new EventHandler(this.plrNPqNQ2J);
            this.e8dTpTKIUM.FormattingEnabled = true;
            this.e8dTpTKIUM.Location = new Point(0x98, 0x10);
            this.e8dTpTKIUM.Name = "cbxBooleanFalse";
            this.e8dTpTKIUM.Size = new Size(80, 0x15);
            this.e8dTpTKIUM.TabIndex = 2;
            this.e8dTpTKIUM.TextChanged += new EventHandler(this.xoUN0f2UbW);
            this.qASTAqlEY9.AutoSize = true;
            this.qASTAqlEY9.Location = new Point(0x10, 20);
            this.qASTAqlEY9.Name = "lblBooleanFalse";
            this.qASTAqlEY9.Size = new Size(0x58, 13);
            this.qASTAqlEY9.TabIndex = 0;
            this.qASTAqlEY9.Text = "False value text:";
            this.iAQTYGodZk.AutoSize = true;
            this.iAQTYGodZk.Location = new Point(0x10, 0x2c);
            this.iAQTYGodZk.Name = "lblBooleanTrue";
            this.iAQTYGodZk.Size = new Size(0x55, 13);
            this.iAQTYGodZk.TabIndex = 1;
            this.iAQTYGodZk.Text = "True value text:";
            this.sflLCYWA96.BackColor = SystemColors.Window;
            this.sflLCYWA96.Controls.Add(this.hduTlvKFZp);
            this.sflLCYWA96.Controls.Add(this.IPsTkmq1aj);
            this.sflLCYWA96.Dock = DockStyle.Fill;
            this.sflLCYWA96.Location = new Point(0x80, 1);
            this.sflLCYWA96.Name = "pnCustom";
            this.sflLCYWA96.Size = new Size(0xf7, 290);
            this.sflLCYWA96.TabIndex = 7;
            this.sflLCYWA96.Text = "Custom";
            this.hduTlvKFZp.DrawMode = DrawMode.OwnerDrawFixed;
            this.hduTlvKFZp.FormattingEnabled = true;
            this.hduTlvKFZp.IntegralHeight = false;
            this.hduTlvKFZp.Location = new Point(0x10, 0x2c);
            this.hduTlvKFZp.Name = "lbxCustom";
            this.hduTlvKFZp.Size = new Size(0xd8, 0xa4);
            this.hduTlvKFZp.TabIndex = 1;
            this.hduTlvKFZp.DrawItem += new DrawItemEventHandler(this.XEQN6guDZX);
            this.hduTlvKFZp.SelectedIndexChanged += new EventHandler(this.RecNHBW4Jf);
            this.IPsTkmq1aj.Location = new Point(0x10, 0x10);
            this.IPsTkmq1aj.Name = "tbCustom";
            this.IPsTkmq1aj.Size = new Size(0xd8, 20);
            this.IPsTkmq1aj.TabIndex = 0;
            this.IPsTkmq1aj.TextChanged += new EventHandler(this.wtVNxX6HA4);
            this.GKtLjlGW76.BackColor = SystemColors.Window;
            this.GKtLjlGW76.Controls.Add(this.pS8LEsTJWe);
            this.GKtLjlGW76.Location = new Point(0x9c, 270);
            this.GKtLjlGW76.Name = "gbSample";
            this.GKtLjlGW76.Size = new Size(0xd8, 0x30);
            this.GKtLjlGW76.TabIndex = 3;
            this.GKtLjlGW76.TabStop = false;
            this.GKtLjlGW76.Text = "Sample";
            this.pS8LEsTJWe.AutoSize = true;
            this.pS8LEsTJWe.Location = new Point(12, 20);
            this.pS8LEsTJWe.Name = "lblSample";
            this.pS8LEsTJWe.Size = new Size(0x29, 13);
            this.pS8LEsTJWe.TabIndex = 0;
            this.pS8LEsTJWe.Text = "Sample";
            this.wJLTneeF2a.AutoSize = true;
            this.wJLTneeF2a.Location = new Point(12, 0x10);
            this.wJLTneeF2a.Name = "lblExpression";
            this.wJLTneeF2a.Size = new Size(0x3f, 13);
            this.wJLTneeF2a.TabIndex = 4;
            this.wJLTneeF2a.Text = "Expression:";
            this.PEnTXgPFdC.DropDownStyle = ComboBoxStyle.DropDownList;
            this.PEnTXgPFdC.FormattingEnabled = true;
            this.PEnTXgPFdC.Location = new Point(140, 12);
            this.PEnTXgPFdC.Name = "cbxExpression";
            this.PEnTXgPFdC.Size = new Size(0xf8, 0x15);
            this.PEnTXgPFdC.TabIndex = 5;
            this.PEnTXgPFdC.SelectedIndexChanged += new EventHandler(this.T7SNfLkhM3);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x18e, 0x17f);
            base.Controls.Add(this.PEnTXgPFdC);
            base.Controls.Add(this.wJLTneeF2a);
            base.Controls.Add(this.GKtLjlGW76);
            base.Controls.Add(this.IaiLOFicSZ);
            base.Name = "FormatEditorForm";
            this.Text = "Select Format";
            base.Shown += new EventHandler(this.FuvNBoM79t);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.IaiLOFicSZ, 0);
            base.Controls.SetChildIndex(this.GKtLjlGW76, 0);
            base.Controls.SetChildIndex(this.wJLTneeF2a, 0);
            base.Controls.SetChildIndex(this.PEnTXgPFdC, 0);
            this.IaiLOFicSZ.ResumeLayout(false);
            this.CuvLNFk80W.ResumeLayout(false);
            this.CuvLNFk80W.PerformLayout();
            this.XgWLhA2rXx.EndInit();
            this.aLQLLwSffH.ResumeLayout(false);
            this.aLQLLwSffH.PerformLayout();
            this.ASgLar4PTa.EndInit();
            this.Q1PLT2LQRT.ResumeLayout(false);
            this.pw0LsV499s.ResumeLayout(false);
            this.kqSLtMvkmY.ResumeLayout(false);
            this.kqSLtMvkmY.PerformLayout();
            this.WTXLc6hmgP.EndInit();
            this.aKMLRqSPRq.ResumeLayout(false);
            this.aKMLRqSPRq.PerformLayout();
            this.sflLCYWA96.ResumeLayout(false);
            this.sflLCYWA96.PerformLayout();
            this.GKtLjlGW76.ResumeLayout(false);
            this.GKtLjlGW76.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fj1NKiUvqc(object  , EventArgs  )
        {
            this.SBOL8YMRu5().PositivePattern = this.V6GT8Cypnf.SelectedIndex;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FuvNBoM79t(object  , EventArgs  )
        {
            this.aVPLQjlsYu.Height = ((this.Q1PLT2LQRT.Height - this.GKtLjlGW76.Height) - 0x20) - this.aVPLQjlsYu.Top;
            this.OjeLdZBbtT.Height = ((this.Q1PLT2LQRT.Height - this.GKtLjlGW76.Height) - 0x20) - this.OjeLdZBbtT.Top;
            this.hduTlvKFZp.Height = ((this.Q1PLT2LQRT.Height - this.GKtLjlGW76.Height) - 0x20) - this.hduTlvKFZp.Top;
            this.aVPLQjlsYu.ItemHeight = FNF0rwJJ4ldsuMELpeu.QudISKcRn2i();
            this.OjeLdZBbtT.ItemHeight = FNF0rwJJ4ldsuMELpeu.QudISKcRn2i();
            this.hduTlvKFZp.ItemHeight = FNF0rwJJ4ldsuMELpeu.QudISKcRn2i();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Fx7N9OixOT(object  , EventArgs  )
        {
            this.e1ZLoQQ1g2().DecimalSeparator = this.KkALKUdIML.Text;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void G10NGngMnq(object  , EventArgs  )
        {
            this.e1ZLoQQ1g2().GroupSeparator = (this.ML5Lqjdubq.Text != Res.Get("Misc,None")) ? this.ML5Lqjdubq.Text : "";
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private BooleanFormat giELnPpxIt() => 
            this.lFwL7S5iYt[this.vOGLSrITSO][6] as BooleanFormat;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GkxNEJoEHh(object  , EventArgs  )
        {
            this.e1ZLoQQ1g2().UseLocale = this.EHwLfOdOPe.Checked;
            if (this.EHwLfOdOPe.Checked)
            {
                NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
                this.ASgLar4PTa.Value = numberFormat.CurrencyDecimalDigits;
                this.KkALKUdIML.Text = numberFormat.CurrencyDecimalSeparator;
                this.ML5Lqjdubq.Text = numberFormat.CurrencyGroupSeparator;
                this.yxmLDE4CJN.SelectedIndex = numberFormat.CurrencyPositivePattern;
                this.O1aLF3LMgc.SelectedIndex = numberFormat.CurrencyNegativePattern;
                this.UujL6oFA6i.Text = numberFormat.CurrencySymbol;
            }
            Control[] controlArray2 = new Control[] { this.CERLxd2SlJ, this.ASgLar4PTa, this.wFPLHXHLaL, this.KkALKUdIML, this.cSMLPVEHwl, this.ML5Lqjdubq, this.DijL0CB1Ir, this.yxmLDE4CJN, this.M0CLmZv7Am };
            controlArray2[9] = this.O1aLF3LMgc;
            controlArray2[10] = this.Nu4LBjk2nx;
            controlArray2[11] = this.UujL6oFA6i;
            foreach (Control control in controlArray2)
            {
                control.Enabled = !this.EHwLfOdOPe.Checked;
            }
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hNpNQJvMDo(object  , EventArgs  )
        {
            this.KrcL4vrj51[this.vOGLSrITSO] = this.IaiLOFicSZ.ActivePageIndex;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IyiNdPamcP(object  , DrawItemEventArgs  )
        {
             .DrawBackground();
            if ( .Index >= 0)
            {
                string text = (string) (  as ListBox).Items[ .Index];
                string str2 = string.Format("{0:" + text + "}", new DateTime(0x7d7, 11, 30, 13, 30, 0));
                TextRenderer.DrawText( .Graphics, str2,  .Font,  .Bounds.Location,  .ForeColor);
                TextRenderer.DrawText( .Graphics, text,  .Font,  .Bounds,  .ForeColor, TextFormatFlags.Right);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jFeNaHV9Ob(object  , EventArgs  )
        {
            this.SBOL8YMRu5().NegativePattern = this.wNYLycAcpE.SelectedIndex;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Jj8NWEoxFW(object  , EventArgs  )
        {
            this.e1ZLoQQ1g2().NegativePattern = this.O1aLF3LMgc.SelectedIndex;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void k10NFRW7bU(object  , EventArgs  )
        {
            this.SBOL8YMRu5().DecimalDigits = (int) this.WTXLc6hmgP.Value;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ka9NRrmNs5(object  , EventArgs  )
        {
            this.wyMLgId7G9().DecimalSeparator = this.XF0LwclX50.Text;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KaFNh20YTX(object  , EventArgs  )
        {
            this.SBOL8YMRu5().UseLocale = this.Qm6TIXnV6I.Checked;
            if (this.Qm6TIXnV6I.Checked)
            {
                NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
                this.WTXLc6hmgP.Value = numberFormat.PercentDecimalDigits;
                this.p4WLrjQ2uO.Text = numberFormat.PercentDecimalSeparator;
                this.CadLujRoAr.Text = numberFormat.PercentGroupSeparator;
                this.V6GT8Cypnf.SelectedIndex = numberFormat.PercentPositivePattern;
                this.wNYLycAcpE.SelectedIndex = numberFormat.PercentNegativePattern;
                this.CKUTgExhG7.Text = numberFormat.PercentSymbol;
            }
            Control[] controlArray2 = new Control[] { this.cklT2lirDP, this.WTXLc6hmgP, this.tikTZoDeoY, this.p4WLrjQ2uO, this.f4wLznpBFs, this.CadLujRoAr, this.qWNT5FEDAh, this.V6GT8Cypnf, this.zNwLJs9eOP };
            controlArray2[9] = this.wNYLycAcpE;
            controlArray2[10] = this.MKuTVR7QfE;
            controlArray2[11] = this.CKUTgExhG7;
            foreach (Control control in controlArray2)
            {
                control.Enabled = !this.Qm6TIXnV6I.Checked;
            }
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kd6NUHCbSv(object  , EventArgs  )
        {
            this.e1ZLoQQ1g2().DecimalDigits = (int) this.ASgLar4PTa.Value;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,FormatEditor");
            this.Text = res.Get("");
            this.GKtLjlGW76.Text = Res.Get("Misc,Sample");
            this.wJLTneeF2a.Text = res.Get("Expression");
            this.LToLvu636m.Text = res.Get("General");
            this.CuvLNFk80W.Text = res.Get("Number");
            this.aLQLLwSffH.Text = res.Get("Currency");
            this.Q1PLT2LQRT.Text = res.Get("Date");
            this.pw0LsV499s.Text = res.Get("Time");
            this.kqSLtMvkmY.Text = res.Get("Percent");
            this.aKMLRqSPRq.Text = res.Get("Boolean");
            this.sflLCYWA96.Text = res.Get("Custom");
            this.JEWLGLNnn0.Text = res.Get("UseLocale");
            this.EHwLfOdOPe.Text = res.Get("UseLocale");
            this.Qm6TIXnV6I.Text = res.Get("UseLocale");
            this.LmjL90gwcj.Text = res.Get("DecimalDigits");
            this.h80LU092BP.Text = res.Get("DecimalSeparator");
            this.l5FLWUMBNc.Text = res.Get("GroupSeparator");
            this.BATL3gD5iW.Text = res.Get("NegativePattern");
            this.CERLxd2SlJ.Text = res.Get("DecimalDigits");
            this.wFPLHXHLaL.Text = res.Get("DecimalSeparator");
            this.cSMLPVEHwl.Text = res.Get("GroupSeparator");
            this.DijL0CB1Ir.Text = res.Get("PositivePattern");
            this.M0CLmZv7Am.Text = res.Get("NegativePattern");
            this.Nu4LBjk2nx.Text = res.Get("CurrencySymbol");
            this.cklT2lirDP.Text = res.Get("DecimalDigits");
            this.tikTZoDeoY.Text = res.Get("DecimalSeparator");
            this.f4wLznpBFs.Text = res.Get("GroupSeparator");
            this.qWNT5FEDAh.Text = res.Get("PositivePattern");
            this.zNwLJs9eOP.Text = res.Get("NegativePattern");
            this.MKuTVR7QfE.Text = res.Get("PercentSymbol");
            this.qASTAqlEY9.Text = res.Get("FalseText");
            this.iAQTYGodZk.Text = res.Get("TrueText");
            for (int i = 1; (i < 20) && Res.StringExists("Formats,Date" + i.ToString()); i++)
            {
                this.aVPLQjlsYu.Items.Add(Res.Get("Formats,Date" + i.ToString()));
            }
            for (int j = 1; (j < 20) && Res.StringExists("Formats,Time" + j.ToString()); j++)
            {
                this.OjeLdZBbtT.Items.Add(Res.Get("Formats,Time" + j.ToString()));
            }
            for (int k = 1; (k < 20) && Res.StringExists("Formats,BooleanF" + k.ToString()); k++)
            {
                this.e8dTpTKIUM.Items.Add(Res.Get("Formats,BooleanF" + k.ToString()));
                this.mTaToGgkG0.Items.Add(Res.Get("Formats,BooleanT" + k.ToString()));
            }
            for (int m = 1; (m < 20) && Res.StringExists("Formats,Custom" + m.ToString()); m++)
            {
                this.hduTlvKFZp.Items.Add(Res.Get("Formats,Custom" + m.ToString()));
            }
            string[] items = new string[] { ".", ",", "-" };
            this.KkALKUdIML.Items.AddRange(items);
            this.XF0LwclX50.Items.AddRange(items);
            this.p4WLrjQ2uO.Items.AddRange(items);
            string[] strArray2 = new string[] { ",", " ", Res.Get("Misc,None") };
            this.ML5Lqjdubq.Items.AddRange(strArray2);
            this.NgbLbL6rIo.Items.AddRange(strArray2);
            this.CadLujRoAr.Items.AddRange(strArray2);
            string[] strArray5 = new string[] { "$n", "n$", "$ n", "n $" };
            this.yxmLDE4CJN.Items.AddRange(strArray5);
            string[] strArray6 = new string[] { "($n)", "-$n", "$-n", "$n-", "(n$)", "-n$", "n-$", "n$-", "-n $" };
            strArray6[9] = "-$ n";
            strArray6[10] = "n $-";
            strArray6[11] = "$ n-";
            strArray6[12] = "$ -n";
            strArray6[13] = "n- $";
            strArray6[14] = "($ n)";
            strArray6[15] = "(n $)";
            this.O1aLF3LMgc.Items.AddRange(strArray6);
            string[] strArray7 = new string[] { "(n)", "-n", "- n", "n-", "n -" };
            this.X35LeVNFcW.Items.AddRange(strArray7);
            string[] strArray8 = new string[] { "n %", "n%", "%n", "% n" };
            this.V6GT8Cypnf.Items.AddRange(strArray8);
            string[] strArray9 = new string[] { "-n %", "-n%", "-%n", "%-n", "%n-", "n-%", "n%-", "-%n", "n %-" };
            strArray9[9] = "% n-";
            strArray9[10] = "% -n";
            strArray9[11] = "n- %";
            this.wNYLycAcpE.Items.AddRange(strArray9);
            this.UujL6oFA6i.Items.Add(CultureInfo.CurrentCulture.NumberFormat.CurrencySymbol);
            this.UujL6oFA6i.Items.Add("$");
            this.UujL6oFA6i.Items.Add("€");
            this.UujL6oFA6i.Items.Add("\x00a3");
            string[] strArray10 = new string[] { "%", "" };
            this.CKUTgExhG7.Items.AddRange(strArray10);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mEsNbMLAvx(object  , EventArgs  )
        {
            this.XDcLYhZOv8().Format = (string) this.aVPLQjlsYu.SelectedItem;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private TimeFormat pdYLlr6qHj() => 
            this.lFwL7S5iYt[this.vOGLSrITSO][4] as TimeFormat;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void plrNPqNQ2J(object  , EventArgs  )
        {
            this.giELnPpxIt().TrueText = this.mTaToGgkG0.Text;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TextObjectBase PmPNuoJVlu() => 
            this.FLHLi7I50C;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Q6fN3Z2V0B(object  , EventArgs  )
        {
            this.e1ZLoQQ1g2().PositivePattern = this.yxmLDE4CJN.SelectedIndex;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void QV7Nr0mmWZ(TextObjectBase  )
        {
            this.FLHLi7I50C =  ;
            string[] expressions = this.FLHLi7I50C.GetExpressions();
            if ((expressions == null) || (expressions.Length == 0))
            {
                expressions = new string[] { "" };
            }
            this.PEnTXgPFdC.Items.AddRange(expressions);
            if (expressions.Length < 2)
            {
                this.wJLTneeF2a.Visible = false;
                this.PEnTXgPFdC.Visible = false;
                this.IaiLOFicSZ.Top -= 0x20;
                base.btnOk.Top -= 0x20;
                base.btnCancel.Top -= 0x20;
                this.GKtLjlGW76.Top -= 0x20;
                base.Height -= 0x20;
            }
            this.lFwL7S5iYt = new List<FormatBase[]>();
            this.KrcL4vrj51 = new List<int>();
            int num = 0;
            while (num < expressions.Length)
            {
                FormatBase base2 = null;
                base2 = (num >= this.FLHLi7I50C.Formats.Count) ? new GeneralFormat() : this.FLHLi7I50C.Formats[num];
                FormatBase[] item = new FormatBase[] { new GeneralFormat(), new NumberFormat(), new CurrencyFormat(), new DateFormat(), new TimeFormat(), new PercentFormat(), new BooleanFormat(), new FastReport.Format.CustomFormat() };
                this.lFwL7S5iYt.Add(item);
                int num2 = 0;
                int index = 0;
                while (true)
                {
                    if (index < item.Length)
                    {
                        if (!(item[index].GetType() == base2.GetType()))
                        {
                            index++;
                            continue;
                        }
                        item[index] = base2.Clone();
                        num2 = index;
                    }
                    this.KrcL4vrj51.Add(num2);
                    num++;
                    break;
                }
            }
            this.PEnTXgPFdC.SelectedIndex = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RcmNeX83Z4(object  , EventArgs  )
        {
            this.e1ZLoQQ1g2().CurrencySymbol = this.UujL6oFA6i.Text;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RecNHBW4Jf(object  , EventArgs  )
        {
            if (this.hduTlvKFZp.SelectedIndex != -1)
            {
                string selectedItem = (string) this.hduTlvKFZp.SelectedItem;
                this.IPsTkmq1aj.Text = selectedItem.Substring(selectedItem.IndexOf(';') + 1);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private PercentFormat SBOL8YMRu5() => 
            this.lFwL7S5iYt[this.vOGLSrITSO][5] as PercentFormat;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void T3gNsUZ0m9(object  , EventArgs  )
        {
            this.wyMLgId7G9().UseLocale = this.JEWLGLNnn0.Checked;
            if (this.JEWLGLNnn0.Checked)
            {
                NumberFormatInfo numberFormat = CultureInfo.CurrentCulture.NumberFormat;
                this.XgWLhA2rXx.Value = numberFormat.NumberDecimalDigits;
                this.XF0LwclX50.Text = numberFormat.NumberDecimalSeparator;
                this.NgbLbL6rIo.Text = numberFormat.NumberGroupSeparator;
                this.X35LeVNFcW.SelectedIndex = numberFormat.NumberNegativePattern;
            }
            Control[] controlArray2 = new Control[] { this.LmjL90gwcj, this.XgWLhA2rXx, this.h80LU092BP, this.XF0LwclX50, this.l5FLWUMBNc, this.NgbLbL6rIo, this.BATL3gD5iW, this.X35LeVNFcW };
            foreach (Control control in controlArray2)
            {
                control.Enabled = !this.JEWLGLNnn0.Checked;
            }
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void T7SNfLkhM3(object  , EventArgs  )
        {
            this.EanLZ7hw4D(this.PEnTXgPFdC.SelectedIndex);
            this.IaiLOFicSZ.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void To1Nt6jlFt(object  , EventArgs  )
        {
            this.wyMLgId7G9().DecimalDigits = (int) this.XgWLhA2rXx.Value;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tvkNLlyt9g()
        {
            this.pS8LEsTJWe.Text = this.Format.AACjmAi3jcE();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VBZNwd4Hit(object  , EventArgs  )
        {
            this.pdYLlr6qHj().Format = (string) this.OjeLdZBbtT.SelectedItem;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vJSNCxJh2x(object  , EventArgs  )
        {
            this.wyMLgId7G9().GroupSeparator = (this.NgbLbL6rIo.Text != Res.Get("Misc,None")) ? this.NgbLbL6rIo.Text : "";
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int WdTNz3ORwm() => 
            this.vOGLSrITSO;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wtVNxX6HA4(object  , EventArgs  )
        {
            this.CustomFormat.Format = this.IPsTkmq1aj.Text;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WY8NjLtU8e(object  , EventArgs  )
        {
            this.wyMLgId7G9().NegativePattern = this.X35LeVNFcW.SelectedIndex;
            this.tvkNLlyt9g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private NumberFormat wyMLgId7G9() => 
            this.lFwL7S5iYt[this.vOGLSrITSO][1] as NumberFormat;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private DateFormat XDcLYhZOv8() => 
            this.lFwL7S5iYt[this.vOGLSrITSO][3] as DateFormat;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XEQN6guDZX(object  , DrawItemEventArgs  )
        {
             .DrawBackground();
            if ( .Index >= 0)
            {
                string text = ((string) this.hduTlvKFZp.Items[ .Index]).Split(new char[] { ';' })[0];
                TextRenderer.DrawText( .Graphics, text,  .Font,  .Bounds.Location,  .ForeColor);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xoUN0f2UbW(object  , EventArgs  )
        {
            this.giELnPpxIt().FalseText = this.e8dTpTKIUM.Text;
            this.tvkNLlyt9g();
        }

        public FormatCollection Formats
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                FormatCollection formats = new FormatCollection();
                for (int i = 0; i < this.lFwL7S5iYt.Count; i++)
                {
                    FormatBase base2 = this.lFwL7S5iYt[i][this.KrcL4vrj51[i]];
                    formats.Add(base2);
                }
                return formats;
            }
        }

        private FormatBase Format
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                int index = this.KrcL4vrj51[this.vOGLSrITSO];
                return this.lFwL7S5iYt[this.vOGLSrITSO][index];
            }
        }

        private FastReport.Format.CustomFormat CustomFormat =>
            this.lFwL7S5iYt[this.vOGLSrITSO][7] as FastReport.Format.CustomFormat;
    }
}

