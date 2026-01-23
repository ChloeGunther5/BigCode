namespace FastReport.DevComponents.AdvTree.Layout
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;

    internal class NodeTreeLayout : NodeLayout
    {
        public NodeTreeLayout(FastReport.DevComponents.AdvTree.AdvTree treeControl, Rectangle clientArea, LayoutSettings layoutSettings) : base(treeControl, clientArea, layoutSettings)
        {
        }

        private bool ExpandPartAlignedNear(Node node) => 
            true;

        private unsafe void LayoutTopLevelColumns(NodeLayoutContextInfo layoutInfo)
        {
            if (base.Tree.Columns.Count <= 0)
            {
                base.Tree.SetColumnHeaderControlVisibility(false);
            }
            else
            {
                Rectangle innerRect = ElementStyleLayout.GetInnerRect(base.Tree.BackgroundStyle, base.Tree.ClientRectangle);
                if (base.Tree.VScrollBar != null)
                {
                    Rectangle* rectanglePtr1 = &innerRect;
                    rectanglePtr1.Width -= base.Tree.VScrollBar.Width;
                }
                layoutInfo.TreeColumns = base.Tree.Columns;
                int num = ColumnHeaderLayout.LayoutColumnHeader(layoutInfo, 0, 0, innerRect.Width, this.GetCellLayout().LayoutSettings.CellHorizontalSpacing) + base.LayoutSettings.NodeVerticalSpacing;
                if (!base.Tree.ColumnsVisible)
                {
                    base.Tree.SetColumnHeaderControlVisibility(false);
                }
                else
                {
                    Rectangle bounds = layoutInfo.TreeColumns.Bounds;
                    if ((bounds.Width > 0) && (bounds.Width < innerRect.Width))
                    {
                        bounds.Width = innerRect.Width;
                        layoutInfo.TreeColumns.SetBounds(bounds);
                    }
                    layoutInfo.Top += num;
                    base.Tree.SetColumnHeaderControlVisibility(true);
                }
                layoutInfo.TreeColumns = null;
            }
        }

        public override void PerformLayout()
        {
            this.PrepareStyles();
            Rectangle empty = Rectangle.Empty;
            Graphics graphics = this.GetGraphics();
            SmoothingMode smoothingMode = graphics.SmoothingMode;
            TextRenderingHint textRenderingHint = graphics.TextRenderingHint;
            if (base.m_Tree.AntiAlias)
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
            }
            NodeLayoutContextInfo defaultNodeLayoutContextInfo = this.GetDefaultNodeLayoutContextInfo(graphics);
            defaultNodeLayoutContextInfo.ExpandPartAlignedLeft = true;
            defaultNodeLayoutContextInfo.Left = base.ClientArea.X;
            defaultNodeLayoutContextInfo.Top = base.ClientArea.Y;
            CellLayout cellLayout = this.GetCellLayout();
            cellLayout.ResetCheckBoxSize();
            if (base.Tree.CheckBoxImageChecked != null)
            {
                cellLayout.CheckBoxSize = base.Tree.CheckBoxImageChecked.Size;
            }
            this.LayoutTopLevelColumns(defaultNodeLayoutContextInfo);
            NodeColumnInfo defaultColumnInfo = this.GetDefaultColumnInfo();
            defaultNodeLayoutContextInfo.DefaultColumns = defaultColumnInfo;
            try
            {
                Node[] topLevelNodes = base.GetTopLevelNodes();
                int top = defaultNodeLayoutContextInfo.Top;
                empty = this.ProcessTopLevelNodes(empty, defaultNodeLayoutContextInfo, topLevelNodes);
                bool flag = false;
                bool flag2 = false;
                if (defaultColumnInfo.HasAutoSizeColumn)
                {
                    foreach (ColumnInfo info3 in defaultColumnInfo.ColumnInfo)
                    {
                        if (info3.AutoSize)
                        {
                            info3.AutoSize = false;
                            if (!info3.ColumnHeader.Width.AutoSizeMinHeader)
                            {
                                info3.Width = info3.MaxWidth;
                            }
                            else
                            {
                                info3.Width = Math.Max(info3.MaxWidth, info3.Width);
                                info3.MaxWidth = Math.Max(info3.MaxWidth, info3.Width);
                            }
                            info3.ColumnHeader.Width.SetAutoSizeWidth(info3.MaxWidth);
                            info3.MaxWidth = 0;
                            if (info3.ColumnHeader.Width.AutoSizeMinHeader)
                            {
                                flag = true;
                            }
                            if (info3.ColumnHeader.StretchToFill)
                            {
                                flag2 = true;
                            }
                        }
                    }
                    defaultNodeLayoutContextInfo.ContextNode = null;
                    this.LayoutTopLevelColumns(defaultNodeLayoutContextInfo);
                    if (flag || flag2)
                    {
                        foreach (ColumnInfo info4 in defaultColumnInfo.ColumnInfo)
                        {
                            if ((info4.ColumnHeader.Width.AutoSize && info4.ColumnHeader.Width.AutoSizeMinHeader) || info4.ColumnHeader.StretchToFill)
                            {
                                info4.Width = info4.ColumnHeader.Bounds.Width;
                            }
                        }
                    }
                    defaultNodeLayoutContextInfo.Top = top;
                    empty = this.ProcessTopLevelNodes(Rectangle.Empty, defaultNodeLayoutContextInfo, topLevelNodes);
                }
            }
            finally
            {
                if (base.m_Tree.AntiAlias)
                {
                    graphics.SmoothingMode = smoothingMode;
                }
                if (base.DisposeGraphics)
                {
                    graphics.Dispose();
                }
            }
            base.Tree.FullRowBackgroundNodes = (defaultNodeLayoutContextInfo.FullRowBackgroundNodes.Count <= 0) ? null : defaultNodeLayoutContextInfo.FullRowBackgroundNodes;
            base.m_Width = empty.Width;
            base.m_Height = empty.Height;
        }

        private unsafe Rectangle ProcessChildNodes(NodeLayoutContextInfo layoutInfo, Node node, int nodeVerticalSpacing, NodeColumnInfo childColumns)
        {
            Rectangle rectangle = new Rectangle(layoutInfo.Left, layoutInfo.Top, 0, 0);
            foreach (Node node2 in node.Nodes)
            {
                if (node2.Visible)
                {
                    layoutInfo.ContextNode = node2;
                    layoutInfo.ChildColumns = childColumns;
                    this.ProcessNode(layoutInfo);
                    rectangle.Width = Math.Max(rectangle.Width, Math.Max(node2.BoundsRelative.Width, (!node2.Expanded || (node2.ChildNodesBounds.Width <= 0)) ? 0 : (node2.ChildNodesBounds.Right - rectangle.X)));
                    Rectangle* rectanglePtr1 = &rectangle;
                    rectanglePtr1.Height += (node2.BoundsRelative.Height + (node2.Expanded ? (node2.ChildNodesBounds.Height + node2.ColumnHeaderHeight) : 0)) + nodeVerticalSpacing;
                }
            }
            return rectangle;
        }

        private void ProcessNode(NodeLayoutContextInfo layoutInfo)
        {
            Node contextNode = layoutInfo.ContextNode;
            if (contextNode.Visible)
            {
                int top = layoutInfo.Top;
                if ((contextNode.SizeChanged || (contextNode.HasColumns || ((layoutInfo.DefaultColumns != null) && layoutInfo.DefaultColumns.HasAutoSizeColumn))) || ((layoutInfo.ChildColumns != null) && layoutInfo.ChildColumns.HasAutoSizeColumn))
                {
                    this.LayoutNode(layoutInfo);
                }
                if (contextNode.FullRowBackground)
                {
                    layoutInfo.FullRowBackgroundNodes.Add(contextNode);
                }
                if ((contextNode.BoundsRelative.X != layoutInfo.Left) || (contextNode.BoundsRelative.Y != layoutInfo.Top))
                {
                    contextNode.SetBounds(new Rectangle(layoutInfo.Left, layoutInfo.Top, contextNode.BoundsRelative.Width, contextNode.BoundsRelative.Height));
                }
                int nodeVerticalSpacing = base.LayoutSettings.NodeVerticalSpacing;
                layoutInfo.Top += contextNode.BoundsRelative.Height + nodeVerticalSpacing;
                if (NodeDisplay.HasColumnsVisible(contextNode))
                {
                    layoutInfo.Top += contextNode.ColumnHeaderHeight;
                }
                if (contextNode.Expanded)
                {
                    int left = layoutInfo.Left;
                    int num4 = layoutInfo.Top;
                    layoutInfo.Left += base.NodeLevelOffset + contextNode.NodesIndent;
                    NodeColumnInfo childColumns = layoutInfo.ChildColumns;
                    NodeColumnInfo nodeColumnInfo = this.GetNodeColumnInfo(contextNode);
                    Rectangle rectangle = this.ProcessChildNodes(layoutInfo, contextNode, nodeVerticalSpacing, nodeColumnInfo);
                    if ((nodeColumnInfo != null) && nodeColumnInfo.HasAutoSizeColumn)
                    {
                        bool flag = false;
                        foreach (ColumnInfo info3 in nodeColumnInfo.ColumnInfo)
                        {
                            if (info3.AutoSize)
                            {
                                info3.Width = info3.MaxWidth;
                                info3.ColumnHeader.Width.SetAutoSizeWidth(info3.MaxWidth);
                                info3.AutoSize = false;
                                info3.MaxWidth = 0;
                                if (info3.ColumnHeader.Width.AutoSizeMinHeader)
                                {
                                    flag = true;
                                }
                            }
                        }
                        layoutInfo.Top = top;
                        layoutInfo.Left = left;
                        layoutInfo.ContextNode = contextNode;
                        layoutInfo.ChildColumns = childColumns;
                        this.LayoutNode(layoutInfo);
                        layoutInfo.Top = num4;
                        layoutInfo.Left += base.NodeLevelOffset + contextNode.NodesIndent;
                        if (flag)
                        {
                            foreach (ColumnInfo info4 in nodeColumnInfo.ColumnInfo)
                            {
                                if (info4.ColumnHeader.Width.AutoSize && info4.ColumnHeader.Width.AutoSizeMinHeader)
                                {
                                    info4.Width = info4.ColumnHeader.Bounds.Width;
                                }
                            }
                        }
                        rectangle = this.ProcessChildNodes(layoutInfo, contextNode, nodeVerticalSpacing, nodeColumnInfo);
                    }
                    contextNode.ChildNodesBounds = rectangle;
                    layoutInfo.ChildColumns = childColumns;
                    layoutInfo.ContextNode = contextNode;
                    layoutInfo.Left = left;
                }
            }
        }

        private Rectangle ProcessTopLevelNodes(Rectangle area, NodeLayoutContextInfo layoutInfo, Node[] topLevelNodes)
        {
            foreach (Node node in topLevelNodes)
            {
                layoutInfo.ContextNode = node;
                this.ProcessNode(layoutInfo);
                if (node.Visible)
                {
                    area = Rectangle.Union(area, node.BoundsRelative);
                    if (node.Expanded)
                    {
                        area = Rectangle.Union(area, node.ChildNodesBounds);
                    }
                }
            }
            return area;
        }

        public override unsafe void UpdateTopLevelColumnsWidth()
        {
            if (base.Tree.Columns.Count > 0)
            {
                Rectangle innerRect = ElementStyleLayout.GetInnerRect(base.Tree.BackgroundStyle, base.Tree.ClientRectangle);
                if (base.Tree.VScrollBar != null)
                {
                    Rectangle* rectanglePtr1 = &innerRect;
                    rectanglePtr1.Width -= base.Tree.VScrollBar.Width;
                }
                innerRect.Height = base.Tree.Columns.Bounds.Height;
                if (base.Tree.Columns.Bounds.Width < innerRect.Width)
                {
                    base.Tree.Columns.SetBounds(innerRect);
                }
            }
        }

        protected override bool ReserveExpandPartSpace =>
            true;
    }
}

