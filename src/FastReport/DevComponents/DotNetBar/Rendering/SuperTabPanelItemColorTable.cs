namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    [TypeConverter(typeof(SuperTabPanelItemColorTableConvertor))]
    public class SuperTabPanelItemColorTable : ICloneable
    {
        private EventHandler<EventArgs> ColorTableChanged;
        private Color _OuterBorder = Color.Empty;
        private Color _InnerBorder = Color.Empty;
        private SuperTabLinearGradientColorTable _Background = new SuperTabLinearGradientColorTable();

        [Description("Event raised when the SuperTabPanelItemColorTable is changed")]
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

        public SuperTabPanelItemColorTable()
        {
            this._Background.ColorTableChanged += new EventHandler<EventArgs>(this.Background_ColorTableChanged);
        }

        private void Background_ColorTableChanged(object sender, EventArgs e)
        {
            this.OnColorTableChanged();
        }

        public object Clone() => 
            new SuperTabPanelItemColorTable { 
                Background = (SuperTabLinearGradientColorTable) this.Background.Clone(),
                OuterBorder = this.OuterBorder,
                InnerBorder = this.InnerBorder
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

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetInnerBorder()
        {
            this._InnerBorder = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetOuterBorder()
        {
            this._OuterBorder = Color.Empty;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackground() => 
            !this._Background.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeInnerBorder() => 
            this._InnerBorder != Color.Empty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeOuterBorder() => 
            this._OuterBorder != Color.Empty;

        [Browsable(true), NotifyParentProperty(true)]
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

        [Browsable(true), NotifyParentProperty(true)]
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

        [Browsable(true), NotifyParentProperty(true)]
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

        [Browsable(false)]
        public bool IsEmpty =>
            this._Background.IsEmpty ? (!(this._OuterBorder != Color.Empty) ? !(this._InnerBorder != Color.Empty) : false) : false;
    }
}

