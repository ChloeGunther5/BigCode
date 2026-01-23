namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class DockTabChangeEventArgs : EventArgs
    {
        public readonly BaseItem OldTab;
        public readonly BaseItem NewTab;
        public bool Cancel;

        public DockTabChangeEventArgs(BaseItem oldtab, BaseItem newtab);
    }
}

