namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class ColumnHeaderDisplay
    {
        private static GraphicsPath CreateMarker(Rectangle markerBounds);
        internal void DrawColumnHeader(ColumnHeaderRendererEventArgs e, ElementStyleDisplayInfo di);
        internal static void PaintColumnMoveMarker(Graphics g, FastReport.DevComponents.AdvTree.AdvTree tree, int columnMoveMarkerIndex, ColumnHeaderCollection columns);
    }
}

