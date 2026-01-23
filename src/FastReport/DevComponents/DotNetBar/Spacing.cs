namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;

    [ToolboxItem(false), TypeConverter(typeof(ExpandableObjectConverter))]
    public class Spacing
    {
        private EventHandler SpacingChanged;
        private int m_Left;
        private int m_Right;
        private int m_Top;
        private int m_Bottom;

        public event EventHandler SpacingChanged;

        private void OnSpacingChanged();

        [DefaultValue(0), Browsable(true), DevCoSerialize, Description("Indicates the amount of the space on the left side.")]
        public int Left { get; set; }

        [Browsable(true), DevCoSerialize, DefaultValue(0), Description("Indicates the amount of the space on the right side.")]
        public int Right { get; set; }

        [DevCoSerialize, Browsable(true), DefaultValue(0), Description("Indicates the amount of the space on the top.")]
        public int Top { get; set; }

        [DefaultValue(0), Browsable(true), Description("Indicates the amount of the space on the bottom."), DevCoSerialize]
        public int Bottom { get; set; }

        [Browsable(false)]
        public int Horizontal { get; }

        [Browsable(false)]
        public int Vertical { get; }

        [Browsable(false)]
        public bool IsEmpty { get; }
    }
}

