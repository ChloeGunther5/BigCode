namespace M60gaJnhwAgdB48YE9
{
    using FastReport.Export;
    using FastReport.Export.RichText;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class XIZkwkShstECt0nVNy : BaseExportForm
    {
        private IContainer rvekImlimv;
        private GroupBox kgBkg4kUhq;
        private CheckBox nQekV4vUJ4;
        private CheckBox MYFkoq9RdS;
        private ComboBox nNpkphMh8y;
        private Label qqFkYiUbeo;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XIZkwkShstECt0nVNy()
        {
            this.nj1kZFeNPw();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.rvekImlimv != null))
            {
                this.rvekImlimv.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            RTFExport export = base.Export as RTFExport;
            export.Wysiwyg = this.nQekV4vUJ4.Checked;
            export.PageBreaks = this.MYFkoq9RdS.Checked;
            export.Pictures = this.nNpkphMh8y.SelectedIndex > 0;
            if (this.nNpkphMh8y.SelectedIndex == 1)
            {
                export.ImageFormat = RTFImageFormat.Metafile;
            }
            else if (this.nNpkphMh8y.SelectedIndex == 2)
            {
                export.ImageFormat = RTFImageFormat.Jpeg;
            }
            else
            {
                export.ImageFormat = RTFImageFormat.Png;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            RTFExport export = base.Export as RTFExport;
            this.nQekV4vUJ4.Checked = export.Wysiwyg;
            this.MYFkoq9RdS.Checked = export.PageBreaks;
            if (export.Pictures)
            {
                this.nNpkphMh8y.SelectedIndex = (export.ImageFormat == RTFImageFormat.Metafile) ? 1 : ((export.ImageFormat == RTFImageFormat.Jpeg) ? 2 : 3);
            }
            else
            {
                this.nNpkphMh8y.SelectedIndex = 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Export,RichText").Get("");
            MyRes res = new MyRes("Export,Misc");
            this.kgBkg4kUhq.Text = res.Get("Options");
            this.nQekV4vUJ4.Text = res.Get("Wysiwyg");
            this.MYFkoq9RdS.Text = res.Get("PageBreaks");
            this.qqFkYiUbeo.Text = res.Get("Pictures");
            this.nNpkphMh8y.Items[0] = res.Get("None");
            this.nNpkphMh8y.Items[1] = res.Get("Metafile");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nj1kZFeNPw()
        {
            this.kgBkg4kUhq = new GroupBox();
            this.MYFkoq9RdS = new CheckBox();
            this.nQekV4vUJ4 = new CheckBox();
            this.qqFkYiUbeo = new Label();
            this.nNpkphMh8y = new ComboBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.kgBkg4kUhq.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.gbPageRange.Enter += new EventHandler(this.oeOk2GTcjw);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 240);
            base.panPages.Controls.Add(this.kgBkg4kUhq);
            base.panPages.Size = new Size(0x114, 240);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.kgBkg4kUhq, 0);
            base.cbOpenAfter.Location = new Point(8, 0xf4);
            base.btnOk.Location = new Point(0x70, 0x10c);
            base.btnCancel.Location = new Point(0xc0, 0x10c);
            base.btnCancel.TabIndex = 1;
            this.kgBkg4kUhq.Controls.Add(this.nNpkphMh8y);
            this.kgBkg4kUhq.Controls.Add(this.qqFkYiUbeo);
            this.kgBkg4kUhq.Controls.Add(this.MYFkoq9RdS);
            this.kgBkg4kUhq.Controls.Add(this.nQekV4vUJ4);
            this.kgBkg4kUhq.Location = new Point(8, 0x88);
            this.kgBkg4kUhq.Name = "gbOptions";
            this.kgBkg4kUhq.Size = new Size(260, 0x60);
            this.kgBkg4kUhq.TabIndex = 5;
            this.kgBkg4kUhq.TabStop = false;
            this.kgBkg4kUhq.Text = "Options";
            this.MYFkoq9RdS.AutoSize = true;
            this.MYFkoq9RdS.Checked = true;
            this.MYFkoq9RdS.CheckState = CheckState.Checked;
            this.MYFkoq9RdS.Location = new Point(12, 0x2c);
            this.MYFkoq9RdS.Name = "cbPageBreaks";
            this.MYFkoq9RdS.Size = new Size(0x55, 0x11);
            this.MYFkoq9RdS.TabIndex = 2;
            this.MYFkoq9RdS.Text = "Page breaks";
            this.MYFkoq9RdS.UseVisualStyleBackColor = true;
            this.nQekV4vUJ4.AutoSize = true;
            this.nQekV4vUJ4.Checked = true;
            this.nQekV4vUJ4.CheckState = CheckState.Checked;
            this.nQekV4vUJ4.Location = new Point(12, 20);
            this.nQekV4vUJ4.Name = "cbWysiwyg";
            this.nQekV4vUJ4.Size = new Size(0x45, 0x11);
            this.nQekV4vUJ4.TabIndex = 1;
            this.nQekV4vUJ4.Text = "Wysiwyg";
            this.nQekV4vUJ4.UseVisualStyleBackColor = true;
            this.qqFkYiUbeo.AutoSize = true;
            this.qqFkYiUbeo.Location = new Point(12, 70);
            this.qqFkYiUbeo.Name = "lblPictures";
            this.qqFkYiUbeo.Size = new Size(0x2d, 13);
            this.qqFkYiUbeo.TabIndex = 3;
            this.qqFkYiUbeo.Text = "Pictures";
            this.nNpkphMh8y.DropDownStyle = ComboBoxStyle.DropDownList;
            this.nNpkphMh8y.FormattingEnabled = true;
            object[] items = new object[] { "None", "Metafile", "Jpeg", "Png" };
            this.nNpkphMh8y.Items.AddRange(items);
            this.nNpkphMh8y.Location = new Point(0x68, 0x41);
            this.nNpkphMh8y.Name = "cbbPictures";
            this.nNpkphMh8y.Size = new Size(0x79, 0x15);
            this.nNpkphMh8y.TabIndex = 4;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x12e);
            base.Name = "RTFExportForm";
            this.Text = "Export to Rich Text";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.kgBkg4kUhq.ResumeLayout(false);
            this.kgBkg4kUhq.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oeOk2GTcjw(object  , EventArgs  )
        {
        }
    }
}

