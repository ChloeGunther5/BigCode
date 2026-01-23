namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    [TypeConverter(typeof(ExpandableObjectConverter)), Description("Clock Hand Style")]
    public class ClockHandStyleData : INotifyPropertyChanged
    {
        private bool _DrawOverCap;
        private ColorData _HandColor;
        private eHandStyles _HandStyle;
        private float _Length;
        private float _Width;
        private PropertyChangedEventHandler PropertyChanged;

        public event PropertyChangedEventHandler PropertyChanged;

        public ClockHandStyleData();
        public ClockHandStyleData(eHandStyles handStyle, float length, float width);
        private void ColorPropertyChanged(object sender, PropertyChangedEventArgs e);
        public virtual bool ContainsPoint(RectangleF boundingRect, float angle, Point pt);
        public GraphicsPath GenerateHandPath(RectangleF boundingRect, float angle);
        protected virtual void OnPropertyChanged(PropertyChangedEventArgs e);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetHandColor();

        [Description("Indicates whether the hand is drawn over the cap."), DefaultValue(false), Category("Appearance")]
        public bool DrawOverCap { get; set; }

        [Description("The hand color data for this hand."), Category("Appearance")]
        public ColorData HandColor { get; set; }

        [Category("Appearance"), Description("The hand style for this clock hand."), DefaultValue(0)]
        public eHandStyles HandStyle { get; set; }

        [Description("The length of this clock hand as a percentage value ranging from 0.0 to 1.0, with 1.0 being half the width/height of the bounding rectangle."), DefaultValue((float) 1f), Category("Appearance")]
        public float Length { get; set; }

        [Category("Appearance"), DefaultValue((float) 0.1f), Description("The width of this clock hand as a percentage value ranging from 0.0 to 1.0, with 1.0 being half the width/height of the bounding rectangle.")]
        public float Width { get; set; }
    }
}

