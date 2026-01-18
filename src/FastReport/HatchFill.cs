namespace FastReport
{
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    public class HatchFill : FillBase
    {
        private Color dIQ2OK6vUIU;
        private Color vY02OaWvIhQ;
        private HatchStyle tp92Omg98ts;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HatchFill() : this(Color.Black, Color.White, HatchStyle.BackwardDiagonal)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HatchFill(Color foreColor, Color backColor, HatchStyle style)
        {
            this.ForeColor = foreColor;
            this.BackColor = backColor;
            this.Style = style;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FillBase Clone() => 
            new HatchFill(this.ForeColor, this.BackColor, this.Style);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Brush CreateBrush(RectangleF rect) => 
            new HatchBrush(this.Style, this.ForeColor, this.BackColor);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            HatchFill fill = obj as HatchFill;
            return ((fill != null) && ((this.ForeColor == fill.ForeColor) && ((this.BackColor == fill.BackColor) && (this.Style == fill.Style))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            (this.ForeColor.GetHashCode() ^ (this.BackColor.GetHashCode() << 1)) ^ ((((HatchStyle) this.Style).GetHashCode() + 1) << 2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer, string prefix, FillBase fill)
        {
            base.Serialize(writer, prefix, fill);
            HatchFill fill2 = fill as HatchFill;
            if ((fill2 == null) || (fill2.ForeColor != this.ForeColor))
            {
                writer.WriteValue(prefix + ".ForeColor", this.ForeColor);
            }
            if ((fill2 == null) || (fill2.BackColor != this.BackColor))
            {
                writer.WriteValue(prefix + ".BackColor", this.BackColor);
            }
            if ((fill2 == null) || (fill2.Style != this.Style))
            {
                writer.WriteValue(prefix + ".Style", this.Style);
            }
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color ForeColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dIQ2OK6vUIU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dIQ2OK6vUIU = value;
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color BackColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vY02OaWvIhQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vY02OaWvIhQ = value;
        }

        public HatchStyle Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tp92Omg98ts;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tp92Omg98ts = value;
        }
    }
}

