namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class SuperTooltipControl : PanelControl
    {
        private const long WS_POPUP = 0x80000000L;
        private const long WS_CLIPSIBLINGS = 0x4000000L;
        private const long WS_CLIPCHILDREN = 0x2000000L;
        private const long WS_EX_TOOLWINDOW = 0x80L;
        private const long WS_EX_TOPMOST = 8L;
        private string m_HeaderText = "";
        private BodyElement m_HeaderMarkup;
        private string m_FooterText = "";
        private BodyElement m_FooterMarkup;
        private Image m_FooterImage;
        private Image m_BodyImage;
        private Size m_MinimumTooltipSize = new Size(100, 0x12);
        private bool m_HeaderVisible = true;
        private bool m_FooterVisible = true;
        private bool m_FooterSeparator = true;
        private int m_FooterImageSpacing = 8;
        private PopupShadow m_DropShadow;
        private bool m_StandardControl;
        private BodyElement m_BodyMarkup;
        private bool m_MouseActivateEnabled = true;
        private int m_MaximumWidth;
        private bool m_ShowTooltipDescription = true;
        private eTooltipColor m_PredefinedColor;

        private void ApplyColors(eTooltipColor c)
        {
            base.ResetStyle();
            base.ResetStyleMouseOver();
            base.ResetStyleMouseDown();
            ElementStyle component = this.Style;
            Color empty = Color.Empty;
            Color color = Color.Empty;
            if (base.DesignMode)
            {
                TypeDescriptor.GetProperties(component)["WordWrap"].SetValue(component, true);
                TypeDescriptor.GetProperties(component)["TextAlignment"].SetValue(component, eStyleTextAlignment.Near);
                TypeDescriptor.GetProperties(component)["TextLineAlignment"].SetValue(component, eStyleTextAlignment.Near);
                TypeDescriptor.GetProperties(component)["BackColorGradientAngle"].SetValue(component, (int) 90);
                TypeDescriptor.GetProperties(component)["BorderColor"].SetValue(component, Color.DimGray);
                TypeDescriptor.GetProperties(component)["BorderWidth"].SetValue(component, 1);
                TypeDescriptor.GetProperties(component)["TextColor"].SetValue(component, Color.Black);
                TypeDescriptor.GetProperties(component)["Border"].SetValue(component, eStyleBorderType.Solid);
                TypeDescriptor.GetProperties(component)["CornerType"].SetValue(component, eCornerType.Rounded);
                TypeDescriptor.GetProperties(component)["CornerDiameter"].SetValue(component, 2);
            }
            else
            {
                component.WordWrap = true;
                component.TextAlignment = eStyleTextAlignment.Near;
                component.TextLineAlignment = eStyleTextAlignment.Near;
                component.BackColorGradientAngle = 90;
                component.BorderColor = Color.DimGray;
                component.BorderWidth = 1;
                component.TextColor = Color.Black;
                component.Border = eStyleBorderType.Solid;
                component.CornerType = eCornerType.Rounded;
                component.CornerDiameter = 2;
            }
            switch (c)
            {
                case eTooltipColor.Blue:
                    empty = Color.FromArgb(0xdd, 230, 0xf7);
                    color = Color.FromArgb(0x8a, 0xa8, 0xe4);
                    break;

                case eTooltipColor.Yellow:
                    empty = Color.FromArgb(0xff, 0xf4, 0xd5);
                    color = Color.FromArgb(0xff, 0xd8, 0x69);
                    break;

                case eTooltipColor.Green:
                    empty = Color.FromArgb(0xea, 240, 0xe2);
                    color = Color.FromArgb(0xb7, 0xc9, 0x97);
                    break;

                case eTooltipColor.Red:
                    empty = Color.FromArgb(0xf9, 0xe1, 0xe2);
                    color = Color.FromArgb(0xee, 0x95, 0x97);
                    break;

                case eTooltipColor.Purple:
                    empty = Color.FromArgb(0xea, 0xe3, 0xf5);
                    color = Color.FromArgb(180, 0x9e, 0xde);
                    break;

                case eTooltipColor.Cyan:
                    empty = Color.FromArgb(0xe3, 0xec, 0xf3);
                    color = Color.FromArgb(0x9b, 0xbb, 210);
                    break;

                case eTooltipColor.Orange:
                    empty = Color.FromArgb(0xfc, 0xe9, 0xd9);
                    color = Color.FromArgb(0xf6, 0xb0, 120);
                    break;

                case eTooltipColor.Magenta:
                    empty = Color.FromArgb(0xf3, 0xe5, 0xec);
                    color = Color.FromArgb(0xd5, 0xa4, 0xbb);
                    break;

                case eTooltipColor.BlueMist:
                    empty = Color.FromArgb(0xe3, 0xec, 0xf3);
                    color = Color.FromArgb(0x9b, 0xbb, 210);
                    break;

                case eTooltipColor.PurpleMist:
                    empty = Color.FromArgb(0xe8, 0xe3, 0xea);
                    color = Color.FromArgb(0xab, 0x9c, 0xb7);
                    break;

                case eTooltipColor.Tan:
                    empty = Color.FromArgb(0xf8, 0xf2, 0xe2);
                    color = Color.FromArgb(0xe8, 0xd1, 0x99);
                    break;

                case eTooltipColor.Lemon:
                    empty = Color.FromArgb(0xfc, 0xfd, 0xd7);
                    color = Color.FromArgb(0xf5, 0xf9, 0x6f);
                    break;

                case eTooltipColor.Apple:
                    empty = Color.FromArgb(0xe8, 0xf8, 0xe0);
                    color = Color.FromArgb(0xad, 0xe7, 0x92);
                    break;

                case eTooltipColor.Teal:
                    empty = Color.FromArgb(0xcd, 0xec, 240);
                    color = Color.FromArgb(0x4e, 0xbc, 0xca);
                    break;

                case eTooltipColor.Silver:
                    empty = Color.FromArgb(0xe1, 0xe1, 0xe8);
                    color = Color.FromArgb(0x95, 0x95, 170);
                    break;

                case eTooltipColor.Office2003:
                    if (base.DesignMode)
                    {
                        TypeDescriptor.GetProperties(component)["BackColor"].SetValue(component, Color.White);
                        TypeDescriptor.GetProperties(component)["BackColor2SchemePart"].SetValue(component, eColorSchemePart.MenuSide);
                    }
                    else
                    {
                        component.BackColor = Color.White;
                        component.BackColor2SchemePart = eColorSchemePart.MenuSide;
                    }
                    break;

                case eTooltipColor.Gray:
                    empty = Color.White;
                    color = ColorScheme.GetColor("E4E4F0");
                    break;

                case eTooltipColor.System:
                    if (GlobalManager.Renderer is Office2007Renderer)
                    {
                        Office2007ColorTable colorTable = ((Office2007Renderer) GlobalManager.Renderer).ColorTable;
                        empty = colorTable.SuperTooltip.BackgroundColors.Start;
                        color = colorTable.SuperTooltip.BackgroundColors.End;
                        component.TextColor = colorTable.SuperTooltip.TextColor;
                    }
                    break;

                default:
                    empty = Color.Empty;
                    color = Color.Empty;
                    break;
            }
            if (!empty.IsEmpty)
            {
                if (base.DesignMode)
                {
                    TypeDescriptor.GetProperties(component)["BackColor"].SetValue(component, empty);
                }
                else
                {
                    component.BackColor = empty;
                }
            }
            if (!color.IsEmpty)
            {
                if (base.DesignMode)
                {
                    TypeDescriptor.GetProperties(component)["BackColor2"].SetValue(component, color);
                }
                else
                {
                    component.BackColor2 = color;
                }
            }
            this.SetRegion();
        }

        private unsafe Size GetAutoSize()
        {
            FastReport.DevComponents.DotNetBar.Padding headerPadding = this.GetHeaderPadding();
            FastReport.DevComponents.DotNetBar.Padding footerPadding = this.GetFooterPadding();
            FastReport.DevComponents.DotNetBar.Padding textPadding = this.GetTextPadding();
            FastReport.DevComponents.DotNetBar.Padding imagePadding = this.GetImagePadding();
            Size empty = Size.Empty;
            Font prototype = this.Font;
            if (this.Style.Font != null)
            {
                prototype = this.Style.Font;
            }
            Font font = new Font(prototype, (this.m_ShowTooltipDescription || (this.m_HeaderText == "")) ? FontStyle.Bold : FontStyle.Regular);
            Graphics g = base.CreateGraphics();
            if (base.AntiAlias)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
            }
            try
            {
                if ((this.m_HeaderText != "") && this.HeaderVisible)
                {
                    Size size = Size.Empty;
                    if (this.m_HeaderMarkup == null)
                    {
                        size = TextDrawing.MeasureString(g, this.m_HeaderText, font);
                    }
                    else
                    {
                        MarkupDrawContext d = new MarkupDrawContext(g, prototype, Color.Black, this.RightToLeft == RightToLeft.Yes);
                        this.m_HeaderMarkup.Measure(new Size(0x400, 1), d);
                        size = this.m_HeaderMarkup.Bounds.Size;
                        this.m_HeaderMarkup.Arrange(new Rectangle(Point.Empty, size), d);
                        size = this.m_HeaderMarkup.Bounds.Size;
                    }
                    Size* sizePtr1 = &size;
                    sizePtr1.Width += 2;
                    Size* sizePtr2 = &size;
                    sizePtr2.Height += 2;
                    Size* sizePtr3 = &size;
                    sizePtr3.Width += headerPadding.Horizontal;
                    Size* sizePtr4 = &size;
                    sizePtr4.Height += headerPadding.Vertical;
                    if (size.Width > empty.Width)
                    {
                        empty.Width = size.Width;
                    }
                    Size* sizePtr5 = &empty;
                    sizePtr5.Height += size.Height;
                }
                if ((this.m_FooterText != "") && (this.FooterVisible && (this.m_ShowTooltipDescription || (this.m_HeaderText == ""))))
                {
                    Size size = Size.Empty;
                    if (this.m_FooterMarkup == null)
                    {
                        size = TextDrawing.MeasureString(g, this.m_FooterText, font);
                    }
                    else
                    {
                        MarkupDrawContext d = new MarkupDrawContext(g, prototype, Color.Black, this.RightToLeft == RightToLeft.Yes);
                        this.m_FooterMarkup.Measure(new Size(0x400, 1), d);
                        size = this.m_FooterMarkup.Bounds.Size;
                        this.m_FooterMarkup.Arrange(new Rectangle(Point.Empty, size), d);
                        size = this.m_FooterMarkup.Bounds.Size;
                    }
                    Size* sizePtr6 = &size;
                    sizePtr6.Width += 2;
                    Size* sizePtr7 = &size;
                    sizePtr7.Height += 2;
                    if (this.m_FooterImage != null)
                    {
                        Size* sizePtr8 = &size;
                        sizePtr8.Width += this.m_FooterImage.Width + this.m_FooterImageSpacing;
                        if (this.m_FooterImage.Height > size.Height)
                        {
                            size.Height = this.m_FooterImage.Height;
                        }
                    }
                    Size* sizePtr9 = &size;
                    sizePtr9.Width += footerPadding.Horizontal;
                    Size* sizePtr10 = &size;
                    sizePtr10.Height += footerPadding.Vertical;
                    if (size.Width > empty.Width)
                    {
                        empty.Width = size.Width;
                    }
                    Size* sizePtr11 = &empty;
                    sizePtr11.Height += size.Height;
                }
                if (this.m_ShowTooltipDescription || (this.m_HeaderText == ""))
                {
                    if (this.Text == "")
                    {
                        if (this.m_BodyImage != null)
                        {
                            if ((this.m_BodyImage.Width + imagePadding.Horizontal) > empty.Width)
                            {
                                empty.Width = this.m_BodyImage.Width + imagePadding.Horizontal;
                            }
                            Size* sizePtr16 = &empty;
                            sizePtr16.Height += this.m_BodyImage.Height + imagePadding.Vertical;
                        }
                    }
                    else
                    {
                        int width;
                        if (empty.Width < this.m_MinimumTooltipSize.Width)
                        {
                            width = this.m_MinimumTooltipSize.Width;
                        }
                        if (this.m_MaximumWidth > 0)
                        {
                            width = 0x1388;
                        }
                        Size size = Size.Empty;
                        if (this.m_BodyMarkup == null)
                        {
                            size = TextDrawing.MeasureString(g, this.Text, prototype, width, this.Style.TextFormat);
                            if ((size.Height > (size.Width * 1.75)) && (size.Width > (prototype.Height * 2)))
                            {
                                size = TextDrawing.MeasureString(g, this.Text, prototype, (int) (size.Height * 0.75), this.Style.TextFormat);
                            }
                        }
                        else
                        {
                            MarkupDrawContext d = new MarkupDrawContext(g, prototype, Color.Black, this.RightToLeft == RightToLeft.Yes);
                            this.m_BodyMarkup.Measure(new Size(width, 1), d);
                            size = this.m_BodyMarkup.Bounds.Size;
                            if ((size.Height > (size.Width * 1.75)) && (size.Width > (prototype.Height * 2)))
                            {
                                width = (int) (size.Height * 0.75);
                            }
                            this.m_BodyMarkup.Arrange(new Rectangle(Point.Empty, new Size(width, 1)), d);
                            size = this.m_BodyMarkup.Bounds.Size;
                        }
                        Size* sizePtr12 = &size;
                        sizePtr12.Width += textPadding.Horizontal;
                        Size* sizePtr13 = &size;
                        sizePtr13.Height += textPadding.Vertical;
                        if (this.m_BodyImage != null)
                        {
                            Size* sizePtr14 = &size;
                            sizePtr14.Width += this.m_BodyImage.Width + imagePadding.Horizontal;
                            if ((this.m_BodyImage.Height + imagePadding.Vertical) > size.Height)
                            {
                                size.Height = this.m_BodyImage.Height + imagePadding.Vertical;
                            }
                        }
                        if (size.Width > empty.Width)
                        {
                            empty.Width = size.Width;
                        }
                        Size* sizePtr15 = &empty;
                        sizePtr15.Height += size.Height;
                    }
                }
            }
            finally
            {
                g.Dispose();
                font.Dispose();
            }
            Size* sizePtr17 = &empty;
            sizePtr17.Width += ElementStyleLayout.HorizontalStyleWhiteSpace(this.Style);
            Size* sizePtr18 = &empty;
            sizePtr18.Height += ElementStyleLayout.VerticalStyleWhiteSpace(this.Style);
            if (empty.Width < this.m_MinimumTooltipSize.Width)
            {
                empty.Width = this.m_MinimumTooltipSize.Width;
            }
            if (empty.Height < this.m_MinimumTooltipSize.Height)
            {
                empty.Height = this.m_MinimumTooltipSize.Height;
            }
            return empty;
        }

        public unsafe Size GetFixedWidthSize(int width)
        {
            int num;
            FastReport.DevComponents.DotNetBar.Padding headerPadding = this.GetHeaderPadding();
            FastReport.DevComponents.DotNetBar.Padding footerPadding = this.GetFooterPadding();
            FastReport.DevComponents.DotNetBar.Padding textPadding = this.GetTextPadding();
            FastReport.DevComponents.DotNetBar.Padding imagePadding = this.GetImagePadding();
            Size empty = Size.Empty;
            if ((width - ElementStyleLayout.HorizontalStyleWhiteSpace(this.Style)) <= 6)
            {
                num = 0x10;
            }
            Font prototype = this.Font;
            if (this.Style.Font != null)
            {
                prototype = this.Style.Font;
            }
            Font font = new Font(prototype, (this.m_ShowTooltipDescription || (this.m_HeaderText == "")) ? FontStyle.Bold : FontStyle.Regular);
            Graphics g = base.CreateGraphics();
            if (base.AntiAlias)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
            }
            try
            {
                if ((this.m_HeaderText != "") && this.HeaderVisible)
                {
                    Size size = Size.Empty;
                    int proposedWidth = num - headerPadding.Horizontal;
                    if (proposedWidth <= 1)
                    {
                        proposedWidth = 2;
                    }
                    if (this.m_HeaderMarkup == null)
                    {
                        size = TextDrawing.MeasureString(g, this.m_HeaderText, font, proposedWidth, eTextFormat.WordBreak);
                    }
                    else
                    {
                        MarkupDrawContext d = new MarkupDrawContext(g, prototype, Color.Black, this.RightToLeft == RightToLeft.Yes);
                        this.m_HeaderMarkup.Measure(new Size(proposedWidth, 1), d);
                        size = this.m_HeaderMarkup.Bounds.Size;
                        this.m_HeaderMarkup.Arrange(new Rectangle(Point.Empty, size), d);
                        size = this.m_HeaderMarkup.Bounds.Size;
                    }
                    Size* sizePtr1 = &size;
                    sizePtr1.Height += 2;
                    Size* sizePtr2 = &size;
                    sizePtr2.Height += headerPadding.Vertical;
                    Size* sizePtr3 = &empty;
                    sizePtr3.Height += size.Height;
                }
                if ((this.m_FooterText != "") && (this.FooterVisible && (this.m_ShowTooltipDescription || (this.m_HeaderText == ""))))
                {
                    Size size = Size.Empty;
                    int proposedWidth = num - footerPadding.Horizontal;
                    if (this.m_FooterImage != null)
                    {
                        proposedWidth -= this.m_FooterImage.Width + this.m_FooterImageSpacing;
                    }
                    if (proposedWidth <= 1)
                    {
                        proposedWidth = 2;
                    }
                    if (this.m_FooterMarkup == null)
                    {
                        size = TextDrawing.MeasureString(g, this.m_FooterText, font, proposedWidth, eTextFormat.WordBreak);
                    }
                    else
                    {
                        MarkupDrawContext d = new MarkupDrawContext(g, prototype, Color.Black, this.RightToLeft == RightToLeft.Yes);
                        this.m_FooterMarkup.Measure(new Size(proposedWidth, 1), d);
                        size = this.m_FooterMarkup.Bounds.Size;
                        this.m_FooterMarkup.Arrange(new Rectangle(Point.Empty, size), d);
                        size = this.m_FooterMarkup.Bounds.Size;
                    }
                    Size* sizePtr4 = &size;
                    sizePtr4.Height += 2;
                    if ((this.m_FooterImage != null) && (this.m_FooterImage.Height > size.Height))
                    {
                        size.Height = this.m_FooterImage.Height;
                    }
                    Size* sizePtr5 = &size;
                    sizePtr5.Height += footerPadding.Vertical;
                    Size* sizePtr6 = &empty;
                    sizePtr6.Height += size.Height;
                }
                if (this.m_ShowTooltipDescription || (this.m_HeaderText == ""))
                {
                    if (this.Text == "")
                    {
                        if (this.m_BodyImage != null)
                        {
                            Size* sizePtr9 = &empty;
                            sizePtr9.Height += this.m_BodyImage.Height + imagePadding.Vertical;
                        }
                    }
                    else
                    {
                        int proposedWidth = num - textPadding.Horizontal;
                        if (this.m_BodyImage != null)
                        {
                            proposedWidth -= this.m_BodyImage.Width + imagePadding.Horizontal;
                        }
                        if (proposedWidth <= 1)
                        {
                            proposedWidth = 2;
                        }
                        Size size = Size.Empty;
                        if (this.m_BodyMarkup == null)
                        {
                            size = TextDrawing.MeasureString(g, this.Text, prototype, proposedWidth, this.Style.TextFormat);
                        }
                        else
                        {
                            MarkupDrawContext d = new MarkupDrawContext(g, prototype, Color.Black, this.RightToLeft == RightToLeft.Yes);
                            this.m_BodyMarkup.Measure(new Size(proposedWidth, 1), d);
                            size = this.m_BodyMarkup.Bounds.Size;
                            if (size.Height > (size.Width * 1.75))
                            {
                                proposedWidth = (int) (size.Height * 0.75);
                            }
                            this.m_BodyMarkup.Arrange(new Rectangle(Point.Empty, new Size(proposedWidth, 1)), d);
                            size = this.m_BodyMarkup.Bounds.Size;
                        }
                        Size* sizePtr7 = &size;
                        sizePtr7.Height += textPadding.Vertical;
                        if ((this.m_BodyImage != null) && ((this.m_BodyImage.Height + imagePadding.Vertical) > size.Height))
                        {
                            size.Height = this.m_BodyImage.Height + imagePadding.Vertical;
                        }
                        Size* sizePtr8 = &empty;
                        sizePtr8.Height += size.Height;
                    }
                }
            }
            finally
            {
                g.Dispose();
                font.Dispose();
            }
            empty.Width = width;
            Size* sizePtr10 = &empty;
            sizePtr10.Height += ElementStyleLayout.VerticalStyleWhiteSpace(this.Style);
            return empty;
        }

        private FastReport.DevComponents.DotNetBar.Padding GetFooterPadding() => 
            new FastReport.DevComponents.DotNetBar.Padding(6, 6, 4, 6);

        private FastReport.DevComponents.DotNetBar.Padding GetHeaderPadding() => 
            new FastReport.DevComponents.DotNetBar.Padding(6, 6, 2, 2);

        private FastReport.DevComponents.DotNetBar.Padding GetImagePadding() => 
            new FastReport.DevComponents.DotNetBar.Padding(6, 6, 6, 6);

        public override Size GetPreferredSize(Size proposedSize) => 
            BarFunctions.IsHandleValid(this) ? this.GetAutoSize() : proposedSize;

        private FastReport.DevComponents.DotNetBar.Padding GetTextPadding()
        {
            if (((this.m_HeaderText != "") && this.HeaderVisible) || ((this.m_FooterText != "") && this.FooterVisible))
            {
                return ((this.RightToLeft != RightToLeft.Yes) ? new FastReport.DevComponents.DotNetBar.Padding(14, 6, 4, 4) : new FastReport.DevComponents.DotNetBar.Padding(6, 14, 4, 4));
            }
            return new FastReport.DevComponents.DotNetBar.Padding(1, 1, 1, 1);
        }

        private void Markup_HyperLinkClick(object sender, EventArgs e)
        {
            HyperLink link = sender as HyperLink;
            if (link != null)
            {
                this.OnMarkupLinkClick(new MarkupLinkClickEventArgs(link.Name, link.HRef));
            }
        }

        protected override void OnClick(EventArgs e)
        {
            if (this.m_BodyMarkup != null)
            {
                this.m_BodyMarkup.Click(this);
            }
            if (this.m_HeaderMarkup != null)
            {
                this.m_HeaderMarkup.Click(this);
            }
            if (this.m_FooterMarkup != null)
            {
                this.m_FooterMarkup.Click(this);
            }
            base.OnClick(e);
        }

        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            if (this.m_DropShadow != null)
            {
                NativeFunctions.SetWindowPos(this.m_DropShadow.Handle, new IntPtr(0), base.Left + 3, base.Top + 3, 0, 0, 0x51);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (this.m_BodyMarkup != null)
            {
                this.m_BodyMarkup.MouseDown(this, e);
            }
            if (this.m_HeaderMarkup != null)
            {
                this.m_HeaderMarkup.MouseDown(this, e);
            }
            if (this.m_FooterMarkup != null)
            {
                this.m_FooterMarkup.MouseDown(this, e);
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (this.m_BodyMarkup != null)
            {
                this.m_BodyMarkup.MouseLeave(this);
            }
            if (this.m_HeaderMarkup != null)
            {
                this.m_HeaderMarkup.MouseLeave(this);
            }
            if (this.m_FooterMarkup != null)
            {
                this.m_FooterMarkup.MouseLeave(this);
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (this.m_BodyMarkup != null)
            {
                this.m_BodyMarkup.MouseMove(this, e);
            }
            if (this.m_HeaderMarkup != null)
            {
                this.m_HeaderMarkup.MouseMove(this, e);
            }
            if (this.m_FooterMarkup != null)
            {
                this.m_FooterMarkup.MouseMove(this, e);
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (this.m_BodyMarkup != null)
            {
                this.m_BodyMarkup.MouseUp(this, e);
            }
            if (this.m_HeaderMarkup != null)
            {
                this.m_HeaderMarkup.MouseUp(this, e);
            }
            if (this.m_FooterMarkup != null)
            {
                this.m_FooterMarkup.MouseUp(this, e);
            }
            base.OnMouseUp(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            string text = this.Text;
            if (!MarkupParser.IsMarkup(ref text))
            {
                this.m_BodyMarkup = null;
            }
            else
            {
                this.m_BodyMarkup = MarkupParser.Parse(text);
                if (this.m_BodyMarkup != null)
                {
                    this.m_BodyMarkup.HyperLinkClick += new EventHandler(this.Markup_HyperLinkClick);
                }
            }
            base.OnTextChanged(e);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            if (!base.Visible && (this.m_DropShadow != null))
            {
                this.m_DropShadow.Hide();
                this.m_DropShadow.Dispose();
                this.m_DropShadow = null;
            }
            base.OnVisibleChanged(e);
        }

        protected override unsafe void PaintInnerContent(PaintEventArgs e, ElementStyle style, bool paintText)
        {
            base.PaintInnerContent(e, style, false);
            if (paintText)
            {
                Rectangle clientRectangle = base.ClientRectangle;
                Rectangle* rectanglePtr1 = &clientRectangle;
                rectanglePtr1.X += ElementStyleLayout.LeftWhiteSpace(this.Style);
                Rectangle* rectanglePtr2 = &clientRectangle;
                rectanglePtr2.Width -= ElementStyleLayout.HorizontalStyleWhiteSpace(this.Style);
                Rectangle* rectanglePtr3 = &clientRectangle;
                rectanglePtr3.Y += ElementStyleLayout.TopWhiteSpace(this.Style);
                Rectangle* rectanglePtr4 = &clientRectangle;
                rectanglePtr4.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(this.Style);
                if ((clientRectangle.Width > 4) && (clientRectangle.Height > 4))
                {
                    Graphics g = e.Graphics;
                    Font prototype = this.Font;
                    if (this.Style.Font != null)
                    {
                        prototype = this.Style.Font;
                    }
                    Font defaultFont = new Font(prototype, (this.m_ShowTooltipDescription || (this.m_HeaderText == "")) ? FontStyle.Bold : FontStyle.Regular);
                    FastReport.DevComponents.DotNetBar.Padding headerPadding = this.GetHeaderPadding();
                    FastReport.DevComponents.DotNetBar.Padding footerPadding = this.GetFooterPadding();
                    FastReport.DevComponents.DotNetBar.Padding textPadding = this.GetTextPadding();
                    FastReport.DevComponents.DotNetBar.Padding imagePadding = this.GetImagePadding();
                    try
                    {
                        ElementStyleDisplayInfo info = new ElementStyleDisplayInfo(style, g, Rectangle.Empty);
                        if ((this.m_HeaderText != "") && this.HeaderVisible)
                        {
                            Rectangle clipRectangle = new Rectangle(clientRectangle.X + headerPadding.Left, clientRectangle.Y + headerPadding.Top, clientRectangle.Width - headerPadding.Horizontal, clientRectangle.Height - headerPadding.Vertical);
                            Size empty = Size.Empty;
                            if (this.m_HeaderMarkup != null)
                            {
                                if ((clipRectangle.Width > 0) && (clipRectangle.Height > 0))
                                {
                                    MarkupDrawContext d = new MarkupDrawContext(g, prototype, info.Style.TextColor, this.RightToLeft == RightToLeft.Yes, clipRectangle, true);
                                    this.m_HeaderMarkup.Arrange(clipRectangle, d);
                                    this.m_HeaderMarkup.Render(d);
                                    empty = this.m_HeaderMarkup.Bounds.Size;
                                }
                            }
                            else
                            {
                                info.Bounds = clipRectangle;
                                eTextFormat wordBreak = eTextFormat.WordBreak;
                                if (this.RightToLeft == RightToLeft.Yes)
                                {
                                    wordBreak |= eTextFormat.RightToLeft;
                                }
                                ElementStyleDisplay.PaintText(info, this.m_HeaderText, defaultFont, true, wordBreak);
                                empty = TextDrawing.MeasureString(g, this.m_HeaderText, defaultFont, clipRectangle.Width, wordBreak);
                            }
                            Size* sizePtr1 = &empty;
                            sizePtr1.Width += headerPadding.Horizontal;
                            Size* sizePtr2 = &empty;
                            sizePtr2.Height += headerPadding.Vertical;
                            Rectangle* rectanglePtr5 = &clientRectangle;
                            rectanglePtr5.Y += empty.Height;
                            Rectangle* rectanglePtr6 = &clientRectangle;
                            rectanglePtr6.Height -= empty.Height;
                        }
                        if ((this.m_FooterText != "") && (this.FooterVisible && ((clientRectangle.Width > 0) && ((clientRectangle.Height > 0) && (this.m_ShowTooltipDescription || (this.m_HeaderText == ""))))))
                        {
                            Size empty = Size.Empty;
                            eTextFormat wordBreak = eTextFormat.WordBreak;
                            empty = (this.m_FooterMarkup != null) ? this.m_FooterMarkup.Bounds.Size : TextDrawing.MeasureString(g, this.m_FooterText, defaultFont, (int) (clientRectangle.Width - footerPadding.Horizontal), wordBreak);
                            if ((this.m_FooterImage != null) && (this.m_FooterImage.Height > empty.Height))
                            {
                                empty.Height = this.m_FooterImage.Height;
                            }
                            Rectangle clipRectangle = new Rectangle(clientRectangle.X + footerPadding.Left, (clientRectangle.Bottom - empty.Height) - footerPadding.Bottom, clientRectangle.Width - footerPadding.Horizontal, empty.Height);
                            if (this.FooterSeparator)
                            {
                                using (Pen pen = new Pen(style.BorderColor, 1f))
                                {
                                    g.DrawLine(pen, 0, (clipRectangle.Y - footerPadding.Top) - 1, base.ClientRectangle.Right, (clipRectangle.Y - footerPadding.Top) - 1);
                                }
                            }
                            if (this.m_FooterImage != null)
                            {
                                g.DrawImage(this.m_FooterImage, new Rectangle(clipRectangle.X, clipRectangle.Y + ((clipRectangle.Height - this.m_FooterImage.Height) / 2), this.m_FooterImage.Width, this.m_FooterImage.Height));
                                Rectangle* rectanglePtr7 = &clipRectangle;
                                rectanglePtr7.X += this.m_FooterImage.Width + this.m_FooterImageSpacing;
                                Rectangle* rectanglePtr8 = &clipRectangle;
                                rectanglePtr8.Width -= this.m_FooterImage.Width + this.m_FooterImageSpacing;
                            }
                            if ((clipRectangle.Width > 0) && (clipRectangle.Height > 0))
                            {
                                if (this.m_FooterMarkup != null)
                                {
                                    MarkupDrawContext d = new MarkupDrawContext(g, prototype, info.Style.TextColor, this.RightToLeft == RightToLeft.Yes, clipRectangle, true);
                                    this.m_FooterMarkup.Arrange(clipRectangle, d);
                                    this.m_FooterMarkup.Render(d);
                                    empty = this.m_FooterMarkup.Bounds.Size;
                                }
                                else
                                {
                                    info.Bounds = clipRectangle;
                                    wordBreak |= eTextFormat.VerticalCenter;
                                    if (this.RightToLeft == RightToLeft.Yes)
                                    {
                                        wordBreak |= eTextFormat.RightToLeft;
                                    }
                                    ElementStyleDisplay.PaintText(info, this.m_FooterText, defaultFont, true, wordBreak);
                                }
                            }
                            Size* sizePtr3 = &empty;
                            sizePtr3.Width += footerPadding.Horizontal;
                            Size* sizePtr4 = &empty;
                            sizePtr4.Height += footerPadding.Vertical;
                            Rectangle* rectanglePtr9 = &clientRectangle;
                            rectanglePtr9.Height -= empty.Height;
                        }
                        if (this.m_ShowTooltipDescription || (this.m_HeaderText == ""))
                        {
                            if (this.m_BodyImage != null)
                            {
                                Rectangle rect = new Rectangle(clientRectangle.X + imagePadding.Left, clientRectangle.Y + imagePadding.Top, this.m_BodyImage.Width, this.m_BodyImage.Height);
                                g.DrawImage(this.m_BodyImage, rect);
                                Rectangle* rectanglePtr10 = &clientRectangle;
                                rectanglePtr10.X += imagePadding.Horizontal + this.m_BodyImage.Width;
                                Rectangle* rectanglePtr11 = &clientRectangle;
                                rectanglePtr11.Width -= imagePadding.Horizontal + this.m_BodyImage.Width;
                            }
                            if (((this.Text != "") && (clientRectangle.Width > 0)) && (clientRectangle.Height > 0))
                            {
                                Rectangle clipRectangle = new Rectangle(clientRectangle.X + textPadding.Left, clientRectangle.Y + textPadding.Top, clientRectangle.Width - textPadding.Horizontal, clientRectangle.Height - textPadding.Vertical);
                                if (this.m_BodyMarkup != null)
                                {
                                    if ((clipRectangle.Width > 0) && (clipRectangle.Height > 0))
                                    {
                                        MarkupDrawContext d = new MarkupDrawContext(g, prototype, info.Style.TextColor, this.RightToLeft == RightToLeft.Yes, clipRectangle, true);
                                        this.m_BodyMarkup.Arrange(clipRectangle, d);
                                        this.m_BodyMarkup.Render(d);
                                    }
                                }
                                else
                                {
                                    info.Bounds = clipRectangle;
                                    if ((clipRectangle.Width > 0) && (clipRectangle.Height > 0))
                                    {
                                        eTextFormat textFormat = info.Style.TextFormat;
                                        if (this.RightToLeft == RightToLeft.Yes)
                                        {
                                            textFormat |= eTextFormat.RightToLeft;
                                        }
                                        ElementStyleDisplay.PaintText(info, this.Text, prototype, false, textFormat);
                                    }
                                }
                            }
                        }
                    }
                    finally
                    {
                        defaultFont.Dispose();
                    }
                }
            }
        }

        public void RecalcSize()
        {
            base.Size = this.GetAutoSize();
        }

        public unsafe void ShowTooltip(SuperTooltipInfo info, int x, int y, bool enforceScreenPosition)
        {
            this.UpdateWithSuperTooltipInfo(info);
            if ((info.CustomSize.Width > (ElementStyleLayout.HorizontalStyleWhiteSpace(this.GetStyle()) + 4)) && (info.CustomSize.Height == 0))
            {
                base.Size = this.GetFixedWidthSize(info.CustomSize.Width);
            }
            else if (!info.CustomSize.IsEmpty && ((info.CustomSize.Width >= (ElementStyleLayout.HorizontalStyleWhiteSpace(this.GetStyle()) + 4)) && (info.CustomSize.Height >= (ElementStyleLayout.VerticalStyleWhiteSpace(this.GetStyle()) + 4))))
            {
                base.Size = info.CustomSize;
            }
            else
            {
                this.RecalcSize();
                if ((this.m_MaximumWidth > 0) && (base.Size.Width > this.m_MaximumWidth))
                {
                    base.Size = this.GetFixedWidthSize(this.m_MaximumWidth);
                }
            }
            bool flag = true;
            if (enforceScreenPosition)
            {
                ScreenInformation information = BarFunctions.ScreenFromPoint(Control.MousePosition);
                if (information != null)
                {
                    Rectangle rectangle = new Rectangle(x, y, base.Width, base.Height);
                    Size size = information.WorkingArea.Size;
                    Size* sizePtr1 = &size;
                    sizePtr1.Width -= (int) (size.Width * 0.2f);
                    if (rectangle.Right > information.WorkingArea.Right)
                    {
                        rectangle.X -= rectangle.Right - information.WorkingArea.Right;
                    }
                    if (rectangle.Bottom > information.Bounds.Bottom)
                    {
                        rectangle.Y = information.Bounds.Bottom - rectangle.Height;
                    }
                    if (rectangle.Contains(Control.MousePosition.X, Control.MousePosition.Y))
                    {
                        rectangle.Y = (((rectangle.Height + Control.MousePosition.Y) + 1) > information.WorkingArea.Height) ? ((Control.MousePosition.Y - rectangle.Height) - SystemInformation.CursorSize.Height) : (Control.MousePosition.Y + SystemInformation.CursorSize.Height);
                    }
                    base.Bounds = rectangle;
                    flag = false;
                }
            }
            if (!base.IsHandleCreated)
            {
                base.CreateControl();
            }
            Point empty = Point.Empty;
            if (!flag)
            {
                empty = base.Location;
            }
            else
            {
                empty = new Point(x, y);
                base.Location = empty;
            }
            if (NativeFunctions.ShowDropShadow)
            {
                if (this.m_DropShadow == null)
                {
                    this.m_DropShadow = new PopupShadow(NativeFunctions.AlphaBlendingSupported);
                    this.m_DropShadow.CreateControl();
                }
                this.m_DropShadow.Hide();
            }
            if (NativeFunctions.ShowDropShadow && ((Environment.OSVersion.Version.Major >= 5) && !NativeFunctions.IsTerminalSession()))
            {
                NativeFunctions.AnimateWindow(base.Handle, 100, 0x80000);
            }
            else
            {
                NativeFunctions.SetWindowPos(base.Handle, new IntPtr(0), 0, 0, 0, 0, 0x53);
            }
            if (this.m_DropShadow != null)
            {
                NativeFunctions.SetWindowPos(this.m_DropShadow.Handle, base.Handle, empty.X + 3, empty.Y + 3, base.Width, base.Height, 80);
                this.m_DropShadow.UpdateShadow();
            }
        }

        public void UpdateShadow()
        {
            if (this.m_DropShadow != null)
            {
                NativeFunctions.SetWindowPos(this.m_DropShadow.Handle, base.Handle, base.Left + 3, base.Top + 3, base.Width, base.Height, 80);
                this.m_DropShadow.UpdateShadow();
            }
        }

        internal void UpdateSuperTooltipSize(SuperTooltipInfo info)
        {
            this.UpdateWithSuperTooltipInfo(info);
            if ((info.CustomSize.Width > (ElementStyleLayout.HorizontalStyleWhiteSpace(this.GetStyle()) + 4)) && (info.CustomSize.Height == 0))
            {
                base.Size = this.GetFixedWidthSize(info.CustomSize.Width);
            }
            else if (!info.CustomSize.IsEmpty && ((info.CustomSize.Width >= (ElementStyleLayout.HorizontalStyleWhiteSpace(this.GetStyle()) + 4)) && (info.CustomSize.Height >= (ElementStyleLayout.VerticalStyleWhiteSpace(this.GetStyle()) + 4))))
            {
                base.Size = info.CustomSize;
            }
            else
            {
                this.RecalcSize();
                if ((this.m_MaximumWidth > 0) && (base.Size.Width > this.m_MaximumWidth))
                {
                    base.Size = this.GetFixedWidthSize(this.m_MaximumWidth);
                }
            }
        }

        public void UpdateWithSuperTooltipInfo(SuperTooltipInfo info)
        {
            info.BodyText ??= "";
            info.FooterText ??= "";
            this.m_BodyImage = info.BodyImage;
            this.Text = info.BodyText;
            this.m_FooterImage = info.FooterImage;
            this.FooterText = info.FooterText;
            this.m_FooterVisible = info.FooterVisible;
            this.HeaderText = info.HeaderText;
            this.m_HeaderVisible = info.HeaderVisible;
            this.PredefinedColor = info.Color;
        }

        protected override void WndProc(ref Message m)
        {
            if ((m.Msg == 0x21) && !this.m_MouseActivateEnabled)
            {
                m.Result = new IntPtr(3);
            }
            else
            {
                base.WndProc(ref m);
            }
        }

        [Browsable(true), Category("Behavior"), Description("Indicates whether complete tooltip is shown including header, body and footer. When set to false only tooltip header is shown."), DefaultValue(true)]
        public bool ShowTooltipDescription
        {
            get => 
                this.m_ShowTooltipDescription;
            set => 
                this.m_ShowTooltipDescription = value;
        }

        [Description("Indicates maximum width of the super tooltip."), Category("Appearance"), DefaultValue(0), Browsable(true)]
        public int MaximumWidth
        {
            get => 
                this.m_MaximumWidth;
            set => 
                this.m_MaximumWidth = value;
        }

        [DefaultValue(0)]
        public eTooltipColor PredefinedColor
        {
            get => 
                this.m_PredefinedColor;
            set
            {
                this.m_PredefinedColor = value;
                this.ApplyColors(value);
                this.Refresh();
            }
        }

        internal BodyElement BodyMarkup =>
            this.m_BodyMarkup;

        public Size MinimumTooltipSize
        {
            get => 
                this.m_MinimumTooltipSize;
            set => 
                this.m_MinimumTooltipSize = value;
        }

        [DefaultValue((string) null)]
        public Image BodyImage
        {
            get => 
                this.m_BodyImage;
            set => 
                this.m_BodyImage = value;
        }

        [DefaultValue((string) null)]
        public Image FooterImage
        {
            get => 
                this.m_FooterImage;
            set => 
                this.m_FooterImage = value;
        }

        [DefaultValue(""), Browsable(true)]
        public string HeaderText
        {
            get => 
                this.m_HeaderText;
            set
            {
                this.m_HeaderText = value;
                if (!MarkupParser.IsMarkup(ref this.m_HeaderText))
                {
                    this.m_HeaderMarkup = null;
                }
                else
                {
                    this.m_HeaderMarkup = MarkupParser.Parse(this.m_HeaderText);
                    if (this.m_HeaderMarkup != null)
                    {
                        this.m_HeaderMarkup.HyperLinkClick += new EventHandler(this.Markup_HyperLinkClick);
                    }
                }
            }
        }

        [DefaultValue(true)]
        public bool HeaderVisible
        {
            get => 
                this.m_HeaderVisible;
            set => 
                this.m_HeaderVisible = value;
        }

        [Browsable(true), DefaultValue("")]
        public string FooterText
        {
            get => 
                this.m_FooterText;
            set
            {
                this.m_FooterText = value;
                if (!MarkupParser.IsMarkup(ref this.m_FooterText))
                {
                    this.m_FooterMarkup = null;
                }
                else
                {
                    this.m_FooterMarkup = MarkupParser.Parse(this.m_FooterText);
                    if (this.m_FooterMarkup != null)
                    {
                        this.m_FooterMarkup.HyperLinkClick += new EventHandler(this.Markup_HyperLinkClick);
                    }
                }
            }
        }

        [DefaultValue(true)]
        public bool FooterVisible
        {
            get => 
                this.m_FooterVisible;
            set => 
                this.m_FooterVisible = value;
        }

        [DefaultValue(true), Browsable(true)]
        public bool FooterSeparator
        {
            get => 
                this.m_FooterSeparator;
            set => 
                this.m_FooterSeparator = value;
        }

        [DefaultValue(true)]
        public bool MouseActivateEnabled
        {
            get => 
                this.m_MouseActivateEnabled;
            set => 
                this.m_MouseActivateEnabled = value;
        }

        public bool StandardControl
        {
            get => 
                this.m_StandardControl;
            set => 
                this.m_StandardControl = value;
        }

        protected override System.Windows.Forms.CreateParams CreateParams
        {
            get
            {
                System.Windows.Forms.CreateParams createParams = base.CreateParams;
                if (!this.m_StandardControl)
                {
                    createParams.Style = -2046820352;
                    createParams.ExStyle = 0x88;
                    createParams.Caption = "";
                }
                return createParams;
            }
        }
    }
}

