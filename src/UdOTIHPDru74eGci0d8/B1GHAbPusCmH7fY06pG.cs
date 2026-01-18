namespace UdOTIHPDru74eGci0d8
{
    using FastReport.Export;
    using FastReport.Export.Odf;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class B1GHAbPusCmH7fY06pG : BaseExportForm
    {
        private IContainer MwJ2TlHQPeB;
        private GroupBox LOU2TkUkc9g;
        private CheckBox K4U2T8AktYH;
        private CheckBox dxm2T5Q3Bl0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public B1GHAbPusCmH7fY06pG()
        {
            this.Vgm2TAh25v7();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AbO2TYHqYbU(object  , EventArgs  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.MwJ2TlHQPeB != null))
            {
                this.MwJ2TlHQPeB.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            ODFExport export = base.Export as ODFExport;
            export.Wysiwyg = this.K4U2T8AktYH.Checked;
            export.PageBreaks = this.dxm2T5Q3Bl0.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            this.Text = new MyRes("Export," + ((  is ODSExport) ? "Ods" : "Odt")).Get("");
            ODFExport export = base.Export as ODFExport;
            this.K4U2T8AktYH.Checked = export.Wysiwyg;
            this.dxm2T5Q3Bl0.Checked = export.PageBreaks;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Export,Misc");
            this.LOU2TkUkc9g.Text = res.Get("Options");
            this.K4U2T8AktYH.Text = res.Get("Wysiwyg");
            this.dxm2T5Q3Bl0.Text = res.Get("PageBreaks");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Vgm2TAh25v7()
        {
            this.LOU2TkUkc9g = new GroupBox();
            this.dxm2T5Q3Bl0 = new CheckBox();
            this.K4U2T8AktYH = new CheckBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.LOU2TkUkc9g.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.gbPageRange.Enter += new EventHandler(this.AbO2TYHqYbU);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0xd8);
            base.panPages.Controls.Add(this.LOU2TkUkc9g);
            base.panPages.Size = new Size(0x114, 0xd8);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.LOU2TkUkc9g, 0);
            base.cbOpenAfter.Location = new Point(8, 220);
            base.btnOk.Location = new Point(0x70, 0xf4);
            base.btnCancel.Location = new Point(0xc0, 0xf4);
            base.btnCancel.TabIndex = 1;
            this.LOU2TkUkc9g.Controls.Add(this.dxm2T5Q3Bl0);
            this.LOU2TkUkc9g.Controls.Add(this.K4U2T8AktYH);
            this.LOU2TkUkc9g.Location = new Point(8, 0x88);
            this.LOU2TkUkc9g.Name = "gbOptions";
            this.LOU2TkUkc9g.Size = new Size(260, 0x48);
            this.LOU2TkUkc9g.TabIndex = 5;
            this.LOU2TkUkc9g.TabStop = false;
            this.LOU2TkUkc9g.Text = "Options";
            this.dxm2T5Q3Bl0.AutoSize = true;
            this.dxm2T5Q3Bl0.Checked = true;
            this.dxm2T5Q3Bl0.CheckState = CheckState.Checked;
            this.dxm2T5Q3Bl0.Location = new Point(12, 0x2c);
            this.dxm2T5Q3Bl0.Name = "cbPageBreaks";
            this.dxm2T5Q3Bl0.Size = new Size(0x55, 0x11);
            this.dxm2T5Q3Bl0.TabIndex = 2;
            this.dxm2T5Q3Bl0.Text = "Page breaks";
            this.dxm2T5Q3Bl0.UseVisualStyleBackColor = true;
            this.K4U2T8AktYH.AutoSize = true;
            this.K4U2T8AktYH.Checked = true;
            this.K4U2T8AktYH.CheckState = CheckState.Checked;
            this.K4U2T8AktYH.Location = new Point(12, 20);
            this.K4U2T8AktYH.Name = "cbWysiwyg";
            this.K4U2T8AktYH.Size = new Size(0x45, 0x11);
            this.K4U2T8AktYH.TabIndex = 1;
            this.K4U2T8AktYH.Text = "Wysiwyg";
            this.K4U2T8AktYH.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x115);
            base.Name = "ODFExportForm";
            this.Text = "Export to Open Office";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.LOU2TkUkc9g.ResumeLayout(false);
            this.LOU2TkUkc9g.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

