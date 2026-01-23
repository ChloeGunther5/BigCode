namespace FastReport.DevComponents.AdvTree
{
    using System;
    using System.ComponentModel;

    [TypeConverter(typeof(ExpandableObjectConverter)), ToolboxItem(false), DesignTimeVisible(false)]
    public class ColumnWidth
    {
        private int m_Relative;
        private int m_Absolute;
        private EventHandler WidthChanged;
        private bool _AutoSize;
        private bool _AutoSizeMinHeader;
        private int _AutoSizeWidth;

        internal event EventHandler WidthChanged;

        internal int GetWidth(int containerWidth);
        private void OnSizeChanged();
        internal void SetAbsolute(int value);
        internal void SetAutoSize(bool autoSize);
        internal void SetAutoSizeWidth(int value);

        [DefaultValue(0), Description("Gets or sets relative width in percent. Valid values are between 1-100 with 0 indicating that absolute width will be used."), Browsable(true)]
        public int Relative { get; set; }

        [Description("Gets or sets the absolute width of the column in pixels."), DefaultValue(0), Browsable(true)]
        public int Absolute { get; set; }

        [Description("Indicates whether column is sized based on the content."), DefaultValue(false)]
        public bool AutoSize { get; set; }

        [DefaultValue(false), Description("Indicates whether column auto-width is set to minimum of the column header text width. Applies to AutoSize=true only.")]
        public bool AutoSizeMinHeader { get; set; }

        [Browsable(false)]
        public int AutoSizeWidth { get; }
    }
}

