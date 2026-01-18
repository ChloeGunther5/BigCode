namespace FastReport.Export.Dbf
{
    using BvhK1nP5wGFNfbTyi6x;
    using FastReport;
    using FastReport.Export;
    using FastReport.Utils;
    using ksPGAQdAwU01Arm0xUb;
    using Pc6UdoPbblGpYYJSgIb;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;

    public class DBFExport : ExportBase
    {
        private IMwb4VdPQMPdd1XvOR1 IX12hBpXNBB;
        private System.Text.Encoding jIN2hy5Gm8c = System.Text.Encoding.Default;
        private bool iMV2huyybgp = false;
        private string xXY2hrfRoCj = "";
        private List<byte> ape2hcRZ3Ld = new List<byte>();
        private List<Record> XL02hJZBtUg = new List<Record>();
        private Record XEM2hzThD1Q = new Record();
        private StringBuilder FKr2FZe3vYP = new StringBuilder("");
        private List<int> atS2F2hwbiE = new List<int>();
        private List<string> YPN2FIjiWGP = new List<string>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AyN2hx2sG17()
        {
            this.YPN2FIjiWGP.Clear();
            string[] strArray = this.FieldNames.Split(new char[] { ';' });
            for (int i = 0; i < this.atS2F2hwbiE.Count; i++)
            {
                string item = "";
                if ((i >= strArray.Length) || string.IsNullOrEmpty(strArray[i]))
                {
                    item = "FIELD" + i.ToString();
                }
                else
                {
                    item = strArray[i].Replace(' ', '_');
                    if (item.Length > 10)
                    {
                        item = item.Remove(10);
                    }
                }
                this.YPN2FIjiWGP.Add(item);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int eiE2hqh6xXj()
        {
            int num = 0;
            foreach (int num2 in this.atS2F2hwbiE)
            {
                num += num2;
            }
            return ++num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void el42h6QjehX(Stream  )
        {
            this.yOO2hDSXt2j();
            this.fxQ2h0iBTb2();
            this.EV32hHcyQqa();
            this.AyN2hx2sG17();
            this.Mk92hfRtQ2C();
            this.uwp2hQAS7AM(base.Stream);
            this.OGa2hdq3mxk(base.Stream);
            base.Stream.WriteByte(0x1a);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EV32hHcyQqa()
        {
            this.ape2hcRZ3Ld.Clear();
            this.ape2hcRZ3Ld.Add(3);
            DateTime now = DateTime.Now;
            int num = now.Year % 100;
            this.ape2hcRZ3Ld.Add((byte) num);
            this.ape2hcRZ3Ld.Add((byte) now.Month);
            this.ape2hcRZ3Ld.Add((byte) now.Day);
            byte[] bytes = BitConverter.GetBytes(this.XL02hJZBtUg.Count);
            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }
            this.ape2hcRZ3Ld.AddRange(bytes);
            bytes = BitConverter.GetBytes((short) this.v6N2hmYr7Nq());
            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }
            this.ape2hcRZ3Ld.AddRange(bytes);
            bytes = BitConverter.GetBytes((short) this.eiE2hqh6xXj());
            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(bytes);
            }
            this.ape2hcRZ3Ld.AddRange(bytes);
            this.lNQ2hPoKKxn(this.ape2hcRZ3Ld, 20);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            using (ReportPage page = base.GetPage(pageNo))
            {
                this.IX12hBpXNBB.OyQjntXh2l(page);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            this.IX12hBpXNBB.LAJjiqjpD5();
            this.el42h6QjehX(base.Stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fxQ2h0iBTb2()
        {
            this.atS2F2hwbiE = this.HyG2ha4EJSE();
            int count = this.atS2F2hwbiE.Count;
            StringBuilder item = new StringBuilder();
            foreach (Record record in this.XL02hJZBtUg)
            {
                for (int i = 0; i < count; i++)
                {
                    if (i >= record.Count)
                    {
                        item.Append(' ', this.atS2F2hwbiE[i]);
                        record.Add(item);
                        item = new StringBuilder();
                    }
                    else if (record[i].Length < this.atS2F2hwbiE[i])
                    {
                        record[i].Append(' ', this.atS2F2hwbiE[i] - record[i].Length);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("DbfFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<int> HyG2ha4EJSE()
        {
            List<int> list = new List<int>();
            int num = this.MLB2hK3CsYQ();
            for (int i = 0; i < num; i++)
            {
                int item = 0;
                foreach (Record record in this.XL02hJZBtUg)
                {
                    if ((record.Count >= (i + 1)) && (record[i].Length > item))
                    {
                        item = record[i].Length;
                    }
                }
                list.Add(item);
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lNQ2hPoKKxn(List<byte> eCTEEwAlDa6nKWjiYlp, int  )
        {
            for (int i = 0; i <  ; i++)
            {
                eCTEEwAlDa6nKWjiYlp.Add(0);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Mk92hfRtQ2C()
        {
            for (int i = 0; i < this.atS2F2hwbiE.Count; i++)
            {
                string s = this.YPN2FIjiWGP[i];
                byte[] bytes = this.jIN2hy5Gm8c.GetBytes(s);
                this.ape2hcRZ3Ld.AddRange(bytes);
                this.lNQ2hPoKKxn(this.ape2hcRZ3Ld, (10 - s.Length) + 1);
                this.ape2hcRZ3Ld.Add(0x43);
                this.lNQ2hPoKKxn(this.ape2hcRZ3Ld, 4);
                this.ape2hcRZ3Ld.Add((byte) this.atS2F2hwbiE[i]);
                this.lNQ2hPoKKxn(this.ape2hcRZ3Ld, 15);
            }
            this.ape2hcRZ3Ld.Add(13);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int MLB2hK3CsYQ()
        {
            int count = 0;
            foreach (Record record in this.XL02hJZBtUg)
            {
                if (record.Count > count)
                {
                    count = record.Count;
                }
            }
            return count;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OGa2hdq3mxk(Stream  )
        {
            StringBuilder builder = new StringBuilder();
            foreach (Record record in this.XL02hJZBtUg)
            {
                int num = 0;
                while (true)
                {
                    if (num >= record.Count)
                    {
                         .WriteByte(0x20);
                        byte[] bytes = this.jIN2hy5Gm8c.GetBytes(builder.ToString());
                         .Write(bytes, 0, bytes.Length);
                        builder.Remove(0, builder.Length);
                        break;
                    }
                    builder.Append(record[num]);
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteStr("FieldNames", this.FieldNames);
            writer.WriteBool("DataOnly", this.DataOnly);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (uhGW0HPjG8iKBS9GZYO ikbsgzyo = new uhGW0HPjG8iKBS9GZYO())
            {
                ikbsgzyo.Init(this);
                return (ikbsgzyo.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            this.IX12hBpXNBB = new IMwb4VdPQMPdd1XvOR1();
            this.IX12hBpXNBB.Dn5E5wQpQW(0.5f);
            this.IX12hBpXNBB.Nf7E7QlLaI(true);
            this.IX12hBpXNBB.jvmEOeK7D5(false);
            this.IX12hBpXNBB.E8XELO11wh(true);
            this.IX12hBpXNBB.Report = base.Report;
            this.IX12hBpXNBB.HkME9FpnIx(false);
            this.IX12hBpXNBB.U0OEW5UOjv(false);
            this.IX12hBpXNBB.DataOnly = this.iMV2huyybgp;
            this.IX12hBpXNBB.KX4jc6U37C(base.ShowProgress);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uwp2hQAS7AM(Stream  )
        {
            byte[] buffer = this.ape2hcRZ3Ld.ToArray();
             .Write(buffer, 0, this.ape2hcRZ3Ld.Count);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int v6N2hmYr7Nq() => 
            (0x20 + (0x20 * this.atS2F2hwbiE.Count)) + 1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yOO2hDSXt2j()
        {
            int num3 = 0;
            while (num3 < (this.IX12hBpXNBB.Height - 1))
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.IX12hBpXNBB.Width)
                    {
                        if (this.XEM2hzThD1Q.Count == 0)
                        {
                            this.FKr2FZe3vYP = new StringBuilder("");
                            this.XEM2hzThD1Q.Add(this.FKr2FZe3vYP);
                        }
                        this.XL02hJZBtUg.Add(this.XEM2hzThD1Q);
                        this.XEM2hzThD1Q = new Record();
                        num3++;
                        break;
                    }
                    int num = this.IX12hBpXNBB.kjCCrGAU8g(num2, num3);
                    if (num != -1)
                    {
                        F2sCl6Pmk3QkymV57UT mvut = this.IX12hBpXNBB.Ua7Cc2bBei(num);
                        if (mvut.iZX2Cu65Zlv() == 0)
                        {
                            this.FKr2FZe3vYP = new StringBuilder(mvut.Text);
                            this.XEM2hzThD1Q.Add(this.FKr2FZe3vYP);
                            mvut.WQq2CrFNC9i(1);
                        }
                    }
                    num2++;
                }
            }
        }

        public System.Text.Encoding Encoding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jIN2hy5Gm8c;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jIN2hy5Gm8c = value;
        }

        public bool DataOnly
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iMV2huyybgp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.iMV2huyybgp = value;
        }

        public string FieldNames
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xXY2hrfRoCj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xXY2hrfRoCj = value;
        }
    }
}

