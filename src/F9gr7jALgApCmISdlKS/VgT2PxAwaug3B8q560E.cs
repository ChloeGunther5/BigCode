namespace F9gr7jALgApCmISdlKS
{
    using FastReport.Export;
    using FastReport.Export.Xml;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class VgT2PxAwaug3B8q560E : BaseExportForm
    {
        private IContainer SCS2WyFKpXn;
        private GroupBox iTh2WujhWVC;
        private CheckBox N8g2WrBsjUm;
        private CheckBox fEd2WcMGxgI;
        private CheckBox GJt2WJFEwGF;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public VgT2PxAwaug3B8q560E()
        {
            this.oHy2W6fNbVv();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.SCS2WyFKpXn != null))
            {
                this.SCS2WyFKpXn.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            XMLExport export = base.Export as XMLExport;
            export.Wysiwyg = this.N8g2WrBsjUm.Checked;
            export.PageBreaks = this.fEd2WcMGxgI.Checked;
            export.DataOnly = this.GJt2WJFEwGF.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            XMLExport export = base.Export as XMLExport;
            this.N8g2WrBsjUm.Checked = export.Wysiwyg;
            this.fEd2WcMGxgI.Checked = export.PageBreaks;
            this.GJt2WJFEwGF.Checked = export.DataOnly;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Export,Xml").Get("");
            MyRes res = new MyRes("Export,Misc");
            this.iTh2WujhWVC.Text = res.Get("Options");
            this.N8g2WrBsjUm.Text = res.Get("Wysiwyg");
            this.fEd2WcMGxgI.Text = res.Get("PageBreaks");
            this.GJt2WJFEwGF.Text = Res.Get("Export,Csv,DataOnly");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OCC2WBqVPSu(object  , EventArgs  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oHy2W6fNbVv()
        {
            this.iTh2WujhWVC = new GroupBox();
            this.fEd2WcMGxgI = new CheckBox();
            this.N8g2WrBsjUm = new CheckBox();
            this.GJt2WJFEwGF = new CheckBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.iTh2WujhWVC.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.gbPageRange.Enter += new EventHandler(this.OCC2WBqVPSu);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 240);
            base.panPages.Controls.Add(this.iTh2WujhWVC);
            base.panPages.Size = new Size(0x114, 240);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.iTh2WujhWVC, 0);
            base.cbOpenAfter.Location = new Point(8, 0xf4);
            base.btnOk.Location = new Point(0x70, 0x10c);
            base.btnCancel.Location = new Point(0xc0, 0x10c);
            base.btnCancel.TabIndex = 1;
            this.iTh2WujhWVC.Controls.Add(this.GJt2WJFEwGF);
            this.iTh2WujhWVC.Controls.Add(this.fEd2WcMGxgI);
            this.iTh2WujhWVC.Controls.Add(this.N8g2WrBsjUm);
            this.iTh2WujhWVC.Location = new Point(8, 0x88);
            this.iTh2WujhWVC.Name = "gbOptions";
            this.iTh2WujhWVC.Size = new Size(260, 0x60);
            this.iTh2WujhWVC.TabIndex = 5;
            this.iTh2WujhWVC.TabStop = false;
            this.iTh2WujhWVC.Text = "Options";
            this.fEd2WcMGxgI.AutoSize = true;
            this.fEd2WcMGxgI.Checked = true;
            this.fEd2WcMGxgI.CheckState = CheckState.Checked;
            this.fEd2WcMGxgI.Location = new Point(12, 0x2c);
            this.fEd2WcMGxgI.Name = "cbPageBreaks";
            this.fEd2WcMGxgI.Size = new Size(0x55, 0x11);
            this.fEd2WcMGxgI.TabIndex = 2;
            this.fEd2WcMGxgI.Text = "Page breaks";
            this.fEd2WcMGxgI.UseVisualStyleBackColor = true;
            this.N8g2WrBsjUm.AutoSize = true;
            this.N8g2WrBsjUm.Checked = true;
            this.N8g2WrBsjUm.CheckState = CheckState.Checked;
            this.N8g2WrBsjUm.Location = new Point(12, 20);
            this.N8g2WrBsjUm.Name = "cbWysiwyg";
            this.N8g2WrBsjUm.Size = new Size(0x45, 0x11);
            this.N8g2WrBsjUm.TabIndex = 1;
            this.N8g2WrBsjUm.Text = "Wysiwyg";
            this.N8g2WrBsjUm.UseVisualStyleBackColor = true;
            this.GJt2WJFEwGF.AutoSize = true;
            this.GJt2WJFEwGF.Location = new Point(12, 0x44);
            this.GJt2WJFEwGF.Name = "cbDataOnly";
            this.GJt2WJFEwGF.Size = new Size(0x48, 0x11);
            this.GJt2WJFEwGF.TabIndex = 3;
            this.GJt2WJFEwGF.Text = "Data only";
            this.GJt2WJFEwGF.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x12d);
            base.Name = "XMLExportForm";
            this.Text = "Export to XML";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.iTh2WujhWVC.ResumeLayout(false);
            this.iTh2WujhWVC.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

