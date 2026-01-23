namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class SplitterPaintInfo
    {
        public System.Drawing.Graphics Graphics;
        public Rectangle DisplayRectangle;
        public SplitterColors Colors;
        public bool Expandable;
        public bool Expanded;
        public DockStyle Dock;
    }
}

