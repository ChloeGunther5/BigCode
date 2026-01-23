namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Threading;
    using System.Windows.Forms;

    [Browsable(false), Designer("FastReport.DevComponents.DotNetBar.Design.SimpleItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class PageNavigatorItem : BaseItem
    {
        private EventHandler NavigateNextPage;
        private EventHandler NavigateToday;
        private EventHandler NavigatePreviousPage;
        private ePageNavigatorPart _MouseOverPart;
        private ePageNavigatorPart _MouseDownPart;
        private Rectangle _PreviousPageBounds;
        private Rectangle _TodayBounds;
        private Rectangle _NextPageBounds;
        private string _PreviousPageTooltip;
        private string _TodayTooltip;
        private string _NextPageTooltip;
        private Bitmap _PreviousPageBitmap;
        private Bitmap _TodayBitmap;
        private Bitmap _NextPageBitmap;
        private System.Windows.Forms.Timer _ClickTimer;
        private int _AutoClickCount;
        private int _ButtonSize;
        private int _MinWidth;

        [Description("Occurs when NavigateNextPage button is clicked.")]
        public event EventHandler NavigateNextPage
        {
            add
            {
                EventHandler navigateNextPage = this.NavigateNextPage;
                while (true)
                {
                    EventHandler comparand = navigateNextPage;
                    EventHandler handler3 = comparand + value;
                    navigateNextPage = Interlocked.CompareExchange<EventHandler>(ref this.NavigateNextPage, handler3, comparand);
                    if (ReferenceEquals(navigateNextPage, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler navigateNextPage = this.NavigateNextPage;
                while (true)
                {
                    EventHandler comparand = navigateNextPage;
                    EventHandler handler3 = comparand - value;
                    navigateNextPage = Interlocked.CompareExchange<EventHandler>(ref this.NavigateNextPage, handler3, comparand);
                    if (ReferenceEquals(navigateNextPage, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when NavigatePreviousPage button is clicked.")]
        public event EventHandler NavigatePreviousPage
        {
            add
            {
                EventHandler navigatePreviousPage = this.NavigatePreviousPage;
                while (true)
                {
                    EventHandler comparand = navigatePreviousPage;
                    EventHandler handler3 = comparand + value;
                    navigatePreviousPage = Interlocked.CompareExchange<EventHandler>(ref this.NavigatePreviousPage, handler3, comparand);
                    if (ReferenceEquals(navigatePreviousPage, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler navigatePreviousPage = this.NavigatePreviousPage;
                while (true)
                {
                    EventHandler comparand = navigatePreviousPage;
                    EventHandler handler3 = comparand - value;
                    navigatePreviousPage = Interlocked.CompareExchange<EventHandler>(ref this.NavigatePreviousPage, handler3, comparand);
                    if (ReferenceEquals(navigatePreviousPage, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when NavigateToday button is clicked.")]
        public event EventHandler NavigateToday
        {
            add
            {
                EventHandler navigateToday = this.NavigateToday;
                while (true)
                {
                    EventHandler comparand = navigateToday;
                    EventHandler handler3 = comparand + value;
                    navigateToday = Interlocked.CompareExchange<EventHandler>(ref this.NavigateToday, handler3, comparand);
                    if (ReferenceEquals(navigateToday, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler navigateToday = this.NavigateToday;
                while (true)
                {
                    EventHandler comparand = navigateToday;
                    EventHandler handler3 = comparand - value;
                    navigateToday = Interlocked.CompareExchange<EventHandler>(ref this.NavigateToday, handler3, comparand);
                    if (ReferenceEquals(navigateToday, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public PageNavigatorItem() : this("")
        {
        }

        public PageNavigatorItem(string itemName)
        {
            this._PreviousPageTooltip = "";
            this._TodayTooltip = "";
            this._NextPageTooltip = "";
            this._ButtonSize = SystemInformation.VerticalScrollBarWidth;
            this._MinWidth = SystemInformation.VerticalScrollBarWidth * 3;
            this.Name = itemName;
            this.ClickRepeatInterval = 200;
            base.MouseUpNotification = true;
            base.MouseDownCapture = true;
            this.Size = new Size(this._MinWidth, this._ButtonSize);
        }

        private unsafe Rectangle CenterRect(Rectangle r)
        {
            Rectangle* rectanglePtr1 = &r;
            rectanglePtr1.X += ((r.Width - 10) / 2) + 1;
            Rectangle* rectanglePtr2 = &r;
            rectanglePtr2.Y += ((r.Height - 10) / 2) + 1;
            if (r.X < 0)
            {
                r.X = 0;
            }
            if (r.Y < 0)
            {
                r.Y = 0;
            }
            return r;
        }

        private void ClickTimerTick(object sender, EventArgs e)
        {
            switch (this.MouseDownPart)
            {
                case ePageNavigatorPart.PreviousPage:
                    this.OnNavigatePreviousPage();
                    break;

                case ePageNavigatorPart.NextPage:
                    this.OnNavigateNextPage();
                    break;

                default:
                    break;
            }
            if (this._ClickTimer != null)
            {
                this._AutoClickCount++;
                if ((this._AutoClickCount > 4) && (this._ClickTimer.Interval > 20))
                {
                    this._ClickTimer.Interval -= 10;
                }
            }
        }

        public override BaseItem Copy()
        {
            PageNavigatorItem objCopy = new PageNavigatorItem(this.Name);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            PageNavigatorItem objCopy = copy as PageNavigatorItem;
            if (objCopy != null)
            {
                base.CopyToItem(objCopy);
                objCopy.PreviousPageTooltip = this._PreviousPageTooltip;
                objCopy.TodayTooltip = this._TodayTooltip;
                objCopy.NextPageTooltip = this._NextPageTooltip;
            }
        }

        private Bitmap CreateNextPageBitmap(Graphics g, Office2007ScrollBarStateColorTable cst)
        {
            Bitmap image = new Bitmap(10, 10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    if (this.Orientation == eOrientation.Horizontal)
                    {
                        Point[] points = new Point[] { new Point(1, 0), new Point(5, 4), new Point(1, 8) };
                        path.AddLines(points);
                        path.CloseFigure();
                        Point[] pointArray2 = new Point[] { new Point(5, 0), new Point(9, 4), new Point(5, 8) };
                        path.AddLines(pointArray2);
                        path.CloseFigure();
                    }
                    else
                    {
                        Point[] points = new Point[] { new Point(1, 0), new Point(8, 0), new Point(4, 4) };
                        path.AddLines(points);
                        path.CloseFigure();
                        Point[] pointArray4 = new Point[] { new Point(1, 4), new Point(8, 4), new Point(4, 8) };
                        path.AddLines(pointArray4);
                        path.CloseFigure();
                    }
                    Rectangle rectangle1 = new Rectangle(0, 0, 10, 10);
                    DisplayHelp.FillPath(graphics, path, cst.ThumbSignBackground);
                }
            }
            return image;
        }

        private Bitmap CreatePreviousPageBitmap(Graphics g, Office2007ScrollBarStateColorTable cst)
        {
            Bitmap image = new Bitmap(10, 10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    float num;
                    if (this.Orientation == eOrientation.Horizontal)
                    {
                        num = 90f;
                        Point[] points = new Point[] { new Point(8, 0), new Point(4, 4), new Point(8, 8) };
                        path.AddLines(points);
                        path.CloseFigure();
                        Point[] pointArray2 = new Point[] { new Point(4, 0), new Point(0, 4), new Point(4, 8) };
                        path.AddLines(pointArray2);
                        path.CloseFigure();
                    }
                    else
                    {
                        num = 0f;
                        Point[] points = new Point[] { new Point(0, 5), new Point(4, 0), new Point(8, 5) };
                        path.AddLines(points);
                        path.CloseFigure();
                        Point[] pointArray4 = new Point[] { new Point(0, 9), new Point(4, 4), new Point(8, 9) };
                        path.AddLines(pointArray4);
                        path.CloseFigure();
                    }
                    Rectangle rect = new Rectangle(0, 0, 10, 10);
                    using (LinearGradientBrush brush = new LinearGradientBrush(rect, cst.ThumbSignBackground.Start, cst.ThumbSignBackground.End, num))
                    {
                        graphics.FillPath(brush, path);
                    }
                }
            }
            return image;
        }

        private Bitmap CreateTodayBitmap(Graphics g, Office2007ScrollBarStateColorTable cst)
        {
            Bitmap image = new Bitmap(10, 10, g);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                Rectangle rect = new Rectangle(1, 1, 6, 6);
                graphics.SmoothingMode = SmoothingMode.HighQuality;
                using (SolidBrush brush = new SolidBrush(ControlPaint.LightLight(cst.ThumbSignBackground.Start)))
                {
                    graphics.FillEllipse(brush, rect);
                }
                using (Pen pen = new Pen(cst.ThumbSignBackground.End))
                {
                    graphics.DrawEllipse(pen, rect);
                }
            }
            return image;
        }

        protected override void Dispose(bool disposing)
        {
            this.DisposeClickTimer();
            this.ReleaseBitmap(ref this._PreviousPageBitmap);
            this.ReleaseBitmap(ref this._TodayBitmap);
            this.ReleaseBitmap(ref this._NextPageBitmap);
            base.Dispose(disposing);
        }

        private void DisposeClickTimer()
        {
            if (this._ClickTimer != null)
            {
                this._ClickTimer.Tick -= new EventHandler(this.ClickTimerTick);
                this._ClickTimer.Stop();
                this._ClickTimer.Dispose();
                this._ClickTimer = null;
            }
        }

        private void DrawNextPage(Graphics g, Office2007ScrollBarColorTable ct)
        {
            Office2007ScrollBarStateColorTable pageColorTable = this.GetPageColorTable(ct, ePageNavigatorPart.NextPage);
            float angle = (this.Orientation == eOrientation.Horizontal) ? 90f : 0f;
            using (LinearGradientBrush brush = new LinearGradientBrush(this._NextPageBounds, pageColorTable.Background.Start, pageColorTable.Background.End, angle))
            {
                if (pageColorTable.TrackBackground.Count > 0)
                {
                    brush.InterpolationColors = pageColorTable.TrackBackground.GetColorBlend();
                }
                g.FillRectangle(brush, this._NextPageBounds);
            }
            g.DrawImageUnscaled(this.GetNextPageBitmap(g, pageColorTable), this.CenterRect(this._NextPageBounds));
        }

        private void DrawPreviousPage(Graphics g, Office2007ScrollBarColorTable ct)
        {
            Office2007ScrollBarStateColorTable pageColorTable = this.GetPageColorTable(ct, ePageNavigatorPart.PreviousPage);
            float angle = (this.Orientation == eOrientation.Horizontal) ? 90f : 0f;
            using (LinearGradientBrush brush = new LinearGradientBrush(this._PreviousPageBounds, pageColorTable.Background.Start, pageColorTable.Background.End, angle))
            {
                if (pageColorTable.TrackBackground.Count > 0)
                {
                    brush.InterpolationColors = pageColorTable.TrackBackground.GetColorBlend();
                }
                g.FillRectangle(brush, this._PreviousPageBounds);
            }
            g.DrawImageUnscaled(this.GetPreviousPageBitmap(g, pageColorTable), this.CenterRect(this._PreviousPageBounds));
        }

        private void DrawToday(Graphics g, Office2007ScrollBarColorTable ct)
        {
            Office2007ScrollBarStateColorTable pageColorTable = this.GetPageColorTable(ct, ePageNavigatorPart.Today);
            float angle = (this.Orientation == eOrientation.Horizontal) ? 90f : 0f;
            using (LinearGradientBrush brush = new LinearGradientBrush(this._TodayBounds, pageColorTable.Background.Start, pageColorTable.Background.End, angle))
            {
                if (pageColorTable.TrackBackground.Count > 0)
                {
                    brush.InterpolationColors = pageColorTable.TrackBackground.GetColorBlend();
                }
                g.FillRectangle(brush, this._TodayBounds);
            }
            g.DrawImageUnscaled(this.GetTodayBitmap(g, pageColorTable), this.CenterRect(this._TodayBounds));
        }

        private void EnableClickTimer()
        {
            if ((this.ClickRepeatInterval > 0) && (this._ClickTimer == null))
            {
                this._ClickTimer = new System.Windows.Forms.Timer();
                this._ClickTimer.Interval = this.ClickRepeatInterval;
                this._ClickTimer.Tick += new EventHandler(this.ClickTimerTick);
                this._ClickTimer.Start();
                this._AutoClickCount = 0;
            }
        }

        private Bitmap GetNextPageBitmap(Graphics g, Office2007ScrollBarStateColorTable cst)
        {
            this._NextPageBitmap ??= this.CreateNextPageBitmap(g, cst);
            return this._NextPageBitmap;
        }

        private Office2007ScrollBarStateColorTable GetPageColorTable(Office2007ScrollBarColorTable ct, ePageNavigatorPart part) => 
            base.GetEnabled() ? ((this.MouseDownPart != part) ? ((this.MouseOverPart != part) ? ct.Default : ct.MouseOver) : ct.Pressed) : ct.Disabled;

        private Bitmap GetPreviousPageBitmap(Graphics g, Office2007ScrollBarStateColorTable cst)
        {
            this._PreviousPageBitmap ??= this.CreatePreviousPageBitmap(g, cst);
            return this._PreviousPageBitmap;
        }

        private Bitmap GetTodayBitmap(Graphics g, Office2007ScrollBarStateColorTable cst)
        {
            this._TodayBitmap ??= this.CreateTodayBitmap(g, cst);
            return this._TodayBitmap;
        }

        public ePageNavigatorPart HitTest(Point pt) => 
            !this._PreviousPageBounds.Contains(pt) ? (!this._NextPageBounds.Contains(pt) ? (!this._TodayBounds.Contains(pt) ? ePageNavigatorPart.None : ePageNavigatorPart.Today) : ePageNavigatorPart.NextPage) : ePageNavigatorPart.PreviousPage;

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            if ((objArg.Button == MouseButtons.Left) && (base.GetEnabled() && !this.DesignMode))
            {
                this.MouseDownPart = this.HitTest(objArg.Location);
                if (this.MouseDownPart != ePageNavigatorPart.None)
                {
                    switch (this.MouseDownPart)
                    {
                        case ePageNavigatorPart.PreviousPage:
                            this.OnNavigatePreviousPage();
                            break;

                        case ePageNavigatorPart.NextPage:
                            this.OnNavigateNextPage();
                            break;

                        default:
                            this.OnNavigateToday();
                            break;
                    }
                }
            }
            base.InternalMouseDown(objArg);
        }

        public override void InternalMouseLeave()
        {
            this.DisposeClickTimer();
            this.MouseOverPart = ePageNavigatorPart.None;
            this.MouseDownPart = ePageNavigatorPart.None;
            base.InternalMouseLeave();
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            if (base.GetEnabled() && (!this.DesignMode && (this.MouseDownPart == ePageNavigatorPart.None)))
            {
                this.MouseOverPart = this.HitTest(objArg.Location);
            }
            base.InternalMouseMove(objArg);
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            this.DisposeClickTimer();
            this.MouseDownPart = ePageNavigatorPart.None;
            base.InternalMouseUp(objArg);
        }

        protected override void OnExternalSizeChange()
        {
            this.UpdateLayout();
            base.OnExternalSizeChange();
        }

        protected virtual void OnNavigateNextPage()
        {
            if (this.NavigateNextPage != null)
            {
                this.NavigateNextPage(this, EventArgs.Empty);
            }
            this.EnableClickTimer();
        }

        protected virtual void OnNavigatePreviousPage()
        {
            if (this.NavigatePreviousPage != null)
            {
                this.NavigatePreviousPage(this, EventArgs.Empty);
            }
            this.EnableClickTimer();
        }

        protected virtual void OnNavigateToday()
        {
            if (this.NavigateToday != null)
            {
                this.NavigateToday(this, EventArgs.Empty);
            }
        }

        protected override void OnTooltipChanged()
        {
            this.UpdateTooltip();
            base.OnTooltipChanged();
        }

        public override void Paint(ItemPaintArgs e)
        {
            Graphics g = e.Graphics;
            Office2007ScrollBarColorTable scrollBar = ((Office2007Renderer) GlobalManager.Renderer).ColorTable.ScrollBar;
            this.DrawPreviousPage(g, scrollBar);
            this.DrawToday(g, scrollBar);
            this.DrawNextPage(g, scrollBar);
        }

        public override void RecalcSize()
        {
            this.UpdateLayout();
            base.RecalcSize();
        }

        private void ReleaseBitmap(ref Bitmap bmp)
        {
            if (bmp != null)
            {
                bmp.Dispose();
                bmp = null;
            }
        }

        private void UpdateLayout()
        {
            Rectangle bounds = this.Bounds;
            if (this.Orientation == eOrientation.Horizontal)
            {
                int width = bounds.Width / 3;
                this._PreviousPageBounds = new Rectangle(bounds.Left, bounds.Top, width, bounds.Height);
                this._NextPageBounds = new Rectangle(bounds.Right - width, bounds.Top, width, bounds.Height);
                this._TodayBounds = new Rectangle(bounds.Left + width, bounds.Top, bounds.Width - (width * 2), bounds.Height);
            }
            else
            {
                int height = bounds.Height / 3;
                this._PreviousPageBounds = new Rectangle(bounds.Left, bounds.Top, bounds.Width, height);
                this._NextPageBounds = new Rectangle(bounds.Left, bounds.Bottom - height, bounds.Width, height);
                this._TodayBounds = new Rectangle(bounds.Left, bounds.Y + height, bounds.Width, bounds.Height - (height * 2));
            }
        }

        private void UpdateTooltip()
        {
            if (!this.DesignMode)
            {
                string str = "";
                switch (this.MouseOverPart)
                {
                    case ePageNavigatorPart.PreviousPage:
                        str = this._PreviousPageTooltip;
                        break;

                    case ePageNavigatorPart.Today:
                        str = this._TodayTooltip;
                        break;

                    case ePageNavigatorPart.NextPage:
                        str = this._NextPageTooltip;
                        break;

                    default:
                        break;
                }
                if (!str.Equals("") && (base.m_Tooltip != str))
                {
                    base.m_Tooltip = str;
                    if (base.ToolTipVisible)
                    {
                        this.ShowToolTip();
                    }
                }
            }
        }

        internal ePageNavigatorPart MouseOverPart
        {
            get => 
                this._MouseOverPart;
            set
            {
                if (this._MouseOverPart != value)
                {
                    this._MouseOverPart = value;
                    this.UpdateTooltip();
                    this.Refresh();
                }
            }
        }

        internal ePageNavigatorPart MouseDownPart
        {
            get => 
                this._MouseDownPart;
            set
            {
                if (this._MouseDownPart != value)
                {
                    this._MouseDownPart = value;
                    this.Refresh();
                }
            }
        }

        [Description("Indicates PageNavigator orientation."), Category("Appearance"), DefaultValue(0)]
        public override eOrientation Orientation
        {
            get => 
                base.Orientation;
            set
            {
                if (base.Orientation != value)
                {
                    base.Orientation = value;
                    this.ReleaseBitmap(ref this._NextPageBitmap);
                    this.ReleaseBitmap(ref this._PreviousPageBitmap);
                    this.Size = (value == eOrientation.Horizontal) ? new Size(this._MinWidth, this._ButtonSize) : new Size(this._ButtonSize, this._MinWidth);
                    this.NeedRecalcSize = true;
                    this.Refresh();
                }
            }
        }

        [DefaultValue(false), DevCoBrowsable(false), Browsable(false), Category("Behavior"), Description("Gets or sets whether Click event will be auto repeated when the mouse button is kept pressed over the item.")]
        public override bool ClickAutoRepeat
        {
            get => 
                base.ClickAutoRepeat;
            set => 
                base.ClickAutoRepeat = value;
        }

        [Browsable(true), Description("Gets or sets the auto-repeat interval for the click event when the mouse button is kept pressed over the item."), DevCoBrowsable(true), DefaultValue(200), Category("Behavior")]
        public override int ClickRepeatInterval
        {
            get => 
                base.ClickRepeatInterval;
            set => 
                base.ClickRepeatInterval = value;
        }

        [Description("Indicates tooltip for the PreviousPage button of the control."), Browsable(true), DefaultValue(""), Localizable(true), Category("Appearance")]
        public string PreviousPageTooltip
        {
            get => 
                this._PreviousPageTooltip;
            set
            {
                this._PreviousPageTooltip = value;
                this.UpdateTooltip();
            }
        }

        [DefaultValue(""), Description("Indicates tooltip for the TodayPage button of the control."), Browsable(true), Localizable(true), Category("Appearance")]
        public string TodayTooltip
        {
            get => 
                this._TodayTooltip;
            set
            {
                this._TodayTooltip = value;
                this.UpdateTooltip();
            }
        }

        [Description("Indicates tooltip for the NextPage button of the control."), Category("Appearance"), Browsable(true), DefaultValue(""), Localizable(true)]
        public string NextPageTooltip
        {
            get => 
                this._NextPageTooltip;
            set
            {
                this._NextPageTooltip = value;
                this.UpdateTooltip();
            }
        }
    }
}

