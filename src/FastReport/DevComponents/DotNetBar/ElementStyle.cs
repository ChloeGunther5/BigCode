namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.AdvTree;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Threading;

    [TypeConverter(typeof(ExpandableObjectConverter)), ToolboxItem(false), DesignTimeVisible(false)]
    public class ElementStyle : IComponent, IDisposable
    {
        private const int DEFAULT_CORNER_DIAMETER = 8;
        private EventHandler StyleChanged;
        private EventHandler Disposed;
        private Color m_BackColor;
        private eColorSchemePart m_BackColorSchemePart;
        private Color m_BackColor2;
        private eColorSchemePart m_BackColor2SchemePart;
        private int m_BackColorGradientAngle;
        private Image m_BackgroundImage;
        private FastReport.DevComponents.DotNetBar.eStyleBackgroundImage m_BackgroundImagePosition;
        private byte m_BackgroundImageAlpha;
        private eGradientType m_BackColorGradientType;
        private System.Drawing.Font m_Font;
        private bool m_WordWrap;
        private eStyleTextAlignment m_TextAlignment;
        private eStyleTextAlignment m_TextLineAlignment;
        private FastReport.DevComponents.DotNetBar.eStyleTextTrimming m_TextTrimming;
        private Color m_TextColor;
        private eColorSchemePart m_TextColorSchemePart;
        private Color m_TextShadowColor;
        private eColorSchemePart m_TextShadowColorSchemePart;
        private Point m_TextShadowOffset;
        private int m_MarginLeft;
        private int m_MarginRight;
        private int m_MarginTop;
        private int m_MarginBottom;
        private int m_PaddingLeft;
        private int m_PaddingRight;
        private int m_PaddingTop;
        private int m_PaddingBottom;
        private eStyleBorderType m_BorderLeft;
        private eStyleBorderType m_BorderRight;
        private eStyleBorderType m_BorderTop;
        private eStyleBorderType m_BorderBottom;
        private Color m_BorderColor;
        private eColorSchemePart m_BorderColorSchemePart;
        private Color m_BorderColor2;
        private eColorSchemePart m_BorderColor2SchemePart;
        private int m_BorderGradientAngle;
        private Color m_BorderColorLight;
        private eColorSchemePart m_BorderColorLightSchemePart;
        private Color m_BorderColorLight2;
        private eColorSchemePart m_BorderColorLight2SchemePart;
        private int m_BorderLightGradientAngle;
        private Color m_BorderLeftColor;
        private eColorSchemePart m_BorderLeftColorSchemePart;
        private Color m_BorderRightColor;
        private eColorSchemePart m_BorderRightColorSchemePart;
        private Color m_BorderTopColor;
        private eColorSchemePart m_BorderTopColorSchemePart;
        private Color m_BorderBottomColor;
        private eColorSchemePart m_BorderBottomColorSchemePart;
        private int m_BorderLeftWidth;
        private int m_BorderRightWidth;
        private int m_BorderTopWidth;
        private int m_BorderBottomWidth;
        private eCornerType m_CornerType;
        private eCornerType m_CornerTypeTopLeft;
        private eCornerType m_CornerTypeTopRight;
        private eCornerType m_CornerTypeBottomLeft;
        private eCornerType m_CornerTypeBottomRight;
        private int m_CornerDiameter;
        private System.Drawing.Size m_Size;
        private bool m_SizeChanged;
        private string m_Name;
        private string m_Description;
        private int m_MaximumHeight;
        private ISite m_ComponentSite;
        private bool m_DesignMode;
        private ColorScheme m_ColorScheme;
        private BackgroundColorBlendCollection m_BackColorBlend;
        private string m_Class;
        private bool m_FreezeEvents;
        private eOrientation m_TextOrientation;
        private bool _UseMnemonic;
        private bool _HideMnemonic;
        internal bool _DisposeBackgroundImage;
        private int m_MaximumWidth;
        private ElementStyleCollection m_Parent;
        private FastReport.DevComponents.AdvTree.AdvTree m_TreeControl;

        [Description("Occurs when component is Disposed.")]
        public event EventHandler Disposed
        {
            add
            {
                EventHandler disposed = this.Disposed;
                while (true)
                {
                    EventHandler comparand = disposed;
                    EventHandler handler3 = comparand + value;
                    disposed = Interlocked.CompareExchange<EventHandler>(ref this.Disposed, handler3, comparand);
                    if (ReferenceEquals(disposed, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler disposed = this.Disposed;
                while (true)
                {
                    EventHandler comparand = disposed;
                    EventHandler handler3 = comparand - value;
                    disposed = Interlocked.CompareExchange<EventHandler>(ref this.Disposed, handler3, comparand);
                    if (ReferenceEquals(disposed, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler StyleChanged
        {
            add
            {
                EventHandler styleChanged = this.StyleChanged;
                while (true)
                {
                    EventHandler comparand = styleChanged;
                    EventHandler handler3 = comparand + value;
                    styleChanged = Interlocked.CompareExchange<EventHandler>(ref this.StyleChanged, handler3, comparand);
                    if (ReferenceEquals(styleChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler styleChanged = this.StyleChanged;
                while (true)
                {
                    EventHandler comparand = styleChanged;
                    EventHandler handler3 = comparand - value;
                    styleChanged = Interlocked.CompareExchange<EventHandler>(ref this.StyleChanged, handler3, comparand);
                    if (ReferenceEquals(styleChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ElementStyle()
        {
            this.m_BackColor = Color.Empty;
            this.m_BackColorSchemePart = eColorSchemePart.None;
            this.m_BackColor2 = Color.Empty;
            this.m_BackColor2SchemePart = eColorSchemePart.None;
            this.m_BackgroundImageAlpha = 0xff;
            this.m_TextLineAlignment = eStyleTextAlignment.Center;
            this.m_TextTrimming = FastReport.DevComponents.DotNetBar.eStyleTextTrimming.EllipsisCharacter;
            this.m_TextColor = Color.Empty;
            this.m_TextColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowColor = Color.Empty;
            this.m_TextShadowColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowOffset = Point.Empty;
            this.m_BorderColor = Color.Empty;
            this.m_BorderColorSchemePart = eColorSchemePart.None;
            this.m_BorderColor2 = Color.Empty;
            this.m_BorderColor2SchemePart = eColorSchemePart.None;
            this.m_BorderGradientAngle = 90;
            this.m_BorderColorLight = Color.Empty;
            this.m_BorderColorLightSchemePart = eColorSchemePart.None;
            this.m_BorderColorLight2 = Color.Empty;
            this.m_BorderColorLight2SchemePart = eColorSchemePart.None;
            this.m_BorderLightGradientAngle = 90;
            this.m_BorderLeftColor = Color.Empty;
            this.m_BorderLeftColorSchemePart = eColorSchemePart.None;
            this.m_BorderRightColor = Color.Empty;
            this.m_BorderRightColorSchemePart = eColorSchemePart.None;
            this.m_BorderTopColor = Color.Empty;
            this.m_BorderTopColorSchemePart = eColorSchemePart.None;
            this.m_BorderBottomColor = Color.Empty;
            this.m_BorderBottomColorSchemePart = eColorSchemePart.None;
            this.m_CornerType = eCornerType.Square;
            this.m_CornerDiameter = 8;
            this.m_Size = System.Drawing.Size.Empty;
            this.m_SizeChanged = true;
            this.m_Name = "";
            this.m_Description = "";
            this.m_BackColorBlend = new BackgroundColorBlendCollection();
            this.m_Class = "";
            this.m_BackColorBlend.Parent = this;
        }

        public ElementStyle(Color textColor)
        {
            this.m_BackColor = Color.Empty;
            this.m_BackColorSchemePart = eColorSchemePart.None;
            this.m_BackColor2 = Color.Empty;
            this.m_BackColor2SchemePart = eColorSchemePart.None;
            this.m_BackgroundImageAlpha = 0xff;
            this.m_TextLineAlignment = eStyleTextAlignment.Center;
            this.m_TextTrimming = FastReport.DevComponents.DotNetBar.eStyleTextTrimming.EllipsisCharacter;
            this.m_TextColor = Color.Empty;
            this.m_TextColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowColor = Color.Empty;
            this.m_TextShadowColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowOffset = Point.Empty;
            this.m_BorderColor = Color.Empty;
            this.m_BorderColorSchemePart = eColorSchemePart.None;
            this.m_BorderColor2 = Color.Empty;
            this.m_BorderColor2SchemePart = eColorSchemePart.None;
            this.m_BorderGradientAngle = 90;
            this.m_BorderColorLight = Color.Empty;
            this.m_BorderColorLightSchemePart = eColorSchemePart.None;
            this.m_BorderColorLight2 = Color.Empty;
            this.m_BorderColorLight2SchemePart = eColorSchemePart.None;
            this.m_BorderLightGradientAngle = 90;
            this.m_BorderLeftColor = Color.Empty;
            this.m_BorderLeftColorSchemePart = eColorSchemePart.None;
            this.m_BorderRightColor = Color.Empty;
            this.m_BorderRightColorSchemePart = eColorSchemePart.None;
            this.m_BorderTopColor = Color.Empty;
            this.m_BorderTopColorSchemePart = eColorSchemePart.None;
            this.m_BorderBottomColor = Color.Empty;
            this.m_BorderBottomColorSchemePart = eColorSchemePart.None;
            this.m_CornerType = eCornerType.Square;
            this.m_CornerDiameter = 8;
            this.m_Size = System.Drawing.Size.Empty;
            this.m_SizeChanged = true;
            this.m_Name = "";
            this.m_Description = "";
            this.m_BackColorBlend = new BackgroundColorBlendCollection();
            this.m_Class = "";
            this.m_BackColorBlend.Parent = this;
            this.TextColor = textColor;
        }

        public ElementStyle(string styleClass)
        {
            this.m_BackColor = Color.Empty;
            this.m_BackColorSchemePart = eColorSchemePart.None;
            this.m_BackColor2 = Color.Empty;
            this.m_BackColor2SchemePart = eColorSchemePart.None;
            this.m_BackgroundImageAlpha = 0xff;
            this.m_TextLineAlignment = eStyleTextAlignment.Center;
            this.m_TextTrimming = FastReport.DevComponents.DotNetBar.eStyleTextTrimming.EllipsisCharacter;
            this.m_TextColor = Color.Empty;
            this.m_TextColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowColor = Color.Empty;
            this.m_TextShadowColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowOffset = Point.Empty;
            this.m_BorderColor = Color.Empty;
            this.m_BorderColorSchemePart = eColorSchemePart.None;
            this.m_BorderColor2 = Color.Empty;
            this.m_BorderColor2SchemePart = eColorSchemePart.None;
            this.m_BorderGradientAngle = 90;
            this.m_BorderColorLight = Color.Empty;
            this.m_BorderColorLightSchemePart = eColorSchemePart.None;
            this.m_BorderColorLight2 = Color.Empty;
            this.m_BorderColorLight2SchemePart = eColorSchemePart.None;
            this.m_BorderLightGradientAngle = 90;
            this.m_BorderLeftColor = Color.Empty;
            this.m_BorderLeftColorSchemePart = eColorSchemePart.None;
            this.m_BorderRightColor = Color.Empty;
            this.m_BorderRightColorSchemePart = eColorSchemePart.None;
            this.m_BorderTopColor = Color.Empty;
            this.m_BorderTopColorSchemePart = eColorSchemePart.None;
            this.m_BorderBottomColor = Color.Empty;
            this.m_BorderBottomColorSchemePart = eColorSchemePart.None;
            this.m_CornerType = eCornerType.Square;
            this.m_CornerDiameter = 8;
            this.m_Size = System.Drawing.Size.Empty;
            this.m_SizeChanged = true;
            this.m_Name = "";
            this.m_Description = "";
            this.m_BackColorBlend = new BackgroundColorBlendCollection();
            this.m_Class = "";
            this.m_Class = styleClass;
        }

        public ElementStyle(Color textColor, Color backColor)
        {
            this.m_BackColor = Color.Empty;
            this.m_BackColorSchemePart = eColorSchemePart.None;
            this.m_BackColor2 = Color.Empty;
            this.m_BackColor2SchemePart = eColorSchemePart.None;
            this.m_BackgroundImageAlpha = 0xff;
            this.m_TextLineAlignment = eStyleTextAlignment.Center;
            this.m_TextTrimming = FastReport.DevComponents.DotNetBar.eStyleTextTrimming.EllipsisCharacter;
            this.m_TextColor = Color.Empty;
            this.m_TextColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowColor = Color.Empty;
            this.m_TextShadowColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowOffset = Point.Empty;
            this.m_BorderColor = Color.Empty;
            this.m_BorderColorSchemePart = eColorSchemePart.None;
            this.m_BorderColor2 = Color.Empty;
            this.m_BorderColor2SchemePart = eColorSchemePart.None;
            this.m_BorderGradientAngle = 90;
            this.m_BorderColorLight = Color.Empty;
            this.m_BorderColorLightSchemePart = eColorSchemePart.None;
            this.m_BorderColorLight2 = Color.Empty;
            this.m_BorderColorLight2SchemePart = eColorSchemePart.None;
            this.m_BorderLightGradientAngle = 90;
            this.m_BorderLeftColor = Color.Empty;
            this.m_BorderLeftColorSchemePart = eColorSchemePart.None;
            this.m_BorderRightColor = Color.Empty;
            this.m_BorderRightColorSchemePart = eColorSchemePart.None;
            this.m_BorderTopColor = Color.Empty;
            this.m_BorderTopColorSchemePart = eColorSchemePart.None;
            this.m_BorderBottomColor = Color.Empty;
            this.m_BorderBottomColorSchemePart = eColorSchemePart.None;
            this.m_CornerType = eCornerType.Square;
            this.m_CornerDiameter = 8;
            this.m_Size = System.Drawing.Size.Empty;
            this.m_SizeChanged = true;
            this.m_Name = "";
            this.m_Description = "";
            this.m_BackColorBlend = new BackgroundColorBlendCollection();
            this.m_Class = "";
            this.m_BackColorBlend.Parent = this;
            this.TextColor = textColor;
            this.BackColor = backColor;
        }

        public ElementStyle(Color textColor, Color backColor1, Color backColor2)
        {
            this.m_BackColor = Color.Empty;
            this.m_BackColorSchemePart = eColorSchemePart.None;
            this.m_BackColor2 = Color.Empty;
            this.m_BackColor2SchemePart = eColorSchemePart.None;
            this.m_BackgroundImageAlpha = 0xff;
            this.m_TextLineAlignment = eStyleTextAlignment.Center;
            this.m_TextTrimming = FastReport.DevComponents.DotNetBar.eStyleTextTrimming.EllipsisCharacter;
            this.m_TextColor = Color.Empty;
            this.m_TextColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowColor = Color.Empty;
            this.m_TextShadowColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowOffset = Point.Empty;
            this.m_BorderColor = Color.Empty;
            this.m_BorderColorSchemePart = eColorSchemePart.None;
            this.m_BorderColor2 = Color.Empty;
            this.m_BorderColor2SchemePart = eColorSchemePart.None;
            this.m_BorderGradientAngle = 90;
            this.m_BorderColorLight = Color.Empty;
            this.m_BorderColorLightSchemePart = eColorSchemePart.None;
            this.m_BorderColorLight2 = Color.Empty;
            this.m_BorderColorLight2SchemePart = eColorSchemePart.None;
            this.m_BorderLightGradientAngle = 90;
            this.m_BorderLeftColor = Color.Empty;
            this.m_BorderLeftColorSchemePart = eColorSchemePart.None;
            this.m_BorderRightColor = Color.Empty;
            this.m_BorderRightColorSchemePart = eColorSchemePart.None;
            this.m_BorderTopColor = Color.Empty;
            this.m_BorderTopColorSchemePart = eColorSchemePart.None;
            this.m_BorderBottomColor = Color.Empty;
            this.m_BorderBottomColorSchemePart = eColorSchemePart.None;
            this.m_CornerType = eCornerType.Square;
            this.m_CornerDiameter = 8;
            this.m_Size = System.Drawing.Size.Empty;
            this.m_SizeChanged = true;
            this.m_Name = "";
            this.m_Description = "";
            this.m_BackColorBlend = new BackgroundColorBlendCollection();
            this.m_Class = "";
            this.m_BackColorBlend.Parent = this;
            this.TextColor = textColor;
            this.BackColor = backColor1;
            this.BackColor2 = backColor2;
            this.BackColorGradientAngle = 90;
        }

        public void ApplyFontStyle(ElementStyle style)
        {
            if (style.Font != null)
            {
                this.Font = style.Font;
            }
            if (style.MarginBottom != 0)
            {
                this.MarginBottom = style.MarginBottom;
            }
            if (style.MarginLeft != 0)
            {
                this.MarginLeft = style.MarginLeft;
            }
            if (style.MarginRight != 0)
            {
                this.MarginRight = style.MarginRight;
            }
            if (style.MarginTop != 0)
            {
                this.MarginTop = style.MarginTop;
            }
            if (style.MaximumHeight != 0)
            {
                this.MaximumHeight = style.MaximumHeight;
            }
            if (style.MaximumWidth != 0)
            {
                this.MaximumWidth = style.MaximumWidth;
            }
            if (style.PaddingBottom != 0)
            {
                this.PaddingBottom = style.PaddingBottom;
            }
            if (style.PaddingLeft != 0)
            {
                this.PaddingLeft = style.PaddingLeft;
            }
            if (style.PaddingRight != 0)
            {
                this.PaddingRight = style.PaddingRight;
            }
            if (style.PaddingTop != 0)
            {
                this.PaddingTop = style.PaddingTop;
            }
            if (style.TextAlignment != this.TextAlignment)
            {
                this.TextAlignment = style.TextAlignment;
            }
            if (!style.TextColor.IsEmpty)
            {
                this.TextColor = style.TextColor;
            }
            else if (style.TextColorSchemePart != eColorSchemePart.None)
            {
                this.TextColorSchemePart = style.TextColorSchemePart;
            }
            if (style.TextLineAlignment != this.TextLineAlignment)
            {
                this.TextLineAlignment = style.TextLineAlignment;
            }
            if (style.TextTrimming == FastReport.DevComponents.DotNetBar.eStyleTextTrimming.EllipsisCharacter)
            {
                this.TextTrimming = style.TextTrimming;
            }
            if (style.WordWrap)
            {
                this.WordWrap = style.WordWrap;
            }
            if (!style.TextShadowColor.IsEmpty)
            {
                this.TextShadowColor = style.TextShadowColor;
            }
            if (!style.TextShadowOffset.IsEmpty)
            {
                this.TextShadowOffset = style.TextShadowOffset;
            }
        }

        public virtual void ApplyStyle(ElementStyle style)
        {
            if (!style.BackColor.IsEmpty)
            {
                this.BackColor = style.BackColor;
            }
            else if (style.BackColorSchemePart != eColorSchemePart.None)
            {
                this.BackColorSchemePart = style.BackColorSchemePart;
            }
            if (!style.BackColor2.IsEmpty)
            {
                this.BackColor2 = style.BackColor2;
            }
            else if (style.BackColor2SchemePart != eColorSchemePart.None)
            {
                this.BackColor2SchemePart = style.BackColor2SchemePart;
            }
            if (style.BackColorGradientAngle != 0)
            {
                this.BackColorGradientAngle = style.BackColorGradientAngle;
            }
            this.BackColorGradientType = style.BackColorGradientType;
            if (style.BackgroundImage != null)
            {
                this.BackgroundImage = style.BackgroundImage;
            }
            if (style.BackgroundImageAlpha != 0xff)
            {
                this.BackgroundImageAlpha = style.BackgroundImageAlpha;
            }
            if (style.BackgroundImagePosition != FastReport.DevComponents.DotNetBar.eStyleBackgroundImage.Stretch)
            {
                this.BackgroundImagePosition = style.BackgroundImagePosition;
            }
            if (style.BorderBottom != eStyleBorderType.None)
            {
                this.BorderBottom = style.BorderBottom;
            }
            if (!style.BorderBottomColor.IsEmpty)
            {
                this.BorderBottomColor = style.BorderBottomColor;
            }
            else if (style.BorderBottomColorSchemePart != eColorSchemePart.None)
            {
                this.BorderBottomColorSchemePart = style.BorderBottomColorSchemePart;
            }
            if (style.BorderBottomWidth != 0)
            {
                this.BorderBottomWidth = style.BorderBottomWidth;
            }
            if (!style.BorderColor.IsEmpty)
            {
                this.BorderColor = style.BorderColor;
            }
            else if (style.BorderColorSchemePart != eColorSchemePart.None)
            {
                this.BorderColorSchemePart = style.BorderColorSchemePart;
            }
            if (!style.BorderColor2.IsEmpty || !style.BorderColor.IsEmpty)
            {
                this.BorderColor2 = style.BorderColor2;
            }
            else if (style.BorderColor2SchemePart != eColorSchemePart.None)
            {
                this.BorderColor2SchemePart = style.BorderColor2SchemePart;
            }
            if (style.BorderGradientAngle != 90)
            {
                this.BorderGradientAngle = style.BorderGradientAngle;
            }
            if (!style.BorderColorLight.IsEmpty)
            {
                this.BorderColorLight = style.BorderColorLight;
            }
            else if (style.BorderColorLightSchemePart != eColorSchemePart.None)
            {
                this.BorderColorLightSchemePart = style.BorderColorLightSchemePart;
            }
            if (!style.BorderColorLight2.IsEmpty || !style.BorderColorLight.IsEmpty)
            {
                this.BorderColorLight2 = style.BorderColorLight2;
            }
            else if (style.BorderColorLight2SchemePart != eColorSchemePart.None)
            {
                this.BorderColorLight2SchemePart = style.BorderColorLight2SchemePart;
            }
            if (style.BorderLightGradientAngle != 90)
            {
                this.BorderLightGradientAngle = style.BorderLightGradientAngle;
            }
            if (style.BorderLeft != eStyleBorderType.None)
            {
                this.BorderLeft = style.BorderLeft;
            }
            if (!style.BorderLeftColor.IsEmpty)
            {
                this.BorderLeftColor = style.BorderLeftColor;
            }
            else if (style.BorderLeftColorSchemePart != eColorSchemePart.None)
            {
                this.BorderLeftColorSchemePart = style.BorderLeftColorSchemePart;
            }
            if (style.BorderLeftWidth != 0)
            {
                this.BorderLeftWidth = style.BorderLeftWidth;
            }
            if (style.BorderTop != eStyleBorderType.None)
            {
                this.BorderTop = style.BorderTop;
            }
            else if (style.BorderTopColorSchemePart != eColorSchemePart.None)
            {
                this.BorderTopColorSchemePart = style.BorderTopColorSchemePart;
            }
            if (!style.BorderTopColor.IsEmpty)
            {
                this.BorderTopColor = style.BorderTopColor;
            }
            if (style.BorderTopWidth != 0)
            {
                this.BorderTopWidth = style.BorderTopWidth;
            }
            if (style.BorderRight != eStyleBorderType.None)
            {
                this.BorderRight = style.BorderRight;
            }
            else if (style.BorderRightColorSchemePart != eColorSchemePart.None)
            {
                this.BorderRightColorSchemePart = style.BorderRightColorSchemePart;
            }
            if (!style.BorderRightColor.IsEmpty)
            {
                this.BorderRightColor = style.BorderRightColor;
            }
            if (style.BorderRightWidth != 0)
            {
                this.BorderRightWidth = style.BorderRightWidth;
            }
            if (style.CornerDiameter != 8)
            {
                this.CornerDiameter = style.CornerDiameter;
            }
            if (style.CornerType != eCornerType.Square)
            {
                this.CornerType = style.CornerType;
            }
            if (style.CornerTypeTopLeft != eCornerType.Inherit)
            {
                this.CornerTypeTopLeft = style.CornerTypeTopLeft;
            }
            if (style.CornerTypeTopRight != eCornerType.Inherit)
            {
                this.CornerTypeTopRight = style.CornerTypeTopRight;
            }
            if (style.CornerTypeBottomLeft != eCornerType.Inherit)
            {
                this.CornerTypeBottomLeft = style.CornerTypeBottomLeft;
            }
            if (style.CornerTypeBottomRight != eCornerType.Inherit)
            {
                this.CornerTypeBottomRight = style.CornerTypeBottomRight;
            }
            if (style.Font != null)
            {
                this.Font = style.Font;
            }
            if (style.MarginBottom != 0)
            {
                this.MarginBottom = style.MarginBottom;
            }
            if (style.MarginLeft != 0)
            {
                this.MarginLeft = style.MarginLeft;
            }
            if (style.MarginRight != 0)
            {
                this.MarginRight = style.MarginRight;
            }
            if (style.MarginTop != 0)
            {
                this.MarginTop = style.MarginTop;
            }
            if (style.MaximumHeight != 0)
            {
                this.MaximumHeight = style.MaximumHeight;
            }
            if (style.PaddingBottom != 0)
            {
                this.PaddingBottom = style.PaddingBottom;
            }
            if (style.PaddingLeft != 0)
            {
                this.PaddingLeft = style.PaddingLeft;
            }
            if (style.PaddingRight != 0)
            {
                this.PaddingRight = style.PaddingRight;
            }
            if (style.PaddingTop != 0)
            {
                this.PaddingTop = style.PaddingTop;
            }
            if (style.TextAlignment != this.TextAlignment)
            {
                this.TextAlignment = style.TextAlignment;
            }
            if (!style.TextColor.IsEmpty)
            {
                this.TextColor = style.TextColor;
            }
            else if (style.TextColorSchemePart != eColorSchemePart.None)
            {
                this.TextColorSchemePart = style.TextColorSchemePart;
            }
            if (style.TextLineAlignment != this.TextLineAlignment)
            {
                this.TextLineAlignment = style.TextLineAlignment;
            }
            if (style.TextTrimming != FastReport.DevComponents.DotNetBar.eStyleTextTrimming.EllipsisCharacter)
            {
                this.TextTrimming = style.TextTrimming;
            }
            if (style.WordWrap)
            {
                this.WordWrap = style.WordWrap;
            }
            if (!style.TextShadowColor.IsEmpty)
            {
                this.TextShadowColor = style.TextShadowColor;
            }
            if (!style.TextShadowOffset.IsEmpty)
            {
                this.TextShadowOffset = style.TextShadowOffset;
            }
            if (style.UseMnemonic)
            {
                this.UseMnemonic = style.UseMnemonic;
            }
            if (style.HideMnemonic)
            {
                this.HideMnemonic = style.HideMnemonic;
            }
            if (style.BackColorBlend.Count <= 0)
            {
                if (!style.BackColor.IsEmpty || !style.BackColor2.IsEmpty)
                {
                    this.BackColorBlend.Clear();
                }
            }
            else
            {
                this.BackColorBlend.Clear();
                foreach (BackgroundColorBlend blend in style.BackColorBlend)
                {
                    this.BackColorBlend.Add(new BackgroundColorBlend(blend.Color, blend.Position));
                }
            }
            if (style.GetColorScheme() != null)
            {
                this.SetColorScheme(style.GetColorScheme());
            }
        }

        public ElementStyle Copy()
        {
            ElementStyle style = new ElementStyle {
                BackColor = this.BackColor,
                BackColorSchemePart = this.BackColorSchemePart,
                BackColor2 = this.BackColor2,
                BackColor2SchemePart = this.BackColor2SchemePart,
                BackColorGradientAngle = this.BackColorGradientAngle,
                BackColorGradientType = this.BackColorGradientType
            };
            if (this.BackgroundImage != null)
            {
                style.BackgroundImage = (Image) this.BackgroundImage.Clone();
                style._DisposeBackgroundImage = true;
            }
            style.BackgroundImageAlpha = this.BackgroundImageAlpha;
            style.BackgroundImagePosition = this.BackgroundImagePosition;
            style.BorderColor = this.BorderColor;
            style.BorderColorSchemePart = this.BorderColorSchemePart;
            style.BorderColor2 = this.BorderColor2;
            style.BorderColor2SchemePart = this.BorderColor2SchemePart;
            style.BorderGradientAngle = this.BorderGradientAngle;
            style.BorderColorLight = this.BorderColorLight;
            style.BorderColorLightSchemePart = this.BorderColorLightSchemePart;
            style.BorderColorLight2 = this.BorderColorLight2;
            style.BorderColorLight2SchemePart = this.BorderColorLight2SchemePart;
            style.BorderLightGradientAngle = this.BorderLightGradientAngle;
            style.BorderBottom = this.BorderBottom;
            style.BorderBottomColor = this.BorderBottomColor;
            style.BorderBottomColorSchemePart = this.BorderBottomColorSchemePart;
            style.BorderBottomWidth = this.BorderBottomWidth;
            style.BorderLeft = this.BorderLeft;
            style.BorderLeftWidth = this.BorderLeftWidth;
            style.BorderLeftColor = this.BorderLeftColor;
            style.BorderLeftColorSchemePart = this.BorderLeftColorSchemePart;
            style.BorderRight = this.BorderRight;
            style.BorderRightWidth = this.BorderRightWidth;
            style.BorderRightColor = this.BorderRightColor;
            style.BorderRightColorSchemePart = this.BorderRightColorSchemePart;
            style.BorderTop = this.BorderTop;
            style.BorderTopWidth = this.BorderTopWidth;
            style.BorderBottomColor = this.BorderBottomColor;
            style.BorderBottomColorSchemePart = this.BorderBottomColorSchemePart;
            style.CornerDiameter = this.CornerDiameter;
            style.CornerType = this.CornerType;
            style.CornerTypeTopLeft = this.CornerTypeTopLeft;
            style.CornerTypeTopRight = this.CornerTypeTopRight;
            style.CornerTypeBottomLeft = this.CornerTypeBottomLeft;
            style.CornerTypeBottomRight = this.CornerTypeBottomRight;
            style.Font = this.Font;
            style.MarginBottom = this.MarginBottom;
            style.MarginLeft = this.MarginLeft;
            style.MarginRight = this.MarginRight;
            style.MarginTop = this.MarginTop;
            style.PaddingBottom = this.PaddingBottom;
            style.PaddingLeft = this.PaddingLeft;
            style.PaddingRight = this.PaddingRight;
            style.PaddingTop = this.PaddingTop;
            style.TextAlignment = this.TextAlignment;
            style.TextColor = this.TextColor;
            style.TextColorSchemePart = this.TextColorSchemePart;
            style.TextLineAlignment = this.TextLineAlignment;
            style.TextTrimming = this.TextTrimming;
            style.WordWrap = this.WordWrap;
            style.Description = this.Description;
            style.TextShadowColor = this.TextShadowColor;
            style.TextShadowColorSchemePart = this.TextShadowColorSchemePart;
            style.TextShadowOffset = this.TextShadowOffset;
            style.Class = this.m_Class;
            style.UseMnemonic = this._UseMnemonic;
            style.HideMnemonic = this._HideMnemonic;
            style.MaximumWidth = this.MaximumWidth;
            foreach (BackgroundColorBlend blend in this.m_BackColorBlend)
            {
                style.BackColorBlend.Add(new BackgroundColorBlend(blend.Color, blend.Position));
            }
            return style;
        }

        public virtual void Dispose()
        {
            if (this.Disposed != null)
            {
                this.Disposed(this, EventArgs.Empty);
            }
            if ((BarUtilities.DisposeItemImages && !this.DesignMode) || this._DisposeBackgroundImage)
            {
                BarUtilities.DisposeImage(ref this.m_BackgroundImage);
            }
            this.m_BackColorBlend.Parent = null;
        }

        private Color GetColor(Color color, eColorSchemePart p)
        {
            if (p == eColorSchemePart.None)
            {
                return color;
            }
            ColorScheme colorScheme = this.GetColorScheme();
            if (colorScheme == null)
            {
                return color;
            }
            switch (p)
            {
                case eColorSchemePart.BarBackground:
                    return colorScheme.BarBackground;

                case eColorSchemePart.BarBackground2:
                    return colorScheme.BarBackground2;

                case eColorSchemePart.BarCaptionBackground:
                    return colorScheme.BarCaptionBackground;

                case eColorSchemePart.BarCaptionBackground2:
                    return colorScheme.BarCaptionBackground2;

                case eColorSchemePart.BarCaptionInactiveBackground:
                    return colorScheme.BarCaptionInactiveBackground;

                case eColorSchemePart.BarCaptionInactiveBackground2:
                    return colorScheme.BarCaptionInactiveBackground2;

                case eColorSchemePart.BarCaptionInactiveText:
                    return colorScheme.BarCaptionInactiveText;

                case eColorSchemePart.BarCaptionText:
                    return colorScheme.BarCaptionText;

                case eColorSchemePart.BarDockedBorder:
                    return colorScheme.BarDockedBorder;

                case eColorSchemePart.BarFloatingBorder:
                    return colorScheme.BarFloatingBorder;

                case eColorSchemePart.BarPopupBackground:
                    return colorScheme.BarPopupBackground;

                case eColorSchemePart.BarPopupBorder:
                    return colorScheme.BarPopupBorder;

                case eColorSchemePart.BarStripeColor:
                    return colorScheme.BarStripeColor;

                case eColorSchemePart.CustomizeBackground:
                    return colorScheme.CustomizeBackground;

                case eColorSchemePart.CustomizeBackground2:
                    return colorScheme.CustomizeBackground2;

                case eColorSchemePart.CustomizeText:
                    return colorScheme.CustomizeText;

                case eColorSchemePart.ItemBackground:
                    return colorScheme.ItemBackground;

                case eColorSchemePart.ItemBackground2:
                    return colorScheme.ItemBackground2;

                case eColorSchemePart.ItemCheckedBackground:
                    return colorScheme.ItemCheckedBackground;

                case eColorSchemePart.ItemCheckedBackground2:
                    return colorScheme.ItemCheckedBackground2;

                case eColorSchemePart.ItemCheckedBorder:
                    return colorScheme.ItemCheckedBorder;

                case eColorSchemePart.ItemCheckedText:
                    return colorScheme.ItemCheckedText;

                case eColorSchemePart.ItemDesignTimeBorder:
                    return colorScheme.ItemDesignTimeBorder;

                case eColorSchemePart.ItemDisabledBackground:
                    return colorScheme.ItemDisabledBackground;

                case eColorSchemePart.ItemDisabledText:
                    return colorScheme.ItemDisabledText;

                case eColorSchemePart.ItemExpandedBackground:
                    return colorScheme.ItemExpandedBackground;

                case eColorSchemePart.ItemExpandedBackground2:
                    return colorScheme.ItemExpandedBackground2;

                case eColorSchemePart.ItemExpandedBorder:
                    return colorScheme.ItemExpandedBorder;

                case eColorSchemePart.ItemExpandedShadow:
                    return colorScheme.ItemExpandedShadow;

                case eColorSchemePart.ItemExpandedText:
                    return colorScheme.ItemExpandedText;

                case eColorSchemePart.ItemHotBackground:
                    return colorScheme.ItemHotBackground;

                case eColorSchemePart.ItemHotBackground2:
                    return colorScheme.ItemHotBackground2;

                case eColorSchemePart.ItemHotBorder:
                    return colorScheme.ItemHotBorder;

                case eColorSchemePart.ItemHotText:
                    return colorScheme.ItemHotText;

                case eColorSchemePart.ItemPressedBackground:
                    return colorScheme.ItemPressedBackground;

                case eColorSchemePart.ItemPressedBackground2:
                    return colorScheme.ItemPressedBackground2;

                case eColorSchemePart.ItemPressedBorder:
                    return colorScheme.ItemPressedBorder;

                case eColorSchemePart.ItemPressedText:
                    return colorScheme.ItemPressedText;

                case eColorSchemePart.ItemSeparator:
                    return colorScheme.ItemSeparator;

                case eColorSchemePart.ItemSeparatorShade:
                    return colorScheme.ItemSeparatorShade;

                case eColorSchemePart.ItemText:
                    return colorScheme.ItemText;

                case eColorSchemePart.MenuBackground:
                    return colorScheme.MenuBackground;

                case eColorSchemePart.MenuBackground2:
                    return colorScheme.MenuBackground2;

                case eColorSchemePart.MenuBarBackground:
                    return colorScheme.MenuBarBackground;

                case eColorSchemePart.MenuBarBackground2:
                    return colorScheme.MenuBarBackground2;

                case eColorSchemePart.MenuBorder:
                    return colorScheme.MenuBorder;

                case eColorSchemePart.MenuSide:
                    return colorScheme.MenuSide;

                case eColorSchemePart.MenuSide2:
                    return colorScheme.MenuSide2;

                case eColorSchemePart.MenuUnusedBackground:
                    return colorScheme.MenuUnusedBackground;

                case eColorSchemePart.MenuUnusedSide:
                    return colorScheme.MenuUnusedSide;

                case eColorSchemePart.MenuUnusedSide2:
                    return colorScheme.MenuUnusedSide2;

                case eColorSchemePart.PanelBackground:
                    return colorScheme.PanelBackground;

                case eColorSchemePart.PanelBackground2:
                    return colorScheme.PanelBackground2;

                case eColorSchemePart.PanelBorder:
                    return colorScheme.PanelBorder;

                case eColorSchemePart.PanelText:
                    return colorScheme.PanelText;

                case eColorSchemePart.ExplorerBarBackground:
                    return colorScheme.ExplorerBarBackground;

                case eColorSchemePart.ExplorerBarBackground2:
                    return colorScheme.ExplorerBarBackground2;

                case eColorSchemePart.DockSiteBackColor:
                    return colorScheme.DockSiteBackColor;

                case eColorSchemePart.DockSiteBackColor2:
                    return colorScheme.DockSiteBackColor2;
            }
            return (Color) colorScheme.GetType().GetProperty(p.ToString()).GetValue(colorScheme, null);
        }

        internal ColorScheme GetColorScheme() => 
            ((this.m_Parent == null) || (this.m_Parent.TreeControl == null)) ? ((this.m_TreeControl == null) ? this.m_ColorScheme : this.m_TreeControl.ColorScheme) : this.m_Parent.TreeControl.ColorScheme;

        public static ElementStyle GetDefaultCellStyle(ElementStyle defaultNodeStyle)
        {
            ElementStyle style = new ElementStyle();
            if (defaultNodeStyle != null)
            {
                style.TextColor = defaultNodeStyle.TextColor;
                style.Font = defaultNodeStyle.Font;
                style.TextAlignment = defaultNodeStyle.TextAlignment;
                style.TextLineAlignment = defaultNodeStyle.TextLineAlignment;
                style.TextTrimming = defaultNodeStyle.TextTrimming;
                style.WordWrap = defaultNodeStyle.WordWrap;
            }
            if (style.TextColor.IsEmpty)
            {
                style.TextColor = SystemColors.ControlText;
            }
            return style;
        }

        public static ElementStyle GetDefaultDisabledCellStyle() => 
            new ElementStyle { TextColor = SystemColors.GrayText };

        public static ElementStyle GetDefaultSelectedCellStyle() => 
            new ElementStyle();

        private void OnSizePropertyChanged()
        {
            this.m_SizeChanged = true;
        }

        private void OnStyleChanged()
        {
            if (!this.m_FreezeEvents && (this.StyleChanged != null))
            {
                this.StyleChanged(this, new EventArgs());
            }
        }

        public void Reset()
        {
            this.m_BackColor = Color.Empty;
            this.m_BackColorSchemePart = eColorSchemePart.None;
            this.m_BackColor2 = Color.Empty;
            this.m_BackColor2SchemePart = eColorSchemePart.None;
            this.m_BackColorGradientAngle = 0;
            this.m_BackColorGradientType = eGradientType.Linear;
            this.m_BackgroundImage = null;
            this.m_BackgroundImagePosition = FastReport.DevComponents.DotNetBar.eStyleBackgroundImage.Stretch;
            this.m_BackgroundImageAlpha = 0xff;
            this.m_BackColorBlend.Clear();
            this.m_Font = null;
            this.m_WordWrap = false;
            this.m_TextAlignment = eStyleTextAlignment.Near;
            this.m_TextLineAlignment = eStyleTextAlignment.Center;
            this.m_TextTrimming = FastReport.DevComponents.DotNetBar.eStyleTextTrimming.EllipsisCharacter;
            this.m_TextColor = Color.Empty;
            this.m_TextColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowColor = Color.Empty;
            this.m_TextShadowColorSchemePart = eColorSchemePart.None;
            this.m_TextShadowOffset = Point.Empty;
            this.m_MarginLeft = 0;
            this.m_MarginRight = 0;
            this.m_MarginTop = 0;
            this.m_MarginBottom = 0;
            this.m_PaddingLeft = 0;
            this.m_PaddingRight = 0;
            this.m_PaddingTop = 0;
            this.m_PaddingBottom = 0;
            this.m_BorderLeft = eStyleBorderType.None;
            this.m_BorderRight = eStyleBorderType.None;
            this.m_BorderTop = eStyleBorderType.None;
            this.m_BorderBottom = eStyleBorderType.None;
            this.m_BorderColor = Color.Empty;
            this.m_BorderColorSchemePart = eColorSchemePart.None;
            this.m_BorderColor2 = Color.Empty;
            this.m_BorderColor2SchemePart = eColorSchemePart.None;
            this.m_BorderGradientAngle = 90;
            this.m_BorderColorLight = Color.Empty;
            this.m_BorderColorLightSchemePart = eColorSchemePart.None;
            this.m_BorderColorLight2 = Color.Empty;
            this.m_BorderColorLight2SchemePart = eColorSchemePart.None;
            this.m_BorderLightGradientAngle = 90;
            this.m_BorderLeftColor = Color.Empty;
            this.m_BorderLeftColorSchemePart = eColorSchemePart.None;
            this.m_BorderRightColor = Color.Empty;
            this.m_BorderRightColorSchemePart = eColorSchemePart.None;
            this.m_BorderTopColor = Color.Empty;
            this.m_BorderTopColorSchemePart = eColorSchemePart.None;
            this.m_BorderBottomColor = Color.Empty;
            this.m_BorderBottomColorSchemePart = eColorSchemePart.None;
            this.m_BorderLeftWidth = 0;
            this.m_BorderRightWidth = 0;
            this.m_BorderTopWidth = 0;
            this.m_BorderBottomWidth = 0;
            this.m_CornerType = eCornerType.Square;
            this.m_CornerTypeTopLeft = eCornerType.Inherit;
            this.m_CornerTypeTopRight = eCornerType.Inherit;
            this.m_CornerTypeBottomLeft = eCornerType.Inherit;
            this.m_CornerTypeBottomRight = eCornerType.Inherit;
            this.m_CornerDiameter = 8;
            this.m_Class = "";
            this.m_MaximumHeight = 0;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColor()
        {
            this.m_BackColor = Color.Empty;
            this.OnStyleChanged();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackColor2()
        {
            this.m_BackColor2 = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundImage()
        {
            this.m_BackgroundImage = null;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBorderBottomColor()
        {
            this.m_BorderBottomColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBorderColor()
        {
            this.m_BorderColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        private void ResetBorderColor2()
        {
            this.m_BorderColor2 = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        private void ResetBorderColorLight()
        {
            this.m_BorderColorLight = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        private void ResetBorderColorLight2()
        {
            this.m_BorderColorLight2 = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBorderLeftColor()
        {
            this.m_BorderLeftColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBorderRightColor()
        {
            this.m_BorderRightColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBorderTopColor()
        {
            this.m_BorderTopColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor()
        {
            this.m_TextColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextShadowColor()
        {
            this.m_TextShadowColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextShadowOffset()
        {
            this.m_TextShadowOffset = Point.Empty;
        }

        public static void SetColorsAlpha(ElementStyle style, int alpha)
        {
            if (!style.TextColor.IsEmpty)
            {
                style.TextColor = Color.FromArgb(alpha, style.TextColor);
            }
            if (!style.BackColor.IsEmpty)
            {
                style.BackColor = Color.FromArgb(alpha, style.BackColor);
            }
            if (!style.BackColor2.IsEmpty)
            {
                style.BackColor2 = Color.FromArgb(alpha, style.BackColor2);
            }
            if (!style.BorderColor.IsEmpty)
            {
                style.BorderColor = Color.FromArgb(alpha, style.BorderColor);
            }
            if (!style.BorderBottomColor.IsEmpty)
            {
                style.BorderBottomColor = Color.FromArgb(alpha, style.BorderBottomColor);
            }
            if (!style.BorderLeftColor.IsEmpty)
            {
                style.BorderLeftColor = Color.FromArgb(alpha, style.BorderLeftColor);
            }
            if (!style.BorderRightColor.IsEmpty)
            {
                style.BorderRightColor = Color.FromArgb(alpha, style.BorderRightColor);
            }
            if (!style.BorderRightColor.IsEmpty)
            {
                style.BorderRightColor = Color.FromArgb(alpha, style.BorderRightColor);
            }
            if (!style.BorderTopColor.IsEmpty)
            {
                style.BorderTopColor = Color.FromArgb(alpha, style.BorderTopColor);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetColorScheme(ColorScheme cs)
        {
            this.m_ColorScheme = cs;
        }

        internal void SetSize(System.Drawing.Size size)
        {
            this.m_Size = size;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor() => 
            !this.m_BackColor.IsEmpty && (this.m_BackColorSchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor2() => 
            !this.m_BackColor2.IsEmpty && (this.m_BackColor2SchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderBottomColor() => 
            !this.m_BorderBottomColor.IsEmpty && (this.m_BorderBottomColorSchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderColor() => 
            !this.m_BorderColor.IsEmpty && (this.m_BorderColorSchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderColor2() => 
            !this.m_BorderColor2.IsEmpty && (this.m_BorderColor2SchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderColorLight() => 
            !this.m_BorderColorLight.IsEmpty && (this.m_BorderColorLightSchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderColorLight2() => 
            !this.m_BorderColorLight2.IsEmpty && (this.m_BorderColorLight2SchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderLeftColor() => 
            !this.m_BorderLeftColor.IsEmpty && (this.m_BorderLeftColorSchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderRightColor() => 
            !this.m_BorderRightColor.IsEmpty && (this.m_BorderRightColorSchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBorderTopColor() => 
            !this.m_BorderTopColor.IsEmpty && (this.m_BorderTopColorSchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor() => 
            !this.m_TextColor.IsEmpty && (this.m_TextColorSchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextShadowColor() => 
            !this.m_TextShadowColor.IsEmpty && (this.m_TextShadowColorSchemePart == eColorSchemePart.None);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextShadowOffset() => 
            !this.m_TextShadowOffset.IsEmpty;

        public override string ToString()
        {
            string name = this.Name;
            if (this.Description != "")
            {
                name = name + " " + this.Description;
            }
            return name;
        }

        [Browsable(true), Description("Collection that defines the multicolor gradient background."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public BackgroundColorBlendCollection BackColorBlend =>
            this.m_BackColorBlend;

        [DevCoSerialize, Browsable(true), Category("Background"), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Description("Gets or sets the background color for UI element."), Editor(typeof(ColorTypeEditor), typeof(UITypeEditor))]
        public Color BackColor
        {
            get => 
                this.GetColor(this.m_BackColor, this.m_BackColorSchemePart);
            set
            {
                if ((value != this.BackColor) && (((this.m_BackColorSchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.BackColorSchemePart = eColorSchemePart.None;
                }
                this.m_BackColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false), DefaultValue(0x3e), DevCoSerialize]
        public eColorSchemePart BackColorSchemePart
        {
            get => 
                this.m_BackColorSchemePart;
            set
            {
                this.m_BackColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Category("Background"), Description("Gets or sets the target gradient background color for UI element."), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), Browsable(true), DevCoSerialize]
        public Color BackColor2
        {
            get => 
                this.GetColor(this.m_BackColor2, this.m_BackColor2SchemePart);
            set
            {
                if ((value != this.BackColor2) && (((this.m_BackColor2SchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.BackColor2SchemePart = eColorSchemePart.None;
                }
                this.m_BackColor2 = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue(0x3e), DevCoSerialize, Browsable(false)]
        public eColorSchemePart BackColor2SchemePart
        {
            get => 
                this.m_BackColor2SchemePart;
            set
            {
                this.m_BackColor2SchemePart = value;
                this.OnStyleChanged();
            }
        }

        [DevCoSerialize, Category("Background"), DefaultValue(0), Description("Gets or sets the background gradient angle."), Browsable(true)]
        public int BackColorGradientAngle
        {
            get => 
                this.m_BackColorGradientAngle;
            set
            {
                if (this.m_BackColorGradientAngle != value)
                {
                    this.m_BackColorGradientAngle = value;
                    this.OnStyleChanged();
                }
            }
        }

        [Description("Indicates background gradient fill type."), DefaultValue(0), DevCoSerialize, Browsable(true), Category("Background")]
        public eGradientType BackColorGradientType
        {
            get => 
                this.m_BackColorGradientType;
            set
            {
                if (this.m_BackColorGradientType != value)
                {
                    this.m_BackColorGradientType = value;
                    this.OnStyleChanged();
                }
            }
        }

        [DevCoSerialize, DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Browsable(true), Category("Background"), DefaultValue((string) null), Description("Specifies background image.")]
        public Image BackgroundImage
        {
            get => 
                this.m_BackgroundImage;
            set
            {
                this.m_BackgroundImage = value;
                this.OnStyleChanged();
            }
        }

        [Description("Specifies background image position when container is larger than image."), Browsable(true), DefaultValue(0), DevCoSerialize, Category("Background")]
        public FastReport.DevComponents.DotNetBar.eStyleBackgroundImage BackgroundImagePosition
        {
            get => 
                this.m_BackgroundImagePosition;
            set
            {
                if (this.m_BackgroundImagePosition != value)
                {
                    this.m_BackgroundImagePosition = value;
                    this.OnStyleChanged();
                }
            }
        }

        [Category("Background"), Browsable(true), Description("Specifies the transparency of background image."), DevCoSerialize, DefaultValue((byte) 0xff)]
        public byte BackgroundImageAlpha
        {
            get => 
                this.m_BackgroundImageAlpha;
            set
            {
                if (this.m_BackgroundImageAlpha != value)
                {
                    this.m_BackgroundImageAlpha = value;
                    this.OnStyleChanged();
                }
            }
        }

        [Category("Text Properties"), Browsable(true), Description("Gets or sets the text color displayed in this UI element."), DevCoSerialize, Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
        public Color TextColor
        {
            get => 
                this.GetColor(this.m_TextColor, this.m_TextColorSchemePart);
            set
            {
                if ((value != this.TextColor) && (((this.m_TextColorSchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.TextColorSchemePart = eColorSchemePart.None;
                }
                this.m_TextColor = value;
                this.OnStyleChanged();
            }
        }

        [DevCoSerialize, Browsable(false), DefaultValue(0x3e)]
        public eColorSchemePart TextColorSchemePart
        {
            get => 
                this.m_TextColorSchemePart;
            set
            {
                this.m_TextColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [DevCoSerialize, Description("Indicates text shadow color."), Browsable(true), Category("Text Properties"), TypeConverter(typeof(ColorConverter)), Editor(typeof(ColorTypeEditor), typeof(UITypeEditor))]
        public Color TextShadowColor
        {
            get => 
                this.GetColor(this.m_TextShadowColor, this.m_TextShadowColorSchemePart);
            set
            {
                if (((this.m_TextShadowColorSchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty)
                {
                    this.TextShadowColorSchemePart = eColorSchemePart.None;
                }
                this.m_TextShadowColor = value;
                this.OnStyleChanged();
            }
        }

        [DevCoSerialize, Browsable(false), DefaultValue(0x3e)]
        public eColorSchemePart TextShadowColorSchemePart
        {
            get => 
                this.m_TextShadowColorSchemePart;
            set
            {
                this.m_TextShadowColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [DevCoSerialize, Category("Text Properties"), Description("Indicates text shadow offset in pixels."), Browsable(true)]
        public Point TextShadowOffset
        {
            get => 
                this.m_TextShadowOffset;
            set
            {
                this.m_TextShadowOffset = value;
                this.OnStyleChanged();
            }
        }

        [DevCoSerialize, Browsable(true), DefaultValue((string) null), Category("Text Properties"), Description("Gets or sets the Font used to draw this the text.")]
        public System.Drawing.Font Font
        {
            get => 
                this.m_Font;
            set
            {
                this.m_Font = value;
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [DefaultValue(false), Category("Text Formatting"), Browsable(true), Description("Gets or sets a value that determines whether text is displayed in multiple lines or one long line."), DevCoSerialize]
        public bool WordWrap
        {
            get => 
                this.m_WordWrap;
            set
            {
                this.m_WordWrap = value;
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [Browsable(true), DefaultValue(0), Description("Specifies alignment of the text."), DevCoSerialize, Category("Text Formatting")]
        public eStyleTextAlignment TextAlignment
        {
            get => 
                this.m_TextAlignment;
            set
            {
                this.m_TextAlignment = value;
                this.OnStyleChanged();
            }
        }

        [Category("Text Formatting"), Description("Specifies alignment of the text."), Browsable(true), DefaultValue(1), DevCoSerialize]
        public eStyleTextAlignment TextLineAlignment
        {
            get => 
                this.m_TextLineAlignment;
            set
            {
                this.m_TextLineAlignment = value;
                this.OnStyleChanged();
            }
        }

        [Description("Specifies how to trim characters when text does not fit."), Category("Text Formatting"), DefaultValue(3), DevCoSerialize, Browsable(true)]
        public FastReport.DevComponents.DotNetBar.eStyleTextTrimming TextTrimming
        {
            get => 
                this.m_TextTrimming;
            set
            {
                if (this.m_TextTrimming != value)
                {
                    this.m_TextTrimming = value;
                    this.OnStyleChanged();
                }
            }
        }

        [Browsable(false)]
        public int MarginHorizontal =>
            this.m_MarginLeft + this.m_MarginRight;

        [Browsable(false)]
        public int MarginVertical =>
            this.m_MarginTop + this.m_MarginBottom;

        [Description("Specifies left margin."), DevCoSerialize, Browsable(true), DefaultValue(0), Category("Margins")]
        public int MarginLeft
        {
            get => 
                this.m_MarginLeft;
            set
            {
                this.m_MarginLeft = value;
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [Browsable(true), Category("Margins"), DefaultValue(0), Description("Specifies right margin."), DevCoSerialize]
        public int MarginRight
        {
            get => 
                this.m_MarginRight;
            set
            {
                this.m_MarginRight = value;
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [DevCoSerialize, Browsable(true), Category("Margins"), DefaultValue(0), Description("Specifies top margin.")]
        public int MarginTop
        {
            get => 
                this.m_MarginTop;
            set
            {
                this.m_MarginTop = value;
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [Category("Margins"), Description("Specifies bottom margin."), DefaultValue(0), DevCoSerialize, Browsable(true)]
        public int MarginBottom
        {
            get => 
                this.m_MarginBottom;
            set
            {
                this.m_MarginBottom = value;
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        internal bool SizeChanged
        {
            get => 
                this.m_SizeChanged;
            set => 
                this.m_SizeChanged = value;
        }

        [Browsable(false)]
        public System.Drawing.Size Size =>
            this.m_Size;

        [Category("Border"), Description("Indicates the border type for all sides of the element."), Browsable(true), DefaultValue(0), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eStyleBorderType Border
        {
            get => 
                this.m_BorderTop;
            set
            {
                if (this.DesignMode)
                {
                    TypeDescriptor.GetProperties(this)["BorderLeft"].SetValue(this, value);
                    TypeDescriptor.GetProperties(this)["BorderRight"].SetValue(this, value);
                    TypeDescriptor.GetProperties(this)["BorderTop"].SetValue(this, value);
                    TypeDescriptor.GetProperties(this)["BorderBottom"].SetValue(this, value);
                }
                else
                {
                    this.BorderLeft = value;
                    this.BorderRight = value;
                    this.BorderTop = value;
                    this.BorderBottom = value;
                }
            }
        }

        [Category("Border"), Description("Indicates border width in pixels."), Browsable(true), DefaultValue(0), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int BorderWidth
        {
            get => 
                this.m_BorderTopWidth;
            set
            {
                if (this.DesignMode)
                {
                    TypeDescriptor.GetProperties(this)["BorderLeftWidth"].SetValue(this, value);
                    TypeDescriptor.GetProperties(this)["BorderRightWidth"].SetValue(this, value);
                    TypeDescriptor.GetProperties(this)["BorderTopWidth"].SetValue(this, value);
                    TypeDescriptor.GetProperties(this)["BorderBottomWidth"].SetValue(this, value);
                }
                else
                {
                    this.BorderLeftWidth = value;
                    this.BorderRightWidth = value;
                    this.BorderTopWidth = value;
                    this.BorderBottomWidth = value;
                }
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [Category("Border"), Description("Indicates the border type for top side of the element."), DefaultValue(0), Browsable(true), DevCoSerialize]
        public eStyleBorderType BorderTop
        {
            get => 
                this.m_BorderTop;
            set
            {
                if (this.m_BorderTop != value)
                {
                    this.m_BorderTop = value;
                    this.OnStyleChanged();
                    this.OnSizePropertyChanged();
                }
            }
        }

        [Browsable(true), DefaultValue(0), Category("Border"), Description("Indicates the border type for bottom side of the element."), DevCoSerialize]
        public eStyleBorderType BorderBottom
        {
            get => 
                this.m_BorderBottom;
            set
            {
                if (this.m_BorderBottom != value)
                {
                    this.m_BorderBottom = value;
                    this.OnStyleChanged();
                    this.OnSizePropertyChanged();
                }
            }
        }

        [DevCoSerialize, Browsable(true), Description("Indicates the border type for left side of the element."), DefaultValue(0), Category("Border")]
        public eStyleBorderType BorderLeft
        {
            get => 
                this.m_BorderLeft;
            set
            {
                if (this.m_BorderLeft != value)
                {
                    this.m_BorderLeft = value;
                    this.OnStyleChanged();
                    this.OnSizePropertyChanged();
                }
            }
        }

        [Browsable(true), DefaultValue(0), DevCoSerialize, Category("Border"), Description("Indicates the border type for right side of the element.")]
        public eStyleBorderType BorderRight
        {
            get => 
                this.m_BorderRight;
            set
            {
                if (this.m_BorderRight != value)
                {
                    this.m_BorderRight = value;
                    this.OnStyleChanged();
                    this.OnSizePropertyChanged();
                }
            }
        }

        [DevCoSerialize, Browsable(true), DefaultValue(0), Category("Border"), Description("Indicates border width in pixels.")]
        public int BorderTopWidth
        {
            get => 
                this.m_BorderTopWidth;
            set
            {
                if (this.m_BorderTopWidth != value)
                {
                    this.m_BorderTopWidth = value;
                    this.OnStyleChanged();
                    this.OnSizePropertyChanged();
                }
            }
        }

        [DefaultValue(0), Browsable(true), DevCoSerialize, Description("Indicates border width in pixels."), Category("Border")]
        public int BorderBottomWidth
        {
            get => 
                this.m_BorderBottomWidth;
            set
            {
                if (this.m_BorderBottomWidth != value)
                {
                    this.m_BorderBottomWidth = value;
                    this.OnStyleChanged();
                    this.OnSizePropertyChanged();
                }
            }
        }

        [DefaultValue(0), Description("Indicates border width in pixels."), Browsable(true), Category("Border"), DevCoSerialize]
        public int BorderLeftWidth
        {
            get => 
                this.m_BorderLeftWidth;
            set
            {
                if (this.m_BorderLeftWidth != value)
                {
                    this.m_BorderLeftWidth = value;
                    this.OnStyleChanged();
                    this.OnSizePropertyChanged();
                }
            }
        }

        [DevCoSerialize, DefaultValue(0), Category("Border"), Description("Indicates border width in pixels."), Browsable(true)]
        public int BorderRightWidth
        {
            get => 
                this.m_BorderRightWidth;
            set
            {
                if (this.m_BorderRightWidth != value)
                {
                    this.m_BorderRightWidth = value;
                    this.OnStyleChanged();
                    this.OnSizePropertyChanged();
                }
            }
        }

        [DevCoSerialize, Description("Indicates border color for all sides. Specifing the color for the side will override this value."), Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Browsable(true), Category("Border")]
        public Color BorderColor
        {
            get => 
                this.GetColor(this.m_BorderColor, this.m_BorderColorSchemePart);
            set
            {
                if ((value != this.BorderColor) && (((this.m_BorderColorSchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.BorderColorSchemePart = eColorSchemePart.None;
                }
                this.m_BorderColor = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false), DevCoSerialize, DefaultValue(0x3e)]
        public eColorSchemePart BorderColorSchemePart
        {
            get => 
                this.m_BorderColorSchemePart;
            set
            {
                this.m_BorderColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Browsable(true), Category("Border"), DevCoSerialize, Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), Description("Indicates target background gradient color for border on all sides. ")]
        public Color BorderColor2
        {
            get => 
                this.GetColor(this.m_BorderColor2, this.m_BorderColor2SchemePart);
            set
            {
                if ((value != this.BorderColor2) && (((this.m_BorderColor2SchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.BorderColor2SchemePart = eColorSchemePart.None;
                }
                this.m_BorderColor2 = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue(0x3e), Browsable(false), DevCoSerialize]
        public eColorSchemePart BorderColor2SchemePart
        {
            get => 
                this.m_BorderColor2SchemePart;
            set
            {
                this.m_BorderColor2SchemePart = value;
                this.OnStyleChanged();
            }
        }

        [DevCoSerialize, Browsable(true), Category("Background"), DefaultValue(90), Description("Gets or sets the border gradient angle.")]
        public int BorderGradientAngle
        {
            get => 
                this.m_BorderGradientAngle;
            set
            {
                if (this.m_BorderGradientAngle != value)
                {
                    this.m_BorderGradientAngle = value;
                    this.OnStyleChanged();
                }
            }
        }

        [DevCoSerialize, TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Browsable(true), Category("Border"), Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), Description("Indicates color for light border part when etched border is used.")]
        public Color BorderColorLight
        {
            get => 
                this.GetColor(this.m_BorderColorLight, this.m_BorderColorLightSchemePart);
            set
            {
                if ((value != this.BorderColorLight) && (((this.m_BorderColorLightSchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.BorderColorLightSchemePart = eColorSchemePart.None;
                }
                this.m_BorderColorLight = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false), DevCoSerialize, DefaultValue(0x3e)]
        public eColorSchemePart BorderColorLightSchemePart
        {
            get => 
                this.m_BorderColorLightSchemePart;
            set
            {
                this.m_BorderColorLightSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Category("Border"), DevCoSerialize, Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), Description("Indicates target background gradient color for border on all sides. "), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Browsable(true)]
        public Color BorderColorLight2
        {
            get => 
                this.GetColor(this.m_BorderColorLight2, this.m_BorderColorLight2SchemePart);
            set
            {
                if ((value != this.BorderColorLight2) && (((this.m_BorderColorLight2SchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.BorderColorLight2SchemePart = eColorSchemePart.None;
                }
                this.m_BorderColorLight2 = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue(0x3e), Browsable(false), DevCoSerialize]
        public eColorSchemePart BorderColorLight2SchemePart
        {
            get => 
                this.m_BorderColorLight2SchemePart;
            set
            {
                this.m_BorderColorLight2SchemePart = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue(90), Description("Gets or sets the border gradient angle."), Browsable(true), Category("Background"), DevCoSerialize]
        public int BorderLightGradientAngle
        {
            get => 
                this.m_BorderLightGradientAngle;
            set
            {
                if (this.m_BorderLightGradientAngle != value)
                {
                    this.m_BorderLightGradientAngle = value;
                    this.OnStyleChanged();
                }
            }
        }

        [Browsable(true), Category("Border"), Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), Description("Indicates background color for the left side border."), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DevCoSerialize]
        public Color BorderLeftColor
        {
            get => 
                this.GetColor(this.m_BorderLeftColor, this.m_BorderLeftColorSchemePart);
            set
            {
                if ((value != this.BorderLeftColor) && (((this.m_BorderLeftColorSchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.BorderLeftColorSchemePart = eColorSchemePart.None;
                }
                this.m_BorderLeftColor = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue(0x3e), Browsable(false), DevCoSerialize]
        public eColorSchemePart BorderLeftColorSchemePart
        {
            get => 
                this.m_BorderLeftColorSchemePart;
            set
            {
                this.m_BorderLeftColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), Browsable(true), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DevCoSerialize, Description("Indicates background color for the right side border."), Category("Border")]
        public Color BorderRightColor
        {
            get => 
                this.GetColor(this.m_BorderRightColor, this.m_BorderRightColorSchemePart);
            set
            {
                if ((value != this.BorderRightColor) && (((this.m_BorderRightColorSchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.BorderRightColorSchemePart = eColorSchemePart.None;
                }
                this.m_BorderRightColor = value;
                this.OnStyleChanged();
            }
        }

        [DevCoSerialize, Browsable(false), DefaultValue(0x3e)]
        public eColorSchemePart BorderRightColorSchemePart
        {
            get => 
                this.m_BorderRightColorSchemePart;
            set
            {
                this.m_BorderRightColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Category("Border"), Editor(typeof(ColorTypeEditor), typeof(UITypeEditor)), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Browsable(true), DevCoSerialize, Description("Indicates background color for the top side border.")]
        public Color BorderTopColor
        {
            get => 
                this.GetColor(this.m_BorderTopColor, this.m_BorderTopColorSchemePart);
            set
            {
                if ((value != this.BorderTopColor) && (((this.m_BorderTopColorSchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.BorderTopColorSchemePart = eColorSchemePart.None;
                }
                this.m_BorderTopColor = value;
                this.OnStyleChanged();
            }
        }

        [DevCoSerialize, DefaultValue(0x3e), Browsable(false)]
        public eColorSchemePart BorderTopColorSchemePart
        {
            get => 
                this.m_BorderTopColorSchemePart;
            set
            {
                this.m_BorderTopColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [DevCoSerialize, Browsable(true), Description("Indicates background color for the bottom side border."), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ColorSchemeColorConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), Category("Border"), Editor(typeof(ColorTypeEditor), typeof(UITypeEditor))]
        public Color BorderBottomColor
        {
            get => 
                this.GetColor(this.m_BorderBottomColor, this.m_BorderBottomColorSchemePart);
            set
            {
                if ((value != this.BorderBottomColor) && (((this.m_BorderBottomColorSchemePart != eColorSchemePart.None) && !value.IsEmpty) || value.IsEmpty))
                {
                    this.BorderBottomColorSchemePart = eColorSchemePart.None;
                }
                this.m_BorderBottomColor = value;
                this.OnStyleChanged();
            }
        }

        [DefaultValue(0x3e), Browsable(false), DevCoSerialize]
        public eColorSchemePart BorderBottomColorSchemePart
        {
            get => 
                this.m_BorderBottomColorSchemePart;
            set
            {
                this.m_BorderBottomColorSchemePart = value;
                this.OnStyleChanged();
            }
        }

        [Browsable(false)]
        public int PaddingHorizontal =>
            this.m_PaddingLeft + this.m_PaddingRight;

        [Browsable(false)]
        public int PaddingVertical =>
            this.m_PaddingTop + this.m_PaddingBottom;

        [Category("PaddingTop"), Browsable(true), Description("Indicates padding space in pixels for all 4 sides of the box."), DefaultValue(0), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Padding
        {
            get => 
                this.m_PaddingTop;
            set
            {
                if (this.DesignMode)
                {
                    TypeDescriptor.GetProperties(this)["PaddingLeft"].SetValue(this, value);
                    TypeDescriptor.GetProperties(this)["PaddingRight"].SetValue(this, value);
                    TypeDescriptor.GetProperties(this)["PaddingTop"].SetValue(this, value);
                    TypeDescriptor.GetProperties(this)["PaddingBottom"].SetValue(this, value);
                }
                else
                {
                    this.PaddingLeft = value;
                    this.PaddingRight = value;
                    this.PaddingTop = value;
                    this.PaddingBottom = value;
                }
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [DevCoSerialize, Description("Indicates the amount of space to insert between the top border of the element and the content."), Browsable(true), Category("Padding"), DefaultValue(0)]
        public int PaddingTop
        {
            get => 
                this.m_PaddingTop;
            set
            {
                this.m_PaddingTop = value;
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [Description("Indicates the amount of space to insert between the bottom border of the element and the content."), Browsable(true), Category("Padding"), DefaultValue(0), DevCoSerialize]
        public int PaddingBottom
        {
            get => 
                this.m_PaddingBottom;
            set
            {
                this.m_PaddingBottom = value;
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [DevCoSerialize, Browsable(true), Category("Padding"), DefaultValue(0), Description("Indicates the amount of space to insert between the left border of the element and the content.")]
        public int PaddingLeft
        {
            get => 
                this.m_PaddingLeft;
            set
            {
                this.m_PaddingLeft = value;
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [Description("Indicates the amount of space to insert between the right border of the element and the content."), Browsable(true), Category("Padding"), DefaultValue(0), DevCoSerialize]
        public int PaddingRight
        {
            get => 
                this.m_PaddingRight;
            set
            {
                this.m_PaddingRight = value;
                this.OnStyleChanged();
                this.OnSizePropertyChanged();
            }
        }

        [DefaultValue(""), Browsable(true), DevCoSerialize, Category("Design"), Description("Indicates name of the style.")]
        public string Name
        {
            get
            {
                if (this.m_ComponentSite != null)
                {
                    this.m_Name = this.m_ComponentSite.Name;
                }
                return this.m_Name;
            }
            set
            {
                if (this.m_ComponentSite != null)
                {
                    this.m_ComponentSite.Name = value;
                }
                if (value == null)
                {
                    this.m_Name = "";
                }
                else
                {
                    this.m_Name = value;
                }
            }
        }

        [DevCoSerialize, Browsable(true), Category("Design"), Description("Indicates the class style belongs to."), Localizable(false), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.ElementStyleClassTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string Class
        {
            get => 
                this.m_Class;
            set
            {
                if (value == null)
                {
                    throw new NullReferenceException("null is not valid value for this property");
                }
                if (this.m_Class != value)
                {
                    this.m_Class = value;
                    this.OnStyleChanged();
                }
            }
        }

        [DevCoSerialize, Description("Indicates description of the style."), Browsable(true), DefaultValue(""), Category("Design")]
        public string Description
        {
            get => 
                this.m_Description;
            set => 
                this.m_Description = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual ISite Site
        {
            get => 
                this.m_ComponentSite;
            set => 
                this.m_ComponentSite = value;
        }

        [Browsable(true), Category("Text Formatting"), DefaultValue(0), Description("Indicates the maximum height of the element. This property should be used in conjunction with the WordWrap property to limit the size of text bounding box."), DevCoSerialize]
        public int MaximumHeight
        {
            get => 
                this.m_MaximumHeight;
            set
            {
                if (this.m_MaximumHeight != value)
                {
                    this.m_MaximumHeight = value;
                    this.OnStyleChanged();
                    this.OnSizePropertyChanged();
                }
            }
        }

        internal System.Drawing.StringFormat StringFormat
        {
            get
            {
                System.Drawing.StringFormat format = new System.Drawing.StringFormat(System.Drawing.StringFormat.GenericDefault) {
                    Alignment = (StringAlignment) this.m_TextAlignment,
                    LineAlignment = (StringAlignment) this.m_TextLineAlignment,
                    Trimming = (StringTrimming) this.m_TextTrimming
                };
                format.FormatFlags = !this.m_WordWrap ? (format.FormatFlags | StringFormatFlags.NoWrap) : (format.FormatFlags & ~(format.FormatFlags & StringFormatFlags.NoWrap));
                return format;
            }
        }

        [DefaultValue(0)]
        internal eOrientation TextOrientation
        {
            get => 
                this.m_TextOrientation;
            set
            {
                if (this.m_TextOrientation != value)
                {
                    this.m_TextOrientation = value;
                    this.OnStyleChanged();
                }
            }
        }

        [Description("Indicates whether the control interprets an ampersand character (&amp;) in the control's Text property to be an access key prefix character."), DefaultValue(false), Category("Appearance")]
        public bool UseMnemonic
        {
            get => 
                this._UseMnemonic;
            set
            {
                this._UseMnemonic = value;
                this.OnStyleChanged();
            }
        }

        [Category("Appearance"), DefaultValue(false), Description("Indicates whether control hides the underline of the letter prefixed by ampersand character when UseMnemonic=true")]
        public bool HideMnemonic
        {
            get => 
                this._HideMnemonic;
            set => 
                this._HideMnemonic = value;
        }

        internal eTextFormat TextFormat
        {
            get
            {
                eTextFormat format = eTextFormat.Default;
                if (this.m_TextAlignment == eStyleTextAlignment.Center)
                {
                    format |= eTextFormat.HorizontalCenter;
                }
                else if (this.m_TextAlignment == eStyleTextAlignment.Far)
                {
                    format |= eTextFormat.Right;
                }
                if (this.m_TextLineAlignment == eStyleTextAlignment.Center)
                {
                    format |= eTextFormat.VerticalCenter;
                }
                else if (this.m_TextLineAlignment == eStyleTextAlignment.Far)
                {
                    format |= eTextFormat.Bottom;
                }
                format = !this.m_WordWrap ? (format | eTextFormat.SingleLine) : (format | eTextFormat.WordBreak);
                if (this.m_TextTrimming != FastReport.DevComponents.DotNetBar.eStyleTextTrimming.None)
                {
                    format |= eTextFormat.EndEllipsis;
                }
                if (this._HideMnemonic)
                {
                    format |= eTextFormat.HidePrefix;
                }
                if (!this._UseMnemonic && !this._HideMnemonic)
                {
                    format |= eTextFormat.NoPrefix;
                }
                if (this.m_TextOrientation == eOrientation.Vertical)
                {
                    format |= eTextFormat.Vertical;
                }
                return format;
            }
        }

        [DevCoSerialize, Description("Indicates border corner type."), Browsable(true), Category("Border")]
        public eCornerType CornerType
        {
            get => 
                this.m_CornerType;
            set
            {
                if (this.m_CornerType != value)
                {
                    this.m_CornerType = value;
                    this.m_CornerType ??= eCornerType.Square;
                    this.OnStyleChanged();
                }
            }
        }

        [DefaultValue(0), DevCoSerialize, Description("Indicates top left border corner type."), Browsable(true), Category("Border")]
        public eCornerType CornerTypeTopLeft
        {
            get => 
                this.m_CornerTypeTopLeft;
            set
            {
                if (this.m_CornerTypeTopLeft != value)
                {
                    this.m_CornerTypeTopLeft = value;
                    this.OnStyleChanged();
                }
            }
        }

        [Browsable(true), Category("Border"), Description("Indicates top right border corner type."), DefaultValue(0), DevCoSerialize]
        public eCornerType CornerTypeTopRight
        {
            get => 
                this.m_CornerTypeTopRight;
            set
            {
                if (this.m_CornerTypeTopRight != value)
                {
                    this.m_CornerTypeTopRight = value;
                    this.OnStyleChanged();
                }
            }
        }

        [DevCoSerialize, Category("Border"), Description("Indicates bottom left border corner type."), DefaultValue(0), Browsable(true)]
        public eCornerType CornerTypeBottomLeft
        {
            get => 
                this.m_CornerTypeBottomLeft;
            set
            {
                if (this.m_CornerTypeBottomLeft != value)
                {
                    this.m_CornerTypeBottomLeft = value;
                    this.OnStyleChanged();
                }
            }
        }

        [DevCoSerialize, DefaultValue(0), Category("Border"), Description("Indicates bottom right border corner type."), Browsable(true)]
        public eCornerType CornerTypeBottomRight
        {
            get => 
                this.m_CornerTypeBottomRight;
            set
            {
                if (this.m_CornerTypeBottomRight != value)
                {
                    this.m_CornerTypeBottomRight = value;
                    this.OnStyleChanged();
                }
            }
        }

        [Description("Indicates diameter in pixels of the corner type rounded or diagonal."), Category("Border"), DefaultValue(8), DevCoSerialize, Browsable(true)]
        public int CornerDiameter
        {
            get => 
                this.m_CornerDiameter;
            set
            {
                if (this.m_CornerDiameter != value)
                {
                    this.m_CornerDiameter = value;
                    this.OnStyleChanged();
                }
            }
        }

        internal bool PaintLeftBorder =>
            ((this.BorderLeft != eStyleBorderType.None) && (this.BorderLeftWidth > 0)) && (!this.BorderColor.IsEmpty || (!this.BorderLeftColor.IsEmpty || ((this.BorderColorSchemePart != eColorSchemePart.None) || (this.BorderLeftColorSchemePart != eColorSchemePart.None))));

        internal bool PaintRightBorder =>
            ((this.BorderRight != eStyleBorderType.None) && (this.BorderRightWidth > 0)) && (!this.BorderColor.IsEmpty || (!this.BorderRightColor.IsEmpty || ((this.BorderColorSchemePart != eColorSchemePart.None) || (this.BorderRightColorSchemePart != eColorSchemePart.None))));

        internal bool PaintTopBorder =>
            ((this.BorderTop != eStyleBorderType.None) && (this.BorderTopWidth > 0)) && (!this.BorderColor.IsEmpty || (!this.BorderTopColor.IsEmpty || ((this.BorderColorSchemePart != eColorSchemePart.None) || (this.BorderTopColorSchemePart != eColorSchemePart.None))));

        internal bool PaintBottomBorder =>
            ((this.BorderBottom != eStyleBorderType.None) && (this.BorderBottomWidth > 0)) && (!this.BorderColor.IsEmpty || (!this.BorderBottomColor.IsEmpty || ((this.BorderColorSchemePart != eColorSchemePart.None) || (this.BorderBottomColorSchemePart != eColorSchemePart.None))));

        internal bool PaintBorder =>
            ((this.PaintTopBorder | this.PaintBottomBorder) | this.PaintLeftBorder) | this.PaintRightBorder;

        internal bool PaintAllBorders =>
            this.PaintTopBorder && (this.PaintBottomBorder && (this.PaintLeftBorder && this.PaintRightBorder));

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool Custom =>
            this.BackColor.IsEmpty ? (this.BackColor2.IsEmpty ? ((this.BackColorBlend.Count <= 0) ? ((this.BackColorGradientAngle == 0) ? ((this.BackColorGradientType == eGradientType.Linear) ? ((this.BackgroundImage == null) ? ((this.BackgroundImageAlpha == 0xff) ? ((this.BackgroundImagePosition == FastReport.DevComponents.DotNetBar.eStyleBackgroundImage.Stretch) ? ((this.BorderBottom == eStyleBorderType.None) ? (this.BorderBottomColor.IsEmpty ? ((this.BorderBottomWidth == 0) ? (this.BorderColor.IsEmpty ? ((this.BorderLeft == eStyleBorderType.None) ? (this.BorderLeftColor.IsEmpty ? ((this.BorderLeftWidth == 0) ? ((this.BorderTop == eStyleBorderType.None) ? (this.BorderTopColor.IsEmpty ? ((this.BorderTopWidth == 0) ? ((this.BorderRight == eStyleBorderType.None) ? (this.BorderRightColor.IsEmpty ? ((this.BorderRightWidth == 0) ? ((this.CornerDiameter == 8) ? ((this.CornerType == eCornerType.Square) ? ((this.CornerTypeTopLeft == eCornerType.Inherit) ? ((this.CornerTypeTopRight == eCornerType.Inherit) ? ((this.CornerTypeBottomLeft == eCornerType.Inherit) ? ((this.CornerTypeBottomRight == eCornerType.Inherit) ? ((this.Font == null) ? ((this.MarginBottom == 0) ? ((this.MarginLeft == 0) ? ((this.MarginRight == 0) ? ((this.MarginTop == 0) ? ((this.MaximumHeight == 0) ? ((this.PaddingBottom == 0) ? ((this.PaddingLeft == 0) ? ((this.PaddingRight == 0) ? ((this.PaddingTop == 0) ? ((this.TextAlignment == eStyleTextAlignment.Near) ? (this.TextColor.IsEmpty ? ((this.TextLineAlignment == eStyleTextAlignment.Center) ? ((this.TextTrimming == FastReport.DevComponents.DotNetBar.eStyleTextTrimming.EllipsisCharacter) ? (!this.WordWrap ? (this.TextShadowColor.IsEmpty ? (this.TextShadowOffset.IsEmpty ? ((this.MaximumWidth == 0) ? !string.IsNullOrEmpty(this.Class) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true) : true;

        internal bool FreezeEvents
        {
            get => 
                this.m_FreezeEvents;
            set => 
                this.m_FreezeEvents = value;
        }

        internal bool DesignMode
        {
            get => 
                this.m_DesignMode;
            set => 
                this.m_DesignMode = value;
        }

        [DefaultValue(0), Description("Indicates the maximum width of the element. This property should be used in conjunction with the WordWrap property to limit the size of text bounding box."), DevCoSerialize, Browsable(true), Category("Text Formatting")]
        public int MaximumWidth
        {
            get => 
                this.m_MaximumWidth;
            set
            {
                if (this.m_MaximumWidth != value)
                {
                    this.m_MaximumWidth = value;
                    this.OnStyleChanged();
                    this.OnSizePropertyChanged();
                }
            }
        }

        internal ElementStyleCollection Parent
        {
            get => 
                this.m_Parent;
            set => 
                this.m_Parent = value;
        }

        internal FastReport.DevComponents.AdvTree.AdvTree TreeControl
        {
            get => 
                this.m_TreeControl;
            set => 
                this.m_TreeControl = value;
        }
    }
}

