namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.Drawing;

    public class NodeTreeDisplay : NodeDisplay
    {
        private ElementStyleDisplayInfo m_ElementStyleDisplayInfo;
        private NodeCellRendererEventArgs m_CellDisplayInfo;
        private NodeSystemRenderer m_SystemRenderer;

        public NodeTreeDisplay(FastReport.DevComponents.AdvTree.AdvTree tree);
        private Brush CreateBrush(Color color);
        private NodeTreeDisplay.NodeDisplayContext CreateDisplayContext(Graphics g, Rectangle clipRectangle);
        public void ExternalPaintNode(Node node, Graphics g, Rectangle bounds);
        private NodeCellRendererEventArgs GetCellDisplayInfo(ElementStyle style, Graphics g, Cell cell, Point cellOffset, ColorScheme cs);
        private ElementStyle GetDefaultColumnStyleNormal(TreeRenderer renderer);
        private ElementStyle GetDefaultHeaderStyle(TreeRenderer renderer);
        private ElementStyle GetDefaultNodesHeaderStyle(TreeRenderer renderer);
        private ElementStyle GetEffectiveNodeBackgroundStyle(Node node, NodeTreeDisplay.NodeDisplayContext context);
        private ElementStyleDisplayInfo GetElementStyleDisplayInfo(ElementStyle style, Graphics g, Rectangle bounds);
        public TreeRenderer GetTreeRenderer();
        public override void Paint(Graphics g, Rectangle clipRectangle);
        private void PaintAlternateRowBackground(NodeTreeDisplay.NodeDisplayContext context);
        private void PaintAlternateRowBackground(NodeTreeDisplay.NodeDisplayContext context, NodeCollection nodeCollection);
        internal override void PaintColumnHeaders(ColumnHeaderCollection columns, Graphics g, bool treeControlHeader);
        internal void PaintColumnHeaders(TreeRenderer renderer, ColumnHeaderCollection columns, Graphics g, bool treeControlHeader);
        private void PaintConnector(Node toNode, NodeTreeDisplay.NodeDisplayContext context);
        private void PaintConnector(Node fromNode, Node toNode, NodeTreeDisplay.NodeDisplayContext context, bool linkConnector);
        private void PaintConnector(Node fromNode, Node toNode, NodeTreeDisplay.NodeDisplayContext context, bool linkConnector, ConnectorPointsCollection connectorPoints);
        private void PaintDragInsertMarker(NodeTreeDisplay.NodeDisplayContext context, Rectangle dragInsertionBounds);
        private void PaintFullRowBackgroundForNodes(NodeTreeDisplay.NodeDisplayContext context, ArrayList nodesCollection);
        private void PaintGridLines(NodeTreeDisplay.NodeDisplayContext context);
        private void PaintGridLines(NodeTreeDisplay.NodeDisplayContext context, ColumnHeaderCollection columnHeaderCollection, Rectangle bounds);
        private void PaintHotTracking(NodeTreeDisplay.NodeDisplayContext context);
        private bool PaintNode(Node node, NodeTreeDisplay.NodeDisplayContext context);
        private Node PaintNodes(NodeCollection nodes, NodeTreeDisplay.NodeDisplayContext context);
        private void PaintNodeSelection(Node node, NodeTreeDisplay.NodeDisplayContext context);
        private void PaintSelection(NodeTreeDisplay.NodeDisplayContext context);
        private void PaintSingleNode(Node node, NodeTreeDisplay.NodeDisplayContext context);

        public NodeSystemRenderer SystemRenderer { get; set; }

        public bool IsBackgroundSelection { get; }

        private class NodeDisplayContext
        {
            public System.Drawing.Graphics Graphics;
            public Font DefaultFont;
            public Rectangle ClipRectangle;
            public Point Offset;
            public ElementStyle DefaultNodeStyle;
            public ElementStyle ExpandedNodeStyle;
            public ElementStyle SelectedNodeStyle;
            public ElementStyle MouseOverNodeStyle;
            public ElementStyle CellStyleDefault;
            public ElementStyle CellStyleMouseDown;
            public ElementStyle CellStyleMouseOver;
            public ElementStyle CellStyleSelected;
            public ElementStyle CellStyleDisabled;
            public ElementStyleCollection Styles;
            public ConnectorRendererEventArgs ConnectorDisplayInfo;
            public NodeExpandPartRendererEventArgs ExpandDisplayInfo;
            public SelectionRendererEventArgs SelectionDisplayInfo;
            public bool SelectedNodePath;
            public TreeRenderer NodeRenderer;
            public FastReport.DevComponents.AdvTree.Display.NodeRendererEventArgs NodeRendererEventArgs;
            public bool IsBackgroundSelection;
            public Rectangle ClientRectangle;
            public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme;
            public bool GridRowLines;
            public Color GridRowLineColor;
            public bool CellSelection;
            public Brush AlternateRowBrush;
            public bool DrawAlternateRowBackground;
            public bool AlternateRowFlag;
            public eView View;
            public Color TileGroupLineColor;

            public NodeDisplayContext();
        }
    }
}

