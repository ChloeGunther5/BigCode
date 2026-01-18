namespace FastReport.Export.Text
{
    using jLoUy8P3SRXO75ZSXPS;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    public static class TextExportPrint
    {
        [DllImport("winspool.drv", EntryPoint="ClosePrinter", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.Unicode, ExactSpelling=true)]
        internal static extern long Lae2s04nA31(IntPtr  );
        [DllImport("winspool.drv", EntryPoint="WritePrinter", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.Ansi, ExactSpelling=true)]
        internal static extern long MYT2sKDdfUf(IntPtr  , byte[]  , int  , ref int  );
        [DllImport("winspool.drv", EntryPoint="EndDocPrinter", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.Unicode, ExactSpelling=true)]
        internal static extern long O4s2smKb69g(IntPtr  );
        [DllImport("winspool.drv", EntryPoint="EndPagePrinter", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.Unicode, ExactSpelling=true)]
        internal static extern long oJ72sad7YZc(IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void PrintStream(string PrinterName, string DocName, int Copies, Stream Stream)
        {
            IntPtr ptr = new IntPtr();
            XJPUdZPIhSs3dYb7xXi xi = new XJPUdZPIhSs3dYb7xXi();
            int num = 0;
            xi.Ed52sbROyv0 = DocName;
            xi.ATN2shpNqqk = "RAW";
            ssP2sFaaucs(PrinterName, ref ptr, 0);
            pSV2sDqIg7H(ptr, 1, ref xi);
            s7C2sqnipxy(ptr);
            try
            {
                int count = 0x800;
                byte[] buffer = new byte[count];
                int num3 = 0;
                while (num3 < Copies)
                {
                    Stream.Position = 0L;
                    int num4 = count;
                    while (true)
                    {
                        if (num4 != count)
                        {
                            num3++;
                            break;
                        }
                        num4 = Stream.Read(buffer, 0, count);
                        MYT2sKDdfUf(ptr, buffer, num4, ref num);
                    }
                }
            }
            finally
            {
                oJ72sad7YZc(ptr);
                O4s2smKb69g(ptr);
                Lae2s04nA31(ptr);
            }
        }

        [DllImport("winspool.drv", EntryPoint="StartDocPrinter", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.Unicode)]
        internal static extern long pSV2sDqIg7H(IntPtr  , int  , ref XJPUdZPIhSs3dYb7xXi  );
        [DllImport("winspool.drv", EntryPoint="StartPagePrinter", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.Unicode, ExactSpelling=true)]
        internal static extern long s7C2sqnipxy(IntPtr  );
        [DllImport("winspool.drv", EntryPoint="OpenPrinter", CallingConvention=CallingConvention.StdCall, CharSet=CharSet.Unicode)]
        internal static extern long ssP2sFaaucs(string  , ref IntPtr  , int  );
    }
}

