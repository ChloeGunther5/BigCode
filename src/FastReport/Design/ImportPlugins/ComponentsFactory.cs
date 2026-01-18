namespace FastReport.Design.ImportPlugins
{
    using FastReport;
    using FastReport.Barcode;
    using FastReport.Matrix;
    using FastReport.MSChart;
    using FastReport.Table;
    using System;
    using System.Runtime.CompilerServices;

    public static class ComponentsFactory
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static BarcodeObject CreateBarcodeObject(string name, Base parent) => 
            new BarcodeObject { 
                Name = name,
                Parent = parent
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ChildBand CreateChildBand(BandBase parent)
        {
            ChildBand child = new ChildBand();
            parent.AddChild(child);
            child.CreateUniqueName();
            return child;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static DataBand CreateDataBand(ReportPage page)
        {
            DataBand band = new DataBand();
            page.Bands.Add(band);
            band.CreateUniqueName();
            return band;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static LineObject CreateLineObject(string name, Base parent) => 
            new LineObject { 
                Name = name,
                Parent = parent
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static MatrixObject CreateMatrixObject(string name, Base parent) => 
            new MatrixObject { 
                Name = name,
                Parent = parent
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static MSChartObject CreateMSChartObject(string name, Base parent) => 
            new MSChartObject { 
                Name = name,
                Parent = parent
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static PageFooterBand CreatePageFooterBand(ReportPage page)
        {
            PageFooterBand band = new PageFooterBand();
            page.PageFooter = band;
            band.CreateUniqueName();
            return band;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static PageHeaderBand CreatePageHeaderBand(ReportPage page)
        {
            PageHeaderBand band = new PageHeaderBand();
            page.PageHeader = band;
            band.CreateUniqueName();
            return band;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static PictureObject CreatePictureObject(string name, Base parent) => 
            new PictureObject { 
                Name = name,
                Parent = parent
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ReportPage CreateReportPage(Report report)
        {
            ReportPage page = new ReportPage();
            report.Pages.Add(page);
            page.CreateUniqueName();
            return page;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ReportSummaryBand CreateReportSummaryBand(ReportPage page)
        {
            ReportSummaryBand band = new ReportSummaryBand();
            page.ReportSummary = band;
            band.CreateUniqueName();
            return band;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ReportTitleBand CreateReportTitleBand(ReportPage page)
        {
            ReportTitleBand band = new ReportTitleBand();
            page.ReportTitle = band;
            band.CreateUniqueName();
            return band;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ShapeObject CreateShapeObject(string name, Base parent) => 
            new ShapeObject { 
                Name = name,
                Parent = parent
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static SubreportObject CreateSubreportObject(string name, Base parent) => 
            new SubreportObject { 
                Name = name,
                Parent = parent
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static TableObject CreateTableObject(string name, Base parent) => 
            new TableObject { 
                Name = name,
                Parent = parent
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static TextObject CreateTextObject(string name, Base parent) => 
            new TextObject { 
                Name = name,
                Parent = parent
            };

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static ZipCodeObject CreateZipCodeObject(string name, Base parent) => 
            new ZipCodeObject { 
                Name = name,
                Parent = parent
            };
    }
}

