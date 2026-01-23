namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Runtime.InteropServices;

    [Serializable, StructLayout(LayoutKind.Sequential), TypeConverter(typeof(RangeValueConverter))]
    public struct RangeValue
    {
        [DefaultValue(0)]
        public int Min;
        [DefaultValue(0)]
        public int Max;
        public RangeValue(int min, int max);
        public override string ToString();
    }
}

