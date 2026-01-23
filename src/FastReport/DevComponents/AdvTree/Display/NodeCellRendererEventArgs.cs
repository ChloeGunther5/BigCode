namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public class NodeCellRendererEventArgs : NodeRendererEventArgs
    {
        public FastReport.DevComponents.AdvTree.Cell Cell;
        public Rectangle CellBounds;
        internal Point CellOffset;
        internal FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme;
        internal Image CheckBoxImageChecked;
        internal Image CheckBoxImageUnChecked;
        internal Image CheckBoxImageIndeterminate;
        internal FastReport.DevComponents.DotNetBar.ItemPaintArgs ItemPaintArgs;

        public NodeCellRendererEventArgs() : base(null, null, Rectangle.Empty, null)
        {
            this.CellBounds = Rectangle.Empty;
            this.CellOffset = Point.Empty;
        }

        public NodeCellRendererEventArgs(Graphics g, Node node, Rectangle bounds, ElementStyle style, FastReport.DevComponents.AdvTree.Cell cell, Rectangle cellBounds) : base(g, node, bounds, style)
        {
            this.CellBounds = Rectangle.Empty;
            this.CellOffset = Point.Empty;
            this.Cell = cell;
            this.CellBounds = cellBounds;
        }
    }
}

