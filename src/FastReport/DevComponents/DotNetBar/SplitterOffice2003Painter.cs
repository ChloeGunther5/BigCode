namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    internal class SplitterOffice2003Painter : SplitterPainter
    {
        public override void Paint(SplitterPaintInfo info)
        {
            int num = 8;
            Rectangle displayRectangle = info.DisplayRectangle;
            Graphics graphics = info.Graphics;
            SplitterColors colors = info.Colors;
            this.PaintBackground(info);
            if ((info.Dock != DockStyle.Top) && (info.Dock != DockStyle.Bottom))
            {
                Point point3 = new Point(displayRectangle.X + ((displayRectangle.Width - 4) / 2), displayRectangle.Y + ((displayRectangle.Height - 0x22) / 2));
                using (SolidBrush brush3 = new SolidBrush(colors.GripLightColor))
                {
                    int y = point3.Y;
                    int x = point3.X + 1;
                    for (int i = 0; i < 9; i++)
                    {
                        graphics.FillRectangle(brush3, x, y, 2, 2);
                        y += 4;
                    }
                }
                using (SolidBrush brush4 = new SolidBrush(colors.GripDarkColor))
                {
                    int y = point3.Y - 1;
                    int x = point3.X;
                    for (int i = 0; i < 9; i++)
                    {
                        graphics.FillRectangle(brush4, x, y, 2, 2);
                        y += 4;
                    }
                }
                if (info.Expandable)
                {
                    Point p = new Point(displayRectangle.X + ((displayRectangle.Width - (base.ArrowSize / 2)) / 2), ((displayRectangle.Y + ((displayRectangle.Height - 0x24) / 2)) - base.ArrowSize) - num);
                    this.PaintArrow(p, info);
                    p.Offset(0, (0x24 + (num * 2)) + base.ArrowSize);
                    this.PaintArrow(p, info);
                }
            }
            else
            {
                Point point = new Point((displayRectangle.X + ((displayRectangle.Width - 0x22) / 2)) - 1, displayRectangle.Y + ((displayRectangle.Height - 4) / 2));
                using (SolidBrush brush = new SolidBrush(colors.GripLightColor))
                {
                    int x = point.X + 1;
                    int y = point.Y + 1;
                    for (int i = 0; i < 9; i++)
                    {
                        graphics.FillRectangle(brush, x, y, 2, 2);
                        x += 4;
                    }
                }
                using (SolidBrush brush2 = new SolidBrush(colors.GripDarkColor))
                {
                    int x = point.X;
                    int y = point.Y;
                    for (int i = 0; i < 9; i++)
                    {
                        graphics.FillRectangle(brush2, x, y, 2, 2);
                        x += 4;
                    }
                }
                if (info.Expandable)
                {
                    Point p = new Point(((displayRectangle.X + ((displayRectangle.Width - 0x24) / 2)) - base.ArrowSize) - num, displayRectangle.Y + ((displayRectangle.Height - (base.ArrowSize / 2)) / 2));
                    this.PaintArrow(p, info);
                    p.Offset((0x24 + (num * 2)) + base.ArrowSize, 0);
                    this.PaintArrow(p, info);
                }
            }
        }
    }
}

