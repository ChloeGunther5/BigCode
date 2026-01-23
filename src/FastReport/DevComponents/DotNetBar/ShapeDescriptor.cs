namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public abstract class ShapeDescriptor : IShapeDescriptor
    {
        protected ShapeDescriptor()
        {
        }

        public abstract bool CanDrawShape(Rectangle bounds);
        public abstract GraphicsPath GetInnerShape(Rectangle bounds, int borderSize);
        public abstract GraphicsPath GetShape(Rectangle bounds);
    }
}

