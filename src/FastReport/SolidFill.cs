namespace FastReport
{
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;

    public class SolidFill : FillBase
    {
        private System.Drawing.Color aLb2O3rpALQ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SolidFill() : this(System.Drawing.Color.Transparent)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SolidFill(System.Drawing.Color color)
        {
            this.Color = color;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FillBase Clone() => 
            new SolidFill(this.Color);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Brush CreateBrush(RectangleF rect) => 
            new SolidBrush(this.Color);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e, RectangleF rect)
        {
            if (this.Color != System.Drawing.Color.Transparent)
            {
                Brush brush = e.Cache.GetBrush(this.Color);
                e.Graphics.FillRectangle(brush, (float) (rect.Left * e.ScaleX), (float) (rect.Top * e.ScaleY), (float) (rect.Width * e.ScaleX), (float) (rect.Height * e.ScaleY));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            SolidFill fill = obj as SolidFill;
            return ((fill != null) && (this.Color == fill.Color));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            this.Color.GetHashCode();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer, string prefix, FillBase fill)
        {
            base.Serialize(writer, prefix, fill);
            SolidFill fill2 = fill as SolidFill;
            if ((fill2 == null) || (fill2.Color != this.Color))
            {
                writer.WriteValue(prefix + ".Color", this.Color);
            }
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aLb2O3rpALQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aLb2O3rpALQ = value;
        }
    }
}

