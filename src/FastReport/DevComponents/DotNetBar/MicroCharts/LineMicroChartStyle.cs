namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    [TypeConverter(typeof(ExpandableObjectConverter)), DesignTimeVisible(false), ToolboxItem(false)]
    public class LineMicroChartStyle
    {
        private Color _LineColor = Color.Black;
        private bool _DrawAverageLine;
        private Color _AverageLineColor = ColorScheme.GetColor(0xfac08f);
        private bool _DrawZeroLine = true;
        private double _ZeroLineValue;
        private Color _ZeroLineColor = Color.Red;
        private EventHandler StyleChanged;
        private Color _HighPointColor = Color.Empty;
        private Color _LowPointColor = Color.Empty;
        private Color _FirstPointColor = Color.Empty;
        private Color _LastPointColor = Color.Empty;
        private bool _DrawControlLine1;
        private Color _ControlLine1Color = Color.Empty;
        private double _ControlLine1StartValue;
        private double _ControlLine1EndValue;
        private bool _DrawControlLine2;
        private Color _ControlLine2Color = Color.Empty;
        private double _ControlLine2StartValue;
        private double _ControlLine2EndValue;

        public event EventHandler StyleChanged
        {
            add
            {
                EventHandler styleChanged = this.StyleChanged;
                while (true)
                {
                    EventHandler comparand = styleChanged;
                    EventHandler handler3 = comparand + value;
                    styleChanged = Interlocked.CompareExchange<EventHandler>(ref this.StyleChanged, handler3, comparand);
                    if (ReferenceEquals(styleChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler styleChanged = this.StyleChanged;
                while (true)
                {
                    EventHandler comparand = styleChanged;
                    EventHandler handler3 = comparand - value;
                    styleChanged = Interlocked.CompareExchange<EventHandler>(ref this.StyleChanged, handler3, comparand);
                    if (ReferenceEquals(styleChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        private void OnStyleChanged()
        {
            this.OnStyleChanged(EventArgs.Empty);
        }

        protected virtual void OnStyleChanged(EventArgs e)
        {
            EventHandler styleChanged = this.StyleChanged;
            if (styleChanged != null)
            {
                styleChanged(this, e);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAverageLineColor()
        {
            this.AverageLineColor = ColorScheme.GetColor(0xfac08f);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetControlLine1Color()
        {
            this.ControlLine1Color = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetControlLine2Color()
        {
            this.ControlLine2Color = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFirstPointColor()
        {
            this.FirstPointColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHighPointColor()
        {
            this.HighPointColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLastPointColor()
        {
            this.LastPointColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLineColor()
        {
            this.LineColor = Color.Black;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLowPointColor()
        {
            this.LowPointColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetZeroLineColor()
        {
            this.ZeroLineColor = Color.Red;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAverageLineColor() => 
            this._AverageLineColor != ColorScheme.GetColor(0xfac08f);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeControlLine1Color() => 
            !this._ControlLine1Color.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeControlLine2Color() => 
            !this._ControlLine2Color.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFirstPointColor() => 
            !this._FirstPointColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeHighPointColor() => 
            !this._HighPointColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLastPointColor() => 
            !this._LastPointColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLineColor() => 
            this._LineColor != Color.Black;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLowPointColor() => 
            !this._LowPointColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeZeroLineColor() => 
            this._ZeroLineColor != Color.Red;

        [Category("Appearance"), Description("Indicates color of chart line .")]
        public Color LineColor
        {
            get => 
                this._LineColor;
            set
            {
                this._LineColor = value;
                this.OnStyleChanged();
            }
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool DrawAverageLine
        {
            get => 
                this._DrawAverageLine;
            set
            {
                this._DrawAverageLine = value;
                this.OnStyleChanged();
            }
        }

        [Category("Columns"), Description("Indicates color of.")]
        public Color AverageLineColor
        {
            get => 
                this._AverageLineColor;
            set
            {
                this._AverageLineColor = value;
                this.OnStyleChanged();
            }
        }

        [Category("Appearance"), Description("Gets or sets whether zero-line is drawn on chart."), DefaultValue(true)]
        public bool DrawZeroLine
        {
            get => 
                this._DrawZeroLine;
            set
            {
                this._DrawZeroLine = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue((double) 0.0), Category("Appearance"), Description("Indicates value of the zero line, i.e. where zero line is drawn.")]
        public double ZeroLineValue
        {
            get => 
                this._ZeroLineValue;
            set
            {
                this._ZeroLineValue = value;
                this.OnStyleChanged();
            }
        }

        [Category("Columns"), Description("Indicates color of.")]
        public Color ZeroLineColor
        {
            get => 
                this._ZeroLineColor;
            set
            {
                this._ZeroLineColor = value;
                this.OnStyleChanged();
            }
        }

        [Category("Columns"), Description("Indicates color of high point dot on chart..")]
        public Color HighPointColor
        {
            get => 
                this._HighPointColor;
            set
            {
                this._HighPointColor = value;
                this.OnStyleChanged();
            }
        }

        [Category("Columns"), Description("Indicates color of low point dot on chart.")]
        public Color LowPointColor
        {
            get => 
                this._LowPointColor;
            set
            {
                this._LowPointColor = value;
                this.OnStyleChanged();
            }
        }

        [Category("Columns"), Description("Indicates color of first point dot on chart..")]
        public Color FirstPointColor
        {
            get => 
                this._FirstPointColor;
            set
            {
                this._FirstPointColor = value;
                this.OnStyleChanged();
            }
        }

        [Description("Indicates color of last point dot on chart."), Category("Columns")]
        public Color LastPointColor
        {
            get => 
                this._LastPointColor;
            set
            {
                this._LastPointColor = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue(false), Description("Indicates whether control line is drawn. Control lines can be used to display for example low and high control bounds for the chart")]
        public bool DrawControlLine1
        {
            get => 
                this._DrawControlLine1;
            set
            {
                this._DrawControlLine1 = value;
                this.OnStyleChanged();
            }
        }

        [Description("Indicates color of."), Category("Columns")]
        public Color ControlLine1Color
        {
            get => 
                this._ControlLine1Color;
            set
            {
                this._ControlLine1Color = value;
                this.OnStyleChanged();
            }
        }

        [Description("Indicates the starting value that is used to draw first control line."), DefaultValue((double) 0.0)]
        public double ControlLine1StartValue
        {
            get => 
                this._ControlLine1StartValue;
            set
            {
                this._ControlLine1StartValue = value;
                this.OnStyleChanged();
            }
        }

        [Description("Indicates the end value that is used to draw first control line."), DefaultValue((double) 0.0)]
        public double ControlLine1EndValue
        {
            get => 
                this._ControlLine1EndValue;
            set
            {
                this._ControlLine1EndValue = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue(false), Description("Indicates whether control line is drawn. Control lines can be used to display for example low and high control bounds for the chart")]
        public bool DrawControlLine2
        {
            get => 
                this._DrawControlLine2;
            set
            {
                this._DrawControlLine2 = value;
                this.OnStyleChanged();
            }
        }

        [Category("Columns"), Description("Indicates color of second control line.")]
        public Color ControlLine2Color
        {
            get => 
                this._ControlLine2Color;
            set
            {
                this._ControlLine2Color = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue((double) 0.0), Description("Indicates the starting value that is used to draw first second line.")]
        public double ControlLine2StartValue
        {
            get => 
                this._ControlLine2StartValue;
            set
            {
                this._ControlLine2StartValue = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue((double) 0.0), Description("Indicates the end value that is used to draw second control line.")]
        public double ControlLine2EndValue
        {
            get => 
                this._ControlLine2EndValue;
            set
            {
                this._ControlLine2EndValue = value;
                this.OnStyleChanged();
            }
        }
    }
}

