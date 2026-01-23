namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class CheckStateConvertEventArgs : EventArgs
    {
        public readonly object Value;
        public System.Windows.Forms.CheckState? CheckState;

        public CheckStateConvertEventArgs(object value);
    }
}

