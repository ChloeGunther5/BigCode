namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [TypeConverter(typeof(ExpandableObjectConverter)), DesignTimeVisible(false), ToolboxItem(false)]
    public class PlotMicroChartStyle
    {
        private EventHandler StyleChanged;
        private Color _PlotColor;
        private bool _DrawAverageLine;
        private Color _AverageLineColor;
        private bool _DrawZeroLine;
        private double _ZeroLineValue;
        private Color _ZeroLineColor;
        private Color _HighPointColor;
        private Color _LowPointColor;
        private Color _FirstPointColor;
        private Color _LastPointColor;
        private bool _DrawControlLine1;
        private Color _ControlLine1Color;
        private double _ControlLine1StartValue;
        private double _ControlLine1EndValue;
        private bool _DrawControlLine2;
        private Color _ControlLine2Color;
        private double _ControlLine2StartValue;
        private double _ControlLine2EndValue;

        public event EventHandler StyleChanged;

        public PlotMicroChartStyle();
        private void OnStyleChanged();
        protected virtual void OnStyleChanged(EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAverageLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetControlLine1Color();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetControlLine2Color();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFirstPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHighPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLastPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLowPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetPlotColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetZeroLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAverageLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeControlLine1Color();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeControlLine2Color();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFirstPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeHighPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLastPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLowPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePlotColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeZeroLineColor();

        [Category("Appearance"), Description("Indicates color of chart line .")]
        public Color PlotColor { get; set; }

        [DefaultValue(false), Category("Appearance")]
        public bool DrawAverageLine { get; set; }

        [Category("Columns"), Description("Indicates color of.")]
        public Color AverageLineColor { get; set; }

        [Description("Gets or sets whether zero-line is drawn on chart."), Category("Appearance"), DefaultValue(false)]
        public bool DrawZeroLine { get; set; }

        [Description("Indicates value of the zero line, i.e. where zero line is drawn."), Category("Appearance"), DefaultValue((double) 0.0)]
        public double ZeroLineValue { get; set; }

        [Description("Indicates color of."), Category("Columns")]
        public Color ZeroLineColor { get; set; }

        [Category("Columns"), Description("Indicates color of high point dot on chart..")]
        public Color HighPointColor { get; set; }

        [Description("Indicates color of low point dot on chart."), Category("Columns")]
        public Color LowPointColor { get; set; }

        [Description("Indicates color of first point dot on chart.."), Category("Columns")]
        public Color FirstPointColor { get; set; }

        [Category("Columns"), Description("Indicates color of last point dot on chart.")]
        public Color LastPointColor { get; set; }

        [DefaultValue(false), Description("Indicates whether control line is drawn. Control lines can be used to display for example low and high control bounds for the chart")]
        public bool DrawControlLine1 { get; set; }

        [Category("Columns"), Description("Indicates color of.")]
        public Color ControlLine1Color { get; set; }

        [Description("Indicates the starting value that is used to draw first control line."), DefaultValue((double) 0.0)]
        public double ControlLine1StartValue { get; set; }

        [Description("Indicates the end value that is used to draw first control line."), DefaultValue((double) 0.0)]
        public double ControlLine1EndValue { get; set; }

        [DefaultValue(false), Description("Indicates whether control line is drawn. Control lines can be used to display for example low and high control bounds for the chart")]
        public bool DrawControlLine2 { get; set; }

        [Description("Indicates color of second control line."), Category("Columns")]
        public Color ControlLine2Color { get; set; }

        [DefaultValue((double) 0.0), Description("Indicates the starting value that is used to draw first second line.")]
        public double ControlLine2StartValue { get; set; }

        [Description("Indicates the end value that is used to draw second control line."), DefaultValue((double) 0.0)]
        public double ControlLine2EndValue { get; set; }
    }
}

