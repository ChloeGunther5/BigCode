namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [TypeConverter(typeof(ExpandableObjectConverter)), DesignTimeVisible(false), ToolboxItem(false)]
    public class BarMicroChartStyle
    {
        private EventHandler StyleChanged;
        private int _MinBarWidth;
        private Color _PositiveBarColor;
        private Color _NegativeBarColor;
        private bool _DrawAverageLine;
        private double _ZeroLineValue;
        private Color _LowPointBarColor;
        private Color _HighPointBarColor;

        public event EventHandler StyleChanged;

        public BarMicroChartStyle();
        private void OnStyleChanged();
        protected virtual void OnStyleChanged(EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHighPointBarColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLowPointBarColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetNegativeBarColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetPositiveBarColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeHighPointBarColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLowPointBarColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeNegativeBarColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePositiveBarColor();

        [Category("Appearance"), Description("Indicates minimum single bar width."), DefaultValue(2)]
        public int MinBarSize { get; set; }

        [Description("Indicates color of positive bar value."), Category("Appearance")]
        public Color PositiveBarColor { get; set; }

        [Description("Indicates color of negative bar value."), Category("Appearance")]
        public Color NegativeBarColor { get; set; }

        [Category("Appearance"), DefaultValue(false)]
        public bool DrawAverageLine { get; set; }

        [Category("Appearance"), DefaultValue((double) 0.0), Description("Indicates value of the zero line, i.e. pivot point that determines negative and positive values.")]
        public double ZeroLineValue { get; set; }

        [Category("Columns"), Description("Indicates color of lowest bar on graph.")]
        public Color LowPointBarColor { get; set; }

        [Description("Indicates color of highest value bar on graph.."), Category("Columns")]
        public Color HighPointBarColor { get; set; }
    }
}

