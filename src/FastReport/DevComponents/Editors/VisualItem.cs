namespace FastReport.DevComponents.Editors
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    public class VisualItem
    {
        private EventHandler ArrangeInvalid;
        private EventHandler RenderInvalid;
        private EventHandler ResetMouseHover;
        private EventHandler Click;
        private MouseEventHandler MouseClick;
        private MouseEventHandler MouseDown;
        private MouseEventHandler MouseUp;
        private EventHandler MouseHover;
        private bool _Focusable;
        private bool _Enabled = true;
        private bool _Visible = true;
        private bool _IsRendered = true;
        private VisualGroup _Parent;
        private System.Drawing.Size _ItemSize = System.Drawing.Size.Empty;
        private Rectangle _RenderBounds = Rectangle.Empty;
        private Point _Location;
        private bool _IsRightToLeft;
        private bool _IsLayoutValid;
        private bool _IsFocused;
        private eItemAlignment _Alignment;
        private eSystemItemType _ItemType;
        private System.Drawing.Size _CalculatedSize;

        public event EventHandler ArrangeInvalid
        {
            add
            {
                EventHandler arrangeInvalid = this.ArrangeInvalid;
                while (true)
                {
                    EventHandler comparand = arrangeInvalid;
                    EventHandler handler3 = comparand + value;
                    arrangeInvalid = Interlocked.CompareExchange<EventHandler>(ref this.ArrangeInvalid, handler3, comparand);
                    if (ReferenceEquals(arrangeInvalid, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler arrangeInvalid = this.ArrangeInvalid;
                while (true)
                {
                    EventHandler comparand = arrangeInvalid;
                    EventHandler handler3 = comparand - value;
                    arrangeInvalid = Interlocked.CompareExchange<EventHandler>(ref this.ArrangeInvalid, handler3, comparand);
                    if (ReferenceEquals(arrangeInvalid, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler Click
        {
            add
            {
                EventHandler click = this.Click;
                while (true)
                {
                    EventHandler comparand = click;
                    EventHandler handler3 = comparand + value;
                    click = Interlocked.CompareExchange<EventHandler>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler click = this.Click;
                while (true)
                {
                    EventHandler comparand = click;
                    EventHandler handler3 = comparand - value;
                    click = Interlocked.CompareExchange<EventHandler>(ref this.Click, handler3, comparand);
                    if (ReferenceEquals(click, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler MouseClick
        {
            add
            {
                MouseEventHandler mouseClick = this.MouseClick;
                while (true)
                {
                    MouseEventHandler comparand = mouseClick;
                    MouseEventHandler handler3 = comparand + value;
                    mouseClick = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseClick, handler3, comparand);
                    if (ReferenceEquals(mouseClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler mouseClick = this.MouseClick;
                while (true)
                {
                    MouseEventHandler comparand = mouseClick;
                    MouseEventHandler handler3 = comparand - value;
                    mouseClick = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseClick, handler3, comparand);
                    if (ReferenceEquals(mouseClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler MouseDown
        {
            add
            {
                MouseEventHandler mouseDown = this.MouseDown;
                while (true)
                {
                    MouseEventHandler comparand = mouseDown;
                    MouseEventHandler handler3 = comparand + value;
                    mouseDown = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseDown, handler3, comparand);
                    if (ReferenceEquals(mouseDown, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler mouseDown = this.MouseDown;
                while (true)
                {
                    MouseEventHandler comparand = mouseDown;
                    MouseEventHandler handler3 = comparand - value;
                    mouseDown = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseDown, handler3, comparand);
                    if (ReferenceEquals(mouseDown, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler MouseHover
        {
            add
            {
                EventHandler mouseHover = this.MouseHover;
                while (true)
                {
                    EventHandler comparand = mouseHover;
                    EventHandler handler3 = comparand + value;
                    mouseHover = Interlocked.CompareExchange<EventHandler>(ref this.MouseHover, handler3, comparand);
                    if (ReferenceEquals(mouseHover, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler mouseHover = this.MouseHover;
                while (true)
                {
                    EventHandler comparand = mouseHover;
                    EventHandler handler3 = comparand - value;
                    mouseHover = Interlocked.CompareExchange<EventHandler>(ref this.MouseHover, handler3, comparand);
                    if (ReferenceEquals(mouseHover, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MouseEventHandler MouseUp
        {
            add
            {
                MouseEventHandler mouseUp = this.MouseUp;
                while (true)
                {
                    MouseEventHandler comparand = mouseUp;
                    MouseEventHandler handler3 = comparand + value;
                    mouseUp = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseUp, handler3, comparand);
                    if (ReferenceEquals(mouseUp, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MouseEventHandler mouseUp = this.MouseUp;
                while (true)
                {
                    MouseEventHandler comparand = mouseUp;
                    MouseEventHandler handler3 = comparand - value;
                    mouseUp = Interlocked.CompareExchange<MouseEventHandler>(ref this.MouseUp, handler3, comparand);
                    if (ReferenceEquals(mouseUp, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler RenderInvalid
        {
            add
            {
                EventHandler renderInvalid = this.RenderInvalid;
                while (true)
                {
                    EventHandler comparand = renderInvalid;
                    EventHandler handler3 = comparand + value;
                    renderInvalid = Interlocked.CompareExchange<EventHandler>(ref this.RenderInvalid, handler3, comparand);
                    if (ReferenceEquals(renderInvalid, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler renderInvalid = this.RenderInvalid;
                while (true)
                {
                    EventHandler comparand = renderInvalid;
                    EventHandler handler3 = comparand - value;
                    renderInvalid = Interlocked.CompareExchange<EventHandler>(ref this.RenderInvalid, handler3, comparand);
                    if (ReferenceEquals(renderInvalid, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler ResetMouseHover
        {
            add
            {
                EventHandler resetMouseHover = this.ResetMouseHover;
                while (true)
                {
                    EventHandler comparand = resetMouseHover;
                    EventHandler handler3 = comparand + value;
                    resetMouseHover = Interlocked.CompareExchange<EventHandler>(ref this.ResetMouseHover, handler3, comparand);
                    if (ReferenceEquals(resetMouseHover, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler resetMouseHover = this.ResetMouseHover;
                while (true)
                {
                    EventHandler comparand = resetMouseHover;
                    EventHandler handler3 = comparand - value;
                    resetMouseHover = Interlocked.CompareExchange<EventHandler>(ref this.ResetMouseHover, handler3, comparand);
                    if (ReferenceEquals(resetMouseHover, comparand))
                    {
                        return;
                    }
                }
            }
        }

        protected virtual bool GetIsEnabled()
        {
            if (this._Enabled)
            {
                for (VisualItem item = this.Parent; item != null; item = item.Parent)
                {
                    if (!item.Enabled)
                    {
                        return false;
                    }
                }
            }
            return this._Enabled;
        }

        protected virtual bool GetIsEnabled(PaintInfo p) => 
            p.ParentEnabled && this._Enabled;

        public virtual void InvalidateArrange()
        {
            this._RenderBounds = Rectangle.Empty;
            this._Location = Point.Empty;
            this._IsLayoutValid = false;
            if (this._Parent != null)
            {
                this._Parent.InvalidateArrange();
            }
            this.OnArrangeInvalid();
        }

        public virtual void InvalidateRender()
        {
            if (this._Parent != null)
            {
                this._Parent.InvalidateRender();
            }
            this.OnRenderInvalid();
        }

        protected virtual void OnArrangeInvalid()
        {
            if (this.ArrangeInvalid != null)
            {
                this.ArrangeInvalid(this, new EventArgs());
            }
        }

        protected virtual void OnClick(EventArgs e)
        {
            if (this.Click != null)
            {
                this.Click(this, e);
            }
        }

        protected virtual bool OnCmdKey(ref Message msg, Keys keyData) => 
            false;

        protected virtual void OnFocusableChanged()
        {
        }

        protected virtual void OnFocusChanged()
        {
        }

        protected virtual void OnGotFocus()
        {
            this._IsFocused = true;
            this.OnFocusChanged();
        }

        protected virtual void OnIsRightToLeftChanged()
        {
            this.InvalidateArrange();
        }

        protected virtual void OnKeyDown(KeyEventArgs e)
        {
        }

        protected virtual void OnKeyPress(KeyPressEventArgs e)
        {
        }

        protected virtual void OnKeyUp(KeyEventArgs e)
        {
        }

        protected virtual void OnLostFocus()
        {
            this._IsFocused = false;
            this.OnFocusChanged();
        }

        protected virtual void OnMouseClick(MouseEventArgs e)
        {
            if (this.MouseClick != null)
            {
                this.MouseClick(this, e);
            }
        }

        protected virtual void OnMouseDown(MouseEventArgs e)
        {
            if (this.MouseDown != null)
            {
                this.MouseDown(this, e);
            }
        }

        protected virtual void OnMouseEnter()
        {
        }

        protected virtual void OnMouseHover(EventArgs e)
        {
            if (this.MouseHover != null)
            {
                this.MouseHover(this, e);
            }
        }

        protected virtual void OnMouseLeave()
        {
        }

        protected virtual void OnMouseMove(MouseEventArgs e)
        {
        }

        protected virtual void OnMouseUp(MouseEventArgs e)
        {
            if (this.MouseUp != null)
            {
                this.MouseUp(this, e);
            }
        }

        protected virtual void OnMouseWheel(MouseEventArgs e)
        {
        }

        protected virtual void OnPaint(PaintInfo p)
        {
        }

        protected virtual void OnParentChanged()
        {
        }

        protected virtual void OnRenderInvalid()
        {
            if (this.RenderInvalid != null)
            {
                this.RenderInvalid(this, new EventArgs());
            }
        }

        protected virtual void OnResetMouseHover()
        {
            if (this.ResetMouseHover != null)
            {
                this.ResetMouseHover(this, new EventArgs());
            }
        }

        protected virtual void OnVisibleChanged()
        {
            if (this._Parent != null)
            {
                this._Parent.OnChildItemVisibleChanged(this);
            }
        }

        public virtual void PerformLayout(PaintInfo pi)
        {
            this._IsLayoutValid = true;
        }

        internal virtual void ProcessClick()
        {
            if (this.GetIsEnabled())
            {
                this.OnClick(EventArgs.Empty);
            }
        }

        internal virtual bool ProcessCmdKey(ref Message msg, Keys keyData) => 
            this.OnCmdKey(ref msg, keyData);

        internal virtual void ProcessGotFocus()
        {
            this.OnGotFocus();
        }

        internal virtual void ProcessKeyDown(KeyEventArgs e)
        {
            this.OnKeyDown(e);
        }

        internal virtual void ProcessKeyPress(KeyPressEventArgs e)
        {
            this.OnKeyPress(e);
        }

        internal virtual void ProcessKeyUp(KeyEventArgs e)
        {
            this.OnKeyUp(e);
        }

        internal virtual void ProcessLostFocus()
        {
            this.OnLostFocus();
        }

        internal virtual void ProcessMouseClick(MouseEventArgs e)
        {
            if (this.GetIsEnabled())
            {
                this.OnMouseClick(e);
            }
        }

        internal virtual void ProcessMouseDown(MouseEventArgs e)
        {
            if (this.GetIsEnabled())
            {
                this.OnMouseDown(e);
            }
        }

        internal virtual void ProcessMouseEnter()
        {
            if (this.GetIsEnabled())
            {
                this.OnMouseEnter();
            }
        }

        internal virtual void ProcessMouseHover(EventArgs e)
        {
            if (this.GetIsEnabled())
            {
                this.OnMouseHover(e);
            }
        }

        internal virtual void ProcessMouseLeave()
        {
            if (this.GetIsEnabled())
            {
                this.OnMouseLeave();
            }
        }

        internal virtual void ProcessMouseMove(MouseEventArgs e)
        {
            if (this.GetIsEnabled())
            {
                this.OnMouseMove(e);
            }
        }

        internal virtual void ProcessMouseUp(MouseEventArgs e)
        {
            if (this.GetIsEnabled())
            {
                this.OnMouseUp(e);
            }
        }

        internal virtual void ProcessMouseWheel(MouseEventArgs e)
        {
            if (this.GetIsEnabled())
            {
                this.OnMouseWheel(e);
            }
        }

        internal virtual void ProcessPaint(PaintInfo p)
        {
            if (this.IsRendered)
            {
                this.OnPaint(p);
            }
        }

        public virtual void ResetHover()
        {
            if (this._Parent != null)
            {
                this._Parent.ResetHover();
            }
            this.OnResetMouseHover();
        }

        public bool Focusable
        {
            get => 
                this._Focusable;
            set
            {
                if (this._Focusable != value)
                {
                    this._Focusable = value;
                    this.OnFocusableChanged();
                }
            }
        }

        [DefaultValue(true)]
        public bool Enabled
        {
            get => 
                this._Enabled;
            set
            {
                if (this._Enabled != value)
                {
                    this._Enabled = value;
                    this.OnRenderInvalid();
                }
            }
        }

        public bool Visible
        {
            get => 
                this._Visible;
            set
            {
                if (this._Visible != value)
                {
                    this._Visible = value;
                    this.OnVisibleChanged();
                }
            }
        }

        public virtual bool IsRendered
        {
            get => 
                this._IsRendered;
            set => 
                this._IsRendered = value;
        }

        public VisualGroup Parent
        {
            get => 
                this._Parent;
            internal set
            {
                if (!ReferenceEquals(this._Parent, value))
                {
                    this._Parent = value;
                    this.OnParentChanged();
                }
            }
        }

        public System.Drawing.Size Size
        {
            get => 
                this._ItemSize;
            internal set => 
                this._ItemSize = value;
        }

        public Rectangle RenderBounds
        {
            get => 
                this._RenderBounds;
            internal set => 
                this._RenderBounds = value;
        }

        public Point Location
        {
            get => 
                this._Location;
            internal set => 
                this._Location = value;
        }

        public bool IsRightToLeft
        {
            get => 
                this._IsRightToLeft;
            set
            {
                if (this._IsRightToLeft != value)
                {
                    this._IsRightToLeft = value;
                    this.OnIsRightToLeftChanged();
                }
            }
        }

        public virtual bool IsLayoutValid =>
            this._IsLayoutValid;

        public bool IsFocused =>
            this._IsFocused;

        [DefaultValue(0)]
        public eItemAlignment Alignment
        {
            get => 
                this._Alignment;
            set
            {
                if (this._Alignment != value)
                {
                    this._Alignment = value;
                    this.InvalidateArrange();
                }
            }
        }

        internal eSystemItemType ItemType
        {
            get => 
                this._ItemType;
            set => 
                this._ItemType = value;
        }

        public System.Drawing.Size CalculatedSize
        {
            get => 
                this._CalculatedSize;
            internal set => 
                this._CalculatedSize = value;
        }
    }
}

