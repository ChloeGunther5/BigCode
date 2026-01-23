namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.ScrollBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class ScrollbarControl : ControlWithBackgroundStyle
    {
        private const int ScrollPositionUpdateDelay = 400;
        private HScrollBarAdv _HScrollBar;
        private VScrollBarAdv _VScrollBar;
        private Control _Thumb;
        private eScrollBarAppearance _ScrollBarAppearance;
        private bool _UpdatingScrollbars;
        private Control _ScrollOverrideControl;
        private bool _InternalVScrollPositionUpdated;
        private bool _InternalHScrollPositionUpdated;

        public ScrollbarControl()
        {
            base.SetStyle((ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw | ControlStyles.Opaque | ControlStyles.UserPaint) | DisplayHelp.DoubleBufferFlag, true);
            this._HScrollBar = new HScrollBarAdv();
            this._HScrollBar.Visible = false;
            this._HScrollBar.Appearance = this._ScrollBarAppearance;
            this._HScrollBar.Scroll += new ScrollEventHandler(this.HScrollBarScroll);
            this._VScrollBar = new VScrollBarAdv();
            this._VScrollBar.Visible = false;
            this._VScrollBar.Appearance = this._ScrollBarAppearance;
            this._VScrollBar.Scroll += new ScrollEventHandler(this.VScrollBarScroll);
            base.Controls.Add(this._HScrollBar);
            base.Controls.Add(this._VScrollBar);
            this._Thumb = new Control();
            this._Thumb.Visible = false;
            this._Thumb.BackColor = SystemColors.Window;
            base.Controls.Add(this._Thumb);
        }

        private void ControlScrollBarValueChanged(object sender, ScrollValueChangedEventArgs e)
        {
            MethodInvoker method = null;
            if ((e.ScrollChange & eScrollBarScrollChange.Vertical) == eScrollBarScrollChange.Vertical)
            {
                this.UpdateVerticalScrollBarValues();
            }
            if ((e.ScrollChange & eScrollBarScrollChange.MouseWheel) == eScrollBarScrollChange.MouseWheel)
            {
                this.UpdateVerticalScrollBarValues();
                if (method == null)
                {
                    method = () => this.UpdateVerticalScrollBarValues();
                }
                this.InvokeDelayed(method, 400);
            }
            if ((e.ScrollChange & eScrollBarScrollChange.Horizontal) == eScrollBarScrollChange.Horizontal)
            {
                this.UpdateHorizontalScrollBarValues();
            }
            this.UpdateScrollBars();
        }

        private void DelayedInvokeTimerTick(object sender, EventArgs e)
        {
            Timer timer = (Timer) sender;
            MethodInvoker tag = (MethodInvoker) timer.Tag;
            timer.Stop();
            timer.Dispose();
            if (!base.IsDisposed)
            {
                tag();
            }
        }

        private Rectangle GetScrollOverrideControlBounds() => 
            this.GetContentRectangle();

        private void HScrollBarScroll(object sender, ScrollEventArgs e)
        {
            if ((e.NewValue != e.OldValue) || (e.Type == ScrollEventType.EndScroll))
            {
                this._InternalHScrollPositionUpdated = true;
                WinApi.SendMessage(this._ScrollOverrideControl.Handle, 0x114, WinApi.CreateLParam(MapHScrollType(e.Type), e.NewValue), IntPtr.Zero);
                this._InternalHScrollPositionUpdated = false;
                if (e.Type == ScrollEventType.EndScroll)
                {
                    this.UpdateHorizontalScrollBarValues();
                }
            }
        }

        protected void InvokeDelayed(MethodInvoker method)
        {
            this.InvokeDelayed(method, 10);
        }

        protected void InvokeDelayed(MethodInvoker method, int delayInterval)
        {
            if (delayInterval <= 0)
            {
                method();
            }
            else
            {
                Timer timer = new Timer();
                timer = new Timer {
                    Tag = method,
                    Interval = delayInterval
                };
                timer.Tick += new EventHandler(this.DelayedInvokeTimerTick);
                timer.Start();
            }
        }

        private static int MapHScrollType(ScrollEventType type) => 
            (type != ScrollEventType.EndScroll) ? ((type != ScrollEventType.First) ? ((type != ScrollEventType.LargeDecrement) ? ((type != ScrollEventType.LargeIncrement) ? ((type != ScrollEventType.Last) ? ((type != ScrollEventType.SmallDecrement) ? ((type != ScrollEventType.SmallIncrement) ? ((type != ScrollEventType.ThumbPosition) ? ((type != ScrollEventType.ThumbTrack) ? 0 : 5) : 4) : 1) : 0) : 7) : 3) : 2) : 6) : 8;

        internal static eScrollBarScrollChange MapMessageToScrollChange(int msg)
        {
            if (msg == 0x115)
            {
                return eScrollBarScrollChange.Vertical;
            }
            if (msg == 0x114)
            {
                return eScrollBarScrollChange.Horizontal;
            }
            if (msg != 0x20a)
            {
                throw new ArgumentException("Message not recognized msg=" + msg.ToString());
            }
            return eScrollBarScrollChange.MouseWheel;
        }

        private static int MapVScrollType(ScrollEventType type) => 
            (type != ScrollEventType.EndScroll) ? ((type != ScrollEventType.First) ? ((type != ScrollEventType.LargeDecrement) ? ((type != ScrollEventType.LargeIncrement) ? ((type != ScrollEventType.Last) ? ((type != ScrollEventType.SmallDecrement) ? ((type != ScrollEventType.SmallIncrement) ? ((type != ScrollEventType.ThumbPosition) ? ((type != ScrollEventType.ThumbTrack) ? 0 : 5) : 4) : 1) : 0) : 7) : 3) : 2) : 6) : 8;

        private void NonClientSizeChanged(object sender, EventArgs e)
        {
            this.UpdateScrollBars();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            this.UpdateScrollBars();
            base.OnHandleCreated(e);
        }

        protected override void OnResize(EventArgs e)
        {
            this.UpdateScrollOverrideControlBounds();
            this.UpdateScrollBars();
            base.OnResize(e);
        }

        private void OnScrollBarAppearanceChanged()
        {
            if (this._VScrollBar != null)
            {
                this._VScrollBar.Appearance = this._ScrollBarAppearance;
            }
            if (this._HScrollBar != null)
            {
                this._HScrollBar.Appearance = this._ScrollBarAppearance;
            }
        }

        protected virtual void OnScrollOverrideControlChanged(Control oldValue, Control newValue)
        {
            if (oldValue != null)
            {
                IScrollBarOverrideSupport support = (IScrollBarOverrideSupport) newValue;
                support.NonClientSizeChanged -= new EventHandler(this.NonClientSizeChanged);
                support.ScrollBarValueChanged -= new ScrollValueChangedHandler(this.ControlScrollBarValueChanged);
                base.Controls.Remove(oldValue);
            }
            if (newValue != null)
            {
                IScrollBarOverrideSupport support2 = (IScrollBarOverrideSupport) newValue;
                support2.NonClientSizeChanged += new EventHandler(this.NonClientSizeChanged);
                support2.ScrollBarValueChanged += new ScrollValueChangedHandler(this.ControlScrollBarValueChanged);
                base.Controls.Add(newValue);
            }
            this.UpdateScrollOverrideControlBounds();
            if (base.IsHandleCreated)
            {
                this.UpdateScrollBars();
            }
        }

        protected override void OnVisualPropertyChanged()
        {
            base.OnVisualPropertyChanged();
            this.UpdateScrollOverrideControlBounds();
            this.UpdateScrollBars();
        }

        private void UpdateHorizontalScrollBarValues()
        {
            if (!this._InternalHScrollPositionUpdated)
            {
                WinApi.SCROLLINFO structure = new WinApi.SCROLLINFO();
                structure.cbSize = Marshal.SizeOf(structure);
                structure.fMask = WinApi.ScrollInfoMask.SIF_ALL;
                if (WinApi.GetScrollInfo(this._ScrollOverrideControl.Handle, WinApi.SBOrientation.SB_HORZ, ref structure))
                {
                    if (this._HScrollBar.Minimum != structure.nMin)
                    {
                        this._HScrollBar.Minimum = structure.nMin;
                    }
                    if (this._HScrollBar.Maximum != structure.nMax)
                    {
                        this._HScrollBar.Maximum = structure.nMax;
                    }
                    if (this._HScrollBar.Value != structure.nPos)
                    {
                        this._HScrollBar.Value = structure.nPos;
                    }
                    if (this._HScrollBar.LargeChange != structure.nPage)
                    {
                        this._HScrollBar.LargeChange = structure.nPage;
                    }
                }
            }
        }

        protected virtual unsafe void UpdateScrollBars()
        {
            MethodInvoker method = null;
            MethodInvoker invoker2 = null;
            if (base.IsHandleCreated && !this._UpdatingScrollbars)
            {
                this._UpdatingScrollbars = true;
                try
                {
                    Control control = this._ScrollOverrideControl;
                    if (control == null)
                    {
                        if (this._HScrollBar.Visible)
                        {
                            this._HScrollBar.Visible = false;
                        }
                        if (this._VScrollBar.Visible)
                        {
                            this._VScrollBar.Visible = false;
                        }
                    }
                    else
                    {
                        WinApi.SCROLLBARINFO structure = new WinApi.SCROLLBARINFO();
                        structure.cbSize = Marshal.SizeOf(structure);
                        WinApi.GetScrollBarInfo(control.Handle, 0xfffffffb, ref structure);
                        if (structure.rgstate[0] == 0x8000)
                        {
                            if (this._VScrollBar.Visible)
                            {
                                this._VScrollBar.Visible = false;
                            }
                        }
                        else
                        {
                            Rectangle rect = structure.rcScrollBar.ToRectangle();
                            rect.Location = base.PointToClient(rect.Location);
                            Rectangle bounds = this._ScrollOverrideControl.Bounds;
                            if (!bounds.Contains(rect))
                            {
                                if (rect.Right > bounds.Right)
                                {
                                    rect.X = bounds.Right - rect.Width;
                                }
                                else if (rect.X < bounds.X)
                                {
                                    rect.X = 0;
                                }
                            }
                            if (this._VScrollBar.Bounds != rect)
                            {
                                this._VScrollBar.Bounds = rect;
                                this.UpdateVerticalScrollBarValues();
                            }
                            if (!this._VScrollBar.Visible)
                            {
                                this._VScrollBar.Visible = true;
                                this._VScrollBar.Refresh();
                                if (method == null)
                                {
                                    method = () => this.UpdateVerticalScrollBarValues();
                                }
                                this.InvokeDelayed(method, 400);
                            }
                            this._VScrollBar.Enabled = structure.rgstate[0] != 1;
                        }
                        structure = new WinApi.SCROLLBARINFO();
                        structure.cbSize = Marshal.SizeOf(structure);
                        WinApi.GetScrollBarInfo(control.Handle, 0xfffffffa, ref structure);
                        if (structure.rgstate[0] == 0x8000)
                        {
                            if (this._HScrollBar.Visible)
                            {
                                this._HScrollBar.Visible = false;
                            }
                        }
                        else
                        {
                            Rectangle rect = structure.rcScrollBar.ToRectangle();
                            rect.Location = base.PointToClient(rect.Location);
                            Rectangle bounds = this._ScrollOverrideControl.Bounds;
                            if (!bounds.Contains(rect) && (rect.Bottom > bounds.Bottom))
                            {
                                rect.Y = bounds.Bottom - rect.Height;
                            }
                            if (this._VScrollBar.Visible && (rect.Width == bounds.Width))
                            {
                                Rectangle* rectanglePtr1 = &rect;
                                rectanglePtr1.Width -= this._VScrollBar.Width;
                            }
                            if (this._HScrollBar.Bounds != rect)
                            {
                                this._HScrollBar.Bounds = rect;
                                this.UpdateHorizontalScrollBarValues();
                            }
                            if (!this._HScrollBar.Visible)
                            {
                                this._HScrollBar.Visible = true;
                                this._HScrollBar.Refresh();
                                if (invoker2 == null)
                                {
                                    invoker2 = () => this.UpdateHorizontalScrollBarValues();
                                }
                                this.InvokeDelayed(invoker2, 400);
                            }
                            this._HScrollBar.Enabled = structure.rgstate[0] != 1;
                        }
                        if (!this._HScrollBar.Visible || !this._VScrollBar.Visible)
                        {
                            this._Thumb.Visible = false;
                        }
                        else
                        {
                            this._Thumb.Bounds = new Rectangle(this._VScrollBar.Left, this._VScrollBar.Bounds.Bottom, this._VScrollBar.Width, this._HScrollBar.Height);
                            this._Thumb.Visible = true;
                        }
                    }
                }
                finally
                {
                    this._UpdatingScrollbars = false;
                }
            }
        }

        protected virtual void UpdateScrollBarsDelayed()
        {
            this.InvokeDelayed(() => this.UpdateScrollBars(), 400);
        }

        private void UpdateScrollOverrideControlBounds()
        {
            if (this._ScrollOverrideControl != null)
            {
                this._ScrollOverrideControl.Bounds = this.GetScrollOverrideControlBounds();
            }
        }

        private void UpdateVerticalScrollBarValues()
        {
            if (!this._InternalVScrollPositionUpdated)
            {
                WinApi.SCROLLINFO structure = new WinApi.SCROLLINFO();
                structure.cbSize = Marshal.SizeOf(structure);
                structure.fMask = WinApi.ScrollInfoMask.SIF_POS | WinApi.ScrollInfoMask.SIF_PAGE | WinApi.ScrollInfoMask.SIF_RANGE;
                if (WinApi.GetScrollInfo(this._ScrollOverrideControl.Handle, WinApi.SBOrientation.SB_VERT, ref structure))
                {
                    if (this._VScrollBar.Minimum != structure.nMin)
                    {
                        this._VScrollBar.Minimum = structure.nMin;
                    }
                    if (this._VScrollBar.Maximum != structure.nMax)
                    {
                        this._VScrollBar.Maximum = structure.nMax;
                    }
                    if (this._VScrollBar.Value != structure.nPos)
                    {
                        this._VScrollBar.Value = structure.nPos;
                    }
                    if (this._VScrollBar.LargeChange != structure.nPage)
                    {
                        this._VScrollBar.LargeChange = structure.nPage;
                    }
                }
            }
        }

        private void VScrollBarScroll(object sender, ScrollEventArgs e)
        {
            if ((e.NewValue != e.OldValue) || (e.Type == ScrollEventType.EndScroll))
            {
                this._InternalVScrollPositionUpdated = true;
                WinApi.SendMessage(this._ScrollOverrideControl.Handle, 0x115, WinApi.CreateLParam(MapVScrollType(e.Type), e.NewValue), IntPtr.Zero);
                this._InternalVScrollPositionUpdated = false;
                if (e.Type == ScrollEventType.EndScroll)
                {
                    this.UpdateVerticalScrollBarValues();
                }
            }
        }

        [Category("Appearance"), DefaultValue(0), Description("Gets or sets the scroll-bar visual style.")]
        public eScrollBarAppearance ScrollBarAppearance
        {
            get => 
                this._ScrollBarAppearance;
            set
            {
                this._ScrollBarAppearance = value;
                this.OnScrollBarAppearanceChanged();
            }
        }

        internal Control ScrollOverrideControl
        {
            get => 
                this._ScrollOverrideControl;
            set
            {
                if (!ReferenceEquals(value, this._ScrollOverrideControl))
                {
                    if (!(value is IScrollBarOverrideSupport))
                    {
                        throw new ArgumentException("ScrollOverrideControl must implement IScrollBarOverrideSupport interface.");
                    }
                    Control oldValue = this._ScrollOverrideControl;
                    this._ScrollOverrideControl = value;
                    this.OnScrollOverrideControlChanged(oldValue, value);
                }
            }
        }
    }
}

