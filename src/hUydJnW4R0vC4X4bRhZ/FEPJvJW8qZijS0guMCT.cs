namespace hUydJnW4R0vC4X4bRhZ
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

    internal class FEPJvJW8qZijS0guMCT : GZQpuwAmKu9xibXG3C2
    {
        private string GtAIymn90un;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal FEPJvJW8qZijS0guMCT(string  )
        {
            this.GtAIymn90un =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK()
        {
            throw new Exception("Content type not defined");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void TRrIyaVgTnu(ReportComponentBase  , OOExportBase  , bool  )
        {
            float scaleX = 1f;
            bool flag = true;
            ImageFormat png = ImageFormat.Png;
            using (Image image = new Bitmap((int) Math.Round((double) ( .Width * scaleX)), (int) Math.Round((double) ( .Height * scaleX))))
            {
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    using (GraphicCache cache = new GraphicCache())
                    {
                        graphics.TranslateTransform(- .AbsLeft * scaleX, - .AbsTop * scaleX);
                        if (flag)
                        {
                            graphics.Clear(Color.White);
                        }
                        if ( )
                        {
                             .DrawBackground(new FRPaintEventArgs(graphics, scaleX, scaleX, cache));
                        }
                        else
                        {
                             .Draw(new FRPaintEventArgs(graphics, scaleX, scaleX, cache));
                        }
                        MemoryStream stream = new MemoryStream();
                        image.Save(stream, png);
                        stream.Position = 0L;
                         .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J(this.GtAIymn90un), stream);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image";

        public override string FileName =>
            this.GtAIymn90un;
    }
}

