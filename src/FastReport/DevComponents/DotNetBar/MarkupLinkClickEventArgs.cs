namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class MarkupLinkClickEventArgs : EventArgs
    {
        public readonly string HRef;
        public readonly string Name;

        public MarkupLinkClickEventArgs(string name, string href);
    }
}

