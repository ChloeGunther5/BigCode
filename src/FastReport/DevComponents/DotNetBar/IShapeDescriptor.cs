namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public interface IShapeDescriptor
    {
        bool CanDrawShape(Rectangle bounds);
        GraphicsPath GetInnerShape(Rectangle bounds, int borderSize);
        GraphicsPath GetShape(Rectangle bounds);
    }
}

