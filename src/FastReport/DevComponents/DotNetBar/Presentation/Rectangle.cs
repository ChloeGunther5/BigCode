namespace FastReport.DevComponents.DotNetBar.Presentation
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    internal class Rectangle : Shape
    {
        private int m_CornerSize;
        private ShapeBorder m_Border;
        private ShapeFill m_Fill;
        private eCornerType m_TopLeftCornerType;
        private eCornerType m_TopRightCornerType;
        private eCornerType m_BottomLeftCornerType;
        private eCornerType m_BottomRightCornerType;

        public Rectangle();
        public Rectangle(ShapeBorder border);
        public Rectangle(ShapeFill fill);
        public Rectangle(ShapeBorder border, ShapeFill fill);
        public Rectangle(ShapeBorder border, int cornerSize, eCornerType cornerType);
        public Rectangle(ShapeBorder border, ShapeFill fill, int cornerSize, eCornerType cornerType);
        public Rectangle(ShapeBorder border, ShapeFill fill, int cornerSize, eCornerType cornerType, PaddingInfo padding);
        protected override Region ClipChildren(Graphics g, Rectangle childBounds);
        public override void Paint(ShapePaintInfo p);
        protected virtual void PaintBorder(Graphics g, Rectangle r);
        protected virtual void PaintFill(Graphics g, Rectangle r);

        public int CornerSize { get; set; }

        public ShapeBorder Border { get; set; }

        public ShapeFill Fill { get; set; }

        public eCornerType CornerType { get; set; }

        public eCornerType TopLeftCornerType { get; set; }

        public eCornerType TopRightCornerType { get; set; }

        public eCornerType BottomLeftCornerType { get; set; }

        public eCornerType BottomRightCornerType { get; set; }
    }
}

