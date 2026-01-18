namespace FastReport.MSChart
{
    using eJqKf7PwL8ctnPVKnQN;
    using FastReport;
    using FastReport.Data;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using HNCpsJ6UfIaKJI38iMu;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.DataVisualization.Charting;
    using VkA5KYP9KgQBb5JJGJ9;

    public class MSChartObject : ReportComponentBase, IHasEditor, IParent
    {
        private SeriesCollection cvnITNtHk7l;
        private System.Windows.Forms.DataVisualization.Charting.Chart dcWITL7pCGH;
        private DataSourceBase nk8ITTaWfWK;
        private string z13ITsUK5lt;
        private bool ao9ITto7CKj;
        private string HTtITRgAXFP;
        private string tfZITC69jZS;
        private SortOrder fKMITj5jQiI;
        private bool jI5ITELqxjN;
        private MemoryStream RK7ITUao8xt;
        private DataPoint YXxIT9nFQgL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MSChartObject()
        {
            this.cvnITNtHk7l = new SeriesCollection(this);
            this.dcWITL7pCGH = new System.Windows.Forms.DataVisualization.Charting.Chart();
            base.FlagUseFill = false;
            base.FlagUseBorder = false;
            base.FlagProvidesHyperlinkValue = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base child)
        {
            if (child is MSChartSeries)
            {
                this.Series.Add(child as MSChartSeries);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MSChartSeries AddSeries(SeriesChartType chartType)
        {
            if (this.dcWITL7pCGH.ChartAreas.Count == 0)
            {
                this.HdtITY9HvNX();
            }
            System.Windows.Forms.DataVisualization.Charting.Series item = new System.Windows.Forms.DataVisualization.Charting.Series {
                ChartType = chartType
            };
            this.dcWITL7pCGH.Series.Add(item);
            MSChartSeries series2 = new MSChartSeries();
            this.Series.Add(series2);
            series2.CreateUniqueName();
            return series2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aHhIT8vrdOY()
        {
            List<HNlwhnPo16Tpn2E0JQm> list = new List<HNlwhnPo16Tpn2E0JQm>();
            foreach (MSChartSeries series in this.Series)
            {
                list.Add(new HNlwhnPo16Tpn2E0JQm(series));
            }
            list.Sort(new N4FVavPLydCr7b7O142(this.AutoSeriesSortOrder));
            while (this.Series.Count > 0)
            {
                this.Series.RemoveAt(0);
                this.dcWITL7pCGH.Series.RemoveAt(0);
            }
            foreach (HNlwhnPo16Tpn2E0JQm qm in list)
            {
                this.Series.Add(qm.L3L2TnjktUQ);
                this.dcWITL7pCGH.Series.Add(qm.SUD2TXDHt2h);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            MSChartObject obj2 = source as MSChartObject;
            this.DataSource = obj2.DataSource;
            this.Filter = obj2.Filter;
            this.AlignXValues = obj2.AlignXValues;
            this.AutoSeriesColumn = obj2.AutoSeriesColumn;
            this.AutoSeriesColor = obj2.AutoSeriesColor;
            this.AutoSeriesSortOrder = obj2.AutoSeriesSortOrder;
            using (MemoryStream stream = new MemoryStream())
            {
                obj2.Chart.Serializer.Content = SerializationContents.All;
                obj2.Chart.Serializer.Save(stream);
                stream.Position = 0L;
                this.Chart.Serializer.Reset();
                this.Chart.Serializer.Load(stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AssignChart(System.Windows.Forms.DataVisualization.Charting.Chart sourceChart)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                sourceChart.Serializer.Content = SerializationContents.All;
                sourceChart.Serializer.Save(stream);
                stream.Position = 0L;
                this.Chart.Serializer.Load(stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CanContain(Base child) => 
            child is MSChartSeries;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DeleteSeries(int index)
        {
            System.Windows.Forms.DataVisualization.Charting.Series series = this.dcWITL7pCGH.Series[index];
            this.dcWITL7pCGH.Series.RemoveAt(index);
            series.Dispose();
            this.Series.RemoveAt(index);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Deserialize(FRReader reader)
        {
            base.Deserialize(reader);
            if (reader.HasProperty("ChartData"))
            {
                string str = reader.ReadStr("ChartData");
                using (MemoryStream stream = Converter.FromString(typeof(Stream), str) as MemoryStream)
                {
                    this.dcWITL7pCGH.Serializer.Reset();
                    this.dcWITL7pCGH.Serializer.Load(stream);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.dcWITL7pCGH != null))
            {
                this.dcWITL7pCGH.Dispose();
                this.dcWITL7pCGH = null;
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            Rectangle position = new Rectangle((int) Math.Round((double) this.AbsLeft), (int) Math.Round((double) this.AbsTop), (int) Math.Round((double) this.Width), (int) Math.Round((double) this.Height));
            GraphicsState gstate = e.Graphics.Save();
            try
            {
                if (base.IsPrinting)
                {
                    using (Bitmap bitmap = new Bitmap((int) Math.Round((double) (this.Width * e.ScaleX)), (int) Math.Round((double) (this.Height * e.ScaleY))))
                    {
                        using (Graphics graphics = Graphics.FromImage(bitmap))
                        {
                            graphics.ScaleTransform(e.ScaleX, e.ScaleY);
                            this.dcWITL7pCGH.Printing.PrintPaint(graphics, new Rectangle(0, 0, (int) Math.Round((double) this.Width), (int) Math.Round((double) this.Height)));
                            e.Graphics.DrawImage(bitmap, new RectangleF((float) ((int) Math.Round((double) (this.AbsLeft * e.ScaleX))), (float) ((int) Math.Round((double) (this.AbsTop * e.ScaleY))), (float) ((int) Math.Round((double) (this.Width * e.ScaleX))), (float) ((int) Math.Round((double) (this.Height * e.ScaleY)))), new RectangleF(0f, 0f, (float) bitmap.Width, (float) bitmap.Height), GraphicsUnit.Pixel);
                        }
                    }
                }
                else
                {
                    e.Graphics.ScaleTransform(e.ScaleX, e.ScaleY);
                    Color empty = Color.Empty;
                    ChartHatchStyle none = ChartHatchStyle.None;
                    Color borderColor = Color.Empty;
                    ChartDashStyle notSet = ChartDashStyle.NotSet;
                    int borderWidth = 0;
                    if (this.WjnITigMv54() != null)
                    {
                        empty = this.WjnITigMv54().BackSecondaryColor;
                        none = this.WjnITigMv54().BackHatchStyle;
                        borderColor = this.WjnITigMv54().BorderColor;
                        notSet = this.WjnITigMv54().BorderDashStyle;
                        borderWidth = this.WjnITigMv54().BorderWidth;
                        this.WjnITigMv54().BackHatchStyle = ChartHatchStyle.LightUpwardDiagonal;
                        this.WjnITigMv54().BackSecondaryColor = Color.White;
                        this.WjnITigMv54().BorderColor = Color.Orange;
                        this.WjnITigMv54().BorderDashStyle = ChartDashStyle.Solid;
                        this.WjnITigMv54().BorderWidth = 2;
                    }
                    if (FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X() != 0x60)
                    {
                        foreach (Title title in this.dcWITL7pCGH.Titles)
                        {
                            title.Font = this.vwLITXcOM7e(title.Font);
                        }
                        foreach (Legend legend in this.dcWITL7pCGH.Legends)
                        {
                            legend.Font = this.vwLITXcOM7e(legend.Font);
                            legend.TitleFont = this.vwLITXcOM7e(legend.TitleFont);
                        }
                        foreach (ChartArea area in this.dcWITL7pCGH.ChartAreas)
                        {
                            foreach (Axis axis in area.Axes)
                            {
                                axis.LabelStyle.Font = this.vwLITXcOM7e(axis.LabelStyle.Font);
                                axis.TitleFont = this.vwLITXcOM7e(axis.TitleFont);
                            }
                        }
                        foreach (System.Windows.Forms.DataVisualization.Charting.Series series in this.dcWITL7pCGH.Series)
                        {
                            series.Font = this.vwLITXcOM7e(series.Font);
                        }
                    }
                    this.dcWITL7pCGH.Printing.PrintPaint(e.Graphics, position);
                    if (FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X() != 0x60)
                    {
                        foreach (Title title2 in this.dcWITL7pCGH.Titles)
                        {
                            title2.Font = this.JUZITMWaPvt(title2.Font);
                        }
                        foreach (Legend legend2 in this.dcWITL7pCGH.Legends)
                        {
                            legend2.Font = this.JUZITMWaPvt(legend2.Font);
                            legend2.TitleFont = this.JUZITMWaPvt(legend2.TitleFont);
                        }
                        foreach (ChartArea area2 in this.dcWITL7pCGH.ChartAreas)
                        {
                            foreach (Axis axis2 in area2.Axes)
                            {
                                axis2.LabelStyle.Font = this.JUZITMWaPvt(axis2.LabelStyle.Font);
                                axis2.TitleFont = this.JUZITMWaPvt(axis2.TitleFont);
                            }
                        }
                        foreach (System.Windows.Forms.DataVisualization.Charting.Series series2 in this.dcWITL7pCGH.Series)
                        {
                            series2.Font = this.JUZITMWaPvt(series2.Font);
                        }
                    }
                    if (this.WjnITigMv54() != null)
                    {
                        this.WjnITigMv54().BackSecondaryColor = empty;
                        this.WjnITigMv54().BackHatchStyle = none;
                        this.WjnITigMv54().BorderColor = borderColor;
                        this.WjnITigMv54().BorderDashStyle = notSet;
                        this.WjnITigMv54().BorderWidth = borderWidth;
                    }
                }
            }
            catch (Exception exception)
            {
                using (Font font = new Font("Tahoma", 8f))
                {
                    using (StringFormat format = new StringFormat())
                    {
                        format.Alignment = StringAlignment.Center;
                        format.LineAlignment = StringAlignment.Center;
                        e.Graphics.DrawString(exception.Message, font, Brushes.Red, position, format);
                    }
                }
            }
            finally
            {
                e.Graphics.Restore(gstate);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void FinalizeComponent()
        {
            base.FinalizeComponent();
            this.RR5IT5APhDD(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GetChildObjects(ObjectCollection list)
        {
            foreach (MSChartSeries series in this.Series)
            {
                list.Add(series);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child) => 
            !(child is MSChartSeries) ? 0 : this.Series.IndexOf(child as MSChartSeries);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if ((this.DataSource != null) && !this.UbMITOH765W())
            {
                this.Series.ResetData();
                this.DataSource.Init(this.Filter);
                this.DataSource.First();
                while (this.DataSource.HasMoreRows)
                {
                    if (string.IsNullOrEmpty(this.AutoSeriesColumn))
                    {
                        this.Series.ProcessData();
                    }
                    else
                    {
                        object obj2 = base.Report.Calc(this.AutoSeriesColumn);
                        if (obj2 != null)
                        {
                            this.KemITkbX9rX(obj2).GJg004Ky4A();
                        }
                    }
                    this.DataSource.Next();
                }
            }
            this.Series.FinishData();
            if (this.AlignXValues)
            {
                this.Chart.AlignDataPointsByAxisLabel();
            }
            if (!string.IsNullOrEmpty(this.AutoSeriesColumn) && (this.AutoSeriesSortOrder != SortOrder.None))
            {
                this.aHhIT8vrdOY();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            list.AddRange(base.GetExpressions());
            if (!string.IsNullOrEmpty(this.Filter))
            {
                list.Add(this.Filter);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SizeF GetPreferredSize() => 
            !(base.Page as ReportPage).IsImperialUnitsUsed ? new SizeF(Units.Millimeters * 80f, Units.Millimeters * 50f) : new SizeF(Units.Inches * 3f, Units.Inches * 2f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HdtITY9HvNX()
        {
            ChartArea item = new ChartArea("Default");
            this.dcWITL7pCGH.ChartAreas.Add(item);
            item.AxisX.MajorGrid.LineColor = Color.FromArgb(0x40, 0x40, 0x40, 0x40);
            item.AxisY.MajorGrid.LineColor = Color.FromArgb(0x40, 0x40, 0x40, 0x40);
            item.AxisX2.MajorGrid.LineColor = Color.FromArgb(0x40, 0x40, 0x40, 0x40);
            item.AxisY2.MajorGrid.LineColor = Color.FromArgb(0x40, 0x40, 0x40, 0x40);
            Legend legend = new Legend("Default");
            this.dcWITL7pCGH.Legends.Add(legend);
            Title title = new Title();
            this.dcWITL7pCGH.Titles.Add(title);
            title.Visible = false;
            this.dcWITL7pCGH.BorderSkin.SkinStyle = BorderSkinStyle.Emboss;
            this.dcWITL7pCGH.BorderlineColor = Color.DarkGray;
            this.dcWITL7pCGH.BorderlineDashStyle = ChartDashStyle.Solid;
            this.dcWITL7pCGH.BorderlineWidth = 2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeComponent()
        {
            base.InitializeComponent();
            this.RR5IT5APhDD(true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (xcNv116MMe6ZKbj7nnu kbjnnu = new xcNv116MMe6ZKbj7nnu())
            {
                kbjnnu.B1G2iICS1sa(this);
                return (kbjnnu.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Font JUZITMWaPvt(Font  ) => 
            new Font( .Name, ( .Size * FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X()) / 96f,  .Style);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private MSChartSeries KemITkbX9rX(object  )
        {
            string str =  .ToString();
            MSChartSeries series = null;
            if (this.jI5ITELqxjN)
            {
                series = this.Series[0];
            }
            else
            {
                bool flag = false;
                foreach (MSChartSeries series2 in this.Series)
                {
                    if (series2.SeriesSettings.Name == str)
                    {
                        series = series2;
                        flag = true;
                        break;
                    }
                }
                if (!flag)
                {
                    series = this.xZXITlPEge2(this.Series[0]);
                    if (!string.IsNullOrEmpty(this.AutoSeriesColor))
                    {
                        object obj2 = base.Report.Calc(this.AutoSeriesColor);
                        if (obj2 is Color)
                        {
                            series.SeriesSettings.Color = (Color) obj2;
                        }
                    }
                }
            }
            series.SeriesSettings.Name = str;
            this.jI5ITELqxjN = false;
            return series;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mjFITnCowpL(object  , EventArgs  )
        {
            if ((  as DataBand).IsFirstRow)
            {
                this.Series.ResetData();
            }
            object obj2 = true;
            if (!string.IsNullOrEmpty(this.Filter))
            {
                obj2 = base.Report.Calc(this.Filter);
            }
            if ((obj2 as bool) && ((bool) obj2))
            {
                this.Series.ProcessData();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnAfterInsert(InsertFrom source)
        {
            base.OnAfterInsert(source);
            if (source == InsertFrom.NewObject)
            {
                this.Series[0].CreateUniqueName();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int flags)
        {
            base.OnBeforeInsert(flags);
            this.AddSeries(SeriesChartType.Column).yMb0HBsTjD();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.TsqITSx6PaR(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if ((base.Hyperlink.Kind == HyperlinkKind.DetailPage) || (base.Hyperlink.Kind == HyperlinkKind.DetailReport))
            {
                this.Chart.Size = new Size((int) this.Width, (int) this.Height);
                HitTestResult result = this.Chart.HitTest(e.X, e.Y);
                if (result.ChartElementType == ChartElementType.DataPoint)
                {
                    this.TsqITSx6PaR(result.Series.Points[result.PointIndex]);
                    base.Hyperlink.Value = this.WjnITigMv54().AxisLabel;
                    base.Cursor = Cursors.Hand;
                }
                else
                {
                    this.TsqITSx6PaR(null);
                    base.Hyperlink.Value = "";
                    base.Cursor = Cursors.Default;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base child)
        {
            if (child is MSChartSeries)
            {
                this.Series.Remove(child as MSChartSeries);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            base.RestoreState();
            if (this.RK7ITUao8xt != null)
            {
                this.RK7ITUao8xt.Dispose();
                this.RK7ITUao8xt = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RR5IT5APhDD(bool  )
        {
            DataBand parent = null;
            if (this.VUtIT4kmAXM() is GroupFooterBand)
            {
                parent = ((this.VUtIT4kmAXM() as GroupFooterBand).Parent as GroupHeaderBand).Bgt2fCLGsVy();
            }
            else if (this.VUtIT4kmAXM() is DataFooterBand)
            {
                parent = this.VUtIT4kmAXM().Parent as DataBand;
            }
            if (parent != null)
            {
                if ( )
                {
                    parent.BeforePrint += new EventHandler(this.mjFITnCowpL);
                }
                else
                {
                    parent.BeforePrint -= new EventHandler(this.mjFITnCowpL);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            base.SaveState();
            if (!string.IsNullOrEmpty(this.AutoSeriesColumn))
            {
                this.U7bITAh4704();
                this.RK7ITUao8xt = new MemoryStream();
                this.dcWITL7pCGH.Serializer.Content = SerializationContents.All;
                this.dcWITL7pCGH.Serializer.Save(this.RK7ITUao8xt);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            MSChartObject diffObject = writer.DiffObject as MSChartObject;
            base.Serialize(writer);
            if (this.DataSource != null)
            {
                writer.WriteRef("DataSource", this.DataSource);
            }
            if (this.Filter != diffObject.Filter)
            {
                writer.WriteStr("Filter", this.Filter);
            }
            if (this.AlignXValues != diffObject.AlignXValues)
            {
                writer.WriteBool("AlignXValues", this.AlignXValues);
            }
            if (this.AutoSeriesColumn != diffObject.AutoSeriesColumn)
            {
                writer.WriteStr("AutoSeriesColumn", this.AutoSeriesColumn);
            }
            if (this.AutoSeriesColor != diffObject.AutoSeriesColor)
            {
                writer.WriteStr("AutoSeriesColor", this.AutoSeriesColor);
            }
            if (this.AutoSeriesSortOrder != diffObject.AutoSeriesSortOrder)
            {
                writer.WriteValue("AutoSeriesSortOrder", this.AutoSeriesSortOrder);
            }
            using (MemoryStream stream = new MemoryStream())
            {
                this.dcWITL7pCGH.Serializer.Content = SerializationContents.All;
                this.dcWITL7pCGH.Serializer.Save(stream);
                stream.Position = 0L;
                writer.WriteValue("ChartData", stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TsqITSx6PaR(DataPoint value)
        {
            if (!ReferenceEquals(this.YXxIT9nFQgL, value) && (base.Page != null))
            {
                base.Page.Refresh();
            }
            this.YXxIT9nFQgL = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void U7bITAh4704()
        {
            this.jI5ITELqxjN = true;
            for (int i = 1; i < this.Chart.Series.Count; i++)
            {
                this.DeleteSeries(i);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool UbMITOH765W() => 
            (this.VUtIT4kmAXM() is GroupFooterBand) || (this.VUtIT4kmAXM() is DataFooterBand);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLayout(float dx, float dy)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private BandBase VUtIT4kmAXM()
        {
            BandBase band = base.Band;
            if (band is ChildBand)
            {
                band = (band as ChildBand).hwY2aJpIxQj();
            }
            return band;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Font vwLITXcOM7e(Font  ) => 
            new Font( .Name, ( .Size * 96f) / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X()),  .Style);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private DataPoint WjnITigMv54() => 
            this.YXxIT9nFQgL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private MSChartSeries xZXITlPEge2(MSChartSeries  )
        {
            MSChartSeries series = this.AddSeries( .SeriesSettings.ChartType);
            series.Assign( );
            System.Windows.Forms.DataVisualization.Charting.Chart chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.RK7ITUao8xt.Position = 0L;
            chart.Serializer.Content = SerializationContents.All;
            chart.Serializer.Load(this.RK7ITUao8xt);
            System.Windows.Forms.DataVisualization.Charting.Series item = chart.Series[0];
            chart.Series.Remove(item);
            item.Name = "";
            System.Windows.Forms.DataVisualization.Charting.Series series3 = this.dcWITL7pCGH.Series[this.dcWITL7pCGH.Series.Count - 1];
            this.dcWITL7pCGH.Series.Remove(series3);
            this.dcWITL7pCGH.Series.Add(item);
            item.Points.Clear();
            chart.Dispose();
            series3.Dispose();
            return series;
        }

        [Browsable(false)]
        public SeriesCollection Series =>
            this.cvnITNtHk7l;

        [Category("Appearance")]
        public System.Windows.Forms.DataVisualization.Charting.Chart Chart =>
            this.dcWITL7pCGH;

        [Category("Data")]
        public DataSourceBase DataSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.nk8ITTaWfWK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.nk8ITTaWfWK = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string Filter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.z13ITsUK5lt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.z13ITsUK5lt = value;
        }

        [DefaultValue(false), Category("Data")]
        public bool AlignXValues
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ao9ITto7CKj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ao9ITto7CKj = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string AutoSeriesColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HTtITRgAXFP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HTtITRgAXFP = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string AutoSeriesColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tfZITC69jZS;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tfZITC69jZS = value;
        }

        [Category("Data"), DefaultValue(0)]
        public SortOrder AutoSeriesSortOrder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fKMITj5jQiI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fKMITj5jQiI = value;
        }

        [Browsable(false)]
        public override FastReport.Border Border
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Border;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Border = value;
        }

        [Browsable(false)]
        public override FillBase Fill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Fill;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Fill = value;
        }

        [Browsable(false)]
        public string Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Style;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Style = value;
        }

        [Browsable(false)]
        public string EvenStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.EvenStyle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.EvenStyle = value;
        }

        [Browsable(false)]
        public string HoverStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.HoverStyle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.HoverStyle = value;
        }
    }
}

