namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Threading;

    public abstract class TreeRenderer
    {
        private NodeRendererEventHandler RenderNodeBackground;
        private NodeExpandPartRendererEventHandler RenderNodeExpandPart;
        private NodeCellRendererEventHandler RenderCellBackground;
        private NodeCellRendererEventHandler RenderCellCheckBox;
        private NodeCellRendererEventHandler RenderCellImage;
        private NodeCellRendererEventHandler RenderCellText;
        private SelectionRendererEventHandler RenderSelection;
        private SelectionRendererEventHandler RenderHotTracking;
        private ConnectorRendererEventHandler RenderConnector;
        private TreeBackgroundRendererEventHandler RenderTreeBackground;
        private DragDropMarkerRendererEventHandler RenderDragDropMarker;
        private ColumnHeaderRendererEventHandler RenderColumnHeader;
        private NodeRendererEventHandler RenderTileGroupLine;
        private TreeColorTable _ColorTable;
        private FastReport.DevComponents.DotNetBar.Rendering.Office2007ColorTable _Office2007ColorTable;

        public event NodeCellRendererEventHandler RenderCellBackground
        {
            add
            {
                NodeCellRendererEventHandler renderCellBackground = this.RenderCellBackground;
                while (true)
                {
                    NodeCellRendererEventHandler comparand = renderCellBackground;
                    NodeCellRendererEventHandler handler3 = comparand + value;
                    renderCellBackground = Interlocked.CompareExchange<NodeCellRendererEventHandler>(ref this.RenderCellBackground, handler3, comparand);
                    if (ReferenceEquals(renderCellBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                NodeCellRendererEventHandler renderCellBackground = this.RenderCellBackground;
                while (true)
                {
                    NodeCellRendererEventHandler comparand = renderCellBackground;
                    NodeCellRendererEventHandler handler3 = comparand - value;
                    renderCellBackground = Interlocked.CompareExchange<NodeCellRendererEventHandler>(ref this.RenderCellBackground, handler3, comparand);
                    if (ReferenceEquals(renderCellBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event NodeCellRendererEventHandler RenderCellCheckBox
        {
            add
            {
                NodeCellRendererEventHandler renderCellCheckBox = this.RenderCellCheckBox;
                while (true)
                {
                    NodeCellRendererEventHandler comparand = renderCellCheckBox;
                    NodeCellRendererEventHandler handler3 = comparand + value;
                    renderCellCheckBox = Interlocked.CompareExchange<NodeCellRendererEventHandler>(ref this.RenderCellCheckBox, handler3, comparand);
                    if (ReferenceEquals(renderCellCheckBox, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                NodeCellRendererEventHandler renderCellCheckBox = this.RenderCellCheckBox;
                while (true)
                {
                    NodeCellRendererEventHandler comparand = renderCellCheckBox;
                    NodeCellRendererEventHandler handler3 = comparand - value;
                    renderCellCheckBox = Interlocked.CompareExchange<NodeCellRendererEventHandler>(ref this.RenderCellCheckBox, handler3, comparand);
                    if (ReferenceEquals(renderCellCheckBox, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event NodeCellRendererEventHandler RenderCellImage
        {
            add
            {
                NodeCellRendererEventHandler renderCellImage = this.RenderCellImage;
                while (true)
                {
                    NodeCellRendererEventHandler comparand = renderCellImage;
                    NodeCellRendererEventHandler handler3 = comparand + value;
                    renderCellImage = Interlocked.CompareExchange<NodeCellRendererEventHandler>(ref this.RenderCellImage, handler3, comparand);
                    if (ReferenceEquals(renderCellImage, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                NodeCellRendererEventHandler renderCellImage = this.RenderCellImage;
                while (true)
                {
                    NodeCellRendererEventHandler comparand = renderCellImage;
                    NodeCellRendererEventHandler handler3 = comparand - value;
                    renderCellImage = Interlocked.CompareExchange<NodeCellRendererEventHandler>(ref this.RenderCellImage, handler3, comparand);
                    if (ReferenceEquals(renderCellImage, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event NodeCellRendererEventHandler RenderCellText
        {
            add
            {
                NodeCellRendererEventHandler renderCellText = this.RenderCellText;
                while (true)
                {
                    NodeCellRendererEventHandler comparand = renderCellText;
                    NodeCellRendererEventHandler handler3 = comparand + value;
                    renderCellText = Interlocked.CompareExchange<NodeCellRendererEventHandler>(ref this.RenderCellText, handler3, comparand);
                    if (ReferenceEquals(renderCellText, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                NodeCellRendererEventHandler renderCellText = this.RenderCellText;
                while (true)
                {
                    NodeCellRendererEventHandler comparand = renderCellText;
                    NodeCellRendererEventHandler handler3 = comparand - value;
                    renderCellText = Interlocked.CompareExchange<NodeCellRendererEventHandler>(ref this.RenderCellText, handler3, comparand);
                    if (ReferenceEquals(renderCellText, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ColumnHeaderRendererEventHandler RenderColumnHeader
        {
            add
            {
                ColumnHeaderRendererEventHandler renderColumnHeader = this.RenderColumnHeader;
                while (true)
                {
                    ColumnHeaderRendererEventHandler comparand = renderColumnHeader;
                    ColumnHeaderRendererEventHandler handler3 = comparand + value;
                    renderColumnHeader = Interlocked.CompareExchange<ColumnHeaderRendererEventHandler>(ref this.RenderColumnHeader, handler3, comparand);
                    if (ReferenceEquals(renderColumnHeader, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ColumnHeaderRendererEventHandler renderColumnHeader = this.RenderColumnHeader;
                while (true)
                {
                    ColumnHeaderRendererEventHandler comparand = renderColumnHeader;
                    ColumnHeaderRendererEventHandler handler3 = comparand - value;
                    renderColumnHeader = Interlocked.CompareExchange<ColumnHeaderRendererEventHandler>(ref this.RenderColumnHeader, handler3, comparand);
                    if (ReferenceEquals(renderColumnHeader, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ConnectorRendererEventHandler RenderConnector
        {
            add
            {
                ConnectorRendererEventHandler renderConnector = this.RenderConnector;
                while (true)
                {
                    ConnectorRendererEventHandler comparand = renderConnector;
                    ConnectorRendererEventHandler handler3 = comparand + value;
                    renderConnector = Interlocked.CompareExchange<ConnectorRendererEventHandler>(ref this.RenderConnector, handler3, comparand);
                    if (ReferenceEquals(renderConnector, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ConnectorRendererEventHandler renderConnector = this.RenderConnector;
                while (true)
                {
                    ConnectorRendererEventHandler comparand = renderConnector;
                    ConnectorRendererEventHandler handler3 = comparand - value;
                    renderConnector = Interlocked.CompareExchange<ConnectorRendererEventHandler>(ref this.RenderConnector, handler3, comparand);
                    if (ReferenceEquals(renderConnector, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event DragDropMarkerRendererEventHandler RenderDragDropMarker
        {
            add
            {
                DragDropMarkerRendererEventHandler renderDragDropMarker = this.RenderDragDropMarker;
                while (true)
                {
                    DragDropMarkerRendererEventHandler comparand = renderDragDropMarker;
                    DragDropMarkerRendererEventHandler handler3 = comparand + value;
                    renderDragDropMarker = Interlocked.CompareExchange<DragDropMarkerRendererEventHandler>(ref this.RenderDragDropMarker, handler3, comparand);
                    if (ReferenceEquals(renderDragDropMarker, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                DragDropMarkerRendererEventHandler renderDragDropMarker = this.RenderDragDropMarker;
                while (true)
                {
                    DragDropMarkerRendererEventHandler comparand = renderDragDropMarker;
                    DragDropMarkerRendererEventHandler handler3 = comparand - value;
                    renderDragDropMarker = Interlocked.CompareExchange<DragDropMarkerRendererEventHandler>(ref this.RenderDragDropMarker, handler3, comparand);
                    if (ReferenceEquals(renderDragDropMarker, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event SelectionRendererEventHandler RenderHotTracking
        {
            add
            {
                SelectionRendererEventHandler renderHotTracking = this.RenderHotTracking;
                while (true)
                {
                    SelectionRendererEventHandler comparand = renderHotTracking;
                    SelectionRendererEventHandler handler3 = comparand + value;
                    renderHotTracking = Interlocked.CompareExchange<SelectionRendererEventHandler>(ref this.RenderHotTracking, handler3, comparand);
                    if (ReferenceEquals(renderHotTracking, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SelectionRendererEventHandler renderHotTracking = this.RenderHotTracking;
                while (true)
                {
                    SelectionRendererEventHandler comparand = renderHotTracking;
                    SelectionRendererEventHandler handler3 = comparand - value;
                    renderHotTracking = Interlocked.CompareExchange<SelectionRendererEventHandler>(ref this.RenderHotTracking, handler3, comparand);
                    if (ReferenceEquals(renderHotTracking, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event NodeRendererEventHandler RenderNodeBackground
        {
            add
            {
                NodeRendererEventHandler renderNodeBackground = this.RenderNodeBackground;
                while (true)
                {
                    NodeRendererEventHandler comparand = renderNodeBackground;
                    NodeRendererEventHandler handler3 = comparand + value;
                    renderNodeBackground = Interlocked.CompareExchange<NodeRendererEventHandler>(ref this.RenderNodeBackground, handler3, comparand);
                    if (ReferenceEquals(renderNodeBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                NodeRendererEventHandler renderNodeBackground = this.RenderNodeBackground;
                while (true)
                {
                    NodeRendererEventHandler comparand = renderNodeBackground;
                    NodeRendererEventHandler handler3 = comparand - value;
                    renderNodeBackground = Interlocked.CompareExchange<NodeRendererEventHandler>(ref this.RenderNodeBackground, handler3, comparand);
                    if (ReferenceEquals(renderNodeBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event NodeExpandPartRendererEventHandler RenderNodeExpandPart
        {
            add
            {
                NodeExpandPartRendererEventHandler renderNodeExpandPart = this.RenderNodeExpandPart;
                while (true)
                {
                    NodeExpandPartRendererEventHandler comparand = renderNodeExpandPart;
                    NodeExpandPartRendererEventHandler handler3 = comparand + value;
                    renderNodeExpandPart = Interlocked.CompareExchange<NodeExpandPartRendererEventHandler>(ref this.RenderNodeExpandPart, handler3, comparand);
                    if (ReferenceEquals(renderNodeExpandPart, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                NodeExpandPartRendererEventHandler renderNodeExpandPart = this.RenderNodeExpandPart;
                while (true)
                {
                    NodeExpandPartRendererEventHandler comparand = renderNodeExpandPart;
                    NodeExpandPartRendererEventHandler handler3 = comparand - value;
                    renderNodeExpandPart = Interlocked.CompareExchange<NodeExpandPartRendererEventHandler>(ref this.RenderNodeExpandPart, handler3, comparand);
                    if (ReferenceEquals(renderNodeExpandPart, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event SelectionRendererEventHandler RenderSelection
        {
            add
            {
                SelectionRendererEventHandler renderSelection = this.RenderSelection;
                while (true)
                {
                    SelectionRendererEventHandler comparand = renderSelection;
                    SelectionRendererEventHandler handler3 = comparand + value;
                    renderSelection = Interlocked.CompareExchange<SelectionRendererEventHandler>(ref this.RenderSelection, handler3, comparand);
                    if (ReferenceEquals(renderSelection, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                SelectionRendererEventHandler renderSelection = this.RenderSelection;
                while (true)
                {
                    SelectionRendererEventHandler comparand = renderSelection;
                    SelectionRendererEventHandler handler3 = comparand - value;
                    renderSelection = Interlocked.CompareExchange<SelectionRendererEventHandler>(ref this.RenderSelection, handler3, comparand);
                    if (ReferenceEquals(renderSelection, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event NodeRendererEventHandler RenderTileGroupLine
        {
            add
            {
                NodeRendererEventHandler renderTileGroupLine = this.RenderTileGroupLine;
                while (true)
                {
                    NodeRendererEventHandler comparand = renderTileGroupLine;
                    NodeRendererEventHandler handler3 = comparand + value;
                    renderTileGroupLine = Interlocked.CompareExchange<NodeRendererEventHandler>(ref this.RenderTileGroupLine, handler3, comparand);
                    if (ReferenceEquals(renderTileGroupLine, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                NodeRendererEventHandler renderTileGroupLine = this.RenderTileGroupLine;
                while (true)
                {
                    NodeRendererEventHandler comparand = renderTileGroupLine;
                    NodeRendererEventHandler handler3 = comparand - value;
                    renderTileGroupLine = Interlocked.CompareExchange<NodeRendererEventHandler>(ref this.RenderTileGroupLine, handler3, comparand);
                    if (ReferenceEquals(renderTileGroupLine, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event TreeBackgroundRendererEventHandler RenderTreeBackground
        {
            add
            {
                TreeBackgroundRendererEventHandler renderTreeBackground = this.RenderTreeBackground;
                while (true)
                {
                    TreeBackgroundRendererEventHandler comparand = renderTreeBackground;
                    TreeBackgroundRendererEventHandler handler3 = comparand + value;
                    renderTreeBackground = Interlocked.CompareExchange<TreeBackgroundRendererEventHandler>(ref this.RenderTreeBackground, handler3, comparand);
                    if (ReferenceEquals(renderTreeBackground, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                TreeBackgroundRendererEventHandler renderTreeBackground = this.RenderTreeBackground;
                while (true)
                {
                    TreeBackgroundRendererEventHandler comparand = renderTreeBackground;
                    TreeBackgroundRendererEventHandler handler3 = comparand - value;
                    renderTreeBackground = Interlocked.CompareExchange<TreeBackgroundRendererEventHandler>(ref this.RenderTreeBackground, handler3, comparand);
                    if (ReferenceEquals(renderTreeBackground, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public virtual void DrawCellBackground(NodeCellRendererEventArgs e)
        {
            this.OnRenderCellBackground(e);
        }

        public virtual void DrawCellCheckBox(NodeCellRendererEventArgs e)
        {
            this.OnRenderCellCheckBox(e);
        }

        public virtual void DrawCellImage(NodeCellRendererEventArgs e)
        {
            this.OnRenderCellImage(e);
        }

        public virtual void DrawCellText(NodeCellRendererEventArgs e)
        {
            this.OnRenderCellText(e);
        }

        public virtual void DrawColumnHeader(ColumnHeaderRendererEventArgs e)
        {
            this.OnRenderColumnHeader(e);
        }

        public virtual void DrawConnector(ConnectorRendererEventArgs e)
        {
            this.OnRenderConnector(e);
        }

        public virtual void DrawDragDropMarker(DragDropMarkerRendererEventArgs e)
        {
            this.OnRenderDragDropMarker(e);
        }

        public virtual void DrawHotTracking(SelectionRendererEventArgs e)
        {
            this.OnRenderHotTracking(e);
        }

        public virtual void DrawNodeBackground(NodeRendererEventArgs e)
        {
            this.OnRenderNodeBackground(e);
        }

        public virtual void DrawNodeExpandPart(NodeExpandPartRendererEventArgs e)
        {
            this.OnRenderNodeExpandPart(e);
        }

        public virtual void DrawSelection(SelectionRendererEventArgs e)
        {
            this.OnRenderSelection(e);
        }

        public virtual void DrawTileGroupLine(NodeRendererEventArgs e)
        {
            this.OnRenderTileGroupLine(e);
        }

        public virtual void DrawTreeBackground(TreeBackgroundRendererEventArgs e)
        {
            this.OnRenderTreeBackground(e);
        }

        protected virtual void OnRenderCellBackground(NodeCellRendererEventArgs e)
        {
            if (this.RenderCellBackground != null)
            {
                this.RenderCellBackground(this, e);
            }
        }

        protected virtual void OnRenderCellCheckBox(NodeCellRendererEventArgs e)
        {
            if (this.RenderCellCheckBox != null)
            {
                this.RenderCellCheckBox(this, e);
            }
        }

        protected virtual void OnRenderCellImage(NodeCellRendererEventArgs e)
        {
            if (this.RenderCellImage != null)
            {
                this.RenderCellImage(this, e);
            }
        }

        protected virtual void OnRenderCellText(NodeCellRendererEventArgs e)
        {
            if (this.RenderCellText != null)
            {
                this.RenderCellText(this, e);
            }
        }

        protected virtual void OnRenderColumnHeader(ColumnHeaderRendererEventArgs e)
        {
            if (this.RenderColumnHeader != null)
            {
                this.RenderColumnHeader(this, e);
            }
        }

        protected virtual void OnRenderConnector(ConnectorRendererEventArgs e)
        {
            if (this.RenderConnector != null)
            {
                this.RenderConnector(this, e);
            }
        }

        protected virtual void OnRenderDragDropMarker(DragDropMarkerRendererEventArgs e)
        {
            if (this.RenderDragDropMarker != null)
            {
                this.RenderDragDropMarker(this, e);
            }
        }

        protected virtual void OnRenderHotTracking(SelectionRendererEventArgs e)
        {
            if (this.RenderHotTracking != null)
            {
                this.RenderHotTracking(this, e);
            }
        }

        protected virtual void OnRenderNodeBackground(NodeRendererEventArgs e)
        {
            if (this.RenderNodeBackground != null)
            {
                this.RenderNodeBackground(this, e);
            }
        }

        protected virtual void OnRenderNodeExpandPart(NodeExpandPartRendererEventArgs e)
        {
            if (this.RenderNodeExpandPart != null)
            {
                this.RenderNodeExpandPart(this, e);
            }
        }

        protected virtual void OnRenderSelection(SelectionRendererEventArgs e)
        {
            if (this.RenderSelection != null)
            {
                this.RenderSelection(this, e);
            }
        }

        protected virtual void OnRenderTileGroupLine(NodeRendererEventArgs e)
        {
            if (this.RenderTileGroupLine != null)
            {
                this.RenderTileGroupLine(this, e);
            }
        }

        protected virtual void OnRenderTreeBackground(TreeBackgroundRendererEventArgs e)
        {
            if (this.RenderTreeBackground != null)
            {
                this.RenderTreeBackground(this, e);
            }
        }

        public TreeColorTable ColorTable
        {
            get => 
                this._ColorTable;
            set => 
                this._ColorTable = value;
        }

        internal FastReport.DevComponents.DotNetBar.Rendering.Office2007ColorTable Office2007ColorTable
        {
            get => 
                this._Office2007ColorTable;
            set => 
                this._Office2007ColorTable = value;
        }
    }
}

