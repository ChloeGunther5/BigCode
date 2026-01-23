namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Collections.Generic;
    using System.Drawing;

    internal class MicroChartRenderInfo
    {
        public List<double> DataPoints;
        public MicroChartHotPoint[] MicroChartHotPoints;
        public System.Drawing.Graphics Graphics;
        public int ChartWidth;
        public int ChartHeight;
        public double DataPointMaxValue;
        public double DataPointMinValue;
        public double Sum;
        public FastReport.DevComponents.DotNetBar.MicroCharts.TrendInfo TrendInfo;

        public MicroChartRenderInfo(List<double> dataPoints, System.Drawing.Graphics graphics, int chartWidth, int chartHeight, double dataMax, double dataMin);
        private void UpdateChartStats();
    }
}

