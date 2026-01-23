namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.MicroCharts;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;

    [ToolboxBitmap(typeof(MicroChart), "MicroCharts.MicroChart.ico"), ToolboxItem(true), ComVisible(false), Designer("FastReport.DevComponents.DotNetBar.Design.MicroChartDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DefaultEvent("Click")]
    public class MicroChart : BaseItemControl, ICommandSource
    {
        private MicroChartItem _MicroChart;
        private EventHandler MouseOverDataPointChanged;
        private ICommand _Command;
        private object _CommandParameter;

        public event EventHandler MouseOverDataPointChanged;

        public MicroChart();
        protected virtual void ExecuteCommand();
        public void InvalidateChart(bool animateTransition);
        private void MicroChartMouseOverDataPointChanged(object sender, EventArgs e);
        protected virtual void OnCommandChanged();
        private void OnDataPointsChanged(List<double> oldValue, List<double> newValue);
        protected override void OnHandleCreated(EventArgs e);
        protected virtual void OnMouseOverDataPointChanged(EventArgs e);
        public override void RecalcLayout();

        protected override Size DefaultSize { get; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether mouse over tooltip for data point is enabled")]
        public bool MouseOverDataPointTooltipEnabled { get; set; }

        [Browsable(false)]
        public int MouseOverDataPointIndex { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<string> DataPointTooltips { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<double> DataPoints { get; set; }

        [Category("Appearance"), DefaultValue(""), Description("Indicates format string for the value when it is displayed as tool-tip for data point.")]
        public string TooltipValueFormatString { get; set; }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether chart is tracking mouse movement to show data-point and its value on tooltip.")]
        public bool TrackChartPoints { get; set; }

        [DefaultValue(true), Category("Behavior"), Description("Indicates  whether transition animation between same chart with different data-points is enabled.")]
        public bool AnimationEnabled { get; set; }

        internal bool IsAnimationEnabled { get; }

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether button like mouse over tracking is enabled for whole control. When enabled control looks like a button when mouse is over it.")]
        public bool MouseOverEnabled { get; set; }

        [Description("Identifies style used to customize appearance of Line micro-chart."), Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public LineMicroChartStyle LineChartStyle { get; }

        [Category("Style"), Description("Identifies style used to customize appearance of Plot micro-chart."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public PlotMicroChartStyle PlotChartStyle { get; }

        [Description("Identifies style used to customize appearance of Column micro-chart."), Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public BarMicroChartStyle ColumnChartStyle { get; }

        [Description("Identifies style used to customize appearance of Bar micro-chart."), Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public BarMicroChartStyle BarChartStyle { get; }

        [Category("Style"), Description("Identifies style used to customize appearance of Win-Lose micro-chart."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public BarMicroChartStyle WinLoseChartStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Identifies style used to customize appearance of Pie micro-chart."), Category("Style")]
        public PieMicroChartStyle PieChartStyle { get; }

        [Category("Style"), Description("Identifies style used to customize appearance of Area micro-chart."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public AreaMicroChartStyle AreaChartStyle { get; }

        [Description("Identifies style used to customize appearance of 100% micro-chart."), Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public HundredPctMicroChartStyle HundredPctChartStyle { get; }

        [Category("Appearance"), DefaultValue(3), Description("Indicates type of the chart rendered.")]
        public eMicroChartType ChartType { get; set; }

        [DefaultValue(double.NaN), Category("Behavior"), Description("Indicates maximum value for data points. By default maximum data point is calculated based on that data displayed by the chart, but when two charts need to be scaled the same setting maximum and minimum values for them will ensure that scales are visually the same.")]
        public double DataMaxValue { get; set; }

        [DefaultValue(double.NaN), Category("Behavior"), Description("Indicates minimum value for data points. By default minimum data point is calculated based on that data displayed by the chart, but when two charts need to be scaled the same setting maximum and minimum values for them will ensure that scales are visually the same.")]
        public double DataMinValue { get; set; }

        protected virtual bool ExecuteCommandOnClick { get; }

        [DefaultValue((string) null), Category("Commands"), Description("Indicates the command assigned to the item.")]
        public FastReport.DevComponents.DotNetBar.Command Command { get; set; }

        ICommand ICommandSource.Command { get; set; }

        [Category("Commands"), DefaultValue((string) null), Browsable(true), Description("Indicates user defined data value that can be passed to the command when it is executed."), TypeConverter(typeof(StringConverter)), Localizable(true)]
        public object CommandParameter { get; set; }
    }
}

