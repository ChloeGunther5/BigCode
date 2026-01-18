namespace FastReport.Export.OoXML
{
    using FastReport.Utils;
    using G4C7m3AkdpIFJkjSRnT;
    using GWt0XlROtNSvBxgKE45;
    using onQntQA1IysccewNxOA;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using u4ZIPOA8ybRsUqSk52d;
    using UDVCqqf7l4GPQkmaFZk;
    using yoZtlHACcVHxdrA9m8s;

    public class XPSExport : OOExportBase, IDisposable
    {
        private lc7DTUAcKVAB217D8p4 VXV2FzMhJZv = new lc7DTUAcKVAB217D8p4();
        private WnpDHeA4ytCFicKpUlJ R3P2DZieQm6 = new WnpDHeA4ytCFicKpUlJ();
        private YPpSaeAnYW9Z2JmrRlP Xdo2D2fIvZY = new YPpSaeAnYW9Z2JmrRlP();
        public int PicturesCount = 0;
        public bool HumanReadable = false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void asO2FrU8tg2(Stream  )
        {
            this.pSi2FBLcsgP();
            this.SDw2FyagrPw();
            this.GrO2FuOhEVZ();
            this.VXV2FzMhJZv.SE02DIif8II(this);
            this.R3P2DZieQm6.iEw2F057OXt(this);
            this.Xdo2D2fIvZY.JKq2F4V5pWL(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            base.Dispose();
            this.Xdo2D2fIvZY.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            zgFvDOAgKXrZpZ5Xr2R xrr = new zgFvDOAgKXrZpZ5Xr2R(pageNo + 1);
            this.R3P2DZieQm6.Xhe2FmFgUPA(xrr);
            xrr.rPC2FjDeXtG(this, base.GetPage(pageNo));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            this.asO2FrU8tg2(base.Stream);
            base.dr12FfqwiY9().SaveToStream(base.Stream);
            base.dr12FfqwiY9().Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("XpsFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GrO2FuOhEVZ()
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<FixedDocumentSequence xmlns=\"http://schemas.microsoft.com/xps/2005/06\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<DocumentReference Source=\"/Documents/1/FixedDocument.fdoc\"/>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</FixedDocumentSequence>");
            stream.Position = 0L;
            base.dr12FfqwiY9().AddStream("FixedDocSeq.fdseq", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal YPpSaeAnYW9Z2JmrRlP ouS2FcfhiIF() => 
            this.Xdo2D2fIvZY;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void pSi2FBLcsgP()
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"png\" ContentType=\"image/png\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"jpeg\" ContentType=\"image/jpg\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"xml\" ContentType=\"application/xml\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"fdseq\" ContentType=\"application/vnd.ms-package.xps-fixeddocumentsequence+xml\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"fpage\" ContentType=\"application/vnd.ms-package.xps-fixedpage+xml\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"struct\" ContentType=\"application/vnd.ms-package.xps-documentstructure+xml\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"jpg\" ContentType=\"image/jpeg\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"odttf\" ContentType=\"application/vnd.ms-package.obfuscated-opentype\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"fdoc\" ContentType=\"application/vnd.ms-package.xps-fixeddocument+xml\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Override PartName=\"/docProps/core.xml\" ContentType=\"application/vnd.openxmlformats-package.core-properties+xml\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</Types>");
            stream.Position = 0L;
            base.dr12FfqwiY9().AddStream("[Content_Types].xml", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SDw2FyagrPw()
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId3\" Type=" + base.zHR2FH4uODk(this.VXV2FzMhJZv.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.VXV2FzMhJZv.FileName) + " /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId1\" Type=\"http://schemas.microsoft.com/xps/2005/06/fixedrepresentation\" Target=\"FixedDocSeq.fdseq\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</Relationships>");
            stream.Position = 0L;
            base.dr12FfqwiY9().AddStream("_rels/.rels", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (FtrcXNRtbktrduJ9ejm ujejm = new FtrcXNRtbktrduJ9ejm())
            {
                ujejm.Init(this);
                return (ujejm.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            base.a3H2FQUv5UX(new ZipArchive());
        }
    }
}

