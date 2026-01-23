namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.ScrollBar;
    using FastReport.DevComponents.DotNetBar.Touch;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(StepIndicator), "Controls.PageSlider.ico"), DefaultProperty("SelectedPageIndex"), DefaultEvent("SelectedPageChanged"), ToolboxItem(true), Description("Page Slider Control with Touch Support"), Designer("FastReport.DevComponents.DotNetBar.Design.PageSliderDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class PageSlider : Control
    {
        private const int DefaultPageSpacing = 0x30;
        private const int DefaultNextPageVisibleMargin = 50;
        private StepIndicator _StepIndicator = new StepIndicator();
        private TouchHandler _TouchHandler;
        private HScrollBarAdv _HorizontalScrollBar;
        private VScrollBarAdv _VerticalScrollBar;
        private EventHandler SelectedPageChanged;
        private bool _IndicatorVisible = true;
        private bool _IsScrolling;
        private int _InitialScrollValue;
        private Point _PageBoundsOffset = Point.Empty;
        private List<PageSliderPage> _PageTable = new List<PageSliderPage>();
        private PageSliderPage _SelectedPage;
        private int _AnimationTime = 250;
        private int _PageCount;
        private FastReport.DevComponents.DotNetBar.Padding _PagePadding = new FastReport.DevComponents.DotNetBar.Padding(4);
        private int _PageSpacing = 0x30;
        private int _NextPageVisibleMargin = 50;
        private eOrientation _Orientation;
        private bool _MouseDrag;
        private bool _PageMouseDragEnabled = true;
        private bool _MouseDragEnabled = true;
        private eScrollBarVisibility _ScrollBarVisibility = eScrollBarVisibility.AutoVisible;
        private bool _UpdateScrollBarVisibilityDelayed;
        private int _AutoScrollBarVisibleTime = 0xbb8;
        private System.Windows.Forms.Timer _ScrollBarTimer;
        private Point _LastMousePosition = Point.Empty;
        private bool _TouchDrag;
        private Point _TouchStartLocation = Point.Empty;
        private eTouchHandling _TouchEnabled;

        [Description("Occurs when selected page has changed.")]
        public event EventHandler SelectedPageChanged
        {
            add
            {
                EventHandler selectedPageChanged = this.SelectedPageChanged;
                while (true)
                {
                    EventHandler comparand = selectedPageChanged;
                    EventHandler handler3 = comparand + value;
                    selectedPageChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectedPageChanged, handler3, comparand);
                    if (ReferenceEquals(selectedPageChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler selectedPageChanged = this.SelectedPageChanged;
                while (true)
                {
                    EventHandler comparand = selectedPageChanged;
                    EventHandler handler3 = comparand - value;
                    selectedPageChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectedPageChanged, handler3, comparand);
                    if (ReferenceEquals(selectedPageChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public PageSlider()
        {
            this._StepIndicator.Dock = DockStyle.Top;
            base.Controls.Add(this._StepIndicator);
            if (BarFunctions.IsWindows7 && TouchHandler.IsTouchEnabled)
            {
                this._TouchHandler = new TouchHandler(this);
                this._TouchHandler.PanBegin += new EventHandler<GestureEventArgs>(this.TouchHandlerPanBegin);
                this._TouchHandler.Pan += new EventHandler<GestureEventArgs>(this.TouchHandlerPan);
                this._TouchHandler.PanEnd += new EventHandler<GestureEventArgs>(this.TouchHandlerPanEnd);
            }
            this._HorizontalScrollBar = new HScrollBarAdv();
            this._HorizontalScrollBar.Dock = DockStyle.Bottom;
            this._HorizontalScrollBar.Height = 12;
            this._HorizontalScrollBar.Scroll += new ScrollEventHandler(this.ScrollBarScroll);
            this._HorizontalScrollBar.Visible = false;
            base.Controls.Add(this._HorizontalScrollBar);
            this._VerticalScrollBar = new VScrollBarAdv();
            this._VerticalScrollBar.Dock = DockStyle.Right;
            this._VerticalScrollBar.Width = 12;
            this._VerticalScrollBar.Scroll += new ScrollEventHandler(this.ScrollBarScroll);
            this._VerticalScrollBar.Visible = false;
            base.Controls.Add(this._VerticalScrollBar);
        }

        private void AnimatePageTransition(PageSliderPage oldValue, PageSliderPage newValue)
        {
            int index = -1;
            if (oldValue != null)
            {
                index = this._PageTable.IndexOf(oldValue);
            }
            int index = -1;
            if (newValue != null)
            {
                index = this._PageTable.IndexOf(newValue);
            }
            if (index == index)
            {
                this.UpdateBoundsForAllPages(false);
                this._PageBoundsOffset = Point.Empty;
            }
            else
            {
                int num3 = 0;
                Rectangle selectedPageBounds = this.GetSelectedPageBounds();
                num3 = (this._Orientation != eOrientation.Horizontal) ? (((index - index) * (selectedPageBounds.Height + this._PageSpacing)) - this._PageBoundsOffset.Y) : (((index - index) * (selectedPageBounds.Width + this._PageSpacing)) - this._PageBoundsOffset.X);
                this._PageBoundsOffset = Point.Empty;
                DateTime now = DateTime.Now;
                int num4 = 1;
                int num5 = Math.Abs(num3);
                int num6 = Math.Sign(num3);
                int num7 = this._AnimationTime;
                if (((this._Orientation == eOrientation.Horizontal) && (num5 < (selectedPageBounds.Width * 0.8))) || ((this._Orientation == eOrientation.Vertical) && (num5 < (selectedPageBounds.Height * 0.8))))
                {
                    num7 = (this._Orientation != eOrientation.Horizontal) ? (num7 * (num5 / selectedPageBounds.Height)) : (num7 * (num5 / selectedPageBounds.Width));
                    num7 = Math.Max(num7, 50);
                }
                TimeSpan span = new TimeSpan(0, 0, 0, 0, num7);
                while (num5 > 0)
                {
                    DateTime time2 = DateTime.Now;
                    foreach (PageSliderPage page in this._PageTable)
                    {
                        Rectangle bounds = page.Bounds;
                        if (this._Orientation == eOrientation.Horizontal)
                        {
                            bounds.Offset(num4 * num6, 0);
                        }
                        else
                        {
                            bounds.Offset(0, num4 * num6);
                        }
                        page.Bounds = bounds;
                        if (bounds.IntersectsWith(base.ClientRectangle))
                        {
                            base.Update();
                        }
                    }
                    num5 -= num4;
                    TimeSpan span2 = (TimeSpan) (DateTime.Now - time2);
                    TimeSpan span3 = (TimeSpan) (DateTime.Now - now);
                    num4 = ((span - span3).TotalMilliseconds > 0.0) ? ((((int) (span - span3).TotalMilliseconds) != 0) ? ((num5 * ((int) span2.TotalMilliseconds)) / Math.Max(1, (int) (span - span3).TotalMilliseconds)) : 1) : num5;
                    if (num4 > num5)
                    {
                        num4 = num5;
                    }
                }
            }
        }

        private unsafe Rectangle DeflateRectangle(Rectangle rect, FastReport.DevComponents.DotNetBar.Padding padding)
        {
            Rectangle* rectanglePtr1 = &rect;
            rectanglePtr1.X += padding.Left;
            Rectangle* rectanglePtr2 = &rect;
            rectanglePtr2.Y += padding.Top;
            Rectangle* rectanglePtr3 = &rect;
            rectanglePtr3.Width -= padding.Horizontal;
            Rectangle* rectanglePtr4 = &rect;
            rectanglePtr4.Height -= padding.Vertical;
            return rect;
        }

        protected override void Dispose(bool disposing)
        {
            this.StopScrollBarTimer();
            this._HorizontalScrollBar.Scroll -= new ScrollEventHandler(this.ScrollBarScroll);
            this._VerticalScrollBar.Scroll -= new ScrollEventHandler(this.ScrollBarScroll);
            this._HorizontalScrollBar.Dispose();
            this._VerticalScrollBar.Dispose();
            this._VerticalScrollBar = null;
            this._HorizontalScrollBar = null;
            if (this._TouchHandler != null)
            {
                this._TouchHandler.PanBegin -= new EventHandler<GestureEventArgs>(this.TouchHandlerPanBegin);
                this._TouchHandler.Pan -= new EventHandler<GestureEventArgs>(this.TouchHandlerPan);
                this._TouchHandler.PanEnd -= new EventHandler<GestureEventArgs>(this.TouchHandlerPanEnd);
                this._TouchHandler.Release();
            }
            base.Dispose(disposing);
        }

        private void EndTouchPan()
        {
            this._TouchDrag = false;
            int num = (this._Orientation == eOrientation.Horizontal) ? this._PageBoundsOffset.X : this._PageBoundsOffset.Y;
            if (Math.Abs(num) < this.TriggerPageChangeOffset)
            {
                this.PageBoundsOffset = Point.Empty;
            }
            else
            {
                Rectangle selectedPageBounds = this.GetSelectedPageBounds();
                if (num < 0)
                {
                    if (this.SelectedPageIndex >= (this._PageTable.Count - 1))
                    {
                        this.PageBoundsOffset = Point.Empty;
                        return;
                    }
                    PageSliderPage objB = this._PageTable[this.SelectedPageIndex + 1];
                    int num2 = this._PageTable.Count - 1;
                    while (true)
                    {
                        if (num2 >= 0)
                        {
                            PageSliderPage page2 = this._PageTable[num2];
                            Rectangle bounds = page2.Bounds;
                            if (!bounds.IntersectsWith(selectedPageBounds) || ((selectedPageBounds.Right - page2.Left) < this.TriggerPageChangeOffset))
                            {
                                num2--;
                                continue;
                            }
                            objB = page2;
                        }
                        if (!ReferenceEquals(this.SelectedPage, objB))
                        {
                            this.SelectedPage = objB;
                            return;
                        }
                        this.PageBoundsOffset = Point.Empty;
                        return;
                    }
                }
                if (this.SelectedPageIndex <= 0)
                {
                    this.PageBoundsOffset = Point.Empty;
                }
                else
                {
                    PageSliderPage objB = this._PageTable[this.SelectedPageIndex - 1];
                    int num3 = 0;
                    while (true)
                    {
                        if (num3 < this._PageTable.Count)
                        {
                            PageSliderPage page4 = this._PageTable[num3];
                            Rectangle bounds = page4.Bounds;
                            if (!bounds.IntersectsWith(selectedPageBounds) || ((page4.Right - selectedPageBounds.X) < this.TriggerPageChangeOffset))
                            {
                                num3++;
                                continue;
                            }
                            objB = page4;
                        }
                        if (!ReferenceEquals(this.SelectedPage, objB))
                        {
                            this.SelectedPage = objB;
                            return;
                        }
                        this.PageBoundsOffset = Point.Empty;
                        return;
                    }
                }
            }
        }

        public PageSliderPage[] GetAllPages() => 
            this._PageTable.ToArray();

        private unsafe Rectangle GetPageBounds(PageSliderPage page)
        {
            int index = this._PageTable.IndexOf(page);
            int selectedPageIndex = this.SelectedPageIndex;
            Rectangle empty = Rectangle.Empty;
            Rectangle selectedPageBounds = this.GetSelectedPageBounds();
            if (index == selectedPageIndex)
            {
                empty = selectedPageBounds;
            }
            else if (index > selectedPageIndex)
            {
                empty = selectedPageBounds;
                if (this._Orientation == eOrientation.Horizontal)
                {
                    Rectangle* rectanglePtr1 = &empty;
                    rectanglePtr1.X += (this._PageSpacing + empty.Width) * (index - selectedPageIndex);
                }
                else
                {
                    Rectangle* rectanglePtr2 = &empty;
                    rectanglePtr2.Y += (this._PageSpacing + empty.Height) * (index - selectedPageIndex);
                }
            }
            else
            {
                empty = selectedPageBounds;
                if (this._Orientation == eOrientation.Horizontal)
                {
                    Rectangle* rectanglePtr3 = &empty;
                    rectanglePtr3.X -= (this._PageSpacing + empty.Width) * (selectedPageIndex - index);
                }
                else
                {
                    Rectangle* rectanglePtr4 = &empty;
                    rectanglePtr4.Y -= (this._PageSpacing + empty.Height) * (selectedPageIndex - index);
                }
            }
            empty.Offset(this._PageBoundsOffset);
            return empty;
        }

        private unsafe Rectangle GetSelectedPageBounds()
        {
            Rectangle rectangle = this.DeflateRectangle(base.ClientRectangle, this._PagePadding);
            if (this._Orientation == eOrientation.Horizontal)
            {
                Rectangle* rectanglePtr1 = &rectangle;
                rectanglePtr1.Width -= this._PageSpacing + this._NextPageVisibleMargin;
            }
            else
            {
                Rectangle* rectanglePtr2 = &rectangle;
                rectanglePtr2.Height -= this._PageSpacing + this._NextPageVisibleMargin;
            }
            if (this._IndicatorVisible)
            {
                if (this._StepIndicator.Dock == DockStyle.Top)
                {
                    Rectangle* rectanglePtr3 = &rectangle;
                    rectanglePtr3.Y += this._StepIndicator.Height;
                    Rectangle* rectanglePtr4 = &rectangle;
                    rectanglePtr4.Height -= this._StepIndicator.Height;
                }
                else if (this._StepIndicator.Dock == DockStyle.Bottom)
                {
                    Rectangle* rectanglePtr5 = &rectangle;
                    rectanglePtr5.Height -= this._StepIndicator.Height;
                }
                else if (this._StepIndicator.Dock == DockStyle.Left)
                {
                    Rectangle* rectanglePtr6 = &rectangle;
                    rectanglePtr6.X += this._StepIndicator.Width;
                    Rectangle* rectanglePtr7 = &rectangle;
                    rectanglePtr7.Width -= this._StepIndicator.Width;
                }
                else if (this._StepIndicator.Dock == DockStyle.Right)
                {
                    Rectangle* rectanglePtr8 = &rectangle;
                    rectanglePtr8.Width -= this._StepIndicator.Width;
                }
            }
            if (this._ScrollBarVisibility == eScrollBarVisibility.AlwaysVisible)
            {
                if (this._Orientation == eOrientation.Horizontal)
                {
                    Rectangle* rectanglePtr9 = &rectangle;
                    rectanglePtr9.Height -= this._HorizontalScrollBar.Height;
                }
                else
                {
                    Rectangle* rectanglePtr10 = &rectangle;
                    rectanglePtr10.Width -= this._HorizontalScrollBar.Width;
                }
            }
            return rectangle;
        }

        internal void MouseEnterInternal()
        {
            if (this._ScrollBarVisibility == eScrollBarVisibility.AutoVisible)
            {
                this.StartScrollBarTimer();
            }
        }

        internal void MouseLeaveInternal()
        {
            if (this._ScrollBarVisibility == eScrollBarVisibility.AutoVisible)
            {
                this.StartScrollBarTimer();
            }
        }

        protected virtual void OnAnimationTimeChanged(int oldValue, int newValue)
        {
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            if (e.Control is PageSliderPage)
            {
                PageSliderPage control = (PageSliderPage) e.Control;
                this.UpdatePageTable();
                control.Bounds = this.GetPageBounds(control);
                this.UpdateScrollBar();
            }
            base.OnControlAdded(e);
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            if (e.Control is PageSliderPage)
            {
                PageSliderPage control = (PageSliderPage) e.Control;
                int index = this._PageTable.IndexOf(control);
                this._PageTable.Remove(control);
                this.UpdatePageTable();
                if (ReferenceEquals(this._SelectedPage, control))
                {
                    this.SelectedPage = (this._PageTable.Count <= 0) ? null : this._PageTable[(index > 0) ? index-- : 0];
                }
                this.UpdateScrollBar();
                this.UpdateBoundsForAllPages(false, true);
            }
            base.OnControlRemoved(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            if (this._UpdateScrollBarVisibilityDelayed)
            {
                this._UpdateScrollBarVisibilityDelayed = false;
                this.UpdateScrollBarVisibility();
            }
            this.UpdateBoundsForAllPages(false);
            base.OnHandleCreated(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            this.StopScrollBarTimer();
            base.OnHandleDestroyed(e);
        }

        protected virtual void OnIndicatorVisibleChanged(bool oldValue, bool newValue)
        {
            this._StepIndicator.Visible = newValue;
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            if (levent.AffectedProperty == "ChildIndex")
            {
                this.UpdatePageTable();
                this.UpdateBoundsForAllPages(true, true);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if ((e.Button == MouseButtons.Left) && ((this._TouchHandler == null) && ((this._PageTable.Count > 0) && this._MouseDragEnabled)))
            {
                this._MouseDrag = true;
                this._TouchStartLocation = e.Location;
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            this.MouseEnterInternal();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            this.MouseLeaveInternal();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if ((this._ScrollBarVisibility == eScrollBarVisibility.AutoVisible) && (!this._HorizontalScrollBar.Visible && !this._VerticalScrollBar.Visible))
            {
                this.StartScrollBarTimer();
            }
            if (this._MouseDrag)
            {
                Rectangle selectedPageBounds = this.GetSelectedPageBounds();
                if (this._Orientation == eOrientation.Horizontal)
                {
                    int x = e.Location.X - this._TouchStartLocation.X;
                    int num2 = x - this._PageBoundsOffset.X;
                    this.GetPageBounds(this._PageTable[0]);
                    if (((this._PageTable[0].Left + num2) > (selectedPageBounds.X + this.MaximumReversePageOffset)) && (this.SelectedPageIndex >= 0))
                    {
                        x -= (this._PageTable[0].Left + num2) - (selectedPageBounds.X + this.MaximumReversePageOffset);
                    }
                    else if ((this._PageTable[this._PageTable.Count - 1].Left + num2) < (selectedPageBounds.X - this.MaximumReversePageOffset))
                    {
                        x += (selectedPageBounds.X - this.MaximumReversePageOffset) - (this._PageTable[this._PageTable.Count - 1].Left + num2);
                    }
                    this.PageBoundsOffset = new Point(x, 0);
                }
                else
                {
                    int y = e.Location.Y - this._TouchStartLocation.Y;
                    int num4 = y - this._PageBoundsOffset.Y;
                    this.GetPageBounds(this._PageTable[0]);
                    if (((this._PageTable[0].Top + num4) > (selectedPageBounds.Y + this.MaximumReversePageOffset)) && (this.SelectedPageIndex >= 0))
                    {
                        y -= (this._PageTable[0].Top + num4) - (selectedPageBounds.Y + this.MaximumReversePageOffset);
                    }
                    else if ((this._PageTable[this._PageTable.Count - 1].Top + num4) < (selectedPageBounds.Y - this.MaximumReversePageOffset))
                    {
                        y += (selectedPageBounds.Y - this.MaximumReversePageOffset) - (this._PageTable[this._PageTable.Count - 1].Top + num4);
                    }
                    this.PageBoundsOffset = new Point(0, y);
                }
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (this._MouseDrag)
            {
                this._MouseDrag = false;
                int num = (this._Orientation == eOrientation.Horizontal) ? this._PageBoundsOffset.X : this._PageBoundsOffset.Y;
                if (Math.Abs(num) < this.TriggerPageChangeOffset)
                {
                    this.PageBoundsOffset = Point.Empty;
                }
                else
                {
                    Rectangle selectedPageBounds = this.GetSelectedPageBounds();
                    if (num < 0)
                    {
                        if (this.SelectedPageIndex >= (this._PageTable.Count - 1))
                        {
                            this.PageBoundsOffset = Point.Empty;
                        }
                        else
                        {
                            PageSliderPage objB = this._PageTable[this.SelectedPageIndex + 1];
                            int num2 = this._PageTable.Count - 1;
                            while (true)
                            {
                                if (num2 >= 0)
                                {
                                    PageSliderPage page2 = this._PageTable[num2];
                                    Rectangle bounds = page2.Bounds;
                                    if (!bounds.IntersectsWith(selectedPageBounds) || ((selectedPageBounds.Right - page2.Left) < this.TriggerPageChangeOffset))
                                    {
                                        num2--;
                                        continue;
                                    }
                                    objB = page2;
                                }
                                if (!ReferenceEquals(this.SelectedPage, objB))
                                {
                                    this.SelectedPage = objB;
                                }
                                else
                                {
                                    this.PageBoundsOffset = Point.Empty;
                                }
                                break;
                            }
                        }
                    }
                    else if (this.SelectedPageIndex <= 0)
                    {
                        this.PageBoundsOffset = Point.Empty;
                    }
                    else
                    {
                        PageSliderPage objB = this._PageTable[this.SelectedPageIndex - 1];
                        int num3 = 0;
                        while (true)
                        {
                            if (num3 < this._PageTable.Count)
                            {
                                PageSliderPage page4 = this._PageTable[num3];
                                Rectangle bounds = page4.Bounds;
                                if (!bounds.IntersectsWith(selectedPageBounds) || ((page4.Right - selectedPageBounds.X) < this.TriggerPageChangeOffset))
                                {
                                    num3++;
                                    continue;
                                }
                                objB = page4;
                            }
                            if (!ReferenceEquals(this.SelectedPage, objB))
                            {
                                this.SelectedPage = objB;
                            }
                            else
                            {
                                this.PageBoundsOffset = Point.Empty;
                            }
                            break;
                        }
                    }
                }
            }
            base.OnMouseUp(e);
        }

        protected virtual void OnNextPageVisibleMarginChanged(int oldValue, int newValue)
        {
            this.UpdateBoundsForAllPages(false);
        }

        protected virtual void OnOrientationChanged(eOrientation oldValue, eOrientation newValue)
        {
            this.UpdateBoundsForAllPages(false);
        }

        protected virtual void OnPagePaddingChanged(FastReport.DevComponents.DotNetBar.Padding oldValue, FastReport.DevComponents.DotNetBar.Padding newValue)
        {
            this.UpdateBoundsForAllPages(false);
        }

        protected virtual void OnPageSpacingChanged(int oldValue, int newValue)
        {
            this.UpdateBoundsForAllPages(false);
        }

        protected override void OnResize(EventArgs e)
        {
            this.UpdateBoundsForAllPages(false);
            base.OnResize(e);
        }

        protected virtual void OnScrollBarVisibilityChanged(eScrollBarVisibility oldValue, eScrollBarVisibility newValue)
        {
            if (base.IsHandleCreated)
            {
                this.UpdateScrollBarVisibility();
            }
            else
            {
                this._UpdateScrollBarVisibilityDelayed = true;
            }
        }

        protected virtual void OnSelectedPageChanged(EventArgs e)
        {
            EventHandler selectedPageChanged = this.SelectedPageChanged;
            if (selectedPageChanged != null)
            {
                selectedPageChanged(this, e);
            }
        }

        protected virtual void OnSelectedPageChanged(PageSliderPage oldValue, PageSliderPage newValue)
        {
            if (this._AnimationTime > 0)
            {
                this.AnimatePageTransition(oldValue, newValue);
            }
            else
            {
                this.UpdateBoundsForAllPages(false);
            }
            this.UpdateScrollBar();
            this._StepIndicator.CurrentStep = this.SelectedPageIndex + 1;
            this.OnSelectedPageChanged(EventArgs.Empty);
        }

        protected virtual void OnTouchEnabledChanged(eTouchHandling oldValue, eTouchHandling newValue)
        {
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            if ((this._ScrollBarVisibility == eScrollBarVisibility.AutoVisible) && base.Visible)
            {
                this.StartScrollBarTimer();
            }
            base.OnVisibleChanged(e);
        }

        private bool ProcessTouch(GestureEventArgs e)
        {
            if (this._TouchEnabled == eTouchHandling.No)
            {
                return false;
            }
            if (this._TouchEnabled != eTouchHandling.ClientContentOnly)
            {
                return true;
            }
            NativeFunctions.POINT p = new NativeFunctions.POINT(e.Location);
            IntPtr handle = NativeFunctions.ChildWindowFromPoint(base.Handle, p);
            if (handle == IntPtr.Zero)
            {
                return false;
            }
            Control objA = FromChildHandle(handle);
            if (objA == null)
            {
                return false;
            }
            if (objA is PageSliderPage)
            {
                handle = NativeFunctions.ChildWindowFromPoint(objA.Handle, p);
                if (handle == IntPtr.Zero)
                {
                    return false;
                }
                objA = FromChildHandle(handle);
                if ((objA == null) || ((objA is PageSliderPage) || ((objA is StepIndicator) || ((objA is Label) || (objA is LabelX)))))
                {
                    return true;
                }
            }
            return (ReferenceEquals(objA, this) || (objA is StepIndicator));
        }

        public void RemoveAllPages()
        {
            // Invalid method body.
        }

        private void ScrollBarScroll(object sender, ScrollEventArgs e)
        {
            if (e.Type != ScrollEventType.EndScroll)
            {
                if (!this._IsScrolling)
                {
                    this._InitialScrollValue = (this._Orientation != eOrientation.Horizontal) ? this._VerticalScrollBar.Value : this._HorizontalScrollBar.Value;
                    this._IsScrolling = true;
                }
                if (e.ScrollOrientation == ScrollOrientation.HorizontalScroll)
                {
                    this.PageBoundsOffset = new Point(this._InitialScrollValue - e.NewValue, 0);
                }
                else
                {
                    this.PageBoundsOffset = new Point(0, this._InitialScrollValue - e.NewValue);
                }
            }
            else
            {
                this._IsScrolling = false;
                Rectangle selectedPageBounds = this.GetSelectedPageBounds();
                PageSliderPage selectedPage = this.SelectedPage;
                if (e.NewValue > this._InitialScrollValue)
                {
                    for (int i = this._PageTable.Count - 1; i >= 0; i--)
                    {
                        PageSliderPage page2 = this._PageTable[i];
                        Rectangle bounds = page2.Bounds;
                        if (bounds.IntersectsWith(selectedPageBounds) && ((selectedPageBounds.Right - page2.Left) >= this.TriggerPageChangeOffset))
                        {
                            selectedPage = page2;
                            break;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < this._PageTable.Count; i++)
                    {
                        PageSliderPage page3 = this._PageTable[i];
                        Rectangle bounds = page3.Bounds;
                        if (bounds.IntersectsWith(selectedPageBounds) && ((page3.Right - selectedPageBounds.X) >= this.TriggerPageChangeOffset))
                        {
                            selectedPage = page3;
                            break;
                        }
                    }
                }
                if (ReferenceEquals(this.SelectedPage, selectedPage))
                {
                    this.PageBoundsOffset = Point.Empty;
                }
                else
                {
                    this.SelectedPage = selectedPage;
                    if (this._Orientation == eOrientation.Horizontal)
                    {
                        this._HorizontalScrollBar.Value = Math.Abs(this._PageTable[0].Left);
                    }
                    else
                    {
                        this._VerticalScrollBar.Value = Math.Abs(this._PageTable[0].Top);
                    }
                }
            }
        }

        private void ScrollBarTimerTick(object sender, EventArgs e)
        {
            bool flag = false;
            Point pt = base.PointToClient(Control.MousePosition);
            if (base.ClientRectangle.Contains(pt))
            {
                if ((!this._LastMousePosition.IsEmpty && (this._LastMousePosition == pt)) && ((!this._HorizontalScrollBar.Bounds.Contains(pt) && this._HorizontalScrollBar.Visible) || (!this._VerticalScrollBar.Bounds.Contains(pt) && this._VerticalScrollBar.Visible)))
                {
                    flag = true;
                }
            }
            else if (!this._LastMousePosition.IsEmpty)
            {
                flag = true;
            }
            this._LastMousePosition = pt;
            if (flag)
            {
                this.StopScrollBarTimer();
                this._HorizontalScrollBar.Visible = false;
                this._VerticalScrollBar.Visible = false;
                this._LastMousePosition = Point.Empty;
            }
        }

        internal void StartPageDrag()
        {
            if (this._PageMouseDragEnabled && (!this._MouseDrag && ((Control.MouseButtons == MouseButtons.Left) && ((this._TouchHandler == null) && (this._PageTable.Count > 0)))))
            {
                base.Capture = true;
                this._MouseDrag = true;
                this._TouchStartLocation = base.PointToClient(Control.MousePosition);
            }
        }

        private void StartScrollBarTimer()
        {
            if (this._Orientation == eOrientation.Horizontal)
            {
                this._HorizontalScrollBar.Visible = true;
                this._VerticalScrollBar.Visible = false;
            }
            else
            {
                this._HorizontalScrollBar.Visible = false;
                this._VerticalScrollBar.Visible = true;
            }
            if (this._ScrollBarTimer == null)
            {
                this._ScrollBarTimer = new System.Windows.Forms.Timer();
                this._ScrollBarTimer.Tick += new EventHandler(this.ScrollBarTimerTick);
                this._ScrollBarTimer.Interval = this._AutoScrollBarVisibleTime;
            }
            this._ScrollBarTimer.Stop();
            this._ScrollBarTimer.Start();
        }

        private void StopScrollBarTimer()
        {
            System.Windows.Forms.Timer timer = this._ScrollBarTimer;
            this._ScrollBarTimer = null;
            if (timer != null)
            {
                timer.Tick -= new EventHandler(this.ScrollBarTimerTick);
                timer.Stop();
                timer.Dispose();
            }
        }

        private void TouchHandlerPan(object sender, GestureEventArgs e)
        {
            if (this._TouchDrag)
            {
                Rectangle selectedPageBounds = this.GetSelectedPageBounds();
                if (this._Orientation == eOrientation.Horizontal)
                {
                    int x = e.Location.X - this._TouchStartLocation.X;
                    int num2 = x - this._PageBoundsOffset.X;
                    this.GetPageBounds(this._PageTable[0]);
                    bool flag = false;
                    if (((this._PageTable[0].Left + num2) > (selectedPageBounds.X + this.MaximumReversePageOffset)) && (this.SelectedPageIndex >= 0))
                    {
                        x -= (this._PageTable[0].Left + num2) - (selectedPageBounds.X + this.MaximumReversePageOffset);
                        flag = true;
                    }
                    else if ((this._PageTable[this._PageTable.Count - 1].Left + num2) < (selectedPageBounds.X - this.MaximumReversePageOffset))
                    {
                        x += (selectedPageBounds.X - this.MaximumReversePageOffset) - (this._PageTable[this._PageTable.Count - 1].Left + num2);
                        flag = true;
                    }
                    this.PageBoundsOffset = new Point(x, 0);
                    if (flag && e.IsInertia)
                    {
                        this.EndTouchPan();
                    }
                }
                else
                {
                    int y = e.Location.Y - this._TouchStartLocation.Y;
                    int num4 = y - this._PageBoundsOffset.Y;
                    this.GetPageBounds(this._PageTable[0]);
                    bool flag2 = false;
                    if (((this._PageTable[0].Top + num4) > (selectedPageBounds.Y + this.MaximumReversePageOffset)) && (this.SelectedPageIndex >= 0))
                    {
                        y -= (this._PageTable[0].Top + num4) - (selectedPageBounds.Y + this.MaximumReversePageOffset);
                        flag2 = true;
                    }
                    else if ((this._PageTable[this._PageTable.Count - 1].Top + num4) < (selectedPageBounds.Y - this.MaximumReversePageOffset))
                    {
                        y += (selectedPageBounds.Y - this.MaximumReversePageOffset) - (this._PageTable[this._PageTable.Count - 1].Top + num4);
                        flag2 = true;
                    }
                    this.PageBoundsOffset = new Point(0, y);
                    if (flag2 && e.IsInertia)
                    {
                        this.EndTouchPan();
                    }
                }
                e.Handled = true;
            }
        }

        private void TouchHandlerPanBegin(object sender, GestureEventArgs e)
        {
            if (this.ProcessTouch(e))
            {
                this._TouchDrag = true;
                this._TouchStartLocation = e.Location;
                e.Handled = true;
            }
        }

        private void TouchHandlerPanEnd(object sender, GestureEventArgs e)
        {
            if (this._TouchDrag)
            {
                this.EndTouchPan();
                e.Handled = true;
            }
        }

        private void UpdateBoundsForAllPages(bool updateControl)
        {
            this.UpdateBoundsForAllPages(updateControl, false);
        }

        private void UpdateBoundsForAllPages(bool updateControl, bool syncPageIndicator)
        {
            Rectangle selectedPageBounds = this.GetSelectedPageBounds();
            int num = -1;
            for (int i = 0; i < this._PageTable.Count; i++)
            {
                PageSliderPage page = this._PageTable[i];
                page.Bounds = this.GetPageBounds(page);
                if (updateControl && page.Bounds.IntersectsWith(base.ClientRectangle))
                {
                    base.Update();
                }
                if ((syncPageIndicator && !this._PageBoundsOffset.IsEmpty) && (page.Bounds.IntersectsWith(selectedPageBounds) && (num == -1)))
                {
                    num = i + 1;
                }
            }
            if (syncPageIndicator && this._PageBoundsOffset.IsEmpty)
            {
                num = this.SelectedPageIndex + 1;
            }
            if (syncPageIndicator && (num > 0))
            {
                this._StepIndicator.CurrentStep = num;
            }
            this.UpdateScrollBar();
        }

        private void UpdatePageTable()
        {
            this._PageTable.Clear();
            foreach (Control control in base.Controls)
            {
                PageSliderPage item = control as PageSliderPage;
                if (item != null)
                {
                    bool flag = true;
                    int index = 0;
                    while (true)
                    {
                        if (index < this._PageTable.Count)
                        {
                            if (this._PageTable[index].PageNumber <= item.PageNumber)
                            {
                                index++;
                                continue;
                            }
                            this._PageTable.Insert(index, item);
                            flag = false;
                        }
                        if (flag)
                        {
                            this._PageTable.Add(item);
                        }
                        break;
                    }
                }
            }
            this._StepIndicator.StepCount = this._PageTable.Count;
            this._StepIndicator.CurrentStep = this.SelectedPageIndex + 1;
        }

        private void UpdateScrollBar()
        {
            int selectedPageIndex = this.SelectedPageIndex;
            Rectangle selectedPageBounds = this.GetSelectedPageBounds();
            Rectangle empty = Rectangle.Empty;
            Rectangle bounds = Rectangle.Empty;
            if (this._PageTable.Count > 0)
            {
                empty = this._PageTable[0].Bounds;
                bounds = this._PageTable[this._PageTable.Count - 1].Bounds;
            }
            if (this._Orientation != eOrientation.Horizontal)
            {
                this._VerticalScrollBar.Minimum = 0;
                this._VerticalScrollBar.Maximum = Math.Max(1, (bounds.Bottom - empty.Y) + ((selectedPageIndex == -1) ? empty.Y : 0));
                this._VerticalScrollBar.LargeChange = Math.Max(1, selectedPageBounds.Height);
                this._VerticalScrollBar.SmallChange = 0x20;
                if (!this._IsScrolling && (selectedPageIndex != -1))
                {
                    this._VerticalScrollBar.Value = Math.Min(Math.Max(this._VerticalScrollBar.Minimum, Math.Abs(empty.Y)), this._VerticalScrollBar.Maximum);
                }
            }
            else
            {
                this._HorizontalScrollBar.Minimum = 0;
                this._HorizontalScrollBar.Maximum = Math.Max(1, (bounds.Right - empty.X) + ((selectedPageIndex == -1) ? empty.X : 0));
                this._HorizontalScrollBar.LargeChange = Math.Max(1, selectedPageBounds.Width);
                this._HorizontalScrollBar.SmallChange = 0x20;
                if (!this._IsScrolling && (selectedPageIndex != -1))
                {
                    this._HorizontalScrollBar.Value = Math.Min(Math.Max(this._HorizontalScrollBar.Minimum, Math.Abs(empty.X)), this._HorizontalScrollBar.Maximum);
                }
            }
        }

        private void UpdateScrollBarVisibility()
        {
            if (this._ScrollBarVisibility == eScrollBarVisibility.Hidden)
            {
                this.StopScrollBarTimer();
                this._HorizontalScrollBar.Visible = false;
                this._VerticalScrollBar.Visible = false;
                this.UpdateBoundsForAllPages(false);
            }
            else if (this._ScrollBarVisibility != eScrollBarVisibility.AlwaysVisible)
            {
                Point pt = base.PointToClient(Control.MousePosition);
                if ((this._ScrollBarTimer == null) && base.ClientRectangle.Contains(pt))
                {
                    this.StartScrollBarTimer();
                }
            }
            else
            {
                this.StopScrollBarTimer();
                if (this._Orientation == eOrientation.Horizontal)
                {
                    if (!this._HorizontalScrollBar.Visible)
                    {
                        this._HorizontalScrollBar.Visible = true;
                        if (!base.IsHandleCreated && (this._HorizontalScrollBar.Width == 0))
                        {
                            this._HorizontalScrollBar.Bounds = new Rectangle(base.ClientRectangle.X, base.ClientRectangle.Bottom - this._HorizontalScrollBar.Height, base.ClientRectangle.Width, this._HorizontalScrollBar.Height);
                        }
                        this.UpdateBoundsForAllPages(false);
                    }
                    this._VerticalScrollBar.Visible = false;
                }
                else
                {
                    this._HorizontalScrollBar.Visible = false;
                    if (!this._VerticalScrollBar.Visible)
                    {
                        this._VerticalScrollBar.Visible = true;
                        this.UpdateBoundsForAllPages(false);
                    }
                }
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == 0x319)
            {
                int appCommandLParam = FastReport.DevComponents.DotNetBar.WinApi.GetAppCommandLParam(m.LParam);
                if (appCommandLParam == 1)
                {
                    if (this.SelectedPageIndex > 0)
                    {
                        this.SelectedPageIndex--;
                    }
                    m.Result = new IntPtr(1);
                }
                else if (appCommandLParam == 2)
                {
                    if (this.SelectedPageIndex < (this._PageTable.Count - 1))
                    {
                        this.SelectedPageIndex++;
                    }
                    m.Result = new IntPtr(1);
                }
            }
            base.WndProc(ref m);
        }

        protected override Size DefaultSize =>
            new Size(300, 200);

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether current page indicator is visible.")]
        public bool IndicatorVisible
        {
            get => 
                this._IndicatorVisible;
            set
            {
                if (value != this._IndicatorVisible)
                {
                    bool oldValue = this._IndicatorVisible;
                    this._IndicatorVisible = value;
                    this.OnIndicatorVisibleChanged(oldValue, value);
                }
            }
        }

        private Point PageBoundsOffset
        {
            get => 
                this._PageBoundsOffset;
            set
            {
                if (this._PageBoundsOffset != value)
                {
                    this._PageBoundsOffset = value;
                    this.UpdateBoundsForAllPages(true, true);
                }
            }
        }

        [Category("Appearance"), Description("Indicates selected page."), DefaultValue((string) null)]
        public PageSliderPage SelectedPage
        {
            get => 
                this._SelectedPage;
            set
            {
                if (!ReferenceEquals(value, this._SelectedPage))
                {
                    PageSliderPage oldValue = this._SelectedPage;
                    this._SelectedPage = value;
                    this.OnSelectedPageChanged(oldValue, value);
                }
            }
        }

        public int AnimationTime
        {
            get => 
                this._AnimationTime;
            set
            {
                if (value != this._AnimationTime)
                {
                    int oldValue = this._AnimationTime;
                    this._AnimationTime = value;
                    this.OnAnimationTimeChanged(oldValue, value);
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedPageIndex
        {
            get => 
                (this._SelectedPage != null) ? this._PageTable.IndexOf(this._SelectedPage) : -1;
            set
            {
                if ((value < 0) || (value >= this._PageTable.Count))
                {
                    throw new ArgumentOutOfRangeException("SelectedPageIndex must be greater or equal than 0 and less or equal than number of pages added to control.");
                }
                this.SelectedPage = this._PageTable[value];
            }
        }

        [Browsable(false)]
        public int PageCount =>
            this._PageTable.Count;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.DevComponents.DotNetBar.Padding PagePadding
        {
            get => 
                this._PagePadding;
            set
            {
                if (!ReferenceEquals(value, this._PagePadding))
                {
                    FastReport.DevComponents.DotNetBar.Padding oldValue = this._PagePadding;
                    this._PagePadding = value;
                    this.OnPagePaddingChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Description("Indicates spacing in pixels between pages."), DefaultValue(0x30)]
        public int PageSpacing
        {
            get => 
                this._PageSpacing;
            set
            {
                if (value != this._PageSpacing)
                {
                    int oldValue = this._PageSpacing;
                    this._PageSpacing = value;
                    this.OnPageSpacingChanged(oldValue, value);
                }
            }
        }

        [DefaultValue(50)]
        public int NextPageVisibleMargin
        {
            get => 
                this._NextPageVisibleMargin;
            set
            {
                if (value != this._NextPageVisibleMargin)
                {
                    int oldValue = this._NextPageVisibleMargin;
                    this._NextPageVisibleMargin = value;
                    this.OnNextPageVisibleMarginChanged(oldValue, value);
                }
            }
        }

        [DefaultValue(0), Category("Appearance"), Description("Indicates page layout orientation.")]
        public eOrientation Orientation
        {
            get => 
                this._Orientation;
            set
            {
                if (value != this._Orientation)
                {
                    eOrientation oldValue = this._Orientation;
                    this._Orientation = value;
                    this.OnOrientationChanged(oldValue, value);
                }
            }
        }

        [DefaultValue(true), Description("Indicates whether page can be dragged using mouse to change currently selected page"), Category("Behavior")]
        public bool PageMouseDragEnabled
        {
            get => 
                this._PageMouseDragEnabled;
            set => 
                this._PageMouseDragEnabled = value;
        }

        [Description("Indicates whether selected page can be changed by using mouse drag on PageSlider client area which is not covered by pages."), DefaultValue(true), Category("Behavior")]
        public bool MouseDragEnabled
        {
            get => 
                this._MouseDragEnabled;
            set => 
                this._MouseDragEnabled = value;
        }

        private int MaximumReversePageOffset =>
            Math.Min(0x20, base.Width / 6);

        private int TriggerPageChangeOffset =>
            Math.Max(0x20, base.Width / 5);

        [Description("Indicates scrollbar visibility."), DefaultValue(1), Category("Behavior")]
        public eScrollBarVisibility ScrollBarVisibility
        {
            get => 
                this._ScrollBarVisibility;
            set
            {
                if (value != this._ScrollBarVisibility)
                {
                    eScrollBarVisibility oldValue = this._ScrollBarVisibility;
                    this._ScrollBarVisibility = value;
                    this.OnScrollBarVisibilityChanged(oldValue, value);
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int AutoScrollBarVisibleTime
        {
            get => 
                this._AutoScrollBarVisibleTime;
            set => 
                this._AutoScrollBarVisibleTime = value;
        }

        [Description("Indicates whether native touch support in control is enabled if available on target system."), Category("Behavior"), DefaultValue(0)]
        public eTouchHandling TouchEnabled
        {
            get => 
                this._TouchEnabled;
            set
            {
                if (value != this._TouchEnabled)
                {
                    eTouchHandling oldValue = this._TouchEnabled;
                    this._TouchEnabled = value;
                    this.OnTouchEnabledChanged(oldValue, value);
                }
            }
        }
    }
}

