namespace GWt0XlROtNSvBxgKE45
{
    using FastReport.Export;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class FtrcXNRtbktrduJ9ejm : BaseExportForm
    {
        private IContainer hgtIH5wA439;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FtrcXNRtbktrduJ9ejm()
        {
            this.B9TIH8iBTHr();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void B9TIH8iBTHr()
        {
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0x88);
            base.panPages.Size = new Size(0x114, 0x88);
            base.cbOpenAfter.Location = new Point(8, 0x90);
            base.btnOk.Location = new Point(0x70, 0xa8);
            base.btnCancel.Location = new Point(0xc0, 0xa8);
            base.btnCancel.TabIndex = 1;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0xc9);
            base.Name = "XpsExportForm";
            this.Text = "Export to MS XPS document";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.hgtIH5wA439 != null))
            {
                this.hgtIH5wA439.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Export,Xps").Get("");
        }
    }
}

