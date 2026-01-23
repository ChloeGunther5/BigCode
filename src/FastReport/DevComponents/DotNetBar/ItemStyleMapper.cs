namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;

    [ToolboxItem(false)]
    public class ItemStyleMapper
    {
        private ElementStyle m_ElementStyle;
        private ColorExMapper m_BackColor1;
        private ColorExMapper m_BackColor2;
        private ColorExMapper m_ForeColor;
        private ColorExMapper m_BorderColor;

        public ItemStyleMapper(ElementStyle style)
        {
            this.m_ElementStyle = style;
            this.m_BackColor1 = new ColorExMapper("BackColor", style);
            this.m_BackColor2 = new ColorExMapper("BackColor2", style);
            this.m_ForeColor = new ColorExMapper("TextColor", style);
            this.m_BorderColor = new ColorExMapper("BorderColor", style);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false)]
        public ColorExMapper BackColor1 =>
            this.m_BackColor1;

        [DevCoBrowsable(false), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ColorExMapper BackColor2 =>
            this.m_BackColor2;

        [DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ColorExMapper ForeColor =>
            this.m_ForeColor;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DevCoBrowsable(false)]
        public int GradientAngle
        {
            get => 
                this.m_ElementStyle.BackColorGradientAngle;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BackColorGradientAngle"].SetValue(this.m_ElementStyle, value);
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Drawing.Font Font
        {
            get => 
                this.m_ElementStyle.Font;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["Font"].SetValue(this.m_ElementStyle, value);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false)]
        public bool WordWrap
        {
            get => 
                this.m_ElementStyle.WordWrap;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["WordWrap"].SetValue(this.m_ElementStyle, value);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false), Browsable(false)]
        public StringAlignment Alignment
        {
            get => 
                (StringAlignment) this.m_ElementStyle.TextAlignment;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["TextAlignment"].SetValue(this.m_ElementStyle, (eStyleTextAlignment) value);
        }

        [DevCoBrowsable(false), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public StringAlignment LineAlignment
        {
            get => 
                (StringAlignment) this.m_ElementStyle.TextLineAlignment;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["TextLineAlignment"].SetValue(this.m_ElementStyle, (eStyleTextAlignment) value);
        }

        [DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public StringTrimming TextTrimming
        {
            get => 
                (StringTrimming) this.m_ElementStyle.TextTrimming;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["TextTrimming"].SetValue(this.m_ElementStyle, (eStyleTextTrimming) value);
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Image BackgroundImage
        {
            get => 
                this.m_ElementStyle.BackgroundImage;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BackgroundImage"].SetValue(this.m_ElementStyle, value);
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eBackgroundImagePosition BackgroundImagePosition
        {
            get => 
                (eBackgroundImagePosition) this.m_ElementStyle.BackgroundImagePosition;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BackgroundImagePosition"].SetValue(this.m_ElementStyle, (eStyleBackgroundImage) value);
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false)]
        public byte BackgroundImageAlpha
        {
            get => 
                this.m_ElementStyle.BackgroundImageAlpha;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BackgroundImageAlpha"].SetValue(this.m_ElementStyle, value);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DevCoBrowsable(false)]
        public eCornerType CornerType
        {
            get => 
                this.m_ElementStyle.CornerType;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["CornerType"].SetValue(this.m_ElementStyle, value);
        }

        [DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int CornerDiameter
        {
            get => 
                this.m_ElementStyle.CornerDiameter;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["CornerDiameter"].SetValue(this.m_ElementStyle, value);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DevCoBrowsable(false)]
        public eBorderType Border
        {
            get => 
                eBorderType.None;
            set
            {
                eStyleBorderType none = eStyleBorderType.None;
                if (value != eBorderType.None)
                {
                    none = eStyleBorderType.Solid;
                }
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderLeft"].SetValue(this.m_ElementStyle, none);
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderTop"].SetValue(this.m_ElementStyle, none);
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderRight"].SetValue(this.m_ElementStyle, none);
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderBottom"].SetValue(this.m_ElementStyle, none);
            }
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DashStyle BorderDashStyle
        {
            get => 
                DashStyle.Solid;
            set
            {
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false)]
        public FastReport.DevComponents.DotNetBar.eBorderSide BorderSide
        {
            get => 
                FastReport.DevComponents.DotNetBar.eBorderSide.None;
            set
            {
                if ((value & FastReport.DevComponents.DotNetBar.eBorderSide.Left) == FastReport.DevComponents.DotNetBar.eBorderSide.Left)
                {
                    TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderLeft"].SetValue(this.m_ElementStyle, eStyleBorderType.Solid);
                }
                else
                {
                    TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderLeft"].SetValue(this.m_ElementStyle, eStyleBorderType.None);
                }
                if ((value & FastReport.DevComponents.DotNetBar.eBorderSide.Right) == FastReport.DevComponents.DotNetBar.eBorderSide.Right)
                {
                    TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderRight"].SetValue(this.m_ElementStyle, eStyleBorderType.Solid);
                }
                else
                {
                    TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderRight"].SetValue(this.m_ElementStyle, eStyleBorderType.None);
                }
                if ((value & FastReport.DevComponents.DotNetBar.eBorderSide.Top) == FastReport.DevComponents.DotNetBar.eBorderSide.Top)
                {
                    TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderTop"].SetValue(this.m_ElementStyle, eStyleBorderType.Solid);
                }
                else
                {
                    TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderTop"].SetValue(this.m_ElementStyle, eStyleBorderType.None);
                }
                if ((value & FastReport.DevComponents.DotNetBar.eBorderSide.Bottom) == FastReport.DevComponents.DotNetBar.eBorderSide.Bottom)
                {
                    TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderBottom"].SetValue(this.m_ElementStyle, eStyleBorderType.Solid);
                }
                else
                {
                    TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderBottom"].SetValue(this.m_ElementStyle, eStyleBorderType.None);
                }
            }
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ColorExMapper BorderColor =>
            this.m_BorderColor;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false), Browsable(false)]
        public int BorderWidth
        {
            get => 
                this.m_ElementStyle.BorderLeftWidth;
            set
            {
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderLeftWidth"].SetValue(this.m_ElementStyle, value);
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderTopWidth"].SetValue(this.m_ElementStyle, value);
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderRightWidth"].SetValue(this.m_ElementStyle, value);
                TypeDescriptor.GetProperties(this.m_ElementStyle)["BorderBottomWidth"].SetValue(this.m_ElementStyle, value);
            }
        }

        [DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int MarginLeft
        {
            get => 
                this.m_ElementStyle.MarginLeft;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["MarginLeft"].SetValue(this.m_ElementStyle, value);
        }

        [Browsable(false), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int MarginRight
        {
            get => 
                this.m_ElementStyle.MarginRight;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["MarginRight"].SetValue(this.m_ElementStyle, value);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DevCoBrowsable(false), Browsable(false)]
        public int MarginTop
        {
            get => 
                this.m_ElementStyle.MarginTop;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["MarginTop"].SetValue(this.m_ElementStyle, value);
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), DevCoBrowsable(false)]
        public int MarginBottom
        {
            get => 
                this.m_ElementStyle.MarginBottom;
            set => 
                TypeDescriptor.GetProperties(this.m_ElementStyle)["MarginBottom"].SetValue(this.m_ElementStyle, value);
        }
    }
}

