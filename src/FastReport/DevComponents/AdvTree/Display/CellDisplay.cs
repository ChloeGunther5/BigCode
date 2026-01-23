namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    internal class CellDisplay
    {
        private static Office2007CheckBoxItemPainter _CheckBoxPainter;
        public static Office2007CheckBoxColorTable ColorTable;

        static CellDisplay();
        public static Font GetCellFont(FastReport.DevComponents.AdvTree.AdvTree tree, Cell cell);
        private static Image GetCellImage(Cell cell);
        private static Office2007CheckBoxStateColorTable GetCheckBoxStateColorTable(NodeCellRendererEventArgs e);
        public static void PaintCell(NodeCellRendererEventArgs ci);
        public static void PaintCellCheckBox(NodeCellRendererEventArgs ci);
        public static void PaintCellImage(NodeCellRendererEventArgs ci);
        public static void PaintText(NodeCellRendererEventArgs ci);

        public static Office2007CheckBoxItemPainter CheckBoxPainter { get; set; }
    }
}

