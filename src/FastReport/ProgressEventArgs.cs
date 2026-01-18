namespace FastReport
{
    using System;
    using System.Runtime.CompilerServices;

    public class ProgressEventArgs
    {
        private string tkMRU4GcS8;
        private int dTPR9WXtRs;
        private int dBQRGr64fy;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ProgressEventArgs(string message, int progress, int total)
        {
            this.tkMRU4GcS8 = message;
            this.dTPR9WXtRs = progress;
            this.dBQRGr64fy = total;
        }

        public string Message =>
            this.tkMRU4GcS8;

        public int Progress =>
            this.dTPR9WXtRs;

        public int Total =>
            this.dBQRGr64fy;
    }
}

