namespace G1Aq9kPJ9Kugc0yn3dw
{
    using FastReport;
    using FastReport.Utils;
    using FclhgWxZX2coKdWAkgL;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;

    internal class Y9uLgePF9ZkTHZqpgXF : sot9cxxNryS0R47MkfE
    {
        private bool mZj2vyIqnnb;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Y9uLgePF9ZkTHZqpgXF(Report  , PrintDocument  , int  ) : base( ,  ,  )
        {
            this.mZj2vyIqnnb = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void gW0jwzUcTCW(object  , QueryPageSettingsEventArgs  )
        {
            if (this.mZj2vyIqnnb)
            {
                base.Page = base.TsVvUhyvQG();
            }
            this.mZj2vyIqnnb = false;
            if (base.Page != null)
            {
                base.VVvv34F4mN(base.Report.PrintSettings.PrintOnSheetWidth, base.Report.PrintSettings.PrintOnSheetHeight, base.Report.PrintSettings.PrintOnSheetRawPaperSize,  );
                bool flag = (base.Report.PrintSettings.PagesOnSheet == PagesOnSheet.Two) || (base.Report.PrintSettings.PagesOnSheet == PagesOnSheet.Eight);
                bool flag2 = base.Page.PaperWidth > base.Page.PaperHeight;
                 .PageSettings.Landscape = flag ? !flag2 : flag2;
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
            int num;
            int num2;
            float num3;
            float num6;
            float num7;
            float num8;
            float num10;
            int num11;
            base.YM2vejotqR( );
            if (base.Page == null)
            {
                goto TR_0000;
            }
            else
            {
                num = 0;
                num2 = 0;
                num3 = 0f;
                float printOnSheetWidth = base.Report.PrintSettings.PrintOnSheetWidth;
                float printOnSheetHeight = base.Report.PrintSettings.PrintOnSheetHeight;
                bool flag = base.Page.PaperWidth > base.Page.PaperHeight;
                if (flag)
                {
                    printOnSheetWidth = base.Report.PrintSettings.PrintOnSheetHeight;
                    printOnSheetHeight = base.Report.PrintSettings.PrintOnSheetWidth;
                }
                switch (base.Report.PrintSettings.PagesOnSheet)
                {
                    case PagesOnSheet.One:
                        num = 1;
                        num2 = 1;
                        num3 = Math.Min((float) (printOnSheetWidth / base.Page.PaperWidth), (float) (printOnSheetHeight / base.Page.PaperHeight));
                        break;

                    case PagesOnSheet.Two:
                        num = 2;
                        num2 = 1;
                        if (flag)
                        {
                            num = 1;
                            num2 = 2;
                        }
                        num3 = Math.Min((float) (printOnSheetHeight / base.Page.PaperWidth), (float) (printOnSheetWidth / base.Page.PaperHeight));
                        break;

                    case PagesOnSheet.Four:
                        num = 2;
                        num2 = 2;
                        num3 = Math.Min((float) (printOnSheetWidth / base.Page.PaperWidth), (float) (printOnSheetHeight / base.Page.PaperHeight)) / 2f;
                        break;

                    case PagesOnSheet.Eight:
                        num = 4;
                        num2 = 2;
                        if (flag)
                        {
                            num = 2;
                            num2 = 4;
                        }
                        num3 = Math.Min((float) (printOnSheetHeight / base.Page.PaperWidth), (float) (printOnSheetWidth / base.Page.PaperHeight)) / 2f;
                        break;

                    default:
                        break;
                }
                num6 = base.Page.PaperWidth * num3;
                num7 = base.Page.PaperHeight * num3;
                num8 = ( .PageSettings.HardMarginX / 100f) * 25.4f;
                num10 = -(( .PageSettings.HardMarginY / 100f) * 25.4f);
                num11 = 0;
            }
            goto TR_0013;
        TR_0000:
            base.aOZvbf7ebJ( );
             .HasMorePages = !ReferenceEquals(base.Page, null);
            return;
        TR_0002:
            if (base.Page != null)
            {
                num10 += num7;
                num11++;
            }
            else
            {
                goto TR_0000;
            }
        TR_0013:
            while (true)
            {
                if (num11 >= num2)
                {
                    break;
                }
                float num12 = -num8;
                int num13 = 0;
                while (true)
                {
                    while (true)
                    {
                        if (num13 < num)
                        {
                            Graphics g =  .Graphics;
                            GraphicsState gstate = g.Save();
                            try
                            {
                                g.PageUnit = GraphicsUnit.Pixel;
                                g.TranslateTransform(((num12 * Units.Millimeters) * g.DpiX) / 96f, ((num10 * Units.Millimeters) * g.DpiY) / 96f);
                                g.ScaleTransform(num3, num3);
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
                            }
                            finally
                            {
                                g.Restore(gstate);
                            }
                        }
                        else
                        {
                            goto TR_0002;
                        }
                        break;
                    }
                    num12 += num6;
                    base.Page.Dispose();
                    base.Page = base.TsVvUhyvQG();
                    if (base.Page == null)
                    {
                        goto TR_0002;
                    }
                    else
                    {
                        num13++;
                    }
                }
            }
            goto TR_0000;
        }
    }
}

