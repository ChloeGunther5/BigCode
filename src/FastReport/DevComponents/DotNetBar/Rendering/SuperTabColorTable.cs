namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    [TypeConverter(typeof(SuperTabColorTableConvertor))]
    public class SuperTabColorTable : ICloneable, IDisposable
    {
        private EventHandler<EventArgs> ColorTableChanged;
        private Color _OuterBorder = Color.Empty;
        private Color _InnerBorder = Color.Empty;
        private SuperTabLinearGradientColorTable _Background = new SuperTabLinearGradientColorTable();
        private SuperTabControlBoxStateColorTable _ControlBoxDefault;
        private SuperTabControlBoxStateColorTable _ControlBoxMouseOver;
        private SuperTabControlBoxStateColorTable _ControlBoxPressed;
        private Color _InsertMarker = Color.Empty;
        private Color _SelectionMarker = Color.Empty;

        [Description("Event raised when the SuperTabColorTable is changed")]
        public event EventHandler<EventArgs> ColorTableChanged
        {
            add
            {
                EventHandler<EventArgs> colorTableChanged = this.ColorTableChanged;
                while (true)
                {
                    EventHandler<EventArgs> comparand = colorTableChanged;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    colorTableChanged = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ColorTableChanged, handler3, comparand);
                    if (ReferenceEquals(colorTableChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> colorTableChanged = this.ColorTableChanged;
                while (true)
                {
                    EventHandler<EventArgs> comparand = colorTableChanged;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    colorTableChanged = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ColorTableChanged, handler3, comparand);
                    if (ReferenceEquals(colorTableChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public SuperTabColorTable()
        {
            this._Background.ColorTableChanged += new EventHandler<EventArgs>(this.SctColorTableChanged);
            this._ControlBoxDefault = new SuperTabControlBoxStateColorTable();
            this._ControlBoxDefault.ColorTableChanged += new EventHandler<EventArgs>(this.SctColorTableChanged);
            this._ControlBoxMouseOver = new SuperTabControlBoxStateColorTable();
            this._ControlBoxMouseOver.ColorTableChanged += new EventHandler<EventArgs>(this.SctColorTableChanged);
            this._ControlBoxPressed = new SuperTabControlBoxStateColorTable();
            this._ControlBoxPressed.ColorTableChanged += new EventHandler<EventArgs>(this.SctColorTableChanged);
        }

        public object Clone() => 
            new SuperTabColorTable { 
                Background = (SuperTabLinearGradientColorTable) this.Background.Clone(),
                OuterBorder = this.OuterBorder,
                InnerBorder = this.InnerBorder,
                ControlBoxDefault = (SuperTabControlBoxStateColorTable) this.ControlBoxDefault.Clone(),
                ControlBoxMouseOver = (SuperTabControlBoxStateColorTable) this.ControlBoxMouseOver.Clone(),
                ControlBoxPressed = (SuperTabControlBoxStateColorTable) this.ControlBoxPressed.Clone(),
                InsertMarker = this.InsertMarker,
                SelectionMarker = this.SelectionMarker
            };

        public void Dispose()
        {
            this.Background = null;
            this.ControlBoxDefault = null;
            this.ControlBoxMouseOver = null;
            this.ControlBoxPressed = null;
        }

        private void OnColorTableChanged()
        {
            if (this.ColorTableChanged != null)
            {
                this.ColorTableChanged(this, EventArgs.Empty);
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackground()
        {
            this.Background = new SuperTabLinearGradientColorTable();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetControlBoxDefault()
        {
            this.ControlBoxDefault = new SuperTabControlBoxStateColorTable();
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetControlBoxMouseOver()
        {
            this.ControlBoxMouseOver = new SuperTabControlBoxStateColorTable();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetControlBoxPressed()
        {
            this.ControlBoxPressed = new SuperTabControlBoxStateColorTable();
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetInnerBorder()
        {
            this._InnerBorder = Color.Empty;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetInsertMarker()
        {
            this._InsertMarker = Color.Empty;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetOuterBorder()
        {
            this._OuterBorder = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetSelectionMarker()
        {
            this._SelectionMarker = Color.Empty;
        }

        private void SctColorTableChanged(object sender, EventArgs e)
        {
            this.OnColorTableChanged();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeBackground() => 
            !this._Background.IsEmpty;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeControlBoxDefault() => 
            !this._ControlBoxDefault.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeControlBoxMouseOver() => 
            !this._ControlBoxMouseOver.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeControlBoxPressed() => 
            !this._ControlBoxPressed.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeInnerBorder() => 
            this._InnerBorder != Color.Empty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeInsertMarker() => 
            this._InsertMarker != Color.Empty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeOuterBorder() => 
            this._OuterBorder != Color.Empty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeSelectionMarker() => 
            this._SelectionMarker != Color.Empty;

        [NotifyParentProperty(true), Description("Indicates the Background color."), Browsable(true), Category("Appearance")]
        public SuperTabLinearGradientColorTable Background
        {
            get => 
                this._Background;
            set
            {
                if (!this._Background.Equals(value))
                {
                    if (this._Background != null)
                    {
                        this._Background.ColorTableChanged -= new EventHandler<EventArgs>(this.SctColorTableChanged);
                    }
                    this._Background = value;
                    if (this._Background != null)
                    {
                        this._Background.ColorTableChanged += new EventHandler<EventArgs>(this.SctColorTableChanged);
                    }
                    this.OnColorTableChanged();
                }
            }
        }

        [Browsable(true), Description("Indicates the colors for the outer border."), NotifyParentProperty(true), Category("Appearance")]
        public Color OuterBorder
        {
            get => 
                this._OuterBorder;
            set
            {
                if (this._OuterBorder != value)
                {
                    this._OuterBorder = value;
                    this.OnColorTableChanged();
                }
            }
        }

        [Category("Appearance"), Description("Indicates the colors for the inner border."), Browsable(true), NotifyParentProperty(true)]
        public Color InnerBorder
        {
            get => 
                this._InnerBorder;
            set
            {
                if (this._InnerBorder != value)
                {
                    this._InnerBorder = value;
                    this.OnColorTableChanged();
                }
            }
        }

        [Description("Indicates the ControlBoxDefault colors."), Category("Appearance"), Browsable(true), NotifyParentProperty(true)]
        public SuperTabControlBoxStateColorTable ControlBoxDefault
        {
            get => 
                this._ControlBoxDefault;
            set
            {
                if (!this._ControlBoxDefault.Equals(value))
                {
                    if (this._ControlBoxDefault != null)
                    {
                        this._ControlBoxDefault.ColorTableChanged -= new EventHandler<EventArgs>(this.SctColorTableChanged);
                    }
                    this._ControlBoxDefault = value;
                    if (this._ControlBoxDefault != null)
                    {
                        this._ControlBoxDefault.ColorTableChanged += new EventHandler<EventArgs>(this.SctColorTableChanged);
                    }
                    this.OnColorTableChanged();
                }
            }
        }

        [Category("Appearance"), NotifyParentProperty(true), Browsable(true), Description("Indicates the ControlBoxMouseOver colors.")]
        public SuperTabControlBoxStateColorTable ControlBoxMouseOver
        {
            get => 
                this._ControlBoxMouseOver;
            set
            {
                if (!this._ControlBoxMouseOver.Equals(value))
                {
                    if (this._ControlBoxMouseOver != null)
                    {
                        this._ControlBoxMouseOver.ColorTableChanged -= new EventHandler<EventArgs>(this.SctColorTableChanged);
                    }
                    this._ControlBoxMouseOver = value;
                    if (this._ControlBoxMouseOver != null)
                    {
                        this._ControlBoxMouseOver.ColorTableChanged += new EventHandler<EventArgs>(this.SctColorTableChanged);
                    }
                    this.OnColorTableChanged();
                }
            }
        }

        [Browsable(true), Description("Indicates the ControlBoxPressed colors."), NotifyParentProperty(true), Category("Appearance")]
        public SuperTabControlBoxStateColorTable ControlBoxPressed
        {
            get => 
                this._ControlBoxPressed;
            set
            {
                if (!this._ControlBoxPressed.Equals(value))
                {
                    if (this._ControlBoxPressed != null)
                    {
                        this._ControlBoxPressed.ColorTableChanged -= new EventHandler<EventArgs>(this.SctColorTableChanged);
                    }
                    this._ControlBoxPressed = value;
                    if (this._ControlBoxPressed != null)
                    {
                        this._ControlBoxPressed.ColorTableChanged += new EventHandler<EventArgs>(this.SctColorTableChanged);
                    }
                    this.OnColorTableChanged();
                }
            }
        }

        [NotifyParentProperty(true), Description("Indicates the color for the InsertMarker."), Browsable(true), Category("Appearance")]
        public Color InsertMarker
        {
            get => 
                this._InsertMarker;
            set
            {
                if (this._InsertMarker != value)
                {
                    this._InsertMarker = value;
                    this.OnColorTableChanged();
                }
            }
        }

        [Browsable(true), Category("Appearance"), Description("Indicates the color for the SelectionMarker."), NotifyParentProperty(true)]
        public Color SelectionMarker
        {
            get => 
                this._SelectionMarker;
            set
            {
                if (this._SelectionMarker != value)
                {
                    this._SelectionMarker = value;
                    this.OnColorTableChanged();
                }
            }
        }

        [Browsable(false)]
        public bool IsEmpty =>
            this._Background.IsEmpty ? (!(this._OuterBorder != Color.Empty) ? (!(this._InnerBorder != Color.Empty) ? (this._ControlBoxDefault.IsEmpty ? (this._ControlBoxMouseOver.IsEmpty ? (this._ControlBoxPressed.IsEmpty ? (!(this._InsertMarker != Color.Empty) ? !(this._SelectionMarker != Color.Empty) : false) : false) : false) : false) : false) : false) : false;
    }
}

