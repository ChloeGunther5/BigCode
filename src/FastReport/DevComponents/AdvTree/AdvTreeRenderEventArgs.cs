namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.Drawing;

    public class AdvTreeRenderEventArgs : EventArgs
    {
        public readonly eAdvTreeRenderType RenderType;
        public System.Drawing.Graphics Graphics;

        public AdvTreeRenderEventArgs(eAdvTreeRenderType renderType, System.Drawing.Graphics g);
    }
}

