namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Windows.Forms;

    public class DisplayHelp
    {
        private static TextRenderingHint s_AntiAliasTextRenderingHint;

        static DisplayHelp();
        private DisplayHelp();
        public static Brush CreateBrush(Rectangle bounds, GradientColorTable colorBlend);
        public static Brush CreateBrush(Rectangle bounds, LinearGradientColorTable colorTable);
        public static Brush CreateBrush(Rectangle bounds, Color[] backColors, int backColorsGradientAngle, float[] backColorsPositions);
        public static Brush CreateBrush(Rectangle bounds, BackgroundColorBlendCollection colorBlend, int gradientAngle, eGradientType gradientType);
        public static Brush CreateBrush(RectangleF bounds, Color[] backColors, int backColorsGradientAngle, float[] backColorsPositions);
        public static LinearGradientBrush CreateLinearGradientBrush(Rectangle r, Color color1, Color color2, float gradientAngle);
        public static LinearGradientBrush CreateLinearGradientBrush(RectangleF r, Color color1, Color color2, float gradientAngle);
        public static LinearGradientBrush CreateLinearGradientBrush(Rectangle r, Color color1, Color color2, float gradientAngle, bool isAngleScalable);
        public static void DrawGradientLine(Graphics g, Point start, Point end, LinearGradientColorTable table, int penWidth);
        public static void DrawGradientLine(Graphics g, Point start, Point end, Color color1, Color color2, int gradientAngle, int penWidth);
        public static void DrawGradientLine(Graphics g, int x1, int y1, int x2, int y2, LinearGradientColorTable table, int penWidth);
        public static void DrawGradientLine(Graphics g, Point start, Point end, Color color1, Color color2, int gradientAngle, int penWidth, float[] factors, float[] positions);
        public static void DrawGradientPath(Graphics g, GraphicsPath path, Rectangle bounds, LinearGradientColorTable table, int penWidth);
        public static void DrawGradientPath(Graphics g, GraphicsPath path, Rectangle bounds, Color color1, Color color2, int gradientAngle, int penWidth);
        public static void DrawGradientPathBorder(Graphics g, GraphicsPath path, LinearGradientColorTable table, int penWidth);
        public static void DrawGradientPathBorder(Graphics g, GraphicsPath path, Color color1, Color color2, int gradientAngle, int penWidth);
        public static void DrawGradientRectangle(Graphics g, Rectangle bounds, LinearGradientColorTable table, int penWidth);
        public static void DrawGradientRectangle(Graphics g, Rectangle bounds, Color color1, Color color2, int gradientAngle, int penWidth);
        public static void DrawLine(Graphics g, Point start, Point end, Color color, int penWidth);
        public static void DrawLine(Graphics g, int x1, int y1, int x2, int y2, Color color, int penWidth);
        public static void DrawRectangle(Graphics g, Color color, Rectangle r);
        public static void DrawRectangle(Graphics g, Pen pen, Rectangle r);
        public static void DrawRectangle(Graphics g, Color color, int x, int y, int width, int height);
        public static void DrawRectangle(Graphics g, Pen pen, int x, int y, int width, int height);
        public static void DrawRoundedRectangle(Graphics g, Color color, Rectangle bounds, int cornerSize);
        public static void DrawRoundedRectangle(Graphics g, Pen pen, Rectangle bounds, int cornerSize);
        public static void DrawRoundedRectangle(Graphics g, Color color, LinearGradientColorTable fillColor, Rectangle bounds, int cornerSize);
        public static void DrawRoundedRectangle(Graphics g, Color color, Color fillColor, Rectangle bounds, int cornerSize);
        public static void DrawRoundedRectangle(Graphics g, Color color, int x, int y, int width, int height, int cornerSize);
        public static void DrawRoundedRectangle(Graphics g, Pen pen, int x, int y, int width, int height, int cornerSize);
        public static void DrawRoundedRectangle(Graphics g, Pen pen, Brush fill, int x, int y, int width, int height, int cornerSize);
        public static void DrawRoundGradientRectangle(Graphics g, Rectangle bounds, LinearGradientColorTable table, int penWidth, int roundCornerSize);
        public static void DrawRoundGradientRectangle(Graphics g, Rectangle bounds, Color color1, Color color2, int gradientAngle, int penWidth, int roundCornerSize);
        internal static void ExcludeEdgeRect(ref Rectangle captionRect, Rectangle exclude);
        public static Rectangle[] ExcludeRectangle(Rectangle r1, Rectangle exclude);
        public static void FillPath(Graphics g, GraphicsPath path, LinearGradientColorTable table);
        public static void FillPath(Graphics g, GraphicsPath path, Color color1, Color color2);
        public static void FillPath(Graphics g, GraphicsPath path, Color color1, Color color2, int gradientAngle);
        public static void FillRectangle(Graphics g, Rectangle r, LinearGradientColorTable table);
        public static void FillRectangle(Graphics g, Rectangle bounds, Color color1);
        public static void FillRectangle(Graphics g, Rectangle bounds, Color color1, Color color2);
        public static void FillRectangle(Graphics g, Rectangle r, Color color1, Color color2, int gradientAngle);
        public static void FillRectangle(Graphics g, Rectangle r, Color color1, Color color2, int gradientAngle, float[] factors, float[] positions);
        public static void FillRoundedRectangle(Graphics g, Brush brush, Rectangle bounds, int cornerSize);
        public static void FillRoundedRectangle(Graphics g, Rectangle bounds, int cornerSize, Color color1);
        public static void FillRoundedRectangle(Graphics g, Rectangle bounds, int cornerSize, Color color1, Color color2);
        public static void FillRoundedRectangle(Graphics g, Rectangle bounds, int cornerSize, Color color1, Color color2, int gradientAngle);
        public static GraphicsPath GetBorderPath(Rectangle clientRectangle, int cornerSize, eStyleBackgroundPathPart pathPart, eCornerType topLeftCornerType, eCornerType topRightCornerType, eCornerType bottomLeftCornerType, eCornerType bottomRightCornerType, bool leftBorder, bool rightBorder, bool topBorder, bool bottomBorder);
        public static Rectangle GetDrawRectangle(Rectangle r);
        public static Rectangle GetPathRectangle(Rectangle r);
        public static GraphicsPath GetRoundedRectanglePath(Rectangle r, int cornerSize);
        public static GraphicsPath GetRoundedRectanglePath(Rectangle r, int cornerTopLeft, int cornerTopRight, int cornerBottomRight, int cornerBottomLeft);
        public static GraphicsPath GetRoundedRectanglePath(Rectangle clientRectangle, int cornerSize, eStyleBackgroundPathPart pathPart, eCornerType topLeftCornerType, eCornerType topRightCornerType, eCornerType bottomLeftCornerType, eCornerType bottomRightCornerType);
        public static GraphicsPath GetRoundedRectanglePath(Rectangle clientRectangle, int cornerSize, eStyleBackgroundPathPart pathPart, eCornerType topLeftCornerType, eCornerType topRightCornerType, eCornerType bottomLeftCornerType, eCornerType bottomRightCornerType, float partSize);
        public static GraphicsPath GetRoundedRectanglePath(Rectangle clientRectangle, int topLeftCornerSize, int topRightCornerSize, int bottomLeftCornerSize, int bottomRightCornerSize, eStyleBackgroundPathPart pathPart, eCornerType topLeftCornerType, eCornerType topRightCornerType, eCornerType bottomLeftCornerType, eCornerType bottomRightCornerType, float partSize);
        internal static Size MaxSize(Size size1, Size size2);

        public static ControlStyles DoubleBufferFlag { get; }

        public static TextRenderingHint AntiAliasTextRenderingHint { get; set; }
    }
}

