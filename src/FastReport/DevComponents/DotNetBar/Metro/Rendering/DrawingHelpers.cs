namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using FastReport.DevComponents.DotNetBar.Metro;
    using System;
    using System.Drawing;

    internal static class DrawingHelpers
    {
        public static RectangleF Deflate(RectangleF bounds, Thickness borderThickness);
        public static void DrawBackground(Graphics g, RectangleF bounds, string color);
        public static void DrawBorder(Graphics g, RectangleF bounds, Thickness borderThickness, BorderColors borderColor);
    }
}

