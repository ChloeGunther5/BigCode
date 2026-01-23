namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Drawing;

    public class SelectionRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.AdvTree.Node Node;
        public Rectangle Bounds = Rectangle.Empty;
        public eSelectionStyle SelectionBoxStyle = eSelectionStyle.HighlightCells;
        public bool TreeActive;
    }
}

