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

    public class PathGradientFill : FillBase
    {
        private Color U6u2OF2K5Fs;
        private Color ISb2ODYcuUr;
        private PathGradientStyle VIa2Oqks2AE;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PathGradientFill() : this(Color.Black, Color.White, PathGradientStyle.Elliptic)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PathGradientFill(Color centerColor, Color edgeColor, PathGradientStyle style)
        {
            this.CenterColor = centerColor;
            this.EdgeColor = edgeColor;
            this.Style = style;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FillBase Clone() => 
            new PathGradientFill(this.CenterColor, this.EdgeColor, this.Style);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Brush CreateBrush(RectangleF rect)
        {
            GraphicsPath path = new GraphicsPath();
            if (this.Style == PathGradientStyle.Rectangular)
            {
                path.AddRectangle(rect);
            }
            else
            {
                float num = (((float) Math.Sqrt((double) ((rect.Width * rect.Width) + (rect.Height * rect.Height)))) / 2f) + 1f;
                PointF tf = new PointF((rect.Left + (rect.Width / 2f)) - 1f, (rect.Top + (rect.Height / 2f)) - 1f);
                RectangleF ef = new RectangleF(tf.X - num, tf.Y - num, num * 2f, num * 2f);
                path.AddEllipse(ef);
            }
            PathGradientBrush brush = new PathGradientBrush(path);
            path.Dispose();
            brush.CenterColor = this.CenterColor;
            brush.SurroundColors = new Color[] { this.EdgeColor };
            return brush;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            PathGradientFill fill = obj as PathGradientFill;
            return ((fill != null) && ((this.CenterColor == fill.CenterColor) && ((this.EdgeColor == fill.EdgeColor) && (this.Style == fill.Style))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            (this.CenterColor.GetHashCode() ^ (this.EdgeColor.GetHashCode() << 1)) ^ ((((PathGradientStyle) this.Style).GetHashCode() + 1) << 2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer, string prefix, FillBase fill)
        {
            base.Serialize(writer, prefix, fill);
            PathGradientFill fill2 = fill as PathGradientFill;
            if ((fill2 == null) || (fill2.CenterColor != this.CenterColor))
            {
                writer.WriteValue(prefix + ".CenterColor", this.CenterColor);
            }
            if ((fill2 == null) || (fill2.EdgeColor != this.EdgeColor))
            {
                writer.WriteValue(prefix + ".EdgeColor", this.EdgeColor);
            }
            if ((fill2 == null) || (fill2.Style != this.Style))
            {
                writer.WriteValue(prefix + ".Style", this.Style);
            }
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color CenterColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.U6u2OF2K5Fs;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.U6u2OF2K5Fs = value;
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color EdgeColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ISb2ODYcuUr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ISb2ODYcuUr = value;
        }

        public PathGradientStyle Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VIa2Oqks2AE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VIa2Oqks2AE = value;
        }
    }
}

