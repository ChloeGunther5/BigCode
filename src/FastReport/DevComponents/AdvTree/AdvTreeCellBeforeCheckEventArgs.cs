namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Windows.Forms;

    public class AdvTreeCellBeforeCheckEventArgs : TreeCellCancelEventArgs
    {
        public CheckState NewCheckState;

        public AdvTreeCellBeforeCheckEventArgs(eTreeAction action, Cell cell, CheckState newCheckState);
    }
}

