namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    public class SuperTabPreRenderTabItemEventArgs : CancelEventArgs
    {
        private SuperTabItem _Tab;
        private System.Drawing.Graphics _Graphics;

        public SuperTabPreRenderTabItemEventArgs(SuperTabItem tab, System.Drawing.Graphics graphics);

        public SuperTabItem Tab { get; }

        public System.Drawing.Graphics Graphics { get; }
    }
}

