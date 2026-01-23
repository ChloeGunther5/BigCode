namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class ItemRemovedEventArgs : EventArgs
    {
        private readonly BaseItem parent;

        public ItemRemovedEventArgs(BaseItem parentItem);

        public BaseItem Parent { get; }
    }
}

