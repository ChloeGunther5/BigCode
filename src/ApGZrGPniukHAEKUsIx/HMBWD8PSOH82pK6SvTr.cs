namespace ApGZrGPniukHAEKUsIx
{
    using FastReport.Export;
    using FastReport.Export.Csv;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;

    internal class HMBWD8PSOH82pK6SvTr : BaseExportForm
    {
        private IContainer UVW2j62O9r1;
        private GroupBox vvy2jBIK7fT;
        private TextBox qJh2jyRZcT4;
        private Label fRG2ju7NU3P;
        private ComboBox uEA2jrf3lA5;
        private Label Y8q2jcX5tP6;
        private CheckBox i9d2jJRD1Yu;
        private CheckBox iK32jzgaKvs;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HMBWD8PSOH82pK6SvTr()
        {
            this.w2X2jd9XxVv();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.UVW2j62O9r1 != null))
            {
                this.UVW2j62O9r1.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            CSVExport export = base.Export as CSVExport;
            export.Separator = this.qJh2jyRZcT4.Text;
            if (this.uEA2jrf3lA5.SelectedIndex == 0)
            {
                export.Encoding = Encoding.Default;
            }
            else if (this.uEA2jrf3lA5.SelectedIndex == 1)
            {
                export.Encoding = Encoding.UTF8;
            }
            else if (this.uEA2jrf3lA5.SelectedIndex == 2)
            {
                export.Encoding = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
            }
            export.DataOnly = this.i9d2jJRD1Yu.Checked;
            export.NoQuotes = this.iK32jzgaKvs.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            CSVExport export = base.Export as CSVExport;
            this.qJh2jyRZcT4.Text = export.Separator;
            if (ReferenceEquals(export.Encoding, Encoding.Default))
            {
                this.uEA2jrf3lA5.SelectedIndex = 0;
            }
            else if (ReferenceEquals(export.Encoding, Encoding.UTF8))
            {
                this.uEA2jrf3lA5.SelectedIndex = 1;
            }
            else if (ReferenceEquals(export.Encoding, Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage)))
            {
                this.uEA2jrf3lA5.SelectedIndex = 2;
            }
            this.i9d2jJRD1Yu.Checked = export.DataOnly;
            this.iK32jzgaKvs.Checked = export.NoQuotes;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Export,Csv");
            this.Text = res.Get("");
            this.fRG2ju7NU3P.Text = res.Get("Separator");
            this.Y8q2jcX5tP6.Text = res.Get("Codepage");
            this.uEA2jrf3lA5.Items[0] = res.Get("Default");
            this.uEA2jrf3lA5.Items[1] = res.Get("Unicode");
            this.uEA2jrf3lA5.Items[2] = res.Get("OEM");
            this.i9d2jJRD1Yu.Text = res.Get("DataOnly");
            this.vvy2jBIK7fT.Text = new MyRes("Export,Misc").Get("Options");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void w2X2jd9XxVv()
        {
            this.vvy2jBIK7fT = new GroupBox();
            this.i9d2jJRD1Yu = new CheckBox();
            this.uEA2jrf3lA5 = new ComboBox();
            this.Y8q2jcX5tP6 = new Label();
            this.qJh2jyRZcT4 = new TextBox();
            this.fRG2ju7NU3P = new Label();
            this.iK32jzgaKvs = new CheckBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.vvy2jBIK7fT.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Controls.Add(base.panPages);
            base.pcPages.HighlightPageIndex = -1;
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Name = "pcPages";
            base.pcPages.SelectorWidth = 0;
            base.pcPages.Size = new Size(0x114, 0xef);
            base.pcPages.TabIndex = 1;
            base.pcPages.Text = "pageControl1";
            base.panPages.Controls.Add(this.vvy2jBIK7fT);
            base.panPages.Dock = DockStyle.None;
            base.panPages.Size = new Size(0x114, 0xef);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.vvy2jBIK7fT, 0);
            base.cbOpenAfter.Location = new Point(8, 0xf8);
            base.btnOk.Location = new Point(0x70, 0x110);
            base.btnCancel.Location = new Point(0xc0, 0x110);
            base.btnCancel.TabIndex = 1;
            this.vvy2jBIK7fT.Controls.Add(this.iK32jzgaKvs);
            this.vvy2jBIK7fT.Controls.Add(this.i9d2jJRD1Yu);
            this.vvy2jBIK7fT.Controls.Add(this.uEA2jrf3lA5);
            this.vvy2jBIK7fT.Controls.Add(this.Y8q2jcX5tP6);
            this.vvy2jBIK7fT.Controls.Add(this.qJh2jyRZcT4);
            this.vvy2jBIK7fT.Controls.Add(this.fRG2ju7NU3P);
            this.vvy2jBIK7fT.Location = new Point(8, 0x88);
            this.vvy2jBIK7fT.Name = "gbOptions";
            this.vvy2jBIK7fT.Size = new Size(260, 0x65);
            this.vvy2jBIK7fT.TabIndex = 5;
            this.vvy2jBIK7fT.TabStop = false;
            this.vvy2jBIK7fT.Text = "Options";
            this.i9d2jJRD1Yu.AutoSize = true;
            this.i9d2jJRD1Yu.Location = new Point(12, 0x4c);
            this.i9d2jJRD1Yu.Name = "cbDataOnly";
            this.i9d2jJRD1Yu.Size = new Size(0x48, 0x11);
            this.i9d2jJRD1Yu.TabIndex = 9;
            this.i9d2jJRD1Yu.Text = "Data only";
            this.i9d2jJRD1Yu.UseVisualStyleBackColor = true;
            this.uEA2jrf3lA5.DropDownStyle = ComboBoxStyle.DropDownList;
            this.uEA2jrf3lA5.FormattingEnabled = true;
            object[] items = new object[] { "Default", "Unicode", "OEM" };
            this.uEA2jrf3lA5.Items.AddRange(items);
            this.uEA2jrf3lA5.Location = new Point(0x5c, 0x2c);
            this.uEA2jrf3lA5.Name = "cbbCodepage";
            this.uEA2jrf3lA5.Size = new Size(0x79, 0x15);
            this.uEA2jrf3lA5.TabIndex = 8;
            this.Y8q2jcX5tP6.AutoSize = true;
            this.Y8q2jcX5tP6.Location = new Point(12, 0x30);
            this.Y8q2jcX5tP6.Name = "lblCodepage";
            this.Y8q2jcX5tP6.Size = new Size(0x38, 13);
            this.Y8q2jcX5tP6.TabIndex = 7;
            this.Y8q2jcX5tP6.Text = "Codepage";
            this.qJh2jyRZcT4.Location = new Point(0x5c, 0x10);
            this.qJh2jyRZcT4.Name = "tbSeparator";
            this.qJh2jyRZcT4.Size = new Size(0x18, 20);
            this.qJh2jyRZcT4.TabIndex = 6;
            this.qJh2jyRZcT4.Text = ";";
            this.qJh2jyRZcT4.TextAlign = HorizontalAlignment.Center;
            this.fRG2ju7NU3P.AutoSize = true;
            this.fRG2ju7NU3P.Location = new Point(12, 20);
            this.fRG2ju7NU3P.Name = "lblSeparator";
            this.fRG2ju7NU3P.Size = new Size(0x37, 13);
            this.fRG2ju7NU3P.TabIndex = 5;
            this.fRG2ju7NU3P.Text = "Separator";
            this.iK32jzgaKvs.AutoSize = true;
            this.iK32jzgaKvs.Location = new Point(0x7e, 0x4c);
            this.iK32jzgaKvs.Name = "cbNoQuotes";
            this.iK32jzgaKvs.Size = new Size(0x4d, 0x11);
            this.iK32jzgaKvs.TabIndex = 10;
            this.iK32jzgaKvs.Text = "Disable quotation marks";
            this.iK32jzgaKvs.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x131);
            base.Name = "CsvExportForm";
            this.Text = "Export to CSV";
            base.Controls.SetChildIndex(base.pcPages, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.cbOpenAfter, 0);
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.vvy2jBIK7fT.ResumeLayout(false);
            this.vvy2jBIK7fT.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

