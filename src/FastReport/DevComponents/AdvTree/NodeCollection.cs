namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Reflection;

    public class NodeCollection : CollectionBase
    {
        private Node m_ParentNode;
        private FastReport.DevComponents.AdvTree.AdvTree m_TreeControl;
        private eTreeAction m_SourceAction = eTreeAction.Code;
        private bool _PassiveCollection;

        public virtual int Add(Node node) => 
            this.Add(node, eTreeAction.Code);

        public virtual int Add(Node node, eTreeAction action)
        {
            this.m_SourceAction = action;
            return base.List.Add(node);
        }

        public virtual void AddRange(Node[] nodes)
        {
            foreach (Node node in nodes)
            {
                this.Add(node);
            }
        }

        public bool Contains(Node value) => 
            base.List.Contains(value);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void CopyTo(Node[] array)
        {
            base.List.CopyTo(array, 0);
        }

        public void CopyTo(Node[] array, int index)
        {
            base.List.CopyTo(array, index);
        }

        public Node[] Find(string name, bool searchAllChildren)
        {
            ArrayList listToPopulate = new ArrayList();
            NodeOperations.FindNodesByName(this, name, searchAllChildren, listToPopulate);
            Node[] array = new Node[listToPopulate.Count];
            if (listToPopulate.Count > 0)
            {
                listToPopulate.CopyTo(array);
            }
            return array;
        }

        private FastReport.DevComponents.AdvTree.AdvTree GetTreeControl() => 
            (this.m_TreeControl == null) ? this.m_ParentNode?.TreeControl : this.m_TreeControl;

        public int IndexOf(Node value) => 
            base.List.IndexOf(value);

        public virtual void Insert(int index, Node value)
        {
            base.List.Insert(index, value);
        }

        public virtual void Insert(int index, Node value, eTreeAction action)
        {
            this.m_SourceAction = action;
            base.List.Insert(index, value);
        }

        private void NodeInsertComplete(object value)
        {
            if (!this._PassiveCollection)
            {
                Node node = value as Node;
                if (this.m_ParentNode == null)
                {
                    if (node.Parent != null)
                    {
                        node.Remove();
                    }
                    else
                    {
                        node.InvokeOnParentChanged();
                    }
                    if ((this.m_TreeControl != null) && this.m_TreeControl.Columns.IsSorted)
                    {
                        this.m_TreeControl.PushSortRequest();
                    }
                }
                else
                {
                    if ((node.Parent != null) && !ReferenceEquals(node.Parent, this.m_ParentNode))
                    {
                        node.Remove();
                    }
                    node.SetParent(this.m_ParentNode);
                    if (this.m_ParentNode.NodesColumns.IsSorted)
                    {
                        FastReport.DevComponents.AdvTree.AdvTree tree = this.m_TreeControl;
                        tree ??= this.m_ParentNode.TreeControl;
                        if (tree != null)
                        {
                            tree.PushSortRequest(this.m_ParentNode);
                        }
                    }
                }
                node.internalTreeControl = this.m_TreeControl;
                if (this.m_ParentNode != null)
                {
                    this.m_ParentNode.OnChildNodeInserted(node);
                }
                else
                {
                    node.SizeChanged = true;
                }
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.GetTreeControl();
                if (treeControl != null)
                {
                    treeControl.InvokeAfterNodeInsert(this.m_SourceAction, value as Node, this.m_ParentNode);
                }
            }
            this.m_SourceAction = eTreeAction.Code;
        }

        private void NodeRemoveComplete(int index, object value)
        {
            if (!this._PassiveCollection)
            {
                Node node = value as Node;
                node.SetParent(null);
                node.internalTreeControl = null;
                if (this.m_ParentNode != null)
                {
                    this.m_ParentNode.OnChildNodeRemoved(node);
                }
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.GetTreeControl();
                if (treeControl != null)
                {
                    treeControl.NodeRemoved(this.m_SourceAction, value as Node, this.m_ParentNode, index);
                }
            }
        }

        protected override void OnClear()
        {
            if (!this._PassiveCollection)
            {
                foreach (Node node in base.List)
                {
                    node.SetParent(null);
                    node.internalTreeControl = null;
                }
            }
            base.OnClear();
        }

        protected override void OnClearComplete()
        {
            if ((this.m_TreeControl != null) && !this.PassiveCollection)
            {
                this.m_TreeControl.OnNodesCleared();
            }
            else if ((this.m_ParentNode != null) && !this.PassiveCollection)
            {
                this.m_ParentNode.OnNodesCleared();
            }
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.GetTreeControl();
            if (treeControl != null)
            {
                treeControl.ValidateSelectedNode();
            }
            base.OnClearComplete();
        }

        protected override void OnInsert(int index, object value)
        {
            if (!this._PassiveCollection)
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.GetTreeControl();
                if (treeControl != null)
                {
                    treeControl.InvokeBeforeNodeInsert(this.m_SourceAction, value as Node, this.m_ParentNode);
                }
            }
            base.OnInsert(index, value);
        }

        protected override void OnInsertComplete(int index, object value)
        {
            base.OnInsertComplete(index, value);
            this.NodeInsertComplete(value);
        }

        protected override void OnRemove(int index, object value)
        {
            if (!this._PassiveCollection)
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.GetTreeControl();
                if (treeControl != null)
                {
                    treeControl.InvokeBeforeNodeRemove(this.m_SourceAction, value as Node, this.m_ParentNode);
                }
            }
            base.OnRemove(index, value);
        }

        protected override void OnRemoveComplete(int index, object value)
        {
            base.OnRemoveComplete(index, value);
            this.NodeRemoveComplete(index, value);
        }

        protected override void OnSet(int index, object oldValue, object newValue)
        {
            if (!this._PassiveCollection)
            {
                FastReport.DevComponents.AdvTree.AdvTree treeControl = this.GetTreeControl();
                if (treeControl != null)
                {
                    treeControl.InvokeBeforeNodeRemove(this.m_SourceAction, oldValue as Node, this.m_ParentNode);
                }
                if (treeControl != null)
                {
                    treeControl.InvokeBeforeNodeInsert(this.m_SourceAction, newValue as Node, this.m_ParentNode);
                }
            }
            base.OnSet(index, oldValue, newValue);
        }

        protected override void OnSetComplete(int index, object oldValue, object newValue)
        {
            base.OnSetComplete(index, oldValue, newValue);
            this.NodeRemoveComplete(index, oldValue);
            this.NodeInsertComplete(newValue);
        }

        public virtual void Remove(Node value)
        {
            base.List.Remove(value);
        }

        public virtual void Remove(Node node, eTreeAction action)
        {
            this.m_SourceAction = action;
            base.List.Remove(node);
        }

        internal void SetParentNode(Node parent)
        {
            this.m_ParentNode = parent;
        }

        public virtual void Sort()
        {
            this.Sort(0, base.Count, Comparer.Default);
        }

        public virtual void Sort(IComparer comparer)
        {
            this.Sort(0, base.Count, comparer);
        }

        public virtual void Sort(int index, int count, IComparer comparer)
        {
            FastReport.DevComponents.AdvTree.AdvTree treeControl = this.GetTreeControl();
            if (!this._PassiveCollection && (treeControl != null))
            {
                treeControl.BeginUpdate();
            }
            base.InnerList.Sort(index, count, comparer);
            if ((treeControl != null) && treeControl.DeepSort)
            {
                foreach (Node node in base.InnerList)
                {
                    node.Nodes.Sort(0, node.Nodes.Count, comparer);
                }
            }
            if (!this._PassiveCollection && (treeControl != null))
            {
                treeControl.EndUpdate();
            }
        }

        internal eTreeAction SourceAction
        {
            get => 
                this.m_SourceAction;
            set => 
                this.m_SourceAction = value;
        }

        internal bool PassiveCollection
        {
            get => 
                this._PassiveCollection;
            set => 
                this._PassiveCollection = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Node ParentNode =>
            this.m_ParentNode;

        internal FastReport.DevComponents.AdvTree.AdvTree TreeControl
        {
            get => 
                this.m_TreeControl;
            set => 
                this.m_TreeControl = value;
        }

        public Node this[int index]
        {
            get => 
                (Node) base.List[index];
            set => 
                base.List[index] = value;
        }
    }
}

