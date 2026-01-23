namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Collections.Generic;

    public class SelectedNodesCollection : NodeCollection
    {
        internal FastReport.DevComponents.AdvTree.AdvTree TreeSelectionControl;
        internal bool SuspendEvents;
        internal bool SuspendClearEvents;
        private int _NumberOfClearedNodes;
        private List<AdvTreeNodeEventArgs> _ClearedEventArgsList = new List<AdvTreeNodeEventArgs>();
        private bool _MultiNodeOperation;

        public SelectedNodesCollection()
        {
            base.PassiveCollection = true;
        }

        public override int Add(Node node, eTreeAction action)
        {
            if (base.List.Contains(node))
            {
                return -1;
            }
            if (this.TreeSelectionControl.MultiSelect)
            {
                if ((this.TreeSelectionControl.MultiSelectRule == eMultiSelectRule.SameParent) && ((base.Count > 0) && !ReferenceEquals(base[0].Parent, node.Parent)))
                {
                    throw new InvalidOperationException("Node being added does not belong to the same parent as currently selected nodes. See AdvTree.MultiSelectRule property");
                }
                if (!this.SuspendEvents)
                {
                    AdvTreeNodeCancelEventArgs args = new AdvTreeNodeCancelEventArgs(action, node);
                    this.TreeSelectionControl.InvokeOnBeforeNodeSelect(args);
                    if (args.Cancel)
                    {
                        return -1;
                    }
                }
            }
            return base.Add(node, action);
        }

        public override void AddRange(Node[] nodes)
        {
            this.MultiNodeOperation = true;
            base.AddRange(nodes);
            this.MultiNodeOperation = false;
            if (!this.SuspendEvents)
            {
                this.TreeSelectionControl.InvokeSelectionChanged(EventArgs.Empty);
            }
        }

        protected override void OnClear()
        {
            if (this.TreeSelectionControl.MultiSelect)
            {
                this._NumberOfClearedNodes = base.List.Count;
                Node[] array = new Node[this._NumberOfClearedNodes];
                base.List.CopyTo(array, 0);
                foreach (Node node in array)
                {
                    node.IsSelected = false;
                    this.TreeSelectionControl.InvalidateNode(node);
                    if (node.SelectedCell == null)
                    {
                        node.Cells[0].SetSelected(false, base.SourceAction);
                    }
                    this._ClearedEventArgsList.Add(new AdvTreeNodeEventArgs(base.SourceAction, node));
                    node.InternalDeselected(base.SourceAction);
                }
            }
            base.OnClear();
        }

        protected override void OnClearComplete()
        {
            if (this.TreeSelectionControl.MultiSelect)
            {
                if ((this.TreeSelectionControl != null) && !this.SuspendClearEvents)
                {
                    foreach (AdvTreeNodeEventArgs args in this._ClearedEventArgsList)
                    {
                        this.TreeSelectionControl.InvokeOnAfterNodeDeselect(args);
                    }
                }
                this._ClearedEventArgsList.Clear();
                if (!this.SuspendClearEvents && (this._NumberOfClearedNodes > 0))
                {
                    this.TreeSelectionControl.InvokeSelectionChanged(EventArgs.Empty);
                }
            }
            base.OnClearComplete();
        }

        protected override void OnInsertComplete(int index, object value)
        {
            if (this.TreeSelectionControl.MultiSelect)
            {
                Node node = value as Node;
                node.IsSelected = true;
                this.TreeSelectionControl.InvalidateNode(node);
                if (node.SelectedCell == null)
                {
                    node.SelectFirstCell(base.SourceAction);
                }
                AdvTreeNodeEventArgs args = new AdvTreeNodeEventArgs(base.SourceAction, node);
                this.TreeSelectionControl.InvokeOnAfterNodeSelect(args);
                node.InternalSelected(base.SourceAction);
                if (!this._MultiNodeOperation)
                {
                    this.TreeSelectionControl.InvokeSelectionChanged(EventArgs.Empty);
                }
            }
            base.OnInsertComplete(index, value);
        }

        protected override void OnRemoveComplete(int index, object value)
        {
            if (this.TreeSelectionControl.MultiSelect)
            {
                Node node = value as Node;
                node.IsSelected = false;
                this.TreeSelectionControl.InvalidateNode(node);
                if (node.SelectedCell != null)
                {
                    node.SelectedCell.SetSelected(false, base.SourceAction);
                }
                this.TreeSelectionControl.InvokeOnAfterNodeDeselect(new AdvTreeNodeEventArgs(base.SourceAction, node));
                node.InternalDeselected(base.SourceAction);
                if (!this._MultiNodeOperation)
                {
                    this.TreeSelectionControl.InvokeSelectionChanged(EventArgs.Empty);
                }
            }
            base.OnRemoveComplete(index, value);
        }

        internal bool MultiNodeOperation
        {
            get => 
                this._MultiNodeOperation;
            set => 
                this._MultiNodeOperation = value;
        }
    }
}

