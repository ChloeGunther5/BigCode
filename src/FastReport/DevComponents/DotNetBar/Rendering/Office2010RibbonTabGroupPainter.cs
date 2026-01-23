namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class Office2010RibbonTabGroupPainter : Office2007RibbonTabGroupPainter
    {
        protected override unsafe Rectangle GetTextBounds(RibbonTabGroupRendererEventArgs e)
        {
            Rectangle bounds = e.Bounds;
            Rectangle* rectanglePtr1 = &bounds;
            rectanglePtr1.Y += 6;
            Rectangle* rectanglePtr2 = &bounds;
            rectanglePtr2.Height -= 6;
            return bounds;
        }

        protected override eTextFormat GetTextFormat() => 
            eTextFormat.Default;

        protected override ThemeTextFormat GetThemeFormat() => 
            ThemeTextFormat.EndEllipsis | ThemeTextFormat.SingleLine | ThemeTextFormat.Center;

        protected override Themes.RECT GetThemeTextBounds(Rectangle rect) => 
            new Themes.RECT(new Rectangle(0, 6, rect.Width, rect.Height - 6));

        protected override unsafe void PaintTabGroupBackground(Graphics g, Office2007RibbonTabGroupColorTable colorTable, Rectangle bounds, Rectangle groupBounds, bool glassEnabled)
        {
            if (colorTable != null)
            {
                Rectangle rectangle = bounds;
                Rectangle* rectanglePtr1 = &rectangle;
                rectanglePtr1.Height -= 2;
                Rectangle r = rectangle;
                Rectangle* rectanglePtr2 = &r;
                rectanglePtr2.Width--;
                Rectangle* rectanglePtr3 = &r;
                rectanglePtr3.Height--;
                DisplayHelp.FillRectangle(g, r, colorTable.Background);
                rectangle = bounds;
                SmoothingMode smoothingMode = g.SmoothingMode;
                g.SmoothingMode = SmoothingMode.Default;
                Rectangle rectangle3 = groupBounds;
                if (!colorTable.Border.IsEmpty)
                {
                    Rectangle* rectanglePtr4 = &rectangle;
                    rectanglePtr4.Height += 0x12;
                    using (SolidBrush brush = new SolidBrush(colorTable.Border.Start))
                    {
                        g.FillRectangle(brush, rectangle3.X + 1, rectangle3.Y, rectangle3.Width - 2, 4);
                    }
                    DisplayHelp.FillRectangle(g, new Rectangle(rectangle3.X + 1, rectangle.Y, 1, rectangle.Height), colorTable.Border);
                    DisplayHelp.FillRectangle(g, new Rectangle(rectangle3.Right - 1, rectangle.Y, 1, rectangle.Height), colorTable.Border);
                    using (Pen pen = new Pen(Color.FromArgb(0x5c, Color.White)))
                    {
                        g.DrawLine(pen, rectangle3.X, rectangle.Y, rectangle3.X, rectangle.Height - 2);
                        g.DrawLine(pen, rectangle3.Right, rectangle.Y, rectangle3.Right, rectangle.Height - 2);
                    }
                }
                g.SmoothingMode = smoothingMode;
            }
        }
    }
}

