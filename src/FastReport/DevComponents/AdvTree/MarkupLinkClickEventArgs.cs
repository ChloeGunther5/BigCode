namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class MarkupLinkClickEventArgs : EventArgs
    {
        public readonly string HRef = "";
        public readonly string Name = "";

        public MarkupLinkClickEventArgs(string name, string href)
        {
            this.HRef = href;
            this.Name = name;
        }
    }
}

