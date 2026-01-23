namespace FastReport.DevComponents.DotNetBar.Metro.Helpers
{
    using System;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential)]
    internal struct HSVColor
    {
        public double Hue;
        public double Saturation;
        public double Value;
        public HSVColor(double hue, double saturation, double value);
        public override string ToString();
    }
}

