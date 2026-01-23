namespace FastReport.DevComponents.AdvTree.Layout
{
    using System;
    using System.Collections.Generic;

    internal class NodeColumnInfo
    {
        public List<FastReport.DevComponents.AdvTree.ColumnInfo> ColumnInfo;
        public bool HasAutoSizeColumn;

        public NodeColumnInfo(List<FastReport.DevComponents.AdvTree.ColumnInfo> columnInfo, bool hasAutoSizeColumn)
        {
            this.ColumnInfo = columnInfo;
            this.HasAutoSizeColumn = hasAutoSizeColumn;
        }
    }
}

