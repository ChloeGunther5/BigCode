namespace t1Gi8Sf3AEWKrKV6qn5
{
    using FastReport;
    using FastReport.Export.OoXML;
    using LZiA8HA591HYXOLRBMy;
    using OfuXoHfZyQQaX8ySa2V;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using UDVCqqf7l4GPQkmaFZk;

    internal class S4aAQTfIiGQdV1sqJKN : GZQpuwAmKu9xibXG3C2
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.presentationml.presentation.main+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void jIGI9Ji5jse(PowerPoint2007Export  )
        {
            base.L4B2FAxiUB0( );
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:presentation xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:p=\"http://schemas.openxmlformats.org/presentationml/2006/main\" saveSubsetFonts=\"1\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:sldMasterIdLst>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:sldMasterId id=" + base.s3O2Fgidygv( .nwxIGlGChER().dg8I9LtnCG3().ToString()) + "r:id=" + base.s3O2Fgidygv( .nwxIGlGChER().rId) + "/> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:sldMasterIdLst>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:sldIdLst>");
            foreach (GZQpuwAmKu9xibXG3C2 bxgc in base.sCv2F8HpRya())
            {
                if (bxgc is ABr7t5fNM3EsP2JQ0vw)
                {
                    ABr7t5fNM3EsP2JQ0vw spjqvw = bxgc as ABr7t5fNM3EsP2JQ0vw;
                    w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:sldId id=" + base.L5L2FVJTfs3((long) spjqvw.sqMI9HiyL7t()) + " r:id=" + base.s3O2Fgidygv(spjqvw.rId) + " />");
                }
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:sldIdLst>");
            ReportPage firstPage =  .FirstPage;
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:sldSz cx=" + base.L5L2FVJTfs3( .PaperWidth) + " cy=" + base.L5L2FVJTfs3( .PaperHeight) + " type=\"custom\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:notesSz cx=\"6858000\" cy=\"9144000\" /> ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:defaultTextStyle>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<a:defPPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<a:defRPr lang=\"en-US\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</a:defPPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:defaultTextStyle>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:presentation>");
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream("ppt/presentation.xml", stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument";

        public override string FileName =>
            "ppt/presentation.xml";
    }
}

