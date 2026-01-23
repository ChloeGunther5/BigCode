namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    public class SuperTabStripTabActionCancelEventArgs : CancelEventArgs
    {
        private BaseItem _Tab;

        public SuperTabStripTabActionCancelEventArgs(BaseItem tab);

        public BaseItem Tab { get; }
    }
}

