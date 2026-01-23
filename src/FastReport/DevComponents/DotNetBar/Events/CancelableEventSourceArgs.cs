namespace FastReport.DevComponents.DotNetBar.Events
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    public class CancelableEventSourceArgs : EventSourceArgs
    {
        public bool Cancel;

        public CancelableEventSourceArgs(eEventSource source);
        public CancelableEventSourceArgs(eEventSource source, bool cancel);
    }
}

