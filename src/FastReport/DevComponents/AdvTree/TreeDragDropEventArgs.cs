namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class TreeDragDropEventArgs : AdvTreeMultiNodeCancelEventArgs
    {
        public readonly Node OldParentNode;
        public readonly Node NewParentNode;
        public bool IsCopy;
        public int InsertPosition;

        public TreeDragDropEventArgs(eTreeAction action, Node[] nodes, Node oldParentNode, Node newParentNode, int insertPosition) : base(action, nodes)
        {
            this.NewParentNode = newParentNode;
            this.OldParentNode = oldParentNode;
            this.InsertPosition = insertPosition;
        }

        public TreeDragDropEventArgs(eTreeAction action, Node[] nodes, Node oldParentNode, Node newParentNode, bool isCopy, int insertPosition) : base(action, nodes)
        {
            this.NewParentNode = newParentNode;
            this.OldParentNode = oldParentNode;
            this.IsCopy = isCopy;
            this.InsertPosition = insertPosition;
        }
    }
}

