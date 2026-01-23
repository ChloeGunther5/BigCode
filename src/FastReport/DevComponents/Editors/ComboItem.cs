namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.DotNetBar.Controls;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Windows.Forms;

    [DesignTimeVisible(false), ToolboxItem(false)]
    public class ComboItem : Component
    {
        private string m_Text;
        private int m_ImageIndex;
        private System.Drawing.Image m_Image;
        private StringFormat m_TextFormat;
        private HorizontalAlignment m_ImagePosition;
        private string m_FontName;
        private System.Drawing.FontStyle m_FontStyle;
        private float m_FontSize;
        private Color m_ForeColor;
        private Color m_BackColor;
        private object m_Tag;
        internal ComboBoxEx m_ComboBox;
        internal bool IsFontItem;
        private object _Value;

        public ComboItem();
        public ComboItem(string text);
        public ComboItem(string text, Color foreColor);
        public ComboItem(string text, System.Drawing.Image image);
        public ComboItem(string text, Color foreColor, Color backColor);
        protected override void Dispose(bool disposing);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeForeColor();
        public override string ToString();

        [Browsable(true), DefaultValue(""), Localizable(true)]
        public string Text { get; set; }

        [Editor("FastReport.DevComponents.DotNetBar.Design.ImageIndexEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue(-1), TypeConverter(typeof(ImageIndexConverter)), Localizable(true)]
        public int ImageIndex { get; set; }

        [DefaultValue(0)]
        public StringAlignment TextAlignment { get; set; }

        [DefaultValue(0)]
        public StringAlignment TextLineAlignment { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public StringFormat TextFormat { get; set; }

        [DefaultValue(0)]
        public HorizontalAlignment ImagePosition { get; set; }

        [DefaultValue("")]
        public string FontName { get; set; }

        public Color ForeColor { get; set; }

        public Color BackColor { get; set; }

        [DefaultValue(0)]
        public System.Drawing.FontStyle FontStyle { get; set; }

        [DefaultValue((float) 8f)]
        public float FontSize { get; set; }

        [DefaultValue((string) null), Localizable(true)]
        public System.Drawing.Image Image { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public object Tag { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public System.Windows.Forms.ImageList ImageList { get; }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public ComboBoxEx Parent { get; }

        [Localizable(true), Category("Data"), TypeConverter(typeof(StringConverter)), DefaultValue((string) null)]
        public object Value { get; set; }
    }
}

