namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;

    public class ElementStyleDisplayInfo
    {
        public ElementStyle Style;
        public System.Drawing.Graphics Graphics;
        public Rectangle Bounds;
        public bool RightToLeft;
        public bool IsTwistedDoubleBorder;

        public ElementStyleDisplayInfo()
        {
            this.Bounds = Rectangle.Empty;
        }

        public ElementStyleDisplayInfo(ElementStyle style, System.Drawing.Graphics g, Rectangle bounds)
        {
            this.Bounds = Rectangle.Empty;
            this.Style = style;
            this.Graphics = g;
            this.Bounds = bounds;
        }

        public ElementStyleDisplayInfo(ElementStyle style, System.Drawing.Graphics g, Rectangle bounds, bool isTwistedDoubleBorder)
        {
            this.Bounds = Rectangle.Empty;
            this.Style = style;
            this.Graphics = g;
            this.Bounds = bounds;
            this.IsTwistedDoubleBorder = isTwistedDoubleBorder;
        }
    }
}

