namespace FastReport.DevComponents.DotNetBar.Schedule
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    [TypeConverter(typeof(ColorDefConvertor))]
    public class ColorDef
    {
        private EventHandler<EventArgs> ColorDefChanged;
        private Color[] _Colors;
        private float[] _Positions;
        private float _Angle;

        [Description("Event raised when the ColorDef is changed")]
        public event EventHandler<EventArgs> ColorDefChanged
        {
            add
            {
                EventHandler<EventArgs> colorDefChanged = this.ColorDefChanged;
                while (true)
                {
                    EventHandler<EventArgs> comparand = colorDefChanged;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    colorDefChanged = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ColorDefChanged, handler3, comparand);
                    if (ReferenceEquals(colorDefChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> colorDefChanged = this.ColorDefChanged;
                while (true)
                {
                    EventHandler<EventArgs> comparand = colorDefChanged;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    colorDefChanged = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ColorDefChanged, handler3, comparand);
                    if (ReferenceEquals(colorDefChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ColorDef()
        {
        }

        public ColorDef(Color color)
        {
            this._Colors = new Color[] { color };
            this._Positions = null;
        }

        public ColorDef(int rgb) : this(ColorScheme.GetColor(rgb))
        {
        }

        public ColorDef(Color start, Color end) : this(start, end, 90f)
        {
        }

        public ColorDef(Color[] colors, float[] cPositions) : this(colors, cPositions, 90f)
        {
        }

        public ColorDef(int[] rgbs, float[] cPositions) : this(rgbs, cPositions, 90f)
        {
        }

        public ColorDef(Color start, Color end, float angle)
        {
            this._Colors = new Color[] { start, end };
            float[] numArray = new float[2];
            numArray[1] = 1f;
            this._Positions = numArray;
            this._Angle = angle;
        }

        public ColorDef(Color[] colors, float[] cPositions, float angle)
        {
            this._Colors = colors;
            this._Positions = cPositions;
            this._Angle = angle;
        }

        public ColorDef(int[] rgbs, float[] cPositions, float angle)
        {
            this._Colors = new Color[rgbs.Length];
            for (int i = 0; i < rgbs.Length; i++)
            {
                this._Colors[i] = ColorScheme.GetColor(rgbs[i]);
            }
            this._Positions = cPositions;
            this._Angle = angle;
        }

        private void OnColorDefChanged()
        {
            if (this.ColorDefChanged != null)
            {
                this.ColorDefChanged(this, EventArgs.Empty);
            }
        }

        [Description("Indicates the Color array"), DefaultValue((string) null), NotifyParentProperty(true), Browsable(true)]
        public Color[] Colors
        {
            get => 
                this._Colors;
            set
            {
                this._Colors = value;
                this.OnColorDefChanged();
            }
        }

        [NotifyParentProperty(true), Browsable(true), DefaultValue((string) null), Description("Indicates the Color Positions.")]
        public float[] Positions
        {
            get => 
                this._Positions;
            set
            {
                this._Positions = value;
                this.OnColorDefChanged();
            }
        }

        [Browsable(true), NotifyParentProperty(true), Description("Indicates the Gradient Angle."), DefaultValue((float) 0f)]
        public float Angle
        {
            get => 
                this._Angle;
            set
            {
                this._Angle = value;
                this.OnColorDefChanged();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsEmpty =>
            (this._Colors == null) || ((this._Colors.Length == 1) && this._Colors[0].IsEmpty);
    }
}

