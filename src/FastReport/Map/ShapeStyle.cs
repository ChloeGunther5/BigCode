namespace FastReport.Map
{
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class ShapeStyle
    {
        private Color SSxI6aJ4YaX;
        private DashStyle kQeI6mSivfE;
        private float TjiI60JRlYx;
        private Color iT8I6PTCvZQ;
        private System.Drawing.Font gLXI6HdAqWt;
        private Color WSgI6xW97cF;
        private float hNDI6fWFBxt;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ShapeStyle()
        {
            this.BorderColor = Color.DarkGray;
            this.BorderStyle = DashStyle.Solid;
            this.BorderWidth = 1f;
            this.FillColor = Color.White;
            this.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.TextColor = Color.Black;
            this.PointSize = 10f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(ShapeStyle src)
        {
            this.BorderColor = src.BorderColor;
            this.BorderStyle = src.BorderStyle;
            this.BorderWidth = src.BorderWidth;
            this.FillColor = src.FillColor;
            this.Font = src.Font;
            this.TextColor = src.TextColor;
            this.PointSize = src.PointSize;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void XrrI6KaYcWx(FRWriter  , string  , ShapeStyle  )
        {
            if (this.BorderColor !=  .BorderColor)
            {
                 .WriteValue(  + ".BorderColor", this.BorderColor);
            }
            if (this.BorderStyle !=  .BorderStyle)
            {
                 .WriteValue(  + ".BorderStyle", this.BorderStyle);
            }
            if (this.BorderWidth !=  .BorderWidth)
            {
                 .WriteFloat(  + ".BorderWidth", this.BorderWidth);
            }
            if (this.FillColor !=  .FillColor)
            {
                 .WriteValue(  + ".FillColor", this.FillColor);
            }
            if (!this.Font.Equals( .Font))
            {
                 .WriteValue(  + ".Font", this.Font);
            }
            if (this.TextColor !=  .TextColor)
            {
                 .WriteValue(  + ".TextColor", this.TextColor);
            }
            if (this.PointSize !=  .PointSize)
            {
                 .WriteFloat(  + ".PointSize", this.PointSize);
            }
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color BorderColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.SSxI6aJ4YaX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.SSxI6aJ4YaX = value;
        }

        [DefaultValue(0)]
        public DashStyle BorderStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kQeI6mSivfE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kQeI6mSivfE = value;
        }

        [DefaultValue((float) 1f)]
        public float BorderWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TjiI60JRlYx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TjiI60JRlYx = value;
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color FillColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iT8I6PTCvZQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.iT8I6PTCvZQ = value;
        }

        public System.Drawing.Font Font
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gLXI6HdAqWt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gLXI6HdAqWt = value;
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color TextColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WSgI6xW97cF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WSgI6xW97cF = value;
        }

        [DefaultValue((float) 10f)]
        public float PointSize
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hNDI6fWFBxt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hNDI6fWFBxt = value;
        }
    }
}

