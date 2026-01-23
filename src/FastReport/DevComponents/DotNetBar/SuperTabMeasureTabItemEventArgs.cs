namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class SuperTabMeasureTabItemEventArgs : EventArgs
    {
        private SuperTabItem _Tab;
        private System.Drawing.Size _Size;
        private System.Drawing.Graphics _Graphics;

        public SuperTabMeasureTabItemEventArgs(SuperTabItem tab, System.Drawing.Size size, System.Drawing.Graphics graphics);

        public SuperTabItem Tab { get; }

        public System.Drawing.Size Size { get; set; }

        public System.Drawing.Graphics Graphics { get; }
    }
}

