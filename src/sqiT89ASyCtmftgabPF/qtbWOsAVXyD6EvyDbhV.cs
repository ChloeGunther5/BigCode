namespace sqiT89ASyCtmftgabPF
{
    using FastReport;
    using FastReport.Export.OoXML;
    using FastReport.Utils;
    using LZiA8HA591HYXOLRBMy;
    using System;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Runtime.CompilerServices;
    using UDVCqqf7l4GPQkmaFZk;

    internal class qtbWOsAVXyD6EvyDbhV : GZQpuwAmKu9xibXG3C2
    {
        private ReportComponentBase Bks2FiUhVhx;
        private string hAB2FSHSNuL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public qtbWOsAVXyD6EvyDbhV(ReportComponentBase  )
        {
            this.Bks2FiUhVhx =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.microsoft.com/xps/2005/06/required-resource";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string YNe2FMnCAFv(XPSExport  , ReportComponentBase  , bool  )
        {
             .PicturesCount++;
            object[] objArray = new object[] { "/Resources/",  .Name, ".",  .PicturesCount, ".png" };
            this.hAB2FSHSNuL = string.Concat(objArray);
            using (Image image = new Bitmap((int) Math.Round((double)  .Width), (int) Math.Round((double)  .Height)))
            {
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    using (GraphicCache cache = new GraphicCache())
                    {
                        graphics.TranslateTransform(- .AbsLeft, - .AbsTop);
                        if ( )
                        {
                            graphics.Clear(Color.White);
                        }
                         .Draw(new FRPaintEventArgs(graphics, 1f, 1f, cache));
                        MemoryStream stream = new MemoryStream();
                        image.Save(stream, ImageFormat.Png);
                        stream.Position = 0L;
                         .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J(this.hAB2FSHSNuL), stream);
                    }
                }
            }
            return this.hAB2FSHSNuL;
        }

        public override string FileName =>
            this.hAB2FSHSNuL;
    }
}

