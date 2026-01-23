namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    [TypeConverter(typeof(SuperTabItemStateColorTableConvertor))]
    public class SuperTabItemStateColorTable : ICloneable
    {
        private EventHandler<EventArgs> ColorTableChanged;
        private Color _Text = Color.Empty;
        private Color _InnerBorder = Color.Empty;
        private Color _OuterBorder = Color.Empty;
        private Color _CloseMarker = Color.Empty;
        private Color _SelectionMarker = Color.Empty;
        private SuperTabLinearGradientColorTable _Background = new SuperTabLinearGradientColorTable();

        [Description("Event raised when the SuperTabItemStateColorTable is changed")]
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

        public SuperTabItemStateColorTable()
        {
            this._Background.ColorTableChanged += new EventHandler<EventArgs>(this.Background_ColorTableChanged);
        }

        private void Background_ColorTableChanged(object sender, EventArgs e)
        {
            this.OnColorTableChanged();
        }

        public object Clone() => 
            new SuperTabItemStateColorTable { 
                Background = (SuperTabLinearGradientColorTable) this.Background.Clone(),
                Text = this.Text,
                OuterBorder = this.OuterBorder,
                InnerBorder = this.InnerBorder,
                CloseMarker = this.CloseMarker,
                SelectionMarker = this.SelectionMarker
            };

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

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCloseMarker()
        {
            this.CloseMarker = Color.Empty;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetInnerBorder()
        {
            this.InnerBorder = Color.Empty;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetOuterBorder()
        {
            this.OuterBorder = Color.Empty;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSelectionMarker()
        {
            this.SelectionMarker = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetText()
        {
            this.Text = Color.Empty;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackground() => 
            !this._Background.IsEmpty;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCloseMarker() => 
            this._CloseMarker != Color.Empty;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeInnerBorder() => 
            this._InnerBorder != Color.Empty;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeOuterBorder() => 
            this._OuterBorder != Color.Empty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeSelectionMarker() => 
            this._SelectionMarker != Color.Empty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeText() => 
            !this._Text.IsEmpty;

        [Description("Indicates the background colors."), Browsable(true), NotifyParentProperty(true)]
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
                        this._Background.ColorTableChanged -= new EventHandler<EventArgs>(this.Background_ColorTableChanged);
                    }
                    this._Background = value;
                    if (this._Background != null)
                    {
                        this._Background.ColorTableChanged += new EventHandler<EventArgs>(this.Background_ColorTableChanged);
                    }
                    this.OnColorTableChanged();
                }
            }
        }

        [Browsable(true), Description("Indicates the outer border color."), NotifyParentProperty(true)]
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

        [Description("Indicates the inner border color."), Browsable(true), NotifyParentProperty(true)]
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

        [Browsable(true), Description("Indicates the Text color."), NotifyParentProperty(true)]
        public Color Text
        {
            get => 
                this._Text;
            set
            {
                if (this._Text != value)
                {
                    this._Text = value;
                    this.OnColorTableChanged();
                }
            }
        }

        [Description("Indicates the Close Marker color."), Browsable(true), NotifyParentProperty(true)]
        public Color CloseMarker
        {
            get => 
                this._CloseMarker;
            set
            {
                if (this._CloseMarker != value)
                {
                    this._CloseMarker = value;
                    this.OnColorTableChanged();
                }
            }
        }

        [Description("Indicates the Selection Marker color."), Browsable(true), NotifyParentProperty(true)]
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
            this._Background.IsEmpty ? (!(this._OuterBorder != Color.Empty) ? (!(this._InnerBorder != Color.Empty) ? (!(this._Text != Color.Empty) ? (!(this._CloseMarker != Color.Empty) ? !(this._SelectionMarker != Color.Empty) : false) : false) : false) : false) : false;
    }
}

