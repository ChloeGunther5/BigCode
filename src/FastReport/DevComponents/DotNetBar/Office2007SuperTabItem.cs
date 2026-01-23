namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public class Office2007SuperTabItem : SuperTabItemBaseDisplay
    {
        private const int Radius = 4;

        public Office2007SuperTabItem(SuperTabItem tabItem) : base(tabItem)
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
            Rectangle rect = new Rectangle(displayRectangle.Right - 4, displayRectangle.Bottom - 4, 4, 4);
            path.AddLine(displayRectangle.Right, displayRectangle.Top, displayRectangle.Right, displayRectangle.Bottom - 4);
            path.AddArc(rect, 0f, 90f);
            path.AddLine(displayRectangle.Right - 4, displayRectangle.Bottom, displayRectangle.X + 4, displayRectangle.Bottom);
            rect.X = displayRectangle.X;
            path.AddArc(rect, 90f, 90f);
            path.AddLine(displayRectangle.X, displayRectangle.Bottom - 4, displayRectangle.X, displayRectangle.Top);
            return path;
        }

        private unsafe GraphicsPath LeftTabPath()
        {
            Rectangle displayRectangle = base.TabItem.DisplayRectangle;
            Rectangle* rectanglePtr1 = &displayRectangle;
            rectanglePtr1.Height--;
            Rectangle* rectanglePtr2 = &displayRectangle;
            rectanglePtr2.Width--;
            if (base.TabItem.IsSelected)
            {
                Rectangle* rectanglePtr3 = &displayRectangle;
                rectanglePtr3.Width += 2;
            }
            GraphicsPath path = new GraphicsPath();
            Rectangle rect = new Rectangle(displayRectangle.X, displayRectangle.Bottom - 4, 4, 4);
            path.AddLine(displayRectangle.Right, displayRectangle.Bottom, displayRectangle.X + 4, displayRectangle.Bottom);
            path.AddArc(rect, 90f, 90f);
            path.AddLine(displayRectangle.X, displayRectangle.Bottom - 4, displayRectangle.X, displayRectangle.Top + 4);
            rect.Y = displayRectangle.Y;
            path.AddArc(rect, 180f, 90f);
            path.AddLine(displayRectangle.X + 4, displayRectangle.Top, displayRectangle.Right, displayRectangle.Top);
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
            Rectangle rect = new Rectangle(displayRectangle.Right - 4, displayRectangle.Top, 4, 4);
            path.AddLine(displayRectangle.X, displayRectangle.Top, displayRectangle.Right - 4, displayRectangle.Top);
            path.AddArc(rect, 270f, 90f);
            path.AddLine(displayRectangle.Right, displayRectangle.Top + 4, displayRectangle.Right, displayRectangle.Bottom - 4);
            rect.Y = displayRectangle.Bottom - 4;
            path.AddArc(rect, 0f, 90f);
            path.AddLine(displayRectangle.Right - 4, displayRectangle.Bottom, displayRectangle.X, displayRectangle.Bottom);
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
            if (base.TabItem.IsSelected)
            {
                Rectangle* rectanglePtr2 = &displayRectangle;
                rectanglePtr2.Height += 2;
            }
            GraphicsPath path = new GraphicsPath();
            Rectangle rect = new Rectangle(displayRectangle.X, displayRectangle.Y, 4, 4);
            path.AddLine(displayRectangle.X, displayRectangle.Bottom, displayRectangle.X, displayRectangle.Top + 4);
            path.AddArc(rect, 180f, 90f);
            path.AddLine(displayRectangle.X + 4, displayRectangle.Top, displayRectangle.Right - 4, displayRectangle.Top);
            rect.X = displayRectangle.Right - 4;
            path.AddArc(rect, 270f, 90f);
            path.AddLine(displayRectangle.Right, displayRectangle.Top + 4, displayRectangle.Right, displayRectangle.Bottom);
            return path;
        }
    }
}

