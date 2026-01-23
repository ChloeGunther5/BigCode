namespace FastReport.DevComponents.AdvTree.Display
{
    using System;
    using System.Drawing;

    internal class DragDropMarkerDisplay
    {
        private Color _MarkerColor;

        public void DrawMarker(DragDropMarkerRendererEventArgs e);

        public Color MarkerColor { get; set; }
    }
}

