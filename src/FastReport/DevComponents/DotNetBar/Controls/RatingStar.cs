namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(true), ToolboxBitmap(typeof(RatingStar), "Controls.RatingStar.ico"), DefaultEvent("RatingChanged"), ComVisible(true)]
    public class RatingStar : BaseItemControl, ICommandSource
    {
        private RatingItem _RatingItem;
        private EventHandler RatingChanged;
        private EventHandler RatingValueChanged;
        private RatingChangeEventHandler RatingChanging;
        private EventHandler AverageRatingChanged;
        private EventHandler AverageRatingValueChanged;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private ParseIntegerValueEventHandler ParseRatingValue;
        private ParseDoubleValueEventHandler ParseAverageRatingValue;
        private ICommand _Command;
        private object _CommandParameter;

        [Description("Occurs when AverageRating property has changed.")]
        public event EventHandler AverageRatingChanged
        {
            add
            {
                EventHandler averageRatingChanged = this.AverageRatingChanged;
                while (true)
                {
                    EventHandler comparand = averageRatingChanged;
                    EventHandler handler3 = comparand + value;
                    averageRatingChanged = Interlocked.CompareExchange<EventHandler>(ref this.AverageRatingChanged, handler3, comparand);
                    if (ReferenceEquals(averageRatingChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler averageRatingChanged = this.AverageRatingChanged;
                while (true)
                {
                    EventHandler comparand = averageRatingChanged;
                    EventHandler handler3 = comparand - value;
                    averageRatingChanged = Interlocked.CompareExchange<EventHandler>(ref this.AverageRatingChanged, handler3, comparand);
                    if (ReferenceEquals(averageRatingChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when AverageRatingValue property has changed.")]
        public event EventHandler AverageRatingValueChanged
        {
            add
            {
                EventHandler averageRatingValueChanged = this.AverageRatingValueChanged;
                while (true)
                {
                    EventHandler comparand = averageRatingValueChanged;
                    EventHandler handler3 = comparand + value;
                    averageRatingValueChanged = Interlocked.CompareExchange<EventHandler>(ref this.AverageRatingValueChanged, handler3, comparand);
                    if (ReferenceEquals(averageRatingValueChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler averageRatingValueChanged = this.AverageRatingValueChanged;
                while (true)
                {
                    EventHandler comparand = averageRatingValueChanged;
                    EventHandler handler3 = comparand - value;
                    averageRatingValueChanged = Interlocked.CompareExchange<EventHandler>(ref this.AverageRatingValueChanged, handler3, comparand);
                    if (ReferenceEquals(averageRatingValueChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event MarkupLinkClickEventHandler MarkupLinkClick
        {
            add
            {
                MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = markupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand + value;
                    markupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = markupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand - value;
                    markupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ParseDoubleValueEventHandler ParseAverageRatingValue
        {
            add
            {
                ParseDoubleValueEventHandler parseAverageRatingValue = this.ParseAverageRatingValue;
                while (true)
                {
                    ParseDoubleValueEventHandler comparand = parseAverageRatingValue;
                    ParseDoubleValueEventHandler handler3 = comparand + value;
                    parseAverageRatingValue = Interlocked.CompareExchange<ParseDoubleValueEventHandler>(ref this.ParseAverageRatingValue, handler3, comparand);
                    if (ReferenceEquals(parseAverageRatingValue, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ParseDoubleValueEventHandler parseAverageRatingValue = this.ParseAverageRatingValue;
                while (true)
                {
                    ParseDoubleValueEventHandler comparand = parseAverageRatingValue;
                    ParseDoubleValueEventHandler handler3 = comparand - value;
                    parseAverageRatingValue = Interlocked.CompareExchange<ParseDoubleValueEventHandler>(ref this.ParseAverageRatingValue, handler3, comparand);
                    if (ReferenceEquals(parseAverageRatingValue, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event ParseIntegerValueEventHandler ParseRatingValue
        {
            add
            {
                ParseIntegerValueEventHandler parseRatingValue = this.ParseRatingValue;
                while (true)
                {
                    ParseIntegerValueEventHandler comparand = parseRatingValue;
                    ParseIntegerValueEventHandler handler3 = comparand + value;
                    parseRatingValue = Interlocked.CompareExchange<ParseIntegerValueEventHandler>(ref this.ParseRatingValue, handler3, comparand);
                    if (ReferenceEquals(parseRatingValue, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                ParseIntegerValueEventHandler parseRatingValue = this.ParseRatingValue;
                while (true)
                {
                    ParseIntegerValueEventHandler comparand = parseRatingValue;
                    ParseIntegerValueEventHandler handler3 = comparand - value;
                    parseRatingValue = Interlocked.CompareExchange<ParseIntegerValueEventHandler>(ref this.ParseRatingValue, handler3, comparand);
                    if (ReferenceEquals(parseRatingValue, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Rating property has changed.")]
        public event EventHandler RatingChanged
        {
            add
            {
                EventHandler ratingChanged = this.RatingChanged;
                while (true)
                {
                    EventHandler comparand = ratingChanged;
                    EventHandler handler3 = comparand + value;
                    ratingChanged = Interlocked.CompareExchange<EventHandler>(ref this.RatingChanged, handler3, comparand);
                    if (ReferenceEquals(ratingChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler ratingChanged = this.RatingChanged;
                while (true)
                {
                    EventHandler comparand = ratingChanged;
                    EventHandler handler3 = comparand - value;
                    ratingChanged = Interlocked.CompareExchange<EventHandler>(ref this.RatingChanged, handler3, comparand);
                    if (ReferenceEquals(ratingChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Rating property has changed.")]
        public event RatingChangeEventHandler RatingChanging
        {
            add
            {
                RatingChangeEventHandler ratingChanging = this.RatingChanging;
                while (true)
                {
                    RatingChangeEventHandler comparand = ratingChanging;
                    RatingChangeEventHandler handler3 = comparand + value;
                    ratingChanging = Interlocked.CompareExchange<RatingChangeEventHandler>(ref this.RatingChanging, handler3, comparand);
                    if (ReferenceEquals(ratingChanging, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                RatingChangeEventHandler ratingChanging = this.RatingChanging;
                while (true)
                {
                    RatingChangeEventHandler comparand = ratingChanging;
                    RatingChangeEventHandler handler3 = comparand - value;
                    ratingChanging = Interlocked.CompareExchange<RatingChangeEventHandler>(ref this.RatingChanging, handler3, comparand);
                    if (ReferenceEquals(ratingChanging, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Rating property has changed.")]
        public event EventHandler RatingValueChanged
        {
            add
            {
                EventHandler ratingValueChanged = this.RatingValueChanged;
                while (true)
                {
                    EventHandler comparand = ratingValueChanged;
                    EventHandler handler3 = comparand + value;
                    ratingValueChanged = Interlocked.CompareExchange<EventHandler>(ref this.RatingValueChanged, handler3, comparand);
                    if (ReferenceEquals(ratingValueChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler ratingValueChanged = this.RatingValueChanged;
                while (true)
                {
                    EventHandler comparand = ratingValueChanged;
                    EventHandler handler3 = comparand - value;
                    ratingValueChanged = Interlocked.CompareExchange<EventHandler>(ref this.RatingValueChanged, handler3, comparand);
                    if (ReferenceEquals(ratingValueChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public RatingStar()
        {
            base.SetStyle(ControlStyles.Selectable, false);
            this._RatingItem = new RatingItem();
            this._RatingItem.Style = eDotNetBarStyle.Office2007;
            this._RatingItem.RatingChanging += new RatingChangeEventHandler(this.RatingItemRatingChanging);
            this._RatingItem.RatingChanged += new EventHandler(this.RatingItemRatingChanged);
            this._RatingItem.AverageRatingChanged += new EventHandler(this.RatingItemAverageRatingChanged);
            this._RatingItem.ParseAverageRatingValue += new ParseDoubleValueEventHandler(this.RatingItemParseAverageRatingValue);
            this._RatingItem.ParseRatingValue += new ParseIntegerValueEventHandler(this.RatingItemParseRatingValue);
            this.HostItem = this._RatingItem;
        }

        private void AdjustSize()
        {
            if (this.AutoSize)
            {
                base.Size = base.PreferredSize;
            }
        }

        protected virtual void ExecuteCommand()
        {
            if (this._Command != null)
            {
                CommandManager.ExecuteCommand(this);
            }
        }

        public override unsafe Size GetPreferredSize(Size proposedSize)
        {
            if (!BarFunctions.IsHandleValid(this))
            {
                return base.GetPreferredSize(proposedSize);
            }
            this._RatingItem.RecalcSize();
            Size calcSize = this._RatingItem.CalcSize;
            Size* sizePtr1 = &calcSize;
            sizePtr1.Width += 2;
            Size* sizePtr2 = &calcSize;
            sizePtr2.Height += 2;
            if (!this.TextVisible)
            {
                Size* sizePtr3 = &calcSize;
                sizePtr3.Width += 2;
            }
            Size* sizePtr4 = &calcSize;
            sizePtr4.Width += ElementStyleLayout.HorizontalStyleWhiteSpace(this.GetBackgroundStyle());
            Size* sizePtr5 = &calcSize;
            sizePtr5.Height += ElementStyleLayout.VerticalStyleWhiteSpace(this.GetBackgroundStyle());
            this._RatingItem.Bounds = this.GetItemBounds();
            return calcSize;
        }

        protected virtual void OnAverageRatingChanged(EventArgs eventArgs)
        {
            if (this.AverageRatingChanged != null)
            {
                this.AverageRatingChanged(this, eventArgs);
            }
            if (this.AverageRatingValueChanged != null)
            {
                this.AverageRatingValueChanged(this, eventArgs);
            }
        }

        protected virtual void OnCommandChanged()
        {
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (this.AutoSize)
            {
                this.AdjustSize();
            }
        }

        protected virtual void OnParseAverageRatingValue(ParseDoubleValueEventArgs e)
        {
            if (this.ParseAverageRatingValue != null)
            {
                this.ParseAverageRatingValue(this, e);
            }
        }

        protected virtual void OnParseRatingValue(ParseIntegerValueEventArgs e)
        {
            if (this.ParseRatingValue != null)
            {
                this.ParseRatingValue(this, e);
            }
        }

        protected virtual void OnRatingChanged(EventArgs eventArgs)
        {
            EventHandler ratingChanged = this.RatingChanged;
            if (ratingChanged != null)
            {
                ratingChanged(this, eventArgs);
            }
            ratingChanged = this.RatingValueChanged;
            if (ratingChanged != null)
            {
                ratingChanged(this, eventArgs);
            }
        }

        protected virtual void OnRatingChanging(RatingChangeEventArgs e)
        {
            if (this.RatingChanging != null)
            {
                this.RatingChanging(this, e);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            this.AdjustSize();
        }

        protected override void OnVisualPropertyChanged()
        {
            base.OnVisualPropertyChanged();
            this.AdjustSize();
        }

        private void RatingItemAverageRatingChanged(object sender, EventArgs e)
        {
            this.OnAverageRatingChanged(e);
        }

        private void RatingItemParseAverageRatingValue(object sender, ParseDoubleValueEventArgs e)
        {
            this.OnParseAverageRatingValue(e);
        }

        private void RatingItemParseRatingValue(object sender, ParseIntegerValueEventArgs e)
        {
            this.OnParseRatingValue(e);
        }

        private void RatingItemRatingChanged(object sender, EventArgs e)
        {
            this.OnRatingChanged(e);
        }

        private void RatingItemRatingChanging(object sender, RatingChangeEventArgs e)
        {
            this.OnRatingChanging(e);
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (this.AutoSize)
            {
                Size preferredSize = base.PreferredSize;
                width = preferredSize.Width;
                height = preferredSize.Height;
            }
            base.SetBoundsCore(x, y, width, height, specified);
        }

        [Category("Appearance"), Description("Indicates number of stars used for the rating."), DefaultValue(5)]
        public int NumberOfStars
        {
            get => 
                this._RatingItem.NumberOfStars;
            set
            {
                this._RatingItem.NumberOfStars = value;
                if (this.AutoSize)
                {
                    this.AdjustSize();
                }
            }
        }

        [Description("Indicates rating value represented by the control."), Category("Data"), DefaultValue(0)]
        public int Rating
        {
            get => 
                this._RatingItem.Rating;
            set => 
                this._RatingItem.Rating = value;
        }

        [Category("Data"), DefaultValue((double) 0.0), Description("Indicates average rating shown by control.")]
        public double AverageRating
        {
            get => 
                this._RatingItem.AverageRating;
            set => 
                this._RatingItem.AverageRating = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), TypeConverter(typeof(StringConverter)), Bindable(true), RefreshProperties(RefreshProperties.All), Browsable(false)]
        public object AverageRatingValue
        {
            get => 
                this._RatingItem.AverageRatingValue;
            set => 
                this._RatingItem.AverageRatingValue = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Images"), Description("Gets the reference to custom rating images.")]
        public RatingImages CustomImages =>
            this._RatingItem.CustomImages;

        [DefaultValue(true), Description("Indicates whether text assigned to the check box is visible."), Category("Appearance"), Browsable(true)]
        public bool TextVisible
        {
            get => 
                this._RatingItem.TextVisible;
            set => 
                this._RatingItem.TextVisible = value;
        }

        [Category("Appearance"), DefaultValue(true), Description("Indicates whether text-markup support is enabled for items Text property.")]
        public bool EnableMarkup
        {
            get => 
                this._RatingItem.EnableMarkup;
            set => 
                this._RatingItem.EnableMarkup = value;
        }

        [Description("Indicates whether rating can be edited."), Category("Behavior"), DefaultValue(true)]
        public bool IsEditable
        {
            get => 
                this._RatingItem.IsEditable;
            set => 
                this._RatingItem.IsEditable = value;
        }

        [Description("Gets or sets the orientation of rating control."), DefaultValue(0), Category("Appearance")]
        public eOrientation RatingOrientation
        {
            get => 
                this._RatingItem.RatingOrientation;
            set => 
                this._RatingItem.RatingOrientation = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Bindable(true), Browsable(false), RefreshProperties(RefreshProperties.All)]
        public object RatingValue
        {
            get => 
                this._RatingItem.RatingValue;
            set => 
                this._RatingItem.RatingValue = value;
        }

        [Browsable(true), Category("Appearance"), Description("Indicates text color.")]
        public Color TextColor
        {
            get => 
                this._RatingItem.TextColor;
            set => 
                this._RatingItem.TextColor = value;
        }

        [DefaultValue(0), Description("Gets or sets the spacing between optional text and the rating."), Category("Appearance")]
        public int TextSpacing
        {
            get => 
                this._RatingItem.TextSpacing;
            set => 
                this._RatingItem.TextSpacing = value;
        }

        [Browsable(false), Localizable(true)]
        public System.Windows.Forms.Padding Padding
        {
            get => 
                base.Padding;
            set => 
                base.Padding = value;
        }

        [EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Browsable(true), DefaultValue(false)]
        public override bool AutoSize
        {
            get => 
                base.AutoSize;
            set
            {
                if (this.AutoSize != value)
                {
                    base.AutoSize = value;
                    this.AdjustSize();
                }
            }
        }

        protected Size CalcSize =>
            this._RatingItem.CalcSize;

        [Category("Commands"), DefaultValue((string) null), Description("Indicates the command assigned to the item.")]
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

        [Browsable(true), Category("Commands"), Description("Indicates user defined data value that can be passed to the command when it is executed."), Localizable(true), DefaultValue((string) null), TypeConverter(typeof(StringConverter))]
        public object CommandParameter
        {
            get => 
                this._CommandParameter;
            set => 
                this._CommandParameter = value;
        }
    }
}

