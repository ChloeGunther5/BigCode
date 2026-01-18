namespace LO0P9A6NEi5tOVNb5ik
{
    using FastReport.Export;
    using FastReport.Export.PS;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class aGjywe6X23djYIvRuMo : BaseExportForm
    {
        private IContainer Ugh2iKlwWiR;
        private GroupBox eML2iaWdtxi;
        private ComboBox APv2imMLemT;
        private Label lnR2i09W2qF;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public aGjywe6X23djYIvRuMo()
        {
            this.o2a2iqDMSru();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.Ugh2iKlwWiR != null))
            {
                this.Ugh2iKlwWiR.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            (base.Export as PSExport).ImageFormat = (ImageFormat) this.APv2imMLemT.SelectedIndex;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            PSExport export = base.Export as PSExport;
            this.APv2imMLemT.SelectedIndex = (int) export.ImageFormat;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Export,PS").Get("");
            MyRes res = new MyRes("Export,Misc");
            this.eML2iaWdtxi.Text = res.Get("Options");
            this.lnR2i09W2qF.Text = res.Get("Pictures");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void o2a2iqDMSru()
        {
            this.eML2iaWdtxi = new GroupBox();
            this.lnR2i09W2qF = new Label();
            this.APv2imMLemT = new ComboBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.eML2iaWdtxi.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0xc4);
            base.panPages.Controls.Add(this.eML2iaWdtxi);
            base.panPages.Size = new Size(0x114, 0xc4);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.eML2iaWdtxi, 0);
            base.cbOpenAfter.Location = new Point(8, 0xcc);
            base.btnOk.Location = new Point(0x70, 0xe4);
            base.btnCancel.Location = new Point(0xc0, 0xe4);
            base.btnCancel.TabIndex = 1;
            this.eML2iaWdtxi.Controls.Add(this.lnR2i09W2qF);
            this.eML2iaWdtxi.Controls.Add(this.APv2imMLemT);
            this.eML2iaWdtxi.Location = new Point(8, 0x88);
            this.eML2iaWdtxi.Name = "gbOptions";
            this.eML2iaWdtxi.Size = new Size(260, 0x38);
            this.eML2iaWdtxi.TabIndex = 5;
            this.eML2iaWdtxi.TabStop = false;
            this.eML2iaWdtxi.Text = "Options";
            this.lnR2i09W2qF.AutoSize = true;
            this.lnR2i09W2qF.Location = new Point(12, 0x18);
            this.lnR2i09W2qF.Name = "lblImageFormat";
            this.lnR2i09W2qF.Size = new Size(0x4c, 13);
            this.lnR2i09W2qF.TabIndex = 1;
            this.lnR2i09W2qF.Text = "Image format:";
            this.APv2imMLemT.DropDownStyle = ComboBoxStyle.DropDownList;
            this.APv2imMLemT.FormattingEnabled = true;
            object[] items = new object[] { "Png", "Jpeg" };
            this.APv2imMLemT.Items.AddRange(items);
            this.APv2imMLemT.Location = new Point(0x68, 20);
            this.APv2imMLemT.Name = "comboBox1";
            this.APv2imMLemT.Size = new Size(0x90, 0x15);
            this.APv2imMLemT.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x105);
            base.Name = "SVGExportForm";
            this.Text = "Export to PostScript";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.eML2iaWdtxi.ResumeLayout(false);
            this.eML2iaWdtxi.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

