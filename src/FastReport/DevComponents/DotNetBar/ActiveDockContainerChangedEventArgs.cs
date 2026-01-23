namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class ActiveDockContainerChangedEventArgs : EventArgs
    {
        public readonly DockContainerItem Item;
        public readonly bool IsActive;

        public ActiveDockContainerChangedEventArgs(DockContainerItem item, bool isActive);
    }
}

