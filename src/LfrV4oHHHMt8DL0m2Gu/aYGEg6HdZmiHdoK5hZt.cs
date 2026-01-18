namespace LfrV4oHHHMt8DL0m2Gu
{
    using FastReport.Export;
    using FastReport.Export.Mht;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class aYGEg6HdZmiHdoK5hZt : BaseExportForm
    {
        private IContainer vJBm9QJ2HF;
        private GroupBox vJ2mGX7uTS;
        private CheckBox ryGm3yyy5e;
        private CheckBox a8OmWJMNil;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public aYGEg6HdZmiHdoK5hZt()
        {
            this.BUOmEcV6TN();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BUOmEcV6TN()
        {
            this.vJ2mGX7uTS = new GroupBox();
            this.a8OmWJMNil = new CheckBox();
            this.ryGm3yyy5e = new CheckBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.vJ2mGX7uTS.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.gbPageRange.Enter += new EventHandler(this.y3rmU12qsI);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0xdb);
            base.panPages.Controls.Add(this.vJ2mGX7uTS);
            base.panPages.Dock = DockStyle.None;
            base.panPages.Size = new Size(0x114, 0xda);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.vJ2mGX7uTS, 0);
            base.cbOpenAfter.Location = new Point(8, 220);
            base.btnOk.Location = new Point(0x6d, 0xf3);
            base.btnCancel.Location = new Point(0xbd, 0xf3);
            base.btnCancel.TabIndex = 1;
            this.vJ2mGX7uTS.Controls.Add(this.a8OmWJMNil);
            this.vJ2mGX7uTS.Controls.Add(this.ryGm3yyy5e);
            this.vJ2mGX7uTS.Location = new Point(8, 0x88);
            this.vJ2mGX7uTS.Name = "gbOptions";
            this.vJ2mGX7uTS.Size = new Size(260, 0x4e);
            this.vJ2mGX7uTS.TabIndex = 5;
            this.vJ2mGX7uTS.TabStop = false;
            this.vJ2mGX7uTS.Text = "Options";
            this.a8OmWJMNil.AutoSize = true;
            this.a8OmWJMNil.Checked = true;
            this.a8OmWJMNil.CheckState = CheckState.Checked;
            this.a8OmWJMNil.Location = new Point(12, 0x30);
            this.a8OmWJMNil.Name = "cbPictures";
            this.a8OmWJMNil.Size = new Size(0x40, 0x11);
            this.a8OmWJMNil.TabIndex = 3;
            this.a8OmWJMNil.Text = "Pictures";
            this.a8OmWJMNil.UseVisualStyleBackColor = true;
            this.ryGm3yyy5e.AutoSize = true;
            this.ryGm3yyy5e.Checked = true;
            this.ryGm3yyy5e.CheckState = CheckState.Checked;
            this.ryGm3yyy5e.Location = new Point(12, 0x18);
            this.ryGm3yyy5e.Name = "cbWysiwyg";
            this.ryGm3yyy5e.Size = new Size(0x45, 0x11);
            this.ryGm3yyy5e.TabIndex = 1;
            this.ryGm3yyy5e.Text = "Wysiwyg";
            this.ryGm3yyy5e.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x116);
            base.Name = "MHTExportForm";
            this.Text = "Export to MHT";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.vJ2mGX7uTS.ResumeLayout(false);
            this.vJ2mGX7uTS.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.vJBm9QJ2HF != null))
            {
                this.vJBm9QJ2HF.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            MHTExport export = base.Export as MHTExport;
            export.Wysiwyg = this.ryGm3yyy5e.Checked;
            export.Pictures = this.a8OmWJMNil.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            MHTExport export = base.Export as MHTExport;
            this.ryGm3yyy5e.Checked = export.Wysiwyg;
            this.a8OmWJMNil.Checked = export.Pictures;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Export,Mht").Get("");
            MyRes res = new MyRes("Export,Misc");
            this.vJ2mGX7uTS.Text = res.Get("Options");
            this.ryGm3yyy5e.Text = res.Get("Wysiwyg");
            this.a8OmWJMNil.Text = res.Get("Pictures");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void y3rmU12qsI(object  , EventArgs  )
        {
        }
    }
}

