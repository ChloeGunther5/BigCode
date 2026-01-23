namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public class NodeRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.AdvTree.Node Node;
        public Rectangle NodeBounds;
        public ElementStyle Style;
        public System.Drawing.Color Color;

        public NodeRendererEventArgs()
        {
            this.NodeBounds = Rectangle.Empty;
            this.Color = System.Drawing.Color.Empty;
        }

        public NodeRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.AdvTree.Node node, Rectangle bounds, ElementStyle style) : this(g, node, bounds, style, System.Drawing.Color.Empty)
        {
        }

        public NodeRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.AdvTree.Node node, Rectangle bounds, ElementStyle style, System.Drawing.Color color)
        {
            this.NodeBounds = Rectangle.Empty;
            this.Color = System.Drawing.Color.Empty;
            this.Graphics = g;
            this.Node = node;
            this.NodeBounds = bounds;
            this.Style = style;
            this.Color = color;
        }
    }
}

