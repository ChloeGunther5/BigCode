namespace DOOX0Td2uR1kbgB4j6p
{
    using FastReport.Export;
    using FastReport.Export.XAML;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class dX9wwjdfLbq4pwpwNgW : BaseExportForm
    {
        private IContainer C6O3q9ek6V;
        private GroupBox r4w3KUGb7F;
        private ComboBox ygc3aKAGyh;
        private Label Y6X3mGHpuF;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public dX9wwjdfLbq4pwpwNgW()
        {
            this.aEu3DoqFM0();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aEu3DoqFM0()
        {
            this.r4w3KUGb7F = new GroupBox();
            this.Y6X3mGHpuF = new Label();
            this.ygc3aKAGyh = new ComboBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.r4w3KUGb7F.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0xc4);
            base.panPages.Controls.Add(this.r4w3KUGb7F);
            base.panPages.Size = new Size(0x114, 0xc4);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.r4w3KUGb7F, 0);
            base.cbOpenAfter.Location = new Point(8, 0xcc);
            base.btnOk.Location = new Point(0x70, 0xe4);
            base.btnCancel.Location = new Point(0xc0, 0xe4);
            base.btnCancel.TabIndex = 1;
            this.r4w3KUGb7F.Controls.Add(this.Y6X3mGHpuF);
            this.r4w3KUGb7F.Controls.Add(this.ygc3aKAGyh);
            this.r4w3KUGb7F.Location = new Point(8, 0x88);
            this.r4w3KUGb7F.Name = "gbOptions";
            this.r4w3KUGb7F.Size = new Size(260, 0x38);
            this.r4w3KUGb7F.TabIndex = 5;
            this.r4w3KUGb7F.TabStop = false;
            this.r4w3KUGb7F.Text = "Options";
            this.Y6X3mGHpuF.AutoSize = true;
            this.Y6X3mGHpuF.Location = new Point(12, 0x18);
            this.Y6X3mGHpuF.Name = "lblImageFormat";
            this.Y6X3mGHpuF.Size = new Size(0x4c, 13);
            this.Y6X3mGHpuF.TabIndex = 1;
            this.Y6X3mGHpuF.Text = "Image format:";
            this.ygc3aKAGyh.DropDownStyle = ComboBoxStyle.DropDownList;
            this.ygc3aKAGyh.FormattingEnabled = true;
            object[] items = new object[] { "Png", "Jpeg" };
            this.ygc3aKAGyh.Items.AddRange(items);
            this.ygc3aKAGyh.Location = new Point(0x68, 20);
            this.ygc3aKAGyh.Name = "comboBox1";
            this.ygc3aKAGyh.Size = new Size(0x90, 0x15);
            this.ygc3aKAGyh.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x105);
            base.Name = "XAMLExportForm";
            this.Text = "Export to XAML";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.r4w3KUGb7F.ResumeLayout(false);
            this.r4w3KUGb7F.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.C6O3q9ek6V != null))
            {
                this.C6O3q9ek6V.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            (base.Export as XAMLExport).ImageFormat = (XamlImageFormat) this.ygc3aKAGyh.SelectedIndex;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            XAMLExport export = base.Export as XAMLExport;
            this.ygc3aKAGyh.SelectedIndex = (int) export.ImageFormat;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Export,Xaml").Get("");
            MyRes res = new MyRes("Export,Misc");
            this.r4w3KUGb7F.Text = res.Get("Options");
            this.Y6X3mGHpuF.Text = res.Get("Pictures");
        }
    }
}

