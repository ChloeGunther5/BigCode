namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class TabStripTabMovedEventArgs : EventArgs
    {
        public readonly TabItem Tab;
        public readonly int OldIndex;
        public readonly int NewIndex;
        public bool Cancel;

        public TabStripTabMovedEventArgs(TabItem tab, int oldindex, int newindex);
    }
}

