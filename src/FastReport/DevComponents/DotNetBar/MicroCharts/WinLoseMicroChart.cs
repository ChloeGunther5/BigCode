namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    internal class WinLoseMicroChart : BarBaseMicroChart
    {
        public override void CreateChart(MicroChartRenderInfo info)
        {
            Graphics graphics = info.Graphics;
            int chartHeight = info.ChartHeight;
            int chartWidth = info.ChartWidth;
            BarMicroChartStyle style = this.Style;
            int width = Math.Max(style.MinBarSize, chartWidth / Math.Max(1, info.DataPoints.Count - 1));
            int num4 = Math.Max(1, (info.DataPoints.Count * width) / chartWidth);
            int x = 0;
            double zeroLineValue = style.ZeroLineValue;
            MicroChartHotPoint[] pointArray = new MicroChartHotPoint[(int) Math.Ceiling((double) (((double) info.DataPoints.Count) / ((double) num4)))];
            int index = 0;
            int num8 = chartHeight / 2;
            SmoothingMode smoothingMode = graphics.SmoothingMode;
            graphics.SmoothingMode = SmoothingMode.Default;
            using (SolidBrush brush = new SolidBrush(style.PositiveBarColor))
            {
                using (SolidBrush brush2 = new SolidBrush(style.NegativeBarColor))
                {
                    for (int i = 0; i < info.DataPoints.Count; i += num4)
                    {
                        double num10 = info.DataPoints[i];
                        if (num10 > style.ZeroLineValue)
                        {
                            Rectangle rect = new Rectangle(x, 0, width, Math.Max(1, num8));
                            if ((num10 != info.DataPointMaxValue) || style.HighPointBarColor.IsEmpty)
                            {
                                graphics.FillRectangle(brush, rect);
                            }
                            else
                            {
                                using (SolidBrush brush3 = new SolidBrush(style.HighPointBarColor))
                                {
                                    graphics.FillRectangle(brush3, rect);
                                }
                            }
                            pointArray[index] = new MicroChartHotPoint(this.GetHotPointBounds(rect, true), new Rectangle(rect.X, 0, rect.Width, chartHeight), style.PositiveBarColor, num10, index);
                        }
                        else
                        {
                            Rectangle rect = new Rectangle(x, num8, width, Math.Max(1, chartHeight - num8));
                            if ((num10 != info.DataPointMinValue) || style.LowPointBarColor.IsEmpty)
                            {
                                graphics.FillRectangle(brush2, rect);
                            }
                            else
                            {
                                using (SolidBrush brush4 = new SolidBrush(style.LowPointBarColor))
                                {
                                    graphics.FillRectangle(brush4, rect);
                                }
                            }
                            pointArray[index] = new MicroChartHotPoint(this.GetHotPointBounds(rect, false), new Rectangle(rect.X, 0, rect.Width, chartHeight), style.NegativeBarColor, num10, index);
                        }
                        index++;
                        x += width;
                    }
                }
            }
            graphics.SmoothingMode = smoothingMode;
            info.MicroChartHotPoints = pointArray;
        }
    }
}

