namespace R9px3sRuw9qQMWaLagU
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using zQEaOYdm4mlQ5FxqtQE;

    internal class csU1lGRQM9kPJJcKHwr : BaseDialogForm
    {
        private IContainer SD3IKzkbFAH;
        private PictureBox ykMIaZnliFY;
        private DataTreeView f2KIa2oGH0y;
        private TextBoxButton C9kIaIS1ejn;
        private TextBox iU8IagaCRvs;
        private PageControl OdNIaVS1y2e;
        private PageControlPage amVIaoVZdYt;
        private PageControlPage x22IapuTmNm;
        private PageControlPage LTXIaYUTbY2;
        private PageControlPage JOvIaAJdN3P;
        private Label ILDIalj2IvT;
        private Label MgjIakG2jI2;
        private Label UtFIa8XnVkn;
        private ToolStrip WvcIa5A9U9w;
        private ToolStripButton SJkIanfni2w;
        private ToolStripButton rLIIaXgrdxr;
        private ToolStripButton QoRIaM3eIdJ;
        private Label tw7Iair8ldv;
        private ToolStripButton pWOIaSe2Qqd;
        private PictureObject wXsIa7Dm97x;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public csU1lGRQM9kPJJcKHwr(PictureObject  )
        {
            this.wXsIa7Dm97x =  ;
            this.MrPIKxh6WGY();
            this.Localize();
            this.ISAIKc5kf2p();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void abuIKyukibc(object  , EventArgs  )
        {
            if (this.ykMIaZnliFY.Image != null)
            {
                using (uQL656dlNMZ2YmhW3IO hwio = new uQL656dlNMZ2YmhW3IO(this.ykMIaZnliFY.Image))
                {
                    if (hwio.ShowDialog() == DialogResult.OK)
                    {
                        this.nwOIKfvJHFm(hwio.Image);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aGEIKQxJHnd(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Images");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.nwOIKfvJHFm(Image.FromFile(dialog.FileName));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cQxIKdkMQfD(object  , EventArgs  )
        {
            if (Clipboard.ContainsImage())
            {
                this.nwOIKfvJHFm(Clipboard.GetImage());
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.SD3IKzkbFAH != null))
            {
                this.SD3IKzkbFAH.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HV4IK687miV(object  , EventArgs  )
        {
            this.nwOIKfvJHFm(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ISAIKc5kf2p()
        {
            ProfessionalColorTable professionalColorTable = new ProfessionalColorTable {
                UseSystemColors = true
            };
            this.WvcIa5A9U9w.Renderer = new ToolStripProfessionalRenderer(professionalColorTable);
            this.C9kIaIS1ejn.Image = Res.GetImage(1);
            this.SJkIanfni2w.Image = Res.GetImage(1);
            this.rLIIaXgrdxr.Image = Res.GetImage(7);
            this.QoRIaM3eIdJ.Image = Res.GetImage(0x52);
            this.pWOIaSe2Qqd.Image = Res.GetImage(0xc6);
            this.nwOIKfvJHFm(null);
            if (this.wXsIa7Dm97x.vky2a26TrHI())
            {
                this.OdNIaVS1y2e.ActivePageIndex = 1;
            }
            else if (this.wXsIa7Dm97x.rv52Kc31cWF())
            {
                this.OdNIaVS1y2e.ActivePageIndex = 2;
                this.C9kIaIS1ejn.Text = this.wXsIa7Dm97x.ImageLocation;
            }
            else if (this.wXsIa7Dm97x.uJb2KzSg47R())
            {
                this.OdNIaVS1y2e.ActivePageIndex = 3;
                this.iU8IagaCRvs.Text = this.wXsIa7Dm97x.ImageLocation;
            }
            else
            {
                this.OdNIaVS1y2e.ActivePageIndex = 0;
                this.nwOIKfvJHFm(this.wXsIa7Dm97x.Image);
            }
            this.f2KIa2oGH0y.CreateNodes(this.wXsIa7Dm97x.Report.Dictionary);
            this.f2KIa2oGH0y.SelectedItem = this.wXsIa7Dm97x.DataColumn;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LDCIKr8fxLE(object  , FormClosedEventArgs  )
        {
            this.PxyIKJJPX1V();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,PictureEditor");
            this.Text = res.Get("");
            this.amVIaoVZdYt.Text = res.Get("Picture");
            this.SJkIanfni2w.Text = res.Get("Load");
            this.rLIIaXgrdxr.Text = res.Get("Paste");
            this.QoRIaM3eIdJ.Text = res.Get("Clear");
            this.pWOIaSe2Qqd.Text = res.Get("Edit");
            this.x22IapuTmNm.Text = res.Get("DataColumn");
            this.LTXIaYUTbY2.Text = res.Get("FileName");
            this.JOvIaAJdN3P.Text = res.Get("Url");
            this.MgjIakG2jI2.Text = res.Get("FileHint1");
            this.ILDIalj2IvT.Text = res.Get("FileHint2");
            this.UtFIa8XnVkn.Text = res.Get("UrlHint");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MrPIKxh6WGY()
        {
            this.SD3IKzkbFAH = new Container();
            ComponentResourceManager manager = new ComponentResourceManager(typeof(csU1lGRQM9kPJJcKHwr));
            this.ykMIaZnliFY = new PictureBox();
            this.f2KIa2oGH0y = new DataTreeView();
            this.C9kIaIS1ejn = new TextBoxButton();
            this.iU8IagaCRvs = new TextBox();
            this.OdNIaVS1y2e = new PageControl();
            this.amVIaoVZdYt = new PageControlPage();
            this.tw7Iair8ldv = new Label();
            this.WvcIa5A9U9w = new ToolStrip();
            this.SJkIanfni2w = new ToolStripButton();
            this.rLIIaXgrdxr = new ToolStripButton();
            this.QoRIaM3eIdJ = new ToolStripButton();
            this.pWOIaSe2Qqd = new ToolStripButton();
            this.x22IapuTmNm = new PageControlPage();
            this.LTXIaYUTbY2 = new PageControlPage();
            this.ILDIalj2IvT = new Label();
            this.MgjIakG2jI2 = new Label();
            this.JOvIaAJdN3P = new PageControlPage();
            this.UtFIa8XnVkn = new Label();
            ((ISupportInitialize) this.ykMIaZnliFY).BeginInit();
            this.OdNIaVS1y2e.SuspendLayout();
            this.amVIaoVZdYt.SuspendLayout();
            this.WvcIa5A9U9w.SuspendLayout();
            this.x22IapuTmNm.SuspendLayout();
            this.LTXIaYUTbY2.SuspendLayout();
            this.JOvIaAJdN3P.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnOk.Location = new Point(0x167, 0x134);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
            base.btnCancel.Location = new Point(0x1b7, 0x134);
            this.ykMIaZnliFY.BackColor = SystemColors.Window;
            this.ykMIaZnliFY.Location = new Point(0x10, 0x2c);
            this.ykMIaZnliFY.Name = "pbPicture";
            this.ykMIaZnliFY.Size = new Size(0x15b, 220);
            this.ykMIaZnliFY.SizeMode = PictureBoxSizeMode.Zoom;
            this.ykMIaZnliFY.TabIndex = 0;
            this.ykMIaZnliFY.TabStop = false;
            this.f2KIa2oGH0y.Dock = DockStyle.Fill;
            this.f2KIa2oGH0y.ExpandedNodes = (List<string>) manager.GetObject("tvData.ExpandedNodes");
            this.f2KIa2oGH0y.HideSelection = false;
            this.f2KIa2oGH0y.ImageIndex = 0;
            this.f2KIa2oGH0y.Location = new Point(4, 4);
            this.f2KIa2oGH0y.Name = "tvData";
            this.f2KIa2oGH0y.SelectedImageIndex = 0;
            this.f2KIa2oGH0y.ShowColumns = true;
            this.f2KIa2oGH0y.ShowDataSources = true;
            this.f2KIa2oGH0y.ShowDialogs = false;
            this.f2KIa2oGH0y.ShowEnabledOnly = true;
            this.f2KIa2oGH0y.ShowFunctions = false;
            this.f2KIa2oGH0y.ShowNone = true;
            this.f2KIa2oGH0y.ShowParameters = false;
            this.f2KIa2oGH0y.ShowRelations = true;
            this.f2KIa2oGH0y.ShowTotals = false;
            this.f2KIa2oGH0y.ShowVariables = false;
            this.f2KIa2oGH0y.Size = new Size(0x174, 0x112);
            this.f2KIa2oGH0y.TabIndex = 0;
            this.C9kIaIS1ejn.Image = null;
            this.C9kIaIS1ejn.Location = new Point(0x10, 0x24);
            this.C9kIaIS1ejn.Name = "tbFileName";
            this.C9kIaIS1ejn.Size = new Size(0x15b, 0x15);
            this.C9kIaIS1ejn.TabIndex = 0;
            this.C9kIaIS1ejn.ButtonClick += new EventHandler(this.vHtIKBG2mQ9);
            this.iU8IagaCRvs.Location = new Point(0x10, 0x24);
            this.iU8IagaCRvs.Name = "tbUrl";
            this.iU8IagaCRvs.Size = new Size(0x15b, 20);
            this.iU8IagaCRvs.TabIndex = 0;
            this.OdNIaVS1y2e.Controls.Add(this.amVIaoVZdYt);
            this.OdNIaVS1y2e.Controls.Add(this.x22IapuTmNm);
            this.OdNIaVS1y2e.Controls.Add(this.LTXIaYUTbY2);
            this.OdNIaVS1y2e.Controls.Add(this.JOvIaAJdN3P);
            this.OdNIaVS1y2e.HighlightPageIndex = -1;
            this.OdNIaVS1y2e.Location = new Point(12, 12);
            this.OdNIaVS1y2e.Name = "pcPages";
            this.OdNIaVS1y2e.SelectorWidth = 120;
            this.OdNIaVS1y2e.Size = new Size(0x1f5, 0x11c);
            this.OdNIaVS1y2e.TabIndex = 3;
            this.OdNIaVS1y2e.Text = "pageControl1";
            this.amVIaoVZdYt.BackColor = SystemColors.Window;
            this.amVIaoVZdYt.Controls.Add(this.tw7Iair8ldv);
            this.amVIaoVZdYt.Controls.Add(this.ykMIaZnliFY);
            this.amVIaoVZdYt.Controls.Add(this.WvcIa5A9U9w);
            this.amVIaoVZdYt.Dock = DockStyle.Fill;
            this.amVIaoVZdYt.Location = new Point(120, 1);
            this.amVIaoVZdYt.Name = "pnPicture";
            this.amVIaoVZdYt.Padding = new Padding(4);
            this.amVIaoVZdYt.Size = new Size(380, 0x11a);
            this.amVIaoVZdYt.TabIndex = 0;
            this.tw7Iair8ldv.AutoSize = true;
            this.tw7Iair8ldv.Location = new Point(0x10, 0xfc);
            this.tw7Iair8ldv.Name = "lblSize";
            this.tw7Iair8ldv.Size = new Size(0x1a, 13);
            this.tw7Iair8ldv.TabIndex = 4;
            this.tw7Iair8ldv.Text = "Size";
            ToolStripItem[] toolStripItems = new ToolStripItem[] { this.SJkIanfni2w, this.rLIIaXgrdxr, this.QoRIaM3eIdJ, this.pWOIaSe2Qqd };
            this.WvcIa5A9U9w.Items.AddRange(toolStripItems);
            this.WvcIa5A9U9w.Location = new Point(4, 4);
            this.WvcIa5A9U9w.Name = "ts1";
            this.WvcIa5A9U9w.ShowItemToolTips = false;
            this.WvcIa5A9U9w.Size = new Size(0x174, 0x19);
            this.WvcIa5A9U9w.TabIndex = 3;
            this.WvcIa5A9U9w.Text = "toolStrip1";
            this.SJkIanfni2w.Image = (Image) manager.GetObject("btnLoad.Image");
            this.SJkIanfni2w.ImageTransparentColor = Color.Magenta;
            this.SJkIanfni2w.Name = "btnLoad";
            this.SJkIanfni2w.Size = new Size(0x35, 0x16);
            this.SJkIanfni2w.Text = "Load";
            this.SJkIanfni2w.Click += new EventHandler(this.aGEIKQxJHnd);
            this.rLIIaXgrdxr.Image = (Image) manager.GetObject("btnPaste.Image");
            this.rLIIaXgrdxr.ImageTransparentColor = Color.Magenta;
            this.rLIIaXgrdxr.Name = "btnPaste";
            this.rLIIaXgrdxr.Size = new Size(0x37, 0x16);
            this.rLIIaXgrdxr.Text = "Paste";
            this.rLIIaXgrdxr.Click += new EventHandler(this.cQxIKdkMQfD);
            this.QoRIaM3eIdJ.Image = (Image) manager.GetObject("btnClear.Image");
            this.QoRIaM3eIdJ.ImageTransparentColor = Color.Magenta;
            this.QoRIaM3eIdJ.Name = "btnClear";
            this.QoRIaM3eIdJ.Size = new Size(0x36, 0x16);
            this.QoRIaM3eIdJ.Text = "Clear";
            this.QoRIaM3eIdJ.Click += new EventHandler(this.HV4IK687miV);
            this.pWOIaSe2Qqd.Image = (Image) manager.GetObject("btnEdit.Image");
            this.pWOIaSe2Qqd.ImageTransparentColor = Color.Magenta;
            this.pWOIaSe2Qqd.Name = "btnEdit";
            this.pWOIaSe2Qqd.Size = new Size(0x2f, 0x16);
            this.pWOIaSe2Qqd.Text = "Edit";
            this.pWOIaSe2Qqd.Click += new EventHandler(this.abuIKyukibc);
            this.x22IapuTmNm.BackColor = SystemColors.Window;
            this.x22IapuTmNm.Controls.Add(this.f2KIa2oGH0y);
            this.x22IapuTmNm.Dock = DockStyle.Fill;
            this.x22IapuTmNm.Location = new Point(120, 1);
            this.x22IapuTmNm.Name = "pnDataColumn";
            this.x22IapuTmNm.Padding = new Padding(4);
            this.x22IapuTmNm.Size = new Size(380, 0x11a);
            this.x22IapuTmNm.TabIndex = 1;
            this.LTXIaYUTbY2.BackColor = SystemColors.Window;
            this.LTXIaYUTbY2.Controls.Add(this.ILDIalj2IvT);
            this.LTXIaYUTbY2.Controls.Add(this.MgjIakG2jI2);
            this.LTXIaYUTbY2.Controls.Add(this.C9kIaIS1ejn);
            this.LTXIaYUTbY2.Dock = DockStyle.Fill;
            this.LTXIaYUTbY2.Location = new Point(120, 1);
            this.LTXIaYUTbY2.Name = "pnFileName";
            this.LTXIaYUTbY2.Size = new Size(380, 0x11a);
            this.LTXIaYUTbY2.TabIndex = 2;
            this.ILDIalj2IvT.Location = new Point(0x10, 0x48);
            this.ILDIalj2IvT.Name = "lblNote";
            this.ILDIalj2IvT.Size = new Size(0x15b, 0x44);
            this.ILDIalj2IvT.TabIndex = 2;
            this.ILDIalj2IvT.Text = "Note: you have to deploy this file together with your report.";
            this.MgjIakG2jI2.AutoSize = true;
            this.MgjIakG2jI2.Location = new Point(0x10, 0x10);
            this.MgjIakG2jI2.Name = "lblFile";
            this.MgjIakG2jI2.Size = new Size(0x38, 13);
            this.MgjIakG2jI2.TabIndex = 1;
            this.MgjIakG2jI2.Text = "File name:";
            this.JOvIaAJdN3P.BackColor = SystemColors.Window;
            this.JOvIaAJdN3P.Controls.Add(this.UtFIa8XnVkn);
            this.JOvIaAJdN3P.Controls.Add(this.iU8IagaCRvs);
            this.JOvIaAJdN3P.Dock = DockStyle.Fill;
            this.JOvIaAJdN3P.Location = new Point(120, 1);
            this.JOvIaAJdN3P.Name = "pnUrl";
            this.JOvIaAJdN3P.Size = new Size(380, 0x11a);
            this.JOvIaAJdN3P.TabIndex = 3;
            this.UtFIa8XnVkn.AutoSize = true;
            this.UtFIa8XnVkn.Location = new Point(0x10, 0x10);
            this.UtFIa8XnVkn.Name = "lblUrl";
            this.UtFIa8XnVkn.Size = new Size(30, 13);
            this.UtFIa8XnVkn.TabIndex = 1;
            this.UtFIa8XnVkn.Text = "URL:";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x20c, 0x153);
            base.Controls.Add(this.OdNIaVS1y2e);
            base.Name = "PictureEditorForm";
            this.Text = "Edit Picture";
            base.FormClosed += new FormClosedEventHandler(this.LDCIKr8fxLE);
            base.Shown += new EventHandler(this.nSwIKuYyp7a);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.OdNIaVS1y2e, 0);
            ((ISupportInitialize) this.ykMIaZnliFY).EndInit();
            this.OdNIaVS1y2e.ResumeLayout(false);
            this.amVIaoVZdYt.ResumeLayout(false);
            this.amVIaoVZdYt.PerformLayout();
            this.WvcIa5A9U9w.ResumeLayout(false);
            this.WvcIa5A9U9w.PerformLayout();
            this.x22IapuTmNm.ResumeLayout(false);
            this.LTXIaYUTbY2.ResumeLayout(false);
            this.LTXIaYUTbY2.PerformLayout();
            this.JOvIaAJdN3P.ResumeLayout(false);
            this.JOvIaAJdN3P.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nSwIKuYyp7a(object  , EventArgs  )
        {
            this.ILDIalj2IvT.Width = this.C9kIaIS1ejn.Width;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nwOIKfvJHFm(Image  )
        {
            this.ykMIaZnliFY.Image =  ;
            if (  == null)
            {
                this.tw7Iair8ldv.Text = "";
            }
            else
            {
                this.ykMIaZnliFY.SizeMode = (( .Width >= this.ykMIaZnliFY.Width) || ( .Height >= this.ykMIaZnliFY.Height)) ? PictureBoxSizeMode.Zoom : PictureBoxSizeMode.CenterImage;
                this.tw7Iair8ldv.Text =  .Width.ToString() + " \x00d7 " +  .Height.ToString();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PxyIKJJPX1V()
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.wXsIa7Dm97x.Image = null;
                this.wXsIa7Dm97x.DataColumn = "";
                this.wXsIa7Dm97x.ImageLocation = "";
                switch (this.OdNIaVS1y2e.ActivePageIndex)
                {
                    case 0:
                        this.wXsIa7Dm97x.Image = this.ykMIaZnliFY.Image;
                        return;

                    case 1:
                        this.wXsIa7Dm97x.DataColumn = this.f2KIa2oGH0y.SelectedItem;
                        return;

                    case 2:
                        this.wXsIa7Dm97x.ImageLocation = this.C9kIaIS1ejn.Text;
                        return;

                    case 3:
                        this.wXsIa7Dm97x.ImageLocation = this.iU8IagaCRvs.Text;
                        break;

                    default:
                        return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vHtIKBG2mQ9(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Images");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.C9kIaIS1ejn.Text = dialog.FileName;
                }
            }
        }
    }
}

