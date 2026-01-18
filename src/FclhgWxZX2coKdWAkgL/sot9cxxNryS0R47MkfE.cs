namespace FclhgWxZX2coKdWAkgL
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;
    using TkpqkTeOgFVop0egfK;

    internal abstract class sot9cxxNryS0R47MkfE
    {
        private FastReport.Report rFKvP2uK3M;
        private PrintDocument N7pvHObbd5;
        private IRweb2vTKa5jdrOYm6 FqHvxOMr7Z;
        private ReportPage J0Bvf7lB4J;
        private int KXvvQ90Ucj;
        private int POtvdxDRTB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public sot9cxxNryS0R47MkfE(FastReport.Report  , PrintDocument  , int  )
        {
            this.rFKvP2uK3M =  ;
            this.N7pvHObbd5 =  ;
            this.FqHvxOMr7Z = new IRweb2vTKa5jdrOYm6( ,  );
            if (!string.IsNullOrEmpty( .PrintSettings.Printer))
            {
                this.N7pvHObbd5.PrinterSettings.PrinterName =  .PrintSettings.Printer;
            }
            if ( .PrintSettings.PrintToFile)
            {
                this.N7pvHObbd5.PrinterSettings.PrintFileName =  .PrintSettings.PrintToFileName;
                this.N7pvHObbd5.PrinterSettings.PrintToFile = true;
            }
            this.N7pvHObbd5.DocumentName = string.IsNullOrEmpty( .ReportInfo.Name) ?  .FileName :  .ReportInfo.Name;
            if ( .PrintSettings.Copies < 1)
            {
                 .PrintSettings.Copies = 1;
            }
            this.N7pvHObbd5.PrinterSettings.Copies = (short)  .PrintSettings.Copies;
            this.N7pvHObbd5.PrinterSettings.Collate =  .PrintSettings.Collate;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void aOZvbf7ebJ(PrintPageEventArgs  )
        {
            if (this.Report.Aborted)
            {
                 .Cancel = true;
            }
        }

        public abstract void gW0jwzUcTCW(object  , QueryPageSettingsEventArgs  );
        public abstract void jEtj03j6NXb(object  , PrintPageEventArgs  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int jGCvakHAUi() => 
            this.KXvvQ90Ucj;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void oS3vmxiDxB(int  )
        {
            this.KXvvQ90Ucj =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private PaperSize rDjvEOtCe0(PrinterSettings.PaperSizeCollection  , float  , float  , int  )
        {
            PaperSize size2;
            using (IEnumerator enumerator =  .GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        PaperSize current = (PaperSize) enumerator.Current;
                        float num = (((float) current.Width) / 100f) * 25.4f;
                        float num2 = (((float) current.Height) / 100f) * 25.4f;
                        if (((Math.Abs((float) (  - num)) >= 5f) || (Math.Abs((float) (  - num2)) >= 5f)) || ((  != 0) && (current.RawKind !=  )))
                        {
                            continue;
                        }
                        size2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return size2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PrintDocument sZyvh36D3f() => 
            this.N7pvHObbd5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected ReportPage TsVvUhyvQG()
        {
            this.KXvvQ90Ucj = 0;
            return (!this.Pages.Qb7VRQKZ1q(ref this.KXvvQ90Ucj) ? null : this.Report.PreparedPages.GetPage(this.KXvvQ90Ucj));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void vj1vGeIIBc(ReportPage  , QueryPageSettingsEventArgs  )
        {
            float paperWidth =  .PaperWidth;
            float paperHeight =  .PaperHeight;
            if ( .Landscape)
            {
                paperWidth =  .PaperHeight;
                paperHeight =  .PaperWidth;
            }
            this.VVvv34F4mN(paperWidth, paperHeight,  .RawPaperSize,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void VVvv34F4mN(float  , float  , int  , QueryPageSettingsEventArgs  )
        {
            PaperSize size = null;
            if (  != 0)
            {
                size = this.rDjvEOtCe0( .PageSettings.PrinterSettings.PaperSizes,  ,  ,  );
            }
            size ??= this.rDjvEOtCe0( .PageSettings.PrinterSettings.PaperSizes,  ,  , 0);
            if (size == null)
            {
                size = new PaperSize {
                    Width = (int) Math.Round((double) ((  / 25.4f) * 100f)),
                    Height = (int) Math.Round((double) ((  / 25.4f) * 100f))
                };
            }
             .PageSettings.PaperSize = size;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void xeHvWlhDfL(ReportPage  , QueryPageSettingsEventArgs  )
        {
            int paperSource = this.Report.PrintSettings.PaperSource;
            if (paperSource == 7)
            {
                paperSource = (this.jGCvakHAUi() == 0) ?  .FirstPageSource :  .OtherPagesSource;
            }
            if (paperSource != 7)
            {
                foreach (PaperSource source in  .PageSettings.PrinterSettings.PaperSources)
                {
                    if (source.RawKind == paperSource)
                    {
                         .PageSettings.PaperSource = source;
                        break;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void YM2vejotqR(PrintPageEventArgs  )
        {
            this.POtvdxDRTB++;
            Config.ReportSettings.MoS236G2jHZ(this.Report, string.Format(Res.Get("Messages,PrintingPage"), this.POtvdxDRTB), this.POtvdxDRTB, 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected bool yODv9Ui2aH() => 
            this.Pages.Count > 0;

        public FastReport.Report Report =>
            this.rFKvP2uK3M;

        public IRweb2vTKa5jdrOYm6 Pages =>
            this.FqHvxOMr7Z;

        public ReportPage Page
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.J0Bvf7lB4J;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.J0Bvf7lB4J = value;
        }
    }
}

