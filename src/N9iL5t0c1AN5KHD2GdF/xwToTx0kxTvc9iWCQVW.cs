namespace N9iL5t0c1AN5KHD2GdF
{
    using FastReport.Export;
    using FastReport.Export.Ppml;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class xwToTx0kxTvc9iWCQVW : BaseExportForm
    {
        private IContainer dko2rNeVWrq;
        private GroupBox Qij2rLZN6ZV;
        private ComboBox lEe2rTpaZF6;
        private Label tiO2rsOckXd;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public xwToTx0kxTvc9iWCQVW()
        {
            this.kQr2rv5deNT();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.dko2rNeVWrq != null))
            {
                this.dko2rNeVWrq.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            (base.Export as PPMLExport).ImageFormat = (PPMLImageFormat) this.lEe2rTpaZF6.SelectedIndex;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            PPMLExport export = base.Export as PPMLExport;
            this.lEe2rTpaZF6.SelectedIndex = (int) export.ImageFormat;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kQr2rv5deNT()
        {
            this.Qij2rLZN6ZV = new GroupBox();
            this.tiO2rsOckXd = new Label();
            this.lEe2rTpaZF6 = new ComboBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.Qij2rLZN6ZV.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0xc4);
            base.panPages.Controls.Add(this.Qij2rLZN6ZV);
            base.panPages.Size = new Size(0x114, 0xc4);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.Qij2rLZN6ZV, 0);
            base.cbOpenAfter.Location = new Point(8, 0xcc);
            base.btnOk.Location = new Point(0x70, 0xe4);
            base.btnCancel.Location = new Point(0xc0, 0xe4);
            base.btnCancel.TabIndex = 1;
            this.Qij2rLZN6ZV.Controls.Add(this.tiO2rsOckXd);
            this.Qij2rLZN6ZV.Controls.Add(this.lEe2rTpaZF6);
            this.Qij2rLZN6ZV.Location = new Point(8, 0x88);
            this.Qij2rLZN6ZV.Name = "gbOptions";
            this.Qij2rLZN6ZV.Size = new Size(260, 0x38);
            this.Qij2rLZN6ZV.TabIndex = 5;
            this.Qij2rLZN6ZV.TabStop = false;
            this.Qij2rLZN6ZV.Text = "Options";
            this.tiO2rsOckXd.AutoSize = true;
            this.tiO2rsOckXd.Location = new Point(12, 0x18);
            this.tiO2rsOckXd.Name = "lblImageFormat";
            this.tiO2rsOckXd.Size = new Size(0x4c, 13);
            this.tiO2rsOckXd.TabIndex = 1;
            this.tiO2rsOckXd.Text = "Image format:";
            this.lEe2rTpaZF6.DropDownStyle = ComboBoxStyle.DropDownList;
            this.lEe2rTpaZF6.FormattingEnabled = true;
            object[] items = new object[] { "Png", "Jpeg" };
            this.lEe2rTpaZF6.Items.AddRange(items);
            this.lEe2rTpaZF6.Location = new Point(0x68, 20);
            this.lEe2rTpaZF6.Name = "comboBox1";
            this.lEe2rTpaZF6.Size = new Size(0x90, 0x15);
            this.lEe2rTpaZF6.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x105);
            base.Name = "SVGExportForm";
            this.Text = "Export to PPML";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.Qij2rLZN6ZV.ResumeLayout(false);
            this.Qij2rLZN6ZV.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Export,PPML").Get("");
            MyRes res = new MyRes("Export,Misc");
            this.Qij2rLZN6ZV.Text = res.Get("Options");
            this.tiO2rsOckXd.Text = res.Get("Pictures");
        }
    }
}

