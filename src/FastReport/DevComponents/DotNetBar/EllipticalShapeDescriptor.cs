namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    [ToolboxItem(false), DesignTimeVisible(false), TypeConverter(typeof(EllipticalShapeDescriptorConverter))]
    public class EllipticalShapeDescriptor : ShapeDescriptor
    {
        public override bool CanDrawShape(Rectangle bounds);
        public override GraphicsPath GetInnerShape(Rectangle bounds, int borderSize);
        public override GraphicsPath GetShape(Rectangle bounds);
    }
}

