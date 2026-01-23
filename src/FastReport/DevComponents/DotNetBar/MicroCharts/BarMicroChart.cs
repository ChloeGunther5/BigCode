namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.Drawing;

    internal class BarMicroChart : BarBaseMicroChart
    {
        public override void CreateChart(MicroChartRenderInfo info);
        protected override Rectangle GetHotPointBounds(Rectangle barBounds, bool isPositiveValue);
    }
}

