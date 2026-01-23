namespace FastReport.DevComponents.DotNetBar.Metro
{
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential), TypeConverter(typeof(ThicknessConverter))]
    public struct Thickness : IEquatable<Thickness>
    {
        private const string StringValueSeparator = ",";
        private double _Left;
        private double _Top;
        private double _Right;
        private double _Bottom;
        public Thickness(double uniformThickness);
        public Thickness(double left, double top, double right, double bottom);
        public override bool Equals(object obj);
        public bool Equals(Thickness thickness);
        public override int GetHashCode();
        public override string ToString();
        internal string ToString(CultureInfo cultureInfo);
        [Browsable(false)]
        public bool IsZero { get; }
        [Browsable(false)]
        public bool IsUniform { get; }
        internal bool IsValid(bool allowNegative, bool allowNaN, bool allowPositiveInfinity, bool allowNegativeInfinity);
        internal bool IsClose(Thickness thickness);
        internal static bool AreClose(Thickness thickness1, Thickness thickness2);
        public static bool operator ==(Thickness t1, Thickness t2);
        public static bool operator !=(Thickness t1, Thickness t2);
        public double Left { get; set; }
        public double Top { get; set; }
        public double Right { get; set; }
        public double Bottom { get; set; }
        [Browsable(false)]
        public double Horizontal { get; }
        [Browsable(false)]
        public double Vertical { get; }
    }
}

