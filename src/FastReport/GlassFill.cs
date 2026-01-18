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

    public class GlassFill : FillBase
    {
        private System.Drawing.Color uO82O0oIyb6;
        private float HSa2OPvqZNh;
        private bool ou42OHPTiqW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GlassFill() : this(System.Drawing.Color.White, 0.2f, true)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GlassFill(System.Drawing.Color color, float blend, bool hatch)
        {
            this.Color = color;
            this.Blend = blend;
            this.Hatch = hatch;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FillBase Clone() => 
            new GlassFill(this.Color, this.Blend, this.Hatch);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Brush CreateBrush(RectangleF rect) => 
            new SolidBrush(this.Color);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e, RectangleF rect)
        {
            rect = new RectangleF(rect.Left * e.ScaleX, rect.Top * e.ScaleY, rect.Width * e.ScaleX, rect.Height * e.ScaleY);
            using (SolidBrush brush = new SolidBrush(this.Color))
            {
                e.Graphics.FillRectangle(brush, rect.Left, rect.Top, rect.Width, rect.Height);
            }
            if (this.Hatch)
            {
                using (HatchBrush brush2 = new HatchBrush(HatchStyle.DarkUpwardDiagonal, System.Drawing.Color.FromArgb(40, System.Drawing.Color.White), System.Drawing.Color.Transparent))
                {
                    e.Graphics.FillRectangle(brush2, rect.Left, rect.Top, rect.Width, rect.Height);
                }
            }
            using (SolidBrush brush3 = new SolidBrush(System.Drawing.Color.FromArgb((int) (this.Blend * 255f), System.Drawing.Color.White)))
            {
                e.Graphics.FillRectangle(brush3, rect.Left, rect.Top, rect.Width, rect.Height / 2f);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            GlassFill fill = obj as GlassFill;
            return ((fill != null) && ((this.Color == fill.Color) && ((this.Blend == fill.Blend) && (this.Hatch == fill.Hatch))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            (this.Color.GetHashCode() ^ (this.Blend.GetHashCode() + 1)) ^ ((this.Hatch.GetHashCode() + 1) << 2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer, string prefix, FillBase fill)
        {
            base.Serialize(writer, prefix, fill);
            GlassFill fill2 = fill as GlassFill;
            if ((fill2 == null) || (fill2.Color != this.Color))
            {
                writer.WriteValue(prefix + ".Color", this.Color);
            }
            if ((fill2 == null) || (fill2.Blend != this.Blend))
            {
                writer.WriteFloat(prefix + ".Blend", this.Blend);
            }
            if ((fill2 == null) || (fill2.Hatch != this.Hatch))
            {
                writer.WriteBool(prefix + ".Hatch", this.Hatch);
            }
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uO82O0oIyb6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uO82O0oIyb6 = value;
        }

        [DefaultValue((float) 0.2f)]
        public float Blend
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HSa2OPvqZNh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HSa2OPvqZNh = (value < 0f) ? 0f : ((value > 1f) ? 1f : value);
        }

        [DefaultValue(true)]
        public bool Hatch
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ou42OHPTiqW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ou42OHPTiqW = value;
        }
    }
}

