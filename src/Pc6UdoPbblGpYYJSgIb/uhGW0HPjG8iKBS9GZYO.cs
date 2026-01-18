namespace Pc6UdoPbblGpYYJSgIb
{
    using FastReport.Export;
    using FastReport.Export.Dbf;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Globalization;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;

    internal class uhGW0HPjG8iKBS9GZYO : BaseExportForm
    {
        private IContainer ta92sHHITnQ;
        private GroupBox hHD2sxd5LCP;
        private ComboBox VuW2sfoxNjY;
        private Label JUf2sQx6XIO;
        private CheckBox Gvy2sdGE6RH;
        private Label sjP2s6ftFhL;
        private TextBox vOV2sBn4QvZ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public uhGW0HPjG8iKBS9GZYO()
        {
            this.PYO2sP1gbHN();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.ta92sHHITnQ != null))
            {
                this.ta92sHHITnQ.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            DBFExport export = base.Export as DBFExport;
            if (this.VuW2sfoxNjY.SelectedIndex == 0)
            {
                export.Encoding = Encoding.Default;
            }
            else if (this.VuW2sfoxNjY.SelectedIndex == 1)
            {
                export.Encoding = Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage);
            }
            export.FieldNames = this.vOV2sBn4QvZ.Text;
            export.DataOnly = this.Gvy2sdGE6RH.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            DBFExport export = base.Export as DBFExport;
            if (ReferenceEquals(export.Encoding, Encoding.Default))
            {
                this.VuW2sfoxNjY.SelectedIndex = 0;
            }
            else if (ReferenceEquals(export.Encoding, Encoding.GetEncoding(CultureInfo.CurrentCulture.TextInfo.OEMCodePage)))
            {
                this.VuW2sfoxNjY.SelectedIndex = 1;
            }
            this.vOV2sBn4QvZ.Text = export.FieldNames;
            this.Gvy2sdGE6RH.Checked = export.DataOnly;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Export,Dbf");
            this.Text = res.Get("");
            this.JUf2sQx6XIO.Text = res.Get("Codepage");
            this.VuW2sfoxNjY.Items[0] = res.Get("Default");
            this.VuW2sfoxNjY.Items[1] = res.Get("OEM");
            this.sjP2s6ftFhL.Text = res.Get("FieldNames");
            this.Gvy2sdGE6RH.Text = res.Get("DataOnly");
            this.hHD2sxd5LCP.Text = new MyRes("Export,Misc").Get("Options");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PYO2sP1gbHN()
        {
            this.hHD2sxd5LCP = new GroupBox();
            this.Gvy2sdGE6RH = new CheckBox();
            this.VuW2sfoxNjY = new ComboBox();
            this.JUf2sQx6XIO = new Label();
            this.vOV2sBn4QvZ = new TextBox();
            this.sjP2s6ftFhL = new Label();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.hHD2sxd5LCP.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Controls.Add(base.panPages);
            base.pcPages.HighlightPageIndex = -1;
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Name = "pcPages";
            base.pcPages.SelectorWidth = 0;
            base.pcPages.Size = new Size(0x114, 0x110);
            base.pcPages.TabIndex = 1;
            base.pcPages.Text = "pageControl1";
            base.panPages.Controls.Add(this.hHD2sxd5LCP);
            base.panPages.Dock = DockStyle.None;
            base.panPages.Size = new Size(0x114, 0x10c);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.hHD2sxd5LCP, 0);
            base.cbOpenAfter.Location = new Point(12, 0x111);
            base.btnOk.Location = new Point(0x6c, 0x128);
            base.btnCancel.Location = new Point(0xbd, 0x128);
            base.btnCancel.TabIndex = 1;
            this.hHD2sxd5LCP.Controls.Add(this.sjP2s6ftFhL);
            this.hHD2sxd5LCP.Controls.Add(this.vOV2sBn4QvZ);
            this.hHD2sxd5LCP.Controls.Add(this.Gvy2sdGE6RH);
            this.hHD2sxd5LCP.Controls.Add(this.VuW2sfoxNjY);
            this.hHD2sxd5LCP.Controls.Add(this.JUf2sQx6XIO);
            this.hHD2sxd5LCP.Location = new Point(8, 0x88);
            this.hHD2sxd5LCP.Name = "gbOptions";
            this.hHD2sxd5LCP.Size = new Size(260, 0x80);
            this.hHD2sxd5LCP.TabIndex = 5;
            this.hHD2sxd5LCP.TabStop = false;
            this.hHD2sxd5LCP.Text = "Options";
            this.Gvy2sdGE6RH.AutoSize = true;
            this.Gvy2sdGE6RH.Location = new Point(12, 100);
            this.Gvy2sdGE6RH.Name = "cbDataOnly";
            this.Gvy2sdGE6RH.Size = new Size(0x48, 0x11);
            this.Gvy2sdGE6RH.TabIndex = 9;
            this.Gvy2sdGE6RH.Text = "Data only";
            this.Gvy2sdGE6RH.UseVisualStyleBackColor = true;
            this.VuW2sfoxNjY.DropDownStyle = ComboBoxStyle.DropDownList;
            this.VuW2sfoxNjY.FormattingEnabled = true;
            object[] items = new object[] { "Default", "OEM" };
            this.VuW2sfoxNjY.Items.AddRange(items);
            this.VuW2sfoxNjY.Location = new Point(0x68, 20);
            this.VuW2sfoxNjY.Name = "cbbCodepage";
            this.VuW2sfoxNjY.Size = new Size(0x90, 0x15);
            this.VuW2sfoxNjY.TabIndex = 8;
            this.JUf2sQx6XIO.AutoSize = true;
            this.JUf2sQx6XIO.Location = new Point(12, 0x18);
            this.JUf2sQx6XIO.Name = "lblCodepage";
            this.JUf2sQx6XIO.Size = new Size(0x38, 13);
            this.JUf2sQx6XIO.TabIndex = 7;
            this.JUf2sQx6XIO.Text = "Codepage";
            this.vOV2sBn4QvZ.Location = new Point(12, 0x44);
            this.vOV2sBn4QvZ.Name = "tbFieldNames";
            this.vOV2sBn4QvZ.Size = new Size(0xec, 20);
            this.vOV2sBn4QvZ.TabIndex = 10;
            this.sjP2s6ftFhL.AutoSize = true;
            this.sjP2s6ftFhL.Location = new Point(12, 0x30);
            this.sjP2s6ftFhL.Name = "lblFieldNames";
            this.sjP2s6ftFhL.Size = new Size(0xca, 13);
            this.sjP2s6ftFhL.TabIndex = 11;
            this.sjP2s6ftFhL.Text = "Field names (for example, Field1;Field2):";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x14b);
            base.Name = "DbfExportForm";
            this.Text = "Export to dBase";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.hHD2sxd5LCP.ResumeLayout(false);
            this.hHD2sxd5LCP.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

