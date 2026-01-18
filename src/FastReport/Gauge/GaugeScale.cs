namespace FastReport.Gauge
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class GaugeScale : Component
    {
        private GaugeObject OPX2roJyZqO;
        private System.Drawing.Font uUZ2rp3f27f;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GaugeScale(GaugeObject parent)
        {
            this.OPX2roJyZqO = parent;
            this.uUZ2rp3f27f = new System.Drawing.Font("Arial", 8f);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Assign(GaugeScale src)
        {
            this.Font = src.Font;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Draw(FRPaintEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Serialize(FRWriter writer, string prefix, GaugeScale diff)
        {
            if (!this.Font.Equals(diff.Font))
            {
                writer.WriteValue(prefix + ".Font", this.Font);
            }
        }

        [Browsable(false)]
        public GaugeObject Parent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OPX2roJyZqO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OPX2roJyZqO = value;
        }

        [Browsable(true)]
        public System.Drawing.Font Font
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uUZ2rp3f27f;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uUZ2rp3f27f = value;
        }
    }
}

