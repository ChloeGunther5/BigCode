namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class ShadowPaintInfo
    {
        public System.Drawing.Graphics Graphics;
        public System.Drawing.Rectangle Rectangle = System.Drawing.Rectangle.Empty;
        public int Size = 3;
        public System.Drawing.Rectangle ClipRectangle = System.Drawing.Rectangle.Empty;
        public bool IsSquare;
    }
}

