namespace U2Us3faFSM1Q21s8Ouf
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Utils;
    using g58r4w0TAW25WMgtTkk;
    using lWK9KuxX6UKv7c60LPh;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class z7A8E2aao4X1kZcjLSv : BaseDialogForm
    {
        private IContainer HX32znUj9ux;
        private PageControlPage a1R2zX3hZtu;
        private PageControlPage yJI2zMgq4ii;
        private GroupBox liB2ziFcsHk;
        private ColorComboBox psk2zSUexQt;
        private Label hR62z7smtBC;
        private ColorComboBox B7B2z4TVZqS;
        private Label fty2z13LpTf;
        private GroupBox c7i2zOoIYVp;
        private mR6XbJxrKImbvfsknCI ASs2zvc0ETK;
        private GroupBox uBO2zNJVE0j;
        private TrackBar Qlb2zLKHOv7;
        private Label EuY2zTVclPG;
        private Label xla2zsynaFs;
        private TrackBar sOB2ztnPDjD;
        private GroupBox IlF2zRYNIE1;
        private ColorComboBox BNL2zCApm22;
        private Label N312zj41s0r;
        private PageControlPage pBB2zEmKOvr;
        private GroupBox dC02zUyawJ4;
        private RadioButton dBM2z9NB63l;
        private RadioButton pk02zGhJp9B;
        private GroupBox Rhs2z3kX6fv;
        private ColorComboBox y0m2zW9nUYR;
        private Label NLq2zeP26hH;
        private ColorComboBox GHD2zbdyFeE;
        private Label VOe2zw8foVT;
        private PageControlPage kId2zhhpAJw;
        private GroupBox K642zF0yB6w;
        private GroupBox UH82zD8R4e3;
        private ColorComboBox wtD2zq31tJZ;
        private Label SZi2zKmKt4O;
        private ColorComboBox B3E2za1m0EU;
        private Label wjp2zmS3gwi;
        private UgyW5saJok1nuIhgscw o5T2z0iHS9v;
        private PageControl DDE2zPvqvEF;
        private PageControlPage HRN2zH2ThSf;
        private GroupBox xrn2zxqnYqQ;
        private ColorComboBox QHu2zfOyWrd;
        private Label UkH2zQJQu1P;
        private CheckBox FUy2zdyIACy;
        private V7mrUW0yAttxv1ICl0o W6Y2z679hv0;
        private TrackBar zb62zBeY7BE;
        private Label csQ2zysJsPp;
        private FillBase QWj2zuIx7o3;
        private FillBase[] Xen2zr2XRpE;
        private bool P4s2zcGkf6o;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public z7A8E2aao4X1kZcjLSv()
        {
            this.Fds2JeJCLaR();
            this.Q3y2JbOZQh6();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aHw2JhEcwa0(object  , EventArgs  )
        {
            if (!this.P4s2zcGkf6o)
            {
                this.P4s2zcGkf6o = true;
                int activePageIndex = this.DDE2zPvqvEF.ActivePageIndex;
                this.Fill = this.Xen2zr2XRpE[activePageIndex];
                this.o5T2z0iHS9v.Refresh();
                this.P4s2zcGkf6o = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void B1K2JuVF9GK(object  , EventArgs  )
        {
            this.Fer2zAU9woM().Hatch = this.FUy2zdyIACy.Checked;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BTx2JDHxPSu()
        {
            this.o5T2z0iHS9v.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CUk2zZjJHKB(LinearGradientFill  )
        {
            this.Xen2zr2XRpE[1] =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void D4U2zlsx4NL(GlassFill  )
        {
            this.Xen2zr2XRpE[4] =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DDU2Jy8jWlO(object  , EventArgs  )
        {
            this.Fer2zAU9woM().Blend = ((float) this.zb62zBeY7BE.Value) / 100f;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DEO2JfcHCaG(object  , EventArgs  )
        {
            this.rEa2zIXhERX().Style = this.pk02zGhJp9B.Checked ? PathGradientStyle.Elliptic : PathGradientStyle.Rectangular;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.HX32znUj9ux != null))
            {
                this.HX32znUj9ux.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Fds2JeJCLaR()
        {
            this.a1R2zX3hZtu = new PageControlPage();
            this.IlF2zRYNIE1 = new GroupBox();
            this.BNL2zCApm22 = new ColorComboBox();
            this.N312zj41s0r = new Label();
            this.yJI2zMgq4ii = new PageControlPage();
            this.uBO2zNJVE0j = new GroupBox();
            this.Qlb2zLKHOv7 = new TrackBar();
            this.EuY2zTVclPG = new Label();
            this.xla2zsynaFs = new Label();
            this.sOB2ztnPDjD = new TrackBar();
            this.c7i2zOoIYVp = new GroupBox();
            this.ASs2zvc0ETK = new mR6XbJxrKImbvfsknCI();
            this.liB2ziFcsHk = new GroupBox();
            this.psk2zSUexQt = new ColorComboBox();
            this.hR62z7smtBC = new Label();
            this.B7B2z4TVZqS = new ColorComboBox();
            this.fty2z13LpTf = new Label();
            this.pBB2zEmKOvr = new PageControlPage();
            this.dC02zUyawJ4 = new GroupBox();
            this.dBM2z9NB63l = new RadioButton();
            this.pk02zGhJp9B = new RadioButton();
            this.Rhs2z3kX6fv = new GroupBox();
            this.y0m2zW9nUYR = new ColorComboBox();
            this.NLq2zeP26hH = new Label();
            this.GHD2zbdyFeE = new ColorComboBox();
            this.VOe2zw8foVT = new Label();
            this.kId2zhhpAJw = new PageControlPage();
            this.K642zF0yB6w = new GroupBox();
            this.W6Y2z679hv0 = new V7mrUW0yAttxv1ICl0o();
            this.UH82zD8R4e3 = new GroupBox();
            this.wtD2zq31tJZ = new ColorComboBox();
            this.SZi2zKmKt4O = new Label();
            this.B3E2za1m0EU = new ColorComboBox();
            this.wjp2zmS3gwi = new Label();
            this.o5T2z0iHS9v = new UgyW5saJok1nuIhgscw();
            this.DDE2zPvqvEF = new PageControl();
            this.HRN2zH2ThSf = new PageControlPage();
            this.xrn2zxqnYqQ = new GroupBox();
            this.zb62zBeY7BE = new TrackBar();
            this.QHu2zfOyWrd = new ColorComboBox();
            this.csQ2zysJsPp = new Label();
            this.UkH2zQJQu1P = new Label();
            this.FUy2zdyIACy = new CheckBox();
            this.a1R2zX3hZtu.SuspendLayout();
            this.IlF2zRYNIE1.SuspendLayout();
            this.yJI2zMgq4ii.SuspendLayout();
            this.uBO2zNJVE0j.SuspendLayout();
            this.Qlb2zLKHOv7.BeginInit();
            this.sOB2ztnPDjD.BeginInit();
            this.c7i2zOoIYVp.SuspendLayout();
            this.liB2ziFcsHk.SuspendLayout();
            this.pBB2zEmKOvr.SuspendLayout();
            this.dC02zUyawJ4.SuspendLayout();
            this.Rhs2z3kX6fv.SuspendLayout();
            this.kId2zhhpAJw.SuspendLayout();
            this.K642zF0yB6w.SuspendLayout();
            this.UH82zD8R4e3.SuspendLayout();
            this.DDE2zPvqvEF.SuspendLayout();
            this.HRN2zH2ThSf.SuspendLayout();
            this.xrn2zxqnYqQ.SuspendLayout();
            this.zb62zBeY7BE.BeginInit();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x160, 0x120);
            base.btnCancel.Location = new Point(0x1b0, 0x120);
            this.a1R2zX3hZtu.BackColor = SystemColors.Window;
            this.a1R2zX3hZtu.Controls.Add(this.IlF2zRYNIE1);
            this.a1R2zX3hZtu.Dock = DockStyle.Fill;
            this.a1R2zX3hZtu.Location = new Point(0x8b, 1);
            this.a1R2zX3hZtu.Name = "pnSolid";
            this.a1R2zX3hZtu.Size = new Size(0x164, 0x106);
            this.a1R2zX3hZtu.TabIndex = 2;
            this.a1R2zX3hZtu.Text = "Solid";
            this.IlF2zRYNIE1.Controls.Add(this.BNL2zCApm22);
            this.IlF2zRYNIE1.Controls.Add(this.N312zj41s0r);
            this.IlF2zRYNIE1.Location = new Point(0x10, 12);
            this.IlF2zRYNIE1.Name = "gbSolidColors";
            this.IlF2zRYNIE1.Size = new Size(0x144, 0xa4);
            this.IlF2zRYNIE1.TabIndex = 3;
            this.IlF2zRYNIE1.TabStop = false;
            this.IlF2zRYNIE1.Text = "Colors";
            this.BNL2zCApm22.Color = Color.Transparent;
            this.BNL2zCApm22.Location = new Point(0x6c, 20);
            this.BNL2zCApm22.Name = "cbxSolidColor";
            this.BNL2zCApm22.Size = new Size(70, 0x15);
            this.BNL2zCApm22.TabIndex = 3;
            this.BNL2zCApm22.ColorSelected += new EventHandler(this.UDu2JqYu7yB);
            this.N312zj41s0r.AutoSize = true;
            this.N312zj41s0r.Location = new Point(8, 0x18);
            this.N312zj41s0r.Name = "lblSolidColor";
            this.N312zj41s0r.Size = new Size(0x20, 13);
            this.N312zj41s0r.TabIndex = 2;
            this.N312zj41s0r.Text = "Color";
            this.yJI2zMgq4ii.BackColor = SystemColors.Window;
            this.yJI2zMgq4ii.Controls.Add(this.uBO2zNJVE0j);
            this.yJI2zMgq4ii.Controls.Add(this.c7i2zOoIYVp);
            this.yJI2zMgq4ii.Controls.Add(this.liB2ziFcsHk);
            this.yJI2zMgq4ii.Dock = DockStyle.Fill;
            this.yJI2zMgq4ii.Location = new Point(0x8b, 1);
            this.yJI2zMgq4ii.Name = "pnLinear";
            this.yJI2zMgq4ii.Size = new Size(0x164, 0x106);
            this.yJI2zMgq4ii.TabIndex = 2;
            this.yJI2zMgq4ii.Text = "Linear gradient";
            this.uBO2zNJVE0j.Controls.Add(this.Qlb2zLKHOv7);
            this.uBO2zNJVE0j.Controls.Add(this.EuY2zTVclPG);
            this.uBO2zNJVE0j.Controls.Add(this.xla2zsynaFs);
            this.uBO2zNJVE0j.Controls.Add(this.sOB2ztnPDjD);
            this.uBO2zNJVE0j.Location = new Point(0x10, 0x60);
            this.uBO2zNJVE0j.Name = "gbLinearOptions";
            this.uBO2zNJVE0j.Size = new Size(0xc0, 80);
            this.uBO2zNJVE0j.TabIndex = 5;
            this.uBO2zNJVE0j.TabStop = false;
            this.uBO2zNJVE0j.Text = "Options";
            this.Qlb2zLKHOv7.AutoSize = false;
            this.Qlb2zLKHOv7.Location = new Point(0x68, 0x30);
            this.Qlb2zLKHOv7.Maximum = 100;
            this.Qlb2zLKHOv7.Name = "trbLinearContrast";
            this.Qlb2zLKHOv7.Size = new Size(0x51, 20);
            this.Qlb2zLKHOv7.TabIndex = 0;
            this.Qlb2zLKHOv7.TickFrequency = 0x19;
            this.Qlb2zLKHOv7.ValueChanged += new EventHandler(this.KTN2J0igTnP);
            this.EuY2zTVclPG.AutoSize = true;
            this.EuY2zTVclPG.Location = new Point(8, 0x30);
            this.EuY2zTVclPG.Name = "lblLinearContrast";
            this.EuY2zTVclPG.Size = new Size(0x31, 13);
            this.EuY2zTVclPG.TabIndex = 2;
            this.EuY2zTVclPG.Text = "Contrast";
            this.xla2zsynaFs.AutoSize = true;
            this.xla2zsynaFs.Location = new Point(8, 0x18);
            this.xla2zsynaFs.Name = "lblLinearFocus";
            this.xla2zsynaFs.Size = new Size(0x23, 13);
            this.xla2zsynaFs.TabIndex = 2;
            this.xla2zsynaFs.Text = "Focus";
            this.sOB2ztnPDjD.AutoSize = false;
            this.sOB2ztnPDjD.Location = new Point(0x68, 0x18);
            this.sOB2ztnPDjD.Maximum = 100;
            this.sOB2ztnPDjD.Name = "trbLinearFocus";
            this.sOB2ztnPDjD.Size = new Size(0x51, 20);
            this.sOB2ztnPDjD.TabIndex = 0;
            this.sOB2ztnPDjD.TickFrequency = 0x19;
            this.sOB2ztnPDjD.ValueChanged += new EventHandler(this.VF82Jmw11lI);
            this.c7i2zOoIYVp.Controls.Add(this.ASs2zvc0ETK);
            this.c7i2zOoIYVp.Location = new Point(0xd8, 12);
            this.c7i2zOoIYVp.Name = "gbLinearAngle";
            this.c7i2zOoIYVp.Size = new Size(0x7c, 0xa4);
            this.c7i2zOoIYVp.TabIndex = 4;
            this.c7i2zOoIYVp.TabStop = false;
            this.c7i2zOoIYVp.Text = "Angle";
            this.ASs2zvc0ETK.Angle = 0;
            this.ASs2zvc0ETK.BackColor = SystemColors.Window;
            this.ASs2zvc0ETK.YOoOLr4yvL(false);
            this.ASs2zvc0ETK.Location = new Point(12, 20);
            this.ASs2zvc0ETK.Name = "acLinearAngle";
            this.ASs2zvc0ETK.pKKOOlt47O(true);
            this.ASs2zvc0ETK.Size = new Size(100, 130);
            this.ASs2zvc0ETK.TabIndex = 0;
            this.ASs2zvc0ETK.Text = "angleControl1";
            this.ASs2zvc0ETK.lqpOsLoT6b(new EventHandler(this.nqV2JPRbQ6E));
            this.liB2ziFcsHk.Controls.Add(this.psk2zSUexQt);
            this.liB2ziFcsHk.Controls.Add(this.hR62z7smtBC);
            this.liB2ziFcsHk.Controls.Add(this.B7B2z4TVZqS);
            this.liB2ziFcsHk.Controls.Add(this.fty2z13LpTf);
            this.liB2ziFcsHk.Location = new Point(0x10, 12);
            this.liB2ziFcsHk.Name = "gbLinearColors";
            this.liB2ziFcsHk.Size = new Size(0xc0, 80);
            this.liB2ziFcsHk.TabIndex = 3;
            this.liB2ziFcsHk.TabStop = false;
            this.liB2ziFcsHk.Text = "Colors";
            this.psk2zSUexQt.Color = Color.Transparent;
            this.psk2zSUexQt.Location = new Point(0x6c, 0x2c);
            this.psk2zSUexQt.Name = "cbxLinearEndColor";
            this.psk2zSUexQt.Size = new Size(70, 0x15);
            this.psk2zSUexQt.TabIndex = 3;
            this.psk2zSUexQt.ColorSelected += new EventHandler(this.I0C2JaHhWPu);
            this.hR62z7smtBC.AutoSize = true;
            this.hR62z7smtBC.Location = new Point(8, 0x30);
            this.hR62z7smtBC.Name = "lblLinearEndColor";
            this.hR62z7smtBC.Size = new Size(0x19, 13);
            this.hR62z7smtBC.TabIndex = 2;
            this.hR62z7smtBC.Text = "End";
            this.B7B2z4TVZqS.Color = Color.Transparent;
            this.B7B2z4TVZqS.Location = new Point(0x6c, 20);
            this.B7B2z4TVZqS.Name = "cbxLinearStartColor";
            this.B7B2z4TVZqS.Size = new Size(70, 0x15);
            this.B7B2z4TVZqS.TabIndex = 3;
            this.B7B2z4TVZqS.ColorSelected += new EventHandler(this.Qj92JKp7fxg);
            this.fty2z13LpTf.AutoSize = true;
            this.fty2z13LpTf.Location = new Point(8, 0x18);
            this.fty2z13LpTf.Name = "lblLinearStartColor";
            this.fty2z13LpTf.Size = new Size(0x1f, 13);
            this.fty2z13LpTf.TabIndex = 2;
            this.fty2z13LpTf.Text = "Start";
            this.pBB2zEmKOvr.BackColor = SystemColors.Window;
            this.pBB2zEmKOvr.Controls.Add(this.dC02zUyawJ4);
            this.pBB2zEmKOvr.Controls.Add(this.Rhs2z3kX6fv);
            this.pBB2zEmKOvr.Dock = DockStyle.Fill;
            this.pBB2zEmKOvr.Location = new Point(0x8b, 1);
            this.pBB2zEmKOvr.Name = "pnPath";
            this.pBB2zEmKOvr.Size = new Size(0x164, 0x106);
            this.pBB2zEmKOvr.TabIndex = 2;
            this.pBB2zEmKOvr.Text = "Path gradient";
            this.dC02zUyawJ4.Controls.Add(this.dBM2z9NB63l);
            this.dC02zUyawJ4.Controls.Add(this.pk02zGhJp9B);
            this.dC02zUyawJ4.Location = new Point(0x10, 0x60);
            this.dC02zUyawJ4.Name = "gbPathShape";
            this.dC02zUyawJ4.Size = new Size(0x144, 80);
            this.dC02zUyawJ4.TabIndex = 5;
            this.dC02zUyawJ4.TabStop = false;
            this.dC02zUyawJ4.Text = "Shape";
            this.dBM2z9NB63l.AutoSize = true;
            this.dBM2z9NB63l.Location = new Point(12, 0x2c);
            this.dBM2z9NB63l.Name = "rbPathRectangle";
            this.dBM2z9NB63l.Size = new Size(0x49, 0x11);
            this.dBM2z9NB63l.TabIndex = 0;
            this.dBM2z9NB63l.TabStop = true;
            this.dBM2z9NB63l.Text = "Rectangle";
            this.dBM2z9NB63l.UseVisualStyleBackColor = true;
            this.dBM2z9NB63l.CheckedChanged += new EventHandler(this.DEO2JfcHCaG);
            this.pk02zGhJp9B.AutoSize = true;
            this.pk02zGhJp9B.Location = new Point(12, 20);
            this.pk02zGhJp9B.Name = "rbPathEllipse";
            this.pk02zGhJp9B.Size = new Size(0x36, 0x11);
            this.pk02zGhJp9B.TabIndex = 0;
            this.pk02zGhJp9B.TabStop = true;
            this.pk02zGhJp9B.Text = "Ellipse";
            this.pk02zGhJp9B.UseVisualStyleBackColor = true;
            this.pk02zGhJp9B.CheckedChanged += new EventHandler(this.DEO2JfcHCaG);
            this.Rhs2z3kX6fv.Controls.Add(this.y0m2zW9nUYR);
            this.Rhs2z3kX6fv.Controls.Add(this.NLq2zeP26hH);
            this.Rhs2z3kX6fv.Controls.Add(this.GHD2zbdyFeE);
            this.Rhs2z3kX6fv.Controls.Add(this.VOe2zw8foVT);
            this.Rhs2z3kX6fv.Location = new Point(0x10, 12);
            this.Rhs2z3kX6fv.Name = "gbPathColors";
            this.Rhs2z3kX6fv.Size = new Size(0x144, 80);
            this.Rhs2z3kX6fv.TabIndex = 3;
            this.Rhs2z3kX6fv.TabStop = false;
            this.Rhs2z3kX6fv.Text = "Colors";
            this.y0m2zW9nUYR.Color = Color.Transparent;
            this.y0m2zW9nUYR.Location = new Point(0x6c, 0x2c);
            this.y0m2zW9nUYR.Name = "cbxPathEdgeColor";
            this.y0m2zW9nUYR.Size = new Size(70, 0x15);
            this.y0m2zW9nUYR.TabIndex = 3;
            this.y0m2zW9nUYR.ColorSelected += new EventHandler(this.lV22JxbqAeN);
            this.NLq2zeP26hH.AutoSize = true;
            this.NLq2zeP26hH.Location = new Point(8, 0x30);
            this.NLq2zeP26hH.Name = "lblPathEdgeColor";
            this.NLq2zeP26hH.Size = new Size(0x1f, 13);
            this.NLq2zeP26hH.TabIndex = 2;
            this.NLq2zeP26hH.Text = "Edge";
            this.GHD2zbdyFeE.Color = Color.Transparent;
            this.GHD2zbdyFeE.Location = new Point(0x6c, 20);
            this.GHD2zbdyFeE.Name = "cbxPathCenterColor";
            this.GHD2zbdyFeE.Size = new Size(70, 0x15);
            this.GHD2zbdyFeE.TabIndex = 3;
            this.GHD2zbdyFeE.ColorSelected += new EventHandler(this.uOl2JHgxH4f);
            this.VOe2zw8foVT.AutoSize = true;
            this.VOe2zw8foVT.Location = new Point(8, 0x18);
            this.VOe2zw8foVT.Name = "lblPathCenterColor";
            this.VOe2zw8foVT.Size = new Size(40, 13);
            this.VOe2zw8foVT.TabIndex = 2;
            this.VOe2zw8foVT.Text = "Center";
            this.kId2zhhpAJw.BackColor = SystemColors.Window;
            this.kId2zhhpAJw.Controls.Add(this.K642zF0yB6w);
            this.kId2zhhpAJw.Controls.Add(this.UH82zD8R4e3);
            this.kId2zhhpAJw.Dock = DockStyle.Fill;
            this.kId2zhhpAJw.Location = new Point(0x8b, 1);
            this.kId2zhhpAJw.Name = "pnHatch";
            this.kId2zhhpAJw.Size = new Size(0x164, 0x106);
            this.kId2zhhpAJw.TabIndex = 2;
            this.kId2zhhpAJw.Text = "Hatch";
            this.K642zF0yB6w.Controls.Add(this.W6Y2z679hv0);
            this.K642zF0yB6w.Location = new Point(0x10, 0x60);
            this.K642zF0yB6w.Name = "gbHatchStyle";
            this.K642zF0yB6w.Size = new Size(0x144, 80);
            this.K642zF0yB6w.TabIndex = 5;
            this.K642zF0yB6w.TabStop = false;
            this.K642zF0yB6w.Text = "Style";
            this.W6Y2z679hv0.DrawMode = DrawMode.OwnerDrawFixed;
            this.W6Y2z679hv0.DropDownStyle = ComboBoxStyle.DropDownList;
            this.W6Y2z679hv0.FormattingEnabled = true;
            this.W6Y2z679hv0.IntegralHeight = false;
            this.W6Y2z679hv0.ItemHeight = 0x18;
            this.W6Y2z679hv0.Location = new Point(12, 20);
            this.W6Y2z679hv0.Name = "cbxHatch";
            this.W6Y2z679hv0.Size = new Size(300, 30);
            this.W6Y2z679hv0.TabIndex = 0;
            this.W6Y2z679hv0.rKU2QOi9dpB(new EventHandler(this.Ug32J6C1aIE));
            this.UH82zD8R4e3.Controls.Add(this.wtD2zq31tJZ);
            this.UH82zD8R4e3.Controls.Add(this.SZi2zKmKt4O);
            this.UH82zD8R4e3.Controls.Add(this.B3E2za1m0EU);
            this.UH82zD8R4e3.Controls.Add(this.wjp2zmS3gwi);
            this.UH82zD8R4e3.Location = new Point(0x10, 12);
            this.UH82zD8R4e3.Name = "gbHatchColors";
            this.UH82zD8R4e3.Size = new Size(0x144, 80);
            this.UH82zD8R4e3.TabIndex = 3;
            this.UH82zD8R4e3.TabStop = false;
            this.UH82zD8R4e3.Text = "Colors";
            this.wtD2zq31tJZ.Color = Color.Transparent;
            this.wtD2zq31tJZ.Location = new Point(0x6c, 0x2c);
            this.wtD2zq31tJZ.Name = "cbxHatchBackColor";
            this.wtD2zq31tJZ.Size = new Size(70, 0x15);
            this.wtD2zq31tJZ.TabIndex = 3;
            this.wtD2zq31tJZ.ColorSelected += new EventHandler(this.Sqs2JdBaYQv);
            this.SZi2zKmKt4O.AutoSize = true;
            this.SZi2zKmKt4O.Location = new Point(8, 0x30);
            this.SZi2zKmKt4O.Name = "lblHatchBackColor";
            this.SZi2zKmKt4O.Size = new Size(0x1d, 13);
            this.SZi2zKmKt4O.TabIndex = 2;
            this.SZi2zKmKt4O.Text = "Back";
            this.B3E2za1m0EU.Color = Color.Transparent;
            this.B3E2za1m0EU.Location = new Point(0x6c, 20);
            this.B3E2za1m0EU.Name = "cbxHatchForeColor";
            this.B3E2za1m0EU.Size = new Size(70, 0x15);
            this.B3E2za1m0EU.TabIndex = 3;
            this.B3E2za1m0EU.ColorSelected += new EventHandler(this.irZ2JQxwdR1);
            this.wjp2zmS3gwi.AutoSize = true;
            this.wjp2zmS3gwi.Location = new Point(8, 0x18);
            this.wjp2zmS3gwi.Name = "lblHatchForeColor";
            this.wjp2zmS3gwi.Size = new Size(0x1d, 13);
            this.wjp2zmS3gwi.TabIndex = 2;
            this.wjp2zmS3gwi.Text = "Fore";
            this.o5T2z0iHS9v.Location = new Point(0xa8, 0xcb);
            this.o5T2z0iHS9v.Name = "pnSample";
            this.o5T2z0iHS9v.Size = new Size(0x143, 0x38);
            this.o5T2z0iHS9v.TabIndex = 3;
            this.o5T2z0iHS9v.Paint += new PaintEventHandler(this.RyW2JFU2725);
            this.DDE2zPvqvEF.Controls.Add(this.a1R2zX3hZtu);
            this.DDE2zPvqvEF.Controls.Add(this.yJI2zMgq4ii);
            this.DDE2zPvqvEF.Controls.Add(this.pBB2zEmKOvr);
            this.DDE2zPvqvEF.Controls.Add(this.kId2zhhpAJw);
            this.DDE2zPvqvEF.Controls.Add(this.HRN2zH2ThSf);
            this.DDE2zPvqvEF.Location = new Point(12, 12);
            this.DDE2zPvqvEF.Name = "pcPanels";
            this.DDE2zPvqvEF.SelectorWidth = 0x8b;
            this.DDE2zPvqvEF.Size = new Size(0x1f0, 0x108);
            this.DDE2zPvqvEF.TabIndex = 4;
            this.DDE2zPvqvEF.Text = "pageControl1";
            this.DDE2zPvqvEF.PageSelected += new EventHandler(this.aHw2JhEcwa0);
            this.HRN2zH2ThSf.BackColor = SystemColors.Window;
            this.HRN2zH2ThSf.Controls.Add(this.xrn2zxqnYqQ);
            this.HRN2zH2ThSf.Controls.Add(this.FUy2zdyIACy);
            this.HRN2zH2ThSf.Dock = DockStyle.Fill;
            this.HRN2zH2ThSf.Location = new Point(0x8b, 1);
            this.HRN2zH2ThSf.Name = "pnGlass";
            this.HRN2zH2ThSf.Size = new Size(0x164, 0x106);
            this.HRN2zH2ThSf.TabIndex = 3;
            this.HRN2zH2ThSf.Text = "Glass";
            this.xrn2zxqnYqQ.Controls.Add(this.zb62zBeY7BE);
            this.xrn2zxqnYqQ.Controls.Add(this.QHu2zfOyWrd);
            this.xrn2zxqnYqQ.Controls.Add(this.csQ2zysJsPp);
            this.xrn2zxqnYqQ.Controls.Add(this.UkH2zQJQu1P);
            this.xrn2zxqnYqQ.Location = new Point(0x10, 12);
            this.xrn2zxqnYqQ.Name = "gbGlassOptions";
            this.xrn2zxqnYqQ.Size = new Size(0x144, 80);
            this.xrn2zxqnYqQ.TabIndex = 4;
            this.xrn2zxqnYqQ.TabStop = false;
            this.xrn2zxqnYqQ.Text = "Options";
            this.zb62zBeY7BE.AutoSize = false;
            this.zb62zBeY7BE.Location = new Point(0x68, 0x30);
            this.zb62zBeY7BE.Maximum = 100;
            this.zb62zBeY7BE.Name = "trbGlassBlend";
            this.zb62zBeY7BE.Size = new Size(0x51, 20);
            this.zb62zBeY7BE.TabIndex = 6;
            this.zb62zBeY7BE.TickFrequency = 0x19;
            this.zb62zBeY7BE.ValueChanged += new EventHandler(this.DDU2Jy8jWlO);
            this.QHu2zfOyWrd.Color = Color.Transparent;
            this.QHu2zfOyWrd.Location = new Point(0x6c, 20);
            this.QHu2zfOyWrd.Name = "cbxGlassColor";
            this.QHu2zfOyWrd.Size = new Size(70, 0x15);
            this.QHu2zfOyWrd.TabIndex = 3;
            this.QHu2zfOyWrd.ColorSelected += new EventHandler(this.Yty2JBeZC8T);
            this.csQ2zysJsPp.AutoSize = true;
            this.csQ2zysJsPp.Location = new Point(8, 0x30);
            this.csQ2zysJsPp.Name = "lblGlassBlend";
            this.csQ2zysJsPp.Size = new Size(0x21, 13);
            this.csQ2zysJsPp.TabIndex = 2;
            this.csQ2zysJsPp.Text = "Blend";
            this.UkH2zQJQu1P.AutoSize = true;
            this.UkH2zQJQu1P.Location = new Point(8, 0x18);
            this.UkH2zQJQu1P.Name = "lblGlassColor";
            this.UkH2zQJQu1P.Size = new Size(0x20, 13);
            this.UkH2zQJQu1P.TabIndex = 2;
            this.UkH2zQJQu1P.Text = "Color";
            this.FUy2zdyIACy.AutoSize = true;
            this.FUy2zdyIACy.Location = new Point(0x10, 0x68);
            this.FUy2zdyIACy.Name = "cbGlassHatch";
            this.FUy2zdyIACy.Size = new Size(0x52, 0x11);
            this.FUy2zdyIACy.TabIndex = 5;
            this.FUy2zdyIACy.Text = "Show hatch";
            this.FUy2zdyIACy.UseVisualStyleBackColor = true;
            this.FUy2zdyIACy.CheckedChanged += new EventHandler(this.B1K2JuVF9GK);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(0x207, 0x142);
            base.Controls.Add(this.o5T2z0iHS9v);
            base.Controls.Add(this.DDE2zPvqvEF);
            base.Name = "FillEditorForm";
            this.Text = "Fill Editor";
            base.Controls.SetChildIndex(this.DDE2zPvqvEF, 0);
            base.Controls.SetChildIndex(this.o5T2z0iHS9v, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            this.a1R2zX3hZtu.ResumeLayout(false);
            this.IlF2zRYNIE1.ResumeLayout(false);
            this.IlF2zRYNIE1.PerformLayout();
            this.yJI2zMgq4ii.ResumeLayout(false);
            this.uBO2zNJVE0j.ResumeLayout(false);
            this.uBO2zNJVE0j.PerformLayout();
            this.Qlb2zLKHOv7.EndInit();
            this.sOB2ztnPDjD.EndInit();
            this.c7i2zOoIYVp.ResumeLayout(false);
            this.liB2ziFcsHk.ResumeLayout(false);
            this.liB2ziFcsHk.PerformLayout();
            this.pBB2zEmKOvr.ResumeLayout(false);
            this.dC02zUyawJ4.ResumeLayout(false);
            this.dC02zUyawJ4.PerformLayout();
            this.Rhs2z3kX6fv.ResumeLayout(false);
            this.Rhs2z3kX6fv.PerformLayout();
            this.kId2zhhpAJw.ResumeLayout(false);
            this.K642zF0yB6w.ResumeLayout(false);
            this.UH82zD8R4e3.ResumeLayout(false);
            this.UH82zD8R4e3.PerformLayout();
            this.DDE2zPvqvEF.ResumeLayout(false);
            this.HRN2zH2ThSf.ResumeLayout(false);
            this.HRN2zH2ThSf.PerformLayout();
            this.xrn2zxqnYqQ.ResumeLayout(false);
            this.xrn2zxqnYqQ.PerformLayout();
            this.zb62zBeY7BE.EndInit();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private GlassFill Fer2zAU9woM() => 
            this.Xen2zr2XRpE[4] as GlassFill;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hYc2zgBrsWh(PathGradientFill  )
        {
            this.Xen2zr2XRpE[2] =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void I0C2JaHhWPu(object  , EventArgs  )
        {
            this.In52JzhEPgX().EndColor = this.psk2zSUexQt.Color;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private LinearGradientFill In52JzhEPgX() => 
            this.Xen2zr2XRpE[1] as LinearGradientFill;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void irZ2JQxwdR1(object  , EventArgs  )
        {
            this.yL02zoruPeN().ForeColor = this.B3E2za1m0EU.Color;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private SolidFill JId2JrfQIQp() => 
            this.Xen2zr2XRpE[0] as SolidFill;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KTN2J0igTnP(object  , EventArgs  )
        {
            this.In52JzhEPgX().Contrast = ((float) this.Qlb2zLKHOv7.Value) / 100f;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,Fill");
            this.Text = res.Get("");
            this.a1R2zX3hZtu.Text = res.Get("Solid");
            this.yJI2zMgq4ii.Text = res.Get("LinearGradient");
            this.pBB2zEmKOvr.Text = res.Get("PathGradient");
            this.kId2zhhpAJw.Text = res.Get("Hatch");
            this.HRN2zH2ThSf.Text = res.Get("Glass");
            this.IlF2zRYNIE1.Text = res.Get("Color");
            this.N312zj41s0r.Text = res.Get("Color");
            this.liB2ziFcsHk.Text = res.Get("Colors");
            this.fty2z13LpTf.Text = res.Get("StartColor");
            this.hR62z7smtBC.Text = res.Get("EndColor");
            this.uBO2zNJVE0j.Text = res.Get("Options");
            this.xla2zsynaFs.Text = res.Get("Focus");
            this.EuY2zTVclPG.Text = res.Get("Contrast");
            this.c7i2zOoIYVp.Text = res.Get("Angle");
            this.Rhs2z3kX6fv.Text = res.Get("Colors");
            this.VOe2zw8foVT.Text = res.Get("CenterColor");
            this.NLq2zeP26hH.Text = res.Get("EdgeColor");
            this.dC02zUyawJ4.Text = res.Get("Shape");
            this.pk02zGhJp9B.Text = res.Get("Ellipse");
            this.dBM2z9NB63l.Text = res.Get("Rectangle");
            this.UH82zD8R4e3.Text = res.Get("Colors");
            this.wjp2zmS3gwi.Text = res.Get("ForeColor");
            this.SZi2zKmKt4O.Text = res.Get("BackColor");
            this.K642zF0yB6w.Text = res.Get("Style");
            this.xrn2zxqnYqQ.Text = res.Get("Options");
            this.UkH2zQJQu1P.Text = res.Get("Color");
            this.csQ2zysJsPp.Text = res.Get("Blend");
            this.FUy2zdyIACy.Text = res.Get("GlassHatch");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lV22JxbqAeN(object  , EventArgs  )
        {
            this.rEa2zIXhERX().EdgeColor = this.y0m2zW9nUYR.Color;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nqV2JPRbQ6E(object  , EventArgs  )
        {
            this.In52JzhEPgX().Angle = this.ASs2zvc0ETK.Angle;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oym2zpFZC9V(HatchFill  )
        {
            this.Xen2zr2XRpE[3] =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Q3y2JbOZQh6()
        {
            this.Xen2zr2XRpE = new FillBase[] { new SolidFill(Color.Silver), new LinearGradientFill(), new PathGradientFill(), new HatchFill(), new GlassFill() };
            Rectangle rect = new Rectangle(0, 0, 0x1f, 0x1f);
            ImageList list = new ImageList {
                ImageSize = new Size(0x20, 0x20),
                ColorDepth = ColorDepth.Depth24Bit
            };
            FillBase[] baseArray2 = this.Xen2zr2XRpE;
            int index = 0;
            while (true)
            {
                Bitmap bitmap;
                while (true)
                {
                    if (index >= baseArray2.Length)
                    {
                        (this.Xen2zr2XRpE[0] as SolidFill).Color = Color.Transparent;
                        return;
                    }
                    FillBase base2 = baseArray2[index];
                    bitmap = new Bitmap(0x20, 0x20);
                    using (Graphics graphics = Graphics.FromImage(bitmap))
                    {
                        using (Brush brush = base2.CreateBrush(new RectangleF(0f, 0f, 31f, 31f)))
                        {
                            graphics.FillRectangle(brush, rect);
                            graphics.DrawRectangle(Pens.Black, rect);
                        }
                    }
                    break;
                }
                list.Images.Add(bitmap, Color.Transparent);
                index++;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Qj92JKp7fxg(object  , EventArgs  )
        {
            this.In52JzhEPgX().StartColor = this.B7B2z4TVZqS.Color;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private PathGradientFill rEa2zIXhERX() => 
            this.Xen2zr2XRpE[2] as PathGradientFill;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RyW2JFU2725(object  , PaintEventArgs  )
        {
            Graphics g =  .Graphics;
            if (this.Fill is GlassFill)
            {
                (this.Fill as GlassFill).Draw(new FRPaintEventArgs(g, 1f, 1f, null), new RectangleF(0f, 0f, (float) this.o5T2z0iHS9v.Width, (float) this.o5T2z0iHS9v.Height));
            }
            else if (this.Fill != null)
            {
                Brush brush = null;
                brush = (!(this.Fill is SolidFill) || !((this.Fill as SolidFill).Color == Color.Transparent)) ? this.Fill.CreateBrush(new RectangleF(0f, 0f, (float) this.o5T2z0iHS9v.Width, (float) this.o5T2z0iHS9v.Height)) : new HatchBrush(HatchStyle.LargeCheckerBoard, Color.White, Color.Gainsboro);
                g.FillRectangle(brush, 0, 0, this.o5T2z0iHS9v.Width, this.o5T2z0iHS9v.Height);
                brush.Dispose();
            }
            g.DrawRectangle(SystemPens.ControlDark, 0, 0, this.o5T2z0iHS9v.Width - 1, this.o5T2z0iHS9v.Height - 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Sqs2JdBaYQv(object  , EventArgs  )
        {
            this.yL02zoruPeN().BackColor = this.wtD2zq31tJZ.Color;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tPS2JcLQbcY(SolidFill  )
        {
            this.Xen2zr2XRpE[0] =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UDu2JqYu7yB(object  , EventArgs  )
        {
            this.JId2JrfQIQp().Color = this.BNL2zCApm22.Color;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ug32J6C1aIE(object  , EventArgs  )
        {
            this.yL02zoruPeN().Style = this.W6Y2z679hv0.Style;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uOl2JHgxH4f(object  , EventArgs  )
        {
            this.rEa2zIXhERX().CenterColor = this.GHD2zbdyFeE.Color;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VF82Jmw11lI(object  , EventArgs  )
        {
            this.In52JzhEPgX().Focus = ((float) this.sOB2ztnPDjD.Value) / 100f;
            this.BTx2JDHxPSu();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xLd2JwKOA5e()
        {
            switch (this.QWj2zuIx7o3)
            {
                case (SolidFill _):
                    this.tPS2JcLQbcY(this.QWj2zuIx7o3 as SolidFill);
                    this.BNL2zCApm22.Color = this.JId2JrfQIQp().Color;
                    this.DDE2zPvqvEF.ActivePageIndex = 0;
                    break;

                case (LinearGradientFill _):
                    this.CUk2zZjJHKB(this.QWj2zuIx7o3 as LinearGradientFill);
                    this.B7B2z4TVZqS.Color = this.In52JzhEPgX().StartColor;
                    this.psk2zSUexQt.Color = this.In52JzhEPgX().EndColor;
                    this.sOB2ztnPDjD.Value = (int) Math.Round((double) (this.In52JzhEPgX().Focus * 100f));
                    this.Qlb2zLKHOv7.Value = (int) Math.Round((double) (this.In52JzhEPgX().Contrast * 100f));
                    this.ASs2zvc0ETK.Angle = this.In52JzhEPgX().Angle;
                    this.DDE2zPvqvEF.ActivePageIndex = 1;
                    break;

                case (PathGradientFill _):
                    this.hYc2zgBrsWh(this.QWj2zuIx7o3 as PathGradientFill);
                    this.GHD2zbdyFeE.Color = this.rEa2zIXhERX().CenterColor;
                    this.y0m2zW9nUYR.Color = this.rEa2zIXhERX().EdgeColor;
                    this.pk02zGhJp9B.Checked = this.rEa2zIXhERX().Style == PathGradientStyle.Elliptic;
                    this.dBM2z9NB63l.Checked = this.rEa2zIXhERX().Style == PathGradientStyle.Rectangular;
                    this.DDE2zPvqvEF.ActivePageIndex = 2;
                    break;

                case (HatchFill _):
                    this.oym2zpFZC9V(this.QWj2zuIx7o3 as HatchFill);
                    this.B3E2za1m0EU.Color = this.yL02zoruPeN().ForeColor;
                    this.wtD2zq31tJZ.Color = this.yL02zoruPeN().BackColor;
                    this.W6Y2z679hv0.Style = this.yL02zoruPeN().Style;
                    this.DDE2zPvqvEF.ActivePageIndex = 3;
                    break;

                case (GlassFill _):
                    this.D4U2zlsx4NL(this.QWj2zuIx7o3 as GlassFill);
                    this.QHu2zfOyWrd.Color = this.Fer2zAU9woM().Color;
                    this.zb62zBeY7BE.Value = (int) Math.Round((double) (this.Fer2zAU9woM().Blend * 100f));
                    this.FUy2zdyIACy.Checked = this.Fer2zAU9woM().Hatch;
                    this.DDE2zPvqvEF.ActivePageIndex = 4;
                    break;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private HatchFill yL02zoruPeN() => 
            this.Xen2zr2XRpE[3] as HatchFill;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Yty2JBeZC8T(object  , EventArgs  )
        {
            this.Fer2zAU9woM().Color = this.QHu2zfOyWrd.Color;
            this.BTx2JDHxPSu();
        }

        public FillBase Fill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.QWj2zuIx7o3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.QWj2zuIx7o3 = value;
                this.xLd2JwKOA5e();
            }
        }

        internal class UgyW5saJok1nuIhgscw : Panel
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            public UgyW5saJok1nuIhgscw()
            {
                base.Size = new Size(0x9c, 0x9c);
                base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
                base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            }
        }
    }
}

