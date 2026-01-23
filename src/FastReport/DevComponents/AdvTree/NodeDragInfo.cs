namespace FastReport.DevComponents.AdvTree
{
    using System;

    internal class NodeDragInfo
    {
        public Node Parent;
        public int InsertIndex;

        public NodeDragInfo();
        public NodeDragInfo(Node parent, int insertIndex);
        public override string ToString();
    }
}

