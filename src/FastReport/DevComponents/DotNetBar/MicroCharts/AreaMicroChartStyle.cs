namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [TypeConverter(typeof(ExpandableObjectConverter)), DesignTimeVisible(false), ToolboxItem(false)]
    public class AreaMicroChartStyle
    {
        private EventHandler StyleChanged;
        private double _ZeroLineValue;
        private Color _AreaColor;
        private Color _HighPointColor;
        private Color _LowPointColor;
        private Color _FirstPointColor;
        private Color _LastPointColor;

        public event EventHandler StyleChanged;

        public AreaMicroChartStyle();
        private void OnStyleChanged();
        protected virtual void OnStyleChanged(EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetAreaColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFirstPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHighPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLastPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLowPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeAreaColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFirstPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeHighPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLastPointColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLowPointColor();

        [Description("Indicates value of the zero line, i.e. where zero line is drawn."), DefaultValue((double) 0.0), Category("Appearance")]
        public double ZeroLineValue { get; set; }

        [Category("Columns"), Description("Indicates chart area color.")]
        public Color AreaColor { get; set; }

        [Category("Columns"), Description("Indicates color of high point dot on chart..")]
        public Color HighPointColor { get; set; }

        [Description("Indicates color of low point dot on chart."), Category("Columns")]
        public Color LowPointColor { get; set; }

        [Category("Columns"), Description("Indicates color of first point dot on chart..")]
        public Color FirstPointColor { get; set; }

        [Description("Indicates color of last point dot on chart."), Category("Columns")]
        public Color LastPointColor { get; set; }
    }
}

