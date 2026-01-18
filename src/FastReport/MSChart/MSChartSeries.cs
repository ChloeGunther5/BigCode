namespace FastReport.MSChart
{
    using FastReport;
    using FastReport.Data;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using lv4XD4TAEp0nxJtCJMF;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms.DataVisualization.Charting;

    public class MSChartSeries : Base
    {
        private string TCD0xZNRUa = "";
        private FastReport.MSChart.SortBy kfB0fN9Hug;
        private ChartSortOrder aVr0QjHoIe;
        private FastReport.MSChart.GroupBy Amm0dNcPP5;
        private float Pq606Aiauo = 1f;
        private TotalType aU80BpkNxo;
        private FastReport.MSChart.Collect KEO0yFlQPE;
        private float ANZ0utlAcR;
        private string US50rhnOe5 = "";
        private System.Drawing.Color WFy0cA73oQ = System.Drawing.Color.Transparent;
        private FastReport.MSChart.PieExplode UAa0JVq9lh;
        private string zM00zBaS0t = "";
        private string FbWPZnqGXX = "";
        private string DxOP20Fspq = "";
        private string PqqPIgm6Kr = "";
        private string V7sPgA8F7F = "";
        private string vh2PVa2qbD = "";
        private string tOePoMSvfp = "";
        private string abSPp8DAa8 = "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MSChartSeries()
        {
            base.BaseName = "Series";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddValue(object xValue, params object[] yValues)
        {
            this.SeriesSettings.Points.AddXY(xValue, yValues);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            MSChartSeries series = source as MSChartSeries;
            this.Filter = series.Filter;
            this.SortOrder = series.SortOrder;
            this.SortBy = series.SortBy;
            this.GroupBy = series.GroupBy;
            this.GroupInterval = series.GroupInterval;
            this.GroupFunction = series.GroupFunction;
            this.Collect = series.Collect;
            this.CollectValue = series.CollectValue;
            this.CollectedItemText = series.CollectedItemText;
            this.CollectedItemColor = series.CollectedItemColor;
            this.PieExplode = series.PieExplode;
            this.PieExplodeValue = series.PieExplodeValue;
            this.XValue = series.XValue;
            this.YValue1 = series.YValue1;
            this.YValue2 = series.YValue2;
            this.YValue3 = series.YValue3;
            this.YValue4 = series.YValue4;
            this.Color = series.Color;
            this.Label = series.Label;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ClearValues()
        {
            this.SeriesSettings.Points.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Deserialize(FRReader reader)
        {
            base.Deserialize(reader);
            if (reader.HasProperty("GroupByXValue"))
            {
                this.GroupBy = FastReport.MSChart.GroupBy.XValue;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fCO0qnJhj6()
        {
            this.SeriesSettings.Sort(new K8ZIYKTP1jZBTWYU5LQ(this.SortBy, this.SortOrder));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            if (!string.IsNullOrEmpty(this.PieExplodeValue))
            {
                list.Add(this.PieExplodeValue);
            }
            if (!string.IsNullOrEmpty(this.XValue))
            {
                list.Add(this.XValue);
            }
            if (!string.IsNullOrEmpty(this.YValue1))
            {
                list.Add(this.YValue1);
            }
            if (!string.IsNullOrEmpty(this.YValue2))
            {
                list.Add(this.YValue2);
            }
            if (!string.IsNullOrEmpty(this.YValue3))
            {
                list.Add(this.YValue3);
            }
            if (!string.IsNullOrEmpty(this.YValue4))
            {
                list.Add(this.YValue4);
            }
            if (!string.IsNullOrEmpty(this.Color))
            {
                list.Add(this.Color);
            }
            if (!string.IsNullOrEmpty(this.Label))
            {
                list.Add(this.Label);
            }
            if (!string.IsNullOrEmpty(this.Filter))
            {
                list.Add(this.Filter);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void GJg004Ky4A()
        {
            object obj2 = true;
            if (!string.IsNullOrEmpty(this.Filter))
            {
                obj2 = base.Report.Calc(this.Filter);
            }
            if ((obj2 as bool) && ((bool) obj2))
            {
                this.i1q0DNEGxu();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Grh0PL1it7()
        {
            bool flag = this.GroupBy != FastReport.MSChart.GroupBy.XValue;
            if (!flag && (this.GroupBy != FastReport.MSChart.GroupBy.None))
            {
                this.jcE0aQnrq9();
            }
            if (this.Collect == FastReport.MSChart.Collect.TopN)
            {
                this.SortBy = FastReport.MSChart.SortBy.YValue;
                this.SortOrder = ChartSortOrder.Descending;
            }
            else if (this.Collect == FastReport.MSChart.Collect.BottomN)
            {
                this.SortBy = FastReport.MSChart.SortBy.YValue;
                this.SortOrder = ChartSortOrder.Ascending;
            }
            if (this.SortBy != FastReport.MSChart.SortBy.None)
            {
                this.fCO0qnJhj6();
            }
            if (flag && (this.GroupBy != FastReport.MSChart.GroupBy.None))
            {
                this.jcE0aQnrq9();
            }
            if (this.Collect != FastReport.MSChart.Collect.None)
            {
                this.p250K1K1cs();
            }
            if (this.PieExplode != FastReport.MSChart.PieExplode.None)
            {
                this.Rvf0mNH768();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i1q0DNEGxu()
        {
            object xValue = this.wea0FA9oZH(this.XValue);
            if (xValue != null)
            {
                string[] strArray = new string[] { this.YValue1, this.YValue2, this.YValue3, this.YValue4 };
                object[] yValue = new object[this.YValuesPerPoint];
                int index = 0;
                while (true)
                {
                    if (index >= this.YValuesPerPoint)
                    {
                        DataPoint point = this.SeriesSettings.Points[this.SeriesSettings.Points.AddXY(xValue, yValue)];
                        object obj3 = this.wea0FA9oZH(this.Color);
                        if (obj3 != null)
                        {
                            if (obj3 is System.Drawing.Color)
                            {
                                point.Color = (System.Drawing.Color) obj3;
                            }
                            else if (obj3 is int)
                            {
                                point.Color = System.Drawing.Color.FromArgb(0xff, System.Drawing.Color.FromArgb((int) obj3));
                            }
                            else if (obj3 is string)
                            {
                                point.Color = System.Drawing.Color.FromName((string) obj3);
                            }
                        }
                        object obj4 = this.wea0FA9oZH(this.Label);
                        if (obj4 != null)
                        {
                            point.Label = obj4.ToString();
                        }
                        break;
                    }
                    yValue[index] = this.wea0FA9oZH(strArray[index]);
                    index++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jcE0aQnrq9()
        {
            Chart chart = (base.Parent as MSChartObject).Chart;
            string formula = "";
            switch (this.GroupFunction)
            {
                case TotalType.Sum:
                    formula = "SUM";
                    break;

                case TotalType.Min:
                    formula = "MIN";
                    break;

                case TotalType.Max:
                    formula = "MAX";
                    break;

                case TotalType.Avg:
                    formula = "AVE";
                    break;

                case TotalType.Count:
                    formula = "COUNT";
                    break;

                default:
                    break;
            }
            if (this.GroupBy == FastReport.MSChart.GroupBy.XValue)
            {
                chart.DataManipulator.GroupByAxisLabel(formula, this.SeriesSettings);
            }
            else
            {
                IntervalType number = IntervalType.Number;
                switch (this.GroupBy)
                {
                    case FastReport.MSChart.GroupBy.Years:
                        number = IntervalType.Years;
                        break;

                    case FastReport.MSChart.GroupBy.Months:
                        number = IntervalType.Months;
                        break;

                    case FastReport.MSChart.GroupBy.Weeks:
                        number = IntervalType.Weeks;
                        break;

                    case FastReport.MSChart.GroupBy.Days:
                        number = IntervalType.Days;
                        break;

                    case FastReport.MSChart.GroupBy.Hours:
                        number = IntervalType.Hours;
                        break;

                    case FastReport.MSChart.GroupBy.Minutes:
                        number = IntervalType.Minutes;
                        break;

                    case FastReport.MSChart.GroupBy.Seconds:
                        number = IntervalType.Seconds;
                        break;

                    case FastReport.MSChart.GroupBy.Milliseconds:
                        number = IntervalType.Milliseconds;
                        break;

                    default:
                        break;
                }
                chart.DataManipulator.Group(formula, (double) this.GroupInterval, number, this.SeriesSettings);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void p250K1K1cs()
        {
            double num = 0.0;
            if ((this.Collect == FastReport.MSChart.Collect.TopN) || (this.Collect == FastReport.MSChart.Collect.BottomN))
            {
                int collectValue = (int) this.CollectValue;
                while (collectValue < this.SeriesSettings.Points.Count)
                {
                    num += this.SeriesSettings.Points[collectValue].YValues[0];
                    this.SeriesSettings.Points.RemoveAt(collectValue);
                }
            }
            else
            {
                double num3 = 0.0;
                if ((this.Collect == FastReport.MSChart.Collect.LessThanPercent) || (this.Collect == FastReport.MSChart.Collect.GreaterThanPercent))
                {
                    foreach (DataPoint point in this.SeriesSettings.Points)
                    {
                        num3 += point.YValues[0];
                    }
                }
                int index = 0;
                while (index < this.SeriesSettings.Points.Count)
                {
                    double num5 = this.SeriesSettings.Points[index].YValues[0];
                    if ((((this.Collect != FastReport.MSChart.Collect.LessThan) || (num5 >= this.CollectValue)) && (((this.Collect != FastReport.MSChart.Collect.GreaterThan) || (num5 <= this.CollectValue)) && ((this.Collect != FastReport.MSChart.Collect.LessThanPercent) || (((num5 / num3) * 100.0) >= this.CollectValue)))) && ((this.Collect != FastReport.MSChart.Collect.GreaterThanPercent) || (((num5 / num3) * 100.0) <= this.CollectValue)))
                    {
                        index++;
                        continue;
                    }
                    num += num5;
                    this.SeriesSettings.Points.RemoveAt(index);
                }
            }
            if ((num > 0.0) && !string.IsNullOrEmpty(this.CollectedItemText))
            {
                object[] yValue = new object[] { num };
                this.SeriesSettings.Points.AddXY(this.CollectedItemText, yValue);
                DataPoint point2 = this.SeriesSettings.Points[this.SeriesSettings.Points.Count - 1];
                if (this.CollectedItemColor != System.Drawing.Color.Transparent)
                {
                    point2.Color = this.CollectedItemColor;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Rvf0mNH768()
        {
            if (this.SeriesSettings.Points.Count != 0)
            {
                if (this.PieExplode != FastReport.MSChart.PieExplode.SpecificValue)
                {
                    List<DataPoint> list = new List<DataPoint>();
                    foreach (DataPoint point2 in this.SeriesSettings.Points)
                    {
                        list.Add(point2);
                    }
                    list.Sort(new K8ZIYKTP1jZBTWYU5LQ(FastReport.MSChart.SortBy.YValue, ChartSortOrder.Ascending));
                    DataPoint point3 = null;
                    point3 = (this.PieExplode != FastReport.MSChart.PieExplode.BiggestValue) ? list[0] : list[list.Count - 1];
                    point3["Exploded"] = "true";
                }
                else
                {
                    object obj2 = this.wea0FA9oZH(this.PieExplodeValue);
                    if (obj2 != null)
                    {
                        foreach (DataPoint point in this.SeriesSettings.Points)
                        {
                            if (point.AxisLabel == obj2.ToString())
                            {
                                point["Exploded"] = "true";
                                break;
                            }
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            MSChartSeries diffObject = writer.DiffObject as MSChartSeries;
            base.Serialize(writer);
            if (this.Filter != diffObject.Filter)
            {
                writer.WriteStr("Filter", this.Filter);
            }
            if (this.SortOrder != diffObject.SortOrder)
            {
                writer.WriteValue("SortOrder", this.SortOrder);
            }
            if (this.SortBy != diffObject.SortBy)
            {
                writer.WriteValue("SortBy", this.SortBy);
            }
            if (this.GroupBy != diffObject.GroupBy)
            {
                writer.WriteValue("GroupBy", this.GroupBy);
            }
            if (this.GroupInterval != diffObject.GroupInterval)
            {
                writer.WriteFloat("GroupInterval", this.GroupInterval);
            }
            if (this.GroupFunction != diffObject.GroupFunction)
            {
                writer.WriteValue("GroupFunction", this.GroupFunction);
            }
            if (this.Collect != diffObject.Collect)
            {
                writer.WriteValue("Collect", this.Collect);
            }
            if (this.CollectValue != diffObject.CollectValue)
            {
                writer.WriteFloat("CollectValue", this.CollectValue);
            }
            if (this.CollectedItemText != diffObject.CollectedItemText)
            {
                writer.WriteStr("CollectedItemText", this.CollectedItemText);
            }
            if (this.CollectedItemColor != diffObject.CollectedItemColor)
            {
                writer.WriteValue("CollectedItemColor", this.CollectedItemColor);
            }
            if (this.PieExplode != diffObject.PieExplode)
            {
                writer.WriteValue("PieExplode", this.PieExplode);
            }
            if (this.PieExplodeValue != diffObject.PieExplodeValue)
            {
                writer.WriteStr("PieExplodeValue", this.PieExplodeValue);
            }
            if (this.XValue != diffObject.XValue)
            {
                writer.WriteStr("XValue", this.XValue);
            }
            if (this.YValue1 != diffObject.YValue1)
            {
                writer.WriteStr("YValue1", this.YValue1);
            }
            if (this.YValue2 != diffObject.YValue2)
            {
                writer.WriteStr("YValue2", this.YValue2);
            }
            if (this.YValue3 != diffObject.YValue3)
            {
                writer.WriteStr("YValue3", this.YValue3);
            }
            if (this.YValue4 != diffObject.YValue4)
            {
                writer.WriteStr("YValue4", this.YValue4);
            }
            if (this.Color != diffObject.Color)
            {
                writer.WriteStr("Color", this.Color);
            }
            if (this.Label != diffObject.Label)
            {
                writer.WriteStr("Label", this.Label);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private object wea0FA9oZH(string  ) => 
            string.IsNullOrEmpty( ) ? null : base.Report.Calc( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void yMb0HBsTjD()
        {
            this.SeriesSettings.Points.Clear();
            object[] yValue = new object[] { 1 };
            this.SeriesSettings.Points.AddXY("A", yValue);
            object[] objArray2 = new object[] { 3 };
            this.SeriesSettings.Points.AddXY("B", objArray2);
            object[] objArray3 = new object[] { 2 };
            this.SeriesSettings.Points.AddXY("C", objArray3);
            object[] objArray4 = new object[] { 4 };
            this.SeriesSettings.Points.AddXY("D", objArray4);
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string Filter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TCD0xZNRUa;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TCD0xZNRUa = value;
        }

        [DefaultValue(0), Category("Data")]
        public FastReport.MSChart.SortBy SortBy
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kfB0fN9Hug;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kfB0fN9Hug = value;
        }

        [DefaultValue(0), Category("Data")]
        public ChartSortOrder SortOrder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aVr0QjHoIe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aVr0QjHoIe = value;
        }

        [DefaultValue(0), Category("Data")]
        public FastReport.MSChart.GroupBy GroupBy
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Amm0dNcPP5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Amm0dNcPP5 = value;
        }

        [DefaultValue((float) 1f), Category("Data")]
        public float GroupInterval
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Pq606Aiauo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Pq606Aiauo = value;
        }

        [DefaultValue(0), Category("Data")]
        public TotalType GroupFunction
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aU80BpkNxo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aU80BpkNxo = value;
        }

        [Category("Data"), DefaultValue(0)]
        public FastReport.MSChart.Collect Collect
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KEO0yFlQPE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KEO0yFlQPE = value;
        }

        [Category("Data"), DefaultValue((float) 0f)]
        public float CollectValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ANZ0utlAcR;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ANZ0utlAcR = value;
        }

        [Category("Data")]
        public string CollectedItemText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.US50rhnOe5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.US50rhnOe5 = value;
        }

        [Category("Data")]
        public System.Drawing.Color CollectedItemColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WFy0cA73oQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WFy0cA73oQ = value;
        }

        [DefaultValue(0), Category("Data")]
        public FastReport.MSChart.PieExplode PieExplode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UAa0JVq9lh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.UAa0JVq9lh = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string PieExplodeValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zM00zBaS0t;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zM00zBaS0t = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string XValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FbWPZnqGXX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FbWPZnqGXX = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string YValue1
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DxOP20Fspq;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DxOP20Fspq = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string YValue2
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.PqqPIgm6Kr;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.PqqPIgm6Kr = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string YValue3
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.V7sPgA8F7F;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.V7sPgA8F7F = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string YValue4
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vh2PVa2qbD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vh2PVa2qbD = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tOePoMSvfp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tOePoMSvfp = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string Label
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.abSPp8DAa8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.abSPp8DAa8 = value;
        }

        [Category("Appearance")]
        public Series SeriesSettings
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                MSChartObject parent = base.Parent as MSChartObject;
                if (parent == null)
                {
                    return null;
                }
                int index = parent.Series.IndexOf(this);
                return ((index >= parent.Chart.Series.Count) ? null : parent.Chart.Series[index]);
            }
        }

        [Browsable(false)]
        public int YValuesPerPoint =>
            this.SeriesSettings.YValuesPerPoint;

        [Browsable(false)]
        public FastReport.Restrictions Restrictions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Restrictions;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Restrictions = value;
        }
    }
}

