namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    public class CancelObjectValueEventArgs : CancelEventArgs
    {
        public object Data;

        public CancelObjectValueEventArgs(object o);
    }
}

