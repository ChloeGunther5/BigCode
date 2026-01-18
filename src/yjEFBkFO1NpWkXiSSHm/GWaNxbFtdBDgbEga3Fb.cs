namespace yjEFBkFO1NpWkXiSSHm
{
    using FastReport.Export.OoXML;
    using LZiA8HA591HYXOLRBMy;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using UDVCqqf7l4GPQkmaFZk;
    using VINaT4FhCGjWWalm5f9;

    internal class GWaNxbFtdBDgbEga3Fb : GZQpuwAmKu9xibXG3C2
    {
        private List<eS3evHFYy7ZJat2cWVd> I67IMXlqSCR = new List<eS3evHFYy7ZJat2cWVd>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal eS3evHFYy7ZJat2cWVd[] BL7IM5cUm3V() => 
            this.I67IMXlqSCR.ToArray();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void InnIMkqd3CZ(Excel2007Export  )
        {
            MemoryStream stream = new MemoryStream();
            StringBuilder builder = new StringBuilder(0x1000);
            builder.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            builder.AppendLine("<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");
            builder.AppendLine("<fileVersion appName=\"xl\" lastEdited=\"4\" lowestEdited=\"4\" rupBuild=\"4505\" />");
            builder.AppendLine("<workbookPr defaultThemeVersion=\"124226\" />");
            builder.AppendLine("<bookViews>");
            builder.AppendLine("<workbookView xWindow=\"0\" yWindow=\"0\" windowWidth=\"8610\" windowHeight=\"6225\" />");
            builder.AppendLine("</bookViews>");
            builder.AppendLine("<sheets>");
            int num = 0;
            foreach (eS3evHFYy7ZJat2cWVd vd in this.I67IMXlqSCR)
            {
                string name = vd.Name;
                if (name.Length == 0)
                {
                    num++;
                    name = "Page_" + num.ToString();
                }
                builder.Append("<sheet name=").Append(base.s3O2Fgidygv(name)).Append(" sheetId=").Append(base.s3O2Fgidygv(vd.n3GIMvn6JkO())).Append(" r:id=").Append(base.s3O2Fgidygv(vd.rId)).AppendLine(" />");
            }
            builder.AppendLine("</sheets>");
            builder.AppendLine("<calcPr calcId=\"124519\" />");
            builder.AppendLine("</workbook>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx(stream, builder.ToString());
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream(this.FileName, stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void wYlIM8fgVUp(eS3evHFYy7ZJat2cWVd  )
        {
            this.I67IMXlqSCR.Add( );
            base.PGW2Flfh8Wk(this.I67IMXlqSCR.Count + 20,  );
        }

        public override string FileName =>
            "xl/workbook.xml";
    }
}

