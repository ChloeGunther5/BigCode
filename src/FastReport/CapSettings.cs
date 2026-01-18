namespace FastReport
{
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class CapSettings
    {
        private float MqcgSv0xWEc;
        private float xWdgSNTPvwr;
        private CapStyle yrZgSLEOnFL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CapSettings();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(CapSettings source);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public CapSettings Clone();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CustomLineCap ppCgS1hXgKb();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(string prefix, FRWriter writer, CapSettings diff);

        [DefaultValue((float) 8f)]
        public float Width { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue((float) 8f)]
        public float Height { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(0)]
        public CapStyle Style { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }
    }
}

