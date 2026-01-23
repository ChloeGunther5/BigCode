namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;

    internal class Office2010SystemCaptionItemPainter : Office2007SystemCaptionItemPainter
    {
        protected override unsafe void PaintClose(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            SmoothingMode smoothingMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.Default;
            Size s = new Size(11, 9);
            Rectangle signRect = this.GetSignRect(r, s);
            signRect.Inflate(-1, 0);
            Rectangle* rectanglePtr1 = &signRect;
            rectanglePtr1.Height--;
            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddLine(signRect.X + 1, signRect.Y, signRect.X + 3, signRect.Y);
                path.AddLine(signRect.X + 3, signRect.Y, signRect.X + 5, signRect.Y + 2);
                path.AddLine(signRect.X + 5, signRect.Y + 2, signRect.X + 7, signRect.Y);
                path.AddLine(signRect.X + 7, signRect.Y, signRect.X + 9, signRect.Y);
                path.AddLine((int) (signRect.X + 10), (int) (signRect.Y + 1), (int) (signRect.X + 7), (int) (signRect.Y + 4));
                path.AddLine((int) (signRect.X + 7), (int) (signRect.Y + 4), (int) (signRect.X + 10), (int) (signRect.Y + 7));
                path.AddLine((int) (signRect.X + 10), (int) (signRect.Y + 7), (int) (signRect.X + 9), (int) (signRect.Y + 8));
                path.AddLine((int) (signRect.X + 9), (int) (signRect.Y + 8), (int) (signRect.X + 7), (int) (signRect.Y + 8));
                path.AddLine((int) (signRect.X + 7), (int) (signRect.Y + 8), (int) (signRect.X + 5), (int) (signRect.Y + 6));
                path.AddLine((int) (signRect.X + 5), (int) (signRect.Y + 6), (int) (signRect.X + 3), (int) (signRect.Y + 8));
                path.AddLine((int) (signRect.X + 3), (int) (signRect.Y + 8), (int) (signRect.X + 1), (int) (signRect.Y + 8));
                path.AddLine(signRect.X, signRect.Y + 7, signRect.X + 3, signRect.Y + 4);
                path.AddLine(signRect.X + 3, signRect.Y + 4, signRect.X, signRect.Y + 1);
                if (!isEnabled)
                {
                    LinearGradientColorTable table = new LinearGradientColorTable(ct.Foreground.Start.IsEmpty ? ct.Foreground.Start : Color.FromArgb(0x80, ct.Foreground.Start), ct.Foreground.End.IsEmpty ? ct.Foreground.End : Color.FromArgb(0x80, ct.Foreground.End), ct.Foreground.GradientAngle);
                    DisplayHelp.FillPath(g, path, table);
                    DisplayHelp.DrawGradientPathBorder(g, path, table, 1);
                }
                else
                {
                    DisplayHelp.FillPath(g, path, ct.Foreground);
                    if (!ct.DarkShade.IsEmpty)
                    {
                        using (Pen pen = new Pen(ct.DarkShade))
                        {
                            g.DrawPath(pen, path);
                        }
                    }
                    else
                    {
                        using (Pen pen2 = new Pen(ct.Foreground.Start))
                        {
                            g.DrawPath(pen2, path);
                        }
                    }
                }
            }
            g.SmoothingMode = smoothingMode;
        }

        protected override unsafe void PaintHelp(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            SmoothingMode smoothingMode = g.SmoothingMode;
            TextRenderingHint textRenderingHint = g.TextRenderingHint;
            g.SmoothingMode = SmoothingMode.Default;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            using (Font font = new Font(SystemFonts.DefaultFont, FontStyle.Bold))
            {
                Size s = TextDrawing.MeasureString(g, "?", font);
                Size* sizePtr1 = &s;
                sizePtr1.Width += 4;
                Size* sizePtr2 = &s;
                sizePtr2.Height -= 2;
                Rectangle signRect = this.GetSignRect(r, s);
                signRect.Offset(1, 1);
                using (SolidBrush brush = new SolidBrush(ct.DarkShade))
                {
                    g.DrawString("?", font, brush, signRect);
                }
                signRect.Offset(-1, -1);
                using (SolidBrush brush2 = new SolidBrush(ct.Foreground.Start))
                {
                    g.DrawString("?", font, brush2, signRect);
                }
            }
            g.SmoothingMode = smoothingMode;
            g.TextRenderingHint = textRenderingHint;
        }

        protected override void PaintMaximize(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            Size s = new Size(11, 9);
            Rectangle signRect = this.GetSignRect(r, s);
            Region clip = g.Clip;
            using (Brush brush = DisplayHelp.CreateBrush(signRect, ct.Foreground))
            {
                using (Pen pen = new Pen(ct.DarkShade))
                {
                    Rectangle rect = new Rectangle(signRect.X + 3, signRect.Y + 3, ct.DarkShade.IsEmpty ? 5 : 4, ct.DarkShade.IsEmpty ? 3 : 2);
                    g.SetClip(rect, CombineMode.Exclude);
                    DisplayHelp.DrawRoundedRectangle(g, pen, brush, signRect.X, signRect.Y, signRect.Width, signRect.Height, 1);
                    g.ResetClip();
                    g.DrawRectangle(pen, rect);
                }
            }
            if (clip != null)
            {
                g.Clip = clip;
                clip.Dispose();
            }
        }

        protected override void PaintMinimize(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            Size s = new Size(11, 5);
            Rectangle signRect = this.GetSignRect(r, s);
            DisplayHelp.DrawRoundedRectangle(g, ct.DarkShade, ct.Foreground, signRect, 1);
        }

        protected override void PaintRestore(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            Size s = new Size(12, 11);
            Rectangle signRect = this.GetSignRect(r, s);
            Region clip = g.Clip;
            using (Brush brush = DisplayHelp.CreateBrush(signRect, ct.Foreground))
            {
                using (Pen pen = new Pen(ct.DarkShade))
                {
                    using (GraphicsPath path = DisplayHelp.GetRoundedRectanglePath(new Rectangle(signRect.X + 5, signRect.Y, 8, 8), 1))
                    {
                        Rectangle rect = new Rectangle(signRect.X + 7, signRect.Y + 4, 4, 2);
                        g.SetClip(rect, CombineMode.Exclude);
                        g.SetClip(new Rectangle(signRect.X, signRect.Y + 3, 8, 8), CombineMode.Exclude);
                        g.FillPath(brush, path);
                        g.DrawPath(pen, path);
                        g.ResetClip();
                        g.DrawRectangle(pen, rect);
                    }
                    using (GraphicsPath path2 = DisplayHelp.GetRoundedRectanglePath(new Rectangle(signRect.X, signRect.Y + 3, 8, 8), 1))
                    {
                        Rectangle rect = new Rectangle(signRect.X + 2, signRect.Y + 7, 4, 2);
                        g.SetClip(rect, CombineMode.Exclude);
                        g.FillPath(brush, path2);
                        g.DrawPath(pen, path2);
                        g.ResetClip();
                        g.DrawRectangle(pen, rect);
                    }
                }
            }
            if (clip != null)
            {
                g.Clip = clip;
                clip.Dispose();
            }
        }
    }
}

