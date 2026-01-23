namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.UI.ContentManager;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.InteropServices;

    internal class SuperTabStripBaseDisplay
    {
        private const int MarkerSize = 10;
        private int _TabHeight;
        private SuperTabStripItem _TabStripItem;
        private SerialContentLayoutManager _ContentManager;
        private SuperTabItemLayoutManager _BlockManager;
        private SuperTabColorTable _DefaultColorTable;
        private Bitmap _CloseButton;
        private Color _CloseButtonColor;
        private Bitmap _MenuButton1;
        private Bitmap _MenuButton2;
        private Color _MenuButtonColor;
        private Bitmap _TopInsertMarker;
        private Bitmap _LeftInsertMarker;
        private Color _InsertMarkerColor;

        public SuperTabStripBaseDisplay(SuperTabStripItem tabStripItem)
        {
            this._TabStripItem = tabStripItem;
            this._ContentManager = new SerialContentLayoutManager();
            this._ContentManager.NextPosition += new LayoutManagerPositionEventHandler(this.ContentManagerNextPosition);
            this._BlockManager = new SuperTabItemLayoutManager(tabStripItem);
            this._DefaultColorTable = SuperTabStyleColorFactory.GetColorTable(tabStripItem.TabStyle, ColorFactory.Empty);
        }

        internal virtual void AddDefaultPadding(ref Size size)
        {
            size.Width += this._TabStripItem.TabHorizontalSpacing * 2;
            size.Height += this._TabStripItem.TabVerticalSpacing * 2;
        }

        private bool AllItemsVisible()
        {
            bool flag;
            using (IEnumerator enumerator = this.Tabs.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        BaseItem current = (BaseItem) enumerator.Current;
                        if (!current.Visible || current.Displayed)
                        {
                            continue;
                        }
                        flag = false;
                    }
                    else
                    {
                        return true;
                    }
                    break;
                }
            }
            return flag;
        }

        private void ContentManagerNextPosition(object sender, LayoutManagerPositionEventArgs e)
        {
            this.NextBlockPosition(e);
        }

        public virtual Bitmap CreateCloseButton(Graphics g)
        {
            Bitmap image = new Bitmap(0x10, 0x10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.SmoothingMode = g.SmoothingMode;
                using (Pen pen = new Pen(this._CloseButtonColor, 2f))
                {
                    graphics.DrawLine(pen, new Point(3, 3), new Point(11, 11));
                    graphics.DrawLine(pen, new Point(11, 3), new Point(3, 11));
                }
            }
            return image;
        }

        private Bitmap CreateLeftInsertMarker(Graphics g)
        {
            Bitmap image = new Bitmap(10, 10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.SmoothingMode = g.SmoothingMode;
                using (GraphicsPath path = new GraphicsPath())
                {
                    Point[] points = new Point[9];
                    points[0] = new Point(0, 6);
                    points[1] = new Point(5, 6);
                    points[2] = new Point(5, 9);
                    points[3] = new Point(9, 5);
                    points[4] = new Point(9, 4);
                    points[5] = new Point(5, 0);
                    points[6] = new Point(5, 3);
                    points[7] = new Point(0, 3);
                    points[8] = new Point(0, 6);
                    path.AddPolygon(points);
                    path.CloseFigure();
                    Color color = Color.FromArgb(200, this._InsertMarkerColor);
                    using (SolidBrush brush = new SolidBrush(color))
                    {
                        graphics.FillPath(brush, path);
                    }
                    using (Pen pen = new Pen(color))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }
            }
            return image;
        }

        public virtual Bitmap CreateMenuButton1(Graphics g)
        {
            Bitmap image = new Bitmap(0x10, 0x10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.SmoothingMode = g.SmoothingMode;
                using (GraphicsPath path = this.GetMenuButtonPath1())
                {
                    using (Brush brush = new SolidBrush(this._MenuButtonColor))
                    {
                        graphics.FillPath(brush, path);
                    }
                    using (Pen pen = new Pen(this._MenuButtonColor))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }
            }
            return image;
        }

        public virtual Bitmap CreateMenuButton2(Graphics g)
        {
            Bitmap image = new Bitmap(0x10, 0x10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                graphics.SmoothingMode = g.SmoothingMode;
                using (GraphicsPath path = this.GetMenuButtonPath2())
                {
                    using (Brush brush = new SolidBrush(this._MenuButtonColor))
                    {
                        graphics.FillPath(brush, path);
                    }
                    using (Pen pen = new Pen(this._MenuButtonColor))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }
            }
            return image;
        }

        private Bitmap CreateTopInsertMarker(Graphics g)
        {
            Bitmap image = new Bitmap(10, 10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                graphics.SmoothingMode = g.SmoothingMode;
                using (GraphicsPath path = new GraphicsPath())
                {
                    Point[] points = new Point[9];
                    points[0] = new Point(6, 0);
                    points[1] = new Point(6, 5);
                    points[2] = new Point(9, 5);
                    points[3] = new Point(5, 9);
                    points[4] = new Point(4, 9);
                    points[5] = new Point(0, 5);
                    points[6] = new Point(3, 5);
                    points[7] = new Point(3, 0);
                    points[8] = new Point(6, 0);
                    path.AddPolygon(points);
                    path.CloseFigure();
                    Color color = Color.FromArgb(200, this._InsertMarkerColor);
                    using (SolidBrush brush = new SolidBrush(color))
                    {
                        graphics.FillPath(brush, path);
                    }
                    using (Pen pen = new Pen(color))
                    {
                        graphics.DrawPath(pen, path);
                    }
                }
            }
            return image;
        }

        protected virtual unsafe void DrawBackground(ItemPaintArgs p, SuperTabColorTable ct)
        {
            Graphics graphics = p.Graphics;
            Rectangle displayRectangle = this._TabStripItem.DisplayRectangle;
            int gradientAngle = ct.Background.GradientAngle;
            switch (this._TabStripItem.TabAlignment)
            {
                case eTabStripAlignment.Left:
                    gradientAngle += -90;
                    break;

                case eTabStripAlignment.Right:
                {
                    gradientAngle += 90;
                    Rectangle* rectanglePtr2 = &displayRectangle;
                    rectanglePtr2.X--;
                    break;
                }
                case eTabStripAlignment.Bottom:
                {
                    gradientAngle += 180;
                    Rectangle* rectanglePtr1 = &displayRectangle;
                    rectanglePtr1.Y--;
                    break;
                }
                default:
                    break;
            }
            using (Brush brush = ct.Background.GetBrush(displayRectangle, gradientAngle))
            {
                if (brush != null)
                {
                    graphics.FillRectangle(brush, displayRectangle);
                }
            }
        }

        private void DrawLeftInsertMarker(Graphics g)
        {
            Bitmap leftInsertMarker = this.GetLeftInsertMarker(g);
            g.DrawImageUnscaled(leftInsertMarker, this.GetLeftInsertRect());
        }

        protected virtual void DrawStripBorder(ItemPaintArgs p, SuperTabColorTable ct)
        {
            Graphics graphics = p.Graphics;
            SuperTabItem selectedTab = this.TabStripItem.SelectedTab;
            Rectangle bounds = this.TabStripItem.Bounds;
            Rectangle rectangle2 = (selectedTab != null) ? selectedTab.DisplayRectangle : Rectangle.Empty;
            Color innerBorder = ct.InnerBorder;
            Color outerBorder = ct.OuterBorder;
            if ((selectedTab != null) && SuperTabStyleColorFactory.IsOfficeMobile2014Color(selectedTab.PredefinedColor))
            {
                SuperTabLinearGradientColorTable predefinedSelectedBackground = SuperTabStyleColorFactory.GetPredefinedSelectedBackground(selectedTab.PredefinedColor, new ColorFactory());
                innerBorder = ((predefinedSelectedBackground.Colors == null) || (predefinedSelectedBackground.Colors.Length <= 0)) ? Color.DimGray : predefinedSelectedBackground.Colors[predefinedSelectedBackground.Colors.Length - 1];
                outerBorder = innerBorder;
            }
            using (Pen pen = new Pen(innerBorder))
            {
                using (Pen pen2 = new Pen(outerBorder))
                {
                    int num;
                    int num2;
                    this.GetBorderLines(out num, out num2);
                    switch (this.TabStripItem.TabAlignment)
                    {
                        case eTabStripAlignment.Left:
                        case eTabStripAlignment.Right:
                            if (rectangle2.Y > 0)
                            {
                                graphics.DrawLine(pen, num, bounds.Y, num, rectangle2.Y + 1);
                                graphics.DrawLine(pen2, num2, bounds.Y, num2, rectangle2.Y);
                            }
                            if (rectangle2.Bottom < bounds.Bottom)
                            {
                                graphics.DrawLine(pen, num, rectangle2.Bottom - 2, num, bounds.Bottom - 1);
                                graphics.DrawLine(pen2, num2, rectangle2.Bottom - 1, num2, bounds.Bottom - 1);
                            }
                            graphics.DrawLine(pen2, num, bounds.Y, num2, bounds.Y);
                            graphics.DrawLine(pen2, num, bounds.Bottom - 1, num2, bounds.Bottom - 1);
                            break;

                        case eTabStripAlignment.Top:
                        case eTabStripAlignment.Bottom:
                            if (rectangle2.X > bounds.X)
                            {
                                graphics.DrawLine(pen, bounds.X, num, rectangle2.X + 1, num);
                                graphics.DrawLine(pen2, bounds.X, num2, rectangle2.X, num2);
                            }
                            if (rectangle2.Right < bounds.Right)
                            {
                                graphics.DrawLine(pen, rectangle2.Right - 2, num, bounds.Right - 1, num);
                                graphics.DrawLine(pen2, rectangle2.Right, num2, bounds.Right - 2, num2);
                            }
                            graphics.DrawLine(pen2, bounds.X, num2, bounds.X, num);
                            graphics.DrawLine(pen2, bounds.Right - 1, num2, bounds.Right - 1, num);
                            break;

                        default:
                            break;
                    }
                }
            }
        }

        private void DrawTabInsertMarker(ItemPaintArgs p, SuperTabColorTable ct)
        {
            if (this._TabStripItem.InsertTab != null)
            {
                if (this._InsertMarkerColor != ct.InsertMarker)
                {
                    if (this._TopInsertMarker != null)
                    {
                        this._TopInsertMarker.Dispose();
                        this._TopInsertMarker = null;
                    }
                    if (this._LeftInsertMarker != null)
                    {
                        this._LeftInsertMarker.Dispose();
                        this._LeftInsertMarker = null;
                    }
                    this._InsertMarkerColor = ct.InsertMarker;
                }
                switch (this._TabStripItem.TabAlignment)
                {
                    case eTabStripAlignment.Left:
                    case eTabStripAlignment.Right:
                        this.DrawLeftInsertMarker(p.Graphics);
                        break;

                    case eTabStripAlignment.Top:
                    case eTabStripAlignment.Bottom:
                        this.DrawTopInsertMarker(p.Graphics);
                        return;

                    default:
                        return;
                }
            }
        }

        protected virtual void DrawTabs(ItemPaintArgs p)
        {
            for (int i = this.Tabs.Count - 1; i >= 0; i--)
            {
                BaseItem item = this.Tabs[i];
                if ((item != null) && (item.Displayed && p.ClipRectangle.IntersectsWith(item.DisplayRectangle)))
                {
                    SuperTabItem item2 = item as SuperTabItem;
                    if ((item2 == null) || !item2.IsSelected)
                    {
                        item.Paint(p);
                    }
                }
            }
            if ((this.SelectedTab != null) && this.SelectedTab.Displayed)
            {
                this.SelectedTab.Paint(p);
            }
            for (int j = this.Tabs.Count - 1; j >= 0; j--)
            {
                BaseItem item3 = this.Tabs[j];
                if ((item3 != null) && item3.Displayed)
                {
                    item3.DrawInsertMarker(p.Graphics);
                }
            }
        }

        private void DrawTopInsertMarker(Graphics g)
        {
            Bitmap topInsertMarker = this.GetTopInsertMarker(g);
            g.DrawImageUnscaled(topInsertMarker, this.GetTopInsertRect());
        }

        private void GetBorderLines(out int inner, out int outer)
        {
            Rectangle bounds = this.TabStripItem.Bounds;
            switch (this.TabStripItem.TabAlignment)
            {
                case eTabStripAlignment.Left:
                    inner = bounds.Right - 1;
                    outer = bounds.Right - 2;
                    return;

                case eTabStripAlignment.Top:
                    inner = bounds.Bottom - 1;
                    outer = bounds.Bottom - 2;
                    return;

                case eTabStripAlignment.Bottom:
                    inner = bounds.Y;
                    outer = bounds.Y + 1;
                    return;
            }
            inner = bounds.X;
            outer = bounds.X + 1;
        }

        public Bitmap GetCloseButton(Graphics g, Color color)
        {
            if ((color != this._CloseButtonColor) && (this._CloseButton != null))
            {
                this._CloseButton.Dispose();
                this._CloseButton = null;
            }
            this._CloseButtonColor = color;
            this._CloseButton ??= this.CreateCloseButton(g);
            return this._CloseButton;
        }

        internal virtual SuperTabColorTable GetColorTable()
        {
            SuperTabColorTable tabStripColor = this.TabStripItem.TabStripColor;
            SuperTabColorTable table2 = (SuperTabColorTable) this._DefaultColorTable.Clone();
            if (tabStripColor != null)
            {
                if (!tabStripColor.Background.IsEmpty)
                {
                    table2.Background = tabStripColor.Background;
                }
                if (tabStripColor.InnerBorder != Color.Empty)
                {
                    table2.InnerBorder = tabStripColor.InnerBorder;
                }
                if (tabStripColor.OuterBorder != Color.Empty)
                {
                    table2.OuterBorder = tabStripColor.OuterBorder;
                }
                this.GetControlBoxColors(table2.ControlBoxDefault, tabStripColor.ControlBoxDefault);
                this.GetControlBoxColors(table2.ControlBoxMouseOver, tabStripColor.ControlBoxMouseOver);
                this.GetControlBoxColors(table2.ControlBoxPressed, tabStripColor.ControlBoxPressed);
                if (tabStripColor.InsertMarker != Color.Empty)
                {
                    table2.InsertMarker = tabStripColor.InsertMarker;
                }
                if (tabStripColor.SelectionMarker != Color.Empty)
                {
                    table2.SelectionMarker = tabStripColor.SelectionMarker;
                }
            }
            if ((this.SelectedTab != null) && SuperTabStyleColorFactory.IsOfficeMobile2014Color(this.SelectedTab.PredefinedColor))
            {
                SuperTabItemStateColorTable tabColorTableEx = this.SelectedTab.GetTabColorTableEx(eTabState.Selected);
                if (tabColorTableEx != null)
                {
                    if (tabColorTableEx.InnerBorder != Color.Empty)
                    {
                        table2.InnerBorder = tabColorTableEx.InnerBorder;
                    }
                    if (tabColorTableEx.OuterBorder != Color.Empty)
                    {
                        table2.OuterBorder = tabColorTableEx.OuterBorder;
                    }
                }
            }
            return table2;
        }

        private void GetControlBoxColors(SuperTabControlBoxStateColorTable sbc, SuperTabControlBoxStateColorTable bc)
        {
            if (bc.Background != Color.Empty)
            {
                sbc.Background = bc.Background;
            }
            if (bc.Border != Color.Empty)
            {
                sbc.Border = bc.Border;
            }
            if (bc.Image != Color.Empty)
            {
                sbc.Image = bc.Image;
            }
        }

        private Bitmap GetLeftInsertMarker(Graphics g)
        {
            this._LeftInsertMarker ??= this.CreateLeftInsertMarker(g);
            return this._LeftInsertMarker;
        }

        private unsafe Rectangle GetLeftInsertRect()
        {
            BaseItem insertTab = this._TabStripItem.InsertTab;
            SuperTabStripBaseDisplay tabDisplay = this._TabStripItem.TabDisplay;
            int y = insertTab.Bounds.Y;
            int bottom = insertTab.Bounds.Bottom;
            int index = this.Tabs.IndexOf(insertTab);
            if ((index > 0) && this.IsSameLine(insertTab, this.Tabs[index - 1]))
            {
                if (tabDisplay.TabOverlap <= 0)
                {
                    y = (insertTab.Bounds.Y + this.Tabs[index - 1].Bounds.Bottom) / 2;
                }
                else if (tabDisplay.TabOverlapLeft)
                {
                    y = this.Tabs[index - 1].Bounds.Bottom;
                }
            }
            if (((index + 1) < this.Tabs.Count) && this.IsSameLine(insertTab, this.Tabs[index + 1]))
            {
                if (tabDisplay.TabOverlap <= 0)
                {
                    bottom = (insertTab.Bounds.Bottom + this.Tabs[index + 1].Bounds.Y) / 2;
                }
                else if (!tabDisplay.TabOverlapLeft)
                {
                    bottom = this.Tabs[index + 1].Bounds.Y;
                }
            }
            Rectangle bounds = insertTab.Bounds;
            bounds.Y = y;
            bounds.Height = bottom - y;
            bounds.Width = 10;
            if (!this._TabStripItem.InsertBefore)
            {
                bounds.Y = bounds.Bottom - 5;
                if ((bounds.Y + 10) > this._TabStripItem.Bounds.Bottom)
                {
                    bounds.Y = this._TabStripItem.Bounds.Bottom - 10;
                }
            }
            else
            {
                Rectangle* rectanglePtr1 = &bounds;
                rectanglePtr1.Y -= 5;
                if (bounds.Y < 0)
                {
                    bounds.Y = 0;
                }
            }
            bounds.Height = 10;
            return bounds;
        }

        private int GetMaxHeight(int height)
        {
            int num = 0;
            foreach (BaseItem item in this.Tabs)
            {
                SuperTabItem item2 = item as SuperTabItem;
                if (item2 != null)
                {
                    CompositeImage tabImage = item2.GetTabImage();
                    if (tabImage != null)
                    {
                        int num2 = tabImage.Height;
                        switch (item2.EffectiveImageAlignment)
                        {
                            case ImageAlignment.TopLeft:
                            case ImageAlignment.TopCenter:
                            case ImageAlignment.TopRight:
                            case ImageAlignment.BottomLeft:
                            case ImageAlignment.BottomCenter:
                            case ImageAlignment.BottomRight:
                                num2 += height;
                                break;

                            default:
                                break;
                        }
                        if (num2 > num)
                        {
                            num = num2;
                        }
                    }
                }
            }
            return num;
        }

        public Bitmap GetMenuButton1(Graphics g, Color color)
        {
            if (color != this._MenuButtonColor)
            {
                if (this._MenuButton1 != null)
                {
                    this._MenuButton1.Dispose();
                    this._MenuButton1 = null;
                }
                if (this._MenuButton2 != null)
                {
                    this._MenuButton2.Dispose();
                    this._MenuButton2 = null;
                }
            }
            this._MenuButtonColor = color;
            this._MenuButton1 ??= this.CreateMenuButton1(g);
            return this._MenuButton1;
        }

        public Bitmap GetMenuButton2(Graphics g, Color color)
        {
            if (color != this._MenuButtonColor)
            {
                if (this._MenuButton1 != null)
                {
                    this._MenuButton1.Dispose();
                    this._MenuButton1 = null;
                }
                if (this._MenuButton2 != null)
                {
                    this._MenuButton2.Dispose();
                    this._MenuButton2 = null;
                }
            }
            this._MenuButtonColor = color;
            this._MenuButton2 ??= this.CreateMenuButton2(g);
            return this._MenuButton2;
        }

        private GraphicsPath GetMenuButtonPath1()
        {
            GraphicsPath path = new GraphicsPath();
            Point[] points = new Point[] { new Point(4, 5), new Point(8, 9), new Point(12, 5) };
            path.AddLines(points);
            path.CloseAllFigures();
            return path;
        }

        private GraphicsPath GetMenuButtonPath2()
        {
            GraphicsPath path = new GraphicsPath();
            Point[] points = new Point[] { new Point(3, 4), new Point(6, 7), new Point(3, 11) };
            path.AddLines(points);
            path.CloseFigure();
            Point[] pointArray2 = new Point[] { new Point(9, 4), new Point(12, 7), new Point(9, 11) };
            path.AddLines(pointArray2);
            path.CloseFigure();
            return path;
        }

        protected virtual Rectangle GetTabClientArea() => 
            this.GetTabClientArea(this.TabControlBox.MenuBox.Visible);

        protected virtual unsafe Rectangle GetTabClientArea(bool mbVisible)
        {
            Rectangle rectangle = new Rectangle {
                Size = this.TabStripItem.TabStrip.Size
            };
            if (this.TabStripItem.ControlBox.Visible)
            {
                if ((this.Alignment != eTabStripAlignment.Right) && (this.Alignment != eTabStripAlignment.Left))
                {
                    Rectangle* rectanglePtr4 = &rectangle;
                    rectanglePtr4.Width -= this.TabStripItem.ControlBox.Size.Width;
                    if (this.TabStripItem.ControlBox.MenuBox.Visible != mbVisible)
                    {
                        if (mbVisible)
                        {
                            Rectangle* rectanglePtr5 = &rectangle;
                            rectanglePtr5.Width -= this.TabStripItem.ControlBox.MenuBox.WidthInternal;
                        }
                        else
                        {
                            Rectangle* rectanglePtr6 = &rectangle;
                            rectanglePtr6.Width += this.TabStripItem.ControlBox.MenuBox.WidthInternal;
                        }
                    }
                    if (rectangle.Width < this.TabStripItem.ControlBox.Size.Width)
                    {
                        rectangle.Width = this.TabStripItem.ControlBox.Size.Width;
                    }
                }
                else
                {
                    Rectangle* rectanglePtr1 = &rectangle;
                    rectanglePtr1.Height -= this.TabStripItem.ControlBox.Size.Height;
                    if (this.TabStripItem.ControlBox.MenuBox.Visible != mbVisible)
                    {
                        if (mbVisible)
                        {
                            Rectangle* rectanglePtr2 = &rectangle;
                            rectanglePtr2.Height -= this.TabStripItem.ControlBox.MenuBox.HeightInternal;
                        }
                        else
                        {
                            Rectangle* rectanglePtr3 = &rectangle;
                            rectanglePtr3.Height += this.TabStripItem.ControlBox.MenuBox.HeightInternal;
                        }
                    }
                    if (rectangle.Height < this.TabStripItem.ControlBox.Size.Height)
                    {
                        rectangle.Height = this.TabStripItem.ControlBox.Size.Height;
                    }
                }
            }
            return rectangle;
        }

        protected virtual int GetTabHeight()
        {
            if (this.FixedTabSize.Height > 0)
            {
                return this.FixedTabSize.Height;
            }
            int height = ((this.Alignment == eTabStripAlignment.Left) || (this.Alignment == eTabStripAlignment.Right)) ? 20 : 0x10;
            Font font = (this._TabStripItem.SelectedTabFont ?? this._TabStripItem.TabFont) ?? this.TabStrip.Font;
            if (font.Height > height)
            {
                height = font.Height;
            }
            return (this.GetMaxHeight(height) + 4);
        }

        private Bitmap GetTopInsertMarker(Graphics g)
        {
            this._TopInsertMarker ??= this.CreateTopInsertMarker(g);
            return this._TopInsertMarker;
        }

        private unsafe Rectangle GetTopInsertRect()
        {
            BaseItem insertTab = this._TabStripItem.InsertTab;
            SuperTabStripBaseDisplay tabDisplay = this._TabStripItem.TabDisplay;
            int x = insertTab.Bounds.X;
            int right = insertTab.Bounds.Right;
            int index = this.Tabs.IndexOf(insertTab);
            if ((index > 0) && this.IsSameLine(insertTab, this.Tabs[index - 1]))
            {
                if (tabDisplay.TabOverlap <= 0)
                {
                    x = (insertTab.Bounds.X + this.Tabs[index - 1].Bounds.Right) / 2;
                }
                else if (tabDisplay.TabOverlapLeft)
                {
                    x = this.Tabs[index - 1].Bounds.Right;
                }
            }
            if (((index + 1) < this.Tabs.Count) && this.IsSameLine(insertTab, this.Tabs[index + 1]))
            {
                if (tabDisplay.TabOverlap <= 0)
                {
                    right = (insertTab.Bounds.Right + this.Tabs[index + 1].Bounds.X) / 2;
                }
                else if (!tabDisplay.TabOverlapLeft)
                {
                    right = this.Tabs[index + 1].Bounds.X;
                }
            }
            Rectangle bounds = insertTab.Bounds;
            bounds.X = x;
            bounds.Width = right - x;
            bounds.Height = 10;
            if (!this._TabStripItem.InsertBefore)
            {
                bounds.X = bounds.Right - 5;
                if ((bounds.X + 10) > this._TabStripItem.Bounds.Right)
                {
                    bounds.X = this._TabStripItem.Bounds.Right - 10;
                }
            }
            else
            {
                Rectangle* rectanglePtr1 = &bounds;
                rectanglePtr1.X -= 5;
                if (bounds.X < 0)
                {
                    bounds.X = 0;
                }
            }
            bounds.Width = 10;
            return bounds;
        }

        private bool IsSameLine(BaseItem item1, BaseItem item2)
        {
            if (this._TabStripItem.TabLines == 1)
            {
                return true;
            }
            switch (this._TabStripItem.TabAlignment)
            {
                case eTabStripAlignment.Left:
                    return (item1.Bounds.Right == item2.Bounds.Right);

                case eTabStripAlignment.Top:
                    return (item1.Bounds.Bottom == item2.Bounds.Bottom);

                case eTabStripAlignment.Bottom:
                    return (item1.Bounds.Top == item2.Bounds.Top);
            }
            return (item1.Bounds.Left == item2.Bounds.Left);
        }

        protected virtual void NextBlockPosition(LayoutManagerPositionEventArgs e)
        {
        }

        internal virtual unsafe Rectangle NextBlockPosition(BaseItem item, BaseItem vItem)
        {
            Rectangle bounds = item.Bounds;
            if (this.IsVertical)
            {
                bounds.X = vItem.Bounds.X;
                Rectangle* rectanglePtr1 = &bounds;
                rectanglePtr1.Y += item.Bounds.Height;
            }
            else
            {
                Rectangle* rectanglePtr2 = &bounds;
                rectanglePtr2.X += item.Bounds.Width;
                bounds.Y = vItem.Bounds.Y;
            }
            bounds.Size = vItem.Size;
            return bounds;
        }

        public void Paint(ItemPaintArgs p)
        {
            Rectangle displayRectangle = this._TabStripItem.DisplayRectangle;
            if ((displayRectangle.Width > 0) && (displayRectangle.Height > 0))
            {
                using (SuperTabColorTable table = this.GetColorTable())
                {
                    this.DrawBackground(p, table);
                    this._TabStripItem.OnPaintBackground(p.Graphics, table);
                    if (this.Tabs.Count > 0)
                    {
                        if (this._TabStripItem.ControlBox.Visible)
                        {
                            this.TabControlBox.Paint(p);
                        }
                        if (this.PreDrawStripBorder)
                        {
                            this.DrawStripBorder(p, table);
                        }
                        this.DrawTabs(p);
                        this.DrawTabInsertMarker(p, table);
                        if (!this.PreDrawStripBorder)
                        {
                            this.DrawStripBorder(p, table);
                        }
                    }
                }
            }
        }

        protected virtual unsafe void RecalcLayout(Rectangle r)
        {
            if (this.Tabs.Count <= 0)
            {
                this.TabItemsBounds = Rectangle.Empty;
            }
            else
            {
                IBlock[] contentBlocks = new IBlock[this.Tabs.Count];
                for (int i = 0; i < this.Tabs.Count; i++)
                {
                    contentBlocks[i] = this.Tabs[i];
                }
                if (!this.IsRightToLeft)
                {
                    this.TabItemsBounds = this._ContentManager.Layout(r, contentBlocks, this._BlockManager);
                    this.RecalcSizeTabControlBox(r, this.TabItemsBounds);
                }
                else
                {
                    Rectangle containerBounds = r;
                    if (this._TabStripItem.ControlBox.Visible)
                    {
                        Rectangle* rectanglePtr1 = &containerBounds;
                        rectanglePtr1.X += this.TabControlBox.Size.Width;
                    }
                    this.TabItemsBounds = this._ContentManager.Layout(containerBounds, contentBlocks, this._BlockManager);
                    this.RecalcSizeTabControlBox(r, containerBounds);
                }
            }
        }

        protected virtual void RecalcLayoutInit(Graphics g)
        {
            this._BlockManager.Graphics = g;
            g.CompositingMode = g.CompositingMode;
            this._BlockManager.FixedTabSize = this.FixedTabSize;
            this._BlockManager.TabLayoutOffset = this.TabLayoutOffset;
            this._ContentManager.RightToLeft = this.IsRightToLeft;
            this._ContentManager.EvenHeight = true;
            switch (this.Alignment)
            {
                case eTabStripAlignment.Left:
                    this._ContentManager.ContentAlignment = eContentAlignment.Left;
                    this._ContentManager.ContentVerticalAlignment = eContentVerticalAlignment.Top;
                    this._ContentManager.BlockLineAlignment = eContentVerticalAlignment.Top;
                    this._ContentManager.ContentOrientation = eContentOrientation.Vertical;
                    break;

                case eTabStripAlignment.Right:
                    this._ContentManager.ContentAlignment = eContentAlignment.Left;
                    this._ContentManager.ContentVerticalAlignment = eContentVerticalAlignment.Top;
                    this._ContentManager.BlockLineAlignment = eContentVerticalAlignment.Top;
                    this._ContentManager.ContentOrientation = eContentOrientation.Vertical;
                    break;

                case eTabStripAlignment.Top:
                    this._ContentManager.ContentAlignment = eContentAlignment.Left;
                    this._ContentManager.ContentVerticalAlignment = eContentVerticalAlignment.Top;
                    this._ContentManager.BlockLineAlignment = eContentVerticalAlignment.Bottom;
                    this._ContentManager.ContentOrientation = eContentOrientation.Horizontal;
                    break;

                case eTabStripAlignment.Bottom:
                    this._ContentManager.ContentAlignment = eContentAlignment.Left;
                    this._ContentManager.ContentVerticalAlignment = eContentVerticalAlignment.Top;
                    this._ContentManager.BlockLineAlignment = eContentVerticalAlignment.Top;
                    this._ContentManager.ContentOrientation = eContentOrientation.Horizontal;
                    break;

                default:
                    break;
            }
            switch (this._TabStripItem.TabLayoutType)
            {
                case eSuperTabLayoutType.SingleLine:
                    this._ContentManager.MultiLine = false;
                    this._ContentManager.FitContainer = false;
                    return;

                case eSuperTabLayoutType.SingleLineFit:
                    this._ContentManager.MultiLine = false;
                    this._ContentManager.FitContainer = true;
                    return;

                case eSuperTabLayoutType.MultiLine:
                    this._ContentManager.MultiLine = true;
                    this._ContentManager.FitContainer = false;
                    return;

                case eSuperTabLayoutType.MultiLineFit:
                    this._ContentManager.MultiLine = true;
                    this._ContentManager.FitContainer = true;
                    return;
            }
        }

        internal virtual void RecalcSize(Graphics g)
        {
            this.RecalcLayoutInit(g);
            this.RecLayoutContent();
            int minTabStripHeight = this.MinTabStripHeight;
            switch (this._TabStripItem.TabAlignment)
            {
                case eTabStripAlignment.Left:
                case eTabStripAlignment.Right:
                    this._TabStripItem.TabStrip.Width = minTabStripHeight;
                    this._TabStripItem.WidthInternal = minTabStripHeight;
                    this._TabStripItem.HeightInternal = this._TabStripItem.TabStrip.Height;
                    return;
            }
            this._TabStripItem.TabStrip.Height = minTabStripHeight;
            this._TabStripItem.HeightInternal = minTabStripHeight;
            this._TabStripItem.WidthInternal = this._TabStripItem.TabStrip.Width;
        }

        protected virtual void RecalcSizeTabControlBox(Rectangle dispRect, Rectangle tabsBounds)
        {
            if (this._TabStripItem.ControlBox.Visible)
            {
                int num;
                int num2;
                Size size = this.TabControlBox.Size;
                switch (this.Alignment)
                {
                    case eTabStripAlignment.Left:
                    case eTabStripAlignment.Right:
                        num = dispRect.X + ((dispRect.Width - size.Width) / 2);
                        num2 = this._TabStripItem.DisplayRectangle.Bottom - size.Height;
                        break;

                    default:
                        num = !this.IsRightToLeft ? (this._TabStripItem.DisplayRectangle.Right - size.Width) : dispRect.X;
                        num2 = tabsBounds.Y + ((dispRect.Height - size.Height) / 2);
                        break;
                }
                this.TabControlBox.Bounds = new Rectangle(num, num2, size.Width, size.Height);
            }
        }

        internal virtual void RecLayoutContent()
        {
            if (this.TabControlBox.MenuBox.AutoHide && this.TabControlBox.Visible)
            {
                this.RecalcLayout(this.GetTabClientArea(false));
                this.TabControlBox.MenuBox.Visible = !this.AllItemsVisible();
            }
            this.RecalcLayout(this.GetTabClientArea());
        }

        internal void SetDefaultColorTable()
        {
            this.DefaultColorTable = SuperTabStyleColorFactory.GetColorTable(this.TabStrip.TabStyle, ColorFactory.Empty);
        }

        internal eTabStripAlignment Alignment =>
            this._TabStripItem.TabAlignment;

        internal SuperTabColorTable DefaultColorTable
        {
            get => 
                this._DefaultColorTable;
            set
            {
                this._DefaultColorTable = value;
                for (int i = 0; i < this.Tabs.Count; i++)
                {
                    SuperTabItem item = this.Tabs[i] as SuperTabItem;
                    if (item != null)
                    {
                        item.TabItemDisplay.SetDefaultColorTable();
                    }
                }
            }
        }

        internal bool IsRightToLeft =>
            this._TabStripItem.IsRightToLeft;

        internal bool IsVertical =>
            this._TabStripItem.IsVertical;

        internal virtual int MinTabStripHeight =>
            !this.TabItemsBounds.IsEmpty ? (((this.Alignment == eTabStripAlignment.Top) || (this.Alignment == eTabStripAlignment.Bottom)) ? (this.TabItemsBounds.Height + 2) : (this.TabItemsBounds.Width + 2)) : (this.TabHeight + 6);

        internal bool ShowFocusRectangle =>
            this._TabStripItem.ShowFocusRectangle;

        internal bool CloseButtonOnTabs =>
            this._TabStripItem.CloseButtonOnTabsVisible;

        internal Size FixedTabSize =>
            this._TabStripItem.FixedTabSize;

        internal virtual Size MinTabSize =>
            new Size(13, 13);

        internal SuperTabItem SelectedTab =>
            this._TabStripItem.SelectedTab;

        internal Font SelectedTabFont =>
            this._TabStripItem.SelectedTabFont;

        internal SuperTabControlBox TabControlBox =>
            this._TabStripItem.ControlBox;

        internal int TabHeight
        {
            get
            {
                if (this._TabHeight <= 0)
                {
                    this._TabHeight = (this.FixedTabSize.Height > 0) ? this.FixedTabSize.Height : this.GetTabHeight();
                }
                return this._TabHeight;
            }
            set => 
                this._TabHeight = value;
        }

        internal Rectangle TabItemsBounds
        {
            get => 
                this._TabStripItem.TabItemsBounds;
            set => 
                this._TabStripItem.TabItemsBounds = value;
        }

        internal SubItemsCollection Tabs =>
            this._TabStripItem.SubItems;

        internal SuperTabStrip TabStrip =>
            this.TabStripItem.TabStrip;

        internal SuperTabStripItem TabStripItem =>
            this._TabStripItem;

        internal virtual bool PreDrawStripBorder =>
            false;

        internal virtual int SelectedPaddingWidth =>
            0;

        internal virtual int TabOverlap =>
            0;

        internal virtual int TabSpacing =>
            0;

        internal virtual bool TabOverlapLeft =>
            false;

        internal virtual Size TabLayoutOffset =>
            Size.Empty;
    }
}

