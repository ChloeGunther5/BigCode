namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public class VS2008DockSuperTabItem : SuperTabItemBaseDisplay
    {
        public VS2008DockSuperTabItem(SuperTabItem tabItem) : base(tabItem)
        {
        }

        internal override void ApplyPredefinedColor(SuperTabPanelItemColorTable pct)
        {
            if (base.TabItem.PredefinedColor != eTabItemColor.Default)
            {
                SuperTabPanelItemColorTable predefinedPanelColors = SuperTabStyleColorFactory.GetPredefinedPanelColors(base.TabItem.PredefinedColor, ColorFactory.Empty);
                pct.Background = predefinedPanelColors.Background;
                pct.InnerBorder = pct.Background.Colors[pct.Background.Colors.Length - 1];
                pct.OuterBorder = predefinedPanelColors.OuterBorder;
            }
        }

        internal override void ApplyPredefinedColor(eTabState tabState, SuperTabItemStateColorTable sct)
        {
            if (base.TabItem.PredefinedColor != eTabItemColor.Default)
            {
                SuperTabItemColorTable predefinedTabColors = SuperTabStyleColorFactory.GetPredefinedTabColors(base.TabItem.PredefinedColor, ColorFactory.Empty);
                SuperTabItemStateColorTable normal = predefinedTabColors.Default.Normal;
                switch (tabState)
                {
                    case eTabState.Selected:
                        normal = predefinedTabColors.Default.Selected;
                        normal.InnerBorder = Color.Empty;
                        break;

                    case eTabState.MouseOver:
                        normal = predefinedTabColors.Default.MouseOver;
                        break;

                    case eTabState.SelectedMouseOver:
                        normal = predefinedTabColors.Default.SelectedMouseOver;
                        break;

                    default:
                        break;
                }
                sct.InnerBorder = normal.InnerBorder;
                sct.OuterBorder = normal.OuterBorder;
                sct.Background = normal.Background;
            }
        }

        private unsafe GraphicsPath BottomTabPath()
        {
            GraphicsPath path = new GraphicsPath();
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
            Point[] points = new Point[] { new Point(displayRectangle.Right, displayRectangle.Top), new Point(displayRectangle.Right, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Top) };
            path.AddLines(points);
            return path;
        }

        private unsafe GraphicsPath LeftTabPath()
        {
            GraphicsPath path = new GraphicsPath();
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
            Point[] points = new Point[] { new Point(displayRectangle.Right, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Top), new Point(displayRectangle.Right, displayRectangle.Top) };
            path.AddLines(points);
            return path;
        }

        private unsafe GraphicsPath RightTabPath()
        {
            GraphicsPath path = new GraphicsPath();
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
            GraphicsPath path = new GraphicsPath();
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
            Point[] points = new Point[] { new Point(displayRectangle.X, displayRectangle.Bottom), new Point(displayRectangle.X, displayRectangle.Top), new Point(displayRectangle.Right, displayRectangle.Top), new Point(displayRectangle.Right, displayRectangle.Bottom) };
            path.AddLines(points);
            return path;
        }
    }
}

