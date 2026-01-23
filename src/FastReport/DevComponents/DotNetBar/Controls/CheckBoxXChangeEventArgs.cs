namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    public class CheckBoxXChangeEventArgs : EventArgs
    {
        public bool Cancel;
        public readonly CheckBoxX NewChecked;
        public readonly CheckBoxX OldChecked;
        public readonly eEventSource EventSource = eEventSource.Code;

        public CheckBoxXChangeEventArgs(CheckBoxX oldchecked, CheckBoxX newchecked, eEventSource eventSource)
        {
            this.NewChecked = newchecked;
            this.OldChecked = oldchecked;
            this.EventSource = eventSource;
        }
    }
}

