namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential)]
    internal struct TrendInfo
    {
        public double Slope;
        public double Intercept;
        public double Start;
        public double End;
        public TrendInfo(double slope, double intercept, double start, double end);
        static TrendInfo();
    }
}

