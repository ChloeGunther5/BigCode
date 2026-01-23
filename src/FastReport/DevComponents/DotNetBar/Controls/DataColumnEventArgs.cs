namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.AdvTree;
    using System;

    public class DataColumnEventArgs : EventArgs
    {
        public FastReport.DevComponents.AdvTree.ColumnHeader ColumnHeader;

        public DataColumnEventArgs(FastReport.DevComponents.AdvTree.ColumnHeader header);
    }
}

