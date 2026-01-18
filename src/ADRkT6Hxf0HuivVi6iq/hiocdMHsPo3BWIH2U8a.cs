namespace ADRkT6Hxf0HuivVi6iq
{
    using FastReport;
    using FastReport.Forms;
    using FastReport.Utils;
    using hM6PtXaSmsGh1ECPeox;
    using NsBvDvq9yqqmlar8hD0;
    using PVTuSjPY8hRbBB7Blxb;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class hiocdMHsPo3BWIH2U8a : BaseDialogForm
    {
        private XmlItem tesaBOYoop;
        private PrinterSettings fDfayxHsHj;
        private Report gUTauiPCil;
        private bool ApWaraWeRP;
        private IContainer kyiacncsBT;
        private GroupBox mujaJ7heQo;
        private Label niSazf1P3x;
        private NumericUpDown FD3mZ3LiOe;
        private Label vO7m2w4Uqv;
        private NumericUpDown XdCmIValBQ;
        private Label wlhmgaXFAc;
        private TextBox wSGmVfX4Vx;
        private Label ACimohbMhy;
        private TextBox xFCmpLWcCR;
        private Label UeqmYc9F3L;
        private TextBox wqgmA6QI7J;
        private Label xeEmlo1a7B;
        private TextBox ylpmkwocIh;
        private Label g7Gm8JsALC;
        private TextBox IGfm58lrQc;
        private Label ST0mnGPnBb;
        private TextBox e2qmX57sI1;
        private Label yk9mMNOGVg;
        private TextBox TCKmiQJLRN;
        private Label WlCmSxZB91;
        private TextBox tB6m7YDKNP;
        private GroupBox z1Cm4cerFU;
        private GroupBox X1bm13MqjQ;
        private tZG0y9aVEsxC0kaMa35 AV2mOlbWL4;
        private ComboBox ou5mvKnNsU;
        private CheckBox USHmNENUgb;
        private Label kqSmLG97f2;
        private Label mHPmTalXW2;
        private TextBox McTmsQ6Kms;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public hiocdMHsPo3BWIH2U8a()
        {
            this.pUkaQ3IFU4();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void d6iaPn8YKJ(object  , EventArgs  )
        {
            if (!this.ApWaraWeRP)
            {
                string text = this.IGfm58lrQc.Text;
                string str2 = this.e2qmX57sI1.Text;
                this.ApWaraWeRP = true;
                this.IGfm58lrQc.Text = str2;
                this.e2qmX57sI1.Text = text;
                this.ApWaraWeRP = false;
                this.QL9amxttVf();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.kyiacncsBT != null))
            {
                this.kyiacncsBT.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void f4KaHXxF6d(object  , EventArgs  )
        {
            if (!this.ApWaraWeRP)
            {
                this.ou5mvKnNsU.SelectedIndex = 0;
                this.QL9amxttVf();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float JE3aKIY85r(string  )
        {
            float num = Converter.StringToFloat( , true);
            switch (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx())
            {
                case PageUnits.Millimeters:
                    num /= 25.4f;
                    break;

                case PageUnits.Centimeters:
                    num /= 2.54f;
                    break;

                case PageUnits.HundrethsOfInch:
                    num /= 100f;
                    break;

                default:
                    break;
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XmlItem jRfadwnbS9() => 
            this.tesaBOYoop;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LiPaxT1iH7(object  , EventArgs  )
        {
            if (!this.ApWaraWeRP)
            {
                this.QL9amxttVf();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,CustomLabel");
            this.Text = res.Get("");
            this.mHPmTalXW2.Text = res.Get("Name");
            this.z1Cm4cerFU.Text = res.Get("Paper");
            this.USHmNENUgb.Text = res.Get("Landscape");
            this.niSazf1P3x.Text = res.Get("PaperWidth");
            this.ST0mnGPnBb.Text = res.Get("PaperHeight");
            this.yk9mMNOGVg.Text = res.Get("LeftMargin");
            this.WlCmSxZB91.Text = res.Get("TopMargin");
            this.mujaJ7heQo.Text = res.Get("Label");
            this.g7Gm8JsALC.Text = res.Get("LabelWidth");
            this.xeEmlo1a7B.Text = res.Get("LabelHeight");
            this.wlhmgaXFAc.Text = Res.Get("Forms,LabelWizard,Rows");
            this.vO7m2w4Uqv.Text = Res.Get("Forms,LabelWizard,Columns");
            this.UeqmYc9F3L.Text = res.Get("RowGap");
            this.ACimohbMhy.Text = res.Get("ColumnGap");
            this.X1bm13MqjQ.Text = Res.Get("Misc,Sample");
            this.kqSmLG97f2.Text = res.Get("Warning");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string ONfaqV7sJD(float  ) => 
            Converter.ToString( , typeof(OuLRV9PODtloBJEc3Kr));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pUkaQ3IFU4()
        {
            this.mujaJ7heQo = new GroupBox();
            this.FD3mZ3LiOe = new NumericUpDown();
            this.vO7m2w4Uqv = new Label();
            this.XdCmIValBQ = new NumericUpDown();
            this.wlhmgaXFAc = new Label();
            this.wSGmVfX4Vx = new TextBox();
            this.ACimohbMhy = new Label();
            this.xFCmpLWcCR = new TextBox();
            this.UeqmYc9F3L = new Label();
            this.wqgmA6QI7J = new TextBox();
            this.xeEmlo1a7B = new Label();
            this.ylpmkwocIh = new TextBox();
            this.g7Gm8JsALC = new Label();
            this.niSazf1P3x = new Label();
            this.IGfm58lrQc = new TextBox();
            this.ST0mnGPnBb = new Label();
            this.e2qmX57sI1 = new TextBox();
            this.yk9mMNOGVg = new Label();
            this.TCKmiQJLRN = new TextBox();
            this.WlCmSxZB91 = new Label();
            this.tB6m7YDKNP = new TextBox();
            this.z1Cm4cerFU = new GroupBox();
            this.USHmNENUgb = new CheckBox();
            this.ou5mvKnNsU = new ComboBox();
            this.X1bm13MqjQ = new GroupBox();
            this.AV2mOlbWL4 = new tZG0y9aVEsxC0kaMa35();
            this.kqSmLG97f2 = new Label();
            this.mHPmTalXW2 = new Label();
            this.McTmsQ6Kms = new TextBox();
            this.mujaJ7heQo.SuspendLayout();
            this.FD3mZ3LiOe.BeginInit();
            this.XdCmIValBQ.BeginInit();
            this.z1Cm4cerFU.SuspendLayout();
            this.X1bm13MqjQ.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x178, 0x194);
            base.btnCancel.Location = new Point(0x1c8, 0x194);
            this.mujaJ7heQo.Controls.Add(this.FD3mZ3LiOe);
            this.mujaJ7heQo.Controls.Add(this.vO7m2w4Uqv);
            this.mujaJ7heQo.Controls.Add(this.XdCmIValBQ);
            this.mujaJ7heQo.Controls.Add(this.wlhmgaXFAc);
            this.mujaJ7heQo.Controls.Add(this.wSGmVfX4Vx);
            this.mujaJ7heQo.Controls.Add(this.ACimohbMhy);
            this.mujaJ7heQo.Controls.Add(this.xFCmpLWcCR);
            this.mujaJ7heQo.Controls.Add(this.UeqmYc9F3L);
            this.mujaJ7heQo.Controls.Add(this.wqgmA6QI7J);
            this.mujaJ7heQo.Controls.Add(this.xeEmlo1a7B);
            this.mujaJ7heQo.Controls.Add(this.ylpmkwocIh);
            this.mujaJ7heQo.Controls.Add(this.g7Gm8JsALC);
            this.mujaJ7heQo.Location = new Point(8, 220);
            this.mujaJ7heQo.Name = "gbLabel";
            this.mujaJ7heQo.Size = new Size(0x108, 0xac);
            this.mujaJ7heQo.TabIndex = 1;
            this.mujaJ7heQo.TabStop = false;
            this.mujaJ7heQo.Text = "Label parameters";
            this.FD3mZ3LiOe.Location = new Point(0xa8, 0x5c);
            this.FD3mZ3LiOe.Minimum = new decimal(new int[] { 1 });
            this.FD3mZ3LiOe.Name = "udColumns";
            this.FD3mZ3LiOe.Size = new Size(0x54, 20);
            this.FD3mZ3LiOe.TabIndex = 3;
            this.FD3mZ3LiOe.Value = new decimal(new int[] { 1 });
            this.FD3mZ3LiOe.ValueChanged += new EventHandler(this.LiPaxT1iH7);
            this.vO7m2w4Uqv.AutoSize = true;
            this.vO7m2w4Uqv.Location = new Point(8, 0x60);
            this.vO7m2w4Uqv.Name = "lblColumns";
            this.vO7m2w4Uqv.Size = new Size(0x33, 13);
            this.vO7m2w4Uqv.TabIndex = 2;
            this.vO7m2w4Uqv.Text = "Columns:";
            this.XdCmIValBQ.Location = new Point(0xa8, 0x44);
            this.XdCmIValBQ.Minimum = new decimal(new int[] { 1 });
            this.XdCmIValBQ.Name = "udRows";
            this.XdCmIValBQ.Size = new Size(0x54, 20);
            this.XdCmIValBQ.TabIndex = 3;
            this.XdCmIValBQ.Value = new decimal(new int[] { 1 });
            this.XdCmIValBQ.ValueChanged += new EventHandler(this.LiPaxT1iH7);
            this.wlhmgaXFAc.AutoSize = true;
            this.wlhmgaXFAc.Location = new Point(8, 0x48);
            this.wlhmgaXFAc.Name = "lblRows";
            this.wlhmgaXFAc.Size = new Size(0x25, 13);
            this.wlhmgaXFAc.TabIndex = 2;
            this.wlhmgaXFAc.Text = "Rows:";
            this.wSGmVfX4Vx.Location = new Point(0xa8, 140);
            this.wSGmVfX4Vx.Name = "tbColumnGap";
            this.wSGmVfX4Vx.Size = new Size(0x54, 20);
            this.wSGmVfX4Vx.TabIndex = 1;
            this.wSGmVfX4Vx.TextChanged += new EventHandler(this.LiPaxT1iH7);
            this.ACimohbMhy.AutoSize = true;
            this.ACimohbMhy.Location = new Point(8, 0x90);
            this.ACimohbMhy.Name = "lblColumnGap";
            this.ACimohbMhy.Size = new Size(0x43, 13);
            this.ACimohbMhy.TabIndex = 0;
            this.ACimohbMhy.Text = "Column gap:";
            this.xFCmpLWcCR.Location = new Point(0xa8, 0x74);
            this.xFCmpLWcCR.Name = "tbRowGap";
            this.xFCmpLWcCR.Size = new Size(0x54, 20);
            this.xFCmpLWcCR.TabIndex = 1;
            this.xFCmpLWcCR.TextChanged += new EventHandler(this.LiPaxT1iH7);
            this.UeqmYc9F3L.AutoSize = true;
            this.UeqmYc9F3L.Location = new Point(8, 120);
            this.UeqmYc9F3L.Name = "lblRowGap";
            this.UeqmYc9F3L.Size = new Size(0x35, 13);
            this.UeqmYc9F3L.TabIndex = 0;
            this.UeqmYc9F3L.Text = "Row gap:";
            this.wqgmA6QI7J.Location = new Point(0xa8, 0x2c);
            this.wqgmA6QI7J.Name = "tbLabelHeight";
            this.wqgmA6QI7J.Size = new Size(0x54, 20);
            this.wqgmA6QI7J.TabIndex = 1;
            this.wqgmA6QI7J.TextChanged += new EventHandler(this.LiPaxT1iH7);
            this.xeEmlo1a7B.AutoSize = true;
            this.xeEmlo1a7B.Location = new Point(8, 0x30);
            this.xeEmlo1a7B.Name = "lblLabelHeight";
            this.xeEmlo1a7B.Size = new Size(0x45, 13);
            this.xeEmlo1a7B.TabIndex = 0;
            this.xeEmlo1a7B.Text = "Label height:";
            this.ylpmkwocIh.Location = new Point(0xa8, 20);
            this.ylpmkwocIh.Name = "tbLabelWidth";
            this.ylpmkwocIh.Size = new Size(0x54, 20);
            this.ylpmkwocIh.TabIndex = 1;
            this.ylpmkwocIh.TextChanged += new EventHandler(this.LiPaxT1iH7);
            this.g7Gm8JsALC.AutoSize = true;
            this.g7Gm8JsALC.Location = new Point(8, 0x18);
            this.g7Gm8JsALC.Name = "lblLabelWidth";
            this.g7Gm8JsALC.Size = new Size(0x41, 13);
            this.g7Gm8JsALC.TabIndex = 0;
            this.g7Gm8JsALC.Text = "Label width:";
            this.niSazf1P3x.AutoSize = true;
            this.niSazf1P3x.Location = new Point(8, 0x4c);
            this.niSazf1P3x.Name = "lblPaperWidth";
            this.niSazf1P3x.Size = new Size(0x44, 13);
            this.niSazf1P3x.TabIndex = 0;
            this.niSazf1P3x.Text = "Paper width:";
            this.IGfm58lrQc.Location = new Point(0xa8, 0x48);
            this.IGfm58lrQc.Name = "tbPaperWidth";
            this.IGfm58lrQc.Size = new Size(0x54, 20);
            this.IGfm58lrQc.TabIndex = 1;
            this.IGfm58lrQc.TextChanged += new EventHandler(this.f4KaHXxF6d);
            this.ST0mnGPnBb.AutoSize = true;
            this.ST0mnGPnBb.Location = new Point(8, 100);
            this.ST0mnGPnBb.Name = "lblPaperHeight";
            this.ST0mnGPnBb.Size = new Size(0x48, 13);
            this.ST0mnGPnBb.TabIndex = 0;
            this.ST0mnGPnBb.Text = "Paper height:";
            this.e2qmX57sI1.Location = new Point(0xa8, 0x60);
            this.e2qmX57sI1.Name = "tbPaperHeight";
            this.e2qmX57sI1.Size = new Size(0x54, 20);
            this.e2qmX57sI1.TabIndex = 1;
            this.e2qmX57sI1.TextChanged += new EventHandler(this.f4KaHXxF6d);
            this.yk9mMNOGVg.AutoSize = true;
            this.yk9mMNOGVg.Location = new Point(8, 0x7c);
            this.yk9mMNOGVg.Name = "lblLeftMargin";
            this.yk9mMNOGVg.Size = new Size(0x41, 13);
            this.yk9mMNOGVg.TabIndex = 0;
            this.yk9mMNOGVg.Text = "Left margin:";
            this.TCKmiQJLRN.Location = new Point(0xa8, 120);
            this.TCKmiQJLRN.Name = "tbLeftMargin";
            this.TCKmiQJLRN.Size = new Size(0x54, 20);
            this.TCKmiQJLRN.TabIndex = 1;
            this.TCKmiQJLRN.TextChanged += new EventHandler(this.LiPaxT1iH7);
            this.WlCmSxZB91.AutoSize = true;
            this.WlCmSxZB91.Location = new Point(8, 0x94);
            this.WlCmSxZB91.Name = "lblTopMargin";
            this.WlCmSxZB91.Size = new Size(0x40, 13);
            this.WlCmSxZB91.TabIndex = 0;
            this.WlCmSxZB91.Text = "Top margin:";
            this.tB6m7YDKNP.Location = new Point(0xa8, 0x90);
            this.tB6m7YDKNP.Name = "tbTopMargin";
            this.tB6m7YDKNP.Size = new Size(0x54, 20);
            this.tB6m7YDKNP.TabIndex = 1;
            this.tB6m7YDKNP.TextChanged += new EventHandler(this.LiPaxT1iH7);
            this.z1Cm4cerFU.Controls.Add(this.USHmNENUgb);
            this.z1Cm4cerFU.Controls.Add(this.ou5mvKnNsU);
            this.z1Cm4cerFU.Controls.Add(this.IGfm58lrQc);
            this.z1Cm4cerFU.Controls.Add(this.niSazf1P3x);
            this.z1Cm4cerFU.Controls.Add(this.ST0mnGPnBb);
            this.z1Cm4cerFU.Controls.Add(this.e2qmX57sI1);
            this.z1Cm4cerFU.Controls.Add(this.yk9mMNOGVg);
            this.z1Cm4cerFU.Controls.Add(this.TCKmiQJLRN);
            this.z1Cm4cerFU.Controls.Add(this.WlCmSxZB91);
            this.z1Cm4cerFU.Controls.Add(this.tB6m7YDKNP);
            this.z1Cm4cerFU.Location = new Point(8, 40);
            this.z1Cm4cerFU.Name = "gbPaper";
            this.z1Cm4cerFU.Size = new Size(0x108, 0xb0);
            this.z1Cm4cerFU.TabIndex = 2;
            this.z1Cm4cerFU.TabStop = false;
            this.z1Cm4cerFU.Text = "Paper";
            this.USHmNENUgb.AutoSize = true;
            this.USHmNENUgb.Location = new Point(12, 0x30);
            this.USHmNENUgb.Name = "cbLandscape";
            this.USHmNENUgb.Size = new Size(0x4d, 0x11);
            this.USHmNENUgb.TabIndex = 4;
            this.USHmNENUgb.Text = "Landscape";
            this.USHmNENUgb.UseVisualStyleBackColor = true;
            this.USHmNENUgb.CheckedChanged += new EventHandler(this.d6iaPn8YKJ);
            this.ou5mvKnNsU.DropDownStyle = ComboBoxStyle.DropDownList;
            this.ou5mvKnNsU.FormattingEnabled = true;
            this.ou5mvKnNsU.Location = new Point(12, 20);
            this.ou5mvKnNsU.Name = "cbxPaper";
            this.ou5mvKnNsU.Size = new Size(240, 0x15);
            this.ou5mvKnNsU.TabIndex = 3;
            this.ou5mvKnNsU.SelectedIndexChanged += new EventHandler(this.vqra0u0cFo);
            this.X1bm13MqjQ.Controls.Add(this.AV2mOlbWL4);
            this.X1bm13MqjQ.Location = new Point(280, 40);
            this.X1bm13MqjQ.Name = "gbSample";
            this.X1bm13MqjQ.Size = new Size(0xfc, 0x160);
            this.X1bm13MqjQ.TabIndex = 3;
            this.X1bm13MqjQ.TabStop = false;
            this.X1bm13MqjQ.Text = "Sample";
            this.AV2mOlbWL4.BackColor = SystemColors.AppWorkspace;
            this.AV2mOlbWL4.oARIV5pc5MC = true;
            this.AV2mOlbWL4.Location = new Point(12, 20);
            this.AV2mOlbWL4.Name = "rcSample";
            this.AV2mOlbWL4.Size = new Size(0xe4, 320);
            this.AV2mOlbWL4.TabIndex = 0;
            this.AV2mOlbWL4.Text = "sampleReportControl1";
            this.kqSmLG97f2.AutoSize = true;
            this.kqSmLG97f2.ForeColor = Color.Red;
            this.kqSmLG97f2.Location = new Point(8, 0x194);
            this.kqSmLG97f2.Name = "lblWarning";
            this.kqSmLG97f2.Size = new Size(0x95, 13);
            this.kqSmLG97f2.TabIndex = 4;
            this.kqSmLG97f2.Text = "Labels do not fit on the page!";
            this.mHPmTalXW2.AutoSize = true;
            this.mHPmTalXW2.Location = new Point(12, 0x10);
            this.mHPmTalXW2.Name = "lblName";
            this.mHPmTalXW2.Size = new Size(0x26, 13);
            this.mHPmTalXW2.TabIndex = 5;
            this.mHPmTalXW2.Text = "Name:";
            this.McTmsQ6Kms.Location = new Point(0x60, 12);
            this.McTmsQ6Kms.Name = "tbName";
            this.McTmsQ6Kms.Size = new Size(0x1b4, 20);
            this.McTmsQ6Kms.TabIndex = 6;
            this.McTmsQ6Kms.TextChanged += new EventHandler(this.LiPaxT1iH7);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(540, 0x1b6);
            base.Controls.Add(this.McTmsQ6Kms);
            base.Controls.Add(this.mHPmTalXW2);
            base.Controls.Add(this.kqSmLG97f2);
            base.Controls.Add(this.X1bm13MqjQ);
            base.Controls.Add(this.z1Cm4cerFU);
            base.Controls.Add(this.mujaJ7heQo);
            base.Name = "CustomLabelForm";
            this.Text = "Custom Label";
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.mujaJ7heQo, 0);
            base.Controls.SetChildIndex(this.z1Cm4cerFU, 0);
            base.Controls.SetChildIndex(this.X1bm13MqjQ, 0);
            base.Controls.SetChildIndex(this.kqSmLG97f2, 0);
            base.Controls.SetChildIndex(this.mHPmTalXW2, 0);
            base.Controls.SetChildIndex(this.McTmsQ6Kms, 0);
            this.mujaJ7heQo.ResumeLayout(false);
            this.mujaJ7heQo.PerformLayout();
            this.FD3mZ3LiOe.EndInit();
            this.XdCmIValBQ.EndInit();
            this.z1Cm4cerFU.ResumeLayout(false);
            this.z1Cm4cerFU.PerformLayout();
            this.X1bm13MqjQ.ResumeLayout(false);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QL9amxttVf()
        {
            float num = this.JE3aKIY85r(this.IGfm58lrQc.Text);
            float num2 = this.JE3aKIY85r(this.e2qmX57sI1.Text);
            float num3 = this.JE3aKIY85r(this.TCKmiQJLRN.Text);
            float num4 = this.JE3aKIY85r(this.tB6m7YDKNP.Text);
            float num5 = this.JE3aKIY85r(this.ylpmkwocIh.Text);
            float num6 = this.JE3aKIY85r(this.wqgmA6QI7J.Text);
            int num7 = (int) this.XdCmIValBQ.Value;
            int num8 = (int) this.FD3mZ3LiOe.Value;
            float num9 = this.JE3aKIY85r(this.xFCmpLWcCR.Text);
            float num10 = this.JE3aKIY85r(this.wSGmVfX4Vx.Text);
            this.tesaBOYoop.Name = "";
            this.tesaBOYoop.Text = "";
            this.tesaBOYoop.SetProp("Name", Converter.ToXml(this.McTmsQ6Kms.Text));
            this.tesaBOYoop.SetProp("Width", this.TBiaaA5LJ0(num5));
            this.tesaBOYoop.SetProp("Height", this.TBiaaA5LJ0(num6));
            this.tesaBOYoop.SetProp("PaperWidth", this.TBiaaA5LJ0(num));
            this.tesaBOYoop.SetProp("PaperHeight", this.TBiaaA5LJ0(num2));
            if (this.USHmNENUgb.Checked)
            {
                this.tesaBOYoop.SetProp("Landscape", "true");
            }
            this.tesaBOYoop.SetProp("LeftMargin", this.TBiaaA5LJ0(num3));
            this.tesaBOYoop.SetProp("TopMargin", this.TBiaaA5LJ0(num4));
            this.tesaBOYoop.SetProp("Rows", num7.ToString());
            this.tesaBOYoop.SetProp("Columns", num8.ToString());
            this.tesaBOYoop.SetProp("RowGap", this.TBiaaA5LJ0(num9));
            this.tesaBOYoop.SetProp("ColumnGap", this.TBiaaA5LJ0(num10));
            ReportPage page = this.gUTauiPCil.Pages[0] as ReportPage;
            page.Clear();
            page.Landscape = this.USHmNENUgb.Checked;
            page.PaperWidth = num * 25.4f;
            page.PaperHeight = num2 * 25.4f;
            page.LeftMargin = num3 * 25.4f;
            page.TopMargin = num4 * 25.4f;
            DataBand band = new DataBand {
                Parent = page
            };
            bool flag = true;
            int num11 = 0;
            while (num11 < num8)
            {
                int num12 = 0;
                while (true)
                {
                    if (num12 >= num7)
                    {
                        num11++;
                        break;
                    }
                    ShapeObject obj2 = new ShapeObject {
                        Parent = band,
                        Shape = ShapeKind.RoundRectangle,
                        Border = { Color = Color.Gray },
                        Bounds = new RectangleF((num11 * (num5 + num10)) * 96f, (num12 * (num6 + num9)) * 96f, num5 * 96f, num6 * 96f)
                    };
                    if (((obj2.Right / Units.Millimeters) > ((page.PaperWidth - page.LeftMargin) + 0.1f)) || ((obj2.Bottom / Units.Millimeters) > ((page.PaperHeight - page.TopMargin) + 0.1f)))
                    {
                        (obj2.Fill as SolidFill).Color = Color.Red;
                        flag = false;
                    }
                    num12++;
                }
            }
            this.AV2mOlbWL4.Report = this.gUTauiPCil;
            this.kqSmLG97f2.Visible = !flag;
            base.btnOk.Enabled = flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string TBiaaA5LJ0(float  ) => 
            Converter.ToString(Math.Round((double)  , 3));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void uJVafm7Sus(string  )
        {
            this.tesaBOYoop = new XmlItem();
            this.fDfayxHsHj = new PrinterSettings();
            this.gUTauiPCil = new Report();
            this.gUTauiPCil.Pages.Add(new ReportPage());
            this.gUTauiPCil.SmoothGraphics = true;
            this.McTmsQ6Kms.Text =  ;
            PaperSize paperSize = this.fDfayxHsHj.DefaultPageSettings.PaperSize;
            this.ou5mvKnNsU.Items.Add(Res.Get("Forms,PageSetup,Custom"));
            foreach (PaperSize size2 in this.fDfayxHsHj.PaperSizes)
            {
                this.ou5mvKnNsU.Items.Add(size2.PaperName);
                if (size2.PaperName == paperSize.PaperName)
                {
                    this.ou5mvKnNsU.SelectedIndex = this.ou5mvKnNsU.Items.Count - 1;
                }
            }
            this.TCKmiQJLRN.Text = this.ONfaqV7sJD(0f);
            this.tB6m7YDKNP.Text = this.ONfaqV7sJD(0f);
            this.ylpmkwocIh.Text = this.ONfaqV7sJD(((((float) paperSize.Width) / 100f) * 25.4f) / 2f);
            this.wqgmA6QI7J.Text = this.ONfaqV7sJD(((((float) paperSize.Height) / 100f) * 25.4f) / 2f);
            this.XdCmIValBQ.Value = 2M;
            this.FD3mZ3LiOe.Value = 2M;
            this.xFCmpLWcCR.Text = this.ONfaqV7sJD(0f);
            this.wSGmVfX4Vx.Text = this.ONfaqV7sJD(0f);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vqra0u0cFo(object  , EventArgs  )
        {
            if (!this.ApWaraWeRP)
            {
                foreach (PaperSize size in this.fDfayxHsHj.PaperSizes)
                {
                    if (size.PaperName == ((string) this.ou5mvKnNsU.SelectedItem))
                    {
                        float num = (((float) size.Width) / 100f) * 25.4f;
                        float num2 = (((float) size.Height) / 100f) * 25.4f;
                        if (size.Kind == PaperKind.A4)
                        {
                            num = 210f;
                            num2 = 297f;
                        }
                        if (this.USHmNENUgb.Checked)
                        {
                            num = num2;
                            num2 = num;
                        }
                        this.ApWaraWeRP = true;
                        this.IGfm58lrQc.Text = this.ONfaqV7sJD(num);
                        this.e2qmX57sI1.Text = this.ONfaqV7sJD(num2);
                        this.ApWaraWeRP = false;
                        break;
                    }
                }
                this.QL9amxttVf();
            }
        }
    }
}

