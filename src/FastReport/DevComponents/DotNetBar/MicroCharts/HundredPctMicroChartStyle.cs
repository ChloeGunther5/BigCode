namespace FastReport.DevComponents.DotNetBar.MicroCharts
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;

    [TypeConverter(typeof(ExpandableObjectConverter)), ToolboxItem(false), DesignTimeVisible(false)]
    public class HundredPctMicroChartStyle
    {
        private List<Color> _BarColors;
        private EventHandler StyleChanged;
        private int _MinBarWidth;
        private Color _BarOutlineColor;

        public event EventHandler StyleChanged;

        public HundredPctMicroChartStyle();
        private void OnStyleChanged();
        protected virtual void OnStyleChanged(EventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBarOutlineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBarOutlineColor();

        [DefaultValue(2), Category("Appearance"), Description("Indicates minimum single bar width.")]
        public int MinBarSize { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<Color> BarColors { get; }

        [Category("Appearance"), Description("Indicates color of slice outline.")]
        public Color BarOutlineColor { get; set; }
    }
}

