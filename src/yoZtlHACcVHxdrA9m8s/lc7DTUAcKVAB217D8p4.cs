namespace yoZtlHACcVHxdrA9m8s
{
    using FastReport.Export.OoXML;
    using LZiA8HA591HYXOLRBMy;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using UDVCqqf7l4GPQkmaFZk;

    internal class lc7DTUAcKVAB217D8p4 : GZQpuwAmKu9xibXG3C2
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-package.core-properties+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SE02DIif8II(OOExportBase  )
        {
            string str2;
            string name =  .Report.ReportInfo.Name;
            string description =  .Report.ReportInfo.Description;
            if ( .Report.ReportInfo.Author.Length == 0)
            {
                str2 = "FastReport.NET";
            }
            if (name.Length == 0)
            {
                name = Path.GetFileNameWithoutExtension( .Report.FileName);
            }
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<cp:coreProperties xmlns:cp=\"http://schemas.openxmlformats.org/package/2006/metadata/core-properties\" xmlns:dc=\"http://purl.org/dc/elements/1.1/\" xmlns:dcterms=\"http://purl.org/dc/terms/\" xmlns:dcmitype=\"http://purl.org/dc/dcmitype/\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<dc:title>" + name + "</dc:title>");
            if (description.Length != 0)
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<dc:subject>" + description + "</dc:subject>");
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<dc:creator>" + str2 + "</dc:creator>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</cp:coreProperties>");
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J(this.FileName), stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties";

        public override string FileName =>
            "docProps/core.xml";
    }
}

