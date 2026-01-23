namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class AdvTreeNodeEventArgs : EventArgs
    {
        public eTreeAction Action = eTreeAction.Code;
        public FastReport.DevComponents.AdvTree.Node Node;

        public AdvTreeNodeEventArgs(eTreeAction action, FastReport.DevComponents.AdvTree.Node node)
        {
            this.Action = action;
            this.Node = node;
        }
    }
}

