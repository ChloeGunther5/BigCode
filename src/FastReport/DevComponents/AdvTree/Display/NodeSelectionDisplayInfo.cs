namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.Drawing;

    internal class NodeSelectionDisplayInfo
    {
        public FastReport.DevComponents.AdvTree.Node Node;
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;
        public Color BorderColor;
        public Color FillColor;
        public int Width;

        public NodeSelectionDisplayInfo();
    }
}

