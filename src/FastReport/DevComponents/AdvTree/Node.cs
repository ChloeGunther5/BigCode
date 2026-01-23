namespace FastReport.DevComponents.AdvTree
{
    using FastReport.DevComponents.AdvTree.Display;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Text;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false), DesignTimeVisible(false), Designer("FastReport.DevComponents.AdvTree.Design.NodeDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class Node : Component, IComparable
    {
        private MouseEventHandler NodeMouseDown;
        private MouseEventHandler NodeMouseUp;
        private MouseEventHandler NodeMouseMove;
        private EventHandler NodeMouseEnter;
        private EventHandler NodeMouseLeave;
        private EventHandler NodeMouseHover;
        private EventHandler NodeClick;
        private EventHandler NodeDoubleClick;
        private FastReport.DevComponents.AdvTree.MarkupLinkClickEventHandler MarkupLinkClick;
        private Rectangle m_BoundsRelative;
        private Rectangle m_ChildNodesBounds;
        private Rectangle m_CellsBounds;
        private Rectangle m_ContentBounds;
        private Rectangle m_CommandBoundsRelative;
        private NodeCollection m_Nodes;
        private CellCollection m_Cells;
        private FastReport.DevComponents.AdvTree.ColumnHeaderCollection m_NodesColumns;
        private object m_Tag;
        private object m_DataKey;
        private string m_Text;
        private bool m_Expanded;
        private eNodeExpandVisibility m_ExpandVisibility;
        private Rectangle m_ExpandPartRectangle;
        private Node m_Parent;
        private ElementStyle m_StyleExpanded;
        private ElementStyle m_StyleSelected;
        private ElementStyle m_StyleMouseOver;
        private bool m_SizeChanged;
        private int m_ColumnHeaderHeight;
        private eMapPosition m_MapSubRootPosition;
        private int m_Offset;
        internal FastReport.DevComponents.AdvTree.AdvTree internalTreeControl;
        private ElementStyle m_Style;
        private eMouseOverNodePart m_MouseOverNodePart;
        private NodeConnector m_ParentConnector;
        private eCellLayout m_CellLayout;
        private bool m_Visible;
        private bool m_CommandButton;
        private bool m_Editing;
        private bool m_DragDropEnabled;
        private string m_Name;
        private ConnectorPointsCollection m_ParentConnectorPoints;
        private bool m_SelectedConnectorMarker;
        private eNodeRenderMode m_RenderMode;
        private TreeRenderer m_NodeRenderer;
        private object m_ContextMenu;
        private bool _IsSelected;
        private bool _Selectable;
        private int _BindingIndex;
        private FastReport.DevComponents.AdvTree.eHorizontalAlign _VerticalCellLayoutAlignment;
        private bool _NodesColumnsHeaderVisible;
        private bool _Enabled;
        private bool _IsDragNode;
        private bool _IsSelectionVisible;
        private int _NodesIndent;
        private bool _CellNavigationEnabled;
        private bool _FullRowBackground;
        private NodeAccessibleObject _NodeAccessibleObject;
        private string _AccessibleDefaultActionDescription;
        private string _AccessibleDescription;
        private string _AccessibleName;
        private System.Windows.Forms.AccessibleRole _AccessibleRole;
        private bool _IsAccessible;

        public event FastReport.DevComponents.AdvTree.MarkupLinkClickEventHandler MarkupLinkClick
        {
            add
            {
                FastReport.DevComponents.AdvTree.MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    FastReport.DevComponents.AdvTree.MarkupLinkClickEventHandler comparand = markupLinkClick;
                    FastReport.DevComponents.AdvTree.MarkupLinkClickEventHandler handler3 = comparand + value;
                    markupLinkClick = Interlocked.CompareExchange<FastReport.DevComponents.AdvTree.MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                FastReport.DevComponents.AdvTree.MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    FastReport.DevComponents.AdvTree.MarkupLinkClickEventHandler comparand = markupLinkClick;
                    FastReport.DevComponents.AdvTree.MarkupLinkClickEventHandler handler3 = comparand - value;
                    markupLinkClick = Interlocked.CompareExchange<FastReport.DevComponents.AdvTree.MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler NodeClick
        {
            add
            {
                EventHandler nodeClick = this.NodeClick;
                while (true)
                {
                    EventHandler comparand = nodeClick;
                    EventHandler handler3 = comparand + value;
                    nodeClick = Interlocked.CompareExchange<EventHandler>(ref this.NodeClick, handler3, comparand);
                    if (ReferenceEquals(nodeClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler nodeClick = this.NodeClick;
                while (true)
                {
                    EventHandler comparand = nodeClick;
                    EventHandler handler3 = comparand - value;
                    nodeClick = Interlocked.CompareExchange<EventHandler>(ref this.NodeClick, handler3, comparand);
                    if (ReferenceEquals(nodeClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler NodeDoubleClick
        {
            add
            {
                EventHandler nodeDoubleClick = this.NodeDoubleClick;
                while (true)
                {
                    EventHandler comparand = nodeDoubleClick;
                    EventHandler handler3 = comparand + value;
                    nodeDoubleClick = Interlocked.CompareExchange<EventHandler>(ref this.NodeDoubleClick, handler3, comparand);
                    if (ReferenceEquals(nodeDoubleClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler nodeDoubleClick = this.NodeDoubleClick;
                while (true)
                {
                    EventHandler comparand = nodeDoubleClick;
                    EventHandler handler3 = comparand - value;
                    nodeDoubleClick = Interlocked.CompareExchange<EventHandler>(ref this.NodeDoubleClick, handler3, comparand);
                    if (ReferenceEquals(nodeDoubleClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler NodeMouseDown
        {
            add
            {
                MouseEventHandler nodeMouseDown = this.NodeMouseDown;
                while (true)
                {
                    MouseEventHandler comparand = nodeMouseDown;
                    MouseEventHandler handler3 = comparand + value;
                    nodeMouseDown = Interlocked.CompareExchange<MouseEventHandler>(ref this.NodeMouseDown, handler3, comparand);
                    if (ReferenceEquals(nodeMouseDown, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler nodeMouseDown = this.NodeMouseDown;
                while (true)
                {
                    MouseEventHandler comparand = nodeMouseDown;
                    MouseEventHandler handler3 = comparand - value;
                    nodeMouseDown = Interlocked.CompareExchange<MouseEventHandler>(ref this.NodeMouseDown, handler3, comparand);
                    if (ReferenceEquals(nodeMouseDown, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler NodeMouseEnter
        {
            add
            {
                EventHandler nodeMouseEnter = this.NodeMouseEnter;
                while (true)
                {
                    EventHandler comparand = nodeMouseEnter;
                    EventHandler handler3 = comparand + value;
                    nodeMouseEnter = Interlocked.CompareExchange<EventHandler>(ref this.NodeMouseEnter, handler3, comparand);
                    if (ReferenceEquals(nodeMouseEnter, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler nodeMouseEnter = this.NodeMouseEnter;
                while (true)
                {
                    EventHandler comparand = nodeMouseEnter;
                    EventHandler handler3 = comparand - value;
                    nodeMouseEnter = Interlocked.CompareExchange<EventHandler>(ref this.NodeMouseEnter, handler3, comparand);
                    if (ReferenceEquals(nodeMouseEnter, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler NodeMouseHover
        {
            add
            {
                EventHandler nodeMouseHover = this.NodeMouseHover;
                while (true)
                {
                    EventHandler comparand = nodeMouseHover;
                    EventHandler handler3 = comparand + value;
                    nodeMouseHover = Interlocked.CompareExchange<EventHandler>(ref this.NodeMouseHover, handler3, comparand);
                    if (ReferenceEquals(nodeMouseHover, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler nodeMouseHover = this.NodeMouseHover;
                while (true)
                {
                    EventHandler comparand = nodeMouseHover;
                    EventHandler handler3 = comparand - value;
                    nodeMouseHover = Interlocked.CompareExchange<EventHandler>(ref this.NodeMouseHover, handler3, comparand);
                    if (ReferenceEquals(nodeMouseHover, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler NodeMouseLeave
        {
            add
            {
                EventHandler nodeMouseLeave = this.NodeMouseLeave;
                while (true)
                {
                    EventHandler comparand = nodeMouseLeave;
                    EventHandler handler3 = comparand + value;
                    nodeMouseLeave = Interlocked.CompareExchange<EventHandler>(ref this.NodeMouseLeave, handler3, comparand);
                    if (ReferenceEquals(nodeMouseLeave, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler nodeMouseLeave = this.NodeMouseLeave;
                while (true)
                {
                    EventHandler comparand = nodeMouseLeave;
                    EventHandler handler3 = comparand - value;
                    nodeMouseLeave = Interlocked.CompareExchange<EventHandler>(ref this.NodeMouseLeave, handler3, comparand);
                    if (ReferenceEquals(nodeMouseLeave, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler NodeMouseMove
        {
            add
            {
                MouseEventHandler nodeMouseMove = this.NodeMouseMove;
                while (true)
                {
                    MouseEventHandler comparand = nodeMouseMove;
                    MouseEventHandler handler3 = comparand + value;
                    nodeMouseMove = Interlocked.CompareExchange<MouseEventHandler>(ref this.NodeMouseMove, handler3, comparand);
                    if (ReferenceEquals(nodeMouseMove, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler nodeMouseMove = this.NodeMouseMove;
                while (true)
                {
                    MouseEventHandler comparand = nodeMouseMove;
                    MouseEventHandler handler3 = comparand - value;
                    nodeMouseMove = Interlocked.CompareExchange<MouseEventHandler>(ref this.NodeMouseMove, handler3, comparand);
                    if (ReferenceEquals(nodeMouseMove, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler NodeMouseUp
        {
            add
            {
                MouseEventHandler nodeMouseUp = this.NodeMouseUp;
                while (true)
                {
                    MouseEventHandler comparand = nodeMouseUp;
                    MouseEventHandler handler3 = comparand + value;
                    nodeMouseUp = Interlocked.CompareExchange<MouseEventHandler>(ref this.NodeMouseUp, handler3, comparand);
                    if (ReferenceEquals(nodeMouseUp, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler nodeMouseUp = this.NodeMouseUp;
                while (true)
                {
                    MouseEventHandler comparand = nodeMouseUp;
                    MouseEventHandler handler3 = comparand - value;
                    nodeMouseUp = Interlocked.CompareExchange<MouseEventHandler>(ref this.NodeMouseUp, handler3, comparand);
                    if (ReferenceEquals(nodeMouseUp, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public Node()
        {
            this.m_BoundsRelative = Rectangle.Empty;
            this.m_ChildNodesBounds = Rectangle.Empty;
            this.m_CellsBounds = Rectangle.Empty;
            this.m_ContentBounds = Rectangle.Empty;
            this.m_CommandBoundsRelative = Rectangle.Empty;
            this.m_Cells = new CellCollection();
            this.m_Text = "";
            this.m_ExpandPartRectangle = Rectangle.Empty;
            this.m_SizeChanged = true;
            this.m_Visible = true;
            this.m_DragDropEnabled = true;
            this.m_Name = "";
            this._Selectable = true;
            this._BindingIndex = -1;
            this._VerticalCellLayoutAlignment = FastReport.DevComponents.AdvTree.eHorizontalAlign.Center;
            this._NodesColumnsHeaderVisible = true;
            this._Enabled = true;
            this._IsSelectionVisible = true;
            this._CellNavigationEnabled = true;
            this._AccessibleDefaultActionDescription = "";
            this._AccessibleDescription = "";
            this._AccessibleName = "";
            this._AccessibleRole = System.Windows.Forms.AccessibleRole.OutlineItem;
            this._IsAccessible = true;
            this.m_Cells.SetParentNode(this);
            this.m_ParentConnectorPoints = new ConnectorPointsCollection();
            this.m_ParentConnectorPoints.SetParentNode(this);
            Cell cell = new Cell();
            this.Cells.Add(cell);
        }

        public Node(string text) : this()
        {
            this.Text = text;
        }

        public Node(string text, ElementStyle nodeStyle) : this()
        {
            this.Text = text;
            this.Style = nodeStyle;
        }

        internal void BeforeCellCheck(Cell cell, AdvTreeCellBeforeCheckEventArgs e)
        {
            this.OnBeforeCellCheck(cell, e);
        }

        public void BeginEdit()
        {
            this.BeginEdit(0);
        }

        public void BeginEdit(int iColumnIndex)
        {
            this.BeginEdit(iColumnIndex, null);
        }

        public void BeginEdit(string initialText)
        {
            this.BeginEdit(0, initialText);
        }

        public void BeginEdit(int iColumnIndex, string initialText)
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            if (treeControl != null)
            {
                if (!this.Cells[iColumnIndex].IsEditable)
                {
                    throw new InvalidOperationException("Cell is not editable, either Cell.Editable=false or ColumnHeader.Editable=false.");
                }
                treeControl.EditCell(this.Cells[iColumnIndex], eTreeAction.Code, initialText);
            }
        }

        protected virtual bool CanKeyboardNavigate(KeyEventArgs e) => 
            true;

        public void Collapse()
        {
            this.SetExpanded(false, eTreeAction.Code);
        }

        public void Collapse(eTreeAction action)
        {
            this.SetExpanded(false, action);
        }

        public void CollapseAll()
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            if (treeControl != null)
            {
                treeControl.BeginUpdate();
            }
            this.Collapse();
            foreach (Node node in this.Nodes)
            {
                node.CollapseAll();
            }
            if (treeControl != null)
            {
                treeControl.EndUpdate();
            }
        }

        public int CompareTo(object obj)
        {
            if (!(obj is Node))
            {
                return -1;
            }
            Node node = obj as Node;
            return Utilities.CompareAlphaNumeric(this.Text, node.Text);
        }

        private void ConnectorAppearanceChanged(object sender, EventArgs e)
        {
            this.OnDisplayChanged();
        }

        public virtual Node Copy()
        {
            Node n = this.CreateCopyInstance();
            this.CopyTo(n);
            return n;
        }

        protected virtual void CopyTo(Node n)
        {
            n.CellLayout = this.CellLayout;
            n.Cells.Clear();
            foreach (Cell cell in this.Cells)
            {
                n.Cells.Add(cell.Copy());
            }
            n.Checked = this.Checked;
            n.CommandButton = this.CommandButton;
            n.ExpandVisibility = this.ExpandVisibility;
            n.Image = this.Image;
            n.ImageDisabled = this.ImageDisabled;
            n.ImageDisabledIndex = this.ImageDisabledIndex;
            n.ImageExpanded = this.ImageExpanded;
            n.ImageExpandedIndex = this.ImageExpandedIndex;
            n.ImageIndex = this.ImageIndex;
            n.ImageMouseOver = this.ImageMouseOver;
            n.ImageMouseOverIndex = this.ImageMouseOverIndex;
            n.Expanded = this.Expanded;
            n.DragDropEnabled = this.DragDropEnabled;
            n.CellLayout = this.CellLayout;
            n.CellPartLayout = this.CellPartLayout;
            n.CheckBoxAlignment = this.CheckBoxAlignment;
            n.CheckBoxStyle = this.CheckBoxStyle;
            n.CheckBoxThreeState = this.CheckBoxThreeState;
            n.CheckBoxVisible = this.CheckBoxVisible;
            n.CheckState = this.CheckState;
            n.ContextMenu = this.ContextMenu;
            n.DataKey = this.DataKey;
            n.DragDropEnabled = this.DragDropEnabled;
            n.Enabled = this.Enabled;
            n.FullRowBackground = this.FullRowBackground;
            n.ImageAlignment = this.ImageAlignment;
            n.Selectable = this.Selectable;
            foreach (FastReport.DevComponents.AdvTree.ColumnHeader header in this.NodesColumns)
            {
                n.NodesColumns.Add(header.Copy());
            }
            n.ParentConnector = this.ParentConnector;
            n.Style = this.Style;
            n.StyleExpanded = this.StyleExpanded;
            n.StyleMouseOver = this.StyleMouseOver;
            n.StyleSelected = this.StyleSelected;
            n.Tag = this.Tag;
            n.DataKey = this.DataKey;
            n.Text = this.Text;
            n.Visible = this.Visible;
            n.Name = this.Name;
        }

        protected virtual System.Windows.Forms.AccessibleObject CreateAccessibilityInstance()
        {
            this._NodeAccessibleObject ??= new NodeAccessibleObject(this);
            return this._NodeAccessibleObject;
        }

        public void CreateCells()
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            if ((this.Parent == null) && (treeControl == null))
            {
                throw new NullReferenceException("Node must have a parent or be added to AdvTree.Nodes collection to use this method.");
            }
            Node parent = this.Parent;
            int count = 0;
            if ((parent != null) && (parent.NodesColumns.Count > 0))
            {
                count = parent.NodesColumns.Count;
            }
            else if ((treeControl != null) && (treeControl.Columns.Count > 0))
            {
                count = treeControl.Columns.Count;
            }
            if (count != 0)
            {
                for (int i = this.Cells.Count; i < count; i++)
                {
                    this.Cells.Add(new Cell());
                }
            }
        }

        protected virtual Node CreateCopyInstance() => 
            new Node();

        public virtual Node DeepCopy()
        {
            Node node = this.Copy();
            foreach (Node node2 in this.Nodes)
            {
                node.Nodes.Add(node2.DeepCopy());
            }
            return node;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (this.m_Nodes != null)
                {
                    Node[] array = new Node[this.m_Nodes.Count];
                    this.m_Nodes.CopyTo(array);
                    foreach (Node node in array)
                    {
                        node.Dispose();
                    }
                }
                foreach (Cell cell in this.Cells)
                {
                    cell.Dispose();
                }
                if (this.m_Style != null)
                {
                    this.m_Style.StyleChanged -= new EventHandler(this.ElementStyleChanged);
                }
                if (this.m_StyleSelected != null)
                {
                    this.m_StyleSelected.StyleChanged -= new EventHandler(this.ElementStyleChanged);
                }
                if (this.m_StyleExpanded != null)
                {
                    this.m_StyleExpanded.StyleChanged -= new EventHandler(this.ElementStyleChanged);
                }
                if (this.m_StyleMouseOver != null)
                {
                    this.m_StyleMouseOver.StyleChanged -= new EventHandler(this.ElementStyleChanged);
                }
                if (this.m_ParentConnector != null)
                {
                    this.m_ParentConnector.AppearanceChanged -= new EventHandler(this.ConnectorAppearanceChanged);
                }
            }
            base.Dispose(disposing);
        }

        private void ElementStyleChanged(object sender, EventArgs e)
        {
            this.SizeChanged = true;
            this.OnDisplayChanged();
        }

        public void EndEdit(bool cancelChanges)
        {
            if (this.IsEditing)
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                if (treeControl != null)
                {
                    if (cancelChanges)
                    {
                        treeControl.CancelCellEdit(eTreeAction.Code);
                    }
                    else
                    {
                        treeControl.EndCellEditing(eTreeAction.Code);
                    }
                }
            }
        }

        public void EnsureVisible()
        {
            NodeOperations.EnsureVisible(this, AdvTreeSettings.SelectedScrollIntoViewHorizontal);
        }

        public void Expand()
        {
            this.SetExpanded(true, eTreeAction.Code);
        }

        public void Expand(eTreeAction action)
        {
            this.SetExpanded(true, action);
        }

        public void ExpandAll()
        {
            this.ExpandAll(eTreeAction.Code);
        }

        public void ExpandAll(eTreeAction action)
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            if (treeControl != null)
            {
                treeControl.BeginUpdate();
            }
            try
            {
                if (!this.Expanded)
                {
                    this.Expand(action);
                }
                foreach (Node node in this.Nodes)
                {
                    node.Expand(action);
                    node.ExpandAll(action);
                }
            }
            finally
            {
                if (treeControl != null)
                {
                    treeControl.EndUpdate();
                }
            }
        }

        internal void GenerateAccessibilityEvent(AccessibleEvents e)
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            if (treeControl != null)
            {
                FastReport.DevComponents.AdvTree.AdvTree.AdvTreeAccessibleObject accessibilityObject = treeControl.AccessibilityObject as FastReport.DevComponents.AdvTree.AdvTree.AdvTreeAccessibleObject;
                if (accessibilityObject != null)
                {
                    accessibilityObject.GenerateEvent(this, e);
                }
            }
        }

        public Cell GetCellAt(int x, int y)
        {
            Cell cell = null;
            foreach (Cell cell2 in this.m_Cells)
            {
                if (cell2.IsVisible && cell2.Bounds.Contains(x, y))
                {
                    cell = cell2;
                    break;
                }
            }
            return cell;
        }

        private INodeNotify GetINodeNotify()
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            return ((treeControl == null) ? null : treeControl);
        }

        internal Cell GetSelectedCell()
        {
            Cell cell2;
            using (IEnumerator enumerator = this.m_Cells.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Cell current = (Cell) enumerator.Current;
                        if (!current.IsSelected)
                        {
                            continue;
                        }
                        cell2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return cell2;
        }

        private FastReport.DevComponents.AdvTree.AdvTree GetTreeControl()
        {
            Node parent = this;
            while (parent.Parent != null)
            {
                parent = parent.Parent;
            }
            return parent.internalTreeControl;
        }

        public void InternalDeselected(eTreeAction action)
        {
            this.OnDeselected(action);
        }

        internal void InternalKeyDown(KeyEventArgs e)
        {
            this.OnKeyDown(e);
        }

        public void InternalSelected(eTreeAction action)
        {
            this.OnSelected(action);
        }

        public void Invalidate()
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            if (treeControl != null)
            {
                treeControl.InvalidateNode(this);
            }
        }

        public void InvalidateLayout()
        {
            NodeOperations.InvalidateNodeLayout(this, false);
        }

        public void InvalidateLayout(bool invalidateChildNodes)
        {
            NodeOperations.InvalidateNodeLayout(this, invalidateChildNodes);
        }

        internal void InvokeKeyboardCopy(KeyEventArgs args)
        {
            this.OnKeyboardCopy(args);
        }

        internal void InvokeKeyboardPaste(KeyEventArgs args)
        {
            this.OnKeyboardPaste(args);
        }

        protected internal virtual void InvokeMarkupLinkClick(Cell cell, FastReport.DevComponents.AdvTree.MarkupLinkClickEventArgs args)
        {
            if (this.MarkupLinkClick != null)
            {
                this.MarkupLinkClick(cell, args);
            }
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            if (treeControl != null)
            {
                treeControl.InvokeMarkupLinkClick(cell, args);
            }
        }

        protected internal virtual void InvokeNodeClick(object sender, EventArgs e)
        {
            if (this.NodeClick != null)
            {
                this.NodeClick(this, e);
            }
            foreach (Cell cell in this.m_Cells)
            {
                cell.InvokeNodeClick(sender, e);
            }
        }

        protected internal virtual void InvokeNodeDoubleClick(object sender, EventArgs e)
        {
            this.OnNodeDoubleClick(e);
        }

        protected internal virtual void InvokeNodeMouseDown(object sender, MouseEventArgs e)
        {
            if (this.NodeMouseDown != null)
            {
                this.NodeMouseDown(this, e);
            }
            foreach (Cell cell in this.m_Cells)
            {
                cell.InvokeNodeMouseDown(sender, e);
            }
        }

        protected internal virtual void InvokeNodeMouseEnter(object sender, EventArgs e)
        {
            if (this.NodeMouseEnter != null)
            {
                this.NodeMouseEnter(this, e);
            }
        }

        protected internal virtual void InvokeNodeMouseHover(object sender, EventArgs e)
        {
            if (this.NodeMouseHover != null)
            {
                this.NodeMouseHover(this, e);
            }
            foreach (Cell cell in this.m_Cells)
            {
                if (cell.IsMouseOver)
                {
                    cell.InvokeNodeMouseHover(sender, e);
                }
            }
        }

        protected internal virtual void InvokeNodeMouseLeave(object sender, EventArgs e)
        {
            if (this.NodeMouseLeave != null)
            {
                this.NodeMouseLeave(this, e);
            }
            foreach (Cell cell in this.m_Cells)
            {
                cell.InvokeNodeMouseLeave(sender, e);
            }
        }

        protected internal virtual void InvokeNodeMouseMove(object sender, MouseEventArgs e)
        {
            if (this.NodeMouseMove != null)
            {
                this.NodeMouseMove(this, e);
            }
            foreach (Cell cell in this.m_Cells)
            {
                cell.InvokeNodeMouseMove(sender, e);
            }
        }

        protected internal virtual void InvokeNodeMouseUp(object sender, MouseEventArgs e)
        {
            if (this.NodeMouseUp != null)
            {
                this.NodeMouseUp(this, e);
            }
            foreach (Cell cell in this.m_Cells)
            {
                cell.InvokeNodeMouseUp(sender, e);
            }
        }

        internal void InvokeOnParentChanged()
        {
            this.OnParentChanged();
        }

        internal bool IsKeyboardNavigationEnabled(KeyEventArgs e) => 
            this.CanKeyboardNavigate(e);

        protected virtual void OnBeforeCellCheck(Cell cell, AdvTreeCellBeforeCheckEventArgs e)
        {
        }

        internal void OnCellInserted(Cell cell)
        {
            this.SizeChanged = true;
            this.OnDisplayChanged();
        }

        internal void OnCellRemoved(Cell cell)
        {
            this.SizeChanged = true;
            this.OnDisplayChanged();
        }

        internal void OnChildNodeInserted(Node node)
        {
            this.SizeChanged = true;
            if (node.Cells.Count > 1)
            {
                node.SizeChanged = true;
            }
        }

        internal void OnChildNodeRemoved(Node node)
        {
            this.SizeChanged = true;
            if (node.IsSelected && (this.TreeControl != null))
            {
                this.TreeControl.SelectedNode = null;
            }
        }

        internal void OnChildNodesSizeChanged()
        {
            foreach (Node node in this.Nodes)
            {
                node.SizeChanged = true;
                node.OnChildNodesSizeChanged();
            }
        }

        private void OnColumnHeaderSizeChanged(object sender, EventArgs e)
        {
            if (this.Expanded)
            {
                this.SizeChanged = true;
            }
        }

        protected virtual void OnDeselected(eTreeAction action)
        {
        }

        internal virtual void OnDisplayChanged()
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            if ((treeControl != null) && !treeControl.SuspendPaint)
            {
                if (this.SizeChanged)
                {
                    if (!treeControl.IsRepositioningControls)
                    {
                        treeControl.RecalcLayout();
                    }
                    else
                    {
                        treeControl.SetPendingLayout();
                    }
                }
                treeControl.Invalidate(true);
            }
        }

        protected virtual void OnExpandChanging(bool expanded, eTreeAction action)
        {
        }

        internal void OnImageChanged()
        {
            if (!this.m_SizeChanged)
            {
                if (this.Parent != null)
                {
                    this.Parent.OnChildNodesSizeChanged();
                }
                else
                {
                    this.SizeChanged = true;
                }
                this.OnDisplayChanged();
            }
        }

        protected virtual void OnKeyboardCopy(KeyEventArgs args)
        {
        }

        protected virtual void OnKeyboardPaste(KeyEventArgs args)
        {
        }

        protected virtual void OnKeyDown(KeyEventArgs e)
        {
        }

        protected virtual void OnNodeDoubleClick(EventArgs e)
        {
            if (this.NodeDoubleClick != null)
            {
                this.NodeDoubleClick(this, e);
            }
        }

        internal void OnNodesCleared()
        {
            this.SizeChanged = true;
        }

        protected virtual void OnParentChanged()
        {
        }

        internal void OnParentExpandedChanged(bool expanded)
        {
            foreach (Cell cell in this.Cells)
            {
                cell.OnParentExpandedChanged(expanded);
            }
            foreach (Node node in this.Nodes)
            {
                node.OnParentExpandedChanged(expanded);
            }
        }

        protected virtual void OnSelected(eTreeAction action)
        {
        }

        private void OnSizeChanged()
        {
            if (this.m_SizeChanged)
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                if ((treeControl != null) && !treeControl.IsUpdateSuspended)
                {
                    treeControl.SetPendingLayout();
                    treeControl.Invalidate();
                }
            }
        }

        internal void OnVisibleChanged()
        {
            foreach (Cell cell in this.Cells)
            {
                cell.OnVisibleChanged();
            }
            foreach (Node node in this.Nodes)
            {
                node.OnVisibleChanged();
            }
        }

        public void RaiseClick()
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            TreeNodeMouseEventArgs e = new TreeNodeMouseEventArgs(this, MouseButtons.None, 0, 0, 0, 0);
            if (treeControl == null)
            {
                this.InvokeNodeClick(this, e);
            }
            else
            {
                treeControl.InternalInvokeNodeClick(e);
            }
        }

        public void Remove()
        {
            if (this.Parent != null)
            {
                this.Parent.Nodes.Remove(this);
            }
            else if ((this.TreeControl != null) && this.TreeControl.Nodes.Contains(this))
            {
                this.TreeControl.Nodes.Remove(this);
            }
        }

        public void Remove(eTreeAction source)
        {
            if (this.Parent != null)
            {
                this.Parent.Nodes.Remove(this, source);
            }
            else if ((this.TreeControl != null) && this.TreeControl.Nodes.Contains(this))
            {
                this.TreeControl.Nodes.Remove(this, source);
            }
        }

        internal void RemoveHostedControls(bool enumChildren)
        {
            foreach (Cell cell in this.m_Cells)
            {
                if ((cell.HostedControl != null) && (cell.HostedControl.Parent is FastReport.DevComponents.AdvTree.AdvTree))
                {
                    cell.RemoveHostedControlFromTree();
                }
            }
            if (enumChildren && (this.m_Nodes != null))
            {
                foreach (Node node in this.m_Nodes)
                {
                    node.RemoveHostedControls(true);
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetImage()
        {
            TypeDescriptor.GetProperties(this)["Image"].SetValue(this, null);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetImageDisabled()
        {
            TypeDescriptor.GetProperties(this)["ImageDisabled"].SetValue(this, null);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetImageExpanded()
        {
            TypeDescriptor.GetProperties(this)["ImageExpanded"].SetValue(this, null);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetImageMouseOver()
        {
            TypeDescriptor.GetProperties(this)["ImageMouseOver"].SetValue(this, null);
        }

        internal void SelectFirstCell(eTreeAction actionSource)
        {
            foreach (Cell cell in this.m_Cells)
            {
                if (cell.CanSelect)
                {
                    this.SetSelectedCell(cell, actionSource);
                    break;
                }
            }
        }

        internal void SetBounds(Rectangle r)
        {
            this.m_BoundsRelative = r;
        }

        internal void SetCellsBounds(Rectangle r)
        {
            this.m_CellsBounds = r;
        }

        public void SetChecked(bool value, eTreeAction actionSource)
        {
            this.SetChecked(value ? System.Windows.Forms.CheckState.Checked : System.Windows.Forms.CheckState.Unchecked, actionSource);
        }

        public void SetChecked(System.Windows.Forms.CheckState value, eTreeAction actionSource)
        {
            this.m_Cells[0].SetChecked(value, actionSource);
        }

        internal void SetContentBounds(Rectangle r)
        {
            this.m_ContentBounds = r;
        }

        internal void SetEditing(bool b)
        {
            this.m_Editing = b;
        }

        private void SetExpanded(bool e, eTreeAction action)
        {
            if (e != this.m_Expanded)
            {
                INodeNotify iNodeNotify = this.GetINodeNotify();
                if (iNodeNotify != null)
                {
                    AdvTreeNodeCancelEventArgs args = new AdvTreeNodeCancelEventArgs(action, this);
                    if (e)
                    {
                        iNodeNotify.OnBeforeExpand(args);
                    }
                    else
                    {
                        iNodeNotify.OnBeforeCollapse(args);
                    }
                    if (args.Cancel)
                    {
                        return;
                    }
                }
                this.OnExpandChanging(e, action);
                this.m_Expanded = e;
                if (iNodeNotify != null)
                {
                    iNodeNotify.ExpandedChanged(this);
                }
                if (iNodeNotify != null)
                {
                    AdvTreeNodeEventArgs args2 = new AdvTreeNodeEventArgs(action, this);
                    if (e)
                    {
                        iNodeNotify.OnAfterExpand(args2);
                    }
                    else
                    {
                        iNodeNotify.OnAfterCollapse(args2);
                    }
                }
                foreach (Node node in this.Nodes)
                {
                    node.OnParentExpandedChanged(this.m_Expanded);
                }
                this.SizeChanged = true;
                this.OnDisplayChanged();
            }
        }

        internal void SetExpandPartRectangle(Rectangle r)
        {
            this.m_ExpandPartRectangle = r;
        }

        internal void SetParent(Node parent)
        {
            if (parent == null)
            {
                this.RemoveHostedControls(true);
            }
            if (!ReferenceEquals(this.m_Parent, parent))
            {
                this.m_Parent = parent;
                foreach (Cell cell in this.m_Cells)
                {
                    if (cell.HostedControl != null)
                    {
                        cell.AddHostedControlToTree();
                    }
                }
                this.OnParentChanged();
            }
        }

        public void SetSelectedCell(Cell value, eTreeAction actionSource)
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
            if (!this.IsSelected && ((value != null) && (treeControl != null)))
            {
                treeControl.SelectedNode = this;
            }
            Cell objB = null;
            Cell cell2 = null;
            foreach (Cell cell3 in this.m_Cells)
            {
                if (cell3.IsSelected)
                {
                    objB = cell3;
                }
                if (!ReferenceEquals(cell3, value) || !cell3.CanSelect)
                {
                    cell3.SetSelected(false, actionSource);
                }
                else
                {
                    cell2 = cell3;
                    cell3.SetSelected(true, actionSource);
                }
            }
            if (treeControl != null)
            {
                treeControl.InvalidateNode(this);
                if ((value == null) || ((objB != null) && !ReferenceEquals(value, objB)))
                {
                    treeControl.InvokeCellUnselected(new AdvTreeCellEventArgs(actionSource, objB));
                }
                if ((cell2 != null) && !ReferenceEquals(objB, cell2))
                {
                    treeControl.InvokeCellSelected(new AdvTreeCellEventArgs(actionSource, cell2));
                }
            }
        }

        public void Toggle()
        {
            if (this.Expanded)
            {
                this.Collapse();
            }
            else
            {
                this.Expand();
            }
        }

        public void Toggle(eTreeAction action)
        {
            if (this.Expanded)
            {
                this.Collapse(action);
            }
            else
            {
                this.Expand(action);
            }
        }

        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            int count = this.Cells.Count;
            for (int i = 0; i < count; i++)
            {
                builder.Append(this.Cells[i].Text);
                if ((i + 1) < count)
                {
                    builder.Append(", ");
                }
            }
            return builder.ToString();
        }

        [Browsable(false)]
        public bool HasChildNodes =>
            (this.m_Nodes != null) && (this.m_Nodes.Count > 0);

        [Editor("FastReport.DevComponents.AdvTree.Design.NodeContextMenuTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue((string) null), Description("Indicates the context menu assigned to this node."), Browsable(true)]
        public object ContextMenu
        {
            get => 
                this.m_ContextMenu;
            set => 
                this.m_ContextMenu = value;
        }

        [Browsable(false)]
        public bool HasHostedControls
        {
            get
            {
                bool flag;
                using (IEnumerator enumerator = this.m_Cells.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            Cell current = (Cell) enumerator.Current;
                            if (current.HostedControl == null)
                            {
                                continue;
                            }
                            flag = true;
                        }
                        else
                        {
                            return false;
                        }
                        break;
                    }
                }
                return flag;
            }
        }

        [Category("Style"), Description("Indicates render mode used to render the node."), Browsable(false), DefaultValue((string) null)]
        internal TreeRenderer NodeRenderer
        {
            get => 
                this.m_NodeRenderer;
            set
            {
                this.m_NodeRenderer = value;
                this.OnDisplayChanged();
            }
        }

        [DefaultValue(0), Browsable(true), Description("Indicates render mode used to render the node."), Category("Style")]
        internal eNodeRenderMode RenderMode
        {
            get => 
                this.m_RenderMode;
            set
            {
                this.m_RenderMode = value;
                this.OnDisplayChanged();
            }
        }

        [DefaultValue(false), Description("Indicates whether node is expanded."), DevCoSerialize, Category("Node State"), Browsable(true)]
        public bool Expanded
        {
            get => 
                this.m_Expanded;
            set
            {
                if (value)
                {
                    this.Expand();
                }
                else
                {
                    this.Collapse();
                }
            }
        }

        [DevCoSerialize, Category("Design"), Description("Indicates the name used to identify node."), Browsable(false)]
        public string Name
        {
            get
            {
                if (this.Site != null)
                {
                    this.m_Name = this.Site.Name;
                }
                return this.m_Name;
            }
            set
            {
                if (this.Site != null)
                {
                    this.Site.Name = value;
                }
                if (value == null)
                {
                    this.m_Name = "";
                }
                else
                {
                    this.m_Name = value;
                }
            }
        }

        [Description("Indicates whether node can be dragged and dropped."), DefaultValue(true), DevCoSerialize, Category("Behavior"), Browsable(true)]
        public bool DragDropEnabled
        {
            get => 
                this.m_DragDropEnabled;
            set => 
                this.m_DragDropEnabled = value;
        }

        [Description("Indicates whether the expand button is always visible regardless of whether node contains child nodes or not."), Browsable(true), DevCoSerialize, DefaultValue(0), Category("Appearance")]
        public eNodeExpandVisibility ExpandVisibility
        {
            get => 
                this.m_ExpandVisibility;
            set
            {
                this.m_ExpandVisibility = value;
                this.SizeChanged = true;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool SizeChanged
        {
            get => 
                this.m_SizeChanged;
            set
            {
                this.m_SizeChanged = value;
                this.OnSizeChanged();
            }
        }

        [Browsable(false)]
        internal Rectangle BoundsRelative =>
            this.m_BoundsRelative;

        [Browsable(false)]
        public Rectangle Bounds
        {
            get
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                return ((treeControl == null) ? Rectangle.Empty : NodeDisplay.GetNodeRectangle(eNodeRectanglePart.NodeContentBounds, this, treeControl.NodeDisplay.Offset));
            }
        }

        internal Rectangle ContentBounds =>
            this.m_ContentBounds;

        [Browsable(false)]
        internal Rectangle CellsBoundsRelative =>
            this.m_CellsBounds;

        [Browsable(false)]
        public Rectangle CellsBounds
        {
            get
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                return ((treeControl == null) ? Rectangle.Empty : NodeDisplay.GetNodeRectangle(eNodeRectanglePart.CellsBounds, this, treeControl.NodeDisplay.Offset));
            }
        }

        internal Rectangle ChildNodesBounds
        {
            get => 
                this.m_ChildNodesBounds;
            set => 
                this.m_ChildNodesBounds = value;
        }

        [Browsable(false)]
        internal Rectangle ExpandPartRectangleRelative =>
            this.m_ExpandPartRectangle;

        [Browsable(false)]
        public Rectangle ExpandPartRectangle
        {
            get
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                return ((treeControl == null) ? Rectangle.Empty : NodeDisplay.GetNodeRectangle(eNodeRectanglePart.ExpandBounds, this, treeControl.NodeDisplay.Offset));
            }
        }

        [Browsable(false)]
        internal Rectangle CommandBounds
        {
            get
            {
                if (!this.m_CommandBoundsRelative.IsEmpty)
                {
                    FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                    if (treeControl != null)
                    {
                        return NodeDisplay.GetNodeRectangle(eNodeRectanglePart.CommandBounds, this, treeControl.NodeDisplay.Offset);
                    }
                }
                return Rectangle.Empty;
            }
        }

        internal Rectangle CommandBoundsRelative
        {
            get => 
                this.m_CommandBoundsRelative;
            set => 
                this.m_CommandBoundsRelative = value;
        }

        [Description("Indicates whether the tree node is in a checked state."), Browsable(true), DefaultValue(false), Category("Appearance"), DevCoSerialize]
        public bool Checked
        {
            get => 
                this.m_Cells[0].Checked;
            set => 
                this.m_Cells[0].Checked = value;
        }

        [Browsable(true), DevCoSerialize, Category("Check-box Properties"), DefaultValue(8), Description("Indicates checkbox alignment in relation to the text displayed by cell.")]
        public eCellPartAlignment CheckBoxAlignment
        {
            get => 
                this.m_Cells[0].CheckBoxAlignment;
            set => 
                this.m_Cells[0].CheckBoxAlignment = value;
        }

        [Description("Indicates whether check box is visible inside the cell."), DefaultValue(false), Browsable(true), Category("Check-box Properties"), DevCoSerialize]
        public bool CheckBoxVisible
        {
            get => 
                this.m_Cells[0].CheckBoxVisible;
            set => 
                this.m_Cells[0].CheckBoxVisible = value;
        }

        [Description("Indicates appearance style of the item. Default value is CheckBox. Item can also assume the style of radio-button."), Browsable(true), DefaultValue(0), Category("Check-box Properties")]
        public eCheckBoxStyle CheckBoxStyle
        {
            get => 
                this.m_Cells[0].CheckBoxStyle;
            set => 
                this.m_Cells[0].CheckBoxStyle = value;
        }

        [Browsable(true), Description("Indicates whether the CheckBox will allow three check states rather than two."), Category("Check-box Properties"), DefaultValue(false)]
        public bool CheckBoxThreeState
        {
            get => 
                this.m_Cells[0].CheckBoxThreeState;
            set => 
                this.m_Cells[0].CheckBoxThreeState = value;
        }

        [Category("Check-box Properties"), RefreshProperties(RefreshProperties.All), Browsable(true), Description("Specifies the state of a control, such as a check box, that can be checked, unchecked, or set to an indeterminate state"), DefaultValue(0)]
        public System.Windows.Forms.CheckState CheckState
        {
            get => 
                this.m_Cells[0].CheckState;
            set => 
                this.m_Cells[0].CheckState = value;
        }

        [Description("Indicates whether first cell content is editable when cell editing is enabled on tree control."), DefaultValue(true), Category("Behavior")]
        public bool Editable
        {
            get => 
                this.m_Cells[0].Editable;
            set => 
                this.m_Cells[0].Editable = value;
        }

        [Browsable(false)]
        public string FullPath =>
            (this.TreeControl != null) ? NodeOperations.GetFullPath(this, this.TreeControl.PathSeparator) : "";

        [Browsable(false)]
        public int Index =>
            NodeOperations.GetNodeIndex(this);

        [Browsable(false)]
        public bool IsEditing =>
            this.m_Editing;

        [Browsable(false)]
        public bool IsMouseDown
        {
            get
            {
                bool flag;
                using (IEnumerator enumerator = this.Cells.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            Cell current = (Cell) enumerator.Current;
                            if (!current.IsMouseDown)
                            {
                                continue;
                            }
                            flag = true;
                        }
                        else
                        {
                            return false;
                        }
                        break;
                    }
                }
                return flag;
            }
        }

        [Browsable(false)]
        public bool IsMouseOver
        {
            get
            {
                bool flag;
                using (IEnumerator enumerator = this.Cells.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            Cell current = (Cell) enumerator.Current;
                            if (!current.IsMouseOver)
                            {
                                continue;
                            }
                            flag = true;
                        }
                        else
                        {
                            return false;
                        }
                        break;
                    }
                }
                return flag;
            }
        }

        [Browsable(false)]
        public bool IsSelected
        {
            get => 
                this._IsSelected;
            internal set => 
                this._IsSelected = value;
        }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether node can be selected by user by clicking it with the mouse or using keyboard.")]
        public bool Selectable
        {
            get => 
                this._Selectable;
            set => 
                this._Selectable = value;
        }

        [Browsable(false)]
        public bool CanSelect =>
            (this.Enabled & this.Visible) & this.Selectable;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Cell SelectedCell
        {
            get => 
                !this.IsSelected ? null : this.GetSelectedCell();
            set => 
                this.SetSelectedCell(value, eTreeAction.Code);
        }

        [Browsable(false)]
        public bool IsVisible =>
            NodeOperations.GetIsNodeVisible(this);

        [Browsable(false)]
        public bool IsDisplayed =>
            NodeOperations.GetIsNodeDisplayed(this);

        [Browsable(false)]
        public Node LastNode =>
            NodeOperations.GetLastNode(this);

        [Browsable(false)]
        public Node NextNode =>
            NodeOperations.GetNextNode(this);

        [Browsable(false)]
        public Node NextVisibleNode =>
            NodeOperations.GetNextVisibleNode(this);

        [Browsable(false)]
        public int Level
        {
            get
            {
                int num = 0;
                for (Node node = this.Parent; node != null; node = node.Parent)
                {
                    num++;
                }
                return num;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Nodes")]
        public NodeCollection Nodes
        {
            get
            {
                if (this.m_Nodes == null)
                {
                    this.m_Nodes = new NodeCollection();
                    this.m_Nodes.SetParentNode(this);
                }
                return this.m_Nodes;
            }
        }

        [Browsable(false)]
        public bool AnyVisibleNodes =>
            NodeOperations.GetAnyVisibleNodes(this);

        [Browsable(false)]
        public Node Parent =>
            this.m_Parent;

        [Browsable(false)]
        public Node PrevNode =>
            NodeOperations.GetPreviousNode(this);

        [Browsable(false)]
        public Node PrevVisibleNode =>
            NodeOperations.GetPreviousVisibleNode(this);

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue((string) null), Category("Data"), Description("Indicates text that contains data about the tree node.")]
        public object Tag
        {
            get => 
                this.m_Cells[0].Tag;
            set => 
                this.m_Cells[0].Tag = value;
        }

        [Browsable(true), DevCoSerialize, DefaultValue(""), Category("Data"), Description("Indicates text that contains data about the tree node.")]
        public string TagString
        {
            get => 
                this.m_Cells[0].TagString;
            set => 
                this.m_Cells[0].TagString = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BindingIndex
        {
            get => 
                this._BindingIndex;
            set => 
                this._BindingIndex = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue((string) null), Category("Data"), Description("Indicates text that contains data about the tree node.")]
        public object DataKey
        {
            get => 
                this.m_DataKey;
            set => 
                this.m_DataKey = value;
        }

        [Description("Indicates text that contains data about the tree node."), Browsable(true), DevCoSerialize, DefaultValue(""), Category("Data")]
        public string DataKeyString
        {
            get => 
                (this.m_DataKey != null) ? this.m_DataKey.ToString() : "";
            set => 
                this.m_DataKey = value;
        }

        [Browsable(true), Description("Indicates format that is applied to the value of Text property for display purposes."), DefaultValue(""), Category("Appearance")]
        public string TextDisplayFormat
        {
            get => 
                this.Cells[0].TextDisplayFormat;
            set => 
                this.Cells[0].TextDisplayFormat = value;
        }

        [DefaultValue(""), Category("Appearance"), Localizable(true), DevCoSerialize, Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true), Description("Indicates text displayed in the tree node.")]
        public string Text
        {
            get => 
                this.Cells[0].Text;
            set => 
                this.Cells[0].Text = value;
        }

        [DefaultValue((string) null), Description("Indicates control hosted inside of the cell."), Browsable(true), Category("Appearance")]
        public Control HostedControl
        {
            get => 
                this.Cells[0].HostedControl;
            set => 
                this.Cells[0].HostedControl = value;
        }

        [Editor("FastReport.DevComponents.AdvTree.Design.HostedItemTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance"), DefaultValue((string) null), Description("Indicates item hosted inside of the cell. Only items that do not generate popups are supported. Note that cell can only host either HostedItem or HostedControl but not both.")]
        public BaseItem HostedItem
        {
            get => 
                this.Cells[0].HostedItem;
            set => 
                this.Cells[0].HostedItem = value;
        }

        [Browsable(false)]
        public FastReport.DevComponents.AdvTree.AdvTree TreeControl =>
            this.GetTreeControl();

        [Browsable(true), Description("Indicates layout of the cells inside the node."), DevCoSerialize, DefaultValue(0), Category("Cells")]
        public eCellLayout CellLayout
        {
            get => 
                this.m_CellLayout;
            set
            {
                this.m_CellLayout = value;
                this.SizeChanged = true;
            }
        }

        [DefaultValue(1), Description("Indicates cell alignment when CellLayout=Vertical. Default value is center which means that cells are center aligned."), Category("Cells")]
        public FastReport.DevComponents.AdvTree.eHorizontalAlign VerticalCellLayoutAlignment
        {
            get => 
                this._VerticalCellLayoutAlignment;
            set
            {
                this._VerticalCellLayoutAlignment = value;
                this.SizeChanged = true;
            }
        }

        [Description("Indicates the layout of the cell parts like check box, image and text."), DevCoSerialize, Browsable(true), DefaultValue(0), Category("Cells")]
        public eCellPartLayout CellPartLayout
        {
            get => 
                this.m_Cells[0].Layout;
            set
            {
                if (this.m_Cells[0].Layout != value)
                {
                    this.m_Cells[0].Layout = value;
                }
            }
        }

        [Browsable(true), DefaultValue(""), Category("Appearance"), Description("Indicates the text that is displayed when mouse hovers over the cell."), Localizable(true)]
        public string Tooltip
        {
            get => 
                this.m_Cells[0].Tooltip;
            set => 
                this.m_Cells[0].Tooltip = value;
        }

        [Browsable(true), Category("Cells"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Collection of Cells assigned to this node.")]
        public CellCollection Cells =>
            this.m_Cells;

        [Description("Indicates whether column header for child nodes if defined is visible."), DefaultValue(true), Category("Columns")]
        public bool NodesColumnsHeaderVisible
        {
            get => 
                this._NodesColumnsHeaderVisible;
            set
            {
                this._NodesColumnsHeaderVisible = value;
                this.SizeChanged = true;
                this.OnDisplayChanged();
            }
        }

        [Browsable(false)]
        public bool HasColumns =>
            (this.m_NodesColumns != null) && (this.m_NodesColumns.Count > 0);

        [Description("Defines the columns for the child nodes."), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Columns")]
        public FastReport.DevComponents.AdvTree.ColumnHeaderCollection NodesColumns
        {
            get
            {
                if (this.m_NodesColumns == null)
                {
                    this.m_NodesColumns = new FastReport.DevComponents.AdvTree.ColumnHeaderCollection();
                    this.m_NodesColumns.SetParentNode(this);
                }
                return this.m_NodesColumns;
            }
        }

        [Description("Indicates the style for the child nodes when node is expanded."), Browsable(true), DefaultValue((string) null), Category("Style"), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public ElementStyle StyleExpanded
        {
            get => 
                this.m_StyleExpanded;
            set
            {
                if (!ReferenceEquals(this.m_StyleExpanded, value))
                {
                    if (this.m_StyleExpanded != null)
                    {
                        this.m_StyleExpanded.StyleChanged -= new EventHandler(this.ElementStyleChanged);
                    }
                    if (value != null)
                    {
                        value.StyleChanged += new EventHandler(this.ElementStyleChanged);
                    }
                    this.m_StyleExpanded = value;
                    if (this.Expanded)
                    {
                        this.SizeChanged = true;
                    }
                }
            }
        }

        [DefaultValue(""), DevCoSerialize, Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public string StyleExpandedName
        {
            get => 
                (this.m_StyleExpanded == null) ? "" : this.m_StyleExpanded.Name;
            set
            {
                if (value.Length == 0)
                {
                    TypeDescriptor.GetProperties(this)["StyleExpanded"].SetValue(this, null);
                }
                else
                {
                    FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                    if (treeControl != null)
                    {
                        TypeDescriptor.GetProperties(this)["StyleExpanded"].SetValue(this, treeControl.Styles[value]);
                    }
                }
            }
        }

        [Description("Indicates the style for the nodes when node is selected."), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true), DefaultValue((string) null), Category("Style")]
        public ElementStyle StyleSelected
        {
            get => 
                this.m_StyleSelected;
            set
            {
                if (!ReferenceEquals(this.m_StyleSelected, value))
                {
                    if (this.m_StyleSelected != null)
                    {
                        this.m_StyleSelected.StyleChanged -= new EventHandler(this.ElementStyleChanged);
                    }
                    if (value != null)
                    {
                        value.StyleChanged += new EventHandler(this.ElementStyleChanged);
                    }
                    this.m_StyleSelected = value;
                    if (this.IsSelected)
                    {
                        this.SizeChanged = true;
                    }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoSerialize, EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DefaultValue("")]
        public string StyleSelectedName
        {
            get => 
                (this.m_StyleSelected == null) ? "" : this.m_StyleSelected.Name;
            set
            {
                if (value.Length == 0)
                {
                    TypeDescriptor.GetProperties(this)["StyleSelected"].SetValue(this, null);
                }
                else
                {
                    FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                    if (treeControl != null)
                    {
                        TypeDescriptor.GetProperties(this)["StyleSelected"].SetValue(this, treeControl.Styles[value]);
                    }
                }
            }
        }

        [Browsable(true), Category("Style"), Description("Indicates the style for the nodes when node is selected."), DefaultValue((string) null), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public ElementStyle StyleMouseOver
        {
            get => 
                this.m_StyleMouseOver;
            set
            {
                if (!ReferenceEquals(this.m_StyleMouseOver, value))
                {
                    if (this.m_StyleMouseOver != null)
                    {
                        this.m_StyleMouseOver.StyleChanged -= new EventHandler(this.ElementStyleChanged);
                    }
                    if (value != null)
                    {
                        value.StyleChanged += new EventHandler(this.ElementStyleChanged);
                    }
                    this.m_StyleMouseOver = value;
                }
            }
        }

        [DevCoSerialize, EditorBrowsable(EditorBrowsableState.Never), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DefaultValue("")]
        public string StyleMouseOverName
        {
            get => 
                (this.m_StyleMouseOver == null) ? "" : this.m_StyleMouseOver.Name;
            set
            {
                if (value.Length == 0)
                {
                    TypeDescriptor.GetProperties(this)["StyleMouseOver"].SetValue(this, null);
                }
                else
                {
                    FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                    if (treeControl != null)
                    {
                        TypeDescriptor.GetProperties(this)["StyleMouseOver"].SetValue(this, treeControl.Styles[value]);
                    }
                }
            }
        }

        [Description("Indicates the node style."), Editor("FastReport.DevComponents.AdvTree.Design.ElementStyleTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true), DefaultValue((string) null), Category("Style")]
        public ElementStyle Style
        {
            get => 
                this.m_Style;
            set
            {
                if (!ReferenceEquals(this.m_Style, value))
                {
                    if (this.m_Style != null)
                    {
                        this.m_Style.StyleChanged -= new EventHandler(this.ElementStyleChanged);
                    }
                    if (value != null)
                    {
                        value.StyleChanged += new EventHandler(this.ElementStyleChanged);
                    }
                    this.m_Style = value;
                    this.SizeChanged = true;
                    this.Invalidate();
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DefaultValue(""), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoSerialize]
        public string StyleName
        {
            get => 
                (this.m_Style == null) ? "" : this.m_Style.Name;
            set
            {
                if (value.Length == 0)
                {
                    TypeDescriptor.GetProperties(this)["Style"].SetValue(this, null);
                }
                else
                {
                    FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                    if (treeControl != null)
                    {
                        TypeDescriptor.GetProperties(this)["Style"].SetValue(this, treeControl.Styles[value]);
                    }
                }
            }
        }

        internal eMouseOverNodePart MouseOverNodePart
        {
            get => 
                this.m_MouseOverNodePart;
            set => 
                this.m_MouseOverNodePart = value;
        }

        [Browsable(false), DefaultValue(0), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        internal int Offset
        {
            get => 
                this.m_Offset;
            set
            {
                this.m_Offset = value;
                this.SizeChanged = true;
            }
        }

        [DevCoSerialize, Browsable(true), Category("Image Properties"), DefaultValue(8), Description("Gets or sets the image alignment in relation to the text displayed by cell.")]
        public eCellPartAlignment ImageAlignment
        {
            get => 
                this.m_Cells[0].ImageAlignment;
            set
            {
                if (this.m_Cells[0].ImageAlignment != value)
                {
                    this.m_Cells[0].ImageAlignment = value;
                }
            }
        }

        [DefaultValue(true), Browsable(true), Category("Behavior"), Description("Gets or sets whether node is enabled."), DevCoSerialize]
        public bool Enabled
        {
            get => 
                this._Enabled;
            set
            {
                this._Enabled = value;
                foreach (Cell cell in this.m_Cells)
                {
                    cell.Enabled = this._Enabled;
                }
            }
        }

        [Browsable(true), Category("Images"), Description("Indicates image displayed when the tree node is disabled."), DefaultValue((string) null), DevCoSerialize]
        public System.Drawing.Image ImageDisabled
        {
            get => 
                this.m_Cells[0].Images.ImageDisabled;
            set
            {
                this.SizeChanged = true;
                this.m_Cells[0].Images.ImageDisabled = value;
            }
        }

        [Browsable(true), DefaultValue(-1), DevCoSerialize, Description("Indicates the image-list index value of the disabled image"), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter)), Category("Images")]
        public int ImageDisabledIndex
        {
            get => 
                this.Cells[0].Images.ImageDisabledIndex;
            set
            {
                this.SizeChanged = true;
                this.Cells[0].Images.ImageDisabledIndex = value;
            }
        }

        [DevCoSerialize, Browsable(true), Category("Images"), Description("Indicates image displayed when the tree node is in the unselected state."), DefaultValue((string) null)]
        public System.Drawing.Image Image
        {
            get => 
                this.m_Cells[0].Images.Image;
            set
            {
                this.SizeChanged = true;
                this.m_Cells[0].Images.Image = value;
            }
        }

        [Browsable(true), DevCoSerialize, Category("Images"), Description("Indicates the image-list key value of the default image that is displayed by the tree nodes."), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter)), DefaultValue("")]
        public string ImageKey
        {
            get => 
                this.Cells[0].Images.ImageKey;
            set
            {
                this.SizeChanged = true;
                this.Cells[0].Images.ImageKey = value;
            }
        }

        [Category("Images"), Browsable(true), DefaultValue(-1), Description("Indicates the image-list index value of the default image that is displayed by the tree nodes."), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter)), DevCoSerialize]
        public int ImageIndex
        {
            get => 
                this.Cells[0].Images.ImageIndex;
            set
            {
                this.SizeChanged = true;
                this.Cells[0].Images.ImageIndex = value;
            }
        }

        [Browsable(true), DevCoSerialize, Category("Images"), Description("Indicates the image displayed when mouse is over the tree node."), DefaultValue((string) null)]
        public System.Drawing.Image ImageMouseOver
        {
            get => 
                this.Cells[0].Images.ImageMouseOver;
            set
            {
                this.Cells[0].Images.ImageMouseOver = value;
                this.SizeChanged = true;
            }
        }

        [Category("Images"), Browsable(true), Description("Indicates the image-list index value of the image that is displayed by the tree nodes when mouse is over the node."), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter)), DefaultValue(-1), DevCoSerialize]
        public int ImageMouseOverIndex
        {
            get => 
                this.Cells[0].Images.ImageMouseOverIndex;
            set
            {
                this.SizeChanged = true;
                this.Cells[0].Images.ImageMouseOverIndex = value;
            }
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter(typeof(ImageIndexConverter)), Category("Images"), Description("Indicates the image-list key value of the image that is displayed by the tree nodes when mouse is over the node."), DevCoSerialize, Browsable(true), DefaultValue("")]
        public string ImageMouseOverKey
        {
            get => 
                this.Cells[0].Images.ImageMouseOverKey;
            set
            {
                this.SizeChanged = true;
                this.Cells[0].Images.ImageMouseOverKey = value;
            }
        }

        [Browsable(true), Description("Indicates the image displayed when node is expanded."), Category("Images"), DevCoSerialize, DefaultValue((string) null)]
        public System.Drawing.Image ImageExpanded
        {
            get => 
                this.Cells[0].Images.ImageExpanded;
            set
            {
                this.Cells[0].Images.ImageExpanded = value;
                this.SizeChanged = true;
            }
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DevCoSerialize, Browsable(true), Category("Images"), Description("Indicates the image-list index value of the image that is displayed by the tree nodes when node is expanded."), TypeConverter(typeof(ImageIndexConverter)), DefaultValue(-1)]
        public int ImageExpandedIndex
        {
            get => 
                this.Cells[0].Images.ImageExpandedIndex;
            set
            {
                this.SizeChanged = true;
                this.Cells[0].Images.ImageExpandedIndex = value;
            }
        }

        [Category("Images"), Browsable(true), DefaultValue(""), TypeConverter(typeof(ImageIndexConverter)), Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the image-list key value of the image that is displayed by the tree nodes when node is expanded."), DevCoSerialize]
        public string ImageExpandedKey
        {
            get => 
                this.Cells[0].Images.ImageExpandedKey;
            set
            {
                this.SizeChanged = true;
                this.Cells[0].Images.ImageExpandedKey = value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public System.Windows.Forms.ImageList ImageList
        {
            get
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.TreeControl;
                return treeControl?.ImageList;
            }
        }

        [Description("Indicates the nested nodes connector."), Editor("FastReport.DevComponents.AdvTree.Design.NodeConnectorTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Connectors"), Browsable(false), DefaultValue((string) null), EditorBrowsable(EditorBrowsableState.Never)]
        public NodeConnector ParentConnector
        {
            get => 
                this.m_ParentConnector;
            set
            {
                if (!ReferenceEquals(this.m_ParentConnector, value))
                {
                    if (this.m_ParentConnector != null)
                    {
                        this.m_ParentConnector.AppearanceChanged -= new EventHandler(this.ConnectorAppearanceChanged);
                    }
                    if (value != null)
                    {
                        value.AppearanceChanged += new EventHandler(this.ConnectorAppearanceChanged);
                    }
                    this.m_ParentConnector = value;
                    this.OnDisplayChanged();
                }
            }
        }

        [Browsable(true), DefaultValue(true), Description("Indicated whether node is visible"), DevCoSerialize, Category("Behavior")]
        public bool Visible
        {
            get => 
                this.m_Visible;
            set
            {
                this.m_Visible = value;
                this.OnVisibleChanged();
                this.SizeChanged = true;
            }
        }

        [Description("Indicates visibility of command button."), DefaultValue(false), Browsable(true), Category("Command Button"), DevCoSerialize]
        internal bool CommandButton
        {
            get => 
                this.m_CommandButton;
            set
            {
                this.m_CommandButton = value;
                this.OnDisplayChanged();
            }
        }

        internal bool SelectedConnectorMarker
        {
            get => 
                this.m_SelectedConnectorMarker;
            set => 
                this.m_SelectedConnectorMarker = value;
        }

        [Browsable(false)]
        public bool IsDragNode
        {
            get => 
                this._IsDragNode;
            internal set
            {
                if (this._IsDragNode != value)
                {
                    this._IsDragNode = value;
                    if (this.m_Nodes != null)
                    {
                        foreach (Node node in this.Nodes)
                        {
                            node.IsDragNode = value;
                        }
                    }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool IsSelectionVisible
        {
            get => 
                this._IsSelectionVisible;
            set
            {
                if (this._IsSelectionVisible != value)
                {
                    this._IsSelectionVisible = value;
                    this.Invalidate();
                }
            }
        }

        [Category("Appearance"), DefaultValue(0), Description("additional indent for the child nodes that is added to the AdvTree.Indent value when performing child node layout")]
        public int NodesIndent
        {
            get => 
                this._NodesIndent;
            set
            {
                this._NodesIndent = value;
                this.InvalidateLayout(true);
            }
        }

        [Browsable(false), DefaultValue(true)]
        public virtual bool CellNavigationEnabled
        {
            get => 
                this._CellNavigationEnabled;
            set => 
                this._CellNavigationEnabled = value;
        }

        [Description("Indicates whether style background that is applied to the node is drawn across the width of the tree control instead of only behind the node content."), Category("Appearance"), DefaultValue(false)]
        public bool FullRowBackground
        {
            get => 
                this._FullRowBackground;
            set
            {
                if (this._FullRowBackground != value)
                {
                    this._FullRowBackground = value;
                    this.SizeChanged = true;
                    this.Invalidate();
                }
            }
        }

        internal int ColumnHeaderHeight
        {
            get => 
                this.m_ColumnHeaderHeight;
            set => 
                this.m_ColumnHeaderHeight = value;
        }

        internal bool FireHoverEvent =>
            (this.NodeMouseHover != null) || this.CellsHaveHostedItemOrTooltip;

        private bool CellsHaveHostedItemOrTooltip
        {
            get
            {
                bool flag;
                using (IEnumerator enumerator = this.m_Cells.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            Cell current = (Cell) enumerator.Current;
                            if ((current.HostedItem == null) && string.IsNullOrEmpty(current.Tooltip))
                            {
                                continue;
                            }
                            flag = true;
                        }
                        else
                        {
                            return false;
                        }
                        break;
                    }
                }
                return flag;
            }
        }

        [Browsable(false)]
        public virtual System.Windows.Forms.AccessibleObject AccessibleObject =>
            this.CreateAccessibilityInstance();

        [Browsable(true), Category("Accessibility"), DefaultValue(""), Description("Gets or sets the default action description of the control for use by accessibility client applications.")]
        public virtual string AccessibleDefaultActionDescription
        {
            get => 
                this._AccessibleDefaultActionDescription;
            set => 
                this._AccessibleDefaultActionDescription = value;
        }

        [Description("Gets or sets the description of the control used by accessibility client applications."), DefaultValue(""), Browsable(true), Category("Accessibility")]
        public virtual string AccessibleDescription
        {
            get => 
                this._AccessibleDescription;
            set
            {
                if (this._AccessibleDescription != value)
                {
                    this._AccessibleDescription = value;
                    this.GenerateAccessibilityEvent(AccessibleEvents.DescriptionChange);
                }
            }
        }

        [DefaultValue(""), Browsable(true), Category("Accessibility"), Description("Gets or sets the name of the control used by accessibility client applications.")]
        public virtual string AccessibleName
        {
            get => 
                this._AccessibleName;
            set
            {
                if (this._AccessibleName != value)
                {
                    this._AccessibleName = value;
                    this.GenerateAccessibilityEvent(AccessibleEvents.NameChange);
                }
            }
        }

        [Browsable(true), Category("Accessibility"), Description("Gets or sets the accessible role of the item."), DefaultValue(0x24)]
        public virtual System.Windows.Forms.AccessibleRole AccessibleRole
        {
            get => 
                this._AccessibleRole;
            set => 
                this._AccessibleRole = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool IsAccessible
        {
            get => 
                this._IsAccessible;
            set => 
                this._IsAccessible = value;
        }
    }
}

