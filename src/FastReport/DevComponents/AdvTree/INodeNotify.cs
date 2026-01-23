namespace FastReport.DevComponents.AdvTree
{
    using System;

    public interface INodeNotify
    {
        void ExpandedChanged(Node node);
        void OnAfterCollapse(AdvTreeNodeEventArgs e);
        void OnAfterExpand(AdvTreeNodeEventArgs e);
        void OnBeforeCollapse(AdvTreeNodeCancelEventArgs e);
        void OnBeforeExpand(AdvTreeNodeCancelEventArgs e);
    }
}

