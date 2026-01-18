namespace FastReport
{
    using FastReport.Utils;
    using MIAQvEPsfZTSuxWvrE8;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(uYvSrh6zmikVKLZqXJ9))]
    public abstract class FillBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected FillBase()
        {
        }

        public abstract FillBase Clone();
        public abstract Brush CreateBrush(RectangleF rect);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Draw(FRPaintEventArgs e, RectangleF rect)
        {
            rect = new RectangleF(rect.Left * e.ScaleX, rect.Top * e.ScaleY, rect.Width * e.ScaleX, rect.Height * e.ScaleY);
            using (Brush brush = this.CreateBrush(rect))
            {
                e.Graphics.FillRectangle(brush, rect.Left, rect.Top, rect.Width, rect.Height);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Serialize(FRWriter writer, string prefix, FillBase fill)
        {
            if (fill.GetType() != base.GetType())
            {
                writer.WriteStr(prefix, this.Name);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool tTS2O9EaCnW(float  , float  ) => 
            Math.Abs((float) (  -  )) > 0.0001;

        internal string Name =>
            base.GetType().Name.Replace("Fill", "");
    }
}

