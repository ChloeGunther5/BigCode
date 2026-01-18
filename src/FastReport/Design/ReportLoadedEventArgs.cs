namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class ReportLoadedEventArgs
    {
        private FastReport.Report VIfkuN2p3D;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ReportLoadedEventArgs(FastReport.Report report)
        {
            this.VIfkuN2p3D = report;
        }

        public FastReport.Report Report =>
            this.VIfkuN2p3D;
    }
}

