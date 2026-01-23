namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.Drawing;

    internal class AreaMicroChart : MicroChartBase
    {
        private static readonly int HotPointOffset;
        private AreaMicroChartStyle _MicroChartStyle;

        static AreaMicroChart();
        public override void CreateChart(MicroChartRenderInfo info);
        private Rectangle GetHotPointBounds(Point hotPoint, MicroChartRenderInfo info);

        public AreaMicroChartStyle Style { get; set; }
    }
}

