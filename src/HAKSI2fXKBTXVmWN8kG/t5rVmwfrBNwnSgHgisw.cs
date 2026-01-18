namespace HAKSI2fXKBTXVmWN8kG
{
    using FastReport.Export.OoXML;
    using System;
    using System.Collections;
    using System.IO;
    using System.Runtime.CompilerServices;
    using UDVCqqf7l4GPQkmaFZk;
    using viLCXVfi7Egr2O9i2Q8;

    internal class t5rVmwfrBNwnSgHgisw : swB4ykfUqhy6IahUpgD
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal t5rVmwfrBNwnSgHgisw(PowerPoint2007Export  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.presentationml.slideMaster+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void gfbI9UN8l7G(PowerPoint2007Export  )
        {
            base.L4B2FAxiUB0( );
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:sldMaster xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:p=\"http://schemas.openxmlformats.org/presentationml/2006/main\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:cSld>");
            base.OSGI9Nyj0GH(stream);
            base.SimI9vH9JeW(stream, null);
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:cSld>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:clrMap bg1=\"lt1\" tx1=\"dk1\" bg2=\"lt2\" tx2=\"dk2\" accent1=\"accent1\" accent2=\"accent2\" accent3=\"accent3\" accent4=\"accent4\" accent5=\"accent5\" accent6=\"accent6\" hlink=\"hlink\" folHlink=\"folHlink\" />");
            this.wwnI9Rd1Ayx(stream,  .AO4IG8Rd5rp());
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:txStyles>");
            this.HcJI9CLJmTT(stream);
            this.tlUI9jGUWXt(stream);
            this.gy9I9ErJ2qb(stream);
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:txStyles>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:sldMaster>");
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J(this.FileName), stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gy9I9ErJ2qb(Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:otherStyle>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:defPPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:defRPr lang=\"en-US\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:defPPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:otherStyle>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HcJI9CLJmTT(Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:titleStyle>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:titleStyle>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tlUI9jGUWXt(Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:bodyStyle>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:bodyStyle>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/slideMaster";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wwnI9Rd1Ayx(Stream  , ArrayList  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:sldLayoutIdLst>");
            foreach (swB4ykfUqhy6IahUpgD gd in  )
            {
                ulong num;
                string[] strArray = new string[] { "<p:sldLayoutId id=", base.s3O2Fgidygv(num.ToString()), "r:id=", base.s3O2Fgidygv(gd.rId), "/>" };
                num = gd.dg8I9LtnCG3();
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , string.Concat(strArray));
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:sldLayoutIdLst>");
        }

        public override string FileName =>
            "ppt/slideMasters/slideMaster1.xml";
    }
}

