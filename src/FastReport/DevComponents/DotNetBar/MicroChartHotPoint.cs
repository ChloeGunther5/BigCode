namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Runtime.InteropServices;

    [StructLayout(LayoutKind.Sequential)]
    internal struct MicroChartHotPoint
    {
        public Rectangle HotPointBounds;
        public Rectangle ChartSliceBounds;
        public System.Drawing.Color Color;
        public double Value;
        public static readonly MicroChartHotPoint Empty;
        public int DataPointIndex;
        public double StartAngle;
        public double SweepAngle;
        public bool IsEmpty { get; }
        public MicroChartHotPoint(Rectangle hotPoint, System.Drawing.Color hotPointColor, double value, int dataPointIndex);
        public MicroChartHotPoint(Rectangle hotPointBounds, Rectangle chartSliceBounds, System.Drawing.Color color, double value, int dataPointIndex);
        public MicroChartHotPoint(Rectangle bounds, System.Drawing.Color color, double value, double startAngle, double sweepAngle, int dataPointIndex);
        static MicroChartHotPoint();
    }
}

