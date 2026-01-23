namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    internal class PieMicroChart : MicroChartBase
    {
        private PieMicroChartStyle _Style;

        public override void CreateChart(MicroChartRenderInfo info)
        {
            int num = Math.Min(info.ChartHeight, info.ChartWidth) - 1;
            int num2 = (info.ChartWidth - num) / 2;
            int num3 = (info.ChartHeight - num) / 2;
            int num4 = Math.Max(1, (info.DataPoints.Count * 15) / 360);
            PieMicroChartStyle style = this.Style;
            Graphics graphics = info.Graphics;
            double sum = info.Sum;
            if (num4 > 1)
            {
                sum = 0.0;
                for (int i = 0; i < info.DataPoints.Count; i += num4)
                {
                    sum += Math.Abs(info.DataPoints[i]);
                }
            }
            float startAngle = 0f;
            int count = this._Style.SliceColors.Count;
            int num9 = 0;
            MicroChartHotPoint[] pointArray = new MicroChartHotPoint[(int) Math.Ceiling((double) (((double) info.DataPoints.Count) / ((double) num4)))];
            int index = 0;
            using (Pen pen = new Pen(this._Style.SliceOutlineColor, 1f))
            {
                for (int i = 0; i < info.DataPoints.Count; i += num4)
                {
                    double num13 = Math.Abs(info.DataPoints[i]);
                    float sweepAngle = (float) Math.Max(1.0, Math.Round((double) ((float) (360.0 * (num13 / sum)))));
                    using (SolidBrush brush = new SolidBrush(this._Style.SliceColors[num9]))
                    {
                        graphics.FillPie(brush, (float) num2, (float) num3, (float) num, (float) num, startAngle, sweepAngle);
                    }
                    graphics.DrawPie(pen, (float) num2, (float) num3, (float) num, (float) num, startAngle, sweepAngle);
                    Rectangle bounds = new Rectangle(num2 + ((num / 2) + ((int) ((num / 3) * Math.Cos(((startAngle + (sweepAngle / 2f)) * 3.1415926535897931) / 180.0)))), num3 + ((num / 2) + ((int) ((num / 3) * Math.Sin(((startAngle + (sweepAngle / 2f)) * 3.1415926535897931) / 180.0)))), 1, 1);
                    bounds.Inflate(4, 4);
                    pointArray[index] = new MicroChartHotPoint(bounds, this._Style.SliceColors[num9], num13, (double) startAngle, (double) sweepAngle, i);
                    index++;
                    startAngle += sweepAngle;
                    if ((num9 + 1) >= count)
                    {
                        num9 = 0;
                    }
                }
            }
            info.MicroChartHotPoints = pointArray;
        }

        public virtual PieMicroChartStyle Style
        {
            get => 
                this._Style;
            set => 
                this._Style = value;
        }
    }
}

