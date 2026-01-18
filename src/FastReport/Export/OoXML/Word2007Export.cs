namespace FastReport.Export.OoXML
{
    using err713WgFES94y60vox;
    using FastReport;
    using FastReport.Utils;
    using fo7nkYWnrfCcqfysJMW;
    using gVKDkXWc6EIh7PP1Rlv;
    using ksPGAQdAwU01Arm0xUb;
    using SEckq0WVHaqcjq3mNF9;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using UDVCqqf7l4GPQkmaFZk;
    using v2MxVaAOLnG2tEfKlLI;
    using XP66PnF50L4xStGpjnW;
    using yoZtlHACcVHxdrA9m8s;

    public class Word2007Export : OOExportBase
    {
        private lc7DTUAcKVAB217D8p4 zheIuUIrNRY = new lc7DTUAcKVAB217D8p4();
        private IidbpCAtVpS2haKc8JY tHdIu9X8drW = new IidbpCAtVpS2haKc8JY();
        private jmpQTTWkfE6N21TbYV3 FgeIuGVs2GP;
        private MBI4YrW1tW6d6PyrNn6 UhFIu3BHbAx;
        private RhKbLaW5wD8KR8abNMv XMvIuWprCUZ;
        private q7VEZsWSuoEO0DcFl7j hK5IueuyJYq;
        internal List<IMwb4VdPQMPdd1XvOR1> M45IubExZht;
        private bool gsPIuwZVlhb = true;
        private bool i0jIuhccvdr;
        private string jjqIuF9Iqfp;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Word2007Export()
        {
            this.FgeIuGVs2GP = new jmpQTTWkfE6N21TbYV3(this);
            this.UhFIu3BHbAx = new MBI4YrW1tW6d6PyrNn6();
            this.XMvIuWprCUZ = new RhKbLaW5wD8KR8abNMv();
            this.hK5IueuyJYq = new q7VEZsWSuoEO0DcFl7j();
            this.FgeIuGVs2GP.PGW2Flfh8Wk(1, this.hK5IueuyJYq);
            this.FgeIuGVs2GP.PGW2Flfh8Wk(2, this.XMvIuWprCUZ);
            this.FgeIuGVs2GP.PGW2Flfh8Wk(3, this.UhFIu3BHbAx);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aP7IuSWuCHT(Stream  )
        {
            this.n94Iui2qSnS();
            this.fCgIuM5KVCS();
            this.tHdIu9X8drW.QbS2DgTXsVh(this);
            this.zheIuUIrNRY.SE02DIif8II(this);
            this.UhFIu3BHbAx.yT4IyKELcCn(this);
            this.XMvIuWprCUZ.BwSIyDAsLB9(this);
            this.hK5IueuyJYq.lKrIyqoW69l(this);
            this.FgeIuGVs2GP.rDQIyJwtIj3(this, this.MatrixBased ? this.M45IubExZht : null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            using (ReportPage page = base.GetPage(pageNo))
            {
                if (!this.MatrixBased)
                {
                    this.FgeIuGVs2GP.jj1IyzdFoDh(page);
                    if ((1 + pageNo) < base.Pages.Length)
                    {
                        this.FgeIuGVs2GP.h8sIyrmNGXn("<w:br w:type=" + base.zHR2FH4uODk("page") + " />");
                    }
                }
                else
                {
                    IMwb4VdPQMPdd1XvOR1 item = new IMwb4VdPQMPdd1XvOR1();
                    if (!this.i0jIuhccvdr)
                    {
                        item.Dn5E5wQpQW(10f);
                    }
                    else
                    {
                        item.Dn5E5wQpQW(0.5f);
                        item.xYpEHa5OMS(this.RowHeightIs);
                    }
                    item.Nf7E7QlLaI(true);
                    item.jvmEOeK7D5(false);
                    item.E8XELO11wh(true);
                    item.Report = base.Report;
                    item.HkME9FpnIx(true);
                    item.U0OEW5UOjv(false);
                    item.LkijmO49Lp(false);
                    item.OyQjntXh2l(page);
                    item.LAJjiqjpD5();
                    this.M45IubExZht.Add(item);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fCgIuM5KVCS()
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"png\" ContentType=\"image/png\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Default Extension=\"xml\" ContentType=\"application/xml\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.FgeIuGVs2GP.FileName) + " ContentType=" + base.zHR2FH4uODk(this.FgeIuGVs2GP.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.XMvIuWprCUZ.FileName) + " ContentType=" + base.zHR2FH4uODk(this.XMvIuWprCUZ.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.tHdIu9X8drW.FileName) + " ContentType=" + base.zHR2FH4uODk(this.tHdIu9X8drW.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.hK5IueuyJYq.FileName) + " ContentType=" + base.zHR2FH4uODk(this.hK5IueuyJYq.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.UhFIu3BHbAx.FileName) + " ContentType=" + base.zHR2FH4uODk(this.UhFIu3BHbAx.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.zheIuUIrNRY.FileName) + " ContentType=" + base.zHR2FH4uODk(this.zheIuUIrNRY.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</Types>");
            stream.Position = 0L;
            base.dr12FfqwiY9().AddStream("[Content_Types].xml", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            this.aP7IuSWuCHT(base.Stream);
            base.dr12FfqwiY9().SaveToStream(base.Stream);
            base.dr12FfqwiY9().Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("DocxFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal q7VEZsWSuoEO0DcFl7j LywIuvcaApP() => 
            this.hK5IueuyJYq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void n94Iui2qSnS()
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId3\" Type=" + base.zHR2FH4uODk(this.tHdIu9X8drW.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.tHdIu9X8drW.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId2\" Type=" + base.zHR2FH4uODk(this.zheIuUIrNRY.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.zheIuUIrNRY.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId1\" Type=" + base.zHR2FH4uODk(this.FgeIuGVs2GP.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.FgeIuGVs2GP.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</Relationships>");
            stream.Position = 0L;
            base.dr12FfqwiY9().AddStream("_rels/.rels", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal RhKbLaW5wD8KR8abNMv pTQIu1UP1We() => 
            this.XMvIuWprCUZ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteBool("Wysiwyg", this.Wysiwyg);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (wq8up0FmquXiBoqeWFR ewfr = new wq8up0FmquXiBoqeWFR())
            {
                ewfr.Init(this);
                return (ewfr.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            base.a3H2FQUv5UX(new ZipArchive());
            this.M45IubExZht = new List<IMwb4VdPQMPdd1XvOR1>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal MBI4YrW1tW6d6PyrNn6 TsyIu7MZrjq() => 
            this.UhFIu3BHbAx;

        public bool MatrixBased
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gsPIuwZVlhb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gsPIuwZVlhb = value;
        }

        public bool Wysiwyg
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.i0jIuhccvdr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.i0jIuhccvdr = value;
        }

        public string RowHeightIs
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jjqIuF9Iqfp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jjqIuF9Iqfp = value;
        }

        internal float PageWidth =>
            base.GetPage(0).PaperWidth;

        internal float PageHeight =>
            base.GetPage(0).PaperHeight;

        internal float TopMargin =>
            base.GetPage(0).TopMargin;

        internal float LeftMargin =>
            base.GetPage(0).LeftMargin;

        internal float RightMargin =>
            base.GetPage(0).RightMargin;

        internal float BottomMargin =>
            base.GetPage(0).BottomMargin;

        internal bool Landscape =>
            base.GetPage(0).Landscape;

        internal ReportPage FirstPage =>
            base.GetPage(0);
    }
}

