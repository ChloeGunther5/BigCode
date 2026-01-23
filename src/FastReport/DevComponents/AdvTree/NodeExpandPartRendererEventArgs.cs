namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Drawing;

    public class NodeExpandPartRendererEventArgs : EventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.AdvTree.Node Node;
        public Rectangle ExpandPartBounds = Rectangle.Empty;
        public Color BorderColor = Color.Empty;
        public Color ExpandLineColor = Color.Empty;
        public Color BackColor = Color.Empty;
        public Color BackColor2 = Color.Empty;
        public int BackColorGradientAngle = 90;
        public Image ExpandImage;
        public Image ExpandImageCollapse;
        internal eExpandButtonType ExpandButtonType;
        public bool IsMouseOver;

        public NodeExpandPartRendererEventArgs(System.Drawing.Graphics g)
        {
            this.Graphics = g;
        }
    }
}

