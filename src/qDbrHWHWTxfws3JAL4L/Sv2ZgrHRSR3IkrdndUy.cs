namespace qDbrHWHWTxfws3JAL4L
{
    using FastReport.Export;
    using FastReport.Export.Svg;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class Sv2ZgrHRSR3IkrdndUy : BaseExportForm
    {
        private IContainer ViVyvPZtSY;
        private GroupBox VMYyNNMYbk;
        private ComboBox d1AyLLKvmR;
        private Label n9xyTqx3On;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Sv2ZgrHRSR3IkrdndUy()
        {
            this.MauyOHwewx();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.ViVyvPZtSY != null))
            {
                this.ViVyvPZtSY.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            (base.Export as SVGExport).ImageFormat = (SVGImageFormat) this.d1AyLLKvmR.SelectedIndex;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            SVGExport export = base.Export as SVGExport;
            this.d1AyLLKvmR.SelectedIndex = (int) export.ImageFormat;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Export,SVG").Get("");
            MyRes res = new MyRes("Export,Misc");
            this.VMYyNNMYbk.Text = res.Get("Options");
            this.n9xyTqx3On.Text = res.Get("Pictures");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MauyOHwewx()
        {
            this.VMYyNNMYbk = new GroupBox();
            this.n9xyTqx3On = new Label();
            this.d1AyLLKvmR = new ComboBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.VMYyNNMYbk.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0xc4);
            base.panPages.Controls.Add(this.VMYyNNMYbk);
            base.panPages.Size = new Size(0x114, 0xc4);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.VMYyNNMYbk, 0);
            base.cbOpenAfter.Location = new Point(8, 0xcc);
            base.btnOk.Location = new Point(0x70, 0xe4);
            base.btnCancel.Location = new Point(0xc0, 0xe4);
            base.btnCancel.TabIndex = 1;
            this.VMYyNNMYbk.Controls.Add(this.n9xyTqx3On);
            this.VMYyNNMYbk.Controls.Add(this.d1AyLLKvmR);
            this.VMYyNNMYbk.Location = new Point(8, 0x88);
            this.VMYyNNMYbk.Name = "gbOptions";
            this.VMYyNNMYbk.Size = new Size(260, 0x38);
            this.VMYyNNMYbk.TabIndex = 5;
            this.VMYyNNMYbk.TabStop = false;
            this.VMYyNNMYbk.Text = "Options";
            this.n9xyTqx3On.AutoSize = true;
            this.n9xyTqx3On.Location = new Point(12, 0x18);
            this.n9xyTqx3On.Name = "lblImageFormat";
            this.n9xyTqx3On.Size = new Size(0x4c, 13);
            this.n9xyTqx3On.TabIndex = 1;
            this.n9xyTqx3On.Text = "Image format:";
            this.d1AyLLKvmR.DropDownStyle = ComboBoxStyle.DropDownList;
            this.d1AyLLKvmR.FormattingEnabled = true;
            object[] items = new object[] { "Png", "Jpeg" };
            this.d1AyLLKvmR.Items.AddRange(items);
            this.d1AyLLKvmR.Location = new Point(0x68, 20);
            this.d1AyLLKvmR.Name = "comboBox1";
            this.d1AyLLKvmR.Size = new Size(0x90, 0x15);
            this.d1AyLLKvmR.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x105);
            base.Name = "SVGExportForm";
            this.Text = "Export to SVG";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.VMYyNNMYbk.ResumeLayout(false);
            this.VMYyNNMYbk.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

