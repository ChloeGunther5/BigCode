namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    internal abstract class SplitterPainter
    {
        private int m_ArrowSize = 6;

        protected LinearGradientBrush CreateLinearGradientBrush(Rectangle r, Color color1, Color color2, float gradientAngle) => 
            new LinearGradientBrush(new Rectangle(r.X - 1, r.Y - 1, r.Width + 1, r.Height + 1), color1, color2, gradientAngle);

        protected eTriangleDirection GetDirection(SplitterPaintInfo info)
        {
            if (((info.Dock == DockStyle.Top) && info.Expanded) || ((info.Dock == DockStyle.Bottom) && !info.Expanded))
            {
                return eTriangleDirection.Top;
            }
            if (((info.Dock == DockStyle.Top) && !info.Expanded) || ((info.Dock == DockStyle.Bottom) && info.Expanded))
            {
                return eTriangleDirection.Bottom;
            }
            if (((info.Dock == DockStyle.Left) && info.Expanded) || ((info.Dock == DockStyle.Right) && !info.Expanded))
            {
                return eTriangleDirection.Left;
            }
            return eTriangleDirection.Right;
        }

        public virtual void Paint(SplitterPaintInfo info)
        {
        }

        protected virtual void PaintArrow(Point p, SplitterPaintInfo info)
        {
            GraphicsPath path = UIGraphics.GetTrianglePath(p, this.ArrowSize, this.GetDirection(info));
            if (!info.Colors.ExpandFillColor.IsEmpty)
            {
                using (SolidBrush brush = new SolidBrush(info.Colors.ExpandFillColor))
                {
                    info.Graphics.FillPath(brush, path);
                }
            }
            if (!info.Colors.ExpandLineColor.IsEmpty)
            {
                using (Pen pen = new Pen(info.Colors.ExpandLineColor, 1f))
                {
                    info.Graphics.DrawPath(pen, path);
                }
            }
            path.Dispose();
        }

        protected virtual void PaintBackground(SplitterPaintInfo info)
        {
            int backColorGradientAngle = info.Colors.BackColorGradientAngle;
            Rectangle displayRectangle = info.DisplayRectangle;
            if ((info.Dock == DockStyle.Top) || (info.Dock == DockStyle.Bottom))
            {
                backColorGradientAngle += 90;
            }
            if (info.Colors.BackColor2.IsEmpty)
            {
                using (SolidBrush brush = new SolidBrush(info.Colors.BackColor))
                {
                    info.Graphics.FillRectangle(brush, displayRectangle);
                }
            }
            else
            {
                using (LinearGradientBrush brush2 = this.CreateLinearGradientBrush(displayRectangle, info.Colors.BackColor, info.Colors.BackColor2, (float) backColorGradientAngle))
                {
                    info.Graphics.FillRectangle(brush2, displayRectangle);
                }
            }
        }

        protected int ArrowSize
        {
            get => 
                this.m_ArrowSize;
            set => 
                this.m_ArrowSize = value;
        }
    }
}

