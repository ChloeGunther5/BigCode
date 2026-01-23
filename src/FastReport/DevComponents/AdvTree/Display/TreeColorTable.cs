namespace FastReport.DevComponents.AdvTree.Display
{
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false)]
    public class TreeColorTable : Component
    {
        public TreeSelectionColors Selection = new TreeSelectionColors();
        public Color DragDropMarker = Color.Black;
        public TreeExpandColorTable ExpandRectangle = new TreeExpandColorTable();
        public TreeExpandColorTable ExpandEllipse = new TreeExpandColorTable();
        public TreeExpandColorTable ExpandTriangle = new TreeExpandColorTable();
        public Color GridLines = Color.Empty;
        public Color ColumnSortIndicatorColor = Color.Gray;
    }
}

