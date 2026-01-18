namespace NAUuupxiLAlwhTJUTdm
{
    using FastReport;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using OPY2nPJf5U9Ht5vxIXu;
    using QOImPG2qJOUuAZbmB0;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using U2Us3faFSM1Q21s8Ouf;

    internal class OEYODuxUbGVtID3FmFb : BaseDialogForm
    {
        private IContainer rsl1xIGtDA;
        private GroupBox AjU1fogFxC;
        private Panel cDV1QZZ11K;
        private Button L8x1d64kwT;
        private Button pV316lA7lv;
        private Button w0k1BgGO7s;
        private Button vGV1ygK3tD;
        private GroupBox DQR1ua5HF6;
        private ListView uo91rb9C6X;
        private Button NIs1c3kWww;
        private Button Mqb1J7jyTY;
        private Button fNo1z07jf9;
        private Button GnFOZ5j1GC;
        private Button MlKO2w9gxa;
        private Button hADOI4Uyb0;
        private Button X55OgO2m1K;
        private CheckBox fgrOV23NNx;
        private CheckBox OnJOoMrQCy;
        private CheckBox qgQOp8UXyR;
        private CheckBox aIHOYo75qg;
        private Report XGpOAnLrQx;
        private StyleCollection E94OlfhFMG;
        private TextObject C84OkdpYp1;
        private Timer cOgO8cnH3F;
        private bool vQrO5754h0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public OEYODuxUbGVtID3FmFb(Report  )
        {
            this.XGpOAnLrQx =  ;
            this.C84OkdpYp1 = new TextObject();
            this.cOgO8cnH3F = new Timer();
            this.cOgO8cnH3F.Interval = 50;
            this.cOgO8cnH3F.Tick += new EventHandler(this.Vpw1tRYm6t);
            this.aNY1O1TJVs();
            this.uo91rb9C6X.SmallImageList = Res.GetImages();
            this.Localize();
            this.Styles = this.XGpOAnLrQx.Styles;
            this.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void A9K1FSEAPO(object  , EventArgs  )
        {
            if (this.xUg1mjujxp() != null)
            {
                using (DqhDBLftZcAcrBtYfp yfp = new DqhDBLftZcAcrBtYfp())
                {
                    yfp.Border = this.xUg1mjujxp().Border.Clone();
                    if (yfp.ShowDialog() == DialogResult.OK)
                    {
                        foreach (ListViewItem item in this.uo91rb9C6X.SelectedItems)
                        {
                            (item.Tag as Style).Border = yfp.Border.Clone();
                        }
                        this.RkC1NSKhOY();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aNY1O1TJVs()
        {
            this.AjU1fogFxC = new GroupBox();
            this.cDV1QZZ11K = new Panel();
            this.L8x1d64kwT = new Button();
            this.pV316lA7lv = new Button();
            this.w0k1BgGO7s = new Button();
            this.vGV1ygK3tD = new Button();
            this.DQR1ua5HF6 = new GroupBox();
            this.NIs1c3kWww = new Button();
            this.Mqb1J7jyTY = new Button();
            this.fNo1z07jf9 = new Button();
            this.GnFOZ5j1GC = new Button();
            this.MlKO2w9gxa = new Button();
            this.hADOI4Uyb0 = new Button();
            this.X55OgO2m1K = new Button();
            this.uo91rb9C6X = new ListView();
            this.qgQOp8UXyR = new CheckBox();
            this.OnJOoMrQCy = new CheckBox();
            this.fgrOV23NNx = new CheckBox();
            this.aIHOYo75qg = new CheckBox();
            this.AjU1fogFxC.SuspendLayout();
            this.DQR1ua5HF6.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x138, 0x108);
            base.btnCancel.Location = new Point(0x188, 0x108);
            this.AjU1fogFxC.Controls.Add(this.aIHOYo75qg);
            this.AjU1fogFxC.Controls.Add(this.fgrOV23NNx);
            this.AjU1fogFxC.Controls.Add(this.OnJOoMrQCy);
            this.AjU1fogFxC.Controls.Add(this.qgQOp8UXyR);
            this.AjU1fogFxC.Controls.Add(this.cDV1QZZ11K);
            this.AjU1fogFxC.Controls.Add(this.L8x1d64kwT);
            this.AjU1fogFxC.Controls.Add(this.pV316lA7lv);
            this.AjU1fogFxC.Controls.Add(this.w0k1BgGO7s);
            this.AjU1fogFxC.Controls.Add(this.vGV1ygK3tD);
            this.AjU1fogFxC.Location = new Point(300, 4);
            this.AjU1fogFxC.Name = "gbSettings";
            this.AjU1fogFxC.Size = new Size(0xa8, 250);
            this.AjU1fogFxC.TabIndex = 3;
            this.AjU1fogFxC.TabStop = false;
            this.AjU1fogFxC.Text = "Style settings";
            this.cDV1QZZ11K.BackColor = SystemColors.Control;
            this.cDV1QZZ11K.Location = new Point(12, 0xa8);
            this.cDV1QZZ11K.Name = "pnSample";
            this.cDV1QZZ11K.Size = new Size(0x90, 0x44);
            this.cDV1QZZ11K.TabIndex = 0;
            this.cDV1QZZ11K.Paint += new PaintEventHandler(this.nio1v1aR04);
            this.L8x1d64kwT.ImageAlign = ContentAlignment.MiddleLeft;
            this.L8x1d64kwT.Location = new Point(0x24, 0x68);
            this.L8x1d64kwT.Name = "btnTextColor";
            this.L8x1d64kwT.Size = new Size(120, 0x17);
            this.L8x1d64kwT.TabIndex = 3;
            this.L8x1d64kwT.Text = "Text color";
            this.L8x1d64kwT.TextAlign = ContentAlignment.MiddleLeft;
            this.L8x1d64kwT.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.L8x1d64kwT.UseVisualStyleBackColor = true;
            this.L8x1d64kwT.Click += new EventHandler(this.mTu1KeDXSY);
            this.pV316lA7lv.ImageAlign = ContentAlignment.MiddleLeft;
            this.pV316lA7lv.Location = new Point(0x24, 0x4c);
            this.pV316lA7lv.Name = "btnFont";
            this.pV316lA7lv.Size = new Size(120, 0x17);
            this.pV316lA7lv.TabIndex = 2;
            this.pV316lA7lv.Text = "Font";
            this.pV316lA7lv.TextAlign = ContentAlignment.MiddleLeft;
            this.pV316lA7lv.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.pV316lA7lv.UseVisualStyleBackColor = true;
            this.pV316lA7lv.Click += new EventHandler(this.mFk1qd5Hrp);
            this.w0k1BgGO7s.ImageAlign = ContentAlignment.MiddleLeft;
            this.w0k1BgGO7s.Location = new Point(0x24, 0x30);
            this.w0k1BgGO7s.Name = "btnFill";
            this.w0k1BgGO7s.Size = new Size(120, 0x17);
            this.w0k1BgGO7s.TabIndex = 1;
            this.w0k1BgGO7s.Text = "Fill";
            this.w0k1BgGO7s.TextAlign = ContentAlignment.MiddleLeft;
            this.w0k1BgGO7s.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.w0k1BgGO7s.UseVisualStyleBackColor = true;
            this.w0k1BgGO7s.Click += new EventHandler(this.muM1DoMP5y);
            this.vGV1ygK3tD.ImageAlign = ContentAlignment.MiddleLeft;
            this.vGV1ygK3tD.Location = new Point(0x24, 20);
            this.vGV1ygK3tD.Name = "btnBorder";
            this.vGV1ygK3tD.Size = new Size(120, 0x17);
            this.vGV1ygK3tD.TabIndex = 0;
            this.vGV1ygK3tD.Text = "Border";
            this.vGV1ygK3tD.TextAlign = ContentAlignment.MiddleLeft;
            this.vGV1ygK3tD.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.vGV1ygK3tD.UseVisualStyleBackColor = true;
            this.vGV1ygK3tD.Click += new EventHandler(this.A9K1FSEAPO);
            this.DQR1ua5HF6.Controls.Add(this.NIs1c3kWww);
            this.DQR1ua5HF6.Controls.Add(this.Mqb1J7jyTY);
            this.DQR1ua5HF6.Controls.Add(this.fNo1z07jf9);
            this.DQR1ua5HF6.Controls.Add(this.GnFOZ5j1GC);
            this.DQR1ua5HF6.Controls.Add(this.MlKO2w9gxa);
            this.DQR1ua5HF6.Controls.Add(this.hADOI4Uyb0);
            this.DQR1ua5HF6.Controls.Add(this.X55OgO2m1K);
            this.DQR1ua5HF6.Controls.Add(this.uo91rb9C6X);
            this.DQR1ua5HF6.Location = new Point(8, 4);
            this.DQR1ua5HF6.Name = "gbStyles";
            this.DQR1ua5HF6.Size = new Size(0x11c, 250);
            this.DQR1ua5HF6.TabIndex = 5;
            this.DQR1ua5HF6.TabStop = false;
            this.DQR1ua5HF6.Text = "Styles";
            this.NIs1c3kWww.Location = new Point(180, 0x90);
            this.NIs1c3kWww.Name = "btnDown";
            this.NIs1c3kWww.Size = new Size(0x17, 0x17);
            this.NIs1c3kWww.TabIndex = 14;
            this.NIs1c3kWww.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.NIs1c3kWww.UseVisualStyleBackColor = true;
            this.NIs1c3kWww.Click += new EventHandler(this.Wm11GTujSK);
            this.Mqb1J7jyTY.Location = new Point(180, 0x74);
            this.Mqb1J7jyTY.Name = "btnUp";
            this.Mqb1J7jyTY.Size = new Size(0x17, 0x17);
            this.Mqb1J7jyTY.TabIndex = 13;
            this.Mqb1J7jyTY.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.Mqb1J7jyTY.UseVisualStyleBackColor = true;
            this.Mqb1J7jyTY.Click += new EventHandler(this.jxF19F1bGk);
            this.fNo1z07jf9.ImageAlign = ContentAlignment.MiddleLeft;
            this.fNo1z07jf9.Location = new Point(180, 0xd5);
            this.fNo1z07jf9.Name = "btnSave";
            this.fNo1z07jf9.Size = new Size(0x5c, 0x17);
            this.fNo1z07jf9.TabIndex = 12;
            this.fNo1z07jf9.Text = "Save...";
            this.fNo1z07jf9.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.fNo1z07jf9.UseVisualStyleBackColor = true;
            this.fNo1z07jf9.Click += new EventHandler(this.pj61W33veE);
            this.GnFOZ5j1GC.ImageAlign = ContentAlignment.MiddleLeft;
            this.GnFOZ5j1GC.Location = new Point(180, 0xb8);
            this.GnFOZ5j1GC.Name = "btnLoad";
            this.GnFOZ5j1GC.Size = new Size(0x5c, 0x17);
            this.GnFOZ5j1GC.TabIndex = 11;
            this.GnFOZ5j1GC.Text = "Load...";
            this.GnFOZ5j1GC.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.GnFOZ5j1GC.UseVisualStyleBackColor = true;
            this.GnFOZ5j1GC.Click += new EventHandler(this.xAC13SfIZp);
            this.MlKO2w9gxa.ImageAlign = ContentAlignment.MiddleLeft;
            this.MlKO2w9gxa.Location = new Point(180, 0x4c);
            this.MlKO2w9gxa.Name = "btnEdit";
            this.MlKO2w9gxa.Size = new Size(0x5c, 0x17);
            this.MlKO2w9gxa.TabIndex = 10;
            this.MlKO2w9gxa.Text = "Edit";
            this.MlKO2w9gxa.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.MlKO2w9gxa.UseVisualStyleBackColor = true;
            this.MlKO2w9gxa.Click += new EventHandler(this.Hpe1Ei68Xa);
            this.hADOI4Uyb0.ImageAlign = ContentAlignment.MiddleLeft;
            this.hADOI4Uyb0.Location = new Point(180, 0x30);
            this.hADOI4Uyb0.Name = "btnDelete";
            this.hADOI4Uyb0.Size = new Size(0x5c, 0x17);
            this.hADOI4Uyb0.TabIndex = 9;
            this.hADOI4Uyb0.Text = "Delete";
            this.hADOI4Uyb0.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.hADOI4Uyb0.UseVisualStyleBackColor = true;
            this.hADOI4Uyb0.Click += new EventHandler(this.LJu1U20xPu);
            this.X55OgO2m1K.ImageAlign = ContentAlignment.MiddleLeft;
            this.X55OgO2m1K.Location = new Point(180, 20);
            this.X55OgO2m1K.Name = "btnAdd";
            this.X55OgO2m1K.Size = new Size(0x5c, 0x17);
            this.X55OgO2m1K.TabIndex = 8;
            this.X55OgO2m1K.Text = "Add";
            this.X55OgO2m1K.TextImageRelation = TextImageRelation.ImageBeforeText;
            this.X55OgO2m1K.UseVisualStyleBackColor = true;
            this.X55OgO2m1K.Click += new EventHandler(this.P411jV1D0i);
            this.uo91rb9C6X.HideSelection = false;
            this.uo91rb9C6X.LabelEdit = true;
            this.uo91rb9C6X.Location = new Point(12, 20);
            this.uo91rb9C6X.Name = "lvStyles";
            this.uo91rb9C6X.Size = new Size(0x9d, 0xd8);
            this.uo91rb9C6X.TabIndex = 0;
            this.uo91rb9C6X.UseCompatibleStateImageBehavior = false;
            this.uo91rb9C6X.View = View.List;
            this.uo91rb9C6X.AfterLabelEdit += new LabelEditEventHandler(this.y9Z1CTZ267);
            this.uo91rb9C6X.SelectedIndexChanged += new EventHandler(this.IVb1RRs2FQ);
            this.qgQOp8UXyR.AutoSize = true;
            this.qgQOp8UXyR.Location = new Point(12, 0x18);
            this.qgQOp8UXyR.Name = "cbApplyBorder";
            this.qgQOp8UXyR.Size = new Size(15, 14);
            this.qgQOp8UXyR.TabIndex = 4;
            this.qgQOp8UXyR.UseVisualStyleBackColor = true;
            this.qgQOp8UXyR.CheckedChanged += new EventHandler(this.B5G1e2GOk0);
            this.OnJOoMrQCy.AutoSize = true;
            this.OnJOoMrQCy.Location = new Point(12, 0x34);
            this.OnJOoMrQCy.Name = "cbApplyFill";
            this.OnJOoMrQCy.Size = new Size(15, 14);
            this.OnJOoMrQCy.TabIndex = 4;
            this.OnJOoMrQCy.UseVisualStyleBackColor = true;
            this.OnJOoMrQCy.CheckedChanged += new EventHandler(this.WC41boDY2L);
            this.fgrOV23NNx.AutoSize = true;
            this.fgrOV23NNx.Location = new Point(12, 80);
            this.fgrOV23NNx.Name = "cbApplyFont";
            this.fgrOV23NNx.Size = new Size(15, 14);
            this.fgrOV23NNx.TabIndex = 4;
            this.fgrOV23NNx.UseVisualStyleBackColor = true;
            this.fgrOV23NNx.CheckedChanged += new EventHandler(this.yqi1w79ET4);
            this.aIHOYo75qg.AutoSize = true;
            this.aIHOYo75qg.Location = new Point(12, 0x6c);
            this.aIHOYo75qg.Name = "cbApplyTextFill";
            this.aIHOYo75qg.Size = new Size(15, 14);
            this.aIHOYo75qg.TabIndex = 4;
            this.aIHOYo75qg.UseVisualStyleBackColor = true;
            this.aIHOYo75qg.CheckedChanged += new EventHandler(this.LfX1hjvCii);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(0x1dc, 0x127);
            base.Controls.Add(this.DQR1ua5HF6);
            base.Controls.Add(this.AjU1fogFxC);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            base.Name = "StyleEditorForm";
            this.Text = "StyleEditorForm";
            base.FormClosed += new FormClosedEventHandler(this.DMh1a2UCAt);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.AjU1fogFxC, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.DQR1ua5HF6, 0);
            this.AjU1fogFxC.ResumeLayout(false);
            this.AjU1fogFxC.PerformLayout();
            this.DQR1ua5HF6.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void B5G1e2GOk0(object  , EventArgs  )
        {
            if (!this.vQrO5754h0 && (this.xUg1mjujxp() != null))
            {
                this.vGV1ygK3tD.Enabled = this.qgQOp8UXyR.Checked;
                this.LFZ1TQ1j8q();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.rsl1xIGtDA != null))
            {
                this.rsl1xIGtDA.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DMh1a2UCAt(object  , FormClosedEventArgs  )
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.XGpOAnLrQx.Styles = this.Styles;
                this.XGpOAnLrQx.ApplyStyles();
            }
            this.C84OkdpYp1.Dispose();
            this.cOgO8cnH3F.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Hpe1Ei68Xa(object  , EventArgs  )
        {
            if (this.uo91rb9C6X.SelectedItems.Count == 1)
            {
                this.uo91rb9C6X.SelectedItems[0].BeginEdit();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IVb1RRs2FQ(object  , EventArgs  )
        {
            this.cOgO8cnH3F.Start();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jxF19F1bGk(object  , EventArgs  )
        {
            if (this.uo91rb9C6X.SelectedItems.Count == 1)
            {
                int num = this.uo91rb9C6X.SelectedIndices[0];
                if (num > 0)
                {
                    ListViewItem item = this.uo91rb9C6X.SelectedItems[0];
                    this.uo91rb9C6X.Items.Remove(item);
                    this.uo91rb9C6X.Items.Insert(num - 1, item);
                    Style style = this.E94OlfhFMG[num];
                    this.E94OlfhFMG.Remove(style);
                    this.E94OlfhFMG.Insert(num - 1, style);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kwT1sPaLeT()
        {
            this.uo91rb9C6X.Items.Clear();
            foreach (Style style in this.E94OlfhFMG)
            {
                ListViewItem item = this.uo91rb9C6X.Items.Add(style.Name, 0x57);
                item.Tag = style;
            }
            if (this.uo91rb9C6X.Items.Count > 0)
            {
                this.uo91rb9C6X.Items[0].Selected = true;
            }
            this.zWJ1L8xoJh();
            this.uo91rb9C6X.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LfX1hjvCii(object  , EventArgs  )
        {
            if (!this.vQrO5754h0 && (this.xUg1mjujxp() != null))
            {
                this.L8x1d64kwT.Enabled = this.aIHOYo75qg.Checked;
                this.LFZ1TQ1j8q();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LFZ1TQ1j8q()
        {
            foreach (ListViewItem item in this.uo91rb9C6X.SelectedItems)
            {
                Style tag = item.Tag as Style;
                tag.ApplyBorder = this.qgQOp8UXyR.Checked;
                tag.ApplyFill = this.OnJOoMrQCy.Checked;
                tag.ApplyTextFill = this.aIHOYo75qg.Checked;
                tag.ApplyFont = this.fgrOV23NNx.Checked;
            }
            this.RkC1NSKhOY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LJu1U20xPu(object  , EventArgs  )
        {
            while (this.uo91rb9C6X.SelectedItems.Count > 0)
            {
                Style tag = this.uo91rb9C6X.SelectedItems[0].Tag as Style;
                this.E94OlfhFMG.Remove(tag);
                this.uo91rb9C6X.Items.Remove(this.uo91rb9C6X.SelectedItems[0]);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,Style");
            this.Text = res.Get("");
            this.DQR1ua5HF6.Text = res.Get("Styles");
            this.X55OgO2m1K.Text = res.Get("Add");
            this.hADOI4Uyb0.Text = res.Get("Delete");
            this.MlKO2w9gxa.Text = res.Get("Edit");
            this.Mqb1J7jyTY.Image = Res.GetImage(0xd0);
            this.NIs1c3kWww.Image = Res.GetImage(0xd1);
            this.GnFOZ5j1GC.Text = res.Get("Load");
            this.fNo1z07jf9.Text = res.Get("Save");
            this.AjU1fogFxC.Text = res.Get("Settings");
            this.vGV1ygK3tD.Image = Res.GetImage(0x24);
            this.vGV1ygK3tD.Text = res.Get("Border");
            this.w0k1BgGO7s.Image = Res.GetImage(0x26);
            this.w0k1BgGO7s.Text = res.Get("Fill");
            this.pV316lA7lv.Image = Res.GetImage(0x3b);
            this.pV316lA7lv.Text = res.Get("Font");
            this.L8x1d64kwT.Image = Res.GetImage(0x17);
            this.L8x1d64kwT.Text = res.Get("TextColor");
            this.C84OkdpYp1.Text = Res.Get("Misc,Sample");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mFk1qd5Hrp(object  , EventArgs  )
        {
            if (this.xUg1mjujxp() != null)
            {
                using (FontDialog dialog = new FontDialog())
                {
                    dialog.Font = this.xUg1mjujxp().Font;
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        foreach (ListViewItem item in this.uo91rb9C6X.SelectedItems)
                        {
                            (item.Tag as Style).Font = new Font(dialog.Font.FontFamily, (float) Math.Round((double) dialog.Font.Size), dialog.Font.Style);
                        }
                        this.RkC1NSKhOY();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mTu1KeDXSY(object  , EventArgs  )
        {
            if (this.xUg1mjujxp() != null)
            {
                using (z7A8E2aao4X1kZcjLSv sv = new z7A8E2aao4X1kZcjLSv())
                {
                    sv.Fill = this.xUg1mjujxp().TextFill.Clone();
                    if (sv.ShowDialog() == DialogResult.OK)
                    {
                        foreach (ListViewItem item in this.uo91rb9C6X.SelectedItems)
                        {
                            (item.Tag as Style).TextFill = sv.Fill.Clone();
                        }
                        this.RkC1NSKhOY();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void muM1DoMP5y(object  , EventArgs  )
        {
            if (this.xUg1mjujxp() != null)
            {
                using (z7A8E2aao4X1kZcjLSv sv = new z7A8E2aao4X1kZcjLSv())
                {
                    sv.Fill = this.xUg1mjujxp().Fill.Clone();
                    if (sv.ShowDialog() == DialogResult.OK)
                    {
                        foreach (ListViewItem item in this.uo91rb9C6X.SelectedItems)
                        {
                            (item.Tag as Style).Fill = sv.Fill.Clone();
                        }
                        this.RkC1NSKhOY();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nio1v1aR04(object  , PaintEventArgs  )
        {
            if (this.xUg1mjujxp() != null)
            {
                this.C84OkdpYp1.ApplyStyle(this.xUg1mjujxp());
                this.C84OkdpYp1.Bounds = new RectangleF(2f, 2f, (float) (this.cDV1QZZ11K.Width - 4), (float) (this.cDV1QZZ11K.Height - 4));
                this.C84OkdpYp1.HorzAlign = HorzAlign.Center;
                this.C84OkdpYp1.VertAlign = VertAlign.Center;
                using (GraphicCache cache = new GraphicCache())
                {
                    this.C84OkdpYp1.Draw(new FRPaintEventArgs( .Graphics, 1f, 1f, cache));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void P411jV1D0i(object  , EventArgs  )
        {
            Style style = new Style();
            int num = 1;
            string str = Res.Get("Forms,Style,StyleName");
            while (this.E94OlfhFMG.IndexOf(str + num.ToString()) != -1)
            {
                num++;
            }
            style.Name = str + num.ToString();
            this.E94OlfhFMG.Add(style);
            ListViewItem item = this.uo91rb9C6X.Items.Add(style.Name, 0x57);
            item.Tag = style;
            item.BeginEdit();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pj61W33veE(object  , EventArgs  )
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Style");
                dialog.DefaultExt = "frs";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.E94OlfhFMG.Save(dialog.FileName);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RkC1NSKhOY()
        {
            this.cDV1QZZ11K.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Vpw1tRYm6t(object  , EventArgs  )
        {
            this.zWJ1L8xoJh();
            this.RkC1NSKhOY();
            this.cOgO8cnH3F.Stop();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WC41boDY2L(object  , EventArgs  )
        {
            if (!this.vQrO5754h0 && (this.xUg1mjujxp() != null))
            {
                this.w0k1BgGO7s.Enabled = this.OnJOoMrQCy.Checked;
                this.LFZ1TQ1j8q();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Wm11GTujSK(object  , EventArgs  )
        {
            if (this.uo91rb9C6X.SelectedItems.Count == 1)
            {
                int num = this.uo91rb9C6X.SelectedIndices[0];
                if (num < (this.uo91rb9C6X.Items.Count - 1))
                {
                    ListViewItem item = this.uo91rb9C6X.SelectedItems[0];
                    this.uo91rb9C6X.Items.Remove(item);
                    this.uo91rb9C6X.Items.Insert(num + 1, item);
                    Style style = this.E94OlfhFMG[num];
                    this.E94OlfhFMG.Remove(style);
                    this.E94OlfhFMG.Insert(num + 1, style);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xAC13SfIZp(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Style");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.E94OlfhFMG.Load(dialog.FileName);
                    this.kwT1sPaLeT();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Style xUg1mjujxp() => 
            (this.uo91rb9C6X.SelectedItems.Count != 0) ? (this.uo91rb9C6X.SelectedItems[0].Tag as Style) : null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void y9Z1CTZ267(object  , LabelEditEventArgs  )
        {
            if ( .Label != null)
            {
                if ( .Label == "")
                {
                     .CancelEdit = true;
                }
                else
                {
                    Style tag = this.uo91rb9C6X.Items[ .Item].Tag as Style;
                    bool flag = false;
                    foreach (Style style2 in this.E94OlfhFMG)
                    {
                        if (!ReferenceEquals(style2, tag) && (string.Compare(style2.Name,  .Label) == 0))
                        {
                            flag = true;
                            break;
                        }
                    }
                    if (!flag)
                    {
                        tag.Name =  .Label;
                    }
                    else
                    {
                        Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Messages,DuplicateStyle"));
                         .CancelEdit = true;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yqi1w79ET4(object  , EventArgs  )
        {
            if (!this.vQrO5754h0 && (this.xUg1mjujxp() != null))
            {
                this.pV316lA7lv.Enabled = this.fgrOV23NNx.Checked;
                this.LFZ1TQ1j8q();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zWJ1L8xoJh()
        {
            bool flag = !ReferenceEquals(this.xUg1mjujxp(), null);
            this.hADOI4Uyb0.Enabled = flag;
            this.MlKO2w9gxa.Enabled = flag;
            this.Mqb1J7jyTY.Enabled = flag;
            this.NIs1c3kWww.Enabled = flag;
            this.AjU1fogFxC.Enabled = flag;
            if (flag)
            {
                this.vQrO5754h0 = true;
                this.qgQOp8UXyR.Checked = this.xUg1mjujxp().ApplyBorder;
                this.OnJOoMrQCy.Checked = this.xUg1mjujxp().ApplyFill;
                this.aIHOYo75qg.Checked = this.xUg1mjujxp().ApplyTextFill;
                this.fgrOV23NNx.Checked = this.xUg1mjujxp().ApplyFont;
                this.vGV1ygK3tD.Enabled = this.xUg1mjujxp().ApplyBorder;
                this.w0k1BgGO7s.Enabled = this.xUg1mjujxp().ApplyFill;
                this.L8x1d64kwT.Enabled = this.xUg1mjujxp().ApplyTextFill;
                this.pV316lA7lv.Enabled = this.xUg1mjujxp().ApplyFont;
                this.vQrO5754h0 = false;
            }
        }

        private StyleCollection Styles
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.E94OlfhFMG;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.E94OlfhFMG = value.Clone();
                this.kwT1sPaLeT();
            }
        }
    }
}

