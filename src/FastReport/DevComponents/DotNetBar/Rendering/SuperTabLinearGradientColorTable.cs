namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    [TypeConverter(typeof(SuperTabLinearGradientColorTableConvertor))]
    public class SuperTabLinearGradientColorTable
    {
        private EventHandler<EventArgs> ColorTableChanged;
        private Color[] _Colors;
        private float[] _Positions;
        private int _GradientAngle;
        private bool? _AdaptiveGradient;

        [Description("Event raised when the SuperTabLinearGradientColorTable is changed")]
        public event EventHandler<EventArgs> ColorTableChanged;

        public SuperTabLinearGradientColorTable();
        public SuperTabLinearGradientColorTable(Color color);
        public SuperTabLinearGradientColorTable(Color start, Color end);
        public SuperTabLinearGradientColorTable(Color[] colors, float[] positions);
        public SuperTabLinearGradientColorTable(Color start, Color end, int gradient);
        public object Clone();
        public Brush GetBrush(Rectangle r);
        public Brush GetBrush(Rectangle r, int angle);
        private ColorBlend GetColorBlend();
        public BackgroundColorBlendCollection GetColorBlendCollection();
        protected void OnColorTableChanged();

        [Description("Indicates the Gradient Colors."), Browsable(true), DefaultValue((string) null), NotifyParentProperty(true)]
        public Color[] Colors { get; set; }

        [Browsable(true), Description("Indicates the Gradient Color Positions."), DefaultValue((string) null), NotifyParentProperty(true)]
        public float[] Positions { get; set; }

        [Description("Indicates the Gradient angle."), Browsable(true), DefaultValue(90), NotifyParentProperty(true)]
        public int GradientAngle { get; set; }

        [Description("Indicates whether the Gradient will adapt to changes in the TabAlignment."), DefaultValue((string) null), NotifyParentProperty(true), Browsable(true)]
        public bool? AdaptiveGradient { get; set; }

        [Browsable(false)]
        public bool IsEmpty { get; }
    }
}

