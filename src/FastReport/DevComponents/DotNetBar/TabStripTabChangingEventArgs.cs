namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class TabStripTabChangingEventArgs : EventArgs
    {
        public readonly TabItem OldTab;
        public readonly TabItem NewTab;
        public bool Cancel;
        public readonly eEventSource EventSource;

        public TabStripTabChangingEventArgs(TabItem oldtab, TabItem newtab, eEventSource source);
    }
}

