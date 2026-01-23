namespace FastReport.DevComponents.DotNetBar.Events
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    public class EventSourceArgs : EventArgs
    {
        public readonly eEventSource Source;

        public EventSourceArgs(eEventSource source);
    }
}

