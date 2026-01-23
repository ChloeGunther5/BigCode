namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class SuperTabStripTabColorChangedEventArgs : EventArgs
    {
        private SuperTabItem _Tab;

        public SuperTabStripTabColorChangedEventArgs(SuperTabItem tab);

        public SuperTabItem Tab { get; }
    }
}

