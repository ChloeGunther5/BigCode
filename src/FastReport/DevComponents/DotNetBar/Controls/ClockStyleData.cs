namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    [TypeConverter(typeof(ExpandableObjectConverter)), Description("Clock Style")]
    public class ClockStyleData : IDisposable, INotifyPropertyChanged
    {
        private eClockStyles _Style;
        private eClockShapes _ClockShape;
        private ColorData _BezelColor;
        private float _BezelWidth;
        private ColorData _FaceColor;
        private Image _FaceBackgroundImage;
        private ClockHandStyleData _HourHandStyle;
        private ClockHandStyleData _MinuteHandStyle;
        private ClockHandStyleData _SecondHandStyle;
        private ColorData _CapColor;
        private float _CapSize;
        private Color _NumberColor;
        private Font _NumberFont;
        private ColorData _LargeTickColor;
        private float _LargeTickLength;
        private float _LargeTickWidth;
        private ColorData _SmallTickColor;
        private float _SmallTickLength;
        private float _SmallTickWidth;
        private int _GlassAngle;
        private PropertyChangedEventHandler PropertyChanged;
        private AnalogClockControl _Parent;

        public event PropertyChangedEventHandler PropertyChanged
        {
            add
            {
                PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
                while (true)
                {
                    PropertyChangedEventHandler comparand = propertyChanged;
                    PropertyChangedEventHandler handler3 = comparand + value;
                    propertyChanged = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, handler3, comparand);
                    if (ReferenceEquals(propertyChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                PropertyChangedEventHandler propertyChanged = this.PropertyChanged;
                while (true)
                {
                    PropertyChangedEventHandler comparand = propertyChanged;
                    PropertyChangedEventHandler handler3 = comparand - value;
                    propertyChanged = Interlocked.CompareExchange<PropertyChangedEventHandler>(ref this.PropertyChanged, handler3, comparand);
                    if (ReferenceEquals(propertyChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ClockStyleData()
        {
            this.LoadStyle(eClockStyles.Style1);
        }

        public ClockStyleData(eClockStyles style)
        {
            this.LoadStyle(style);
        }

        public ClockStyleData(eClockStyles style, AnalogClockControl parent)
        {
            this.LoadStyle(style);
            this._Parent = parent;
        }

        private void ColorPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (this._Parent != null)
            {
                this._Parent.Invalidate();
            }
        }

        public void Dispose()
        {
            if (this._FaceBackgroundImage != null)
            {
                this._FaceBackgroundImage.Dispose();
            }
            if (this._NumberFont != null)
            {
                this._NumberFont.Dispose();
            }
        }

        private void LoadStyle(eClockStyles style)
        {
            this._Style = style;
            switch (style)
            {
                case eClockStyles.Style1:
                case eClockStyles.Custom:
                    this._ClockShape = eClockShapes.Round;
                    this.BezelColor = new ColorData(eBrushTypes.Linear, Color.FromArgb(0xff, 0xff, 0xff), Color.FromArgb(0x98, 0x98, 0x98), Color.FromArgb(120, 120, 120), 0.01f);
                    this._BezelWidth = 0.03f;
                    this.FaceColor = new ColorData(eBrushTypes.Linear, Color.FromArgb(0xbf, 0xcc, 0xd5), Color.FromArgb(0xff, 0xff, 0xff), Color.FromArgb(0x87, 0x91, 0xa1), 0.01f, 45f);
                    this._FaceBackgroundImage = null;
                    this.HourHandStyle = new ClockHandStyleData(eHandStyles.Style1, 0.55f, 0.015f);
                    this.MinuteHandStyle = new ClockHandStyleData(eHandStyles.Style1, 0.8f, 0.01f);
                    this.SecondHandStyle = new ClockHandStyleData(eHandStyles.Style2, 0.8f, 0.005f);
                    this.CapColor = new ColorData(eBrushTypes.Solid, Color.FromArgb(0x6d, 0x7f, 0x8a), Color.FromArgb(0x6d, 0x7f, 0x8a), Color.FromArgb(0x80, 0x6d, 0x7f, 0x8a), 0.01f);
                    this._CapSize = 0.03f;
                    this._NumberColor = Color.FromArgb(0x8b, 0x9e, 0xa8);
                    this._NumberFont = new Font("Microsoft Sans Serif", 12f, FontStyle.Regular, GraphicsUnit.Pixel);
                    this.LargeTickColor = new ColorData(eBrushTypes.Linear, Color.FromArgb(0x7a, 0x8e, 0x9a), Color.FromArgb(0x7a, 0x8e, 0x9a), Color.FromArgb(0x80, 0xff, 0xff, 0xff), 0.01f);
                    this._LargeTickLength = 0.06f;
                    this._LargeTickWidth = 0.02f;
                    this.SmallTickColor = new ColorData(eBrushTypes.Linear, Color.FromArgb(0x7a, 0x8e, 0x9a), Color.FromArgb(0x7a, 0x8e, 0x9a), Color.FromArgb(0x80, 0xff, 0xff, 0xff), 0.01f);
                    this._SmallTickLength = 0.02f;
                    this._SmallTickWidth = 0.02f;
                    this._GlassAngle = -20;
                    return;

                case eClockStyles.Style2:
                    this._ClockShape = eClockShapes.Round;
                    this.BezelColor = new ColorData(eBrushTypes.Linear, Color.FromArgb(80, 80, 80), Color.FromArgb(0, 0, 0), Color.FromArgb(0, 0, 0), 0f, 90f);
                    this._BezelWidth = 0.03f;
                    this.FaceColor = new ColorData(eBrushTypes.Linear, Color.FromArgb(0xe1, 0xe1, 0xe1), Color.FromArgb(240, 240, 240), Color.FromArgb(0, 0, 0), 0f, 90f);
                    this._FaceBackgroundImage = null;
                    this.HourHandStyle = new ClockHandStyleData(eHandStyles.Style3, 0.45f, 0.175f);
                    this.HourHandStyle.HandColor = new ColorData(eBrushTypes.Linear, Color.FromArgb(0, 0, 0), Color.FromArgb(80, 80, 80), Color.FromArgb(0x40, 0, 0, 0), 0.01f, 90f);
                    this.MinuteHandStyle = new ClockHandStyleData(eHandStyles.Style3, 0.75f, 0.175f);
                    this.MinuteHandStyle.HandColor = new ColorData(eBrushTypes.Linear, Color.FromArgb(0, 0, 0), Color.FromArgb(80, 80, 80), Color.FromArgb(0x40, 0, 0, 0), 0.01f, 90f);
                    this.SecondHandStyle = new ClockHandStyleData(eHandStyles.Style4, 0.9f, 0.01f);
                    this.SecondHandStyle.HandColor = new ColorData(eBrushTypes.Solid, Color.FromArgb(0xff, 0, 0), Color.FromArgb(0xff, 0, 0), Color.FromArgb(0x80, 0xc0, 0, 0), 0.01f);
                    this._SecondHandStyle.DrawOverCap = true;
                    this.CapColor = new ColorData(eBrushTypes.Solid, Color.FromArgb(0xff, 0xff, 0xff), Color.FromArgb(0xff, 0xff, 0xff), Color.FromArgb(0xdf, 0, 0, 0), 0.01f);
                    this._CapSize = 0.1f;
                    this._NumberColor = Color.FromArgb(0, 0, 0);
                    this._NumberFont = new Font("Trebuchet MS", 12f, FontStyle.Regular, GraphicsUnit.Pixel);
                    this.LargeTickColor = new ColorData(eBrushTypes.Solid, Color.FromArgb(0, 0, 0), Color.FromArgb(0, 0, 0), Color.FromArgb(0x40, 0, 0, 0), 0.01f);
                    this._LargeTickLength = 0.06f;
                    this._LargeTickWidth = 0.01f;
                    this.SmallTickColor = new ColorData(eBrushTypes.Solid, Color.FromArgb(0, 0, 0), Color.FromArgb(0, 0, 0), Color.FromArgb(0x40, 0, 0, 0), 0.01f);
                    this._SmallTickLength = 0.01f;
                    this._SmallTickWidth = 0.01f;
                    this._GlassAngle = 0;
                    return;
            }
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, e);
            }
            if (this._Parent != null)
            {
                this._Parent.Invalidate();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBezelColor()
        {
            this.BezelColor = new ColorData(eBrushTypes.Linear, Color.FromArgb(0xff, 0xff, 0xff), Color.FromArgb(0x98, 0x98, 0x98), Color.FromArgb(120, 120, 120), 1f, 45f);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCapColor()
        {
            this.CapColor = new ColorData(eBrushTypes.Solid, Color.FromArgb(0x6d, 0x7f, 0x8a), Color.FromArgb(0x6d, 0x7f, 0x8a), Color.FromArgb(0x80, 0x6d, 0x7f, 0x8a), 0.01f);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFaceColor()
        {
            this.FaceColor = new ColorData(eBrushTypes.Linear, Color.FromArgb(0xbf, 0xcc, 0xd5), Color.FromArgb(0xff, 0xff, 0xff), Color.FromArgb(0x87, 0x91, 0xa1), 1f, 45f);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHourHandStyle()
        {
            this.HourHandStyle = new ClockHandStyleData(eHandStyles.Style1, 0.55f, 0.01f);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLargeTickColor()
        {
            this.LargeTickColor = new ColorData(eBrushTypes.Centered, Color.FromArgb(0x7a, 0x8e, 0x9a), Color.FromArgb(0x7a, 0x8e, 0x9a), Color.FromArgb(0xff, 0xff, 0xff), 1f);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetMinuteHandStyle()
        {
            this.MinuteHandStyle = new ClockHandStyleData(eHandStyles.Style1, 0.8f, 0.01f);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetNumberFont()
        {
            this._NumberFont = new Font("Microsoft Sans Serif", 8f, FontStyle.Regular, GraphicsUnit.Pixel);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSecondHandStyle()
        {
            this.SecondHandStyle = new ClockHandStyleData(eHandStyles.Style2, 0.8f, 0.005f);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSmallTickColor()
        {
            this.SmallTickColor = new ColorData(eBrushTypes.Centered, Color.FromArgb(0x7a, 0x8e, 0x9a), Color.FromArgb(0x7a, 0x8e, 0x9a), Color.FromArgb(0xff, 0xff, 0xff), 1f);
        }

        [Browsable(false)]
        public eClockStyles Style
        {
            get => 
                this._Style;
            set
            {
                if (value != this._Style)
                {
                    this._Style = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("Style"));
                }
            }
        }

        [Description("The clock shape for this style."), DefaultValue(0), Category("Appearance")]
        public eClockShapes ClockShape
        {
            get => 
                this._ClockShape;
            set
            {
                if (value != this._ClockShape)
                {
                    this._ClockShape = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("ClockShape"));
                }
            }
        }

        [Category("Appearance"), Description("The bezel color data for this style.")]
        public ColorData BezelColor
        {
            get => 
                this._BezelColor;
            set
            {
                if (!ReferenceEquals(value, this._BezelColor))
                {
                    if (this._BezelColor != null)
                    {
                        this._BezelColor.PropertyChanged -= new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this._BezelColor = value;
                    if (this._BezelColor != null)
                    {
                        this._BezelColor.PropertyChanged += new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this.OnPropertyChanged(new PropertyChangedEventArgs("BezelColor"));
                }
            }
        }

        [Category("Appearance"), DefaultValue((float) 0.03f), Description("The width of clock bezel as a percentage value ranging from 0.0 to 1.0.")]
        public float BezelWidth
        {
            get => 
                this._BezelWidth;
            set
            {
                if (value != this._BezelWidth)
                {
                    this._BezelWidth = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("BezelWidth"));
                }
            }
        }

        [Description("The face color data for this style."), Category("Appearance")]
        public ColorData FaceColor
        {
            get => 
                this._FaceColor;
            set
            {
                if (!ReferenceEquals(value, this._FaceColor))
                {
                    if (this._FaceColor != null)
                    {
                        this._FaceColor.PropertyChanged -= new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this._FaceColor = value;
                    if (this._FaceColor != null)
                    {
                        this._FaceColor.PropertyChanged += new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this.OnPropertyChanged(new PropertyChangedEventArgs("FaceColor"));
                }
            }
        }

        [Category("Appearance"), DefaultValue((string) null), Description("The face background image for this style.")]
        public Image FaceBackgroundImage
        {
            get => 
                this._FaceBackgroundImage;
            set
            {
                if (!ReferenceEquals(value, this._FaceBackgroundImage))
                {
                    this._FaceBackgroundImage = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("FaceBackgroundImage"));
                }
            }
        }

        [Description("The hour hand style for this style."), Category("Appearance")]
        public ClockHandStyleData HourHandStyle
        {
            get => 
                this._HourHandStyle;
            set
            {
                if (!ReferenceEquals(value, this._HourHandStyle))
                {
                    if (this._HourHandStyle != null)
                    {
                        this._HourHandStyle.PropertyChanged -= new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this._HourHandStyle = value;
                    if (this._HourHandStyle != null)
                    {
                        this._HourHandStyle.PropertyChanged += new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this.OnPropertyChanged(new PropertyChangedEventArgs("HourHandStyle"));
                }
            }
        }

        [Category("Appearance"), Description("The minute hand style for this style.")]
        public ClockHandStyleData MinuteHandStyle
        {
            get => 
                this._MinuteHandStyle;
            set
            {
                if (!ReferenceEquals(value, this._MinuteHandStyle))
                {
                    if (this._MinuteHandStyle != null)
                    {
                        this._MinuteHandStyle.PropertyChanged -= new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this._MinuteHandStyle = value;
                    if (this._MinuteHandStyle != null)
                    {
                        this._MinuteHandStyle.PropertyChanged += new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this.OnPropertyChanged(new PropertyChangedEventArgs("MinuteHandStyle"));
                }
            }
        }

        [Category("Appearance"), Description("The second hand style for this style.")]
        public ClockHandStyleData SecondHandStyle
        {
            get => 
                this._SecondHandStyle;
            set
            {
                if (!ReferenceEquals(value, this._SecondHandStyle))
                {
                    if (this._SecondHandStyle != null)
                    {
                        this._SecondHandStyle.PropertyChanged -= new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this._SecondHandStyle = value;
                    if (this._SecondHandStyle != null)
                    {
                        this._SecondHandStyle.PropertyChanged += new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this.OnPropertyChanged(new PropertyChangedEventArgs("SecondHandStyle"));
                }
            }
        }

        [Category("Appearance"), Description("The center cap color data for this style.")]
        public ColorData CapColor
        {
            get => 
                this._CapColor;
            set
            {
                if (!ReferenceEquals(value, this._CapColor))
                {
                    if (this._CapColor != null)
                    {
                        this._CapColor.PropertyChanged -= new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this._CapColor = value;
                    if (this._CapColor != null)
                    {
                        this._CapColor.PropertyChanged += new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this.OnPropertyChanged(new PropertyChangedEventArgs("CapColor"));
                }
            }
        }

        [Category("Appearance"), Description("The center cap diameter as a percentage value ranging from 0.0 to 1.0."), DefaultValue((float) 0.03f)]
        public float CapSize
        {
            get => 
                this._CapSize;
            set
            {
                if (value != this._CapSize)
                {
                    this._CapSize = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("CapSize"));
                }
            }
        }

        [Category("Appearance"), DefaultValue(typeof(Color), "139, 158, 168"), Description("The face number color for this style.")]
        public Color NumberColor
        {
            get => 
                this._NumberColor;
            set
            {
                if (value != this._NumberColor)
                {
                    this._NumberColor = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("NumberColor"));
                }
            }
        }

        [Category("Appearance"), Description("The face number font for this style.")]
        public Font NumberFont
        {
            get => 
                this._NumberFont;
            set
            {
                if (!ReferenceEquals(value, this._NumberFont))
                {
                    this._NumberFont = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("NumberFont"));
                }
            }
        }

        [Description("The large tick color data for this style."), Category("Appearance")]
        public ColorData LargeTickColor
        {
            get => 
                this._LargeTickColor;
            set
            {
                if (!ReferenceEquals(value, this._LargeTickColor))
                {
                    if (this._LargeTickColor != null)
                    {
                        this._LargeTickColor.PropertyChanged -= new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this._LargeTickColor = value;
                    if (this._LargeTickColor != null)
                    {
                        this._LargeTickColor.PropertyChanged += new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this.OnPropertyChanged(new PropertyChangedEventArgs("LargeTickColor"));
                }
            }
        }

        [Description("The large tick length as a percentage value ranging from 0.0 to 1.0."), Category("Appearance"), DefaultValue((float) 0.06f)]
        public float LargeTickLength
        {
            get => 
                this._LargeTickLength;
            set
            {
                if (value != this._LargeTickLength)
                {
                    this._LargeTickLength = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("LargeTickLength"));
                }
            }
        }

        [Description("The large tick width as a percentage value ranging from 0.0 to 1.0."), DefaultValue((float) 0.02f), Category("Appearance")]
        public float LargeTickWidth
        {
            get => 
                this._LargeTickWidth;
            set
            {
                if (value != this._LargeTickWidth)
                {
                    this._LargeTickWidth = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("LargeTickWidth"));
                }
            }
        }

        [Category("Appearance"), Description("The small tick color data for this style.")]
        public ColorData SmallTickColor
        {
            get => 
                this._SmallTickColor;
            set
            {
                if (!ReferenceEquals(value, this._SmallTickColor))
                {
                    if (this._SmallTickColor != null)
                    {
                        this._SmallTickColor.PropertyChanged -= new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this._SmallTickColor = value;
                    if (this._SmallTickColor != null)
                    {
                        this._SmallTickColor.PropertyChanged += new PropertyChangedEventHandler(this.ColorPropertyChanged);
                    }
                    this.OnPropertyChanged(new PropertyChangedEventArgs("SmallTickColor"));
                }
            }
        }

        [DefaultValue((float) 0.02f), Category("Appearance"), Description("The small tick length as a percentage value ranging from 0.0 to 1.0.")]
        public float SmallTickLength
        {
            get => 
                this._SmallTickLength;
            set
            {
                if (value != this._SmallTickLength)
                {
                    this._SmallTickLength = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("SmallTickLength"));
                }
            }
        }

        [Description("The small tick width as a percentage value ranging from 0.0 to 1.0."), DefaultValue((float) 0.02f), Category("Appearance")]
        public float SmallTickWidth
        {
            get => 
                this._SmallTickWidth;
            set
            {
                if (value != this._SmallTickWidth)
                {
                    this._SmallTickWidth = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("SmallTickWidth"));
                }
            }
        }

        [Description("The overlay angle, in degrees for this style."), Category("Appearance"), DefaultValue(20)]
        public int GlassAngle
        {
            get => 
                this._GlassAngle;
            set
            {
                if (value != this._GlassAngle)
                {
                    this._GlassAngle = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("_GlassAngle"));
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public AnalogClockControl Parent
        {
            get => 
                this._Parent;
            internal set => 
                this._Parent = value;
        }
    }
}

