namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public class ShadowPainter
    {
        private static Bitmap _ShadowTemplate = null;
        private static Bitmap[] _ShadowParts = null;
        private static int LastUsedShadowVersion = 1;

        private static GraphicsPath GetPath(Rectangle r)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddLine(r.Left + 1, r.Y, r.Right - 1, r.Y);
            path.AddLine(r.Right - 1, r.Y, r.Right - 1, r.Y + 1);
            path.AddLine(r.Right - 1, r.Y + 1, r.Right, r.Y + 1);
            path.AddLine(r.Right, r.Y + 1, r.Right, r.Bottom - 1);
            path.AddLine(r.Right, r.Bottom - 1, r.Right - 1, r.Bottom - 1);
            path.AddLine(r.Right - 1, r.Bottom - 1, r.Right - 1, r.Bottom);
            path.AddLine(r.Right - 1, r.Bottom, r.Left + 1, r.Bottom);
            path.AddLine(r.Left + 1, r.Bottom, r.Left + 1, r.Bottom - 1);
            path.AddLine(r.Left + 1, r.Bottom - 1, r.Left, r.Bottom - 1);
            path.AddLine(r.Left, r.Bottom - 1, r.Left, r.Top + 1);
            return path;
        }

        public static void Paint(ShadowPaintInfo info)
        {
            Paint(info, 0);
        }

        public static unsafe void Paint(ShadowPaintInfo info, int alphaOffset)
        {
            Graphics graphics = info.Graphics;
            Region clip = graphics.Clip;
            if (info.ClipRectangle.IsEmpty)
            {
                graphics.SetClip(info.Rectangle, CombineMode.Exclude);
            }
            else
            {
                graphics.SetClip(info.ClipRectangle, CombineMode.Exclude);
            }
            Color[] colorArray = new Color[] { Color.FromArgb(Math.Max(0, 14 - alphaOffset), Color.Black), Color.FromArgb(Math.Max(0, 0x2b - alphaOffset), Color.Black), Color.FromArgb(Math.Max(0, 0x54 - alphaOffset), Color.Black), Color.FromArgb(Math.Max(0, 0x71 - alphaOffset), Color.Black), Color.FromArgb(Math.Max(0, 0x80 - alphaOffset), Color.Black) };
            Rectangle r = info.Rectangle;
            if (info.IsSquare)
            {
                r.Inflate(info.Size, info.Size);
                Rectangle* rectanglePtr1 = &r;
                rectanglePtr1.Width += info.Size;
            }
            else
            {
                Rectangle* rectanglePtr2 = &r;
                rectanglePtr2.Width--;
                Rectangle* rectanglePtr3 = &r;
                rectanglePtr3.Height--;
                int y = info.Size / 2;
                r.Offset(y + 1, y);
                Rectangle* rectanglePtr4 = &r;
                rectanglePtr4.Width += info.Size - y;
                Rectangle* rectanglePtr5 = &r;
                rectanglePtr5.Height += info.Size - y;
            }
            for (int i = 0; i < info.Size; i++)
            {
                using (Pen pen = new Pen(colorArray[i], 1f))
                {
                    using (GraphicsPath path = GetPath(r))
                    {
                        graphics.DrawPath(pen, path);
                    }
                    r.Inflate(-1, -1);
                }
            }
            graphics.Clip = clip;
        }

        public static void Paint2(ShadowPaintInfo info)
        {
            if (info.Size > 2)
            {
                Graphics graphics = info.Graphics;
                Color color = Color.FromArgb(0x80, Color.Black);
                Rectangle rectangle = info.Rectangle;
                rectangle.Offset(info.Size - 1, info.Size - 1);
                using (Bitmap bitmap = new Bitmap(info.Size, info.Size))
                {
                    using (Graphics graphics2 = Graphics.FromImage(bitmap))
                    {
                        using (GraphicsPath path = new GraphicsPath())
                        {
                            path.AddEllipse(0, 0, info.Size * 2, info.Size * 2);
                            using (PathGradientBrush brush = new PathGradientBrush(path))
                            {
                                brush.CenterColor = color;
                                brush.SurroundColors = new Color[] { Color.Transparent };
                                graphics2.FillRectangle(brush, new Rectangle(0, 0, info.Size, info.Size));
                            }
                        }
                    }
                    graphics.DrawImage(bitmap, rectangle.X, rectangle.Y);
                    bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    graphics.DrawImage(bitmap, rectangle.Right - info.Size, rectangle.Y);
                    bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    graphics.DrawImage(bitmap, (int) (rectangle.Right - info.Size), (int) (rectangle.Bottom - info.Size));
                    bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
                    graphics.DrawImage(bitmap, rectangle.X, rectangle.Bottom - info.Size);
                }
                SmoothingMode smoothingMode = graphics.SmoothingMode;
                graphics.SmoothingMode = SmoothingMode.None;
                Rectangle r = new Rectangle(rectangle.X + info.Size, rectangle.Y + 1, rectangle.Width - (info.Size * 2), info.Size - 1);
                using (LinearGradientBrush brush2 = DisplayHelp.CreateLinearGradientBrush(r, Color.Transparent, color, 90f))
                {
                    graphics.FillRectangle(brush2, r);
                }
                r.Offset(0, (rectangle.Height - info.Size) - 1);
                using (LinearGradientBrush brush3 = DisplayHelp.CreateLinearGradientBrush(r, color, Color.Transparent, 90f))
                {
                    graphics.FillRectangle(brush3, r);
                }
                r = new Rectangle(rectangle.X, rectangle.Y + info.Size, info.Size, rectangle.Height - (info.Size * 2));
                using (LinearGradientBrush brush4 = DisplayHelp.CreateLinearGradientBrush(r, Color.Transparent, color, 0f))
                {
                    graphics.FillRectangle(brush4, r);
                }
                r.Offset((rectangle.Width - info.Size) - 1, 0);
                using (LinearGradientBrush brush5 = DisplayHelp.CreateLinearGradientBrush(r, color, Color.Transparent, 0f))
                {
                    graphics.FillRectangle(brush5, r);
                }
                graphics.SmoothingMode = smoothingMode;
            }
        }

        public static void Paint3(ShadowPaintInfo p)
        {
            Paint3(p, 1);
        }

        public static void Paint3(ShadowPaintInfo p, int shadowVersion)
        {
            if ((LastUsedShadowVersion != shadowVersion) && (_ShadowTemplate != null))
            {
                _ShadowTemplate.Dispose();
                _ShadowTemplate = null;
                int index = 0;
                while (true)
                {
                    if (index >= _ShadowParts.Length)
                    {
                        _ShadowParts = null;
                        break;
                    }
                    _ShadowParts[index].Dispose();
                    index++;
                }
            }
            if (_ShadowTemplate == null)
            {
                _ShadowTemplate = (shadowVersion != 1) ? BarFunctions.LoadBitmap("SystemImages.Shadow3px-2.png") : BarFunctions.LoadBitmap("SystemImages.Shadow3px.png");
                _ShadowParts = new Bitmap[4];
                Bitmap image = new Bitmap(_ShadowTemplate, 1, 1);
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    graphics.DrawImage(_ShadowTemplate, new Rectangle(0, 0, 1, 1), new Rectangle(0, 3, 1, 1), GraphicsUnit.Pixel);
                    _ShadowParts[0] = image;
                }
                image = new Bitmap(_ShadowTemplate, 1, 1);
                using (Graphics graphics2 = Graphics.FromImage(image))
                {
                    graphics2.DrawImage(_ShadowTemplate, new Rectangle(0, 0, 1, 1), new Rectangle(3, 0, 1, 1), GraphicsUnit.Pixel);
                    _ShadowParts[1] = image;
                }
                image = new Bitmap(_ShadowTemplate, 3, 1);
                using (Graphics graphics3 = Graphics.FromImage(image))
                {
                    graphics3.DrawImage(_ShadowTemplate, new Rectangle(0, 0, 3, 1), new Rectangle(_ShadowTemplate.Width - 3, 6, 3, 1), GraphicsUnit.Pixel);
                    _ShadowParts[2] = image;
                }
                image = new Bitmap(_ShadowTemplate, 1, 3);
                using (Graphics graphics4 = Graphics.FromImage(image))
                {
                    graphics4.DrawImage(_ShadowTemplate, new Rectangle(0, 0, 1, 3), new Rectangle(5, _ShadowTemplate.Height - 3, 1, 3), GraphicsUnit.Pixel);
                    _ShadowParts[3] = image;
                }
            }
            Graphics graphics5 = p.Graphics;
            SmoothingMode smoothingMode = graphics5.SmoothingMode;
            graphics5.SmoothingMode = SmoothingMode.None;
            Rectangle rectangle = p.Rectangle;
            graphics5.DrawImage(_ShadowTemplate, new Rectangle(rectangle.X, rectangle.Y, 1, 1), new Rectangle(0, 0, 1, 1), GraphicsUnit.Pixel);
            using (TextureBrush brush = new TextureBrush(_ShadowParts[0], WrapMode.Tile))
            {
                graphics5.FillRectangle(brush, new Rectangle(rectangle.X, rectangle.Y + 1, _ShadowParts[0].Width, rectangle.Height - 4));
            }
            using (TextureBrush brush2 = new TextureBrush(_ShadowParts[1], WrapMode.Tile))
            {
                graphics5.FillRectangle(brush2, new Rectangle(rectangle.X + 1, rectangle.Y, rectangle.Width - 4, _ShadowParts[1].Height));
            }
            graphics5.DrawImage(_ShadowTemplate, new Rectangle(rectangle.Right - 3, rectangle.Y, 3, 4), new Rectangle(_ShadowTemplate.Width - 3, 0, 3, 4), GraphicsUnit.Pixel);
            using (TextureBrush brush3 = new TextureBrush(_ShadowParts[2], WrapMode.Tile))
            {
                Rectangle rect = new Rectangle(rectangle.Right - _ShadowParts[2].Width, rectangle.Y + 4, _ShadowParts[2].Width, rectangle.Height - 7);
                brush3.TranslateTransform((float) rect.X, (float) rect.Y);
                graphics5.FillRectangle(brush3, rect);
            }
            graphics5.DrawImage(_ShadowTemplate, new Rectangle(rectangle.Right - 4, rectangle.Bottom - 3, 4, 3), new Rectangle(_ShadowTemplate.Width - 4, _ShadowTemplate.Height - 3, 4, 3), GraphicsUnit.Pixel);
            using (TextureBrush brush4 = new TextureBrush(_ShadowParts[3], WrapMode.Tile))
            {
                Rectangle rect = new Rectangle(rectangle.X + 4, rectangle.Bottom - 3, rectangle.Width - 8, _ShadowParts[3].Height);
                brush4.TranslateTransform((float) rect.X, (float) rect.Y);
                graphics5.FillRectangle(brush4, rect);
            }
            graphics5.DrawImage(_ShadowTemplate, new Rectangle(rectangle.X, rectangle.Bottom - 3, 4, 3), new Rectangle(0, _ShadowTemplate.Height - 3, 4, 3), GraphicsUnit.Pixel);
            graphics5.SmoothingMode = smoothingMode;
            LastUsedShadowVersion = shadowVersion;
        }
    }
}

