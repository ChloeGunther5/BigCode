namespace FastReport.DevComponents.Editors.DateTimeAdv
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [TypeConverter(typeof(ExpandableObjectConverter)), ToolboxItem(false), DesignTimeVisible(false)]
    public class DateAppearanceDescription
    {
        private BaseItem _Parent;
        private bool _IsBold;
        private Color _BackColor;
        private Color _BackColor2;
        private int _BackColorGradientAngle;
        private Color _TextColor;
        private Color _BorderColor;
        private bool _Selectable;

        public DateAppearanceDescription();
        public DateAppearanceDescription(BaseItem parent);
        public void ApplyTo(DateAppearanceDescription desc);
        private void Refresh();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor();

        [Description("Indicates whether text is drawn using bold font."), DefaultValue(false)]
        public bool IsBold { get; set; }

        [Description("Indicates background color for the marked day."), Category("Colors")]
        public Color BackColor { get; set; }

        [Category("Colors"), Description("Indicates background target gradient color for the marked date.")]
        public Color BackColor2 { get; set; }

        [DefaultValue(90), Description("Indicates background gradient fill angle.")]
        public int BackColorGradientAngle { get; set; }

        [Category("Colors"), Description("Indicates text color for the marked date.")]
        public Color TextColor { get; set; }

        [Browsable(false)]
        public bool IsCustomized { get; }

        internal BaseItem Parent { get; set; }

        [Description("Indicates borderColor color."), Category("Colors")]
        public Color BorderColor { get; set; }

        [Description("Indicates whether day marked is selectable by end user."), DefaultValue(true)]
        public bool Selectable { get; set; }
    }
}

