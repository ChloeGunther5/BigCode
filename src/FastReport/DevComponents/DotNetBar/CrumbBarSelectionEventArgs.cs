namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    public class CrumbBarSelectionEventArgs : CancelEventArgs
    {
        public CrumbBarItem NewSelectedItem;

        public CrumbBarSelectionEventArgs(CrumbBarItem newSelectedItem);
    }
}

