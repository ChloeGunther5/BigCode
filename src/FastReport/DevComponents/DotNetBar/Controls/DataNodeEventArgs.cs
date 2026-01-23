namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.AdvTree;
    using System;

    public class DataNodeEventArgs : EventArgs
    {
        public FastReport.DevComponents.AdvTree.Node Node;
        public readonly object DataItem;

        public DataNodeEventArgs(FastReport.DevComponents.AdvTree.Node node, object dataItem);
    }
}

