namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Windows.Forms;

    public class TreeNodeMouseEventArgs : EventArgs
    {
        public readonly FastReport.DevComponents.AdvTree.Node Node;
        public readonly MouseButtons Button;
        public readonly int Clicks;
        public readonly int Delta;
        public readonly int X;
        public readonly int Y;

        public TreeNodeMouseEventArgs(FastReport.DevComponents.AdvTree.Node node, MouseButtons button, int clicks, int delta, int x, int y);
    }
}

