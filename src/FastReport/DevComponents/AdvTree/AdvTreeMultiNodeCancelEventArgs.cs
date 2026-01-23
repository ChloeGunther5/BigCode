namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class AdvTreeMultiNodeCancelEventArgs : AdvTreeNodeCancelEventArgs
    {
        public Node[] Nodes;

        public AdvTreeMultiNodeCancelEventArgs(eTreeAction action, Node[] nodes) : base(action, nodes[0])
        {
            this.Nodes = nodes;
        }
    }
}

