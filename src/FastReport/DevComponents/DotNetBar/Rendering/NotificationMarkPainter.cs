namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro.Helpers;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Runtime.InteropServices;

    internal class NotificationMarkPainter
    {
        private static readonly Size MarkSize = new Size(0x10, 0x10);
        private static readonly Point MarkOffset = new Point(3, 3);
        private static readonly Color DefaultBackColor1 = ColorScheme.GetColor(0xe80000);
        private static readonly Color DefaultBackColor2 = ColorScheme.GetColor(0xc50103);
        private static readonly Color DefaultTextColor = Color.White;

        private static void CreateColors(Color markColor, out Color backColor1, out Color backColor2, out Color textColor)
        {
            HSVColor color = ColorHelpers.ColorToHSV(markColor);
            ColorFunctions.HLSColor color2 = ColorFunctions.RGBToHSL(markColor);
            textColor = (color2.Lightness < 0.65) ? Color.White : Color.Black;
            backColor1 = ColorHelpers.HSVToColor(color.Hue, color.Saturation, color.Value + 0.10000000149011612);
            backColor2 = ColorHelpers.HSVToColor(color.Hue, color.Saturation, color.Value + 0.20000000298023224);
        }

        public static Rectangle Paint(Graphics g, Rectangle targetBounds, eNotificationMarkPosition pos, string text) => 
            Paint(g, targetBounds, pos, text, MarkSize, MarkOffset);

        public static Rectangle Paint(Graphics g, Rectangle targetBounds, eNotificationMarkPosition pos, string text, int markSize) => 
            Paint(g, targetBounds, pos, text, (markSize > 0) ? new Size(markSize, markSize) : MarkSize, MarkOffset);

        public static Rectangle Paint(Graphics g, Rectangle targetBounds, eNotificationMarkPosition pos, string text, Size markSize, Point offset) => 
            Paint(g, targetBounds, pos, text, markSize, offset, DefaultBackColor1, DefaultBackColor2, DefaultTextColor);

        public static Rectangle Paint(Graphics g, Rectangle targetBounds, eNotificationMarkPosition pos, string text, int markSize, Color markColor)
        {
            Color color;
            Color color2;
            Color color3;
            if (markColor.IsEmpty)
            {
                return Paint(g, targetBounds, pos, text, (markSize > 0) ? new Size(markSize, markSize) : MarkSize, MarkOffset, DefaultBackColor1, DefaultBackColor2, DefaultTextColor);
            }
            CreateColors(markColor, out color2, out color3, out color);
            return Paint(g, targetBounds, pos, text, (markSize > 0) ? new Size(markSize, markSize) : MarkSize, MarkOffset, color2, color3, color);
        }

        public static Rectangle Paint(Graphics g, Rectangle targetBounds, eNotificationMarkPosition pos, string text, Size markSize, Point offset, Color markColor)
        {
            Color color;
            Color color2;
            Color color3;
            if (markColor.IsEmpty)
            {
                return Paint(g, targetBounds, pos, text, markSize, offset, DefaultBackColor1, DefaultBackColor2, DefaultTextColor);
            }
            CreateColors(markColor, out color2, out color3, out color);
            return Paint(g, targetBounds, pos, text, markSize, offset, color2, color3, color);
        }

        public static unsafe Rectangle Paint(Graphics g, Rectangle targetBounds, eNotificationMarkPosition pos, string text, Size markSize, Point offset, Color backColor1, Color backColor2, Color textColor)
        {
            Rectangle rectangle;
            if (markSize.IsEmpty)
            {
                markSize = MarkSize;
            }
            Color white = Color.White;
            int num = 2;
            Font font = new Font("Microsoft Sans Serif", (text.Length > 1) ? 6.75f : 8.25f, FontStyle.Bold);
            if (pos == eNotificationMarkPosition.TopRight)
            {
                rectangle = new Rectangle(((targetBounds.Right - markSize.Width) - 1) + offset.X, targetBounds.Y - offset.Y, markSize.Width, markSize.Height);
            }
            else if (pos == eNotificationMarkPosition.TopLeft)
            {
                rectangle = new Rectangle(targetBounds.X - offset.X, targetBounds.Y - offset.Y, markSize.Width, markSize.Height);
            }
            else if (pos == eNotificationMarkPosition.BottomLeft)
            {
                rectangle = new Rectangle(targetBounds.X - offset.X, ((targetBounds.Bottom - markSize.Height) - 1) + offset.Y, markSize.Width, markSize.Height);
            }
            else
            {
                rectangle = new Rectangle(((targetBounds.Right - markSize.Width) - 1) + offset.X, (targetBounds.Bottom - markSize.Height) + offset.Y, markSize.Width, markSize.Height);
            }
            SmoothingMode smoothingMode = g.SmoothingMode;
            TextRenderingHint textRenderingHint = g.TextRenderingHint;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            Region clip = g.Clip;
            g.ResetClip();
            Rectangle rect = rectangle;
            rect.Inflate(1, 1);
            rect.Offset(0, 3);
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(rect);
                using (PathGradientBrush brush = new PathGradientBrush(path))
                {
                    brush.CenterColor = Color.FromArgb(0x94, Color.Black);
                    brush.SurroundColors = new Color[] { Color.FromArgb(4, Color.Black) };
                    g.FillPath(brush, path);
                }
            }
            using (LinearGradientBrush brush2 = new LinearGradientBrush(rectangle, backColor1, backColor2, 90f))
            {
                g.FillEllipse(brush2, rectangle);
            }
            Rectangle rectangle3 = new Rectangle(rectangle.X - ((int) (rectangle.Width * 0.15)), rectangle.Y - ((int) (rectangle.Height * 0.15)), (int) (rectangle.Width * 1.3), ((int) (rectangle.Height * 1.32)) / 2);
            using (LinearGradientBrush brush3 = new LinearGradientBrush(rectangle3, Color.FromArgb(0x80, Color.White), Color.FromArgb(8, Color.White), 90f))
            {
                GraphicsPath path2 = new GraphicsPath();
                path2.AddEllipse(rectangle);
                g.SetClip(path2);
                g.FillEllipse(brush3, rectangle3);
                g.ResetClip();
                path2.Dispose();
            }
            using (Pen pen = new Pen(white, (float) num))
            {
                g.DrawEllipse(pen, rectangle);
            }
            if (!string.IsNullOrEmpty(text))
            {
                Rectangle layoutRectangle = rectangle;
                if (text.Length == 1)
                {
                    Rectangle* rectanglePtr1 = &layoutRectangle;
                    rectanglePtr1.Y++;
                }
                using (StringFormat format = (StringFormat) StringFormat.GenericDefault.Clone())
                {
                    format.LineAlignment = StringAlignment.Center;
                    format.Alignment = StringAlignment.Center;
                    using (SolidBrush brush4 = new SolidBrush(textColor))
                    {
                        g.DrawString(text, font, brush4, layoutRectangle, format);
                    }
                }
            }
            g.Clip = clip;
            clip.Dispose();
            font.Dispose();
            g.SmoothingMode = smoothingMode;
            g.TextRenderingHint = textRenderingHint;
            return rectangle;
        }
    }
}

