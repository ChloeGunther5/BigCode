namespace FastReport.Export.Csv
{
    using ApGZrGPniukHAEKUsIx;
    using BvhK1nP5wGFNfbTyi6x;
    using FastReport;
    using FastReport.Export;
    using FastReport.Utils;
    using ksPGAQdAwU01Arm0xUb;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;

    public class CSVExport : ExportBase
    {
        private byte[] AfBWI59VXu = new byte[] { 0xef, 0xbb, 0xbf };
        private IMwb4VdPQMPdd1XvOR1 CbgWg7LYF4;
        private string dmWWVasfkv = CultureInfo.CurrentCulture.TextInfo.ListSeparator;
        private System.Text.Encoding BXeWoV0HdD = System.Text.Encoding.Default;
        private bool lsOWppSK7q = false;
        private bool vlvWYpARW6 = false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            this.CbgWg7LYF4 = new IMwb4VdPQMPdd1XvOR1();
            this.CbgWg7LYF4.Dn5E5wQpQW(0.5f);
            this.CbgWg7LYF4.Nf7E7QlLaI(true);
            this.CbgWg7LYF4.jvmEOeK7D5(false);
            this.CbgWg7LYF4.E8XELO11wh(true);
            this.CbgWg7LYF4.Report = base.Report;
            this.CbgWg7LYF4.HkME9FpnIx(false);
            this.CbgWg7LYF4.U0OEW5UOjv(false);
            this.CbgWg7LYF4.DataOnly = this.lsOWppSK7q;
            this.CbgWg7LYF4.KX4jc6U37C(base.ShowProgress);
            using (ReportPage page = base.GetPage(pageNo))
            {
                this.CbgWg7LYF4.OyQjntXh2l(page);
                this.CbgWg7LYF4.LAJjiqjpD5();
                this.MrGW22RBx7(base.Stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("CsvFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MrGW22RBx7(Stream  )
        {
            StringBuilder builder = new StringBuilder((this.CbgWg7LYF4.Width * 0x40) * this.CbgWg7LYF4.Height);
            int num3 = 0;
            while (num3 < (this.CbgWg7LYF4.Height - 1))
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.CbgWg7LYF4.Width)
                    {
                        if (builder.ToString().EndsWith(this.dmWWVasfkv))
                        {
                            builder.Remove(builder.Length - 1, 1);
                        }
                        builder.AppendLine();
                        num3++;
                        break;
                    }
                    int num = this.CbgWg7LYF4.kjCCrGAU8g(num2, num3);
                    if (num != -1)
                    {
                        F2sCl6Pmk3QkymV57UT mvut = this.CbgWg7LYF4.Ua7Cc2bBei(num);
                        if (mvut.iZX2Cu65Zlv() == 0)
                        {
                            if (!this.vlvWYpARW6)
                            {
                                builder.Append("\"").Append(mvut.Text).Append("\"");
                            }
                            else
                            {
                                builder.Append(mvut.Text);
                            }
                            mvut.WQq2CrFNC9i(1);
                        }
                        builder.Append(this.dmWWVasfkv);
                    }
                    num2++;
                }
            }
            byte[] bytes = this.BXeWoV0HdD.GetBytes(builder.ToString());
             .Write(bytes, 0, bytes.Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteStr("Separator", this.Separator);
            writer.WriteBool("DataOnly", this.DataOnly);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (HMBWD8PSOH82pK6SvTr tr = new HMBWD8PSOH82pK6SvTr())
            {
                tr.Init(this);
                return (tr.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            if (ReferenceEquals(this.BXeWoV0HdD, System.Text.Encoding.UTF8))
            {
                base.Stream.Write(this.AfBWI59VXu, 0, 3);
            }
        }

        public System.Text.Encoding Encoding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BXeWoV0HdD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.BXeWoV0HdD = value;
        }

        public string Separator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dmWWVasfkv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dmWWVasfkv = value;
        }

        public bool DataOnly
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lsOWppSK7q;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lsOWppSK7q = value;
        }

        public bool NoQuotes
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vlvWYpARW6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vlvWYpARW6 = value;
        }
    }
}

