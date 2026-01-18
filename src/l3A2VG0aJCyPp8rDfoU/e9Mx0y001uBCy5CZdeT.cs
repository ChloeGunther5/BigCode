namespace l3A2VG0aJCyPp8rDfoU
{
    using FastReport;
    using FastReport.Forms;
    using FastReport.Utils;
    using HnPHPTFBk6M5FDeE0yb;
    using NsBvDvq9yqqmlar8hD0;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class e9Mx0y001uBCy5CZdeT : DesignerOptionsPage
    {
        private CheckBox OXI2fKrq3jr;
        private CheckBox Pax2faw2fh7;
        private TextBox tAf2fmF0ttC;
        private Label yjx2f0UNGnN;
        private RadioButton F2s2fPgIips;
        private RadioButton LHi2fHxZCL2;
        private RadioButton zE22fxfW6fX;
        private RadioButton lAi2ff4QKw5;
        private RadioButton aAP2fQSymQF;
        private RadioButton SaY2fddXG0f;
        private CheckBox QC52f6PrMr1;
        private RadioButton QSE2fBkvfxN;
        private RadioButton BI22fyZbR83;
        private CheckBox hbg2fu0pJhR;
        private GroupBox xFt2frwLH5D;
        private GroupBox hhF2fcd1yr2;
        private GroupBox JDW2fJbM1Ij;
        private GroupBox lKH2fze5ODi;
        private k90lmsFeeEX6VpLmpu7 EES2QZcDUvM;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public e9Mx0y001uBCy5CZdeT(k90lmsFeeEX6VpLmpu7  )
        {
            this.EES2QZcDUvM =  ;
            this.GBx2fFFpRiA();
            this.rKv2fqrKPC6();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Done(DialogResult  )
        {
            if (  == DialogResult.OK)
            {
                if (this.SaY2fddXG0f.Checked)
                {
                    gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.VYt2fIR7EeG(PageUnits.Millimeters);
                }
                else if (this.aAP2fQSymQF.Checked)
                {
                    gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.VYt2fIR7EeG(PageUnits.Centimeters);
                }
                else if (this.lAi2ff4QKw5.Checked)
                {
                    gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.VYt2fIR7EeG(PageUnits.Inches);
                }
                else if (this.zE22fxfW6fX.Checked)
                {
                    gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.VYt2fIR7EeG(PageUnits.HundrethsOfInch);
                }
                gUg4C6qLiXjp1Emnhq7.doP2Kehajyr = this.Pax2faw2fh7.Checked;
                gUg4C6qLiXjp1Emnhq7.SBA2KbOi1Tm = this.OXI2fKrq3jr.Checked;
                gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.Dotted = this.QC52f6PrMr1.Checked;
                gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize = Converter.StringToFloat(this.tAf2fmF0ttC.Text, true);
                gUg4C6qLiXjp1Emnhq7.vhr2KF8YKOj = this.LHi2fHxZCL2.Checked ? MarkerStyle.Rectangle : MarkerStyle.Corners;
                gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM = this.QSE2fBkvfxN.Checked;
                gUg4C6qLiXjp1Emnhq7.lr52KKwGX83 = this.hbg2fu0pJhR.Checked;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GBx2fFFpRiA()
        {
            this.QC52f6PrMr1 = new CheckBox();
            this.tAf2fmF0ttC = new TextBox();
            this.OXI2fKrq3jr = new CheckBox();
            this.Pax2faw2fh7 = new CheckBox();
            this.yjx2f0UNGnN = new Label();
            this.F2s2fPgIips = new RadioButton();
            this.LHi2fHxZCL2 = new RadioButton();
            this.zE22fxfW6fX = new RadioButton();
            this.lAi2ff4QKw5 = new RadioButton();
            this.aAP2fQSymQF = new RadioButton();
            this.SaY2fddXG0f = new RadioButton();
            this.QSE2fBkvfxN = new RadioButton();
            this.BI22fyZbR83 = new RadioButton();
            this.hbg2fu0pJhR = new CheckBox();
            this.xFt2frwLH5D = new GroupBox();
            this.lKH2fze5ODi = new GroupBox();
            this.JDW2fJbM1Ij = new GroupBox();
            this.hhF2fcd1yr2 = new GroupBox();
            base.tc1.SuspendLayout();
            base.tab1.SuspendLayout();
            this.xFt2frwLH5D.SuspendLayout();
            this.lKH2fze5ODi.SuspendLayout();
            this.JDW2fJbM1Ij.SuspendLayout();
            this.hhF2fcd1yr2.SuspendLayout();
            base.SuspendLayout();
            base.tc1.Size = new Size(0x178, 280);
            base.tab1.Controls.Add(this.hhF2fcd1yr2);
            base.tab1.Controls.Add(this.JDW2fJbM1Ij);
            base.tab1.Controls.Add(this.lKH2fze5ODi);
            base.tab1.Controls.Add(this.xFt2frwLH5D);
            base.tab1.Controls.Add(this.hbg2fu0pJhR);
            base.tab1.Size = new Size(0x170, 0xfe);
            this.QC52f6PrMr1.AutoSize = true;
            this.QC52f6PrMr1.Location = new Point(12, 0x42);
            this.QC52f6PrMr1.Name = "cbDottedGrid";
            this.QC52f6PrMr1.Size = new Size(80, 0x11);
            this.QC52f6PrMr1.TabIndex = 8;
            this.QC52f6PrMr1.Text = "Dotted grid";
            this.QC52f6PrMr1.UseVisualStyleBackColor = true;
            this.tAf2fmF0ttC.Location = new Point(0x5c, 0x58);
            this.tAf2fmF0ttC.Name = "tbSize";
            this.tAf2fmF0ttC.Size = new Size(0x3b, 0x15);
            this.tAf2fmF0ttC.TabIndex = 7;
            this.OXI2fKrq3jr.AutoSize = true;
            this.OXI2fKrq3jr.Location = new Point(12, 0x2b);
            this.OXI2fKrq3jr.Name = "cbSnapToGrid";
            this.OXI2fKrq3jr.Size = new Size(0x54, 0x11);
            this.OXI2fKrq3jr.TabIndex = 4;
            this.OXI2fKrq3jr.Text = "Snap to grid";
            this.OXI2fKrq3jr.UseVisualStyleBackColor = true;
            this.Pax2faw2fh7.AutoSize = true;
            this.Pax2faw2fh7.Location = new Point(12, 20);
            this.Pax2faw2fh7.Name = "cbShowGrid";
            this.Pax2faw2fh7.Size = new Size(0x49, 0x11);
            this.Pax2faw2fh7.TabIndex = 3;
            this.Pax2faw2fh7.Text = "Show grid";
            this.Pax2faw2fh7.UseVisualStyleBackColor = true;
            this.yjx2f0UNGnN.AutoSize = true;
            this.yjx2f0UNGnN.Location = new Point(12, 0x5c);
            this.yjx2f0UNGnN.Name = "lblSnapSize";
            this.yjx2f0UNGnN.Size = new Size(0x38, 13);
            this.yjx2f0UNGnN.TabIndex = 6;
            this.yjx2f0UNGnN.Text = "Snap size:";
            this.F2s2fPgIips.AutoSize = true;
            this.F2s2fPgIips.Location = new Point(12, 0x2b);
            this.F2s2fPgIips.Name = "rbCorners";
            this.F2s2fPgIips.Size = new Size(0x3f, 0x11);
            this.F2s2fPgIips.TabIndex = 1;
            this.F2s2fPgIips.TabStop = true;
            this.F2s2fPgIips.Text = "Corners";
            this.F2s2fPgIips.UseVisualStyleBackColor = true;
            this.LHi2fHxZCL2.AutoSize = true;
            this.LHi2fHxZCL2.Location = new Point(12, 20);
            this.LHi2fHxZCL2.Name = "rbRectangle";
            this.LHi2fHxZCL2.Size = new Size(0x49, 0x11);
            this.LHi2fHxZCL2.TabIndex = 0;
            this.LHi2fHxZCL2.TabStop = true;
            this.LHi2fHxZCL2.Text = "Rectangle";
            this.LHi2fHxZCL2.UseVisualStyleBackColor = true;
            this.zE22fxfW6fX.AutoSize = true;
            this.zE22fxfW6fX.Location = new Point(12, 0x59);
            this.zE22fxfW6fX.Name = "rbHundrethsOfInch";
            this.zE22fxfW6fX.Size = new Size(110, 0x11);
            this.zE22fxfW6fX.TabIndex = 3;
            this.zE22fxfW6fX.TabStop = true;
            this.zE22fxfW6fX.Text = "Hundreths of inch";
            this.zE22fxfW6fX.UseVisualStyleBackColor = true;
            this.zE22fxfW6fX.CheckedChanged += new EventHandler(this.x0F2fDZVqPZ);
            this.lAi2ff4QKw5.AutoSize = true;
            this.lAi2ff4QKw5.Location = new Point(12, 0x42);
            this.lAi2ff4QKw5.Name = "rbInches";
            this.lAi2ff4QKw5.Size = new Size(0x39, 0x11);
            this.lAi2ff4QKw5.TabIndex = 2;
            this.lAi2ff4QKw5.TabStop = true;
            this.lAi2ff4QKw5.Text = "Inches";
            this.lAi2ff4QKw5.UseVisualStyleBackColor = true;
            this.lAi2ff4QKw5.CheckedChanged += new EventHandler(this.x0F2fDZVqPZ);
            this.aAP2fQSymQF.AutoSize = true;
            this.aAP2fQSymQF.Location = new Point(12, 0x2b);
            this.aAP2fQSymQF.Name = "rbCentimeters";
            this.aAP2fQSymQF.Size = new Size(0x53, 0x11);
            this.aAP2fQSymQF.TabIndex = 1;
            this.aAP2fQSymQF.TabStop = true;
            this.aAP2fQSymQF.Text = "Centimeters";
            this.aAP2fQSymQF.UseVisualStyleBackColor = true;
            this.aAP2fQSymQF.CheckedChanged += new EventHandler(this.x0F2fDZVqPZ);
            this.SaY2fddXG0f.AutoSize = true;
            this.SaY2fddXG0f.Location = new Point(12, 20);
            this.SaY2fddXG0f.Name = "rbMillimeters";
            this.SaY2fddXG0f.Size = new Size(0x4a, 0x11);
            this.SaY2fddXG0f.TabIndex = 0;
            this.SaY2fddXG0f.TabStop = true;
            this.SaY2fddXG0f.Text = "Millimeters";
            this.SaY2fddXG0f.UseVisualStyleBackColor = true;
            this.SaY2fddXG0f.CheckedChanged += new EventHandler(this.x0F2fDZVqPZ);
            this.QSE2fBkvfxN.AutoSize = true;
            this.QSE2fBkvfxN.Location = new Point(12, 0x2c);
            this.QSE2fBkvfxN.Name = "rbClassic";
            this.QSE2fBkvfxN.Size = new Size(0x39, 0x11);
            this.QSE2fBkvfxN.TabIndex = 0;
            this.QSE2fBkvfxN.TabStop = true;
            this.QSE2fBkvfxN.Text = "Classic";
            this.QSE2fBkvfxN.UseVisualStyleBackColor = true;
            this.BI22fyZbR83.AutoSize = true;
            this.BI22fyZbR83.Location = new Point(12, 20);
            this.BI22fyZbR83.Name = "rbStructure";
            this.BI22fyZbR83.Size = new Size(70, 0x11);
            this.BI22fyZbR83.TabIndex = 0;
            this.BI22fyZbR83.TabStop = true;
            this.BI22fyZbR83.Text = "Structure";
            this.BI22fyZbR83.UseVisualStyleBackColor = true;
            this.hbg2fu0pJhR.AutoSize = true;
            this.hbg2fu0pJhR.Location = new Point(0x10, 220);
            this.hbg2fu0pJhR.Name = "cbEditAfterInsert";
            this.hbg2fu0pJhR.Size = new Size(0x65, 0x11);
            this.hbg2fu0pJhR.TabIndex = 4;
            this.hbg2fu0pJhR.Text = "Edit after insert";
            this.hbg2fu0pJhR.UseVisualStyleBackColor = true;
            this.xFt2frwLH5D.Controls.Add(this.zE22fxfW6fX);
            this.xFt2frwLH5D.Controls.Add(this.SaY2fddXG0f);
            this.xFt2frwLH5D.Controls.Add(this.aAP2fQSymQF);
            this.xFt2frwLH5D.Controls.Add(this.lAi2ff4QKw5);
            this.xFt2frwLH5D.Location = new Point(0x10, 12);
            this.xFt2frwLH5D.Name = "gbPageUnits";
            this.xFt2frwLH5D.Size = new Size(0xa4, 120);
            this.xFt2frwLH5D.TabIndex = 9;
            this.xFt2frwLH5D.TabStop = false;
            this.xFt2frwLH5D.Text = "Page units";
            this.lKH2fze5ODi.Controls.Add(this.QC52f6PrMr1);
            this.lKH2fze5ODi.Controls.Add(this.Pax2faw2fh7);
            this.lKH2fze5ODi.Controls.Add(this.tAf2fmF0ttC);
            this.lKH2fze5ODi.Controls.Add(this.yjx2f0UNGnN);
            this.lKH2fze5ODi.Controls.Add(this.OXI2fKrq3jr);
            this.lKH2fze5ODi.Location = new Point(0xbc, 12);
            this.lKH2fze5ODi.Name = "gbGrid";
            this.lKH2fze5ODi.Size = new Size(0xa4, 120);
            this.lKH2fze5ODi.TabIndex = 10;
            this.lKH2fze5ODi.TabStop = false;
            this.lKH2fze5ODi.Text = "Grid";
            this.JDW2fJbM1Ij.Controls.Add(this.F2s2fPgIips);
            this.JDW2fJbM1Ij.Controls.Add(this.LHi2fHxZCL2);
            this.JDW2fJbM1Ij.Location = new Point(0x10, 0x88);
            this.JDW2fJbM1Ij.Name = "gbMarkers";
            this.JDW2fJbM1Ij.Size = new Size(0xa4, 0x48);
            this.JDW2fJbM1Ij.TabIndex = 11;
            this.JDW2fJbM1Ij.TabStop = false;
            this.JDW2fJbM1Ij.Text = "Markers";
            this.hhF2fcd1yr2.Controls.Add(this.QSE2fBkvfxN);
            this.hhF2fcd1yr2.Controls.Add(this.BI22fyZbR83);
            this.hhF2fcd1yr2.Location = new Point(0xbc, 0x88);
            this.hhF2fcd1yr2.Name = "gbBandView";
            this.hhF2fcd1yr2.Size = new Size(0xa4, 0x48);
            this.hhF2fcd1yr2.TabIndex = 12;
            this.hhF2fcd1yr2.TabStop = false;
            this.hhF2fcd1yr2.Text = "Band view";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(420, 0x150);
            base.Name = "ReportPageOptions";
            base.tc1.ResumeLayout(false);
            base.tab1.ResumeLayout(false);
            base.tab1.PerformLayout();
            this.xFt2frwLH5D.ResumeLayout(false);
            this.xFt2frwLH5D.PerformLayout();
            this.lKH2fze5ODi.ResumeLayout(false);
            this.lKH2fze5ODi.PerformLayout();
            this.JDW2fJbM1Ij.ResumeLayout(false);
            this.JDW2fJbM1Ij.PerformLayout();
            this.hhF2fcd1yr2.ResumeLayout(false);
            this.hhF2fcd1yr2.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init()
        {
            switch (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx())
            {
                case PageUnits.Millimeters:
                    this.SaY2fddXG0f.Checked = true;
                    break;

                case PageUnits.Centimeters:
                    this.aAP2fQSymQF.Checked = true;
                    break;

                case PageUnits.Inches:
                    this.lAi2ff4QKw5.Checked = true;
                    break;

                case PageUnits.HundrethsOfInch:
                    this.zE22fxfW6fX.Checked = true;
                    break;

                default:
                    break;
            }
            this.x0F2fDZVqPZ(null, null);
            this.Pax2faw2fh7.Checked = gUg4C6qLiXjp1Emnhq7.doP2Kehajyr;
            this.OXI2fKrq3jr.Checked = gUg4C6qLiXjp1Emnhq7.SBA2KbOi1Tm;
            this.QC52f6PrMr1.Checked = gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.Dotted;
            this.LHi2fHxZCL2.Checked = gUg4C6qLiXjp1Emnhq7.vhr2KF8YKOj == MarkerStyle.Rectangle;
            this.F2s2fPgIips.Checked = gUg4C6qLiXjp1Emnhq7.vhr2KF8YKOj == MarkerStyle.Corners;
            this.BI22fyZbR83.Checked = !gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM;
            this.QSE2fBkvfxN.Checked = gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM;
            this.hbg2fu0pJhR.Checked = gUg4C6qLiXjp1Emnhq7.lr52KKwGX83;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rKv2fqrKPC6()
        {
            MyRes res = new MyRes("Forms,ReportPageOptions");
            base.tab1.Text = res.Get("");
            this.xFt2frwLH5D.Text = res.Get("Units");
            this.SaY2fddXG0f.Text = res.Get("Millimeters");
            this.aAP2fQSymQF.Text = res.Get("Centimeters");
            this.lAi2ff4QKw5.Text = res.Get("Inches");
            this.zE22fxfW6fX.Text = res.Get("HundrethsOfInch");
            this.lKH2fze5ODi.Text = res.Get("Grid");
            this.Pax2faw2fh7.Text = res.Get("ShowGrid");
            this.OXI2fKrq3jr.Text = res.Get("SnapToGrid");
            this.QC52f6PrMr1.Text = res.Get("DottedGrid");
            this.yjx2f0UNGnN.Text = res.Get("Size");
            this.JDW2fJbM1Ij.Text = res.Get("Markers");
            this.LHi2fHxZCL2.Text = res.Get("Rectangle");
            this.F2s2fPgIips.Text = res.Get("Corners");
            this.hhF2fcd1yr2.Text = res.Get("BandView");
            this.BI22fyZbR83.Text = res.Get("Structure");
            this.QSE2fBkvfxN.Text = res.Get("Classic");
            this.hbg2fu0pJhR.Text = res.Get("EditAfterInsert");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void x0F2fDZVqPZ(object  , EventArgs  )
        {
            string id = "";
            float snapSizeMillimeters = 0f;
            if (this.SaY2fddXG0f.Checked)
            {
                id = "Misc,ShortUnitsMm";
                snapSizeMillimeters = gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSizeMillimeters;
            }
            else if (this.aAP2fQSymQF.Checked)
            {
                id = "Misc,ShortUnitsCm";
                snapSizeMillimeters = gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSizeCentimeters;
            }
            else if (this.lAi2ff4QKw5.Checked)
            {
                id = "Misc,ShortUnitsIn";
                snapSizeMillimeters = gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSizeInches;
            }
            else if (this.zE22fxfW6fX.Checked)
            {
                id = "Misc,ShortUnitsHi";
                snapSizeMillimeters = gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSizeHundrethsOfInch;
            }
            this.tAf2fmF0ttC.Text = snapSizeMillimeters.ToString() + " " + Res.Get(id);
        }
    }
}

