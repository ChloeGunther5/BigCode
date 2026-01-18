namespace FastReport.Export.OoXML
{
    using FastReport;
    using FastReport.Utils;
    using HAKSI2fXKBTXVmWN8kG;
    using i6tCcVfKwXPRYdKnMQ0;
    using J3QxfDfVRchX6QeCASC;
    using OfuXoHfZyQQaX8ySa2V;
    using raAsvMAh5vDukrqoehA;
    using System;
    using System.Collections;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using t1Gi8Sf3AEWKrKV6qn5;
    using UDVCqqf7l4GPQkmaFZk;
    using UefA63fnmyYRVFAFFmg;
    using V7gsSTxfHvX2xbkHyF8;
    using vhMBi0fwrD2qPQitg1M;
    using YJLDlQfb7Pv9ptfoWXb;
    using ykdkmxfmoVyeABphYsA;
    using yoZtlHACcVHxdrA9m8s;

    public class PowerPoint2007Export : OOExportBase
    {
        private N25CcOfo92s3GTMaFjF[] MIyIGsyQ0DI = new N25CcOfo92s3GTMaFjF[] { new N25CcOfo92s3GTMaFjF("blank", "Blank", new Vnb3VRfuqka3vF2HLhr[0]) };
        private S4aAQTfIiGQdV1sqJKN CSbIGt88xyh = new S4aAQTfIiGQdV1sqJKN();
        private lc7DTUAcKVAB217D8p4 I4IIGR1rCHT = new lc7DTUAcKVAB217D8p4();
        private jTpdr0fjhWvaIB0Ru9Y oMvIGCT4iWe = new jTpdr0fjhWvaIB0Ru9Y();
        private vK9mP9fSkY8LVx5Br3y EQNIGjlvh4m;
        private VZ4LCrflc0BWtS2d1Qo ypTIGEs3Asx;
        private gt2bTmf5PC2Guvi2or7 SQ2IGURFdEs;
        private LLXBo0AYOmNefnvry1r U2AIG94RPsQ;
        private long ilBIGGCr7XM;
        private long LWeIG3xxO3k;
        private long v36IGWmaUv5;
        private long HCPIGeCxHU4;
        private t5rVmwfrBNwnSgHgisw rS8IGbU9xna;
        private ArrayList a8DIGw8NiRa;
        private ArrayList C8tIGhyKiKq;
        private PptImageFormat ihGIGFolTdW;
        private int KtxIGD6IERY;
        private int qb9IGqy3upa;
        private int SVrIGKVHdZI;
        internal int UBUIGagq0DV;
        internal uint tXZIGmykaJs = 0x80000000;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PowerPoint2007Export()
        {
            this.rS8IGbU9xna = new t5rVmwfrBNwnSgHgisw(this);
            this.EQNIGjlvh4m = new vK9mP9fSkY8LVx5Br3y();
            this.ypTIGEs3Asx = new VZ4LCrflc0BWtS2d1Qo();
            this.SQ2IGURFdEs = new gt2bTmf5PC2Guvi2or7();
            this.U2AIG94RPsQ = new LLXBo0AYOmNefnvry1r();
            this.CSbIGt88xyh.PGW2Flfh8Wk(1, this.rS8IGbU9xna);
            this.CSbIGt88xyh.PGW2Flfh8Wk(2, this.SQ2IGURFdEs);
            this.CSbIGt88xyh.PGW2Flfh8Wk(3, this.EQNIGjlvh4m);
            this.CSbIGt88xyh.PGW2Flfh8Wk(4, this.U2AIG94RPsQ);
            this.CSbIGt88xyh.PGW2Flfh8Wk(5, this.ypTIGEs3Asx);
            this.a8DIGw8NiRa = new ArrayList();
            this.C8tIGhyKiKq = new ArrayList();
            for (int i = 0; i < this.MIyIGsyQ0DI.Length; i++)
            {
                pFGqQKfE4v6KcT6HkRA kra = new pFGqQKfE4v6KcT6HkRA(this, 1 + i, this.MIyIGsyQ0DI[i]);
                kra.PGW2Flfh8Wk(1, this.rS8IGbU9xna);
                this.rS8IGbU9xna.PGW2Flfh8Wk(1 + i, kra);
                this.a8DIGw8NiRa.Add(kra);
            }
            this.rS8IGbU9xna.PGW2Flfh8Wk(0x3a98, this.U2AIG94RPsQ);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ArrayList AO4IG8Rd5rp() => 
            this.a8DIGw8NiRa;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void aswIGLsTtlI(int value)
        {
            this.qb9IGqy3upa = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int ATiIGNAtaES() => 
            this.qb9IGqy3upa;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void csjIGOX6x9j(int value)
        {
            this.SVrIGKVHdZI = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            this.ilBIGGCr7XM = (long) (this.FirstPage.PaperWidth * 36000f);
            this.LWeIG3xxO3k = (long) (this.FirstPage.PaperHeight * 36000f);
            this.v36IGWmaUv5 = (long) (this.FirstPage.LeftMargin * 36000f);
            this.HCPIGeCxHU4 = (long) (this.FirstPage.TopMargin * 36000f);
            ABr7t5fNM3EsP2JQ0vw spjqvw = new ABr7t5fNM3EsP2JQ0vw(this);
            if (this.ATiIGNAtaES() < 0xff)
            {
                spjqvw.i7vI93xUWT3();
            }
            this.C8tIGhyKiKq.Add(spjqvw);
            int count = this.CSbIGt88xyh.sCv2F8HpRya().Count;
            this.CSbIGt88xyh.PGW2Flfh8Wk(count + 1, spjqvw);
            spjqvw.BRBI9aZdV8x(this, base.GetPage(pageNo));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            this.waHIGoKrkN4(base.Stream);
            base.dr12FfqwiY9().SaveToStream(base.Stream);
            base.dr12FfqwiY9().Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("PptxFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int JGPIGpY4YRM() => 
            this.KtxIGD6IERY;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ArrayList mZUIGnY7rTa() => 
            this.C8tIGhyKiKq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal t5rVmwfrBNwnSgHgisw nwxIGlGChER() => 
            this.rS8IGbU9xna;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oBbIGgO6Cri()
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId3\" Type=" + base.zHR2FH4uODk(this.oMvIGCT4iWe.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.oMvIGCT4iWe.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId2\" Type=" + base.zHR2FH4uODk(this.I4IIGR1rCHT.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.I4IIGR1rCHT.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=\"rId1\" Type=" + base.zHR2FH4uODk(this.CSbIGt88xyh.WbmjmSNcHxY()) + " Target=" + base.zHR2FH4uODk(this.CSbIGt88xyh.FileName) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</Relationships>");
            stream.Position = 0L;
            base.dr12FfqwiY9().AddStream("_rels/.rels", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int QcgIG1JYZo1() => 
            this.SVrIGKVHdZI;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void qLVIGY3Jurd(int value)
        {
            this.KtxIGD6IERY = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteValue("ImageFormat", this.ImageFormat);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (S32WQyxJoDAx0nJPwl5 pwl = new S32WQyxJoDAx0nJPwl5())
            {
                pwl.Init(this);
                return (pwl.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            base.a3H2FQUv5UX(new ZipArchive());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void waHIGoKrkN4(Stream  )
        {
            this.yB2IGVloStY();
            this.SQ2IGURFdEs.ry7IG2HAwuK(this);
            this.ypTIGEs3Asx.L56IGZkQrJo(this);
            this.EQNIGjlvh4m.XD4IGIxMDDI(this);
            this.U2AIG94RPsQ.Hdy2DVSbyYV(this, "FastReport.Resources.theme1.xml", "/ppt/theme/theme1.xml");
            this.oBbIGgO6Cri();
            this.oMvIGCT4iWe.E87I9zIyWqK(this);
            this.I4IIGR1rCHT.SE02DIif8II(this);
            this.CSbIGt88xyh.jIGI9Ji5jse(this);
            this.rS8IGbU9xna.gfbI9UN8l7G(this);
            foreach (pFGqQKfE4v6KcT6HkRA kra in this.a8DIGw8NiRa)
            {
                kra.fdbI9uVKOvI(this);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yB2IGVloStY()
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\">");
            for (int i = 0; i < this.a8DIGw8NiRa.Count; i++)
            {
                pFGqQKfE4v6KcT6HkRA kra = this.a8DIGw8NiRa[i] as pFGqQKfE4v6KcT6HkRA;
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(kra.FileName) + " ContentType=" + base.zHR2FH4uODk(kra.fHtjmbhQlWK()) + "/>");
            }
            for (int j = 0; j < this.C8tIGhyKiKq.Count; j++)
            {
                ABr7t5fNM3EsP2JQ0vw spjqvw = this.C8tIGhyKiKq[j] as ABr7t5fNM3EsP2JQ0vw;
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(spjqvw.FileName) + " ContentType=" + base.zHR2FH4uODk(spjqvw.fHtjmbhQlWK()) + "/>");
            }
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\" />");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Default Extension=\"xml\" ContentType=\"application/xml\" />");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Default Extension=\"png\" ContentType=\"image/png\"/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Default Extension=\"jpg\" ContentType=\"image/jpeg\"/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.CSbIGt88xyh.FileName) + " ContentType=" + base.zHR2FH4uODk(this.CSbIGt88xyh.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.I4IIGR1rCHT.FileName) + " ContentType=" + base.zHR2FH4uODk(this.I4IIGR1rCHT.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.oMvIGCT4iWe.FileName) + " ContentType=" + base.zHR2FH4uODk(this.oMvIGCT4iWe.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.nwxIGlGChER().FileName) + " ContentType=" + base.zHR2FH4uODk(this.nwxIGlGChER().fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.ypTIGEs3Asx.FileName) + " ContentType=" + base.zHR2FH4uODk(this.ypTIGEs3Asx.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.EQNIGjlvh4m.FileName) + " ContentType=" + base.zHR2FH4uODk(this.EQNIGjlvh4m.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.SQ2IGURFdEs.FileName) + " ContentType=" + base.zHR2FH4uODk(this.SQ2IGURFdEs.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "<Override PartName=" + base.Pgf2FxjKHMr(this.U2AIG94RPsQ.FileName) + " ContentType=" + base.zHR2FH4uODk(this.U2AIG94RPsQ.fHtjmbhQlWK()) + "/>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, "</Types>");
            stream.Position = 0L;
            base.dr12FfqwiY9().AddStream("[Content_Types].xml", stream);
        }

        internal ReportPage FirstPage =>
            base.GetPage(0);

        internal long PaperWidth =>
            this.ilBIGGCr7XM;

        internal long PaperHeight =>
            this.LWeIG3xxO3k;

        internal long LeftMargin =>
            this.v36IGWmaUv5;

        internal long TopMargin =>
            this.HCPIGeCxHU4;

        public PptImageFormat ImageFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ihGIGFolTdW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ihGIGFolTdW = value;
        }
    }
}

