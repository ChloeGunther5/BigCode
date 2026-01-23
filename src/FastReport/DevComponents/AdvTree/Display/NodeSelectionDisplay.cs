namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.WinForms.Drawing;
    using System;

    internal class NodeSelectionDisplay
    {
        private Shape[] _FullRowShapes;
        private Shape[] _HighlightCellsShapes;
        private Shape[] _HotTrackingShapes;
        private TreeSelectionColors _SelectionColors;

        private Shape[] GetFullRowShapes(bool treeActive);
        private Shape[] GetHighlightCellsShapes(bool treeActive);
        private Shape[] GetHotTrackingShapes();
        private void PaintFullRowSelectSelectionStyle(SelectionRendererEventArgs info);
        private void PaintHighlightCellsSelectionStyle(SelectionRendererEventArgs info);
        public void PaintHotTracking(SelectionRendererEventArgs info);
        private void PaintNodeMarkerSelectionStyle(SelectionRendererEventArgs info);
        public void PaintSelection(SelectionRendererEventArgs info);

        public TreeSelectionColors SelectionColors { get; set; }
    }
}

