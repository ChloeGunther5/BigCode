namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Collections;

    public class NodeFlatIndexComparer : IComparer
    {
        private FastReport.DevComponents.AdvTree.AdvTree _TreeControl;

        public NodeFlatIndexComparer(FastReport.DevComponents.AdvTree.AdvTree treeControl)
        {
            this._TreeControl = treeControl;
        }

        public virtual int Compare(object x, object y)
        {
            Node node = (Node) x;
            Node node2 = (Node) y;
            return ((this._TreeControl.GetNodeFlatIndex(node) >= this._TreeControl.GetNodeFlatIndex(node2)) ? 1 : -1);
        }
    }
}

