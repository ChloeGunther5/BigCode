namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing.Drawing2D;

    public class SuperTabGetTabItemPathEventArgs : EventArgs
    {
        private SuperTabItem _Tab;
        private GraphicsPath _Path;

        public SuperTabGetTabItemPathEventArgs(SuperTabItem tab);

        public SuperTabItem Tab { get; }

        public GraphicsPath Path { get; set; }
    }
}

