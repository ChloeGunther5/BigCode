namespace UVhoaxFUKoD0hI74f6x
{
    using ELcj74yqOkOgaLxjADa;
    using FastReport;
    using FastReport.Utils;
    using FclhgWxZX2coKdWAkgL;
    using G1Aq9kPJ9Kugc0yn3dw;
    using KFRat2xKdSu4CiZ4y2G;
    using System;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;

    internal class UPxqT1FMlJyX2iJf8FW
    {
        private Report KBVI8R0ixbQ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public UPxqT1FMlJyX2iJf8FW(Report  )
        {
            this.KBVI8R0ixbQ =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IuSI8twpuHF(PrinterSettings  , int  )
        {
            using (PrintDocument document = new PrintDocument())
            {
                if (  != null)
                {
                    document.PrinterSettings =  ;
                }
                sot9cxxNryS0R47MkfE fe = null;
                switch (this.KBVI8R0ixbQ.PrintSettings.PrintMode)
                {
                    case PrintMode.Default:
                        fe = new fSurMTxEPMbTdhDhtj9(this.KBVI8R0ixbQ, document,  );
                        break;

                    case PrintMode.Split:
                        fe = new FdVu3AyAiwkgvZlEYF1(this.KBVI8R0ixbQ, document,  );
                        break;

                    case PrintMode.Scale:
                        fe = new Y9uLgePF9ZkTHZqpgXF(this.KBVI8R0ixbQ, document,  );
                        break;

                    default:
                        break;
                }
                document.PrintController = new StandardPrintController();
                document.PrintPage += new PrintPageEventHandler(fe.jEtj03j6NXb);
                document.QueryPageSettings += new QueryPageSettingsEventHandler(fe.gW0jwzUcTCW);
                Duplex duplex = this.KBVI8R0ixbQ.PrintSettings.Duplex;
                if (duplex != Duplex.Default)
                {
                    document.PrinterSettings.Duplex = duplex;
                }
                try
                {
                    this.KBVI8R0ixbQ.YkxgMGyiSon(ReportOperation.Printing);
                    Config.ReportSettings.Di123fOTEjW(this.KBVI8R0ixbQ);
                    try
                    {
                        document.Print();
                        Config.ReportSettings.B8T23BDWWte(this.KBVI8R0ixbQ);
                    }
                    catch
                    {
                    }
                }
                finally
                {
                    Config.ReportSettings.lwx23QJClUv(this.KBVI8R0ixbQ);
                    this.KBVI8R0ixbQ.YkxgMGyiSon(ReportOperation.None);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LXXI8spv8uM(PrinterSettings  , int  )
        {
            if (this.KBVI8R0ixbQ.PrintSettings.CopyNames.Length <= 0)
            {
                this.IuSI8twpuHF( ,  );
            }
            else
            {
                int copies = this.KBVI8R0ixbQ.PrintSettings.Copies;
                try
                {
                    this.KBVI8R0ixbQ.PrintSettings.Copies = 1;
                    for (int i = 1; i <= copies; i++)
                    {
                        this.KBVI8R0ixbQ.PreparedPages.hQ5I20iTltQ()["Copy#"] = i;
                        this.IuSI8twpuHF( ,  );
                    }
                }
                finally
                {
                    this.KBVI8R0ixbQ.PrintSettings.Copies = copies;
                    this.KBVI8R0ixbQ.PreparedPages.hQ5I20iTltQ().Remove("Copy#");
                }
            }
        }
    }
}

