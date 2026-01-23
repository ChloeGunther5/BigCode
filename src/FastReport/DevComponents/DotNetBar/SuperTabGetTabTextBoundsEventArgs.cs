namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class SuperTabGetTabTextBoundsEventArgs : EventArgs
    {
        private SuperTabItem _Tab;
        private Rectangle _Bounds;

        public SuperTabGetTabTextBoundsEventArgs(SuperTabItem tab, Rectangle bounds);

        public SuperTabItem Tab { get; }

        public Rectangle Bounds { get; set; }
    }
}

