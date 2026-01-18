namespace raAsvMAh5vDukrqoehA
{
    using FastReport.Export.OoXML;
    using LZiA8HA591HYXOLRBMy;
    using System;
    using System.IO;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using UDVCqqf7l4GPQkmaFZk;

    internal class LLXBo0AYOmNefnvry1r : GZQpuwAmKu9xibXG3C2
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.theme+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Hdy2DVSbyYV(OOExportBase  , string  , string  )
        {
            Assembly executingAssembly = Assembly.GetExecutingAssembly();
            executingAssembly.GetManifestResourceNames();
            Stream manifestResourceStream = executingAssembly.GetManifestResourceStream("FastReport.Export.OoXML.theme1.xml");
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
                     .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J( ), stream);
                    manifestResourceStream.Dispose();
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme";

        public override string FileName =>
            "ppt/theme/theme1.xml";
    }
}

