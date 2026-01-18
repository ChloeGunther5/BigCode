namespace FastReport.Gauge
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    [ToolboxItem(false)]
    public class ScaleTicks : Component
    {
        private float TRHI0bQwY68;
        private int qOuI0wqv4DB;
        private System.Drawing.Color WhWI0h5HQRf;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ScaleTicks()
        {
            this.TRHI0bQwY68 = 8f;
            this.qOuI0wqv4DB = 1;
            this.WhWI0h5HQRf = System.Drawing.Color.Black;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ScaleTicks(float length, int width, System.Drawing.Color color)
        {
            this.TRHI0bQwY68 = length;
            this.qOuI0wqv4DB = width;
            this.WhWI0h5HQRf = color;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Assign(ScaleTicks src)
        {
            this.Length = src.Length;
            this.Width = src.Width;
            this.Color = src.Color;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Serialize(FRWriter writer, string prefix, ScaleTicks diff)
        {
            if (this.Length != diff.Length)
            {
                writer.WriteFloat(prefix + ".Length", this.Length);
            }
            if (this.Width != diff.Width)
            {
                writer.WriteInt(prefix + ".Width", this.Width);
            }
            if (this.Color != diff.Color)
            {
                writer.WriteValue(prefix + ".Color", this.Color);
            }
        }

        [Browsable(false)]
        public float Length
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TRHI0bQwY68;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TRHI0bQwY68 = value;
        }

        [Browsable(true)]
        public int Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.qOuI0wqv4DB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.qOuI0wqv4DB = value;
        }

        [Browsable(true)]
        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WhWI0h5HQRf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WhWI0h5HQRf = value;
        }
    }
}

