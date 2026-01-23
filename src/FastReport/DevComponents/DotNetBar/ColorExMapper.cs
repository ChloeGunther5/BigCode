namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;

    [ToolboxItem(false)]
    public class ColorExMapper
    {
        private ElementStyle m_ElementStyle;
        private string m_ColorProperty = "";

        public ColorExMapper(string colorProperty, ElementStyle style)
        {
            this.m_ColorProperty = colorProperty;
            this.m_ElementStyle = style;
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Drawing.Color Color
        {
            get => 
                (System.Drawing.Color) TypeDescriptor.GetProperties(this.m_ElementStyle)[this.m_ColorProperty].GetValue(this.m_ElementStyle);
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)[this.m_ColorProperty].SetValue(this.m_ElementStyle, value);
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public byte Alpha
        {
            get => 
                ((System.Drawing.Color) TypeDescriptor.GetProperties(this.m_ElementStyle)[this.m_ColorProperty].GetValue(this.m_ElementStyle)).A;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)[this.m_ColorProperty].SetValue(this.m_ElementStyle, System.Drawing.Color.FromArgb(value, this.Color));
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eColorSchemePart ColorSchemePart
        {
            get => 
                (eColorSchemePart) TypeDescriptor.GetProperties(this.m_ElementStyle)[this.m_ColorProperty + "SchemePart"].GetValue(this.m_ElementStyle);
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)[this.m_ColorProperty + "SchemePart"].SetValue(this.m_ElementStyle, value);
        }
    }
}

