namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false), TypeConverter(typeof(ExpandableObjectConverter))]
    public class TabColors
    {
        private EventHandler ColorChanged;
        private Color m_BackColor;
        private Color m_BackColor2;
        private int m_BackColorGradientAngle;
        private Color m_LightBorderColor;
        private Color m_DarkBorderColor;
        private Color m_BorderColor;
        private Color m_TextColor;
        private BackgroundColorBlendCollection m_BackgroundColorBlend;

        public event EventHandler ColorChanged;

        public TabColors();
        private void Refresh();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBackColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBackColor2();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBorderColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDarkBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetLightBorderColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeBackColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeBorderColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDarkBorderColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLightBorderColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor();

        [Category("Style"), Description("Indicates the inactive tab background color."), Browsable(true)]
        public Color BackColor { get; set; }

        [Browsable(true), Category("Style"), Description("Indicates the inactive tab target gradient background color.")]
        public Color BackColor2 { get; set; }

        [DefaultValue(90), Browsable(true), Description("Indicates the gradient angle."), Category("Style")]
        public int BackColorGradientAngle { get; set; }

        [Browsable(true), Description("Collection that defines the multicolor gradient background."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public BackgroundColorBlendCollection BackgroundColorBlend { get; }

        [Browsable(true), Description("Indicates the inactive tab light border color."), Category("Style")]
        public Color LightBorderColor { get; set; }

        [Category("Style"), Description("Indicates the inactive tab dark border color."), Browsable(true)]
        public Color DarkBorderColor { get; set; }

        [Browsable(true), Category("Style"), Description("Indicates the inactive tab border color.")]
        public Color BorderColor { get; set; }

        [Description("Indicates the inactive tab text color."), Browsable(true), Category("Style")]
        public Color TextColor { get; set; }
    }
}

