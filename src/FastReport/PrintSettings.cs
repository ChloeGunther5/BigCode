namespace FastReport
{
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using NWD5hpRrER80JHGIgau;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class PrintSettings : IDisposable
    {
        private string Jc2I7l5btBe;
        private bool dFfI7kA5ly4;
        private bool BPQI78St3v1;
        private string l0yI7519LRA;
        private FastReport.PageRange MlEI7nZ7oXV;
        private string iN4I7Xg03wx;
        private int iu5I7MD6ky4;
        private bool ENyI7iDxP6L;
        private FastReport.PrintPages SHiI7SQLclj;
        private bool U9dI77K9rLI;
        private System.Drawing.Printing.Duplex V3TI74vv15O;
        private int adjI7180fAs;
        private FastReport.PrintMode vLPI7OjurbT;
        private float VfeI7voIJfu;
        private float IHWI7NwTS6F;
        private int v1yI7LCsMuF;
        private FastReport.PagesOnSheet NTUI7TrQxoa;
        private string[] hWFI7sJovpn;
        private bool lPFI7tYsQaa;
        private Graphics aEbI7Rmll7O;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PrintSettings()
        {
            this.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(PrintSettings source)
        {
            this.Printer = source.Printer;
            this.SavePrinterWithReport = source.SavePrinterWithReport;
            this.PrintToFile = source.PrintToFile;
            this.PrintToFileName = source.PrintToFileName;
            this.PageRange = source.PageRange;
            this.PageNumbers = source.PageNumbers;
            this.Copies = source.Copies;
            this.Collate = source.Collate;
            this.PrintPages = source.PrintPages;
            this.Reverse = source.Reverse;
            this.Duplex = source.Duplex;
            this.PaperSource = source.PaperSource;
            this.PrintMode = source.PrintMode;
            this.PrintOnSheetWidth = source.PrintOnSheetWidth;
            this.PrintOnSheetHeight = source.PrintOnSheetHeight;
            this.PrintOnSheetRawPaperSize = source.PrintOnSheetRawPaperSize;
            this.PagesOnSheet = source.PagesOnSheet;
            source.CopyNames.CopyTo(this.CopyNames, 0);
            this.ShowDialog = source.ShowDialog;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Clear()
        {
            this.Jc2I7l5btBe = "";
            this.dFfI7kA5ly4 = false;
            this.BPQI78St3v1 = false;
            this.l0yI7519LRA = "";
            this.MlEI7nZ7oXV = FastReport.PageRange.All;
            this.iN4I7Xg03wx = "";
            this.iu5I7MD6ky4 = 1;
            this.ENyI7iDxP6L = true;
            this.SHiI7SQLclj = FastReport.PrintPages.All;
            this.U9dI77K9rLI = false;
            this.V3TI74vv15O = System.Drawing.Printing.Duplex.Default;
            this.adjI7180fAs = 7;
            this.vLPI7OjurbT = FastReport.PrintMode.Default;
            this.VfeI7voIJfu = 210f;
            this.IHWI7NwTS6F = 297f;
            this.v1yI7LCsMuF = 0;
            this.NTUI7TrQxoa = FastReport.PagesOnSheet.One;
            this.hWFI7sJovpn = new string[0];
            this.lPFI7tYsQaa = true;
            this.UkQI7oYLRKP();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.UkQI7oYLRKP();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UkQI7oYLRKP()
        {
            if (this.aEbI7Rmll7O != null)
            {
                this.aEbI7Rmll7O.Dispose();
            }
            this.aEbI7Rmll7O = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Graphics UnnI7YRswl7()
        {
            if (this.aEbI7Rmll7O == null)
            {
                PrinterSettings settings = new PrinterSettings();
                try
                {
                    if (!string.IsNullOrEmpty(this.Printer))
                    {
                        settings.PrinterName = this.Printer;
                    }
                }
                catch
                {
                }
                try
                {
                    this.aEbI7Rmll7O = settings.CreateMeasurementGraphics();
                }
                catch
                {
                    this.aEbI7Rmll7O = null;
                }
            }
            return this.aEbI7Rmll7O;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void WH9I7pjtuSQ(FRWriter  , PrintSettings  )
        {
            if (this.SavePrinterWithReport && (this.Printer !=  .Printer))
            {
                 .WriteStr("PrintSettings.Printer", this.Printer);
            }
            if (this.SavePrinterWithReport !=  .SavePrinterWithReport)
            {
                 .WriteBool("PrintSettings.SavePrinterWithReport", this.SavePrinterWithReport);
            }
            if (this.PrintToFile !=  .PrintToFile)
            {
                 .WriteBool("PrintSettings.PrintToFile", this.PrintToFile);
            }
            if (this.PrintToFileName !=  .PrintToFileName)
            {
                 .WriteStr("PrintSettings.PrintToFileName", this.PrintToFileName);
            }
            if (this.PageRange !=  .PageRange)
            {
                 .WriteValue("PrintSettings.PageRange", this.PageRange);
            }
            if (this.PageNumbers !=  .PageNumbers)
            {
                 .WriteStr("PrintSettings.PageNumbers", this.PageNumbers);
            }
            if (this.Copies !=  .Copies)
            {
                 .WriteInt("PrintSettings.Copies", this.Copies);
            }
            if (this.Collate !=  .Collate)
            {
                 .WriteBool("PrintSettings.Collate", this.Collate);
            }
            if (this.PrintPages !=  .PrintPages)
            {
                 .WriteValue("PrintSettings.PrintPages", this.PrintPages);
            }
            if (this.Reverse !=  .Reverse)
            {
                 .WriteBool("PrintSettings.Reverse", this.Reverse);
            }
            if (this.Duplex !=  .Duplex)
            {
                 .WriteValue("PrintSettings.Duplex", this.Duplex);
            }
            if (this.PaperSource !=  .PaperSource)
            {
                 .WriteInt("PrintSettings.PaperSource", this.PaperSource);
            }
            if (this.PrintMode !=  .PrintMode)
            {
                 .WriteValue("PrintSettings.PrintMode", this.PrintMode);
            }
            if (this.PrintOnSheetWidth !=  .PrintOnSheetWidth)
            {
                 .WriteFloat("PrintSettings.PrintOnSheetWidth", this.PrintOnSheetWidth);
            }
            if (this.PrintOnSheetHeight !=  .PrintOnSheetHeight)
            {
                 .WriteFloat("PrintSettings.PrintOnSheetHeight", this.PrintOnSheetHeight);
            }
            if (this.PrintOnSheetRawPaperSize !=  .PrintOnSheetRawPaperSize)
            {
                 .WriteInt("PrintSettings.PrintOnSheetRawPaperSize", this.PrintOnSheetRawPaperSize);
            }
            if (this.PagesOnSheet !=  .PagesOnSheet)
            {
                 .WriteValue("PrintSettings.PagesOnSheet", this.PagesOnSheet);
            }
            if (! .AreEqual(this.CopyNames,  .CopyNames))
            {
                 .WriteValue("PrintSettings.CopyNames", this.CopyNames);
            }
            if (this.ShowDialog !=  .ShowDialog)
            {
                 .WriteBool("PrintSettings.ShowDialog", this.ShowDialog);
            }
        }

        [TypeConverter(typeof(WMVr16RijjMhY5FWF20))]
        public string Printer
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Jc2I7l5btBe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Jc2I7l5btBe = value;
                this.UkQI7oYLRKP();
            }
        }

        [DefaultValue(false)]
        public bool SavePrinterWithReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dFfI7kA5ly4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dFfI7kA5ly4 = value;
        }

        [DefaultValue(false)]
        public bool PrintToFile
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BPQI78St3v1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.BPQI78St3v1 = value;
        }

        public string PrintToFileName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.l0yI7519LRA;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.l0yI7519LRA = value;
        }

        [DefaultValue(0)]
        public FastReport.PageRange PageRange
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MlEI7nZ7oXV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MlEI7nZ7oXV = value;
        }

        public string PageNumbers
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iN4I7Xg03wx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.iN4I7Xg03wx = value;
        }

        [DefaultValue(1)]
        public int Copies
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iu5I7MD6ky4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.iu5I7MD6ky4 = value;
        }

        [DefaultValue(true)]
        public bool Collate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ENyI7iDxP6L;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ENyI7iDxP6L = value;
        }

        [DefaultValue(0)]
        public FastReport.PrintPages PrintPages
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.SHiI7SQLclj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.SHiI7SQLclj = value;
        }

        [DefaultValue(false)]
        public bool Reverse
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.U9dI77K9rLI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.U9dI77K9rLI = value;
        }

        [DefaultValue(-1)]
        public System.Drawing.Printing.Duplex Duplex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.V3TI74vv15O;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.V3TI74vv15O = value;
        }

        [DefaultValue(7)]
        public int PaperSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.adjI7180fAs;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.adjI7180fAs = value;
        }

        [DefaultValue(0)]
        public FastReport.PrintMode PrintMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vLPI7OjurbT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vLPI7OjurbT = value;
        }

        public float PrintOnSheetWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VfeI7voIJfu;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VfeI7voIJfu = value;
        }

        public float PrintOnSheetHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.IHWI7NwTS6F;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.IHWI7NwTS6F = value;
        }

        [DefaultValue(0)]
        public int PrintOnSheetRawPaperSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.v1yI7LCsMuF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.v1yI7LCsMuF = value;
        }

        [DefaultValue(0)]
        public FastReport.PagesOnSheet PagesOnSheet
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NTUI7TrQxoa;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NTUI7TrQxoa = value;
        }

        public string[] CopyNames
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hWFI7sJovpn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hWFI7sJovpn = value;
        }

        [DefaultValue(true)]
        public bool ShowDialog
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lPFI7tYsQaa;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lPFI7tYsQaa = value;
        }
    }
}

