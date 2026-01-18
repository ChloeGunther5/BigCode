namespace FastReport.MSChart
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class SeriesCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SeriesCollection(Base owner) : base(owner)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void FinishData()
        {
            foreach (MSChartSeries series in this)
            {
                series.Grh0PL1it7();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ProcessData()
        {
            foreach (MSChartSeries series in this)
            {
                series.GJg004Ky4A();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ResetData()
        {
            foreach (MSChartSeries series in this)
            {
                series.ClearValues();
            }
        }

        public MSChartSeries this[int index] =>
            base.List[index] as MSChartSeries;
    }
}

