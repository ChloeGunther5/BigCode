namespace FastReport.Export.OoXML
{
    using AkScEoF1MTJIEe2sbtg;
    using BByj5rF4XWIxqBY9FcN;
    using FastReport;
    using FastReport.Utils;
    using jbg1kkxRVLe9i06JB92;
    using jfp9ZRFCcdrngB1rTp1;
    using ksPGAQdAwU01Arm0xUb;
    using RNNu2GFSSdGPLSRncLu;
    using System;
    using System.Collections;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using UDVCqqf7l4GPQkmaFZk;
    using v2MxVaAOLnG2tEfKlLI;
    using VINaT4FhCGjWWalm5f9;
    using yjEFBkFO1NpWkXiSSHm;
    using yoZtlHACcVHxdrA9m8s;

    public class Excel2007Export : OOExportBase
    {
        private MyRes JpBIM0kHy33 = new MyRes("Export,Misc");
        private bool dawIMPKmJVv;
        private bool a80IMHsUI4B;
        private bool olBIMxsQiUa;
        private bool v7wIMfgle7W;
        private dYPlBmFntgSrWsoljXI Dm1IMQ1cblx = new dYPlBmFntgSrWsoljXI();
        private sfPdRiF8CODL3j9ex7B iYEIMdtnrZ6 = new sfPdRiF8CODL3j9ex7B();
        internal L4C5rTFV4MKcrEMcqmB Ux5IM6rUtXB;
        private lc7DTUAcKVAB217D8p4 ht1IMBcZHYR;
        private IidbpCAtVpS2haKc8JY UBFIMyp4BZQ;
        private W0jDPKFcHYJdfYXmioh AAeIMugvNOG;
        private GWaNxbFtdBDgbEga3Fb k5JIMrE9hMR;
        private Hashtable iNPIMc7FT8i = new Hashtable();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Excel2007Export()
        {
            this.Ux5IM6rUtXB = new L4C5rTFV4MKcrEMcqmB(this);
            this.ht1IMBcZHYR = new lc7DTUAcKVAB217D8p4();
            this.UBFIMyp4BZQ = new IidbpCAtVpS2haKc8JY();
            this.AAeIMugvNOG = new W0jDPKFcHYJdfYXmioh();
            this.k5JIMrE9hMR = new GWaNxbFtdBDgbEga3Fb();
            this.a80IMHsUI4B = true;
            this.v7wIMfgle7W = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ArkIM92epOk()
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId3\" Type=" + base.zHR2FH4uODk(this.AAeIMugvNOG.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.AAeIMugvNOG.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId2\" Type=" + base.zHR2FH4uODk("http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme") + " Target=" + base.zHR2FH4uODk("theme/theme1.xml") + " />");
            foreach (eS3evHFYy7ZJat2cWVd vd in this.k5JIMrE9hMR.BL7IM5cUm3V())
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=" + base.zHR2FH4uODk(vd.rId) + " Type=" + base.zHR2FH4uODk(vd.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(vd.FileName) + " />");
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId6\" Type=" + base.zHR2FH4uODk(this.Dm1IMQ1cblx.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.Dm1IMQ1cblx.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</Relationships>");
            stream.Position = 0L;
            base.dr12FfqwiY9().AddStream("xl/_rels/workbook.xml.rels", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal L4C5rTFV4MKcrEMcqmB CL3IMedLgO8() => 
            this.Ux5IM6rUtXB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dSNIMUA8cFu()
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId3\" Type=" + base.zHR2FH4uODk(this.UBFIMyp4BZQ.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.UBFIMyp4BZQ.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId2\" Type=" + base.zHR2FH4uODk(this.ht1IMBcZHYR.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.ht1IMBcZHYR.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId1\" Type=" + base.zHR2FH4uODk(this.k5JIMrE9hMR.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.k5JIMrE9hMR.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</Relationships>");
            stream.Position = 0L;
            base.dr12FfqwiY9().AddStream("_rels/.rels", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            using (ReportPage page = base.GetPage(pageNo))
            {
                if (this.iNPIMc7FT8i.ContainsKey(page.Name))
                {
                    (this.iNPIMc7FT8i[page.Name] as eS3evHFYy7ZJat2cWVd).Matrix.OyQjntXh2l(page);
                }
                else
                {
                    IMwb4VdPQMPdd1XvOR1 vor = new IMwb4VdPQMPdd1XvOR1();
                    if (this.dawIMPKmJVv)
                    {
                        vor.Dn5E5wQpQW(0.5f);
                    }
                    else
                    {
                        vor.Dn5E5wQpQW(10f);
                    }
                    vor.KX4jc6U37C(base.ShowProgress);
                    vor.Nf7E7QlLaI(true);
                    vor.jvmEOeK7D5(false);
                    vor.E8XELO11wh(true);
                    vor.Report = base.Report;
                    vor.HkME9FpnIx(true);
                    vor.U0OEW5UOjv(false);
                    vor.LkijmO49Lp(false);
                    vor.DataOnly = this.DataOnly;
                    vor.nrpEZO2i7v(562.784f);
                    vor.Seamless = this.v7wIMfgle7W;
                    vor.OyQjntXh2l(page);
                    eS3evHFYy7ZJat2cWVd vd = new eS3evHFYy7ZJat2cWVd(vor, page.Name, this.iNPIMc7FT8i.Count + 1);
                    this.iNPIMc7FT8i[page.Name] = vd;
                    this.k5JIMrE9hMR.wYlIM8fgVUp(vd);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            this.miBIMWjiX4D(base.Stream);
            base.dr12FfqwiY9().SaveToStream(base.Stream);
            base.dr12FfqwiY9().Clear();
            foreach (eS3evHFYy7ZJat2cWVd vd in this.k5JIMrE9hMR.BL7IM5cUm3V())
            {
                vd.Matrix.Dispose();
            }
            GC.Collect();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("XlsxFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string lDtIMGkKCwf(int  , int  )
        {
            string str;
            if (  < 0x1a)
            {
                str = ((char) (0x41 + ((ushort)  ))).ToString();
            }
            else
            {
                  -= 0x1a;
                str = ((char) (0x41 + ((ushort) (  / 0x1a)))).ToString() + ((char) (0x41 + ((ushort) (  % 0x1a)))).ToString();
            }
            return (str +  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void miBIMWjiX4D(Stream  )
        {
            this.dSNIMUA8cFu();
            this.w5YIMESY7MU();
            int num = 0;
            foreach (eS3evHFYy7ZJat2cWVd vd in this.k5JIMrE9hMR.BL7IM5cUm3V())
            {
                vd.Matrix.LAJjiqjpD5();
                this.CL3IMedLgO8().ICxIXS1y1CW();
                int num2 = 0;
                num2 = this.AAeIMugvNOG.vFDIMYrGko7(vd);
                vd.MB2IM4BgiJV(this, num, this.a80IMHsUI4B);
                num = num2;
                this.CL3IMedLgO8().NFLIX7lnPXy(vd.n3GIMvn6JkO());
            }
            this.AAeIMugvNOG.rSZIMpy0LA3(this);
            this.UBFIMyp4BZQ.QbS2DgTXsVh(this);
            this.Dm1IMQ1cblx.DYhIXj9Kuyj(this);
            this.ht1IMBcZHYR.SE02DIif8II(this);
            this.k5JIMrE9hMR.InnIMkqd3CZ(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float o3ZIMaFNTHK() => 
            6.3f;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal dYPlBmFntgSrWsoljXI PbBIMw8ytWy() => 
            this.Dm1IMQ1cblx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Rs0IMjO3KaQ(string  )
        {
            Assembly executingAssembly = Assembly.GetExecutingAssembly();
            executingAssembly.GetManifestResourceNames();
            Stream manifestResourceStream = executingAssembly.GetManifestResourceStream("FastReport.Resources.theme1.xml");
            int count = 0x1000;
            int num2 = 0;
            byte[] buffer = new byte[count];
            MemoryStream stream = new MemoryStream();
            while (true)
            {
                num2 = manifestResourceStream.Read(buffer, 0, count);
                stream.Write(buffer, 0, num2);
                if (num2 != count)
                {
                    stream.Position = 0L;
                    base.dr12FfqwiY9().AddStream("xl/theme/theme1.xml", stream);
                    manifestResourceStream.Dispose();
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteBool("Wysiwyg", this.Wysiwyg);
            writer.WriteBool("PageBreaks", this.PageBreaks);
            writer.WriteBool("DataOnly", this.DataOnly);
            writer.WriteBool("Seamless", this.Seamless);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (qLGkstx234W1MxPlh7w plhw = new qLGkstx234W1MxPlh7w())
            {
                plhw.Init(this);
                return (plhw.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float SjjIMq5bJtS() => 
            1.376f;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            base.a3H2FQUv5UX(new ZipArchive());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string VnkIM3fS9oj(IMwb4VdPQMPdd1XvOR1  )
        {
            string str = "<dimension ref=\"A1";
            int num =  .Width - 2;
            if ( .Me0ElL6jYP() != 0)
            {
                string str2;
                if (num < 0x1a)
                {
                    str2 = ((char) (0x41 + ((ushort) num))).ToString();
                }
                else
                {
                    num -= 0x1a;
                    str2 = ((char) (0x41 + ((ushort) (num / 0x1a)))).ToString() + ((char) (0x41 + ((ushort) (num % 0x1a)))).ToString();
                }
                object[] objArray = new object[] { str, ":", str2,  .Height };
                str = string.Concat(objArray);
            }
            return (str + "\" />");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void w5YIMESY7MU()
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=\"/xl/theme/theme1.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.theme+xml\" />");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr("xl/" + this.AAeIMugvNOG.FileName) + " ContentType=" + base.zHR2FH4uODk(this.AAeIMugvNOG.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\" />");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Default Extension=\"xml\" ContentType=\"application/xml\" />");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Default Extension=\"png\" ContentType=\"image/png\"/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.k5JIMrE9hMR.FileName) + " ContentType=" + base.zHR2FH4uODk(this.k5JIMrE9hMR.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.UBFIMyp4BZQ.FileName) + " ContentType=" + base.zHR2FH4uODk(this.UBFIMyp4BZQ.fHtjmbhQlWK()) + "/>");
            this.ArkIM92epOk();
            foreach (eS3evHFYy7ZJat2cWVd vd in this.k5JIMrE9hMR.BL7IM5cUm3V())
            {
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr("xl/" + vd.FileName) + " ContentType=" + base.zHR2FH4uODk(vd.fHtjmbhQlWK()) + " />");
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr("xl/drawings/drawing" + vd.n3GIMvn6JkO() + ".xml") + " ContentType=" + base.zHR2FH4uODk(this.Ux5IM6rUtXB.fHtjmbhQlWK()) + "/>");
            }
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr("xl/" + this.Dm1IMQ1cblx.FileName) + " ContentType=" + base.zHR2FH4uODk(this.Dm1IMQ1cblx.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.ht1IMBcZHYR.FileName) + " ContentType=" + base.zHR2FH4uODk(this.ht1IMBcZHYR.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "</Types>");
            stream.Position = 0L;
            base.dr12FfqwiY9().AddStream("[Content_Types].xml", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal sfPdRiF8CODL3j9ex7B xXcIMFOykIa() => 
            this.iYEIMdtnrZ6;

        public bool Wysiwyg
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dawIMPKmJVv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dawIMPKmJVv = value;
        }

        public bool PageBreaks
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a80IMHsUI4B;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.a80IMHsUI4B = value;
        }

        public bool DataOnly
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.olBIMxsQiUa;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.olBIMxsQiUa = value;
        }

        public bool Seamless
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.v7wIMfgle7W;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.v7wIMfgle7W = value;
        }
    }
}

