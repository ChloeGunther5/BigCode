namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.Drawing;

    internal class HundredPctBar : MicroChartBase
    {
        private HundredPctMicroChartStyle _Style;
        private static readonly int HotPointOffset;

        static HundredPctBar();
        public override void CreateChart(MicroChartRenderInfo info);
        private Rectangle GetHotPointBounds(Rectangle barBounds);

        public virtual HundredPctMicroChartStyle Style { get; set; }
    }
}

