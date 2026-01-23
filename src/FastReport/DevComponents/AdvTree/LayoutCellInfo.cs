namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    internal class LayoutCellInfo
    {
        public Cell ContextCell;
        public int CellWidth;
        public int CellHeight;
        public System.Drawing.Graphics Graphics;
        public int Left;
        public int Top;
        public ElementStyle LayoutStyle;
        public bool LeftToRight;
        public bool VerticalPartAlignment;
        public eView View;
        public int CellIndex;
        private System.Drawing.Font _Font;
        public int FontHeight;

        public LayoutCellInfo();

        public System.Drawing.Font Font { get; set; }
    }
}

