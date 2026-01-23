namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class DockTabClosingEventArgs : EventArgs
    {
        public readonly FastReport.DevComponents.DotNetBar.DockContainerItem DockContainerItem;
        public bool Cancel;
        public bool RemoveDockTab;
        public readonly eEventSource Source;

        public DockTabClosingEventArgs(FastReport.DevComponents.DotNetBar.DockContainerItem item, eEventSource source)
        {
            this.DockContainerItem = item;
            this.Source = source;
        }
    }
}

