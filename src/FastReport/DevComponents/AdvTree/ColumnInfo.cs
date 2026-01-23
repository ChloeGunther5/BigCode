namespace FastReport.DevComponents.AdvTree
{
    using System;

    internal class ColumnInfo
    {
        public bool Visible;
        public int Width;
        public int MaxWidth;
        public FastReport.DevComponents.AdvTree.ColumnHeader ColumnHeader;
        public bool AutoSize;
        public int AbsoluteIndex;

        public ColumnInfo(int width, bool visible, FastReport.DevComponents.AdvTree.ColumnHeader h, int absoluteIndex);
    }
}

