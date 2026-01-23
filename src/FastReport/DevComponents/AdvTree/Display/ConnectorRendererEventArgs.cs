namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public class ConnectorRendererEventArgs : EventArgs
    {
        public Node FromNode;
        public ElementStyle StyleFromNode;
        public Node ToNode;
        public ElementStyle StyleToNode;
        public System.Drawing.Graphics Graphics;
        public Point Offset;
        public bool IsRootNode;
        public FastReport.DevComponents.AdvTree.NodeConnector NodeConnector;
        public bool LinkConnector;
        public ConnectorPointsCollection ConnectorPoints;

        public ConnectorRendererEventArgs();
    }
}

