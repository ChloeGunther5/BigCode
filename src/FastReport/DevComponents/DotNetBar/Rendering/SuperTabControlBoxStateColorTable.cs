namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    [TypeConverter(typeof(SuperTabControlBoxStateColorTableConvertor))]
    public class SuperTabControlBoxStateColorTable : ICloneable
    {
        private EventHandler<EventArgs> ColorTableChanged;
        private Color _Background;
        private Color _Border = Color.Empty;
        private Color _Image = Color.Empty;

        [Description("Event raised when the SuperTabControlBoxStateColorTable is changed")]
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

        public object Clone() => 
            new SuperTabControlBoxStateColorTable { 
                Background = this.Background,
                Border = this.Border,
                Image = this.Image
            };

        private void OnColorTableChanged()
        {
            if (this.ColorTableChanged != null)
            {
                this.ColorTableChanged(this, EventArgs.Empty);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBackground()
        {
            this._Background = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBorder()
        {
            this._Border = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetImage()
        {
            this._Image = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeBackground() => 
            this._Background != Color.Empty;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorder() => 
            this._Border != Color.Empty;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImage() => 
            this._Image != Color.Empty;

        [NotifyParentProperty(true), Browsable(true)]
        public Color Background
        {
            get => 
                this._Background;
            set
            {
                if (this._Background != value)
                {
                    this._Background = value;
                    this.OnColorTableChanged();
                }
            }
        }

        [NotifyParentProperty(true), Browsable(true)]
        public Color Border
        {
            get => 
                this._Border;
            set
            {
                if (this._Border != value)
                {
                    this._Border = value;
                    this.OnColorTableChanged();
                }
            }
        }

        [NotifyParentProperty(true), Browsable(true)]
        public Color Image
        {
            get => 
                this._Image;
            set
            {
                if (this._Image != value)
                {
                    this._Image = value;
                    this.OnColorTableChanged();
                }
            }
        }

        [Browsable(false)]
        public bool IsEmpty =>
            this._Background.IsEmpty ? (!(this._Border != Color.Empty) ? !(this._Image != Color.Empty) : false) : false;
    }
}

