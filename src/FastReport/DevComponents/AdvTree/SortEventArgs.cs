namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Collections;

    public class SortEventArgs : EventArgs
    {
        public bool ReverseSort;
        public bool Cancel;
        public FastReport.DevComponents.AdvTree.ColumnHeader ColumnHeader;
        public IComparer Comparer;

        public SortEventArgs(bool reverse, FastReport.DevComponents.AdvTree.ColumnHeader columnHeader)
        {
            this.ReverseSort = reverse;
            this.ColumnHeader = columnHeader;
        }
    }
}

