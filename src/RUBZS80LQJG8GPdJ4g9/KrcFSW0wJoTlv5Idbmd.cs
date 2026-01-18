namespace RUBZS80LQJG8GPdJ4g9
{
    using FastReport;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using U2Us3faFSM1Q21s8Ouf;

    internal class KrcFSW0wJoTlv5Idbmd : BaseDialogForm
    {
        private IContainer JIA2dZW0MT2;
        private Label npO2d25GY4p;
        private Label K5n2dIhfXr4;
        private ComboBox d172dgx9KFA;
        private CheckBox Flb2dVY6v8W;
        private TrackBar Mxh2doI5dG1;
        private Label aPv2dpoKHCx;
        private ComboBox urh2dY8DTwO;
        private Label rHH2dAbcw5m;
        private ComboBox dn42dlVE7jw;
        private GroupBox BtZ2dkq10C3;
        private CheckBox BV52d86aeE4;
        private CheckBox yHO2d5ZY1Qa;
        private CheckBox JLh2dnxL8wD;
        private Panel QRD2dX8kDUt;
        private TabControl GOE2dMHrg63;
        private TabPage CFq2difSlaH;
        private TabPage JmN2dSs5bFv;
        private ToolStrip Yjc2d7nrEFx;
        private ToolStrip QG52d4WG70N;
        private ToolStripButton aK62d12JBym;
        private ToolStripButton WX82dOMPedk;
        private ToolStripButton o9H2dvh6yF8;
        private ToolStripButton hJr2dNXpsIZ;
        private FastReport.Watermark RTo2dL3qC8p;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public KrcFSW0wJoTlv5Idbmd()
        {
            this.Jfh2QDcXOpt();
            this.Localize();
            object[] parameters = new object[] { ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true };
            typeof(Panel).GetMethod("SetStyle", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(this.QRD2dX8kDUt, parameters);
            this.h7L2QqHrWNF();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.JIA2dZW0MT2 != null))
            {
                this.JIA2dZW0MT2.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void edZ2QywJ2Xl(object  , PaintEventArgs  )
        {
            Graphics g =  .Graphics;
            g.FillRectangle(SystemBrushes.Window, this.QRD2dX8kDUt.DisplayRectangle);
            RectangleF ef = new RectangleF(0f, 0f, (float) (this.QRD2dX8kDUt.Width * 4), (float) (this.QRD2dX8kDUt.Height * 4));
            FRPaintEventArgs args = new FRPaintEventArgs(g, 0.25f, 0.25f, new GraphicCache());
            if (this.Watermark.Enabled)
            {
                if (!this.Watermark.ShowImageOnTop)
                {
                    this.Watermark.qwX22fd3AV9(args, ef, null, false);
                }
                if (!this.Watermark.ShowTextOnTop)
                {
                    this.Watermark.dOR22QY6Opw(args, ef, null, false);
                }
                if (this.Watermark.ShowImageOnTop)
                {
                    this.Watermark.qwX22fd3AV9(args, ef, null, false);
                }
                if (this.Watermark.ShowTextOnTop)
                {
                    this.Watermark.dOR22QY6Opw(args, ef, null, false);
                }
            }
            using (Pen pen = new Pen(Color.FromArgb(0x7f, 0x9d, 0xb9)))
            {
                g.DrawRectangle(pen, 0, 0, this.QRD2dX8kDUt.Width - 1, this.QRD2dX8kDUt.Height - 1);
            }
            args.Cache.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GSl2QfyQmyr(object  , EventArgs  )
        {
            this.Watermark.ImageSize = (WatermarkImageSize) this.urh2dY8DTwO.SelectedIndex;
            this.mMB2QBrSgoB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void h7L2QqHrWNF()
        {
            ProfessionalColorTable professionalColorTable = new ProfessionalColorTable {
                UseSystemColors = true
            };
            ToolStripRenderer renderer = new ToolStripProfessionalRenderer(professionalColorTable);
            this.Yjc2d7nrEFx.Renderer = renderer;
            this.QG52d4WG70N.Renderer = renderer;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Hem2QxbiINK(object  , EventArgs  )
        {
            this.Watermark.Image = null;
            this.mMB2QBrSgoB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iyH2QdxIoIW(object  , EventArgs  )
        {
            this.Watermark.ShowTextOnTop = this.yHO2d5ZY1Qa.Checked;
            this.mMB2QBrSgoB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void j4P2QPOtSAC(object  , EventArgs  )
        {
            using (z7A8E2aao4X1kZcjLSv sv = new z7A8E2aao4X1kZcjLSv())
            {
                sv.Fill = this.Watermark.TextFill;
                if (sv.ShowDialog() == DialogResult.OK)
                {
                    this.Watermark.TextFill = sv.Fill;
                    this.mMB2QBrSgoB();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Jfh2QDcXOpt()
        {
            ComponentResourceManager manager = new ComponentResourceManager(typeof(KrcFSW0wJoTlv5Idbmd));
            this.dn42dlVE7jw = new ComboBox();
            this.d172dgx9KFA = new ComboBox();
            this.npO2d25GY4p = new Label();
            this.K5n2dIhfXr4 = new Label();
            this.Flb2dVY6v8W = new CheckBox();
            this.Mxh2doI5dG1 = new TrackBar();
            this.aPv2dpoKHCx = new Label();
            this.urh2dY8DTwO = new ComboBox();
            this.rHH2dAbcw5m = new Label();
            this.BtZ2dkq10C3 = new GroupBox();
            this.BV52d86aeE4 = new CheckBox();
            this.yHO2d5ZY1Qa = new CheckBox();
            this.QRD2dX8kDUt = new Panel();
            this.JLh2dnxL8wD = new CheckBox();
            this.GOE2dMHrg63 = new TabControl();
            this.CFq2difSlaH = new TabPage();
            this.QG52d4WG70N = new ToolStrip();
            this.aK62d12JBym = new ToolStripButton();
            this.WX82dOMPedk = new ToolStripButton();
            this.JmN2dSs5bFv = new TabPage();
            this.Yjc2d7nrEFx = new ToolStrip();
            this.o9H2dvh6yF8 = new ToolStripButton();
            this.hJr2dNXpsIZ = new ToolStripButton();
            this.Mxh2doI5dG1.BeginInit();
            this.BtZ2dkq10C3.SuspendLayout();
            this.GOE2dMHrg63.SuspendLayout();
            this.CFq2difSlaH.SuspendLayout();
            this.QG52d4WG70N.SuspendLayout();
            this.JmN2dSs5bFv.SuspendLayout();
            this.Yjc2d7nrEFx.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x11c, 0x15c);
            base.btnCancel.Location = new Point(0x16c, 0x15c);
            this.dn42dlVE7jw.DropDownStyle = ComboBoxStyle.DropDownList;
            this.dn42dlVE7jw.FormattingEnabled = true;
            this.dn42dlVE7jw.Location = new Point(0x5c, 80);
            this.dn42dlVE7jw.Name = "cbxRotation";
            this.dn42dlVE7jw.Size = new Size(0x84, 0x15);
            this.dn42dlVE7jw.TabIndex = 6;
            this.dn42dlVE7jw.SelectedIndexChanged += new EventHandler(this.N862QmSTNa1);
            this.d172dgx9KFA.FormattingEnabled = true;
            this.d172dgx9KFA.Location = new Point(0x5c, 0x34);
            this.d172dgx9KFA.Name = "cbxText";
            this.d172dgx9KFA.Size = new Size(0x84, 0x15);
            this.d172dgx9KFA.TabIndex = 6;
            this.d172dgx9KFA.TextChanged += new EventHandler(this.TGp2QalZ6ox);
            this.npO2d25GY4p.AutoSize = true;
            this.npO2d25GY4p.Location = new Point(12, 0x54);
            this.npO2d25GY4p.Name = "lblRotation";
            this.npO2d25GY4p.Size = new Size(0x30, 13);
            this.npO2d25GY4p.TabIndex = 4;
            this.npO2d25GY4p.Text = "Rotation";
            this.K5n2dIhfXr4.AutoSize = true;
            this.K5n2dIhfXr4.Location = new Point(12, 0x38);
            this.K5n2dIhfXr4.Name = "lblText";
            this.K5n2dIhfXr4.Size = new Size(0x1d, 13);
            this.K5n2dIhfXr4.TabIndex = 0;
            this.K5n2dIhfXr4.Text = "Text";
            this.Flb2dVY6v8W.AutoSize = true;
            this.Flb2dVY6v8W.Location = new Point(8, 8);
            this.Flb2dVY6v8W.Name = "cbEnabled";
            this.Flb2dVY6v8W.Size = new Size(0x40, 0x11);
            this.Flb2dVY6v8W.TabIndex = 2;
            this.Flb2dVY6v8W.Text = "Enabled";
            this.Flb2dVY6v8W.UseVisualStyleBackColor = true;
            this.Flb2dVY6v8W.CheckedChanged += new EventHandler(this.p022QKOfjYt);
            this.Mxh2doI5dG1.AutoSize = false;
            this.Mxh2doI5dG1.BackColor = SystemColors.Window;
            this.Mxh2doI5dG1.Location = new Point(4, 0x68);
            this.Mxh2doI5dG1.Maximum = 100;
            this.Mxh2doI5dG1.Name = "trbTransparency";
            this.Mxh2doI5dG1.Size = new Size(0xe4, 0x20);
            this.Mxh2doI5dG1.TabIndex = 5;
            this.Mxh2doI5dG1.TickFrequency = 10;
            this.Mxh2doI5dG1.ValueChanged += new EventHandler(this.QXM2QQNPST4);
            this.aPv2dpoKHCx.AutoSize = true;
            this.aPv2dpoKHCx.Location = new Point(12, 0x54);
            this.aPv2dpoKHCx.Name = "lblTransparency";
            this.aPv2dpoKHCx.Size = new Size(0x49, 13);
            this.aPv2dpoKHCx.TabIndex = 4;
            this.aPv2dpoKHCx.Text = "Transparency";
            this.urh2dY8DTwO.DropDownStyle = ComboBoxStyle.DropDownList;
            this.urh2dY8DTwO.FormattingEnabled = true;
            this.urh2dY8DTwO.Location = new Point(0x5c, 0x34);
            this.urh2dY8DTwO.Name = "cbxSize";
            this.urh2dY8DTwO.Size = new Size(0x84, 0x15);
            this.urh2dY8DTwO.TabIndex = 3;
            this.urh2dY8DTwO.SelectedIndexChanged += new EventHandler(this.GSl2QfyQmyr);
            this.rHH2dAbcw5m.AutoSize = true;
            this.rHH2dAbcw5m.Location = new Point(12, 0x38);
            this.rHH2dAbcw5m.Name = "lblSize";
            this.rHH2dAbcw5m.Size = new Size(0x1a, 13);
            this.rHH2dAbcw5m.TabIndex = 2;
            this.rHH2dAbcw5m.Text = "Size";
            this.BtZ2dkq10C3.BackColor = SystemColors.Window;
            this.BtZ2dkq10C3.Controls.Add(this.BV52d86aeE4);
            this.BtZ2dkq10C3.Controls.Add(this.yHO2d5ZY1Qa);
            this.BtZ2dkq10C3.Location = new Point(0x18, 0xee);
            this.BtZ2dkq10C3.Name = "gbZorder";
            this.BtZ2dkq10C3.Size = new Size(0xd4, 0x48);
            this.BtZ2dkq10C3.TabIndex = 4;
            this.BtZ2dkq10C3.TabStop = false;
            this.BtZ2dkq10C3.Text = "Z-Order";
            this.BV52d86aeE4.AutoSize = true;
            this.BV52d86aeE4.Location = new Point(12, 0x2c);
            this.BV52d86aeE4.Name = "cbPictureOnTop";
            this.BV52d86aeE4.Size = new Size(0x5d, 0x11);
            this.BV52d86aeE4.TabIndex = 1;
            this.BV52d86aeE4.Text = "Picture on top";
            this.BV52d86aeE4.UseVisualStyleBackColor = true;
            this.BV52d86aeE4.CheckedChanged += new EventHandler(this.jv22Q6VqlJf);
            this.yHO2d5ZY1Qa.AutoSize = true;
            this.yHO2d5ZY1Qa.Location = new Point(12, 20);
            this.yHO2d5ZY1Qa.Name = "cbTextOnTop";
            this.yHO2d5ZY1Qa.Size = new Size(0x52, 0x11);
            this.yHO2d5ZY1Qa.TabIndex = 0;
            this.yHO2d5ZY1Qa.Text = "Text on top";
            this.yHO2d5ZY1Qa.UseVisualStyleBackColor = true;
            this.yHO2d5ZY1Qa.CheckedChanged += new EventHandler(this.iyH2QdxIoIW);
            this.QRD2dX8kDUt.BackColor = SystemColors.Window;
            this.QRD2dX8kDUt.Location = new Point(0xfc, 0x48);
            this.QRD2dX8kDUt.Name = "panel1";
            this.QRD2dX8kDUt.Size = new Size(0xa8, 240);
            this.QRD2dX8kDUt.TabIndex = 0;
            this.QRD2dX8kDUt.Paint += new PaintEventHandler(this.edZ2QywJ2Xl);
            this.JLh2dnxL8wD.AutoSize = true;
            this.JLh2dnxL8wD.Location = new Point(8, 0x15c);
            this.JLh2dnxL8wD.Name = "cbApplyToAll";
            this.JLh2dnxL8wD.Size = new Size(0x6f, 0x11);
            this.JLh2dnxL8wD.TabIndex = 6;
            this.JLh2dnxL8wD.Text = "Apply to all pages";
            this.JLh2dnxL8wD.UseVisualStyleBackColor = true;
            this.GOE2dMHrg63.Controls.Add(this.CFq2difSlaH);
            this.GOE2dMHrg63.Controls.Add(this.JmN2dSs5bFv);
            this.GOE2dMHrg63.Location = new Point(8, 0x20);
            this.GOE2dMHrg63.Name = "tabControl1";
            this.GOE2dMHrg63.SelectedIndex = 0;
            this.GOE2dMHrg63.Size = new Size(0x1b0, 300);
            this.GOE2dMHrg63.TabIndex = 7;
            this.CFq2difSlaH.BackColor = SystemColors.Window;
            this.CFq2difSlaH.Controls.Add(this.QG52d4WG70N);
            this.CFq2difSlaH.Controls.Add(this.dn42dlVE7jw);
            this.CFq2difSlaH.Controls.Add(this.K5n2dIhfXr4);
            this.CFq2difSlaH.Controls.Add(this.npO2d25GY4p);
            this.CFq2difSlaH.Controls.Add(this.d172dgx9KFA);
            this.CFq2difSlaH.Location = new Point(4, 0x16);
            this.CFq2difSlaH.Name = "pgText";
            this.CFq2difSlaH.Padding = new Padding(3);
            this.CFq2difSlaH.Size = new Size(0x1a8, 0x112);
            this.CFq2difSlaH.TabIndex = 0;
            this.CFq2difSlaH.Text = "Text";
            this.QG52d4WG70N.AutoSize = false;
            this.QG52d4WG70N.Dock = DockStyle.None;
            this.QG52d4WG70N.GripStyle = ToolStripGripStyle.Hidden;
            ToolStripItem[] toolStripItems = new ToolStripItem[] { this.aK62d12JBym, this.WX82dOMPedk };
            this.QG52d4WG70N.Items.AddRange(toolStripItems);
            this.QG52d4WG70N.Location = new Point(12, 0x10);
            this.QG52d4WG70N.Name = "toolStrip2";
            this.QG52d4WG70N.Size = new Size(0xd4, 0x19);
            this.QG52d4WG70N.TabIndex = 7;
            this.QG52d4WG70N.Text = "toolStrip2";
            this.aK62d12JBym.Image = (Image) manager.GetObject("btnFont.Image");
            this.aK62d12JBym.ImageTransparentColor = Color.Magenta;
            this.aK62d12JBym.Name = "btnFont";
            this.aK62d12JBym.Size = new Size(0x31, 0x16);
            this.aK62d12JBym.Text = "Font";
            this.aK62d12JBym.Click += new EventHandler(this.kXk2Q061gNh);
            this.WX82dOMPedk.Image = (Image) manager.GetObject("btnColor.Image");
            this.WX82dOMPedk.ImageTransparentColor = Color.Magenta;
            this.WX82dOMPedk.Name = "btnColor";
            this.WX82dOMPedk.Size = new Size(0x34, 0x16);
            this.WX82dOMPedk.Text = "Color";
            this.WX82dOMPedk.Click += new EventHandler(this.j4P2QPOtSAC);
            this.JmN2dSs5bFv.BackColor = SystemColors.Window;
            this.JmN2dSs5bFv.Controls.Add(this.Yjc2d7nrEFx);
            this.JmN2dSs5bFv.Controls.Add(this.Mxh2doI5dG1);
            this.JmN2dSs5bFv.Controls.Add(this.aPv2dpoKHCx);
            this.JmN2dSs5bFv.Controls.Add(this.urh2dY8DTwO);
            this.JmN2dSs5bFv.Controls.Add(this.rHH2dAbcw5m);
            this.JmN2dSs5bFv.Location = new Point(4, 0x16);
            this.JmN2dSs5bFv.Name = "pgPicture";
            this.JmN2dSs5bFv.Padding = new Padding(3);
            this.JmN2dSs5bFv.Size = new Size(0x1a8, 0x112);
            this.JmN2dSs5bFv.TabIndex = 1;
            this.JmN2dSs5bFv.Text = "Picture";
            this.Yjc2d7nrEFx.AutoSize = false;
            this.Yjc2d7nrEFx.Dock = DockStyle.None;
            this.Yjc2d7nrEFx.GripStyle = ToolStripGripStyle.Hidden;
            ToolStripItem[] itemArray2 = new ToolStripItem[] { this.o9H2dvh6yF8, this.hJr2dNXpsIZ };
            this.Yjc2d7nrEFx.Items.AddRange(itemArray2);
            this.Yjc2d7nrEFx.Location = new Point(12, 0x10);
            this.Yjc2d7nrEFx.Name = "toolStrip1";
            this.Yjc2d7nrEFx.Size = new Size(0xd4, 0x19);
            this.Yjc2d7nrEFx.TabIndex = 6;
            this.Yjc2d7nrEFx.Text = "toolStrip1";
            this.o9H2dvh6yF8.Image = (Image) manager.GetObject("btnLoad.Image");
            this.o9H2dvh6yF8.ImageTransparentColor = Color.Magenta;
            this.o9H2dvh6yF8.Name = "btnLoad";
            this.o9H2dvh6yF8.Size = new Size(50, 0x16);
            this.o9H2dvh6yF8.Text = "Load";
            this.o9H2dvh6yF8.Click += new EventHandler(this.U1A2QHJWiqy);
            this.hJr2dNXpsIZ.Image = (Image) manager.GetObject("btnClear.Image");
            this.hJr2dNXpsIZ.ImageTransparentColor = Color.Magenta;
            this.hJr2dNXpsIZ.Name = "btnClear";
            this.hJr2dNXpsIZ.Size = new Size(0x34, 0x16);
            this.hJr2dNXpsIZ.Text = "Clear";
            this.hJr2dNXpsIZ.Click += new EventHandler(this.Hem2QxbiINK);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1bf, 0x17d);
            base.Controls.Add(this.BtZ2dkq10C3);
            base.Controls.Add(this.QRD2dX8kDUt);
            base.Controls.Add(this.GOE2dMHrg63);
            base.Controls.Add(this.JLh2dnxL8wD);
            base.Controls.Add(this.Flb2dVY6v8W);
            base.Name = "WatermarkEditorForm";
            this.Text = "Watermark";
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.Flb2dVY6v8W, 0);
            base.Controls.SetChildIndex(this.JLh2dnxL8wD, 0);
            base.Controls.SetChildIndex(this.GOE2dMHrg63, 0);
            base.Controls.SetChildIndex(this.QRD2dX8kDUt, 0);
            base.Controls.SetChildIndex(this.BtZ2dkq10C3, 0);
            this.Mxh2doI5dG1.EndInit();
            this.BtZ2dkq10C3.ResumeLayout(false);
            this.BtZ2dkq10C3.PerformLayout();
            this.GOE2dMHrg63.ResumeLayout(false);
            this.CFq2difSlaH.ResumeLayout(false);
            this.CFq2difSlaH.PerformLayout();
            this.QG52d4WG70N.ResumeLayout(false);
            this.QG52d4WG70N.PerformLayout();
            this.JmN2dSs5bFv.ResumeLayout(false);
            this.JmN2dSs5bFv.PerformLayout();
            this.Yjc2d7nrEFx.ResumeLayout(false);
            this.Yjc2d7nrEFx.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jv22Q6VqlJf(object  , EventArgs  )
        {
            this.Watermark.ShowImageOnTop = this.BV52d86aeE4.Checked;
            this.mMB2QBrSgoB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void jv72QrqiJ4Z()
        {
            this.JLh2dnxL8wD.Visible = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kXk2Q061gNh(object  , EventArgs  )
        {
            using (FontDialog dialog = new FontDialog())
            {
                dialog.Font = this.Watermark.Font;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.Watermark.Font = dialog.Font;
                    this.mMB2QBrSgoB();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,WatermarkEditor");
            this.Text = res.Get("");
            this.Flb2dVY6v8W.Text = res.Get("Enabled");
            this.CFq2difSlaH.Text = res.Get("Text");
            this.K5n2dIhfXr4.Text = res.Get("Text");
            this.d172dgx9KFA.Items.AddRange(res.Get("TextItems").Split(new char[] { ',' }));
            this.d172dgx9KFA.Items.Add("[COPYNAME#]");
            this.npO2d25GY4p.Text = res.Get("Rotation");
            string[] items = new string[] { res.Get("Horizontal"), res.Get("Vertical"), res.Get("ForwardDiagonal"), res.Get("BackwardDiagonal") };
            this.dn42dlVE7jw.Items.AddRange(items);
            this.aK62d12JBym.Text = res.Get("Font");
            this.WX82dOMPedk.Text = res.Get("Color");
            this.JmN2dSs5bFv.Text = res.Get("Picture");
            this.o9H2dvh6yF8.Text = res.Get("Load");
            this.hJr2dNXpsIZ.Text = res.Get("Clear");
            this.rHH2dAbcw5m.Text = res.Get("Size");
            string[] strArray2 = new string[] { res.Get("Normal"), res.Get("Center"), res.Get("Stretch"), res.Get("Zoom"), res.Get("Tile") };
            this.urh2dY8DTwO.Items.AddRange(strArray2);
            this.aPv2dpoKHCx.Text = res.Get("Transparency");
            this.BtZ2dkq10C3.Text = res.Get("Zorder");
            this.yHO2d5ZY1Qa.Text = res.Get("TextOnTop");
            this.BV52d86aeE4.Text = res.Get("PictureOnTop");
            this.JLh2dnxL8wD.Text = res.Get("ApplyToAll");
            this.aK62d12JBym.Image = Res.GetImage(0x3b);
            this.WX82dOMPedk.Image = Res.GetImage(0x17);
            this.o9H2dvh6yF8.Image = Res.GetImage(1);
            this.hJr2dNXpsIZ.Image = Res.GetImage(0x33);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lp32QuhDInY()
        {
            this.Flb2dVY6v8W.Checked = this.Watermark.Enabled;
            this.p022QKOfjYt(this, EventArgs.Empty);
            this.d172dgx9KFA.Text = this.Watermark.Text;
            this.dn42dlVE7jw.SelectedIndex = (int) this.Watermark.TextRotation;
            this.urh2dY8DTwO.SelectedIndex = (int) this.Watermark.ImageSize;
            this.Mxh2doI5dG1.Value = (int) (this.Watermark.ImageTransparency * 100f);
            this.yHO2d5ZY1Qa.Checked = this.Watermark.ShowTextOnTop;
            this.BV52d86aeE4.Checked = this.Watermark.ShowImageOnTop;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mMB2QBrSgoB()
        {
            this.QRD2dX8kDUt.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void N862QmSTNa1(object  , EventArgs  )
        {
            this.Watermark.TextRotation = (WatermarkTextRotation) this.dn42dlVE7jw.SelectedIndex;
            this.mMB2QBrSgoB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void p022QKOfjYt(object  , EventArgs  )
        {
            bool flag = this.Flb2dVY6v8W.Checked;
            this.GOE2dMHrg63.Enabled = flag;
            this.BtZ2dkq10C3.Enabled = flag;
            this.Watermark.Enabled = flag;
            this.mMB2QBrSgoB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QXM2QQNPST4(object  , EventArgs  )
        {
            this.Watermark.ImageTransparency = ((float) this.Mxh2doI5dG1.Value) / 100f;
            this.mMB2QBrSgoB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TGp2QalZ6ox(object  , EventArgs  )
        {
            this.Watermark.Text = this.d172dgx9KFA.Text;
            this.mMB2QBrSgoB();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void U1A2QHJWiqy(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Images");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        this.Watermark.Image = Image.FromFile(dialog.FileName);
                    }
                    catch (Exception exception)
                    {
                        this.Watermark.Image = null;
                        Dyta3Wx934djXSeCRgt.trRSE409WX(exception.Message);
                    }
                    this.mMB2QBrSgoB();
                }
            }
        }

        public FastReport.Watermark Watermark
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RTo2dL3qC8p;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.RTo2dL3qC8p = value.Clone();
                this.lp32QuhDInY();
            }
        }

        public bool ApplyToAll =>
            this.JLh2dnxL8wD.Checked;
    }
}

