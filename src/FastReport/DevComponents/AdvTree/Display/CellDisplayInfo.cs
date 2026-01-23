namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    internal class CellDisplayInfo
    {
        public ElementStyle Style;
        public System.Drawing.Graphics Graphics;
        public Cell ContextCell;
        public Point CellOffset;

        public CellDisplayInfo();
        public CellDisplayInfo(ElementStyle style, System.Drawing.Graphics g, Cell cell, Point cellOffset);
    }
}

