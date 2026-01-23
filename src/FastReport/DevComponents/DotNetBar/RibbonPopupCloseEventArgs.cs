namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class RibbonPopupCloseEventArgs : EventArgs
    {
        public bool Cancel;
        public object Source;
        public eEventSource EventSource = eEventSource.Code;

        public RibbonPopupCloseEventArgs(object source, eEventSource eventSource)
        {
            this.Source = source;
            this.EventSource = eventSource;
        }
    }
}

