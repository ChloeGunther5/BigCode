namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class CheckBoxChangeEventArgs : EventArgs
    {
        public bool Cancel;
        public readonly CheckBoxItem NewChecked;
        public readonly CheckBoxItem OldChecked;
        public readonly eEventSource EventSource;

        public CheckBoxChangeEventArgs(CheckBoxItem oldchecked, CheckBoxItem newchecked, eEventSource eventSource);
    }
}

