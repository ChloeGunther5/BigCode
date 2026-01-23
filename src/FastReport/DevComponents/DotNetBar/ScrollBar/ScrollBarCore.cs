namespace FastReport.DevComponents.DotNetBar.ScrollBar
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Metro.Rendering;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    public class ScrollBarCore : IDisposable
    {
        private Rectangle m_DisplayRectangle;
        private eOrientation m_Orientation;
        private Size m_VThumbSize;
        private Size m_HThumbSize;
        private Rectangle m_ThumbDecrease;
        private Rectangle m_ThumbIncrease;
        private Rectangle m_Track;
        private eScrollPart m_MouseOverPart;
        private Control m_ParentControl;
        private bool m_MouseDown;
        private System.Windows.Forms.Timer m_ClickTimer;
        private int m_MouseDownTrackOffset;
        private Bitmap m_CashedView;
        private bool m_ViewExpired;
        private bool m_PassiveScrollBar;
        private bool m_IsAppScrollBarStyle;
        private EventHandler ValueChanged;
        private bool m_IsScrollBarParent;
        private bool m_IsAdvScrollBar;
        private int m_AutoClickCount;
        private ScrollEventHandler Scroll;
        private bool _IsPainting;
        private bool m_HasBorder;
        private bool m_SideBorderOnly;
        private int m_Minimum;
        private int m_Maximum;
        private int m_SmallChange;
        private int m_LargeChange;
        private int m_Value;
        private bool _RaiseEndScroll;
        private bool m_Visible;
        private bool m_Enabled;

        public event ScrollEventHandler Scroll
        {
            add
            {
                ScrollEventHandler scroll = this.Scroll;
                while (true)
                {
                    ScrollEventHandler comparand = scroll;
                    ScrollEventHandler handler3 = comparand + value;
                    scroll = Interlocked.CompareExchange<ScrollEventHandler>(ref this.Scroll, handler3, comparand);
                    if (ReferenceEquals(scroll, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ScrollEventHandler scroll = this.Scroll;
                while (true)
                {
                    ScrollEventHandler comparand = scroll;
                    ScrollEventHandler handler3 = comparand - value;
                    scroll = Interlocked.CompareExchange<ScrollEventHandler>(ref this.Scroll, handler3, comparand);
                    if (ReferenceEquals(scroll, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler ValueChanged
        {
            add
            {
                EventHandler valueChanged = this.ValueChanged;
                while (true)
                {
                    EventHandler comparand = valueChanged;
                    EventHandler handler3 = comparand + value;
                    valueChanged = Interlocked.CompareExchange<EventHandler>(ref this.ValueChanged, handler3, comparand);
                    if (ReferenceEquals(valueChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler valueChanged = this.ValueChanged;
                while (true)
                {
                    EventHandler comparand = valueChanged;
                    EventHandler handler3 = comparand - value;
                    valueChanged = Interlocked.CompareExchange<EventHandler>(ref this.ValueChanged, handler3, comparand);
                    if (ReferenceEquals(valueChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ScrollBarCore() : this(null)
        {
        }

        public ScrollBarCore(Control parentControl) : this(parentControl, false)
        {
        }

        public ScrollBarCore(Control parentControl, bool isPassive)
        {
            this.m_DisplayRectangle = Rectangle.Empty;
            this.m_Orientation = eOrientation.Vertical;
            this.m_VThumbSize = new Size(15, 0x11);
            this.m_HThumbSize = new Size(0x11, 15);
            this.m_ThumbDecrease = Rectangle.Empty;
            this.m_ThumbIncrease = Rectangle.Empty;
            this.m_Track = Rectangle.Empty;
            this.m_MouseOverPart = eScrollPart.None;
            this.m_ViewExpired = true;
            this.m_HasBorder = true;
            this.m_SmallChange = 1;
            this.m_LargeChange = 0x10;
            this.m_Visible = true;
            this.m_Enabled = true;
            this.m_ParentControl = parentControl;
            this.m_IsScrollBarParent = (this.m_ParentControl is ScrollBar) || (this.m_ParentControl is ScrollBarAdv);
            this.m_IsAdvScrollBar = this.m_ParentControl is ScrollBarAdv;
            this.m_PassiveScrollBar = isPassive;
            this.DisposeCashedView();
        }

        private void ClickTimer_Tick(object sender, EventArgs e)
        {
            Control parentControl = this.m_ParentControl;
            if (this.m_MouseDown && (this.m_MouseOverPart == eScrollPart.ThumbDecrease))
            {
                this.SetValue(this.Value - this.m_SmallChange, ScrollEventType.SmallDecrement);
            }
            else if (this.m_MouseDown && (this.m_MouseOverPart == eScrollPart.ThumbIncrease))
            {
                this.SetValue(this.Value + this.m_SmallChange, ScrollEventType.SmallIncrement);
            }
            else if (this.m_MouseDown && ((this.m_MouseOverPart == eScrollPart.Control) && (parentControl != null)))
            {
                Point pt = parentControl.PointToClient(Control.MousePosition);
                if (!this.m_Track.Contains(pt))
                {
                    this.MousePageDown(pt);
                }
                else
                {
                    this.DisposeTimer();
                    this.m_MouseDown = false;
                }
            }
            this.m_AutoClickCount++;
            if ((this.m_AutoClickCount > 4) && ((this.m_ClickTimer != null) && (this.m_ClickTimer.Interval > 20)))
            {
                this.m_ClickTimer.Interval -= 10;
            }
        }

        public void Dispose()
        {
            this.DisposeTimer();
            this.DisposeCashedView();
            this.m_ParentControl = null;
        }

        internal void DisposeCashedView()
        {
            if (this.m_CashedView != null)
            {
                this.m_CashedView.Dispose();
                this.m_CashedView = null;
            }
        }

        private void DisposeTimer()
        {
            System.Windows.Forms.Timer clickTimer = this.m_ClickTimer;
            this.m_ClickTimer = null;
            if (clickTimer != null)
            {
                clickTimer.Enabled = false;
                clickTimer.Tick -= new EventHandler(this.ClickTimer_Tick);
                clickTimer.Dispose();
            }
        }

        private int GetAvailableTrackArea()
        {
            Rectangle displayRectangle = this.m_DisplayRectangle;
            if (this.m_HasBorder)
            {
                displayRectangle.Inflate(-1, -1);
            }
            int height = displayRectangle.Height;
            height = (this.m_Orientation != eOrientation.Horizontal) ? (height - (this.m_VThumbSize.Height * 2)) : (displayRectangle.Width - (this.m_HThumbSize.Width * 2));
            return Math.Max(height, 8);
        }

        internal int GetMaximumValue() => 
            !this.m_IsScrollBarParent ? this.m_Maximum : ((this.m_Maximum - this.m_LargeChange) + 1);

        private ScrollBarPainter GetScrollBarPainter()
        {
            ScrollBarPainter painter = null;
            if (StyleManager.IsMetro(StyleManager.Style))
            {
                MetroScrollBarPainter painter2 = new MetroScrollBarPainter {
                    ColorTable = ((Office2007Renderer) GlobalManager.Renderer).ColorTable,
                    AppStyleScrollBar = this.m_IsAppScrollBarStyle
                };
                painter = painter2;
            }
            else
            {
                Office2007ScrollBarPainter painter3 = new Office2007ScrollBarPainter {
                    ColorTable = ((Office2007Renderer) GlobalManager.Renderer).ColorTable,
                    AppStyleScrollBar = this.m_IsAppScrollBarStyle
                };
                painter = painter3;
            }
            return painter;
        }

        private int GetTrackPosition()
        {
            int trackSize = this.GetTrackSize();
            int num2 = this.GetAvailableTrackArea() - trackSize;
            int num3 = Math.Min(num2, Math.Max((int) (num2 * (((float) this.m_Value) / ((float) this.GetMaximumValue()))), 0));
            return ((this.m_Orientation != eOrientation.Vertical) ? (num3 + this.m_HThumbSize.Width) : (num3 + this.m_VThumbSize.Height));
        }

        private int GetTrackSize()
        {
            int availableTrackArea = this.GetAvailableTrackArea();
            return Math.Min(Math.Max(14, (int) (availableTrackArea * (((float) this.m_LargeChange) / ((float) ((this.m_Maximum - this.m_Minimum) + 1))))), availableTrackArea);
        }

        private void Invalidate()
        {
            this.m_ViewExpired = true;
            Control parentControl = this.m_ParentControl;
            if ((parentControl != null) && !this.m_PassiveScrollBar)
            {
                parentControl.Invalidate(this.m_DisplayRectangle);
                parentControl.Update();
            }
        }

        internal void InvalidateScrollBar()
        {
            this.DisposeCashedView();
            Control parentControl = this.m_ParentControl;
            if (parentControl != null)
            {
                parentControl.Invalidate();
            }
        }

        public void MouseDown(MouseEventArgs e)
        {
            if (this.m_MouseOverPart != eScrollPart.None)
            {
                this.m_MouseDown = true;
                if (this.m_PassiveScrollBar)
                {
                    this.m_ViewExpired = true;
                }
                else
                {
                    this.m_MouseDownTrackOffset = (this.m_Orientation != eOrientation.Vertical) ? (e.X - this.m_Track.X) : (e.Y - this.m_Track.Y);
                    if (this.m_MouseOverPart == eScrollPart.ThumbDecrease)
                    {
                        this.SetValue(this.Value - this.m_SmallChange, ScrollEventType.SmallDecrement);
                    }
                    else if (this.m_MouseOverPart == eScrollPart.ThumbIncrease)
                    {
                        this.SetValue(this.Value + this.m_SmallChange, ScrollEventType.SmallIncrement);
                    }
                    else if (this.m_MouseOverPart != eScrollPart.Track)
                    {
                        if (this.m_MouseOverPart == eScrollPart.Control)
                        {
                            this.MousePageDown(new Point(e.X, e.Y));
                        }
                    }
                    else
                    {
                        this.Invalidate();
                        if (this.m_ParentControl != null)
                        {
                            this.m_ParentControl.Capture = true;
                        }
                    }
                    this.SetupClickTimer();
                }
            }
        }

        public void MouseLeave()
        {
            if ((this.m_MouseOverPart != eScrollPart.None) && (!this.m_MouseDown || ((this.m_MouseOverPart != eScrollPart.Track) && ((this.m_MouseOverPart == eScrollPart.None) || !this.m_PassiveScrollBar))))
            {
                this.m_MouseOverPart = eScrollPart.None;
                this.Invalidate();
            }
        }

        public void MouseMove(MouseEventArgs e)
        {
            if (this.m_Enabled)
            {
                Point p = new Point(e.X, e.Y);
                if (this.m_MouseDown && (this.m_MouseOverPart == eScrollPart.Track))
                {
                    if (!this.m_PassiveScrollBar)
                    {
                        int num = this.ValueFromMouseCoordinates(p);
                        this.SetValue(num, ScrollEventType.ThumbTrack);
                    }
                }
                else if ((e.Button == MouseButtons.None) || (this.m_MouseOverPart == eScrollPart.None))
                {
                    if (!this.m_DisplayRectangle.Contains(p))
                    {
                        if (this.m_MouseOverPart != eScrollPart.None)
                        {
                            this.m_MouseOverPart = eScrollPart.None;
                            this.Invalidate();
                        }
                    }
                    else
                    {
                        eScrollPart control = eScrollPart.Control;
                        if (this.m_ThumbDecrease.Contains(p))
                        {
                            control = eScrollPart.ThumbDecrease;
                        }
                        else if (this.m_ThumbIncrease.Contains(p))
                        {
                            control = eScrollPart.ThumbIncrease;
                        }
                        else if (this.m_Track.Contains(p))
                        {
                            control = eScrollPart.Track;
                        }
                        if (this.m_MouseOverPart != control)
                        {
                            this.m_MouseOverPart = control;
                            this.Invalidate();
                        }
                    }
                }
            }
        }

        private void MousePageDown(Point p)
        {
            if (((this.m_Orientation == eOrientation.Vertical) && ((p.Y < this.m_Track.Y) || (p.Y > this.m_Track.Bottom))) || ((this.m_Orientation == eOrientation.Horizontal) && ((p.X < this.m_Track.X) || (p.X > this.m_Track.Right))))
            {
                if ((this.m_Orientation != eOrientation.Vertical) || (this.m_Track.Y <= p.Y))
                {
                    if ((this.m_Orientation != eOrientation.Horizontal) || (this.m_Track.X <= p.X))
                    {
                        if (this.m_IsScrollBarParent)
                        {
                            if ((this.Value + this.LargeChange) > this.GetMaximumValue())
                            {
                                this.SetValue(this.GetMaximumValue(), ScrollEventType.LargeIncrement);
                                return;
                            }
                            this.SetValue(this.Value + this.LargeChange, ScrollEventType.LargeIncrement);
                            return;
                        }
                        this.SetValue(this.Value + this.LargeChange, ScrollEventType.LargeIncrement);
                    }
                    else
                    {
                        goto TR_0000;
                    }
                }
                else
                {
                    goto TR_0000;
                }
            }
            return;
        TR_0000:
            this.SetValue(this.Value - this.LargeChange, ScrollEventType.LargeDecrement);
        }

        public void MouseUp(MouseEventArgs e)
        {
            if ((this.m_ParentControl != null) && this.m_ParentControl.Capture)
            {
                this.m_ParentControl.Capture = false;
            }
            if (this.m_MouseDown)
            {
                if ((this.m_MouseOverPart != eScrollPart.None) && this._RaiseEndScroll)
                {
                    if (this.m_MouseOverPart == eScrollPart.Track)
                    {
                        this.OnScroll(new ScrollEventArgs(ScrollEventType.ThumbPosition, this.Value, this.Value, this.ScrollOrientation));
                    }
                    this.OnScroll(new ScrollEventArgs(ScrollEventType.EndScroll, this.Value, this.Value, this.ScrollOrientation));
                    this._RaiseEndScroll = false;
                }
                this.DisposeTimer();
                this.m_MouseDown = false;
                this.Invalidate();
            }
            if (!this.DisplayRectangle.Contains(e.X, e.Y))
            {
                this.MouseLeave();
            }
        }

        private int NormalizeValue(int value)
        {
            int num = this.m_IsAdvScrollBar ? this.GetMaximumValue() : this.m_Maximum;
            if (value < this.m_Minimum)
            {
                value = this.m_Minimum;
            }
            if (value > num)
            {
                value = num;
            }
            return value;
        }

        private void OnScroll(ScrollEventArgs e)
        {
            ScrollEventHandler scroll = this.Scroll;
            if (scroll != null)
            {
                scroll(this, e);
            }
        }

        public void Paint(ItemPaintArgs p)
        {
            if (!this._IsPainting)
            {
                this._IsPainting = true;
                try
                {
                    ScrollBarPainter scrollBarPainter;
                    if (this.m_DisplayRectangle.IsEmpty)
                    {
                        return;
                    }
                    else if (this.m_DisplayRectangle.Width <= 0)
                    {
                        return;
                    }
                    else if (this.m_DisplayRectangle.Height <= 0)
                    {
                        return;
                    }
                    else
                    {
                        if (p.Graphics != null)
                        {
                            scrollBarPainter = this.GetScrollBarPainter();
                            if (this.m_CashedView != null)
                            {
                                goto TR_0029;
                            }
                            else
                            {
                                try
                                {
                                    this.m_CashedView = new Bitmap(this.m_DisplayRectangle.Width, this.m_DisplayRectangle.Height, p.Graphics);
                                    goto TR_002A;
                                }
                                catch
                                {
                                }
                            }
                        }
                        return;
                    }
                    goto TR_002A;
                TR_0029:
                    if (!this.m_ViewExpired)
                    {
                        Bitmap cashedView = this.m_CashedView;
                        if (cashedView != null)
                        {
                            p.Graphics.DrawImageUnscaled(cashedView, this.m_DisplayRectangle.Location);
                        }
                    }
                    else
                    {
                        using (Graphics graphics = Graphics.FromImage(this.m_CashedView))
                        {
                            if (!this.m_DisplayRectangle.Location.IsEmpty)
                            {
                                graphics.TranslateTransform((float) -this.m_DisplayRectangle.X, (float) -this.m_DisplayRectangle.Y);
                            }
                            eScrollBarState controlMouseOver = this.m_Enabled ? eScrollBarState.Normal : eScrollBarState.Disabled;
                            if (this.m_Enabled && ((this.m_MouseOverPart != eScrollPart.None) || this.IsFocused))
                            {
                                controlMouseOver = eScrollBarState.ControlMouseOver;
                            }
                            bool rtl = false;
                            if (this.m_ParentControl != null)
                            {
                                rtl = this.m_ParentControl.RightToLeft == RightToLeft.Yes;
                            }
                            scrollBarPainter.PaintBackground(graphics, this.m_DisplayRectangle, controlMouseOver, this.m_Orientation == eOrientation.Horizontal, this.m_SideBorderOnly, rtl);
                            eScrollThumbPosition top = eScrollThumbPosition.Top;
                            if (this.m_Orientation == eOrientation.Horizontal)
                            {
                                top = eScrollThumbPosition.Left;
                            }
                            if ((this.m_MouseOverPart == eScrollPart.ThumbDecrease) && this.m_Enabled)
                            {
                                controlMouseOver = !this.m_MouseDown ? eScrollBarState.PartMouseOver : eScrollBarState.Pressed;
                            }
                            scrollBarPainter.PaintThumb(graphics, this.m_ThumbDecrease, top, controlMouseOver);
                            top = eScrollThumbPosition.Bottom;
                            if ((this.m_MouseOverPart == eScrollPart.ThumbIncrease) && this.m_Enabled)
                            {
                                controlMouseOver = !this.m_MouseDown ? eScrollBarState.PartMouseOver : eScrollBarState.Pressed;
                            }
                            else if ((this.m_MouseOverPart != eScrollPart.None) && this.m_Enabled)
                            {
                                controlMouseOver = eScrollBarState.ControlMouseOver;
                            }
                            if (this.m_Orientation == eOrientation.Horizontal)
                            {
                                top = eScrollThumbPosition.Right;
                            }
                            scrollBarPainter.PaintThumb(graphics, this.m_ThumbIncrease, top, controlMouseOver);
                            if ((this.m_MouseOverPart == eScrollPart.Track) && this.m_Enabled)
                            {
                                controlMouseOver = !this.m_MouseDown ? eScrollBarState.PartMouseOver : eScrollBarState.Pressed;
                            }
                            else if (((this.m_MouseOverPart != eScrollPart.None) || this.IsFocused) && this.m_Enabled)
                            {
                                controlMouseOver = eScrollBarState.ControlMouseOver;
                            }
                            if (this.m_Orientation == eOrientation.Horizontal)
                            {
                                scrollBarPainter.PaintTrackHorizontal(graphics, this.m_Track, controlMouseOver);
                            }
                            else
                            {
                                scrollBarPainter.PaintTrackVertical(graphics, this.m_Track, controlMouseOver);
                            }
                        }
                        p.Graphics.DrawImageUnscaled(this.m_CashedView, this.m_DisplayRectangle.Location);
                        this.m_ViewExpired = false;
                    }
                    return;
                TR_002A:
                    this.m_CashedView.MakeTransparent();
                    this.m_ViewExpired = true;
                    goto TR_0029;
                }
                finally
                {
                    this._IsPainting = false;
                }
            }
        }

        internal bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Next)
            {
                this.SetValue(this.Value + this.m_LargeChange, ScrollEventType.LargeIncrement);
                return true;
            }
            if (keyData == Keys.PageUp)
            {
                this.SetValue(this.Value - this.m_LargeChange, ScrollEventType.LargeIncrement);
                return true;
            }
            if ((keyData == Keys.Up) || (keyData == Keys.Left))
            {
                this.SetValue(this.Value - this.m_SmallChange, ScrollEventType.SmallDecrement);
                return true;
            }
            if ((keyData == Keys.Down) || (keyData == Keys.Right))
            {
                this.SetValue(this.Value + this.m_SmallChange, ScrollEventType.SmallIncrement);
                return true;
            }
            if (keyData == Keys.Home)
            {
                this.SetValue(this.m_Minimum, ScrollEventType.First);
                return true;
            }
            if (keyData != Keys.End)
            {
                return false;
            }
            this.SetValue(this.m_Maximum, ScrollEventType.Last);
            return true;
        }

        private void SetupClickTimer()
        {
            if (this.m_ClickTimer == null)
            {
                this.m_AutoClickCount = 0;
                this.m_ClickTimer = new System.Windows.Forms.Timer();
                this.m_ClickTimer.Interval = 100;
                this.m_ClickTimer.Tick += new EventHandler(this.ClickTimer_Tick);
                this.m_ClickTimer.Enabled = true;
            }
        }

        private void SetValue(int value, ScrollEventType type)
        {
            value = this.NormalizeValue(value);
            this.OnScroll(new ScrollEventArgs(type, this.m_Value, value, this.ScrollOrientation));
            this.Value = value;
            this._RaiseEndScroll = true;
        }

        private void UpdateLayout()
        {
            if (!this.m_PassiveScrollBar)
            {
                Rectangle displayRectangle = this.m_DisplayRectangle;
                if (this.m_HasBorder)
                {
                    displayRectangle.Inflate(-1, -1);
                }
                if (this.m_Orientation == eOrientation.Vertical)
                {
                    this.m_ThumbDecrease = new Rectangle(displayRectangle.X, displayRectangle.Y, displayRectangle.Width, this.m_VThumbSize.Height);
                    this.m_ThumbIncrease = new Rectangle(displayRectangle.X, displayRectangle.Bottom - this.m_VThumbSize.Height, displayRectangle.Width, this.m_VThumbSize.Height);
                    int trackSize = this.GetTrackSize();
                    this.m_Track = new Rectangle(displayRectangle.X, displayRectangle.Y + this.GetTrackPosition(), displayRectangle.Width, trackSize);
                }
                else
                {
                    this.m_ThumbDecrease = new Rectangle(displayRectangle.X, displayRectangle.Y, this.m_HThumbSize.Width, displayRectangle.Height);
                    this.m_ThumbIncrease = new Rectangle(displayRectangle.Right - this.m_HThumbSize.Width, displayRectangle.Y, this.m_HThumbSize.Width, displayRectangle.Height);
                    int trackSize = this.GetTrackSize();
                    this.m_Track = new Rectangle(displayRectangle.X + this.GetTrackPosition(), displayRectangle.Y, trackSize, displayRectangle.Height);
                }
                if (!(this.m_ParentControl is ScrollBar))
                {
                    this.Invalidate();
                }
            }
        }

        private int ValueFromMouseCoordinates(Point p)
        {
            if (this.m_Orientation == eOrientation.Vertical)
            {
                int num = Math.Min(Math.Max(p.Y - this.m_MouseDownTrackOffset, this.m_ThumbDecrease.Bottom), this.m_ThumbIncrease.Y - this.GetTrackSize()) - this.m_ThumbDecrease.Bottom;
                int num2 = this.GetAvailableTrackArea() - this.GetTrackSize();
                return (int) ((this.GetMaximumValue() - this.Minimum) * (((float) num) / ((float) num2)));
            }
            int num3 = Math.Min(Math.Max(p.X - this.m_MouseDownTrackOffset, this.m_ThumbDecrease.Right), this.m_ThumbIncrease.X - this.GetTrackSize()) - this.m_ThumbDecrease.Right;
            int num4 = this.GetAvailableTrackArea() - this.GetTrackSize();
            return (int) ((this.GetMaximumValue() - this.Minimum) * (((float) num3) / ((float) num4)));
        }

        private bool IsFocused =>
            this.m_IsAdvScrollBar && this.m_ParentControl.Focused;

        public bool IsMouseDown =>
            this.m_MouseDown;

        private System.Windows.Forms.ScrollOrientation ScrollOrientation =>
            (this.Orientation == eOrientation.Horizontal) ? System.Windows.Forms.ScrollOrientation.HorizontalScroll : System.Windows.Forms.ScrollOrientation.VerticalScroll;

        internal bool HasBorder
        {
            get => 
                this.m_HasBorder;
            set => 
                this.m_HasBorder = value;
        }

        internal bool SideBorderOnly
        {
            get => 
                this.m_SideBorderOnly;
            set => 
                this.m_SideBorderOnly = value;
        }

        public Rectangle ThumbDecreaseRectangle
        {
            get => 
                this.m_ThumbDecrease;
            set
            {
                this.m_ThumbDecrease = value;
                this.DisposeCashedView();
            }
        }

        public Rectangle ThumbIncreaseRectangle
        {
            get => 
                this.m_ThumbIncrease;
            set
            {
                this.m_ThumbIncrease = value;
                this.DisposeCashedView();
            }
        }

        public Rectangle TrackRectangle
        {
            get => 
                this.m_Track;
            set
            {
                this.m_Track = value;
                this.DisposeCashedView();
            }
        }

        public Rectangle DisplayRectangle
        {
            get => 
                this.m_DisplayRectangle;
            set
            {
                this.m_DisplayRectangle = value;
                this.DisposeCashedView();
                this.UpdateLayout();
            }
        }

        public eOrientation Orientation
        {
            get => 
                this.m_Orientation;
            set
            {
                this.m_Orientation = value;
                this.DisposeCashedView();
            }
        }

        public int Minimum
        {
            get => 
                this.m_Minimum;
            set
            {
                this.m_Minimum = value;
                this.DisposeCashedView();
                this.UpdateLayout();
            }
        }

        public int Maximum
        {
            get => 
                this.m_Maximum;
            set
            {
                this.m_Maximum = value;
                this.DisposeCashedView();
                this.UpdateLayout();
            }
        }

        public int SmallChange
        {
            get => 
                this.m_SmallChange;
            set => 
                this.m_SmallChange = value;
        }

        public int LargeChange
        {
            get => 
                this.m_LargeChange;
            set
            {
                this.m_LargeChange = value;
                this.DisposeCashedView();
                this.UpdateLayout();
            }
        }

        public int Value
        {
            get => 
                this.m_Value;
            set
            {
                value = this.NormalizeValue(value);
                if ((this.m_Value != value) || (this.m_IsScrollBarParent && !this.m_IsAdvScrollBar))
                {
                    this.m_Value = value;
                    if (!this.m_PassiveScrollBar)
                    {
                        this.DisposeCashedView();
                        this.UpdateLayout();
                        if (this.ValueChanged != null)
                        {
                            this.ValueChanged(this, new EventArgs());
                        }
                        this.Invalidate();
                    }
                }
            }
        }

        internal eScrollPart MouseOverPart
        {
            get => 
                this.m_MouseOverPart;
            set => 
                this.m_MouseOverPart = value;
        }

        public bool Visible
        {
            get => 
                this.m_Visible;
            set => 
                this.m_Visible = value;
        }

        public Control ParentControl
        {
            get => 
                this.m_ParentControl;
            set
            {
                this.m_ParentControl = value;
                if (this.m_ParentControl == null)
                {
                    this.DisposeTimer();
                }
            }
        }

        public bool Enabled
        {
            get => 
                this.m_Enabled;
            set
            {
                if (this.m_Enabled != value)
                {
                    this.m_Enabled = value;
                    this.Invalidate();
                }
            }
        }

        public bool IsAppScrollBarStyle
        {
            get => 
                this.m_IsAppScrollBarStyle;
            set
            {
                this.m_IsAppScrollBarStyle = value;
                this.DisposeCashedView();
            }
        }

        internal enum eScrollPart
        {
            ThumbIncrease,
            ThumbDecrease,
            Track,
            Control,
            None
        }
    }
}

