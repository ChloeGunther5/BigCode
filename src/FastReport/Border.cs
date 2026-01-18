namespace FastReport
{
    using eVtLUOfF2vBGbqW0DqO;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using JJcAa1WePbVKk1dG57q;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    [Editor(typeof(BorderEditor), typeof(UITypeEditor)), TypeConverter(typeof(FRExpandableObjectConverter))]
    public class Border
    {
        private bool e38Ic7wlDZF;
        private float HjhIc4CnEvA;
        private System.Drawing.Color rTnIc1vMABe;
        private BorderLines gKBIcO77wnI;
        private BorderLine edSIcvPgYyT;
        private BorderLine JmjIcNKhmCB;
        private BorderLine e4UIcLZe8px;
        private BorderLine PEqIcTiRNwI;
        private bool u1RIcsZ63lr;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Border()
        {
            this.edSIcvPgYyT = new BorderLine();
            this.JmjIcNKhmCB = new BorderLine();
            this.e4UIcLZe8px = new BorderLine();
            this.PEqIcTiRNwI = new BorderLine();
            this.HjhIc4CnEvA = 4f;
            this.rTnIc1vMABe = System.Drawing.Color.Black;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Border(Border src)
        {
            this.gKBIcO77wnI = src.Lines;
            this.e38Ic7wlDZF = src.Shadow;
            this.rTnIc1vMABe = src.ShadowColor;
            this.HjhIc4CnEvA = src.ShadowWidth;
            this.edSIcvPgYyT = src.LeftLine.NE2Ic2XwSjM();
            this.JmjIcNKhmCB = src.TopLine.NE2Ic2XwSjM();
            this.e4UIcLZe8px = src.RightLine.NE2Ic2XwSjM();
            this.PEqIcTiRNwI = src.BottomLine.NE2Ic2XwSjM();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool A9IIckkF6Za() => 
            this.LeftLine.jSjIcZBFWkN();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Border Clone() => 
            new Border(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public unsafe void Draw(FRPaintEventArgs e, RectangleF rect)
        {
            Graphics graphics = e.Graphics;
            RectangleF* efPtr1 = &rect;
            efPtr1.X *= e.ScaleX;
            RectangleF* efPtr2 = &rect;
            efPtr2.Y *= e.ScaleY;
            RectangleF* efPtr3 = &rect;
            efPtr3.Width *= e.ScaleX;
            RectangleF* efPtr4 = &rect;
            efPtr4.Height *= e.ScaleY;
            if (this.Shadow)
            {
                float height = this.ShadowWidth * e.ScaleX;
                Brush brush = e.Cache.GetBrush(this.ShadowColor);
                graphics.FillRectangle(brush, rect.Left + height, rect.Bottom, rect.Width, height);
                graphics.FillRectangle(brush, rect.Right, rect.Top + height, height, rect.Height);
            }
            if (this.Lines != BorderLines.None)
            {
                if ((this.Lines == BorderLines.All) && (this.LeftLine.Equals(this.TopLine) && (this.LeftLine.Equals(this.RightLine) && (this.LeftLine.Equals(this.BottomLine) && (this.LeftLine.Style == LineStyle.Solid)))))
                {
                    graphics.DrawRectangle(e.Cache.GetPen(this.LeftLine.Color, (float) ((int) Math.Round((double) (this.LeftLine.Width * e.ScaleX))), this.LeftLine.fXuIcon9ktr()), rect.Left, rect.Top, rect.Width, rect.Height);
                }
                else
                {
                    if ((this.Lines & BorderLines.Left) != BorderLines.None)
                    {
                        this.LeftLine.g8wIcgbKhZU(e, rect.Left, rect.Top, rect.Left, rect.Bottom, true, (this.Lines & BorderLines.Top) != BorderLines.None, (this.Lines & BorderLines.Bottom) != BorderLines.None);
                    }
                    if ((this.Lines & BorderLines.Right) != BorderLines.None)
                    {
                        this.RightLine.g8wIcgbKhZU(e, rect.Right, rect.Top, rect.Right, rect.Bottom, false, (this.Lines & BorderLines.Top) != BorderLines.None, (this.Lines & BorderLines.Bottom) != BorderLines.None);
                    }
                    if ((this.Lines & BorderLines.Top) != BorderLines.None)
                    {
                        this.TopLine.g8wIcgbKhZU(e, rect.Left, rect.Top, rect.Right, rect.Top, true, (this.Lines & BorderLines.Left) != BorderLines.None, (this.Lines & BorderLines.Right) != BorderLines.None);
                    }
                    if ((this.Lines & BorderLines.Bottom) != BorderLines.None)
                    {
                        this.BottomLine.g8wIcgbKhZU(e, rect.Left, rect.Bottom, rect.Right, rect.Bottom, false, (this.Lines & BorderLines.Left) != BorderLines.None, (this.Lines & BorderLines.Right) != BorderLines.None);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            Border border = obj as Border;
            return ((border != null) && ((this.Lines == border.Lines) && (this.LeftLine.Equals(border.LeftLine) && (this.TopLine.Equals(border.TopLine) && (this.RightLine.Equals(border.RightLine) && (this.BottomLine.Equals(border.BottomLine) && ((this.Shadow == border.Shadow) && ((this.ShadowColor == border.ShadowColor) && (this.ShadowWidth == border.ShadowWidth)))))))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool FI7Ic5aHleC() => 
            this.RightLine.jSjIcZBFWkN();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            ((((((this.Lines.GetHashCode() ^ (this.Shadow.GetHashCode() + 0x10)) ^ this.ShadowColor.GetHashCode()) ^ (this.ShadowWidth.GetHashCode() + 0x20)) ^ (this.LeftLine.GetHashCode() << 1)) ^ (this.TopLine.GetHashCode() << 2)) ^ (this.RightLine.GetHashCode() << 3)) ^ (this.BottomLine.GetHashCode() << 4);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DashStyle hJVIciv1Moe() => 
            this.edSIcvPgYyT.fXuIcon9ktr();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool jJgIcXTKDul() => 
            this.Color != System.Drawing.Color.Black;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool KYpIcnejER2() => 
            this.BottomLine.jSjIcZBFWkN();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer, string prefix, Border c)
        {
            if (this.Shadow != c.Shadow)
            {
                writer.WriteBool(prefix + ".Shadow", this.Shadow);
            }
            if (this.ShadowWidth != c.ShadowWidth)
            {
                writer.WriteFloat(prefix + ".ShadowWidth", this.ShadowWidth);
            }
            if (this.ShadowColor != c.ShadowColor)
            {
                writer.WriteValue(prefix + ".ShadowColor", this.ShadowColor);
            }
            if (this.SimpleBorder)
            {
                this.LeftLine.ISsIcVFahZj(writer, prefix, c.LeftLine);
            }
            else
            {
                if (this.Lines != c.Lines)
                {
                    writer.WriteValue(prefix + ".Lines", this.Lines);
                }
                if (this.Lines != BorderLines.None)
                {
                    if (this.LeftLine.Equals(this.RightLine) && (this.LeftLine.Equals(this.TopLine) && (this.LeftLine.Equals(this.BottomLine) && (c.LeftLine.Equals(c.RightLine) && (c.LeftLine.Equals(c.TopLine) && c.LeftLine.Equals(c.BottomLine))))))
                    {
                        this.LeftLine.ISsIcVFahZj(writer, prefix, c.LeftLine);
                    }
                    else
                    {
                        this.LeftLine.ISsIcVFahZj(writer, prefix + ".LeftLine", c.LeftLine);
                        this.TopLine.ISsIcVFahZj(writer, prefix + ".TopLine", c.TopLine);
                        this.RightLine.ISsIcVFahZj(writer, prefix + ".RightLine", c.RightLine);
                        this.BottomLine.ISsIcVFahZj(writer, prefix + ".BottomLine", c.BottomLine);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool u45IcM5IhLv() => 
            this.ShadowColor != System.Drawing.Color.Black;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool W24Ic8dqxxw() => 
            this.TopLine.jSjIcZBFWkN();

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.edSIcvPgYyT.Color;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.edSIcvPgYyT.Color = value;
                this.e4UIcLZe8px.Color = value;
                this.JmjIcNKhmCB.Color = value;
                this.PEqIcTiRNwI.Color = value;
            }
        }

        [DefaultValue(false)]
        public bool Shadow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.e38Ic7wlDZF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.e38Ic7wlDZF = value;
        }

        [DefaultValue((float) 4f)]
        public float ShadowWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HjhIc4CnEvA;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HjhIc4CnEvA = value;
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public System.Drawing.Color ShadowColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rTnIc1vMABe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.rTnIc1vMABe = value;
        }

        [DefaultValue(0), Editor(typeof(L1dnO5fat8e1TDBZNDP), typeof(UITypeEditor))]
        public LineStyle Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.edSIcvPgYyT.Style;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.edSIcvPgYyT.Style = value;
                this.e4UIcLZe8px.Style = value;
                this.JmjIcNKhmCB.Style = value;
                this.PEqIcTiRNwI.Style = value;
            }
        }

        [Editor(typeof(ggAyFgWvcHBAiAHAWxx), typeof(UITypeEditor)), DefaultValue(0)]
        public BorderLines Lines
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gKBIcO77wnI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gKBIcO77wnI = value;
        }

        [DefaultValue((float) 1f)]
        public float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.edSIcvPgYyT.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.edSIcvPgYyT.Width = value;
                this.e4UIcLZe8px.Width = value;
                this.JmjIcNKhmCB.Width = value;
                this.PEqIcTiRNwI.Width = value;
            }
        }

        public BorderLine LeftLine
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.edSIcvPgYyT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.edSIcvPgYyT = value;
        }

        public BorderLine TopLine
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JmjIcNKhmCB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JmjIcNKhmCB = value;
        }

        public BorderLine RightLine
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.e4UIcLZe8px;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.e4UIcLZe8px = value;
        }

        public BorderLine BottomLine
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.PEqIcTiRNwI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.PEqIcTiRNwI = value;
        }

        [Browsable(false)]
        public bool SimpleBorder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.u1RIcsZ63lr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.u1RIcsZ63lr = value;
        }
    }
}

