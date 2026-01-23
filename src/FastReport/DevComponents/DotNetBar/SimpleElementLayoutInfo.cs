namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    internal class SimpleElementLayoutInfo
    {
        public ISimpleElement Element;
        public System.Drawing.Graphics Graphics;
        public System.Drawing.Font Font;
        public int Left;
        public int Top;
        public ElementStyle LayoutStyle;
        public bool LeftToRight;
        public bool VerticalPartAlignment;

        public SimpleElementLayoutInfo();
    }
}

