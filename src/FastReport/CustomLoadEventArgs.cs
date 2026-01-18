namespace FastReport
{
    using System;
    using System.Runtime.CompilerServices;

    public class CustomLoadEventArgs : EventArgs
    {
        private string QhDRj6Rhc7;
        private FastReport.Report BsrREdbOmd;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CustomLoadEventArgs(string fileName, FastReport.Report report)
        {
            this.QhDRj6Rhc7 = fileName;
            this.BsrREdbOmd = report;
        }

        public string FileName =>
            this.QhDRj6Rhc7;

        public FastReport.Report Report =>
            this.BsrREdbOmd;
    }
}

