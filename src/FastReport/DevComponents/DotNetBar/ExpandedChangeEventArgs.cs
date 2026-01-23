namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class ExpandedChangeEventArgs : EventArgs
    {
        public readonly eEventSource EventSource = eEventSource.Code;
        public bool Cancel;
        public readonly bool NewExpandedValue;

        public ExpandedChangeEventArgs(eEventSource action, bool newExpandedValue)
        {
            this.EventSource = action;
            this.NewExpandedValue = newExpandedValue;
        }
    }
}

