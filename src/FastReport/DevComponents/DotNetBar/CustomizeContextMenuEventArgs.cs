namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class CustomizeContextMenuEventArgs : EventArgs
    {
        private readonly BaseItem parent;

        public CustomizeContextMenuEventArgs(BaseItem parentItem);

        public BaseItem Parent { get; }
    }
}

