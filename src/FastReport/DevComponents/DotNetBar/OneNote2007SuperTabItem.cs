namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    public class OneNote2007SuperTabItem : SuperTabItemBaseDisplay
    {
        private const int Radius = 10;

        public OneNote2007SuperTabItem(SuperTabItem tabItem) : base(tabItem)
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
            int num = base.TabStripItem.TabDisplay.TabOverlap + (base.TabStripItem.TabDisplay.TabSpacing * 2);
            Rectangle rect = new Rectangle(displayRectangle.X, displayRectangle.Bottom - 10, 10, 10);
            path.AddLine(displayRectangle.Right, displayRectangle.Top, displayRectangle.Right - num, displayRectangle.Bottom);
            path.AddArc(rect, 90f, 90f);
            path.AddLine(displayRectangle.X, displayRectangle.Bottom - 10, displayRectangle.X, displayRectangle.Top);
            return path;
        }

        internal override unsafe Rectangle ContentRectangle()
        {
            Rectangle displayRectangle = base.TabItem.DisplayRectangle;
            int num = base.TabStripItem.TabDisplay.TabOverlap + base.TabStripItem.TabDisplay.TabSpacing;
            if (base.TabStripItem.IsVertical)
            {
                Rectangle* rectanglePtr1 = &displayRectangle;
                rectanglePtr1.Height -= num;
            }
            else
            {
                Rectangle* rectanglePtr2 = &displayRectangle;
                rectanglePtr2.Width -= num;
            }
            return displayRectangle;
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
            int num = base.TabStripItem.TabDisplay.TabOverlap + base.TabStripItem.TabDisplay.TabSpacing;
            Rectangle rect = new Rectangle(displayRectangle.X, displayRectangle.Top, 10, 10);
            path.AddLine(displayRectangle.Right, displayRectangle.Top, displayRectangle.X + 10, displayRectangle.Top);
            path.AddArc(rect, -90f, -90f);
            path.AddLine(displayRectangle.X, displayRectangle.Top + 10, displayRectangle.X, displayRectangle.Bottom - num);
            path.AddLine(displayRectangle.X, displayRectangle.Bottom - num, displayRectangle.Right, displayRectangle.Bottom);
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
            int num = base.TabStripItem.TabDisplay.TabOverlap + base.TabStripItem.TabDisplay.TabSpacing;
            if (!base.TabStripItem.HorizontalText)
            {
                num += base.TabStripItem.TabDisplay.TabSpacing;
            }
            Rectangle rect = new Rectangle(displayRectangle.Right - 10, displayRectangle.Top, 10, 10);
            path.AddLine(displayRectangle.X, displayRectangle.Top, displayRectangle.Right - 10, displayRectangle.Top);
            path.AddArc(rect, 270f, 90f);
            path.AddLine(displayRectangle.Right, displayRectangle.Top + 10, displayRectangle.Right, displayRectangle.Bottom - num);
            path.AddLine(displayRectangle.Right, displayRectangle.Bottom - num, displayRectangle.X, displayRectangle.Bottom);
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
            int num = base.TabStripItem.TabDisplay.TabOverlap + (base.TabStripItem.TabDisplay.TabSpacing * 2);
            Rectangle rect = new Rectangle(displayRectangle.X, displayRectangle.Y, 10, 10);
            path.AddLine(displayRectangle.X, displayRectangle.Bottom, displayRectangle.X, displayRectangle.Top + 10);
            path.AddArc(rect, 180f, 90f);
            path.AddLine(displayRectangle.Right - num, displayRectangle.Top, displayRectangle.Right, displayRectangle.Bottom);
            return path;
        }
    }
}

