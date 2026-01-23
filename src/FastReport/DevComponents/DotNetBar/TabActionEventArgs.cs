namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class TabActionEventArgs : EventArgs
    {
        private BaseItem _Tab;

        public TabActionEventArgs(BaseItem tab);

        public BaseItem Tab { get; }
    }
}

