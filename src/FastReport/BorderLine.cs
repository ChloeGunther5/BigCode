namespace FastReport
{
    using eVtLUOfF2vBGbqW0DqO;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class BorderLine
    {
        private System.Drawing.Color RMJIcYeWSP0 = System.Drawing.Color.Black;
        private LineStyle h4nIcA1rwys;
        private float dE6Icltdwio = 1f;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal BorderLine()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            BorderLine line = obj as BorderLine;
            return ((line != null) && ((this.Width == line.Width) && ((this.Color == line.Color) && (this.Style == line.Style))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DashStyle fXuIcon9ktr()
        {
            DashStyle[] styleArray2 = new DashStyle[6];
            styleArray2[1] = DashStyle.Dash;
            styleArray2[2] = DashStyle.Dot;
            styleArray2[3] = DashStyle.DashDot;
            styleArray2[4] = DashStyle.DashDotDot;
            return styleArray2[(int) this.Style];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void g8wIcgbKhZU(FRPaintEventArgs  , float  , float  , float  , float  , bool  , bool  , bool  )
        {
            Graphics graphics =  .Graphics;
            int num = (int) Math.Round((double) (this.Width *  .ScaleX));
            if (num <= 0)
            {
                num = 1;
            }
            using (Pen pen = new Pen(this.Color, (float) num))
            {
                pen.DashStyle = this.fXuIcon9ktr();
                pen.StartCap = LineCap.Square;
                pen.EndCap = LineCap.Square;
                if (pen.DashStyle != DashStyle.Solid)
                {
                    float num2 = 0f;
                    float[] dashPattern = pen.DashPattern;
                    int index = 0;
                    while (true)
                    {
                        if (index >= dashPattern.Length)
                        {
                            pen.DashOffset = (  !=  ) ? ((  - (((int) (  / num2)) * num2)) / pen.Width) : ((  - (((int) (  / num2)) * num2)) / pen.Width);
                            break;
                        }
                        float num3 = dashPattern[index];
                        num2 += num3 * pen.Width;
                        index++;
                    }
                }
                if (this.Style != LineStyle.Double)
                {
                    graphics.DrawLine(pen,  ,  ,  ,  );
                }
                else
                {
                    float num4 =   ? pen.Width : 0f;
                    float num5 =   ? pen.Width : 0f;
                    float num6 = -num4;
                    float num7 = -num5;
                    if ( )
                    {
                        num4 = -num4;
                        num5 = -num5;
                        num6 = -num6;
                        num7 = -num7;
                    }
                    if (  ==  )
                    {
                        graphics.DrawLine(pen, (float) (  - pen.Width), (float) (  + num4), (float) (  - pen.Width), (float) (  - num5));
                        graphics.DrawLine(pen, (float) (  + pen.Width), (float) (  + num6), (float) (  + pen.Width), (float) (  - num7));
                    }
                    else
                    {
                        graphics.DrawLine(pen, (float) (  + num4), (float) (  - pen.Width), (float) (  - num5), (float) (  - pen.Width));
                        graphics.DrawLine(pen, (float) (  + num6), (float) (  + pen.Width), (float) (  - num7), (float) (  + pen.Width));
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            (this.Color.GetHashCode() ^ this.Style.GetHashCode()) ^ this.Width.GetHashCode();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ISsIcVFahZj(FRWriter  , string  , BorderLine  )
        {
            if (this.Color !=  .Color)
            {
                 .WriteValue(  + ".Color", this.Color);
            }
            if (this.Style !=  .Style)
            {
                 .WriteValue(  + ".Style", this.Style);
            }
            if (this.Width !=  .Width)
            {
                 .WriteFloat(  + ".Width", this.Width);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void jM9IcII3Tyw(BorderLine  )
        {
            this.Color =  .Color;
            this.Style =  .Style;
            this.Width =  .Width;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool jSjIcZBFWkN() => 
            (this.Width != 1f) || ((this.Style != LineStyle.Solid) || (this.Color != System.Drawing.Color.Black));

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal BorderLine NE2Ic2XwSjM()
        {
            BorderLine line = new BorderLine();
            line.jM9IcII3Tyw(this);
            return line;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool xDeIrzCbcqf() => 
            this.Color != System.Drawing.Color.Black;

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RMJIcYeWSP0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RMJIcYeWSP0 = value;
        }

        [Editor(typeof(L1dnO5fat8e1TDBZNDP), typeof(UITypeEditor)), DefaultValue(0)]
        public LineStyle Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.h4nIcA1rwys;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.h4nIcA1rwys = value;
        }

        [DefaultValue((float) 1f)]
        public float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dE6Icltdwio;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dE6Icltdwio = value;
        }
    }
}

