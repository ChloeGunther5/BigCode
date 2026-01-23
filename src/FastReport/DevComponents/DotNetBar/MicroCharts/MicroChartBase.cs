namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.Drawing;

    internal abstract class MicroChartBase
    {
        internal const int PointRadius = 3;

        protected MicroChartBase()
        {
        }

        public abstract void CreateChart(MicroChartRenderInfo info);
        protected virtual Point[] GetChartPointBounds(Point p) => 
            new Point[] { new Point(p.X, p.Y - 3), new Point(p.X - 3, p.Y), new Point(p.X, p.Y + 3), new Point(p.X + 3, p.Y), new Point(p.X, p.Y - 3) };
    }
}

