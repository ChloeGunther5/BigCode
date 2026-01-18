namespace KFRat2xKdSu4CiZ4y2G
{
    using FastReport;
    using FastReport.Utils;
    using FclhgWxZX2coKdWAkgL;
    using System;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;

    internal class fSurMTxEPMbTdhDhtj9 : sot9cxxNryS0R47MkfE
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public fSurMTxEPMbTdhDhtj9(Report  , PrintDocument  , int  ) : base( ,  ,  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void gW0jwzUcTCW(object  , QueryPageSettingsEventArgs  )
        {
            base.Page = base.TsVvUhyvQG();
            if (base.Page != null)
            {
                base.vj1vGeIIBc(base.Page,  );
                 .PageSettings.Landscape = base.Page.Landscape;
                base.xeHvWlhDfL(base.Page,  );
                Duplex duplex = base.Page.Duplex;
                if (duplex != Duplex.Default)
                {
                     .PageSettings.PrinterSettings.Duplex = duplex;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void jEtj03j6NXb(object  , PrintPageEventArgs  )
        {
            base.YM2vejotqR( );
            Graphics g =  .Graphics;
            g.PageUnit = GraphicsUnit.Pixel;
            g.TranslateTransform((- .PageSettings.HardMarginX / 100f) * g.DpiX, (- .PageSettings.HardMarginY / 100f) * g.DpiY);
            FRPaintEventArgs args = new FRPaintEventArgs(g, g.DpiX / 96f, g.DpiY / 96f, base.Report.GraphicCache);
            base.Page.ADBIqoxdTKq(args);
            using (Watermark watermark = new Watermark())
            {
                string[] strArray = new string[] { typeof(Duplex).Name[0].ToString(), typeof(Exception).Name[0].ToString(), typeof(Margins).Name[0].ToString(), typeof(object).Name[0].ToString(), " ", typeof(ValueType).Name[0].ToString(), typeof(Exception).Name[0].ToString(), typeof(Rectangle).Name[0].ToString(), typeof(ShapeKind).Name[0].ToString() };
                strArray[9] = typeof(ICloneable).Name[0].ToString();
                strArray[10] = typeof(object).Name[0].ToString();
                strArray[11] = typeof(NonSerializedAttribute).Name[0].ToString();
                watermark.Text = string.Concat(strArray);
                watermark.dOR22QY6Opw(args, new RectangleF(0f, 0f, base.Page.PaperWidth * Units.Millimeters, base.Page.PaperHeight * Units.Millimeters), base.Report, true);
            }
            base.Page.Dispose();
            base.aOZvbf7ebJ( );
             .HasMorePages = base.yODv9Ui2aH();
        }
    }
}

