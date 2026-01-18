namespace FastReport.Design.ExportPlugins.FR3
{
    using FastReport;
    using FastReport.Barcode;
    using FastReport.Design;
    using FastReport.Matrix;
    using FastReport.MSChart;
    using FastReport.Table;
    using FastReport.Utils;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;

    public class FR3ExportPlugin : ExportPlugin
    {
        private StreamWriter eoEMhOHHGX;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FR3ExportPlugin()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FR3ExportPlugin(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void APUMwqfx5h()
        {
            this.eoEMhOHHGX.WriteLine("<?xml version=\"1.0\" encoding=\"utf-8\" standalone=\"no\"?>");
            this.eoEMhOHHGX.Write("<TfrxReport Version=\"4.8.222\" DotMatrixReport=\"False\"");
            this.mXBMSFMvAT();
            this.s1hM7WJQny();
            this.eoEMhOHHGX.WriteLine(">");
            this.jRQM4vvQ2D();
            this.krsMb66XWv();
            this.eoEMhOHHGX.WriteLine("</TfrxReport>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dB4MvShGuG(TextObject  )
        {
            this.lZ4MOTDxVu( , "TfrxMemoView");
            this.eoEMhOHHGX.Write(" Color=\"" + UnitsConverter.ColorToTColor( .FillColor) + "\"");
            this.eoEMhOHHGX.Write(" Font.Charset=\"1\"");
            this.eoEMhOHHGX.Write(" Font.Color=\"" + UnitsConverter.ColorToTColor( .TextColor) + "\"");
            this.eoEMhOHHGX.Write(" Font.Height=\"" + UnitsConverter.ConvertFontSize( .Font.Size) + "\"");
            this.eoEMhOHHGX.Write(" Font.Name=\"" +  .Font.Name + "\"");
            this.eoEMhOHHGX.Write(" Font.Style=\"" + UnitsConverter.ConvertFontStyle( .Font.Style) + "\"");
            this.eoEMhOHHGX.Write(" HAlign=\"" + UnitsConverter.ConvertHorzAlign( .HorzAlign) + "\"");
            this.eoEMhOHHGX.Write(" ParentFont=\"False\"");
            this.eoEMhOHHGX.Write(" VAlign=\"" + UnitsConverter.ConvertVertAlign( .VertAlign) + "\"");
            this.eoEMhOHHGX.Write(" Text=\"" + this.P69MiMcotW( .Text) + "\"");
            this.eoEMhOHHGX.WriteLine("/>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DMOMeGqudV(ReportPage  )
        {
            this.eoEMhOHHGX.Write("  <TfrxReportPage Name=\"" +  .Name + "\"");
            this.eoEMhOHHGX.Write(" PaperWidth=\"" +  .PaperWidth.ToString() + "\"");
            this.eoEMhOHHGX.Write(" PaperHeight=\"" +  .PaperHeight.ToString() + "\"");
            this.eoEMhOHHGX.Write(" PaperSize=\"" +  .RawPaperSize.ToString() + "\"");
            this.eoEMhOHHGX.Write(" LeftMargin=\"" +  .LeftMargin.ToString() + "\"");
            this.eoEMhOHHGX.Write(" RightMargin=\"" +  .RightMargin.ToString() + "\"");
            this.eoEMhOHHGX.Write(" TopMargin=\"" +  .TopMargin.ToString() + "\"");
            this.eoEMhOHHGX.Write(" BottomMargin=\"" +  .BottomMargin.ToString() + "\"");
            this.eoEMhOHHGX.Write(" ColumnWidth=\"" +  .Columns.Width.ToString() + "\"");
            this.eoEMhOHHGX.Write(" ColumnPositions.Text=\"\"");
            this.eoEMhOHHGX.Write(" HGuides.Text=\"\"");
            this.eoEMhOHHGX.Write(" VGuides.Text=\"\"");
            this.eoEMhOHHGX.WriteLine(">");
            this.N6eMW6V4Mu( );
            this.eoEMhOHHGX.WriteLine("  </TfrxReportPage>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dXfMLNZfnX(LineObject  )
        {
            this.lZ4MOTDxVu( , "TfrxLineView");
            this.eoEMhOHHGX.WriteLine("/>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFilter() => 
            new MyRes("FileFilters").Get("Fr3File");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GP9MN0Vxs5(PictureObject  )
        {
            this.lZ4MOTDxVu( , "TfrxPictureView");
            this.eoEMhOHHGX.WriteLine("/>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jRQM4vvQ2D()
        {
            this.eoEMhOHHGX.WriteLine("  <TfrxDataPage Name=\"Data\" Height=\"1000\" Left=\"0\" Top=\"0\" Width=\"1000\"/>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void krsMb66XWv()
        {
            foreach (ReportPage page in base.Report.Pages)
            {
                this.DMOMeGqudV(page);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KyOMjG5Epy(BandBase  , string  )
        {
            this.eoEMhOHHGX.Write("    <" +   + " Name=\"" +  .Name + "\"");
            this.eoEMhOHHGX.Write(" Height=\"" +  .Height.ToString() + "\"");
            this.eoEMhOHHGX.Write(" Left=\"" +  .Left.ToString() + "\"");
            this.eoEMhOHHGX.Write(" Top=\"" +  .Top.ToString() + "\"");
            this.eoEMhOHHGX.Write(" Width=\"" +  .Width.ToString() + "\"");
            if ( .Child != null)
            {
                this.eoEMhOHHGX.Write(" Child=\"" +  .Child.Name + "\"");
            }
            this.eoEMhOHHGX.WriteLine(">");
            this.Px9MRAUSSr( );
            this.eoEMhOHHGX.WriteLine("    </" +   + ">");
            this.RSEMCkFTGy( .Child);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lZ4MOTDxVu(ReportComponentBase  , string  )
        {
            this.eoEMhOHHGX.Write("      <" +   + " Name=\"" +  .Name + "\"");
            this.eoEMhOHHGX.Write(" Height=\"" +  .Height.ToString() + "\"");
            this.eoEMhOHHGX.Write(" Left=\"" +  .Left.ToString() + "\"");
            this.eoEMhOHHGX.Write(" Top=\"" +  .Top.ToString() + "\"");
            this.eoEMhOHHGX.Write(" Width=\"" +  .Width.ToString() + "\"");
            this.eoEMhOHHGX.Write(" Visible=\"" +  .Visible.ToString() + "\"");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mXBMSFMvAT()
        {
            this.eoEMhOHHGX.Write(" EngineOptions.DoublePass=\"" + base.Report.DoublePass.ToString() + "\"");
            this.eoEMhOHHGX.Write(" EngineOptions.UseFileCache=\"" + base.Report.UseFileCache.ToString() + "\"");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void N6eMW6V4Mu(ReportPage  )
        {
            this.PMlMEEbDyY( .ReportTitle);
            this.NpoMUgwwuZ( .PageHeader);
            this.qo3M9LQmhX( .Bands);
            this.QQlMGWB6sy( .PageFooter);
            this.sppM3WbfPt( .ReportSummary);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NpoMUgwwuZ(PageHeaderBand  )
        {
            if (  != null)
            {
                this.KyOMjG5Epy( , "TfrxPageHeader");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ooqMT7m4EX(TableObject  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string P69MiMcotW(string  )
        {
              =  .Replace("&", "&amp;");
              =  .Replace("'", "&apos;");
              =  .Replace("\"", "&quot;");
              =  .Replace("<", "&lt;");
              =  .Replace(">", "&gt;");
              =  .Replace(Environment.NewLine, "&#13;&#10;");
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PMlMEEbDyY(ReportTitleBand  )
        {
            if (  != null)
            {
                this.KyOMjG5Epy( , "TfrxReportTitle");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ppQM1dgPJT(Border  )
        {
            this.eoEMhOHHGX.Write(" Frame.Typ=\"\"");
            this.eoEMhOHHGX.Write(" Frame.LeftLine.Color=\"" + UnitsConverter.ColorToTColor( .LeftLine.Color) + "\"");
            this.eoEMhOHHGX.Write(" Frame.TopLine.Color=\"" + UnitsConverter.ColorToTColor( .TopLine.Color) + "\"");
            this.eoEMhOHHGX.Write(" Frame.RightLine.Color=\"" + UnitsConverter.ColorToTColor( .RightLine.Color) + "\"");
            this.eoEMhOHHGX.Write(" Frame.BottomLine.Color=\"" + UnitsConverter.ColorToTColor( .BottomLine.Color) + "\"");
            this.eoEMhOHHGX.Write(" Frame.LeftLine.Style=\"" + UnitsConverter.ConvertLineStyle( .LeftLine.Style) + "\"");
            this.eoEMhOHHGX.Write(" Frame.TopLine.Style=\"" + UnitsConverter.ConvertLineStyle( .TopLine.Style) + "\"");
            this.eoEMhOHHGX.Write(" Frame.RightLine.Style=\"" + UnitsConverter.ConvertLineStyle( .RightLine.Style) + "\"");
            this.eoEMhOHHGX.Write(" Frame.BottomLine.Style=\"" + UnitsConverter.ConvertLineStyle( .BottomLine.Style) + "\"");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Px9MRAUSSr(BandBase  )
        {
            foreach (ReportComponentBase base2 in  .Objects)
            {
                switch (base2)
                {
                    case (TextObject _):
                        this.dB4MvShGuG(base2 as TextObject);
                        continue;
                        break;
                }
                if (base2 is PictureObject)
                {
                    this.GP9MN0Vxs5(base2 as PictureObject);
                    continue;
                }
                if (base2 is LineObject)
                {
                    this.dXfMLNZfnX(base2 as LineObject);
                    continue;
                }
                if (!(base2 is ShapeObject) && (!(base2 is SubreportObject) && (!(base2 is TableObject) && (!(base2 is MatrixObject) && (!(base2 is BarcodeObject) && (!(base2 is RichObject) && (!(base2 is CheckBoxObject) && (!(base2 is MSChartObject) && !(base2 is ZipCodeObject)))))))))
                {
                    CellularTextObject obj1 = base2 as CellularTextObject;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qo3M9LQmhX(BandCollection  )
        {
            foreach (DataBand band in  )
            {
                this.KyOMjG5Epy(band, "TfrxMasterData");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QQlMGWB6sy(PageFooterBand  )
        {
            if (  != null)
            {
                this.KyOMjG5Epy( , "TfrxPageFooter");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RSEMCkFTGy(ChildBand  )
        {
            if (  != null)
            {
                this.KyOMjG5Epy( , "TfrxChild");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void s1hM7WJQny()
        {
            this.eoEMhOHHGX.Write(" ReportOptions.Author=\"" + base.Report.ReportInfo.Author + "\"");
            this.eoEMhOHHGX.Write(" ReportOptions.Description.Text=\"" + this.P69MiMcotW(base.Report.ReportInfo.Description) + "\"");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveReport(Report report, string filename)
        {
            base.Report = report;
            using (this.eoEMhOHHGX = new StreamWriter(new FileStream(filename, FileMode.Create)))
            {
                this.APUMwqfx5h();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sppM3WbfPt(ReportSummaryBand  )
        {
            if (  != null)
            {
                this.KyOMjG5Epy( , "TfrxReportSummary");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ua9MtUHvGo(MSChartObject  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wB8MsKZF3O(MatrixObject  )
        {
        }
    }
}

