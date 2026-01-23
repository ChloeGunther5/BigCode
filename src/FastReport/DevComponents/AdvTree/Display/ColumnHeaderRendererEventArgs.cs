namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public class ColumnHeaderRendererEventArgs : EventArgs
    {
        public FastReport.DevComponents.AdvTree.ColumnHeader ColumnHeader;
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;
        public ElementStyle Style;
        public FastReport.DevComponents.AdvTree.AdvTree Tree;
        public Color SortIndicatorColor;

        public ColumnHeaderRendererEventArgs();
        public ColumnHeaderRendererEventArgs(FastReport.DevComponents.AdvTree.AdvTree tree, FastReport.DevComponents.AdvTree.ColumnHeader columnHeader, System.Drawing.Graphics graphics, Rectangle bounds, ElementStyle style);
    }
}

