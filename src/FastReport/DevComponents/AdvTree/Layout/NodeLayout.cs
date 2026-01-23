namespace FastReport.DevComponents.AdvTree.Layout
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Windows.Forms;

    internal abstract class NodeLayout
    {
        protected int m_Height;
        protected int m_Width;
        protected FastReport.DevComponents.AdvTree.AdvTree m_Tree;
        protected Rectangle m_ClientArea;
        protected Size m_ExpandPartSize = new Size(8, 8);
        private int m_CommandAreaWidth = 10;
        private int m_TreeLayoutChildNodeIndent = 0x10;
        private LeftRightAlignment m_LeftRight;
        private int m_NodeVerticalSpacing = 3;
        private int m_NodeHorizontalSpacing;
        private CellLayout m_CellLayout;
        private System.Drawing.Graphics m_Graphics;
        private FastReport.DevComponents.AdvTree.Layout.LayoutSettings _LayoutSettings;
        private int _NodeLevelOffset = 0x10;

        public NodeLayout(FastReport.DevComponents.AdvTree.AdvTree treeControl, Rectangle clientArea, FastReport.DevComponents.AdvTree.Layout.LayoutSettings layoutSettings)
        {
            this.m_Tree = treeControl;
            this.m_ClientArea = clientArea;
            this._LayoutSettings = layoutSettings;
        }

        protected virtual void EmptyBoundsUnusedNodes(Node[] topLevelNodes)
        {
            if (this.m_Tree.DisplayRootNode == null)
            {
                for (int i = 1; i < topLevelNodes.Length; i++)
                {
                    topLevelNodes[i].SetBounds(Rectangle.Empty);
                }
            }
            else
            {
                Node prevVisibleNode = this.m_Tree.DisplayRootNode.PrevVisibleNode;
                while (prevVisibleNode != null)
                {
                    prevVisibleNode.SetBounds(Rectangle.Empty);
                    prevVisibleNode = prevVisibleNode.PrevVisibleNode;
                }
                prevVisibleNode = this.m_Tree.DisplayRootNode.NextNode;
                if (prevVisibleNode == null)
                {
                    prevVisibleNode = this.m_Tree.DisplayRootNode.Parent;
                    while (prevVisibleNode != null)
                    {
                        if (prevVisibleNode.NextNode != null)
                        {
                            prevVisibleNode = prevVisibleNode.NextNode;
                            break;
                        }
                        prevVisibleNode = prevVisibleNode.Parent;
                    }
                }
                while (prevVisibleNode != null)
                {
                    prevVisibleNode.SetBounds(Rectangle.Empty);
                    prevVisibleNode = prevVisibleNode.NextVisibleNode;
                }
            }
        }

        protected internal virtual CellLayout GetCellLayout()
        {
            this.m_CellLayout ??= new CellLayout(this.LayoutSettings);
            return this.m_CellLayout;
        }

        public virtual FastReport.DevComponents.AdvTree.ColumnHeaderCollection GetColumnHeader(string name) => 
            ((name == "") || (name == null)) ? null : this.m_Tree.Headers.GetByName(name).Columns;

        protected virtual NodeColumnInfo GetDefaultColumnInfo()
        {
            List<ColumnInfo> columnInfo = new List<ColumnInfo>();
            NodeColumnInfo info = new NodeColumnInfo(columnInfo, false);
            FastReport.DevComponents.AdvTree.ColumnHeaderCollection columns = this.m_Tree.Columns;
            if (columns != null)
            {
                for (int i = 0; i < columns.Count; i++)
                {
                    int absoluteIndex = columns.DisplayIndexMap[i];
                    FastReport.DevComponents.AdvTree.ColumnHeader h = columns[absoluteIndex];
                    Rectangle bounds = h.Bounds;
                    ColumnInfo item = new ColumnInfo(bounds.Width, h.Visible, h, absoluteIndex);
                    columnInfo.Add(item);
                    info.HasAutoSizeColumn |= item.AutoSize;
                }
            }
            return info;
        }

        protected virtual NodeLayoutContextInfo GetDefaultNodeLayoutContextInfo(System.Drawing.Graphics graphics)
        {
            NodeLayoutContextInfo info = new NodeLayoutContextInfo {
                ClientRectangle = this.m_ClientArea,
                DefaultColumns = this.GetDefaultColumnInfo(),
                ChildColumns = null,
                Indent = this.m_Tree.Indent,
                Left = 0,
                Top = 0,
                DefaultFont = this.m_Tree.Font,
                LeftToRight = this.LeftRight == LeftRightAlignment.Left,
                Graphics = graphics,
                Styles = this.m_Tree.Styles,
                FullRowBackgroundNodes = new ArrayList()
            };
            if (this.m_Tree.CellLayout != eCellLayout.Default)
            {
                info.CellLayout = this.m_Tree.CellLayout;
            }
            if (this.m_Tree.CellPartLayout != eCellPartLayout.Default)
            {
                info.CellPartLayout = this.m_Tree.CellPartLayout;
            }
            if (this.m_Tree.NodeStyle != null)
            {
                info.DefaultNodeStyle = this.m_Tree.NodeStyle;
            }
            info.DefaultCellStyle = (this.m_Tree.CellStyleDefault == null) ? ElementStyle.GetDefaultCellStyle(info.DefaultNodeStyle) : this.m_Tree.CellStyleDefault;
            if (this.m_Tree.ColumnStyleNormal != null)
            {
                ElementStyleLayout.CalculateStyleSize(this.m_Tree.ColumnStyleNormal, info.DefaultFont);
                info.DefaultHeaderSize = this.m_Tree.ColumnStyleNormal.Size;
            }
            if (info.DefaultHeaderSize.IsEmpty)
            {
                info.DefaultHeaderSize.Height = info.DefaultFont.Height + 4;
            }
            info.ExpandPartWidth = this.Tree.ExpandWidth;
            info.View = this.Tree.View;
            info.TileSize = this.Tree.TileSize;
            info.ColumnStyle = this.Tree.ColumnStyleNormal;
            return info;
        }

        protected virtual Size GetExpandPartSize() => 
            (this._LayoutSettings == null) ? this.m_ExpandPartSize : this._LayoutSettings.ExpandPartSize;

        protected virtual System.Drawing.Graphics GetGraphics() => 
            (this.m_Graphics == null) ? this.m_Tree.CreateGraphics() : this.m_Graphics;

        protected virtual NodeColumnInfo GetNodeColumnInfo(Node node)
        {
            if (!node.HasColumns)
            {
                return null;
            }
            List<ColumnInfo> columnInfo = new List<ColumnInfo>();
            NodeColumnInfo info = new NodeColumnInfo(columnInfo, false);
            FastReport.DevComponents.AdvTree.ColumnHeaderCollection nodesColumns = node.NodesColumns;
            for (int i = 0; i < nodesColumns.Count; i++)
            {
                int absoluteIndex = nodesColumns.DisplayIndexMap[i];
                FastReport.DevComponents.AdvTree.ColumnHeader h = nodesColumns[absoluteIndex];
                Rectangle bounds = h.Bounds;
                ColumnInfo item = new ColumnInfo(bounds.Width, h.Visible, h, absoluteIndex);
                columnInfo.Add(item);
                info.HasAutoSizeColumn |= item.AutoSize;
            }
            return info;
        }

        protected Node[] GetTopLevelNodes()
        {
            if (this.m_Tree.DisplayRootNode != null)
            {
                return new Node[] { this.m_Tree.DisplayRootNode };
            }
            Node[] array = new Node[this.m_Tree.Nodes.Count];
            this.m_Tree.Nodes.CopyTo(array);
            return array;
        }

        protected virtual bool HasCommandPart(NodeLayoutContextInfo layoutInfo) => 
            layoutInfo.ContextNode.CommandButton;

        protected virtual bool HasExpandPart(NodeLayoutContextInfo layoutInfo)
        {
            Node contextNode = layoutInfo.ContextNode;
            return ((contextNode.ExpandVisibility != eNodeExpandVisibility.Auto) ? (contextNode.ExpandVisibility == eNodeExpandVisibility.Visible) : ((!this.IsRootNode(contextNode) || this.RootHasExpandedPart) ? NodeOperations.GetAnyVisibleNodes(contextNode) : false));
        }

        protected bool IsRootNode(Node node) => 
            NodeOperations.IsRootNode(this.m_Tree, node);

        public void LayoutColumnHeader(NodeLayoutContextInfo layoutInfo)
        {
            Node contextNode = layoutInfo.ContextNode;
            if (!contextNode.HasColumns || !contextNode.Expanded)
            {
                contextNode.ColumnHeaderHeight = 0;
            }
            else
            {
                int num = 2;
                int x = (layoutInfo.Left + this.NodeLevelOffset) + contextNode.NodesIndent;
                int y = layoutInfo.ContextNode.BoundsRelative.Bottom + num;
                int expandAreaWidth = this.LayoutSettings.ExpandAreaWidth;
                int cellPartSpacing = this.GetCellLayout().CellPartSpacing;
                if (!(layoutInfo.MapPositionNear && layoutInfo.LeftToRight))
                {
                    x += expandAreaWidth + cellPartSpacing;
                }
                int clientWidth = layoutInfo.ClientRectangle.Width - (layoutInfo.Left + expandAreaWidth);
                if (clientWidth <= 0)
                {
                    clientWidth = layoutInfo.ClientRectangle.Width;
                }
                contextNode.ColumnHeaderHeight = ColumnHeaderLayout.LayoutColumnHeader(layoutInfo, x, y, clientWidth, this.GetCellLayout().LayoutSettings.CellHorizontalSpacing) + num;
                if (!contextNode.NodesColumnsHeaderVisible)
                {
                    contextNode.ColumnHeaderHeight = 0;
                }
            }
        }

        protected virtual void LayoutCommandPart(NodeLayoutContextInfo layoutInfo, ElementStyle nodeStyle)
        {
            Rectangle rectangle = new Rectangle((layoutInfo.ContextNode.ContentBounds.Right - this.LayoutSettings.CommandAreaWidth) - ElementStyleLayout.StyleSpacing(nodeStyle, eSpacePart.Border, eStyleSide.Right), layoutInfo.ContextNode.ContentBounds.Y + ElementStyleLayout.StyleSpacing(nodeStyle, eSpacePart.Border, eStyleSide.Top), this.LayoutSettings.CommandAreaWidth, (layoutInfo.ContextNode.ContentBounds.Height - ElementStyleLayout.StyleSpacing(nodeStyle, eSpacePart.Border, eStyleSide.Top)) - ElementStyleLayout.StyleSpacing(nodeStyle, eSpacePart.Border, eStyleSide.Bottom));
            layoutInfo.ContextNode.CommandBoundsRelative = rectangle;
        }

        protected virtual unsafe void LayoutExpandPart(NodeLayoutContextInfo layoutInfo, bool bLeftNode, int x)
        {
            Node contextNode = layoutInfo.ContextNode;
            Size expandPartSize = this.GetExpandPartSize();
            Rectangle r = new Rectangle(x, 0, expandPartSize.Width, expandPartSize.Height);
            r.Y = (contextNode.BoundsRelative.Height - r.Height) / 2;
            if (!bLeftNode && (!layoutInfo.ExpandPartAlignedLeft || !layoutInfo.LeftToRight))
            {
                r.X = (contextNode.BoundsRelative.Right - this.LayoutSettings.ExpandAreaWidth) + ((this.LayoutSettings.ExpandAreaWidth - expandPartSize.Width) / 2);
            }
            else
            {
                Rectangle* rectanglePtr1 = &r;
                rectanglePtr1.X += (this.LayoutSettings.ExpandAreaWidth - r.Width) / 2;
            }
            contextNode.SetExpandPartRectangle(r);
        }

        protected virtual unsafe void LayoutNode(NodeLayoutContextInfo layoutInfo)
        {
            bool flag = this.HasExpandPart(layoutInfo);
            bool flag2 = this.HasCommandPart(layoutInfo);
            Node contextNode = layoutInfo.ContextNode;
            Rectangle r = new Rectangle(layoutInfo.Left, layoutInfo.Top, 0, 0);
            Rectangle empty = Rectangle.Empty;
            int height = 0;
            int num2 = 0;
            bool leftToRight = layoutInfo.LeftToRight;
            layoutInfo.LayoutNodeExpandPartWidth = 0;
            if ((leftToRight && flag) || this.ReserveExpandPartSpace)
            {
                layoutInfo.LayoutNodeExpandPartWidth = this.LayoutSettings.ExpandAreaWidth + this.GetCellLayout().CellPartSpacing;
                num2 += this.LayoutSettings.ExpandAreaWidth + this.GetCellLayout().CellPartSpacing;
            }
            int x = num2;
            int y = 0;
            ElementStyle es = null;
            es = (!contextNode.Expanded || (contextNode.StyleExpanded == null)) ? ((contextNode.Style == null) ? layoutInfo.DefaultNodeStyle : contextNode.Style) : contextNode.StyleExpanded;
            empty.X = x;
            if (es != null)
            {
                x += ElementStyleLayout.LeftWhiteSpace(es);
                y += ElementStyleLayout.TopWhiteSpace(es);
                Rectangle* rectanglePtr1 = &empty;
                rectanglePtr1.X += es.MarginLeft;
                Rectangle* rectanglePtr2 = &empty;
                rectanglePtr2.Y += es.MarginTop;
            }
            Size size = this.GetCellLayout().LayoutCells(layoutInfo, x, y);
            contextNode.SetCellsBounds(new Rectangle(x, y, size.Width, size.Height));
            height = size.Height;
            num2 += size.Width;
            empty.Width = size.Width;
            empty.Height = size.Height;
            if (es != null)
            {
                Rectangle* rectanglePtr3 = &empty;
                rectanglePtr3.Width += ElementStyleLayout.StyleSpacing(es, eSpacePart.Border | eSpacePart.Padding, eStyleSide.Left) + ElementStyleLayout.StyleSpacing(es, eSpacePart.Border | eSpacePart.Padding, eStyleSide.Right);
                Rectangle* rectanglePtr4 = &empty;
                rectanglePtr4.Height += ElementStyleLayout.StyleSpacing(es, eSpacePart.Border | eSpacePart.Padding, eStyleSide.Top) + ElementStyleLayout.StyleSpacing(es, eSpacePart.Border | eSpacePart.Padding, eStyleSide.Bottom);
                num2 += ElementStyleLayout.HorizontalStyleWhiteSpace(es);
                height += ElementStyleLayout.VerticalStyleWhiteSpace(es);
            }
            if (!leftToRight && (flag && !this.ReserveExpandPartSpace))
            {
                num2 += this.LayoutSettings.ExpandAreaWidth;
            }
            if (flag2)
            {
                num2 += this.LayoutSettings.CommandAreaWidth;
                Rectangle* rectanglePtr5 = &empty;
                rectanglePtr5.Width += this.LayoutSettings.CommandAreaWidth;
            }
            r.Height = height;
            r.Width = num2;
            contextNode.SetBounds(r);
            contextNode.SetContentBounds(empty);
            if (flag2)
            {
                this.LayoutCommandPart(layoutInfo, es);
            }
            else
            {
                contextNode.CommandBoundsRelative = Rectangle.Empty;
            }
            if (!flag && !this.ReserveExpandPartSpace)
            {
                contextNode.SetExpandPartRectangle(Rectangle.Empty);
            }
            else
            {
                this.LayoutExpandPart(layoutInfo, leftToRight, 0);
            }
            contextNode.SizeChanged = false;
            this.LayoutColumnHeader(layoutInfo);
        }

        protected virtual void OffsetNodeLocation(Node node, int x, int y)
        {
            node.SetBounds(new Rectangle(node.BoundsRelative.X + x, node.BoundsRelative.Y + y, node.BoundsRelative.Width, node.BoundsRelative.Height));
            if (node.Expanded)
            {
                node.ChildNodesBounds = new Rectangle(node.ChildNodesBounds.X + x, node.ChildNodesBounds.Y + y, node.ChildNodesBounds.Width, node.ChildNodesBounds.Height);
            }
        }

        public virtual void PerformLayout()
        {
        }

        public virtual void PerformSingleNodeLayout(Node node)
        {
            if (node != null)
            {
                this.PrepareStyles();
                System.Drawing.Graphics graphics = this.GetGraphics();
                SmoothingMode smoothingMode = graphics.SmoothingMode;
                TextRenderingHint textRenderingHint = graphics.TextRenderingHint;
                if (this.m_Tree.AntiAlias)
                {
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                }
                try
                {
                    NodeLayoutContextInfo defaultNodeLayoutContextInfo = this.GetDefaultNodeLayoutContextInfo(graphics);
                    defaultNodeLayoutContextInfo.ContextNode = node;
                    this.LayoutNode(defaultNodeLayoutContextInfo);
                }
                finally
                {
                    if (this.m_Tree.AntiAlias)
                    {
                        graphics.SmoothingMode = smoothingMode;
                    }
                    graphics.Dispose();
                }
            }
        }

        protected virtual void PrepareStyles()
        {
            foreach (ElementStyle style in this.m_Tree.Styles)
            {
                if (style.SizeChanged)
                {
                    ElementStyleLayout.CalculateStyleSize(style, this.m_Tree.Font);
                }
            }
        }

        public virtual void UpdateTopLevelColumnsWidth()
        {
        }

        public FastReport.DevComponents.AdvTree.Layout.LayoutSettings LayoutSettings
        {
            get => 
                this._LayoutSettings;
            set => 
                this._LayoutSettings = value;
        }

        public int Width =>
            this.m_Width;

        public int Height =>
            this.m_Height;

        public Rectangle ClientArea
        {
            get => 
                this.m_ClientArea;
            set => 
                this.m_ClientArea = value;
        }

        public System.Drawing.Graphics Graphics
        {
            get => 
                this.m_Graphics;
            set => 
                this.m_Graphics = value;
        }

        internal bool DisposeGraphics =>
            ReferenceEquals(this.m_Graphics, null);

        public virtual int TreeLayoutChildNodeIndent
        {
            get => 
                this.m_TreeLayoutChildNodeIndent;
            set => 
                this.m_TreeLayoutChildNodeIndent = value;
        }

        protected virtual bool RootHasExpandedPart =>
            true;

        protected virtual bool ReserveExpandPartSpace =>
            false;

        public FastReport.DevComponents.AdvTree.AdvTree Tree =>
            this.m_Tree;

        internal int NodeLevelOffset
        {
            get => 
                this._NodeLevelOffset;
            set => 
                this._NodeLevelOffset = value;
        }

        public virtual LeftRightAlignment LeftRight
        {
            get => 
                this.m_LeftRight;
            set => 
                this.m_LeftRight = value;
        }
    }
}

