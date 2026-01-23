namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class TreeCellCancelEventArgs : AdvTreeCellEventArgs
    {
        public bool Cancel;

        public TreeCellCancelEventArgs(eTreeAction action, Cell cell);
    }
}

