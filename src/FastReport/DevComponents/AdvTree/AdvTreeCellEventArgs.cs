namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class AdvTreeCellEventArgs : EventArgs
    {
        public eTreeAction Action;
        public FastReport.DevComponents.AdvTree.Cell Cell;

        public AdvTreeCellEventArgs(eTreeAction action, FastReport.DevComponents.AdvTree.Cell cell);
    }
}

