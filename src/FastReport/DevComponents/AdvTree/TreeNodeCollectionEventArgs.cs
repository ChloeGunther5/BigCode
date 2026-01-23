namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class TreeNodeCollectionEventArgs : AdvTreeNodeEventArgs
    {
        public Node ParentNode;

        public TreeNodeCollectionEventArgs(eTreeAction action, Node node, Node parentNode);
    }
}

