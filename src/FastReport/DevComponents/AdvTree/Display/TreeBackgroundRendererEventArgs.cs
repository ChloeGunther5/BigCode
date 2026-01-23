namespace FastReport.DevComponents.AdvTree.Display
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.Drawing;

    public class TreeBackgroundRendererEventArgs
    {
        public System.Drawing.Graphics Graphics;
        public FastReport.DevComponents.AdvTree.AdvTree AdvTree;

        public TreeBackgroundRendererEventArgs(System.Drawing.Graphics g, FastReport.DevComponents.AdvTree.AdvTree tree);
    }
}

