namespace dWCSmv03UGokktdaCA6
{
    using FastReport.Export;
    using FastReport.Export.Html;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class aiH9dp0IqwkgIuFw7BL : BaseExportForm
    {
        private IContainer Ppf2ygShvFY;
        private GroupBox IRT2yVarhXZ;
        private CheckBox PvB2yo33Lqn;
        private CheckBox ovr2ypxIOYi;
        private CheckBox XsH2yYIlRQG;
        private CheckBox fml2yAS77gZ;
        private CheckBox RyS2ylyXChs;
        private CheckBox DDk2ykLxofB;
        private CheckBox HyA2y83YVkX;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public aiH9dp0IqwkgIuFw7BL()
        {
            this.YFo2yZjNjFy();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.Ppf2ygShvFY != null))
            {
                this.Ppf2ygShvFY.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            HTMLExport export = base.Export as HTMLExport;
            export.Layers = this.DDk2ykLxofB.Checked;
            export.Wysiwyg = this.PvB2yo33Lqn.Checked;
            export.Pictures = this.ovr2ypxIOYi.Checked;
            export.SinglePage = this.RyS2ylyXChs.Checked;
            export.SubFolder = this.XsH2yYIlRQG.Checked;
            export.Navigator = this.fml2yAS77gZ.Checked;
            export.EmbedPictures = this.HyA2y83YVkX.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void H0E2yI3ThA2(object  , EventArgs  )
        {
            if (this.ovr2ypxIOYi.Checked)
            {
                this.HyA2y83YVkX.Visible = true;
            }
            else
            {
                this.HyA2y83YVkX.Visible = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            HTMLExport export = base.Export as HTMLExport;
            this.PvB2yo33Lqn.Checked = export.Wysiwyg;
            this.ovr2ypxIOYi.Checked = export.Pictures;
            this.RyS2ylyXChs.Checked = export.SinglePage;
            this.XsH2yYIlRQG.Checked = export.SubFolder;
            this.fml2yAS77gZ.Checked = export.Navigator;
            this.DDk2ykLxofB.Checked = export.Layers;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Export,Html");
            this.Text = res.Get("");
            this.DDk2ykLxofB.Text = res.Get("Layers");
            this.RyS2ylyXChs.Text = res.Get("SinglePage");
            this.XsH2yYIlRQG.Text = res.Get("SubFolder");
            this.fml2yAS77gZ.Text = res.Get("Navigator");
            res = new MyRes("Export,Misc");
            this.IRT2yVarhXZ.Text = res.Get("Options");
            this.PvB2yo33Lqn.Text = res.Get("Wysiwyg");
            this.ovr2ypxIOYi.Text = res.Get("Pictures");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Xlt2y2P7ScG(object  , EventArgs  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YFo2yZjNjFy()
        {
            this.IRT2yVarhXZ = new GroupBox();
            this.HyA2y83YVkX = new CheckBox();
            this.DDk2ykLxofB = new CheckBox();
            this.fml2yAS77gZ = new CheckBox();
            this.RyS2ylyXChs = new CheckBox();
            this.XsH2yYIlRQG = new CheckBox();
            this.ovr2ypxIOYi = new CheckBox();
            this.PvB2yo33Lqn = new CheckBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.IRT2yVarhXZ.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.gbPageRange.Enter += new EventHandler(this.Xlt2y2P7ScG);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0x134);
            base.panPages.Controls.Add(this.IRT2yVarhXZ);
            base.panPages.Dock = DockStyle.None;
            base.panPages.Size = new Size(0x114, 0x134);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.IRT2yVarhXZ, 0);
            base.cbOpenAfter.Location = new Point(8, 0x13a);
            base.btnOk.Location = new Point(0x6d, 0x152);
            base.btnCancel.Location = new Point(0xbd, 0x152);
            base.btnCancel.TabIndex = 1;
            this.IRT2yVarhXZ.Controls.Add(this.HyA2y83YVkX);
            this.IRT2yVarhXZ.Controls.Add(this.DDk2ykLxofB);
            this.IRT2yVarhXZ.Controls.Add(this.fml2yAS77gZ);
            this.IRT2yVarhXZ.Controls.Add(this.RyS2ylyXChs);
            this.IRT2yVarhXZ.Controls.Add(this.XsH2yYIlRQG);
            this.IRT2yVarhXZ.Controls.Add(this.ovr2ypxIOYi);
            this.IRT2yVarhXZ.Controls.Add(this.PvB2yo33Lqn);
            this.IRT2yVarhXZ.Location = new Point(8, 0x88);
            this.IRT2yVarhXZ.Name = "gbOptions";
            this.IRT2yVarhXZ.Size = new Size(260, 0xa9);
            this.IRT2yVarhXZ.TabIndex = 5;
            this.IRT2yVarhXZ.TabStop = false;
            this.IRT2yVarhXZ.Text = "Options";
            this.HyA2y83YVkX.AutoSize = true;
            this.HyA2y83YVkX.Checked = true;
            this.HyA2y83YVkX.CheckState = CheckState.Checked;
            this.HyA2y83YVkX.Location = new Point(0x68, 0x15);
            this.HyA2y83YVkX.Name = "cbEmbPic";
            this.HyA2y83YVkX.Size = new Size(0x77, 0x11);
            this.HyA2y83YVkX.TabIndex = 9;
            this.HyA2y83YVkX.Text = "Embedding pictures";
            this.HyA2y83YVkX.UseVisualStyleBackColor = true;
            this.DDk2ykLxofB.AutoSize = true;
            this.DDk2ykLxofB.Location = new Point(12, 140);
            this.DDk2ykLxofB.Name = "cbLayers";
            this.DDk2ykLxofB.Size = new Size(0x3a, 0x11);
            this.DDk2ykLxofB.TabIndex = 8;
            this.DDk2ykLxofB.Text = "Layers";
            this.DDk2ykLxofB.UseVisualStyleBackColor = true;
            this.fml2yAS77gZ.AutoSize = true;
            this.fml2yAS77gZ.Checked = true;
            this.fml2yAS77gZ.CheckState = CheckState.Checked;
            this.fml2yAS77gZ.Location = new Point(12, 0x5d);
            this.fml2yAS77gZ.Name = "cbNavigator";
            this.fml2yAS77gZ.Size = new Size(0x49, 0x11);
            this.fml2yAS77gZ.TabIndex = 7;
            this.fml2yAS77gZ.Text = "Navigator";
            this.fml2yAS77gZ.UseVisualStyleBackColor = true;
            this.RyS2ylyXChs.AutoSize = true;
            this.RyS2ylyXChs.Location = new Point(12, 0x75);
            this.RyS2ylyXChs.Name = "cbSinglePage";
            this.RyS2ylyXChs.Size = new Size(0x51, 0x11);
            this.RyS2ylyXChs.TabIndex = 6;
            this.RyS2ylyXChs.Text = "Single page";
            this.RyS2ylyXChs.UseVisualStyleBackColor = true;
            this.XsH2yYIlRQG.AutoSize = true;
            this.XsH2yYIlRQG.Checked = true;
            this.XsH2yYIlRQG.CheckState = CheckState.Checked;
            this.XsH2yYIlRQG.Location = new Point(12, 0x45);
            this.XsH2yYIlRQG.Name = "cbSubFolder";
            this.XsH2yYIlRQG.Size = new Size(0x4c, 0x11);
            this.XsH2yYIlRQG.TabIndex = 5;
            this.XsH2yYIlRQG.Text = "Sub-folder";
            this.XsH2yYIlRQG.UseVisualStyleBackColor = true;
            this.ovr2ypxIOYi.AutoSize = true;
            this.ovr2ypxIOYi.Checked = true;
            this.ovr2ypxIOYi.CheckState = CheckState.Checked;
            this.ovr2ypxIOYi.Location = new Point(12, 0x2d);
            this.ovr2ypxIOYi.Name = "cbPictures";
            this.ovr2ypxIOYi.Size = new Size(0x40, 0x11);
            this.ovr2ypxIOYi.TabIndex = 3;
            this.ovr2ypxIOYi.Text = "Pictures";
            this.ovr2ypxIOYi.UseVisualStyleBackColor = true;
            this.ovr2ypxIOYi.CheckedChanged += new EventHandler(this.H0E2yI3ThA2);
            this.PvB2yo33Lqn.AutoSize = true;
            this.PvB2yo33Lqn.Checked = true;
            this.PvB2yo33Lqn.CheckState = CheckState.Checked;
            this.PvB2yo33Lqn.Location = new Point(12, 0x15);
            this.PvB2yo33Lqn.Name = "cbWysiwyg";
            this.PvB2yo33Lqn.Size = new Size(0x45, 0x11);
            this.PvB2yo33Lqn.TabIndex = 1;
            this.PvB2yo33Lqn.Text = "Wysiwyg";
            this.PvB2yo33Lqn.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x175);
            base.Name = "HTMLExportForm";
            this.Text = "Export to HTML";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.IRT2yVarhXZ.ResumeLayout(false);
            this.IRT2yVarhXZ.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

