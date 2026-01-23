namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    internal class LineMicroChart : MicroChartBase
    {
        private static readonly int HotPointOffset = 4;
        private LineMicroChartStyle _MicroChartStyle;

        public override void CreateChart(MicroChartRenderInfo info)
        {
            double num8;
            Graphics graphics = info.Graphics;
            int height = info.ChartHeight - 6;
            int num2 = info.ChartWidth - 6;
            int width = Math.Max(2, num2 / Math.Max(1, info.DataPoints.Count - 1));
            int num4 = Math.Max(1, (info.DataPoints.Count * width) / num2);
            if (info.DataPoints.Count <= 2)
            {
                num4 = 1;
            }
            int x = 3;
            double dataPointMinValue = info.DataPointMinValue;
            double dataPointMaxValue = info.DataPointMaxValue;
            if (this._MicroChartStyle.DrawZeroLine && (dataPointMinValue > this._MicroChartStyle.ZeroLineValue))
            {
                dataPointMinValue = this._MicroChartStyle.ZeroLineValue;
            }
            if (this._MicroChartStyle.DrawControlLine1)
            {
                if (dataPointMinValue > this._MicroChartStyle.ControlLine1StartValue)
                {
                    dataPointMinValue = this._MicroChartStyle.ControlLine1StartValue;
                }
                if (dataPointMinValue > this._MicroChartStyle.ControlLine1EndValue)
                {
                    dataPointMinValue = this._MicroChartStyle.ControlLine1EndValue;
                }
                if (dataPointMaxValue < this._MicroChartStyle.ControlLine1StartValue)
                {
                    dataPointMaxValue = this._MicroChartStyle.ControlLine1StartValue;
                }
                if (dataPointMaxValue < this._MicroChartStyle.ControlLine1EndValue)
                {
                    dataPointMaxValue = this._MicroChartStyle.ControlLine1EndValue;
                }
            }
            if (this._MicroChartStyle.DrawControlLine2)
            {
                if (dataPointMinValue > this._MicroChartStyle.ControlLine2StartValue)
                {
                    dataPointMinValue = this._MicroChartStyle.ControlLine2StartValue;
                }
                if (dataPointMinValue > this._MicroChartStyle.ControlLine2EndValue)
                {
                    dataPointMinValue = this._MicroChartStyle.ControlLine2EndValue;
                }
                if (dataPointMaxValue < this._MicroChartStyle.ControlLine2StartValue)
                {
                    dataPointMaxValue = this._MicroChartStyle.ControlLine2StartValue;
                }
                if (dataPointMaxValue < this._MicroChartStyle.ControlLine2EndValue)
                {
                    dataPointMaxValue = this._MicroChartStyle.ControlLine2EndValue;
                }
            }
            if ((dataPointMaxValue - dataPointMinValue) == 0.0)
            {
                num8 = 1.0;
            }
            int num9 = (int) Math.Ceiling((double) (((double) info.DataPoints.Count) / ((double) num4)));
            Point[] points = new Point[num9];
            MicroChartHotPoint[] pointArray2 = new MicroChartHotPoint[num9];
            Point empty = Point.Empty;
            Point p = Point.Empty;
            int index = 0;
            for (int i = 0; i < info.DataPoints.Count; i += num4)
            {
                double num12 = info.DataPoints[i];
                Point hotPoint = new Point(x, Math.Min((int) (height * (1.0 - ((num12 - dataPointMinValue) / num8))), height - 1) + 3);
                if (empty.IsEmpty && (num12 == info.DataPointMinValue))
                {
                    empty = hotPoint;
                }
                else if (num12 == dataPointMaxValue)
                {
                    p = hotPoint;
                }
                points[index] = hotPoint;
                pointArray2[index] = new MicroChartHotPoint(this.GetHotPointBounds(hotPoint, info), new Rectangle(hotPoint.X - (width / 2), 0, width, height), this._MicroChartStyle.LineColor, num12, index);
                index++;
                if (((x + width) > num2) || (i >= (info.DataPoints.Count - (num4 * 2))))
                {
                    x = num2;
                }
            }
            if (this._MicroChartStyle.DrawAverageLine && !this._MicroChartStyle.AverageLineColor.IsEmpty)
            {
                using (Pen pen = new Pen(this._MicroChartStyle.AverageLineColor))
                {
                    graphics.DrawLine(pen, 0, height / 2, num2, height / 2);
                }
            }
            if (this._MicroChartStyle.DrawZeroLine && !this._MicroChartStyle.ZeroLineColor.IsEmpty)
            {
                using (Pen pen2 = new Pen(this._MicroChartStyle.ZeroLineColor))
                {
                    int num13 = Math.Min((int) (((int) (height * (1.0 - ((this._MicroChartStyle.ZeroLineValue - dataPointMinValue) / num8)))) + 3), (int) ((height + 3) - 1));
                    if (num13 < 0)
                    {
                        num13 = 0;
                    }
                    graphics.DrawLine(pen2, 0, num13, num2, num13);
                }
            }
            if (this._MicroChartStyle.DrawControlLine1 && !this._MicroChartStyle.ControlLine1Color.IsEmpty)
            {
                using (Pen pen3 = new Pen(this._MicroChartStyle.ControlLine1Color))
                {
                    int num14 = Math.Min((int) (((int) (height * (1.0 - ((this._MicroChartStyle.ControlLine1StartValue - dataPointMinValue) / num8)))) + 3), (int) ((height + 3) - 1));
                    if (num14 < 0)
                    {
                        num14 = 0;
                    }
                    int num15 = Math.Min((int) (((int) (height * (1.0 - ((this._MicroChartStyle.ControlLine1EndValue - dataPointMinValue) / num8)))) + 3), (int) ((height + 3) - 1));
                    if (num15 < 0)
                    {
                        num15 = 0;
                    }
                    graphics.DrawLine(pen3, 0, num14, num2, num15);
                }
            }
            if (this._MicroChartStyle.DrawControlLine2 && !this._MicroChartStyle.ControlLine2Color.IsEmpty)
            {
                using (Pen pen4 = new Pen(this._MicroChartStyle.ControlLine2Color))
                {
                    int num16 = Math.Min((int) (((int) (height * (1.0 - ((this._MicroChartStyle.ControlLine2StartValue - dataPointMinValue) / num8)))) + 3), (int) ((height + 3) - 1));
                    if (num16 < 0)
                    {
                        num16 = 0;
                    }
                    int num17 = Math.Min((int) (((int) (height * (1.0 - ((this._MicroChartStyle.ControlLine2EndValue - dataPointMinValue) / num8)))) + 3), (int) ((height + 3) - 1));
                    if (num17 < 0)
                    {
                        num17 = 0;
                    }
                    graphics.DrawLine(pen4, 0, num16, num2, num17);
                }
            }
            if (points.Length > 1)
            {
                using (Pen pen5 = new Pen(this._MicroChartStyle.LineColor))
                {
                    graphics.DrawLines(pen5, points);
                }
            }
            if (!empty.IsEmpty && (!this._MicroChartStyle.LowPointColor.IsEmpty && (points.Length > 0)))
            {
                using (SolidBrush brush = new SolidBrush(this._MicroChartStyle.LowPointColor))
                {
                    graphics.FillPolygon(brush, this.GetChartPointBounds(empty));
                }
            }
            if (!p.IsEmpty && (!this._MicroChartStyle.HighPointColor.IsEmpty && (points.Length > 0)))
            {
                using (SolidBrush brush2 = new SolidBrush(this._MicroChartStyle.HighPointColor))
                {
                    graphics.FillPolygon(brush2, this.GetChartPointBounds(p));
                }
            }
            if (!this._MicroChartStyle.FirstPointColor.IsEmpty && (points.Length > 0))
            {
                using (SolidBrush brush3 = new SolidBrush(this._MicroChartStyle.FirstPointColor))
                {
                    graphics.FillPolygon(brush3, this.GetChartPointBounds(points[0]));
                }
            }
            if (!this._MicroChartStyle.LastPointColor.IsEmpty && (points.Length > 1))
            {
                using (SolidBrush brush4 = new SolidBrush(this._MicroChartStyle.LastPointColor))
                {
                    graphics.FillPolygon(brush4, this.GetChartPointBounds(points[points.Length - 1]));
                }
            }
            info.MicroChartHotPoints = pointArray2;
        }

        private Rectangle GetHotPointBounds(Point hotPoint, MicroChartRenderInfo info) => 
            new Rectangle(hotPoint.X - HotPointOffset, hotPoint.Y - HotPointOffset, HotPointOffset * 2, HotPointOffset * 2);

        public LineMicroChartStyle Style
        {
            get => 
                this._MicroChartStyle;
            set => 
                this._MicroChartStyle = value;
        }
    }
}

