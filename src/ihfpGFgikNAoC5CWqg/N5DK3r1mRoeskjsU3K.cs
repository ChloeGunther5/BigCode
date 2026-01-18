namespace ihfpGFgikNAoC5CWqg
{
    using FastReport.Export;
    using FastReport.Export.Image;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class N5DK3r1mRoeskjsU3K : BaseExportForm
    {
        private IContainer UWok8BRFME;
        private GroupBox X8Tk5IhKm3;
        private ComboBox Xseknkd3r1;
        private Label rJgkXONpoI;
        private NumericUpDown t0akMnwE4T;
        private Label AR8kiP1BvI;
        private CheckBox AIAkSWtups;
        private NumericUpDown AxSk7jfjkw;
        private Label T50k4ioigp;
        private CheckBox oymk1GBKC9;
        private Label LspkOrm1yq;
        private NumericUpDown K5Okvu86MM;
        private CheckBox KmykNOshW1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public N5DK3r1mRoeskjsU3K()
        {
            this.v9wkk0oX8N();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.UWok8BRFME != null))
            {
                this.UWok8BRFME.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            ImageExport export = base.Export as ImageExport;
            export.ImageFormat = (ImageExportFormat) this.Xseknkd3r1.SelectedIndex;
            if (export.ImageFormat != ImageExportFormat.Tiff)
            {
                export.Resolution = (int) this.t0akMnwE4T.Value;
            }
            else
            {
                export.ResolutionX = (int) this.t0akMnwE4T.Value;
                export.ResolutionY = (int) this.K5Okvu86MM.Value;
            }
            export.JpegQuality = (int) this.AxSk7jfjkw.Value;
            export.SeparateFiles = this.AIAkSWtups.Checked;
            export.MultiFrameTiff = this.oymk1GBKC9.Checked;
            export.MonochromeTiff = this.KmykNOshW1.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            ImageExport export = base.Export as ImageExport;
            this.Xseknkd3r1.SelectedIndex = (int) export.ImageFormat;
            this.t0akMnwE4T.Value = export.ResolutionX;
            this.K5Okvu86MM.Value = export.ResolutionY;
            this.AxSk7jfjkw.Value = export.JpegQuality;
            this.AIAkSWtups.Checked = export.SeparateFiles;
            this.oymk1GBKC9.Checked = export.MultiFrameTiff;
            this.KmykNOshW1.Checked = export.MonochromeTiff;
            this.tMOklwOHL8(null, EventArgs.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Export,Image");
            this.Text = res.Get("");
            this.X8Tk5IhKm3.Text = Res.Get("Export,Misc,Options");
            this.rJgkXONpoI.Text = res.Get("ImageFormat");
            this.AR8kiP1BvI.Text = res.Get("Resolution");
            this.T50k4ioigp.Text = res.Get("Quality");
            this.AIAkSWtups.Text = res.Get("SeparateFiles");
            this.oymk1GBKC9.Text = res.Get("MultiFrame");
            this.KmykNOshW1.Text = res.Get("Monochrome");
            string[] items = new string[] { res.Get("Bmp"), res.Get("Png"), res.Get("Jpeg"), res.Get("Gif"), res.Get("Tiff"), res.Get("Metafile") };
            this.Xseknkd3r1.Items.AddRange(items);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tMOklwOHL8(object  , EventArgs  )
        {
            this.AIAkSWtups.Enabled = !this.oymk1GBKC9.Checked || !this.oymk1GBKC9.Enabled;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void v9wkk0oX8N()
        {
            this.X8Tk5IhKm3 = new GroupBox();
            this.KmykNOshW1 = new CheckBox();
            this.LspkOrm1yq = new Label();
            this.oymk1GBKC9 = new CheckBox();
            this.AIAkSWtups = new CheckBox();
            this.AxSk7jfjkw = new NumericUpDown();
            this.T50k4ioigp = new Label();
            this.K5Okvu86MM = new NumericUpDown();
            this.t0akMnwE4T = new NumericUpDown();
            this.AR8kiP1BvI = new Label();
            this.Xseknkd3r1 = new ComboBox();
            this.rJgkXONpoI = new Label();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.X8Tk5IhKm3.SuspendLayout();
            this.AxSk7jfjkw.BeginInit();
            this.K5Okvu86MM.BeginInit();
            this.t0akMnwE4T.BeginInit();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0x144);
            base.panPages.Controls.Add(this.X8Tk5IhKm3);
            base.panPages.Size = new Size(0x114, 0x144);
            base.panPages.Controls.SetChildIndex(this.X8Tk5IhKm3, 0);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.cbOpenAfter.Location = new Point(8, 0x14c);
            base.btnOk.Location = new Point(0x70, 0x164);
            base.btnCancel.Location = new Point(0xc0, 0x164);
            this.X8Tk5IhKm3.Controls.Add(this.KmykNOshW1);
            this.X8Tk5IhKm3.Controls.Add(this.LspkOrm1yq);
            this.X8Tk5IhKm3.Controls.Add(this.oymk1GBKC9);
            this.X8Tk5IhKm3.Controls.Add(this.AIAkSWtups);
            this.X8Tk5IhKm3.Controls.Add(this.AxSk7jfjkw);
            this.X8Tk5IhKm3.Controls.Add(this.T50k4ioigp);
            this.X8Tk5IhKm3.Controls.Add(this.K5Okvu86MM);
            this.X8Tk5IhKm3.Controls.Add(this.t0akMnwE4T);
            this.X8Tk5IhKm3.Controls.Add(this.AR8kiP1BvI);
            this.X8Tk5IhKm3.Controls.Add(this.Xseknkd3r1);
            this.X8Tk5IhKm3.Controls.Add(this.rJgkXONpoI);
            this.X8Tk5IhKm3.Location = new Point(8, 0x88);
            this.X8Tk5IhKm3.Name = "gbOptions";
            this.X8Tk5IhKm3.Size = new Size(260, 0xb8);
            this.X8Tk5IhKm3.TabIndex = 4;
            this.X8Tk5IhKm3.TabStop = false;
            this.X8Tk5IhKm3.Text = "Options";
            this.KmykNOshW1.AutoSize = true;
            this.KmykNOshW1.Location = new Point(12, 0x9c);
            this.KmykNOshW1.Name = "cbMonochrome";
            this.KmykNOshW1.Size = new Size(0x70, 0x11);
            this.KmykNOshW1.TabIndex = 7;
            this.KmykNOshW1.Text = "Monochrome TIFF";
            this.KmykNOshW1.UseVisualStyleBackColor = true;
            this.LspkOrm1yq.AutoSize = true;
            this.LspkOrm1yq.Location = new Point(170, 0x34);
            this.LspkOrm1yq.Name = "lblX";
            this.LspkOrm1yq.Size = new Size(13, 13);
            this.LspkOrm1yq.TabIndex = 6;
            this.LspkOrm1yq.Text = "x";
            this.oymk1GBKC9.AutoSize = true;
            this.oymk1GBKC9.Location = new Point(12, 0x84);
            this.oymk1GBKC9.Name = "cbMultiFrameTiff";
            this.oymk1GBKC9.Size = new Size(0x69, 0x11);
            this.oymk1GBKC9.TabIndex = 5;
            this.oymk1GBKC9.Text = "Multi-frame TIFF";
            this.oymk1GBKC9.UseVisualStyleBackColor = true;
            this.oymk1GBKC9.CheckedChanged += new EventHandler(this.tMOklwOHL8);
            this.AIAkSWtups.AutoSize = true;
            this.AIAkSWtups.Location = new Point(12, 0x6c);
            this.AIAkSWtups.Name = "cbSeparateFiles";
            this.AIAkSWtups.Size = new Size(0x9d, 0x11);
            this.AIAkSWtups.TabIndex = 4;
            this.AIAkSWtups.Text = "Separate file for each page";
            this.AIAkSWtups.UseVisualStyleBackColor = true;
            this.AxSk7jfjkw.Location = new Point(0x68, 0x4c);
            this.AxSk7jfjkw.Minimum = new decimal(new int[] { 10 });
            this.AxSk7jfjkw.Name = "udQuality";
            this.AxSk7jfjkw.Size = new Size(60, 20);
            this.AxSk7jfjkw.TabIndex = 3;
            this.AxSk7jfjkw.Value = new decimal(new int[] { 100 });
            this.T50k4ioigp.AutoSize = true;
            this.T50k4ioigp.Location = new Point(12, 80);
            this.T50k4ioigp.Name = "lblQuality";
            this.T50k4ioigp.Size = new Size(0x45, 13);
            this.T50k4ioigp.TabIndex = 2;
            this.T50k4ioigp.Text = "Jpeg quality:";
            this.K5Okvu86MM.Location = new Point(0xbc, 0x30);
            this.K5Okvu86MM.Maximum = new decimal(new int[] { 0x2710 });
            this.K5Okvu86MM.Minimum = new decimal(new int[] { 10 });
            this.K5Okvu86MM.Name = "udResolutionY";
            this.K5Okvu86MM.Size = new Size(60, 20);
            this.K5Okvu86MM.TabIndex = 3;
            this.K5Okvu86MM.Value = new decimal(new int[] { 0x60 });
            this.t0akMnwE4T.Location = new Point(0x68, 0x30);
            this.t0akMnwE4T.Maximum = new decimal(new int[] { 0x2710 });
            this.t0akMnwE4T.Minimum = new decimal(new int[] { 10 });
            this.t0akMnwE4T.Name = "udResolution";
            this.t0akMnwE4T.Size = new Size(60, 20);
            this.t0akMnwE4T.TabIndex = 3;
            this.t0akMnwE4T.Value = new decimal(new int[] { 0x60 });
            this.AR8kiP1BvI.AutoSize = true;
            this.AR8kiP1BvI.Location = new Point(12, 0x34);
            this.AR8kiP1BvI.Name = "lblResolution";
            this.AR8kiP1BvI.Size = new Size(0x3d, 13);
            this.AR8kiP1BvI.TabIndex = 2;
            this.AR8kiP1BvI.Text = "Resolution:";
            this.Xseknkd3r1.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Xseknkd3r1.FormattingEnabled = true;
            this.Xseknkd3r1.Location = new Point(0x68, 20);
            this.Xseknkd3r1.Name = "cbxImageFormat";
            this.Xseknkd3r1.Size = new Size(0x90, 0x15);
            this.Xseknkd3r1.TabIndex = 1;
            this.Xseknkd3r1.SelectedIndexChanged += new EventHandler(this.XIQkAy2cvi);
            this.rJgkXONpoI.AutoSize = true;
            this.rJgkXONpoI.Location = new Point(12, 0x18);
            this.rJgkXONpoI.Name = "lblImageFormat";
            this.rJgkXONpoI.Size = new Size(0x2d, 13);
            this.rJgkXONpoI.TabIndex = 0;
            this.rJgkXONpoI.Text = "Format:";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x185);
            base.Name = "ImageExportForm";
            this.Text = "Export to Image";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.X8Tk5IhKm3.ResumeLayout(false);
            this.X8Tk5IhKm3.PerformLayout();
            this.AxSk7jfjkw.EndInit();
            this.K5Okvu86MM.EndInit();
            this.t0akMnwE4T.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XIQkAy2cvi(object  , EventArgs  )
        {
            int selectedIndex = this.Xseknkd3r1.SelectedIndex;
            bool flag = selectedIndex == 2;
            bool flag2 = selectedIndex == 4;
            this.T50k4ioigp.Enabled = flag;
            this.AxSk7jfjkw.Enabled = flag;
            this.oymk1GBKC9.Enabled = flag2;
            this.KmykNOshW1.Enabled = flag2;
            this.LspkOrm1yq.Visible = flag2;
            this.K5Okvu86MM.Visible = flag2;
            this.tMOklwOHL8(null, EventArgs.Empty);
        }
    }
}

