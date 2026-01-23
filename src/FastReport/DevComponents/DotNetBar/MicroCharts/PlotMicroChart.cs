namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.Drawing;

    internal class PlotMicroChart : MicroChartBase
    {
        private static readonly int HotPointOffset;
        private PlotMicroChartStyle _Style;

        static PlotMicroChart();
        public override void CreateChart(MicroChartRenderInfo info);
        private Rectangle GetHotPointBounds(Point hotPoint, MicroChartRenderInfo info);

        public PlotMicroChartStyle Style { get; set; }
    }
}

