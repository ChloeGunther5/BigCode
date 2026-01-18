namespace FastReport.Map
{
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Text;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class ColorRanges
    {
        private List<ColorRange> WIG9AAx8ct = new List<ColorRange>();
        private Color VpT9l62bWZ = Color.Red;
        private Color Hs59kyxjOn = Color.Yellow;
        private Color MP2980XoSg = Color.Green;
        private bool qL495Lx9q4 = true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void aJ69YFf8tP(FRWriter  , string  )
        {
             .WriteValue(  + ".StartColor", this.StartColor);
             .WriteValue(  + ".MiddleColor", this.MiddleColor);
             .WriteValue(  + ".EndColor", this.EndColor);
             .WriteBool(  + ".ShowInColorScale", this.ShowInColorScale);
             .WriteStr(  + ".RangesAsString", this.RangesAsString);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(ColorRanges src)
        {
            this.StartColor = src.StartColor;
            this.MiddleColor = src.MiddleColor;
            this.EndColor = src.EndColor;
            this.ShowInColorScale = src.ShowInColorScale;
            this.RangeCount = src.RangeCount;
            for (int i = 0; i < this.RangeCount; i++)
            {
                this.Ranges[i].Assign(src.Ranges[i]);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string CG7UcRkuac()
        {
            StringBuilder builder = new StringBuilder();
            foreach (ColorRange range in this.Ranges)
            {
                builder.Append(range.n349MQZx7M()).Append("\r\n");
            }
            if (builder.Length > 2)
            {
                builder.Remove(builder.Length - 2, 2);
            }
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void exW9Z3BBol(ColorRange  , Color  )
        {
            if ( .Mjw97Wmi7v())
            {
                 .Color =  ;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Color FWyUzshsCW(Color  , Color  , float  ) => 
            Color.FromArgb((byte) (( .R * (1f -  )) + ( .R *  )), (byte) (( .G * (1f -  )) + ( .G *  )), (byte) (( .B * (1f -  )) + ( .B *  )));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Color GetColor(double value)
        {
            Color color;
            using (List<ColorRange>.Enumerator enumerator = this.Ranges.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        ColorRange current = enumerator.Current;
                        if ((value < current.StartValue) || (value >= current.EndValue))
                        {
                            continue;
                        }
                        color = current.Color;
                    }
                    else
                    {
                        return Color.White;
                    }
                    break;
                }
            }
            return color;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void hvG9V2pwdA(double  , double  )
        {
            this.K7N9Iqc0gm();
            this.Ks39gD878X( ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void K4N92a2ObC(int  , int  )
        {
            int num =   -  ;
            if (num >= 2)
            {
                float num2 = 1f / ((float) num);
                Color color = this.Ranges[ ].Color;
                Color color2 = this.Ranges[ ].Color;
                for (int i = 1; i < num; i++)
                {
                    this.exW9Z3BBol(this.Ranges[i +  ], this.FWyUzshsCW(color, color2, i * num2));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void K7N9Iqc0gm()
        {
            if (this.RangeCount != 0)
            {
                this.exW9Z3BBol(this.Ranges[0], this.StartColor);
                this.exW9Z3BBol(this.Ranges[this.RangeCount - 1], this.EndColor);
                if (this.RangeCount > 2)
                {
                    if (this.MiddleColor != Color.Transparent)
                    {
                        int num = this.RangeCount / 2;
                        this.exW9Z3BBol(this.Ranges[num], this.MiddleColor);
                        this.K4N92a2ObC(0, num);
                        this.K4N92a2ObC(num, this.RangeCount - 1);
                    }
                    else
                    {
                        this.K4N92a2ObC(0, this.RangeCount - 1);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kHrUJwZ8UE(string  )
        {
            this.Ranges.Clear();
            if (!string.IsNullOrEmpty( ))
            {
                string[] separator = new string[] { "\r\n" };
                foreach (string str in  .Split(separator, StringSplitOptions.None))
                {
                    ColorRange item = new ColorRange();
                    item.iNS9i5Rotf(str);
                    this.Ranges.Add(item);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ks39gD878X(double  , double  )
        {
            double num = (  -  ) / ((double) this.RangeCount);
            for (int i = 0; i < this.RangeCount; i++)
            {
                ColorRange range = this.Ranges[i];
                if (range.Ocr91lsxud())
                {
                    range.StartValue =   + (num * i);
                }
                if (range.i3H9vOGXUb())
                {
                    range.EndValue = (  + (num * (i + 1))) + ((i == (this.RangeCount - 1)) ? 0.1 : 0.0);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void LUA9ojpWW4()
        {
            foreach (ColorRange range in this.Ranges)
            {
                range.JKe9nY9yBR();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void vjt9p4c15E()
        {
            foreach (ColorRange range in this.Ranges)
            {
                range.Xhg9XTDQah();
            }
        }

        public List<ColorRange> Ranges =>
            this.WIG9AAx8ct;

        public int RangeCount
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Ranges.Count;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.Ranges.Count < value)
                {
                    while (this.Ranges.Count < value)
                    {
                        this.Ranges.Add(new ColorRange());
                    }
                }
                else if (this.Ranges.Count > value)
                {
                    while (this.Ranges.Count > value)
                    {
                        this.Ranges.RemoveAt(this.Ranges.Count - 1);
                    }
                }
            }
        }

        public Color StartColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VpT9l62bWZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VpT9l62bWZ = value;
        }

        public Color MiddleColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Hs59kyxjOn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Hs59kyxjOn = value;
        }

        public Color EndColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MP2980XoSg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MP2980XoSg = value;
        }

        [DefaultValue(true)]
        public bool ShowInColorScale
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.qL495Lx9q4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.qL495Lx9q4 = value;
        }

        [Browsable(false)]
        public string RangesAsString
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CG7UcRkuac();
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kHrUJwZ8UE(value);
        }
    }
}

