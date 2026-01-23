namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class Office2010BackstageSuperTabItem : SuperTabItemBaseDisplay
    {
        private const int MarkerHeight = 7;
        private const int MarkerWidth = 13;

        public Office2010BackstageSuperTabItem(SuperTabItem tabItem) : base(tabItem)
        {
        }

        private unsafe GraphicsPath BottomTabPath()
        {
            Rectangle displayRectangle = base.TabItem.DisplayRectangle;
            Rectangle* rectanglePtr1 = &displayRectangle;
            rectanglePtr1.Width--;
            Rectangle* rectanglePtr2 = &displayRectangle;
            rectanglePtr2.Height--;
            if (base.TabItem.IsSelected)
            {
                Rectangle* rectanglePtr3 = &displayRectangle;
                rectanglePtr3.Y -= 2;
                Rectangle* rectanglePtr4 = &displayRectangle;
                rectanglePtr4.Height += 2;
            }
            GraphicsPath path = new GraphicsPath();
            Point[] points = new Point[] { new Point(displayRectangle.Right, displayRectangle.Top), new Point(displayRectangle.Right, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Top) };
            path.AddLines(points);
            return path;
        }

        private unsafe void DrawSelMarker(Graphics g, SuperTabItemStateColorTable ct)
        {
            Point[] pointArray;
            Rectangle displayRectangle = base.TabItem.DisplayRectangle;
            switch (base.TabStripItem.TabAlignment)
            {
                case eTabStripAlignment.Left:
                {
                    displayRectangle.X = (displayRectangle.Right - 7) + 2;
                    Rectangle* rectanglePtr2 = &displayRectangle;
                    rectanglePtr2.Y += (displayRectangle.Height - 13) / 2;
                    displayRectangle.Width = 7;
                    displayRectangle.Height = 13;
                    pointArray = new Point[] { new Point(displayRectangle.Right, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Y + 6), new Point(displayRectangle.Right, displayRectangle.Y) };
                    break;
                }
                case eTabStripAlignment.Top:
                {
                    Rectangle* rectanglePtr1 = &displayRectangle;
                    rectanglePtr1.X += (displayRectangle.Width - 13) / 2;
                    displayRectangle.Y = (displayRectangle.Bottom - 7) + 2;
                    displayRectangle.Width = 13;
                    displayRectangle.Height = 7;
                    pointArray = new Point[] { new Point(displayRectangle.X, displayRectangle.Bottom), new Point(displayRectangle.X + 6, displayRectangle.Y), new Point(displayRectangle.Right, displayRectangle.Bottom) };
                    break;
                }
                case eTabStripAlignment.Bottom:
                {
                    Rectangle* rectanglePtr3 = &displayRectangle;
                    rectanglePtr3.X += (displayRectangle.Width - 13) / 2;
                    Rectangle* rectanglePtr4 = &displayRectangle;
                    rectanglePtr4.Y -= 3;
                    displayRectangle.Width = 13;
                    displayRectangle.Height = 7;
                    pointArray = new Point[] { new Point(displayRectangle.X, displayRectangle.Y), new Point(displayRectangle.X + 6, displayRectangle.Bottom), new Point(displayRectangle.Right, displayRectangle.Y) };
                    break;
                }
                default:
                {
                    Rectangle* rectanglePtr5 = &displayRectangle;
                    rectanglePtr5.X -= 3;
                    Rectangle* rectanglePtr6 = &displayRectangle;
                    rectanglePtr6.Y += (displayRectangle.Height - 13) / 2;
                    displayRectangle.Width = 7;
                    displayRectangle.Height = 13;
                    pointArray = new Point[] { new Point(displayRectangle.X, displayRectangle.Y), new Point(displayRectangle.Right, displayRectangle.Y + 6), new Point(displayRectangle.X, displayRectangle.Bottom) };
                    break;
                }
            }
            using (Brush brush = new SolidBrush(ct.SelectionMarker))
            {
                g.FillPolygon(brush, pointArray);
            }
        }

        protected override void DrawTabBorder(Graphics g, GraphicsPath path, SuperTabItemStateColorTable ct)
        {
            base.DrawTabBorder(g, path, ct);
            if (!ct.SelectionMarker.IsEmpty)
            {
                this.DrawSelMarker(g, ct);
            }
        }

        protected override void DrawTabItemBackground(Graphics g, GraphicsPath path, SuperTabItemStateColorTable tabColors)
        {
            Rectangle r = Rectangle.Round(path.GetBounds());
            if ((r.Width > 0) && ((r.Height > 0) && (tabColors.Background.Colors != null)))
            {
                if (tabColors.Background.Colors.Length != 1)
                {
                    base.DrawTabItemGradientBackground(g, path, tabColors, r);
                }
                else
                {
                    base.DrawTabItemSolidBackground(g, path, tabColors, r);
                    if (base.TabItem.IsSelected && !StyleManager.IsMetro(base.TabItem.EffectiveStyle))
                    {
                        this.DrawTabItemHighLight(g, path, tabColors, r);
                    }
                }
            }
        }

        private void DrawTabItemHighLight(Graphics g, GraphicsPath path, SuperTabItemStateColorTable tabColors, Rectangle r)
        {
            Region clip = g.Clip;
            g.SetClip(path, CombineMode.Intersect);
            using (GraphicsPath path2 = new GraphicsPath())
            {
                Rectangle rect = r;
                rect.Inflate(r.Width / 3, r.Height / 3);
                path2.AddEllipse(rect);
                using (PathGradientBrush brush = new PathGradientBrush(path2))
                {
                    brush.CenterPoint = new PointF((float) (r.X + (r.Width / 2)), (float) (r.Bottom - (r.Height / 4)));
                    brush.CenterColor = ControlPaint.LightLight(tabColors.Background.Colors[0]);
                    brush.SurroundColors = new Color[] { Color.Empty };
                    g.FillPath(brush, path2);
                }
            }
            g.Clip = clip;
        }

        private unsafe GraphicsPath LeftTabPath()
        {
            Rectangle displayRectangle = base.TabItem.DisplayRectangle;
            Rectangle* rectanglePtr1 = &displayRectangle;
            rectanglePtr1.Width--;
            Rectangle* rectanglePtr2 = &displayRectangle;
            rectanglePtr2.Height--;
            if (base.TabItem.IsSelected)
            {
                Rectangle* rectanglePtr3 = &displayRectangle;
                rectanglePtr3.Width += 2;
            }
            GraphicsPath path = new GraphicsPath();
            Point[] points = new Point[] { new Point(displayRectangle.Right, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Top), new Point(displayRectangle.Right, displayRectangle.Top) };
            path.AddLines(points);
            return path;
        }

        private unsafe GraphicsPath RightTabPath()
        {
            Rectangle displayRectangle = base.TabItem.DisplayRectangle;
            Rectangle* rectanglePtr1 = &displayRectangle;
            rectanglePtr1.Width--;
            Rectangle* rectanglePtr2 = &displayRectangle;
            rectanglePtr2.Height--;
            if (base.TabItem.IsSelected)
            {
                Rectangle* rectanglePtr3 = &displayRectangle;
                rectanglePtr3.X -= 2;
                Rectangle* rectanglePtr4 = &displayRectangle;
                rectanglePtr4.Width += 2;
            }
            GraphicsPath path = new GraphicsPath();
            Point[] points = new Point[] { new Point(displayRectangle.X, displayRectangle.Top), new Point(displayRectangle.Right, displayRectangle.Top), new Point(displayRectangle.Right, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Bottom) };
            path.AddLines(points);
            return path;
        }

        internal override GraphicsPath TabItemPath()
        {
            GraphicsPath path = base.TabItemPath();
            if (path != null)
            {
                return path;
            }
            switch (base.TabItem.TabAlignment)
            {
                case eTabStripAlignment.Left:
                    return this.LeftTabPath();

                case eTabStripAlignment.Top:
                    return this.TopTabPath();

                case eTabStripAlignment.Bottom:
                    return this.BottomTabPath();
            }
            return this.RightTabPath();
        }

        private unsafe GraphicsPath TopTabPath()
        {
            Rectangle displayRectangle = base.TabItem.DisplayRectangle;
            Rectangle* rectanglePtr1 = &displayRectangle;
            rectanglePtr1.Width--;
            Rectangle* rectanglePtr2 = &displayRectangle;
            rectanglePtr2.Height--;
            if (base.TabItem.IsSelected)
            {
                Rectangle* rectanglePtr3 = &displayRectangle;
                rectanglePtr3.Height += 2;
            }
            GraphicsPath path = new GraphicsPath();
            Point[] points = new Point[] { new Point(displayRectangle.X, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Top), new Point(displayRectangle.Right, displayRectangle.Top), new Point(displayRectangle.Right, displayRectangle.Bottom) };
            path.AddLines(points);
            return path;
        }
    }
}

