namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Threading;

    [Description("Color Data Class"), TypeConverter(typeof(ExpandableObjectConverter))]
    public class ColorData : INotifyPropertyChanged
    {
        private Color _BorderColor;
        private float _BorderWidth;
        private float _BrushAngle;
        private float _BrushSBSFocus;
        private float _BrushSBSScale;
        private eBrushTypes _BrushType;
        private Color _Color1;
        private Color _Color2;
        private PropertyChangedEventHandler PropertyChanged;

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

        public ColorData()
        {
            this.LoadData(eBrushTypes.Solid, Color.White, Color.White, Color.White, 0f, 0f, 0.5f, 1f);
        }

        public ColorData(eBrushTypes brushType, Color color1, Color color2)
        {
            this.LoadData(brushType, color1, color2, Color.White, 0f, 0f, 0.5f, 1f);
        }

        public ColorData(eBrushTypes brushType, Color color1, Color color2, Color borderColor, float borderWidth)
        {
            this.LoadData(brushType, color1, color2, borderColor, borderWidth, 0f, 0.5f, 1f);
        }

        public ColorData(eBrushTypes brushType, Color color1, Color color2, Color borderColor, float borderWidth, float brushAngle)
        {
            this.LoadData(brushType, color1, color2, borderColor, borderWidth, brushAngle, 0.5f, 1f);
        }

        public ColorData(eBrushTypes brushType, Color color1, Color color2, Color borderColor, float borderWidth, float brushSBSFocus, float brushSBSScale)
        {
            this.LoadData(brushType, color1, color2, borderColor, borderWidth, 0f, brushSBSFocus, brushSBSScale);
        }

        public Pen GetBorderPen(float scaleFactor, PenAlignment penAlignment) => 
            new Pen(this._BorderColor, (float) Math.Round((double) (this._BorderWidth * scaleFactor), 0)) { Alignment = penAlignment };

        public Brush GetBrush(GraphicsPath path) => 
            this.GetBrush(path, new PointF(0.5f, 0.5f), this._BrushAngle);

        public Brush GetBrush(GraphicsPath path, PointF center) => 
            this.GetBrush(path, center, this._BrushAngle);

        public Brush GetBrush(GraphicsPath path, float angle) => 
            this.GetBrush(path, new PointF(0.5f, 0.5f), angle);

        public Brush GetBrush(GraphicsPath path, PointF center, float angle)
        {
            RectangleF bounds;
            switch (this._BrushType)
            {
                case eBrushTypes.Solid:
                    return new SolidBrush(this._Color1);

                case eBrushTypes.Linear:
                    path.Flatten();
                    bounds = path.GetBounds();
                    return (((bounds.Width <= 0f) || (bounds.Height <= 0f)) ? null : new LinearGradientBrush(path.GetBounds(), this._Color1, this._Color2, angle, false));

                case eBrushTypes.Centered:
                {
                    PointF tf = new PointF();
                    bounds = path.GetBounds();
                    PathGradientBrush brush2 = new PathGradientBrush(path);
                    tf.X = bounds.X + (bounds.Width * center.X);
                    tf.Y = bounds.Y + (bounds.Height * center.Y);
                    brush2.CenterPoint = tf;
                    brush2.CenterColor = this._Color1;
                    brush2.SurroundColors = new Color[] { this._Color2 };
                    return brush2;
                }
                case eBrushTypes.Reflected:
                {
                    LinearGradientBrush brush = new LinearGradientBrush(path.GetBounds(), this._Color1, this._Color2, angle, false);
                    brush.SetSigmaBellShape(this._BrushSBSFocus, this._BrushSBSScale);
                    return brush;
                }
            }
            return new SolidBrush(this._Color1);
        }

        public PathGradientBrush GetCenteredBrush(GraphicsPath path, PointF center)
        {
            PathGradientBrush brush = new PathGradientBrush(path) {
                CenterPoint = center,
                CenterColor = this._Color1
            };
            brush.SurroundColors = new Color[] { this._Color2 };
            return brush;
        }

        public LinearGradientBrush GetLinearBrush(GraphicsPath path, int angle) => 
            new LinearGradientBrush(path.GetBounds(), this._Color1, this._Color2, (float) angle, false);

        public LinearGradientBrush GetReflectedBrush(GraphicsPath path, int angle) => 
            this.GetReflectedBrush(path, angle, 0.5f, 1f);

        public LinearGradientBrush GetReflectedBrush(GraphicsPath path, int angle, float focus) => 
            this.GetReflectedBrush(path, angle, focus, 1f);

        public LinearGradientBrush GetReflectedBrush(GraphicsPath path, int angle, float focus, float scale)
        {
            LinearGradientBrush brush = new LinearGradientBrush(path.GetBounds(), this._Color1, this._Color2, (float) angle, false);
            brush.SetSigmaBellShape(focus, scale);
            return brush;
        }

        public Brush GetSolidBrush() => 
            new SolidBrush(this._Color1);

        protected void LoadData(eBrushTypes brushType, Color color1, Color color2, Color borderColor, float borderWidth, float brushAngle, float brushSBSFocus, float brushSBSScale)
        {
            this._BorderColor = borderColor;
            this._BorderWidth = borderWidth;
            this._Color1 = color1;
            this._Color2 = color2;
            this._BrushType = brushType;
            this._BrushAngle = brushAngle;
            this._BrushSBSFocus = brushSBSFocus;
            this._BrushSBSScale = brushSBSScale;
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            if (this.PropertyChanged != null)
            {
                this.PropertyChanged(this, e);
            }
        }

        [DefaultValue(typeof(Color), "255, 255, 255"), Description("The border color for this item."), Category("Appearance")]
        public Color BorderColor
        {
            get => 
                this._BorderColor;
            set
            {
                if (value != this._BorderColor)
                {
                    this._BorderColor = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("BorderColor"));
                }
            }
        }

        [Description("The border width for this item."), DefaultValue((float) 0f), Category("Appearance")]
        public float BorderWidth
        {
            get => 
                this._BorderWidth;
            set
            {
                if (value != this._BorderWidth)
                {
                    this._BorderWidth = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("BorderWidth"));
                }
            }
        }

        [DefaultValue((float) 0f), Description("The brush angle for this item. Only applies to Linear and Reflected brush types."), Category("Appearance")]
        public float BrushAngle
        {
            get => 
                this._BrushAngle;
            set
            {
                if (value != this._BrushAngle)
                {
                    this._BrushAngle = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("BrushAngle"));
                }
            }
        }

        [Description("The brush SigmaBellShape focus for this item. Only applies to Linear and Reflected brush types."), DefaultValue((float) 0.5f), Category("Appearance")]
        public float BrushSBSFocus
        {
            get => 
                this._BrushSBSFocus;
            set
            {
                if (value != this._BrushSBSFocus)
                {
                    this._BrushSBSFocus = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("BrushSBSFocus"));
                }
            }
        }

        [Description("The brush SigmaBellShape scale for this item. Only applies to Linear and Reflected brush types."), DefaultValue((float) 0.5f), Category("Appearance")]
        public float BrushSBSScale
        {
            get => 
                this._BrushSBSScale;
            set
            {
                if (value != this._BrushSBSScale)
                {
                    this._BrushSBSScale = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("BrushSBSScale"));
                }
            }
        }

        [DefaultValue(0), Category("Appearance"), Description("The brush type for this item.")]
        public eBrushTypes BrushType
        {
            get => 
                this._BrushType;
            set
            {
                if (value != this._BrushType)
                {
                    this._BrushType = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("BrushType"));
                }
            }
        }

        [Description("The first color for this item."), DefaultValue(typeof(Color), "255, 255, 255"), Category("Appearance")]
        public Color Color1
        {
            get => 
                this._Color1;
            set
            {
                if (value != this._Color1)
                {
                    this._Color1 = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("Color1"));
                }
            }
        }

        [Description("The second color for this item."), DefaultValue(typeof(Color), "255, 255, 255"), Category("Appearance")]
        public Color Color2
        {
            get => 
                this._Color2;
            set
            {
                if (value != this._Color2)
                {
                    this._Color2 = value;
                    this.OnPropertyChanged(new PropertyChangedEventArgs("Color2"));
                }
            }
        }
    }
}

