namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;

    public class SuperTabStripPaintBackgroundEventArgs : EventArgs
    {
        private System.Drawing.Graphics _Graphics;
        private SuperTabColorTable _ColorTable;

        public SuperTabStripPaintBackgroundEventArgs(System.Drawing.Graphics graphics, SuperTabColorTable colorTable);

        public System.Drawing.Graphics Graphics { get; }

        public SuperTabColorTable ColorTable { get; }
    }
}

