namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class OpenSaveReportEventArgs
    {
        private FastReport.Report tBO8AYtum4;
        private string mLm8l9iUuZ = "";
        private object wrU8k40UHR;
        private bool MXs88ogCuK;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal OpenSaveReportEventArgs(FastReport.Report report, string fileName, object data, bool isPlugin)
        {
            this.tBO8AYtum4 = report;
            this.mLm8l9iUuZ = fileName;
            this.wrU8k40UHR = data;
            this.MXs88ogCuK = isPlugin;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool V558pmRlYL() => 
            this.MXs88ogCuK;

        public FastReport.Report Report =>
            this.tBO8AYtum4;

        public string FileName =>
            this.mLm8l9iUuZ;

        public object Data =>
            this.wrU8k40UHR;
    }
}

