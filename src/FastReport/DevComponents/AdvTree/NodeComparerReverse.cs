namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class NodeComparerReverse : NodeComparer
    {
        public NodeComparerReverse(int columnIndex) : base(columnIndex)
        {
        }

        public override int Compare(object x, object y) => 
            base.Compare(y, x);
    }
}

