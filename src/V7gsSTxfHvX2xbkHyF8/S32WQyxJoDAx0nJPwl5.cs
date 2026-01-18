namespace V7gsSTxfHvX2xbkHyF8
{
    using FastReport.Export;
    using FastReport.Export.OoXML;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class S32WQyxJoDAx0nJPwl5 : BaseExportForm
    {
        private IContainer QGk56pXT6B;
        private GroupBox GCy5BMGnT7;
        private ComboBox vhR5y9Xhpc;
        private Label jtx5ujdTlL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public S32WQyxJoDAx0nJPwl5()
        {
            this.A0y5dkDkg0();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void A0y5dkDkg0()
        {
            this.GCy5BMGnT7 = new GroupBox();
            this.jtx5ujdTlL = new Label();
            this.vhR5y9Xhpc = new ComboBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.GCy5BMGnT7.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0xc4);
            base.panPages.Controls.Add(this.GCy5BMGnT7);
            base.panPages.Size = new Size(0x114, 0xc4);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.GCy5BMGnT7, 0);
            base.cbOpenAfter.Location = new Point(8, 0xcc);
            base.btnOk.Location = new Point(0x70, 0xe4);
            base.btnCancel.Location = new Point(0xc0, 0xe4);
            base.btnCancel.TabIndex = 1;
            this.GCy5BMGnT7.Controls.Add(this.jtx5ujdTlL);
            this.GCy5BMGnT7.Controls.Add(this.vhR5y9Xhpc);
            this.GCy5BMGnT7.Location = new Point(8, 0x88);
            this.GCy5BMGnT7.Name = "gbOptions";
            this.GCy5BMGnT7.Size = new Size(260, 0x38);
            this.GCy5BMGnT7.TabIndex = 5;
            this.GCy5BMGnT7.TabStop = false;
            this.GCy5BMGnT7.Text = "Options";
            this.jtx5ujdTlL.AutoSize = true;
            this.jtx5ujdTlL.Location = new Point(12, 0x18);
            this.jtx5ujdTlL.Name = "lblImageFormat";
            this.jtx5ujdTlL.Size = new Size(0x4c, 13);
            this.jtx5ujdTlL.TabIndex = 1;
            this.jtx5ujdTlL.Text = "Image format:";
            this.vhR5y9Xhpc.DropDownStyle = ComboBoxStyle.DropDownList;
            this.vhR5y9Xhpc.FormattingEnabled = true;
            object[] items = new object[] { "Png", "Jpeg" };
            this.vhR5y9Xhpc.Items.AddRange(items);
            this.vhR5y9Xhpc.Location = new Point(0x68, 20);
            this.vhR5y9Xhpc.Name = "comboBox1";
            this.vhR5y9Xhpc.Size = new Size(0x90, 0x15);
            this.vhR5y9Xhpc.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x105);
            base.Name = "PowerPoint2007ExportForm";
            this.Text = "Export to MS Power Point";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.GCy5BMGnT7.ResumeLayout(false);
            this.GCy5BMGnT7.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.QGk56pXT6B != null))
            {
                this.QGk56pXT6B.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            (base.Export as PowerPoint2007Export).ImageFormat = (PptImageFormat) this.vhR5y9Xhpc.SelectedIndex;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            PowerPoint2007Export export = base.Export as PowerPoint2007Export;
            this.vhR5y9Xhpc.SelectedIndex = (int) export.ImageFormat;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Export,Pptx").Get("");
            MyRes res = new MyRes("Export,Misc");
            this.GCy5BMGnT7.Text = res.Get("Options");
            this.jtx5ujdTlL.Text = res.Get("Pictures");
        }
    }
}

