namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Reflection;
    using System.Windows.Forms;

    [ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.GroupPanelDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(GroupPanel), "Controls.GroupPanel.ico")]
    public class GroupPanel : PanelControl, INonClientControl
    {
        private NonClientPaintHandler m_NCPainter;
        private Image m_TitleImage;
        private eTitleImagePosition m_TitleImagePosition;
        private bool m_DrawTitleBox = true;
        private bool m_IsShadowEnabled;
        private ePanelColorTable _ColorTable;
        private Rectangle m_TitleArea = Rectangle.Empty;
        private Color _DisabledBackColor = Color.Empty;

        public GroupPanel()
        {
            this.m_NCPainter = new NonClientPaintHandler(this, eScrollBarSkin.Optimized);
            this.m_NCPainter.BeforeBorderPaint += new CustomNCPaintEventHandler(this.NCBeforeBorderPaint);
            this.m_NCPainter.AfterBorderPaint += new CustomNCPaintEventHandler(this.NCAfterBorderPaint);
            base.SetStyle(ControlStyles.StandardDoubleClick, true);
        }

        protected override void Dispose(bool disposing)
        {
            if (this.m_NCPainter != null)
            {
                this.m_NCPainter.Dispose();
            }
            if (BarUtilities.DisposeItemImages && !base.DesignMode)
            {
                BarUtilities.DisposeImage(ref this.m_TitleImage);
            }
            base.Dispose(disposing);
        }

        void INonClientControl.AdjustBorderRectangle(ref Rectangle r)
        {
            if (this.Text != "")
            {
                int nonClientTopHeight = this.GetNonClientTopHeight();
                r.Y += nonClientTopHeight;
                r.Height -= nonClientTopHeight;
            }
        }

        void INonClientControl.AdjustClientRectangle(ref Rectangle r)
        {
            Size autoSize = this.GetAutoSize(r.Width);
            if (this.m_TitleImage != null)
            {
                autoSize.Height = Math.Max(this.m_TitleImage.Height, autoSize.Height);
            }
            if (autoSize.Height > r.Height)
            {
                autoSize.Height = r.Height - 8;
            }
            r.Y += autoSize.Height;
            r.Height -= autoSize.Height;
        }

        void INonClientControl.BaseWndProc(ref Message m)
        {
            this.BaseWndProc(ref m);
        }

        ItemPaintArgs INonClientControl.GetItemPaintArgs(Graphics g) => 
            new ItemPaintArgs(this as IOwner, this, g, base.GetColorScheme()) { 
                Renderer = this.GetRenderer(),
                DesignerSelection = false,
                GlassEnabled = !base.DesignMode && WinApi.IsGlassEnabled
            };

        void INonClientControl.PaintBackground(PaintEventArgs e)
        {
            base.OnPaintBackground(e);
        }

        Point INonClientControl.PointToScreen(Point client) => 
            base.PointToScreen(client);

        void INonClientControl.RenderNonClient(Graphics g)
        {
        }

        private unsafe Size GetAutoSize(int preferedWidth)
        {
            Size empty = Size.Empty;
            if (base.IsHandleCreated)
            {
                if (base.TextMarkupElement != null)
                {
                    empty = (preferedWidth != 0) ? this.GetMarkupSize(preferedWidth) : base.TextMarkupElement.Bounds.Size;
                    Size* sizePtr1 = &empty;
                    sizePtr1.Width += 4;
                }
                else if (this.Text.Length > 0)
                {
                    Font font = this.Font;
                    if (this.Style.Font != null)
                    {
                        font = this.Style.Font;
                    }
                    eTextFormat format = eTextFormat.NoPrefix | eTextFormat.SingleLine;
                    using (Graphics graphics = BarFunctions.CreateGraphics(this))
                    {
                        empty = (preferedWidth > 0) ? TextDrawing.MeasureString(graphics, this.Text, font, preferedWidth, format) : TextDrawing.MeasureString(graphics, this.Text, font, 0, format);
                    }
                    Size* sizePtr2 = &empty;
                    sizePtr2.Width += 2;
                    Size* sizePtr3 = &empty;
                    sizePtr3.Height += 2;
                }
                if (!empty.IsEmpty)
                {
                    Size* sizePtr4 = &empty;
                    sizePtr4.Width += this.Style.MarginLeft + this.Style.MarginRight;
                    Size* sizePtr5 = &empty;
                    sizePtr5.Height += this.Style.MarginTop + this.Style.MarginBottom;
                }
            }
            return empty;
        }

        internal Rectangle GetInternalClientRectangle() => 
            this.m_NCPainter.ClientRectangle;

        private Size GetMarkupSize(int proposedWidth)
        {
            Size empty = Size.Empty;
            if (base.TextMarkupElement != null)
            {
                Rectangle rectangle = new Rectangle(0, 0, proposedWidth, 500);
                rectangle.Inflate(-2, -2);
                Graphics g = base.CreateGraphics();
                BodyElement element = MarkupParser.Parse(this.Text);
                try
                {
                    if (base.AntiAlias)
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        g.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                    }
                    MarkupDrawContext d = new MarkupDrawContext(g, this.Font, SystemColors.Control, this.RightToLeft == RightToLeft.Yes);
                    element.Measure(rectangle.Size, d);
                    empty = element.Bounds.Size;
                }
                finally
                {
                    g.Dispose();
                }
            }
            return empty;
        }

        private int GetNonClientTopHeight()
        {
            Font font = this.Font;
            if (this.Style.Font != null)
            {
                font = this.Style.Font;
            }
            int num = (int) (font.Height * 0.7f);
            if (this.m_TitleImage != null)
            {
                num = Math.Max(this.m_TitleImage.Height - ((font.Height - num) - 1), num);
            }
            return num;
        }

        public virtual BaseRenderer GetRenderer() => 
            (GlobalManager.Renderer == null) ? null : GlobalManager.Renderer;

        public void InvalidateNonClient()
        {
            if (BarFunctions.IsHandleValid(this))
            {
                NativeFunctions.RECT lprcUpdate = new NativeFunctions.RECT(0, 0, base.Width, base.Height);
                NativeFunctions.RedrawWindow(base.Handle, ref lprcUpdate, IntPtr.Zero, 0x401);
            }
        }

        private unsafe void NCAfterBorderPaint(object sender, CustomNCPaintEventArgs e)
        {
            Graphics g = e.Graphics;
            TextRenderingHint textRenderingHint = g.TextRenderingHint;
            SmoothingMode smoothingMode = g.SmoothingMode;
            if (base.AntiAlias)
            {
                g.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                g.SmoothingMode = SmoothingMode.AntiAlias;
            }
            g.ResetClip();
            ElementStyle style = this.Style;
            if (!base.Enabled)
            {
                style = style.Copy();
                style.TextColor = base.GetColorScheme().ItemDisabledText;
            }
            if (this.m_DrawTitleBox && !this.m_TitleArea.IsEmpty)
            {
                DisplayHelp.FillRoundedRectangle(g, this.m_TitleArea, 2, style.BackColor, style.BackColor2, -90);
                DisplayHelp.DrawRoundedRectangle(g, this.Style.BorderColor, this.m_TitleArea, 2);
            }
            Rectangle bounds = new Rectangle(this.m_NCPainter.ClientRectangle.X + 4, 1, base.ClientRectangle.Width - 8, this.m_NCPainter.ClientRectangle.Y - 1);
            if (this.m_TitleImage != null)
            {
                Size autoSize = this.GetAutoSize(bounds.Width);
                if (((this.m_TitleImagePosition == eTitleImagePosition.Left) && (this.RightToLeft == RightToLeft.No)) || ((this.m_TitleImagePosition == eTitleImagePosition.Right) && (this.RightToLeft == RightToLeft.Yes)))
                {
                    g.DrawImage(this.m_TitleImage, bounds.X - 1, bounds.Y, this.m_TitleImage.Width, this.m_TitleImage.Height);
                    Rectangle* rectanglePtr1 = &bounds;
                    rectanglePtr1.X += this.m_TitleImage.Width;
                    Rectangle* rectanglePtr2 = &bounds;
                    rectanglePtr2.Width -= this.m_TitleImage.Width;
                }
                else if (((this.m_TitleImagePosition == eTitleImagePosition.Right) && (this.RightToLeft == RightToLeft.No)) || ((this.m_TitleImagePosition == eTitleImagePosition.Left) && (this.RightToLeft == RightToLeft.Yes)))
                {
                    g.DrawImage(this.m_TitleImage, bounds.Right - this.m_TitleImage.Width, bounds.Y, this.m_TitleImage.Width, this.m_TitleImage.Height);
                    Rectangle* rectanglePtr3 = &bounds;
                    rectanglePtr3.Width -= this.m_TitleImage.Width;
                }
                else if (this.m_TitleImagePosition == eTitleImagePosition.Center)
                {
                    g.DrawImage(this.m_TitleImage, bounds.X + ((bounds.Width - this.m_TitleImage.Width) / 2), bounds.Y, this.m_TitleImage.Width, this.m_TitleImage.Height);
                }
                bounds.Y = (bounds.Bottom - autoSize.Height) - 2;
            }
            if (base.TextMarkupElement == null)
            {
                ElementStyleDisplayInfo info = new ElementStyleDisplayInfo(style, g, bounds) {
                    RightToLeft = this.RightToLeft == RightToLeft.Yes
                };
                ElementStyleDisplay.PaintText(info, this.Text, this.Font);
            }
            else
            {
                TextRenderingHint hint2 = g.TextRenderingHint;
                if (base.AntiAlias)
                {
                    g.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                }
                MarkupDrawContext d = new MarkupDrawContext(g, this.Font, style.TextColor, this.RightToLeft == RightToLeft.Yes, Rectangle.Empty, true);
                Rectangle rectangle2 = base.TextMarkupElement.Bounds;
                if (style.TextAlignment == eStyleTextAlignment.Center)
                {
                    base.TextMarkupElement.Bounds = new Rectangle(base.TextMarkupElement.Bounds.X + ((bounds.Width - base.TextMarkupElement.Bounds.Width) / 2), base.TextMarkupElement.Bounds.Y, base.TextMarkupElement.Bounds.Width, base.TextMarkupElement.Bounds.Height);
                }
                else if (((style.TextAlignment == eStyleTextAlignment.Far) && (this.RightToLeft == RightToLeft.No)) || ((this.RightToLeft == RightToLeft.Yes) && (style.TextAlignment == eStyleTextAlignment.Near)))
                {
                    base.TextMarkupElement.Bounds = new Rectangle(bounds.Right - base.TextMarkupElement.Bounds.Width, base.TextMarkupElement.Bounds.Y, base.TextMarkupElement.Bounds.Width, base.TextMarkupElement.Bounds.Height);
                }
                base.TextMarkupElement.Render(d);
                g.TextRenderingHint = hint2;
                base.TextMarkupElement.Bounds = rectangle2;
            }
            g.TextRenderingHint = textRenderingHint;
            g.SmoothingMode = smoothingMode;
        }

        private unsafe void NCBeforeBorderPaint(object sender, CustomNCPaintEventArgs e)
        {
            this.m_TitleArea = Rectangle.Empty;
            if ((this.Text != null) && (this.Text.Length > 0))
            {
                Size autoSize = this.GetAutoSize(base.ClientRectangle.Width - 8);
                Rectangle rect = new Rectangle(this.m_NCPainter.ClientRectangle.X + 3, 0, autoSize.Width, this.m_NCPainter.ClientRectangle.Y);
                Size size2 = new Size(this.m_NCPainter.ClientRectangle.Width - 8, this.m_NCPainter.ClientRectangle.Y);
                if ((this.m_TitleImage != null) && (((this.m_TitleImagePosition == eTitleImagePosition.Left) && (this.RightToLeft == RightToLeft.Yes)) || ((this.m_TitleImagePosition == eTitleImagePosition.Right) && (this.RightToLeft == RightToLeft.No))))
                {
                    Size* sizePtr1 = &size2;
                    sizePtr1.Width -= this.m_TitleImage.Width;
                }
                else if ((this.m_TitleImage != null) && (((this.m_TitleImagePosition == eTitleImagePosition.Right) && (this.RightToLeft == RightToLeft.Yes)) || ((this.m_TitleImagePosition == eTitleImagePosition.Left) && (this.RightToLeft == RightToLeft.No))))
                {
                    Rectangle* rectanglePtr1 = &rect;
                    rectanglePtr1.X += this.m_TitleImage.Width;
                    Size* sizePtr2 = &size2;
                    sizePtr2.Width -= this.m_TitleImage.Width;
                }
                if (this.Style.TextAlignment == eStyleTextAlignment.Center)
                {
                    Rectangle* rectanglePtr2 = &rect;
                    rectanglePtr2.X += (size2.Width - rect.Width) / 2;
                }
                else if ((this.Style.TextAlignment == eStyleTextAlignment.Far) || ((this.RightToLeft == RightToLeft.Yes) && (this.Style.TextAlignment == eStyleTextAlignment.Near)))
                {
                    rect.X += size2.Width - rect.Width;
                }
                if (!rect.IsEmpty)
                {
                    rect.Inflate(3, 0);
                    Rectangle* rectanglePtr3 = &rect;
                    rectanglePtr3.Width += 3;
                }
                e.Graphics.SetClip(rect, CombineMode.Exclude);
                this.m_TitleArea = rect;
            }
            if (this.m_TitleImage != null)
            {
                Rectangle rect = new Rectangle(this.m_NCPainter.ClientRectangle.X + 3, 0, this.m_TitleImage.Width, this.m_TitleImage.Height);
                if (((this.m_TitleImagePosition == eTitleImagePosition.Left) && (this.RightToLeft == RightToLeft.Yes)) || ((this.m_TitleImagePosition == eTitleImagePosition.Right) && (this.RightToLeft == RightToLeft.No)))
                {
                    rect.X = (this.m_NCPainter.ClientRectangle.Right - rect.Width) - 4;
                }
                else if (this.m_TitleImagePosition == eTitleImagePosition.Center)
                {
                    rect.X = this.m_NCPainter.ClientRectangle.X;
                    Rectangle* rectanglePtr4 = &rect;
                    rectanglePtr4.X += (this.m_NCPainter.ClientRectangle.Width - rect.Width) / 2;
                }
                e.Graphics.SetClip(rect, CombineMode.Exclude);
                if (this.m_TitleArea.IsEmpty)
                {
                    this.m_TitleArea = rect;
                }
                else
                {
                    this.m_TitleArea = Rectangle.Union(rect, this.m_TitleArea);
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            this.InvalidateNonClient();
            base.OnResize(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            if (base.IsHandleCreated)
            {
                this.UpdateInternalClientSize(base.Width, base.Height, BoundsSpecified.Size);
                this.InvalidateNonClient();
            }
            base.OnTextChanged(e);
        }

        protected override unsafe void PaintInnerContent(PaintEventArgs e, ElementStyle style, bool paintText)
        {
            Graphics g = e.Graphics;
            if (base.TextMarkupElement == null)
            {
                this.RefreshTextClientRectangle();
            }
            Rectangle displayRectangle = this.DisplayRectangle;
            Rectangle* rectanglePtr1 = &displayRectangle;
            rectanglePtr1.X -= base.Padding.Left;
            Rectangle* rectanglePtr2 = &displayRectangle;
            rectanglePtr2.Y -= base.Padding.Top;
            Rectangle* rectanglePtr3 = &displayRectangle;
            rectanglePtr3.Width += base.Padding.Horizontal;
            Rectangle* rectanglePtr4 = &displayRectangle;
            rectanglePtr4.Height += base.Padding.Vertical;
            displayRectangle.Inflate(2, 2);
            ElementStyleDisplayInfo info = new ElementStyleDisplayInfo(style, g, displayRectangle) {
                RightToLeft = this.RightToLeft == RightToLeft.Yes
            };
            ElementStyleDisplay.PaintBackground(info, false);
            if (style.BackgroundImage != null)
            {
                ElementStyleDisplay.PaintBackgroundImage(info);
            }
            if (this.m_IsShadowEnabled)
            {
                ShadowPaintInfo info2 = new ShadowPaintInfo {
                    Graphics = g,
                    Size = 6
                };
                foreach (Control control in base.Controls)
                {
                    if (control.Visible && ((control.BackColor != Color.Transparent) || (control is GroupPanel)))
                    {
                        if (control is GroupPanel)
                        {
                            GroupPanel panel = control as GroupPanel;
                            info2.Rectangle = new Rectangle(control.Bounds.X, control.Bounds.Y + (panel.GetInternalClientRectangle().Y / 2), control.Bounds.Width, control.Bounds.Height - (panel.GetInternalClientRectangle().Y / 2));
                        }
                        else
                        {
                            info2.Rectangle = control.Bounds;
                        }
                        ShadowPainter.Paint2(info2);
                    }
                }
            }
        }

        protected override unsafe void RefreshTextClientRectangle()
        {
            if (this.m_NCPainter == null)
            {
                base.ClientTextRectangle = base.ClientRectangle;
            }
            else
            {
                Rectangle rectangle = new Rectangle(this.m_NCPainter.ClientRectangle.X, 0, this.m_NCPainter.ClientRectangle.Width, base.Height / 2);
                rectangle.Inflate(-2, 0);
                if (this.m_TitleImage != null)
                {
                    if (((this.m_TitleImagePosition == eTitleImagePosition.Left) && (this.RightToLeft == RightToLeft.No)) || ((this.m_TitleImagePosition == eTitleImagePosition.Right) && (this.RightToLeft == RightToLeft.Yes)))
                    {
                        Rectangle* rectanglePtr1 = &rectangle;
                        rectanglePtr1.X += this.m_TitleImage.Width;
                        Rectangle* rectanglePtr2 = &rectangle;
                        rectanglePtr2.Width -= this.m_TitleImage.Width;
                    }
                    else if (((this.m_TitleImagePosition == eTitleImagePosition.Left) && (this.RightToLeft == RightToLeft.Yes)) || ((this.m_TitleImagePosition == eTitleImagePosition.Right) && (this.RightToLeft == RightToLeft.No)))
                    {
                        Rectangle* rectanglePtr3 = &rectangle;
                        rectanglePtr3.Width -= this.m_TitleImage.Width;
                    }
                    Size markupSize = this.GetMarkupSize(rectangle.Width);
                    rectangle.Y = Math.Max(0, (this.m_NCPainter.ClientRectangle.Y - markupSize.Height) - 4);
                }
                base.ClientTextRectangle = rectangle;
            }
            this.ResizeMarkup();
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            base.SetBoundsCore(x, y, width, height, specified);
            this.UpdateInternalClientSize(width, height, specified);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetColorTable(ePanelColorTable colorScheme)
        {
            GroupPanel panel = this;
            ColorFactory empty = ColorFactory.Empty;
            panel.CanvasColor = SystemColors.Control;
            panel.ResetStyle();
            panel.ColorSchemeStyle = eDotNetBarStyle.Office2007;
            if (colorScheme == ePanelColorTable.Default)
            {
                this.SetDefaultPanelStyle();
            }
            else if (colorScheme == ePanelColorTable.Green)
            {
                panel.Style.BackColor2 = empty.GetColor(0x9cbf8b);
                panel.Style.BackColorGradientAngle = 90;
                panel.Style.BackColor = empty.GetColor(0xc3d9b9);
                panel.Style.Border = eStyleBorderType.Solid;
                panel.Style.BorderWidth = 1;
                panel.Style.BorderColor = empty.GetColor(0x72a45a);
                panel.Style.CornerDiameter = 4;
                panel.Style.CornerType = eCornerType.Rounded;
                panel.Style.TextAlignment = eStyleTextAlignment.Center;
                panel.Style.TextColor = empty.GetColor(0x3c4a1f);
                panel.Style.TextLineAlignment = eStyleTextAlignment.Near;
            }
            else if (colorScheme == ePanelColorTable.Orange)
            {
                panel.Style.BackColor = empty.GetColor(0xfac08f);
                panel.Style.BackColor2 = empty.GetColor(0xf79646);
                panel.Style.BorderColor = empty.GetColor(0x974806);
                panel.Style.TextColor = empty.GetColor(0x7f3d06);
                panel.Style.BackColorGradientAngle = 90;
                panel.Style.Border = eStyleBorderType.Solid;
                panel.Style.BorderWidth = 1;
                panel.Style.CornerDiameter = 4;
                panel.Style.CornerType = eCornerType.Rounded;
                panel.Style.TextAlignment = eStyleTextAlignment.Center;
                panel.Style.TextLineAlignment = eStyleTextAlignment.Near;
            }
            else if (colorScheme == ePanelColorTable.Red)
            {
                panel.Style.BackColor = empty.GetColor(0xe5bfbf);
                panel.Style.BackColor2 = empty.GetColor(0xd39696);
                panel.Style.BorderColor = empty.GetColor(0x953734);
                panel.Style.TextColor = empty.GetColor(0x632423);
                panel.Style.BackColorGradientAngle = 90;
                panel.Style.Border = eStyleBorderType.Solid;
                panel.Style.BorderWidth = 1;
                panel.Style.CornerDiameter = 4;
                panel.Style.CornerType = eCornerType.Rounded;
                panel.Style.TextAlignment = eStyleTextAlignment.Center;
                panel.Style.TextLineAlignment = eStyleTextAlignment.Near;
            }
            else if (colorScheme == ePanelColorTable.Yellow)
            {
                panel.Style.BackColor = empty.GetColor(0xfff3b2);
                panel.Style.BackColor2 = empty.GetColor(0xfad945);
                panel.Style.BorderColor = empty.GetColor(0xee9311);
                panel.Style.TextColor = empty.GetColor(0x3f3f00);
                panel.Style.BackColorGradientAngle = 90;
                panel.Style.Border = eStyleBorderType.Solid;
                panel.Style.BorderWidth = 1;
                panel.Style.CornerDiameter = 4;
                panel.Style.CornerType = eCornerType.Rounded;
                panel.Style.TextAlignment = eStyleTextAlignment.Center;
                panel.Style.TextLineAlignment = eStyleTextAlignment.Near;
            }
            else if (colorScheme == ePanelColorTable.Magenta)
            {
                panel.Style.BackColor = empty.GetColor(0xef91b4);
                panel.Style.BackColor2 = empty.GetColor(0xe66896);
                panel.Style.BorderColor = empty.GetColor(0xb12753);
                panel.Style.TextColor = empty.GetColor(0x8e2648);
                panel.Style.BackColorGradientAngle = 90;
                panel.Style.Border = eStyleBorderType.Solid;
                panel.Style.BorderWidth = 1;
                panel.Style.CornerDiameter = 4;
                panel.Style.CornerType = eCornerType.Rounded;
                panel.Style.TextAlignment = eStyleTextAlignment.Center;
                panel.Style.TextLineAlignment = eStyleTextAlignment.Near;
            }
        }

        public void SetDefaultPanelStyle()
        {
            GroupPanel panel = this;
            panel.CanvasColor = SystemColors.Control;
            panel.ResetStyle();
            panel.ColorSchemeStyle = eDotNetBarStyle.Office2007;
            panel.Style.BackColor2SchemePart = eColorSchemePart.PanelBackground2;
            panel.Style.BackColorGradientAngle = 90;
            panel.Style.BackColorSchemePart = eColorSchemePart.PanelBackground;
            panel.Style.Border = eStyleBorderType.Solid;
            panel.Style.BorderWidth = 1;
            panel.Style.BorderColorSchemePart = eColorSchemePart.PanelBorder;
            panel.Style.CornerDiameter = 4;
            panel.Style.CornerType = eCornerType.Rounded;
            panel.Style.TextAlignment = eStyleTextAlignment.Center;
            panel.Style.TextColorSchemePart = eColorSchemePart.PanelText;
            panel.Style.TextLineAlignment = eStyleTextAlignment.Near;
        }

        private void UpdateInternalClientSize(int width, int height, BoundsSpecified specified)
        {
            if (((specified & BoundsSpecified.Height) == BoundsSpecified.Height) || ((specified & BoundsSpecified.Width) == BoundsSpecified.Width))
            {
                ElementStyle style = this.Style;
                Rectangle rect = new Rectangle(0, 0, width, height);
                if (this.m_NCPainter != null)
                {
                    Rectangle clientRectangleForBorderStyle = this.m_NCPainter.GetClientRectangleForBorderStyle(rect, style);
                    if ((specified & BoundsSpecified.Height) == BoundsSpecified.Height)
                    {
                        height = clientRectangleForBorderStyle.Height;
                    }
                    if ((specified & BoundsSpecified.Width) == BoundsSpecified.Width)
                    {
                        width = clientRectangleForBorderStyle.Width;
                    }
                    System.Type type = typeof(Control);
                    try
                    {
                        object[] args = new object[] { width };
                        type.InvokeMember("clientWidth", BindingFlags.SetField | BindingFlags.NonPublic | BindingFlags.Instance, null, this, args);
                        object[] objArray2 = new object[] { height };
                        type.InvokeMember("clientHeight", BindingFlags.SetField | BindingFlags.NonPublic | BindingFlags.Instance, null, this, objArray2);
                    }
                    catch
                    {
                    }
                }
            }
        }

        protected override void WndProc(ref Message m)
        {
            if (this.m_NCPainter == null)
            {
                base.WndProc(ref m);
            }
            else if ((m.Msg != 0x114) && ((m.Msg != 0x115) && (m.Msg != 0x20a)))
            {
                if (this.m_NCPainter.WndProc(ref m))
                {
                    this.BaseWndProc(ref m);
                }
            }
            else
            {
                if (this.m_NCPainter.WndProc(ref m))
                {
                    this.BaseWndProc(ref m);
                }
                this.RefreshTextClientRectangle();
            }
        }

        [DefaultValue(0), Category("Appearance"), Description("Indicates panel color scheme.")]
        public ePanelColorTable ColorTable
        {
            get => 
                this._ColorTable;
            set
            {
                this._ColorTable = value;
                this.SetColorTable(value);
            }
        }

        [Browsable(true), DefaultValue((string) null), Category("Visual"), Description("Indicates image that appears in title with text.")]
        public Image TitleImage
        {
            get => 
                this.m_TitleImage;
            set
            {
                this.m_TitleImage = value;
                this.RefreshTextClientRectangle();
                base.Invalidate();
            }
        }

        [DefaultValue(0), Category("Visual"), Description("Indicates position of the title image."), Browsable(true)]
        public eTitleImagePosition TitleImagePosition
        {
            get => 
                this.m_TitleImagePosition;
            set
            {
                this.m_TitleImagePosition = value;
                this.RefreshTextClientRectangle();
                base.Invalidate();
            }
        }

        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override Color BackColor
        {
            get => 
                base.BackColor;
            set => 
                base.BackColor = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public eScrollBarSkin ScrollbarSkin
        {
            get => 
                this.m_NCPainter.SkinScrollbars;
            set => 
                this.m_NCPainter.SkinScrollbars = value;
        }

        [Description("Specifies whether item is drawn using Themes when running on OS that supports themes like Windows XP."), EditorBrowsable(EditorBrowsableState.Never), DefaultValue(false), Category("Appearance"), Browsable(false)]
        public override bool ThemeAware
        {
            get => 
                base.ThemeAware;
            set => 
                base.ThemeAware = value;
        }

        [Description(""), DefaultValue(true), Category("Appearance"), Browsable(true)]
        public bool DrawTitleBox
        {
            get => 
                this.m_DrawTitleBox;
            set
            {
                if (this.m_DrawTitleBox != value)
                {
                    this.m_DrawTitleBox = value;
                    this.InvalidateNonClient();
                }
            }
        }

        [Category("Appearance"), Browsable(false), DefaultValue(true), Description("Indicates whether text rectangle painted on panel is considering docked controls inside the panel.")]
        public override bool TextDockConstrained
        {
            get => 
                base.TextDockConstrained;
            set => 
                base.TextDockConstrained = value;
        }

        [Browsable(true), Category("Appearance"), Description("Indicates whether panel automatically provides shadows for child controls."), DefaultValue(false)]
        public bool IsShadowEnabled
        {
            get => 
                this.m_IsShadowEnabled;
            set
            {
                if (this.m_IsShadowEnabled != value)
                {
                    this.m_IsShadowEnabled = value;
                    base.Invalidate();
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override bool AutoScroll
        {
            get => 
                base.AutoScroll;
            set => 
                base.AutoScroll = value;
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Point AutoScrollOffset
        {
            get => 
                base.AutoScrollOffset;
            set => 
                base.AutoScrollOffset = value;
        }

        ElementStyle INonClientControl.BorderStyle =>
            this.Style;

        IntPtr INonClientControl.Handle =>
            base.Handle;

        int INonClientControl.Width =>
            base.Width;

        int INonClientControl.Height =>
            base.Height;

        bool INonClientControl.IsHandleCreated =>
            base.IsHandleCreated;

        Color INonClientControl.BackColor =>
            this.BackColor;

        [Browsable(false), Category("Appearance"), Description("Specifies back color when Enabled=false")]
        public Color DisabledBackColor
        {
            get => 
                this._DisabledBackColor;
            set
            {
                this._DisabledBackColor = value;
                if (!base.Enabled)
                {
                    base.Invalidate();
                }
            }
        }

        bool INonClientControl.Enabled
        {
            get => 
                base.Enabled;
            set => 
                base.Enabled = value;
        }
    }
}

