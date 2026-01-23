namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class TabStripTabChangedEventArgs : EventArgs
    {
        public readonly TabItem OldTab;
        public readonly TabItem NewTab;
        public readonly eEventSource EventSource;

        public TabStripTabChangedEventArgs(TabItem oldtab, TabItem newtab, eEventSource source);
    }
}

