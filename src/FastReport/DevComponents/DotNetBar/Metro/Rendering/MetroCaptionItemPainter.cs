namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;

    internal class MetroCaptionItemPainter : Office2007SystemCaptionItemPainter
    {
        internal static Color GetDisabledColor(Color color) => 
            !color.IsEmpty ? Color.FromArgb(0x80, color) : color;

        protected override Rectangle GetSignRect(Rectangle r, Size s) => 
            (r.Height >= 10) ? new Rectangle(r.X + ((r.Width - s.Width) / 2), ((r.Bottom - (r.Height / 4)) - s.Height) - 3, s.Width, s.Height) : Rectangle.Empty;

        protected override void PaintClose(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            SmoothingMode smoothingMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.Default;
            Size s = new Size(8, 8);
            Rectangle signRect = this.GetSignRect(r, s);
            signRect.Offset(0, -1);
            if (isEnabled)
            {
                using (Pen pen = new Pen(ct.Foreground.Start, 2f))
                {
                    g.DrawLine(pen, signRect.X, signRect.Y, signRect.Right, signRect.Bottom);
                    g.DrawLine(pen, signRect.Right, signRect.Y, signRect.X, signRect.Bottom);
                }
            }
            else
            {
                using (Pen pen2 = new Pen(GetDisabledColor(ct.Foreground.Start), 2f))
                {
                    g.DrawLine(pen2, signRect.X, signRect.Y, signRect.Right, signRect.Bottom);
                    g.DrawLine(pen2, signRect.Right, signRect.Y, signRect.X, signRect.Bottom);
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
                using (SolidBrush brush = new SolidBrush(isEnabled ? ct.DarkShade : GetDisabledColor(ct.DarkShade)))
                {
                    g.DrawString("?", font, brush, signRect);
                }
                signRect.Offset(-1, -1);
                using (SolidBrush brush2 = new SolidBrush(isEnabled ? ct.Foreground.Start : GetDisabledColor(ct.Foreground.Start)))
                {
                    g.DrawString("?", font, brush2, signRect);
                }
            }
            g.SmoothingMode = smoothingMode;
            g.TextRenderingHint = textRenderingHint;
        }

        protected override void PaintMaximize(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            Size s = new Size(10, 10);
            Rectangle signRect = this.GetSignRect(r, s);
            Region clip = g.Clip;
            Rectangle rect = new Rectangle(signRect.X + 1, signRect.Y + 3, ct.DarkShade.IsEmpty ? 8 : 7, ct.DarkShade.IsEmpty ? 6 : 5);
            g.SetClip(rect, CombineMode.Exclude);
            if (isEnabled)
            {
                DisplayHelp.FillRectangle(g, signRect, ct.Foreground);
            }
            else
            {
                DisplayHelp.FillRectangle(g, signRect, GetDisabledColor(ct.Foreground.Start), GetDisabledColor(ct.Foreground.End), ct.Foreground.GradientAngle);
            }
            if (clip != null)
            {
                g.Clip = clip;
                clip.Dispose();
            }
        }

        protected override void PaintMinimize(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            Size s = new Size(9, 2);
            Rectangle signRect = this.GetSignRect(r, s);
            if (isEnabled)
            {
                DisplayHelp.FillRectangle(g, signRect, ct.Foreground);
            }
            else
            {
                DisplayHelp.FillRectangle(g, signRect, GetDisabledColor(ct.Foreground.Start), GetDisabledColor(ct.Foreground.End), ct.Foreground.GradientAngle);
            }
        }

        protected override void PaintRestore(Graphics g, Rectangle r, Office2007SystemButtonStateColorTable ct, bool isEnabled)
        {
            SmoothingMode smoothingMode = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.None;
            Size s = new Size(10, 10);
            Rectangle signRect = this.GetSignRect(r, s);
            Region clip = g.Clip;
            if (!isEnabled)
            {
                LinearGradientColorTable table1 = new LinearGradientColorTable(GetDisabledColor(ct.Foreground.Start), GetDisabledColor(ct.Foreground.End), ct.Foreground.GradientAngle);
            }
            else
            {
                LinearGradientColorTable foreground = ct.Foreground;
            }
            using (Brush brush = DisplayHelp.CreateBrush(signRect, ct.Foreground))
            {
                Rectangle rect = new Rectangle(signRect.X + 4, signRect.Y + 2, 6, 4);
                g.SetClip(rect, CombineMode.Exclude);
                g.SetClip(new Rectangle(signRect.X + 1, signRect.Y + 5, 6, 4), CombineMode.Exclude);
                g.FillRectangle(brush, signRect.X + 3, signRect.Y, 8, 7);
                g.ResetClip();
                rect = new Rectangle(signRect.X + 1, signRect.Y + 5, 6, 4);
                g.SetClip(rect, CombineMode.Exclude);
                g.FillRectangle(brush, signRect.X, signRect.Y + 3, 8, 7);
                g.ResetClip();
            }
            if (clip != null)
            {
                g.Clip = clip;
                clip.Dispose();
            }
            g.SmoothingMode = smoothingMode;
        }
    }
}

