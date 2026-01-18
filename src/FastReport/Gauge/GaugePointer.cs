namespace FastReport.Gauge
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class GaugePointer : Component
    {
        private GaugeObject M7v2i9HuNwn;
        private System.Drawing.Color vcQ2iGx2YYk = System.Drawing.Color.Orange;
        private float W5h2i3L89ku = 1f;
        private System.Drawing.Color mjr2iWtF1u0 = System.Drawing.Color.Black;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GaugePointer(GaugeObject parent)
        {
            this.M7v2i9HuNwn = parent;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Assign(GaugePointer src)
        {
            this.Color = src.Color;
            this.BorderWidth = src.BorderWidth;
            this.BorderColor = src.BorderColor;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Draw(FRPaintEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Serialize(FRWriter writer, string prefix, GaugePointer diff)
        {
            if (this.Color != diff.Color)
            {
                writer.WriteValue(prefix + ".Color", this.Color);
            }
            if (this.BorderWidth != diff.BorderWidth)
            {
                writer.WriteFloat(prefix + ".BorderWidth", this.BorderWidth);
            }
            if (this.BorderColor != diff.BorderColor)
            {
                writer.WriteValue(prefix + ".BorderColor", this.BorderColor);
            }
        }

        [Browsable(false)]
        public GaugeObject Parent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.M7v2i9HuNwn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.M7v2i9HuNwn = value;
        }

        [Browsable(true)]
        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vcQ2iGx2YYk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vcQ2iGx2YYk = value;
        }

        [Browsable(false)]
        public float BorderWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.W5h2i3L89ku;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.W5h2i3L89ku = value;
        }

        [Browsable(true)]
        public System.Drawing.Color BorderColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mjr2iWtF1u0;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mjr2iWtF1u0 = value;
        }
    }
}

