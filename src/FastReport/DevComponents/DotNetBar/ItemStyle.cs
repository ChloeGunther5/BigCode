namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Xml;

    [ToolboxItem(false), TypeConverter(typeof(ExpandableObjectConverter))]
    public class ItemStyle : ICloneable
    {
        private const eBorderSide DEFAULT_BORDERSIDE = eBorderSide.All;
        private const int DEFAULT_CORNER_DIAMETER = 8;
        private ColorEx m_BackColor1;
        private ColorEx m_BackColor2;
        private int m_GradientAngle;
        private ColorEx m_ForeColor;
        private System.Drawing.Font m_Font;
        private Image m_BackgroundImage;
        private eBackgroundImagePosition m_BackgroundImagePosition;
        private byte m_BackgroundImageAlpha;
        private bool m_WordWrap;
        private StringAlignment m_Alignment;
        private StringAlignment m_LineAlignment;
        private StringTrimming m_TextTrimming;
        private eBorderType m_Border;
        private eBorderSide m_BorderSide;
        private int m_BorderWidth;
        private ColorEx m_BorderColor;
        private bool m_Custom;
        private DashStyle m_BorderDashStyle;
        private int m_MarginLeft;
        private int m_MarginRight;
        private int m_MarginTop;
        private int m_MarginBottom;
        private bool m_VerticalText;
        private EventHandler VisualPropertyChanged;
        private eCornerType m_CornerType;
        private int m_CornerDiameter;
        private bool _UseMnemonic;

        internal event EventHandler VisualPropertyChanged;

        public ItemStyle();
        private void AdjustRectangleForBorder(ref Rectangle rPath);
        internal void ApplyColorScheme(ColorScheme cs);
        internal void ApplyStyle(ItemStyle style);
        public object Clone();
        private void ColorChanged(object sender, EventArgs e);
        internal void Deserialize(XmlElement styleElement);
        private GraphicsPath GetPath(Rectangle clientRectangle);
        internal Region GetRegion(Rectangle clientRectangle);
        internal eTextFormat GetTextFormat();
        private void InvokeVisualPropertyChanged();
        public void Paint(Graphics g, Rectangle r);
        public void Paint(Graphics g, Rectangle r, string text, Rectangle textRect, System.Drawing.Font font);
        public void Paint(Graphics g, Rectangle r, string text, Rectangle textRect, System.Drawing.Font font, Point[] borderShape);
        public void PaintText(Graphics g, string text, Rectangle textRect, System.Drawing.Font font);
        public void ResetBackColor1();
        public void ResetBackColor2();
        public void ResetBackgroundImage();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBorderColor();
        internal void Serialize(XmlElement styleElement);
        internal void SetBackColor1(ColorEx c);
        internal void SetBackColor2(ColorEx c);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor1();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor2();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeForeColor();

        internal bool Custom { get; set; }

        [Browsable(false), DefaultValue(false)]
        public bool VerticalText { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), NotifyParentProperty(true), Browsable(true), Category("Style"), DevCoBrowsable(true), Description("Gets or sets a background color or starting color for gradient background.")]
        public ColorEx BackColor1 { get; }

        [Browsable(true), NotifyParentProperty(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true), Category("Style"), Description("Gets or sets a background color or ending color for gradient background.")]
        public ColorEx BackColor2 { get; }

        [Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Description("Gets or sets a text color.")]
        public ColorEx ForeColor { get; }

        [Description("Gets or sets the gradient angle."), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), DefaultValue(0)]
        public int GradientAngle { get; set; }

        [Description("Gets or sets the style Font"), DevCoBrowsable(true), DefaultValue((string) null), Browsable(true), NotifyParentProperty(true), Category("Style")]
        public System.Drawing.Font Font { get; set; }

        [Description("Gets or sets a value that determines whether text is displayed in multiple lines or one long line."), NotifyParentProperty(true), DefaultValue(false), DevCoBrowsable(true), Browsable(true), Category("Style")]
        public bool WordWrap { get; set; }

        [DefaultValue(0), Browsable(true), DevCoBrowsable(true), Category("Style"), Description("Specifies alignment of the text.")]
        public StringAlignment Alignment { get; set; }

        [NotifyParentProperty(true), Browsable(true), DevCoBrowsable(true), Description("Specifies alignment of the text."), Category("Style"), DefaultValue(1)]
        public StringAlignment LineAlignment { get; set; }

        [Description("Specifies how to trim characters when text does not fit."), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), DefaultValue(3)]
        public StringTrimming TextTrimming { get; set; }

        [Category("Style"), DefaultValue((string) null), Description("Specifies background image."), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), DevCoBrowsable(true), NotifyParentProperty(true), Browsable(true)]
        public Image BackgroundImage { get; set; }

        [Description("Specifies background image position when container is larger than image."), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), DefaultValue(0)]
        public eBackgroundImagePosition BackgroundImagePosition { get; set; }

        [Browsable(true), Description("Specifies the transparency of background image."), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), DefaultValue((byte) 0xff)]
        public byte BackgroundImageAlpha { get; set; }

        [Category("Style"), Description("Indicates corner type."), DevCoBrowsable(true), Browsable(true), NotifyParentProperty(true), DefaultValue(1)]
        public eCornerType CornerType { get; set; }

        [Browsable(true), DefaultValue(8), Description("Indicates diameter in pixels of the corner type rounded or diagonal."), NotifyParentProperty(true), Category("Style"), DevCoBrowsable(true)]
        public int CornerDiameter { get; set; }

        [Description("Specifies the border type."), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), DefaultValue(0)]
        public eBorderType Border { get; set; }

        [Browsable(true), Description("Indicates dash style for single line border type."), DevCoBrowsable(true), DefaultValue(0), NotifyParentProperty(true), Category("Style")]
        public DashStyle BorderDashStyle { get; set; }

        [Browsable(true), Category("Style"), NotifyParentProperty(true), DefaultValue(15), Description("Specifies border sides that are displayed."), DevCoBrowsable(true)]
        public eBorderSide BorderSide { get; set; }

        [Description("Specifies the border color."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style")]
        public ColorEx BorderColor { get; }

        [Description("Specifies the line tickness of single line border."), DefaultValue(1), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style")]
        public int BorderWidth { get; set; }

        [Description("Specifies left text margin."), Browsable(true), DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), DefaultValue(0)]
        public int MarginLeft { get; set; }

        [DefaultValue(0), Description("Specifies right text margin."), Browsable(true), DevCoBrowsable(true), Category("Style"), NotifyParentProperty(true)]
        public int MarginRight { get; set; }

        [DefaultValue(0), Description("Specifies top text margin."), Browsable(true), DevCoBrowsable(true), Category("Style"), NotifyParentProperty(true)]
        public int MarginTop { get; set; }

        [NotifyParentProperty(true), Description("Specifies bottom text margin."), Browsable(true), DevCoBrowsable(true), Category("Style"), DefaultValue(0)]
        public int MarginBottom { get; set; }

        internal System.Drawing.StringFormat StringFormat { get; }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether the control interprets an ampersand character (&) in the control's Text property to be an access key prefix character.")]
        public bool UseMnemonic { get; set; }

        internal ThemeTextFormat ThemeStringFormat { get; }
    }
}

