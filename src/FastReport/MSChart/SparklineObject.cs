namespace FastReport.MSChart
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.DataVisualization.Charting;

    public class SparklineObject : MSChartObject
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SizeF GetPreferredSize() => 
            (!(base.Page is ReportPage) || !(base.Page as ReportPage).IsImperialUnitsUsed) ? new SizeF(Units.Millimeters * 25f, Units.Millimeters * 5f) : new SizeF(Units.Inches * 1f, Units.Inches * 0.2f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int flags)
        {
            base.AddSeries(SeriesChartType.FastLine).yMb0HBsTjD();
            base.Chart.BorderSkin.SkinStyle = BorderSkinStyle.None;
            base.Chart.BorderlineDashStyle = ChartDashStyle.NotSet;
            base.Chart.ChartAreas[0].AxisX.Enabled = AxisEnabled.False;
            base.Chart.ChartAreas[0].AxisY.Enabled = AxisEnabled.False;
            base.Chart.Legends[0].Enabled = false;
        }
    }
}

