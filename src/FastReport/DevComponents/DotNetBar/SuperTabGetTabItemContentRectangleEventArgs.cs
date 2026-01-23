namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class SuperTabGetTabItemContentRectangleEventArgs : EventArgs
    {
        private SuperTabItem _Tab;
        private Rectangle _ContentRectangle;

        public SuperTabGetTabItemContentRectangleEventArgs(SuperTabItem tab);

        public SuperTabItem Tab { get; }

        public Rectangle ContentRectangle { get; set; }
    }
}

