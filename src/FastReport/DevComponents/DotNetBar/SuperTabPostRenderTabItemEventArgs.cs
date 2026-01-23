namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class SuperTabPostRenderTabItemEventArgs : EventArgs
    {
        private SuperTabItem _Tab;
        private System.Drawing.Graphics _Graphics;

        public SuperTabPostRenderTabItemEventArgs(SuperTabItem tab, System.Drawing.Graphics graphics);

        public SuperTabItem Tab { get; }

        public System.Drawing.Graphics Graphics { get; }
    }
}

