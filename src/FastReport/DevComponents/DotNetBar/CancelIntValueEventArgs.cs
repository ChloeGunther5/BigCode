namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    public class CancelIntValueEventArgs : CancelEventArgs
    {
        public int NewValue;
        public eEventSource EventSource;

        public CancelIntValueEventArgs();
    }
}

