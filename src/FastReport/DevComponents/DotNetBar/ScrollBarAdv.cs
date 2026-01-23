namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.ScrollBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false), DefaultProperty("Value"), DefaultEvent("Scroll")]
    public abstract class ScrollBarAdv : Control, ICommandSource
    {
        private ScrollBarCore _ScrollBar;
        private EventHandler ValueChanged;
        private ScrollEventHandler Scroll;
        private int _LargeChange = 10;
        private int _Maximum = 100;
        private int _Minimum;
        private int _SmallChange = 1;
        private int _Value;
        private eScrollBarAppearance _Appearance;
        private ICommand _Command;
        private object _CommandParameter;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public event EventHandler AutoSizeChanged
        {
            add
            {
                base.AutoSizeChanged += value;
            }
            remove
            {
                base.AutoSizeChanged -= value;
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public event EventHandler BackColorChanged
        {
            add
            {
                base.BackColorChanged += value;
            }
            remove
            {
                base.BackColorChanged -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event EventHandler BackgroundImageChanged
        {
            add
            {
                base.BackgroundImageChanged += value;
            }
            remove
            {
                base.BackgroundImageChanged -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event EventHandler BackgroundImageLayoutChanged
        {
            add
            {
                base.BackgroundImageLayoutChanged += value;
            }
            remove
            {
                base.BackgroundImageLayoutChanged -= value;
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public event EventHandler Click
        {
            add
            {
                base.Click += value;
            }
            remove
            {
                base.Click -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event EventHandler DoubleClick
        {
            add
            {
                base.DoubleClick += value;
            }
            remove
            {
                base.DoubleClick -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event EventHandler FontChanged
        {
            add
            {
                base.FontChanged += value;
            }
            remove
            {
                base.FontChanged -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event EventHandler ForeColorChanged
        {
            add
            {
                base.ForeColorChanged += value;
            }
            remove
            {
                base.ForeColorChanged -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event EventHandler ImeModeChanged
        {
            add
            {
                base.ImeModeChanged += value;
            }
            remove
            {
                base.ImeModeChanged -= value;
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public event MouseEventHandler MouseClick
        {
            add
            {
                base.MouseClick += value;
            }
            remove
            {
                base.MouseClick -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event MouseEventHandler MouseDoubleClick
        {
            add
            {
                base.MouseDoubleClick += value;
            }
            remove
            {
                base.MouseDoubleClick -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event MouseEventHandler MouseDown
        {
            add
            {
                base.MouseDown += value;
            }
            remove
            {
                base.MouseDown -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event MouseEventHandler MouseMove
        {
            add
            {
                base.MouseMove += value;
            }
            remove
            {
                base.MouseMove -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event MouseEventHandler MouseUp
        {
            add
            {
                base.MouseUp += value;
            }
            remove
            {
                base.MouseUp -= value;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public event PaintEventHandler Paint
        {
            add
            {
                base.Paint += value;
            }
            remove
            {
                base.Paint -= value;
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public event EventHandler RightToLeftChanged
        {
            add
            {
                base.RightToLeftChanged += value;
            }
            remove
            {
                base.RightToLeftChanged -= value;
            }
        }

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

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public event EventHandler TextChanged
        {
            add
            {
                base.TextChanged += value;
            }
            remove
            {
                base.TextChanged -= value;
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

        public ScrollBarAdv()
        {
            this.TabStop = false;
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, false);
            base.SetStyle(ControlStyles.ContainerControl, false);
            base.SetStyle(ControlStyles.Selectable, true);
            this.CreateScrollBarCore();
            StyleManager.Register(this);
        }

        private void CoreScroll(object sender, ScrollEventArgs e)
        {
            this.OnScroll(e);
        }

        private void CoreValueChanged(object sender, EventArgs e)
        {
            this.OnValueChanged(e);
            this.ExecuteCommand();
        }

        private void CreateScrollBarCore()
        {
            this._ScrollBar = new ScrollBarCore(this, false);
            this._ScrollBar.Orientation = this.IsVertical() ? eOrientation.Vertical : eOrientation.Horizontal;
            this._ScrollBar.LargeChange = this._LargeChange;
            this._ScrollBar.Maximum = this._Maximum;
            this._ScrollBar.Minimum = this._Minimum;
            this._ScrollBar.SmallChange = this.SmallChange;
            this._ScrollBar.Value = this._Value;
            this._ScrollBar.ValueChanged += new EventHandler(this.CoreValueChanged);
            this._ScrollBar.Scroll += new ScrollEventHandler(this.CoreScroll);
        }

        protected override void Dispose(bool disposing)
        {
            if (this._ScrollBar != null)
            {
                this._ScrollBar.ValueChanged -= new EventHandler(this.CoreValueChanged);
                this._ScrollBar.Scroll -= new ScrollEventHandler(this.CoreScroll);
                this._ScrollBar.Dispose();
                this._ScrollBar = null;
            }
            base.Dispose(disposing);
        }

        internal void DoScroll(int newValue, ScrollEventType eventType)
        {
            int oldValue = this.Value;
            this.Value = newValue;
            this.OnScroll(new ScrollEventArgs(eventType, oldValue, newValue, (this._ScrollBar.Orientation == eOrientation.Vertical) ? ScrollOrientation.VerticalScroll : ScrollOrientation.HorizontalScroll));
        }

        protected virtual void ExecuteCommand()
        {
            if (this._Command != null)
            {
                CommandManager.ExecuteCommand(this);
            }
        }

        private ItemPaintArgs GetItemPaintArgs(PaintEventArgs e) => 
            new ItemPaintArgs(null, this, e.Graphics, null);

        protected abstract bool IsVertical();
        private void OnAppearanceChanged()
        {
            if (this._ScrollBar != null)
            {
                this._ScrollBar.IsAppScrollBarStyle = this._Appearance != eScrollBarAppearance.Default;
            }
            base.Invalidate();
        }

        protected virtual void OnCommandChanged()
        {
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            this._ScrollBar.Enabled = base.Enabled;
            this.Refresh();
            base.OnEnabledChanged(e);
        }

        protected override void OnEnter(EventArgs e)
        {
            if (this._ScrollBar != null)
            {
                this._ScrollBar.InvalidateScrollBar();
            }
            base.OnEnter(e);
        }

        protected override void OnLeave(EventArgs e)
        {
            if (this._ScrollBar != null)
            {
                this._ScrollBar.InvalidateScrollBar();
            }
            base.OnLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (this.TabStop && !this.Focused)
            {
                base.Select();
            }
            if (this._ScrollBar != null)
            {
                this._ScrollBar.MouseDown(e);
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (this._ScrollBar != null)
            {
                this._ScrollBar.MouseLeave();
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (this._ScrollBar != null)
            {
                this._ScrollBar.MouseMove(e);
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (this._ScrollBar != null)
            {
                this._ScrollBar.MouseUp(e);
            }
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (this._ScrollBar != null)
            {
                this._ScrollBar.Paint(this.GetItemPaintArgs(e));
            }
            base.OnPaint(e);
        }

        protected override void OnResize(EventArgs e)
        {
            if (this._ScrollBar != null)
            {
                this._ScrollBar.DisplayRectangle = new Rectangle(0, 0, base.Width, base.Height);
            }
            base.OnResize(e);
        }

        protected virtual void OnScroll(ScrollEventArgs e)
        {
            ScrollEventHandler scroll = this.Scroll;
            if (scroll != null)
            {
                scroll(this, e);
            }
        }

        protected virtual void OnValueChanged(EventArgs e)
        {
            EventHandler valueChanged = this.ValueChanged;
            if (valueChanged != null)
            {
                valueChanged(this, e);
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) => 
            (this._ScrollBar == null) ? base.ProcessCmdKey(ref msg, keyData) : this._ScrollBar.ProcessCmdKey(ref msg, keyData);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
        {
            if (this._ScrollBar != null)
            {
                this._ScrollBar.InvalidateScrollBar();
            }
        }

        [Description("Indicates value to be added to or subtracted from the Value property when the scroll box is moved a large distance"), DefaultValue(10), Category("Behavior")]
        public int LargeChange
        {
            get => 
                this._LargeChange;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException();
                }
                if (this._LargeChange != value)
                {
                    this._LargeChange = value;
                    if (this._ScrollBar != null)
                    {
                        this._ScrollBar.LargeChange = this._LargeChange;
                    }
                }
            }
        }

        [RefreshProperties(RefreshProperties.Repaint), Description("Indicates upper limit of values of the scrollable range."), DefaultValue(100), Category("Behavior")]
        public int Maximum
        {
            get => 
                this._Maximum;
            set
            {
                if (this._Maximum != value)
                {
                    this._Maximum = value;
                    if (this._ScrollBar != null)
                    {
                        this._ScrollBar.Maximum = this._Maximum;
                    }
                }
            }
        }

        [Description("Indicates lower limit of values of the scrollable range."), DefaultValue(0), RefreshProperties(RefreshProperties.Repaint), Category("Behavior")]
        public int Minimum
        {
            get => 
                this._Minimum;
            set
            {
                if (this._Minimum != value)
                {
                    this._Minimum = value;
                    if (this._ScrollBar != null)
                    {
                        this._ScrollBar.Minimum = this._Minimum;
                    }
                }
            }
        }

        [Category("Behavior"), DefaultValue(1), Description("Indicates value to be added to or subtracted from the Value property when the scroll box is moved a small distance.")]
        public int SmallChange
        {
            get => 
                Math.Min(this._SmallChange, this._LargeChange);
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException();
                }
                if (this._SmallChange != value)
                {
                    this._SmallChange = value;
                    if (this._ScrollBar != null)
                    {
                        this._ScrollBar.SmallChange = this.SmallChange;
                    }
                }
            }
        }

        [DefaultValue(0), Description("Indicates numeric value that represents the current position of the scroll box on the scroll bar control"), RefreshProperties(RefreshProperties.Repaint), Category("Behavior")]
        public int Value
        {
            get => 
                (this._ScrollBar == null) ? 0 : this._ScrollBar.Value;
            set
            {
                if (value < this.Minimum)
                {
                    throw new ArgumentOutOfRangeException("Value must be greater or equal than Minimum property value.");
                }
                if (value > this.Maximum)
                {
                    throw new ArgumentOutOfRangeException("Value must be less or equal than Maximum property value.");
                }
                if (this._ScrollBar != null)
                {
                    this._ScrollBar.Value = value;
                }
            }
        }

        [Description("Indicates scroll bar appearance style."), DefaultValue(0), Category("Appearance"), RefreshProperties(RefreshProperties.Repaint)]
        public eScrollBarAppearance Appearance
        {
            get => 
                this._Appearance;
            set
            {
                this._Appearance = value;
                this.OnAppearanceChanged();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool AutoSize
        {
            get => 
                base.AutoSize;
            set => 
                base.AutoSize = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override Color BackColor
        {
            get => 
                base.BackColor;
            set => 
                base.BackColor = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Image BackgroundImage
        {
            get => 
                base.BackgroundImage;
            set => 
                base.BackgroundImage = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override ImageLayout BackgroundImageLayout
        {
            get => 
                base.BackgroundImageLayout;
            set => 
                base.BackgroundImageLayout = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override System.Drawing.Font Font
        {
            get => 
                base.Font;
            set => 
                base.Font = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Color ForeColor
        {
            get => 
                base.ForeColor;
            set => 
                base.ForeColor = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public System.Windows.Forms.ImeMode ImeMode
        {
            get => 
                base.ImeMode;
            set => 
                base.ImeMode = value;
        }

        [DefaultValue(false)]
        public bool TabStop
        {
            get => 
                base.TabStop;
            set => 
                base.TabStop = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never), Bindable(false)]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override System.Windows.Forms.RightToLeft RightToLeft
        {
            get => 
                System.Windows.Forms.RightToLeft.No;
            set
            {
            }
        }

        [DefaultValue((string) null), Category("Commands"), Description("Indicates the command assigned to the item.")]
        public FastReport.DevComponents.DotNetBar.Command Command
        {
            get => 
                (FastReport.DevComponents.DotNetBar.Command) ((ICommandSource) this).Command;
            set => 
                ((ICommandSource) this).Command = value;
        }

        ICommand ICommandSource.Command
        {
            get => 
                this._Command;
            set
            {
                bool flag = false;
                if (!ReferenceEquals(this._Command, value))
                {
                    flag = true;
                }
                if (this._Command != null)
                {
                    CommandManager.UnRegisterCommandSource(this, this._Command);
                }
                this._Command = value;
                if (value != null)
                {
                    CommandManager.RegisterCommand(this, value);
                }
                if (flag)
                {
                    this.OnCommandChanged();
                }
            }
        }

        [TypeConverter(typeof(StringConverter)), Browsable(true), Description("Indicates user defined data value that can be passed to the command when it is executed."), Localizable(true), DefaultValue((string) null), Category("Commands")]
        public object CommandParameter
        {
            get => 
                this._CommandParameter;
            set => 
                this._CommandParameter = value;
        }
    }
}

