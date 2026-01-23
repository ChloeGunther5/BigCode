namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class NodeAccessibleObject : AccessibleObject
    {
        private Node _Owner;

        public NodeAccessibleObject(Node owner)
        {
            this._Owner = owner;
        }

        public override void DoDefaultAction()
        {
            if (this._Owner != null)
            {
                this._Owner.Toggle();
                base.DoDefaultAction();
            }
        }

        public override AccessibleObject GetChild(int iIndex) => 
            this._Owner?.Nodes[iIndex].AccessibleObject;

        public override int GetChildCount() => 
            ((this._Owner == null) || !this._Owner.HasChildNodes) ? 0 : this._Owner.Nodes.Count;

        private Node GetFirstVisible(NodeCollection col, int startIndex)
        {
            int count = col.Count;
            for (int i = startIndex; i < count; i++)
            {
                if (col[i].Visible)
                {
                    return col[i];
                }
            }
            return null;
        }

        private Node GetFirstVisibleReverse(NodeCollection col, int startIndex)
        {
            for (int i = startIndex; i >= 0; i--)
            {
                if (col[i].Visible)
                {
                    return col[i];
                }
            }
            return null;
        }

        public override AccessibleObject GetSelected() => 
            (this._Owner != null) ? (!this._Owner.IsSelected ? base.GetSelected() : this._Owner.AccessibleObject) : base.GetSelected();

        public override AccessibleObject HitTest(int x, int y)
        {
            if (this._Owner == null)
            {
                return base.HitTest(x, y);
            }
            Point p = new Point(x, y);
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this._Owner.TreeControl;
            if (treeControl == null)
            {
                return base.HitTest(x, y);
            }
            Node nodeAt = treeControl.GetNodeAt(treeControl.PointToClient(p));
            return ((nodeAt == null) ? base.HitTest(x, y) : nodeAt.AccessibleObject);
        }

        public override AccessibleObject Navigate(AccessibleNavigation navDir)
        {
            if (this._Owner == null)
            {
                return base.Navigate(navDir);
            }
            Node nextVisibleNode = null;
            if ((navDir == AccessibleNavigation.Down) || ((navDir == AccessibleNavigation.Right) || (navDir == AccessibleNavigation.Next)))
            {
                nextVisibleNode = NodeOperations.GetNextVisibleNode(this._Owner);
            }
            else if (navDir == AccessibleNavigation.FirstChild)
            {
                nextVisibleNode = this.GetFirstVisible(this._Owner.Nodes, 0);
            }
            else if (navDir == AccessibleNavigation.LastChild)
            {
                nextVisibleNode = this.GetFirstVisibleReverse(this._Owner.Nodes, this._Owner.Nodes.Count - 1);
            }
            else if ((navDir == AccessibleNavigation.Up) || ((navDir == AccessibleNavigation.Left) || (navDir == AccessibleNavigation.Previous)))
            {
                nextVisibleNode = NodeOperations.GetPreviousVisibleNode(this._Owner);
            }
            return ((nextVisibleNode == null) ? base.Navigate(navDir) : nextVisibleNode.AccessibleObject);
        }

        internal Node Owner =>
            this._Owner;

        public override string Name
        {
            get => 
                (this._Owner != null) ? ((this._Owner.AccessibleName == "") ? this._Owner.Text.Replace("&", "") : this._Owner.AccessibleName) : "";
            set => 
                this._Owner.AccessibleName = value;
        }

        public override string Description =>
            (this._Owner != null) ? ((this._Owner.AccessibleDescription == "") ? (this.Name + " Tree Node") : this._Owner.AccessibleDescription) : "";

        public override AccessibleRole Role =>
            ((this._Owner == null) || !this._Owner.IsAccessible) ? AccessibleRole.None : ((this._Owner.AccessibleRole == AccessibleRole.Default) ? AccessibleRole.OutlineItem : this._Owner.AccessibleRole);

        public override AccessibleStates State
        {
            get
            {
                if (this._Owner == null)
                {
                    return AccessibleStates.Unavailable;
                }
                AccessibleStates none = AccessibleStates.None;
                if (!this._Owner.IsAccessible)
                {
                    return AccessibleStates.Unavailable;
                }
                if (!this._Owner.Visible)
                {
                    none |= AccessibleStates.Invisible;
                }
                else
                {
                    if (this._Owner.IsSelected)
                    {
                        none = AccessibleStates.Selected;
                    }
                    none = !this._Owner.Expanded ? (none | AccessibleStates.Collapsed) : (none | AccessibleStates.Expanded);
                }
                return none;
            }
        }

        public override AccessibleObject Parent
        {
            get
            {
                if (this._Owner == null)
                {
                    return null;
                }
                if (this._Owner.Parent != null)
                {
                    return this._Owner.Parent.AccessibleObject;
                }
                Control treeControl = this._Owner.TreeControl;
                return treeControl?.AccessibilityObject;
            }
        }

        public override Rectangle Bounds
        {
            get
            {
                if (this._Owner == null)
                {
                    return Rectangle.Empty;
                }
                Control treeControl = this._Owner.TreeControl;
                return ((treeControl == null) ? this._Owner.Bounds : treeControl.RectangleToScreen(this._Owner.Bounds));
            }
        }

        public override string DefaultAction =>
            (this._Owner.AccessibleDefaultActionDescription == "") ? (!this._Owner.Expanded ? (((this._Owner.Nodes.Count > 0) || (this._Owner.ExpandVisibility == eNodeExpandVisibility.Visible)) ? "Expand" : "Press") : "Collapse") : this._Owner.AccessibleDefaultActionDescription;

        public override string KeyboardShortcut =>
            "";
    }
}

