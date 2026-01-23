namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class UIGraphics
    {
        private UIGraphics();
        public static Image CreateExpandButtonImage(bool collapse, Color color, bool verticalCollapse);
        public static GraphicsPath GetTrianglePath(Point p, int size, eTriangleDirection direction);
    }
}

