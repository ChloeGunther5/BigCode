namespace i6tCcVfKwXPRYdKnMQ0
{
    using FastReport.Export.OoXML;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using UDVCqqf7l4GPQkmaFZk;
    using vhMBi0fwrD2qPQitg1M;
    using viLCXVfi7Egr2O9i2Q8;

    internal class pFGqQKfE4v6KcT6HkRA : swB4ykfUqhy6IahUpgD
    {
        private N25CcOfo92s3GTMaFjF FPJI9r5aQ5N;
        private int OwTI9cxVpCv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal pFGqQKfE4v6KcT6HkRA(PowerPoint2007Export  , int  , N25CcOfo92s3GTMaFjF  ) : base( )
        {
            this.FPJI9r5aQ5N =  ;
            this.OwTI9cxVpCv =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void fdbI9uVKOvI(PowerPoint2007Export  )
        {
            base.L4B2FAxiUB0( );
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:sldLayout ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" ");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "xmlns:p=\"http://schemas.openxmlformats.org/presentationml/2006/main\" type=" + base.s3O2Fgidygv(this.FPJI9r5aQ5N.ESgI9Imj3yO) + " preserve=\"1\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:cSld name=" + base.s3O2Fgidygv(this.FPJI9r5aQ5N.x7LI92aoPGN) + ">");
            base.SimI9vH9JeW(stream, this.FPJI9r5aQ5N.d2qI9gUS5TW);
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:cSld>");
            base.Po1I9O9HJpi(stream);
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:sldLayout>");
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J(this.FileName), stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.presentationml.slideLayout+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideLayout";

        public override string FileName =>
            "ppt/slideLayouts/slideLayout" + this.OwTI9cxVpCv.ToString() + ".xml";
    }
}

