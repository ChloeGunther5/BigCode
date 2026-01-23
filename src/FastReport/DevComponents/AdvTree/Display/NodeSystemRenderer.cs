namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    public class NodeSystemRenderer : TreeRenderer
    {
        private NodeExpandEllipseDisplay m_NodeExpandEllipseDisplay = new NodeExpandEllipseDisplay();
        private NodeExpandRectDisplay m_NodeExpandRectDisplay = new NodeExpandRectDisplay();
        private NodeExpandTriangleDisplay m_NodeExpandTriangleDisplay = new NodeExpandTriangleDisplay();
        private NodeExpandImageDisplay m_NodeExpandImageDisplay = new NodeExpandImageDisplay();
        private ElementStyleDisplayInfo m_ElementStyleDisplayInfo = new ElementStyleDisplayInfo();
        private NodeSelectionDisplay m_SelectionDisplay = new NodeSelectionDisplay();
        private LineConnectorDisplay m_LineConnectorDisplay;
        private DragDropMarkerDisplay m_DragDropMarkerDisplay = new DragDropMarkerDisplay();
        private ColumnHeaderDisplay m_ColumnHeaderDisplay = new ColumnHeaderDisplay();
        private Office2007CheckBoxItemPainter m_CheckBoxPainter = new Office2007CheckBoxItemPainter();
        private NodeGroupLineDisplay _GroupLineDisplay = new NodeGroupLineDisplay();

        public override void DrawCellBackground(NodeCellRendererEventArgs e)
        {
            ElementStyleDisplay.Paint(this.GetElementStyleDisplayInfo(e.Style, e.Graphics, DisplayHelp.GetDrawRectangle(e.CellBounds)));
            base.DrawCellBackground(e);
        }

        public override void DrawCellCheckBox(NodeCellRendererEventArgs e)
        {
            CellDisplay.CheckBoxPainter = this.m_CheckBoxPainter;
            if (base.Office2007ColorTable != null)
            {
                CellDisplay.ColorTable = base.Office2007ColorTable.CheckBoxItem;
            }
            CellDisplay.PaintCellCheckBox(e);
            base.DrawCellCheckBox(e);
            CellDisplay.CheckBoxPainter = null;
        }

        public override void DrawCellImage(NodeCellRendererEventArgs e)
        {
            CellDisplay.PaintCellImage(e);
            base.DrawCellImage(e);
        }

        public override void DrawCellText(NodeCellRendererEventArgs e)
        {
            CellDisplay.PaintText(e);
            base.DrawCellText(e);
        }

        public override void DrawColumnHeader(ColumnHeaderRendererEventArgs e)
        {
            ElementStyleDisplayInfo di = this.GetElementStyleDisplayInfo(e.Style, e.Graphics, e.Bounds);
            this.m_ColumnHeaderDisplay.DrawColumnHeader(e, di);
            base.DrawColumnHeader(e);
        }

        public override void DrawConnector(ConnectorRendererEventArgs e)
        {
            NodeConnectorDisplay connectorDisplay = this.GetConnectorDisplay(e.NodeConnector);
            if (connectorDisplay != null)
            {
                connectorDisplay.DrawConnector(e);
            }
            base.DrawConnector(e);
        }

        public override void DrawDragDropMarker(DragDropMarkerRendererEventArgs e)
        {
            this.m_DragDropMarkerDisplay.MarkerColor = base.ColorTable.DragDropMarker;
            this.m_DragDropMarkerDisplay.DrawMarker(e);
            base.DrawDragDropMarker(e);
        }

        public override void DrawHotTracking(SelectionRendererEventArgs e)
        {
            this.m_SelectionDisplay.SelectionColors = base.ColorTable.Selection;
            this.m_SelectionDisplay.PaintHotTracking(e);
            base.DrawHotTracking(e);
        }

        public override void DrawNodeBackground(NodeRendererEventArgs e)
        {
            ElementStyleDisplay.Paint(this.GetElementStyleDisplayInfo(e.Style, e.Graphics, e.NodeBounds));
            base.DrawNodeBackground(e);
        }

        public override void DrawNodeExpandPart(NodeExpandPartRendererEventArgs e)
        {
            NodeExpandDisplay expandDisplay = this.GetExpandDisplay(e.ExpandButtonType);
            expandDisplay.ColorTable = base.ColorTable;
            expandDisplay.DrawExpandButton(e);
            expandDisplay.ColorTable = null;
            base.DrawNodeExpandPart(e);
        }

        public override void DrawSelection(SelectionRendererEventArgs e)
        {
            this.m_SelectionDisplay.SelectionColors = base.ColorTable.Selection;
            this.m_SelectionDisplay.PaintSelection(e);
            base.DrawSelection(e);
        }

        public override void DrawTileGroupLine(NodeRendererEventArgs e)
        {
            this._GroupLineDisplay.DrawGroupLine(e);
            this.OnRenderTileGroupLine(e);
        }

        public override void DrawTreeBackground(TreeBackgroundRendererEventArgs e)
        {
            FastReport.DevComponents.AdvTree.AdvTree advTree = e.AdvTree;
            Graphics graphics = e.Graphics;
            if (!advTree.BackColor.IsEmpty)
            {
                using (SolidBrush brush = new SolidBrush(advTree.BackColor))
                {
                    graphics.FillRectangle(brush, advTree.DisplayRectangle);
                }
            }
            ElementStyleDisplayInfo info = new ElementStyleDisplayInfo {
                Bounds = advTree.DisplayRectangle,
                Graphics = graphics,
                Style = advTree.BackgroundStyle
            };
            ElementStyleDisplay.Paint(info);
            base.DrawTreeBackground(e);
        }

        private NodeConnectorDisplay GetConnectorDisplay(NodeConnector c)
        {
            NodeConnectorDisplay lineConnectorDisplay = null;
            if (c == null)
            {
                return null;
            }
            if (c.ConnectorType == eNodeConnectorType.Line)
            {
                this.m_LineConnectorDisplay ??= new LineConnectorDisplay();
                lineConnectorDisplay = this.m_LineConnectorDisplay;
            }
            return lineConnectorDisplay;
        }

        protected ElementStyleDisplayInfo GetElementStyleDisplayInfo(ElementStyle style, Graphics g, Rectangle bounds)
        {
            this.m_ElementStyleDisplayInfo.Style = style;
            this.m_ElementStyleDisplayInfo.Graphics = g;
            this.m_ElementStyleDisplayInfo.Bounds = bounds;
            return this.m_ElementStyleDisplayInfo;
        }

        private NodeExpandDisplay GetExpandDisplay(eExpandButtonType e)
        {
            NodeExpandDisplay nodeExpandEllipseDisplay = null;
            switch (e)
            {
                case eExpandButtonType.Ellipse:
                    nodeExpandEllipseDisplay = this.m_NodeExpandEllipseDisplay;
                    break;

                case eExpandButtonType.Rectangle:
                    nodeExpandEllipseDisplay = this.m_NodeExpandRectDisplay;
                    break;

                case eExpandButtonType.Image:
                    nodeExpandEllipseDisplay = this.m_NodeExpandImageDisplay;
                    break;

                case eExpandButtonType.Triangle:
                    nodeExpandEllipseDisplay = this.m_NodeExpandTriangleDisplay;
                    break;

                default:
                    break;
            }
            return nodeExpandEllipseDisplay;
        }
    }
}

