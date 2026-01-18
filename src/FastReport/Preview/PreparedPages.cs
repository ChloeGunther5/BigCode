namespace FastReport.Preview
{
    using aFRGIN0uwB5FJuCt7tk;
    using aIJ6d6GRTk7MG9ooFS0;
    using DCbUn0x3HDkTc1YHa7o;
    using enu8tGHgMB2vXu6c7dH;
    using FastReport;
    using FastReport.Utils;
    using iIKuw8aQyPQUQw2v0tJ;
    using M5uiUNWDmaDtwgtwwUc;
    using sRuBXKxbjI3u9GKP1Ih;
    using SUEmDuWyVJ3IUx5YaK2;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using UVhoaxFUKoD0hI74f6x;
    using yqbxW4ybt2jR0JQ8inO;

    [ToolboxItem(false)]
    public class PreparedPages : IDisposable
    {
        private LE6ahtxIrqoK5I7gyCC LehI26tBFKv;
        private List<OmyPwnG2aqc6CHsjEFe> mhSI2Bj5OYB;
        private k6kwYvxjbcM8mcUk2d2 qttI2y7UHdt;
        private JQesg60QvXLytjaOOvB e2MI2uof8nE;
        private STnK3mH1fm9VMlEWwCs I1pI2rNh3cH;
        private RP0G8DaBTa41UJ0lTb8 Ba1I2cPFUqW;
        private int DMCI2JmDGoL;
        private FastReport.Preview.AddPageAction WIpI2zNZVYL;
        private FastReport.Report hcLIIZocd9A;
        private PFMyE1Wu0w3qMQsyWh7 fmsII2S67pe;
        private FileStream gVAIIIAeuX7;
        private bool uTXIIgodymV;
        private string R2XIIVtYpWe;
        private XmlItem mQUIIoR869b;
        private Dictionary<string, object> sqKIIpC83bG;
        private int U7AIIYqYGQt;
        private int XfiIIAay0KU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PreparedPages(FastReport.Report report)
        {
            this.hcLIIZocd9A = report;
            this.LehI26tBFKv = new LE6ahtxIrqoK5I7gyCC(this);
            this.mhSI2Bj5OYB = new List<OmyPwnG2aqc6CHsjEFe>();
            this.qttI2y7UHdt = new k6kwYvxjbcM8mcUk2d2(this);
            this.e2MI2uof8nE = new JQesg60QvXLytjaOOvB();
            this.I1pI2rNh3cH = new STnK3mH1fm9VMlEWwCs();
            this.Ba1I2cPFUqW = new RP0G8DaBTa41UJ0lTb8((report != null) ? report.UseFileCache : false);
            this.fmsII2S67pe = new PFMyE1Wu0w3qMQsyWh7(this);
            this.sqKIIpC83bG = new Dictionary<string, object>();
            if ((this.hcLIIZocd9A != null) && this.hcLIIZocd9A.UseFileCache)
            {
                this.R2XIIVtYpWe = Config.axvSKXcivO("");
                this.gVAIIIAeuX7 = new FileStream(this.R2XIIVtYpWe, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool AddBand(BandBase band) => 
            this.mhSI2Bj5OYB[this.ChSI2fZo0UA()].sqbIcddaYdc(band);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddPage(ReportPage page)
        {
            this.QYLI2QmZHCE(this.ChSI2fZo0UA() + 1);
            if ((this.ChSI2fZo0UA() >= this.Count) || (this.AddPageAction != FastReport.Preview.AddPageAction.WriteOver))
            {
                OmyPwnG2aqc6CHsjEFe item = new OmyPwnG2aqc6CHsjEFe(page, this);
                this.mhSI2Bj5OYB.Add(item);
                if (this.CanUploadToCache && (this.Count > 1))
                {
                    this.mhSI2Bj5OYB[this.Count - 2].T2sIcuPMp9e();
                }
                this.AddPageAction = FastReport.Preview.AddPageAction.WriteOver;
                this.QYLI2QmZHCE(this.Count - 1);
                this.Report.Engine.HpLTfpClO4();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddSourcePage(ReportPage page)
        {
            this.qjpI2elPExE().CkxvB8Q2rf(page);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int ChSI2fZo0UA() => 
            this.DMCI2JmDGoL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Clear()
        {
            this.LehI26tBFKv.p6wvyV8QFM();
            this.fmsII2S67pe.e7UIQToG4Wg();
            foreach (OmyPwnG2aqc6CHsjEFe fe in this.mhSI2Bj5OYB)
            {
                fe.Dispose();
            }
            this.mhSI2Bj5OYB.Clear();
            this.qttI2y7UHdt.o9cN8gHooh();
            this.e2MI2uof8nE.cwQ2QEyaBiX();
            this.I1pI2rNh3cH.Og12AIwII8e();
            this.Ba1I2cPFUqW.vNpI2g0gGAT();
            this.DMCI2JmDGoL = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.Clear();
            if (this.gVAIIIAeuX7 != null)
            {
                this.gVAIIIAeuX7.Dispose();
                this.gVAIIIAeuX7 = null;
                if (File.Exists(this.R2XIIVtYpWe))
                {
                    File.Delete(this.R2XIIVtYpWe);
                }
            }
            this.tEII2qab4Ml().Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportPage GetPage(int index)
        {
            this.sqKIIpC83bG["Page#"] = index + this.Report.InitialPageNumber;
            this.sqKIIpC83bG["TotalPages#"] = (this.mhSI2Bj5OYB.Count + this.Report.InitialPageNumber) - 1;
            ReportPage page = this.mhSI2Bj5OYB[index].ljSIc6A0qCb();
            if (page.MirrorMargins && (((index + 1) % 2) == 0))
            {
                page.LeftMargin = page.RightMargin;
                page.RightMargin = page.LeftMargin;
            }
            return page;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SizeF GetPageSize(int index) => 
            this.mhSI2Bj5OYB[index].Ac5IJgYdUHB();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool hHEI2jIbAVg(Type  ) => 
            this.mhSI2Bj5OYB[this.ChSI2fZo0UA()].QvrIczNWtXJ( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Dictionary<string, object> hQ5I20iTltQ() => 
            this.sqKIIpC83bG;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void j6JI2Lv9qne(Watermark  )
        {
            this.qjpI2elPExE().sH9vrUMx28( );
            this.fmsII2S67pe.e7UIQToG4Wg();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void kZLI23i6HuW()
        {
            this.fmsII2S67pe.e7UIQToG4Wg();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float LalI2trbyAR() => 
            this.mhSI2Bj5OYB[this.ChSI2fZo0UA()].CRaIcJuifeF();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool LbbI29j7jeT(int  )
        {
            PrinterSettings printerSettings = null;
            if (this.Report.PrintSettings.ShowDialog && !this.Report.ShowPrintDialog(out printerSettings))
            {
                return false;
            }
            this.UnvI2GY2wql(printerSettings,  );
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(Stream stream)
        {
            this.Clear();
            if (!stream.CanSeek)
            {
                MemoryStream stream2 = new MemoryStream();
                ebIR3hyjugDTFI8C12p.DnYgMiS87Be(stream, stream2);
                stream2.Position = 0L;
                stream = stream2;
            }
            if (stream.Length != 0L)
            {
                if (zCe4a7WGixM10G3R1LO.RMvIfulC9NR(stream))
                {
                    stream = zCe4a7WGixM10G3R1LO.ohWIffX2nJm(stream, false);
                }
                try
                {
                    using (XmlDocument document = new XmlDocument())
                    {
                        document.Load(stream);
                        XmlItem item = document.Root.FindItem("sourcepages");
                        this.qjpI2elPExE().V41vJ8ys0M(item);
                        XmlItem item2 = document.Root.FindItem("dictionary");
                        this.Dictionary.LZPNnRhsSh(item2);
                        XmlItem item3 = document.Root.FindItem("bookmarks");
                        this.QdnI2hH3xvY().prY2QGXH7p8(item3);
                        XmlItem item4 = document.Root.FindItem("outline");
                        this.Outline.Xml = item4;
                        XmlItem item5 = document.Root.FindItem("blobstore");
                        this.tEII2qab4Ml().ld4I2Vy5WBg(item5);
                        XmlItem item6 = document.Root.FindItem("pages");
                        while (item6.Count > 0)
                        {
                            XmlItem item7 = item6[0];
                            OmyPwnG2aqc6CHsjEFe fe = new OmyPwnG2aqc6CHsjEFe(null, this);
                            this.mhSI2Bj5OYB.Add(fe);
                            fe.Xml = item7;
                        }
                    }
                }
                finally
                {
                    bool flag;
                    if (flag)
                    {
                        stream.Dispose();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(string fileName)
        {
            using (FileStream stream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
            {
                this.Load(stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void MJAI2Ci1T0C()
        {
            this.QdnI2hH3xvY().a5w2QUkivFn();
            this.Outline.L762AocZfP0();
            while (this.U7AIIYqYGQt < (this.Count - 1))
            {
                this.RemovePage(this.Count - 1);
            }
            if ((this.U7AIIYqYGQt == 0) && (this.XfiIIAay0KU == 0))
            {
                this.RemovePage(0);
            }
            if ((this.U7AIIYqYGQt >= 0) && (this.U7AIIYqYGQt < this.Count))
            {
                this.mhSI2Bj5OYB[this.U7AIIYqYGQt].wUGIcrMk6Ue(this.XfiIIAay0KU);
            }
            this.QYLI2QmZHCE(this.U7AIIYqYGQt);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ModifyPage(int index, ReportPage newPage)
        {
            OmyPwnG2aqc6CHsjEFe fe = new OmyPwnG2aqc6CHsjEFe(newPage, this);
            foreach (Base base2 in newPage.ChildObjects)
            {
                if (base2 is BandBase)
                {
                    fe.sqbIcddaYdc(base2 as BandBase);
                }
            }
            this.mhSI2Bj5OYB[index].Dispose();
            this.mhSI2Bj5OYB[index] = fe;
            this.fmsII2S67pe.dDZIQLCu8Hn(index);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void NUtI2NxFPpp(int  )
        {
            OmyPwnG2aqc6CHsjEFe item = this.mhSI2Bj5OYB[ ];
            int num =   - 1;
            for (int i = 0; i < num; i++)
            {
                this.mhSI2Bj5OYB.Insert((i * 2) + 1, item);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ReportPage obXI2vaBD1B(int  ) => 
            this.fmsII2S67pe.nhCIQN5u00R( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int ODZI2HtHyLP() => 
            ((this.ChSI2fZo0UA() < 0) || (this.ChSI2fZo0UA() >= this.Count)) ? 0 : this.mhSI2Bj5OYB[this.ChSI2fZo0UA()].uuLIJoqeHin();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void PDtI2R3HSW9()
        {
            this.U7AIIYqYGQt = this.ChSI2fZo0UA();
            this.XfiIIAay0KU = this.ODZI2HtHyLP();
            this.Outline.Opo2AVqBf4K();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool PK9I2ETUf93(string  ) => 
            this.mhSI2Bj5OYB[this.ChSI2fZo0UA()].iZeIJZ1ESIn( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal JQesg60QvXLytjaOOvB QdnI2hH3xvY() => 
            this.e2MI2uof8nE;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal LE6ahtxIrqoK5I7gyCC qjpI2elPExE() => 
            this.LehI26tBFKv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void QYLI2QmZHCE(int value)
        {
            this.DMCI2JmDGoL = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemovePage(int index)
        {
            this.mhSI2Bj5OYB[index].Dispose();
            this.mhSI2Bj5OYB.RemoveAt(index);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal FileStream s1qI2aafGUv() => 
            this.gVAIIIAeuX7;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(Stream stream)
        {
            stream = zCe4a7WGixM10G3R1LO.LifIfQUMopT(stream);
            using (XmlDocument document = new XmlDocument())
            {
                document.AutoIndent = true;
                document.Root.Name = "preparedreport";
                XmlItem item = document.Root.Add();
                item.Name = "pages";
                foreach (OmyPwnG2aqc6CHsjEFe fe in this.mhSI2Bj5OYB)
                {
                    fe.rcaIcB5NQb8();
                    item.AddItem(fe.Xml);
                }
                XmlItem item2 = document.Root.Add();
                item2.Name = "sourcepages";
                this.qjpI2elPExE().zS4vzXGvSk(item2);
                XmlItem item3 = document.Root.Add();
                item3.Name = "dictionary";
                this.Dictionary.AguN5iO2ij(item3);
                XmlItem item4 = document.Root.Add();
                item4.Name = "bookmarks";
                this.QdnI2hH3xvY().Trv2Q9UMtpD(item4);
                document.Root.AddItem(this.Outline.Xml);
                XmlItem item5 = document.Root.Add();
                item5.Name = "blobstore";
                this.tEII2qab4Ml().xO4I2ovMTNY(item5);
                document.Save(stream);
                foreach (OmyPwnG2aqc6CHsjEFe fe2 in this.mhSI2Bj5OYB)
                {
                    fe2.Xml.Parent = null;
                    fe2.OkEIcySQbPU();
                }
                this.Outline.Xml.Parent = null;
            }
            stream.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(string fileName)
        {
            using (FileStream stream = new FileStream(fileName, FileMode.Create, FileAccess.Write))
            {
                this.Save(stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void SfxI2OvKeZQ(FastReport.Report  )
        {
            this.hcLIIZocd9A =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal RP0G8DaBTa41UJ0lTb8 tEII2qab4Ml() => 
            this.Ba1I2cPFUqW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TMII21vyYuA()
        {
            if (this.Report.UseFileCache)
            {
                for (int i = 0; i < (this.Count - 1); i++)
                {
                    this.mhSI2Bj5OYB[i].T2sIcuPMp9e();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ujyI2svfteP(float  , float  )
        {
            this.mhSI2Bj5OYB[this.ChSI2fZo0UA()].ndEIccLePgU(this.mQUIIoR869b,  ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void UnvI2GY2wql(PrinterSettings  , int  )
        {
            new UPxqT1FMlJyX2iJf8FW(this.Report).LXXI8spv8uM( ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool VPRI2Umq9S5() => 
            this.LbbI29j7jeT(1);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void YppI2TJNqll(int  )
        {
            this.mQUIIoR869b = this.mhSI2Bj5OYB[this.ChSI2fZo0UA()].wUGIcrMk6Ue( );
        }

        internal FastReport.Report Report =>
            this.hcLIIZocd9A;

        internal k6kwYvxjbcM8mcUk2d2 Dictionary =>
            this.qttI2y7UHdt;

        internal STnK3mH1fm9VMlEWwCs Outline =>
            this.I1pI2rNh3cH;

        public int Count =>
            this.mhSI2Bj5OYB.Count;

        public FastReport.Preview.AddPageAction AddPageAction
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WIpI2zNZVYL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WIpI2zNZVYL = value;
        }

        public bool CanUploadToCache
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uTXIIgodymV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.uTXIIgodymV = value;
                if (value)
                {
                    this.TMII21vyYuA();
                }
            }
        }
    }
}

