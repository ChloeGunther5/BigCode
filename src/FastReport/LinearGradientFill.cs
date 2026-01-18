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

    public class LinearGradientFill : FillBase
    {
        private Color tsT2OWsJaO0;
        private Color sjZ2Oecc3MR;
        private int R9t2ObeoU93;
        private float Omt2OwEOdSB;
        private float z7R2OhYF32Y;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LinearGradientFill() : this(Color.Black, Color.White, 0, 100f, 100f)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LinearGradientFill(Color startColor, Color endColor) : this(startColor, endColor, 0)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LinearGradientFill(Color startColor, Color endColor, int angle) : this(startColor, endColor, angle, 0f, 100f)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LinearGradientFill(Color startColor, Color endColor, int angle, float focus, float contrast)
        {
            this.StartColor = startColor;
            this.EndColor = endColor;
            this.Angle = angle;
            this.Focus = focus;
            this.Contrast = contrast;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FillBase Clone() => 
            new LinearGradientFill(this.StartColor, this.EndColor, this.Angle, this.Focus, this.Contrast);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Brush CreateBrush(RectangleF rect)
        {
            rect.Inflate(1f, 1f);
            LinearGradientBrush brush = new LinearGradientBrush(rect, this.StartColor, this.EndColor, (float) this.Angle);
            brush.SetSigmaBellShape(this.Focus, this.Contrast);
            return brush;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj)
        {
            LinearGradientFill fill = obj as LinearGradientFill;
            return ((fill != null) && ((this.StartColor == fill.StartColor) && ((this.EndColor == fill.EndColor) && ((this.Angle == fill.Angle) && (!base.tTS2O9EaCnW(this.Focus, fill.Focus) && !base.tTS2O9EaCnW(this.Contrast, fill.Contrast))))));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            (((this.StartColor.GetHashCode() ^ (this.EndColor.GetHashCode() << 1)) ^ ((this.Angle.GetHashCode() + 1) << 2)) ^ ((this.Focus.GetHashCode() + 1) << 10)) ^ ((this.Contrast.GetHashCode() + 1) << 20);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer, string prefix, FillBase fill)
        {
            base.Serialize(writer, prefix, fill);
            LinearGradientFill fill2 = fill as LinearGradientFill;
            if ((fill2 == null) || (fill2.StartColor != this.StartColor))
            {
                writer.WriteValue(prefix + ".StartColor", this.StartColor);
            }
            if ((fill2 == null) || (fill2.EndColor != this.EndColor))
            {
                writer.WriteValue(prefix + ".EndColor", this.EndColor);
            }
            if ((fill2 == null) || (fill2.Angle != this.Angle))
            {
                writer.WriteInt(prefix + ".Angle", this.Angle);
            }
            if ((fill2 == null) || base.tTS2O9EaCnW(fill2.Focus, this.Focus))
            {
                writer.WriteFloat(prefix + ".Focus", this.Focus);
            }
            if ((fill2 == null) || base.tTS2O9EaCnW(fill2.Contrast, this.Contrast))
            {
                writer.WriteFloat(prefix + ".Contrast", this.Contrast);
            }
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color StartColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tsT2OWsJaO0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tsT2OWsJaO0 = value;
        }

        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color EndColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sjZ2Oecc3MR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sjZ2Oecc3MR = value;
        }

        [Editor(typeof(AngleEditor), typeof(UITypeEditor))]
        public int Angle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.R9t2ObeoU93;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.R9t2ObeoU93 = value % 360;
        }

        public float Focus
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Omt2OwEOdSB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value < 0f)
                {
                    value = 0f;
                }
                if (value > 1f)
                {
                    value = 1f;
                }
                this.Omt2OwEOdSB = value;
            }
        }

        public float Contrast
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.z7R2OhYF32Y;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value < 0f)
                {
                    value = 0f;
                }
                if (value > 1f)
                {
                    value = 1f;
                }
                this.z7R2OhYF32Y = value;
            }
        }
    }
}

