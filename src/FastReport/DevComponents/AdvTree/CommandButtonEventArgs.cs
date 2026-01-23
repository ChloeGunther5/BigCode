namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class CommandButtonEventArgs : EventArgs
    {
        public eTreeAction Action = eTreeAction.Code;
        public FastReport.DevComponents.AdvTree.Node Node;

        public CommandButtonEventArgs(eTreeAction action, FastReport.DevComponents.AdvTree.Node node)
        {
            this.Action = action;
            this.Node = node;
        }
    }
}

