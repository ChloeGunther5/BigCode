namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Threading;
    using System.Windows.Forms;

    [DefaultEvent("Click"), ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.PanelControlDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class PanelControl : Panel, IButtonControl
    {
        private ElementStyle m_Style;
        private ElementStyle m_StyleMouseOver;
        private ElementStyle m_StyleMouseDown;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private eDotNetBarStyle m_ColorSchemeStyle = eDotNetBarStyle.Office2003;
        private bool m_MouseOver;
        private bool m_MouseDown;
        private Rectangle m_ClientTextRectangle = Rectangle.Empty;
        private bool m_TextDockConstrained = true;
        private bool m_ShowFocusRectangle;
        private FastReport.DevComponents.DotNetBar.ThemeTab m_ThemeTab;
        private System.Windows.Forms.DialogResult m_DialogResult;
        private bool m_IsDefault;
        private bool m_AntiAlias = true;
        private Color m_CanvasColor = Color.White;
        protected Bitmap m_ThemeCachedBitmap;
        private bool m_SuspendPaint;
        private BodyElement m_TextMarkup;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private eCornerType m_CurrentCornerType = eCornerType.Square;
        private int m_CornerDiameter = 8;
        internal bool CanSetRegion = true;
        private bool m_Painting;
        internal bool DrawThemedPane;

        public event MarkupLinkClickEventHandler MarkupLinkClick
        {
            add
            {
                MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = markupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand + value;
                    markupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                MarkupLinkClickEventHandler markupLinkClick = this.MarkupLinkClick;
                while (true)
                {
                    MarkupLinkClickEventHandler comparand = markupLinkClick;
                    MarkupLinkClickEventHandler handler3 = comparand - value;
                    markupLinkClick = Interlocked.CompareExchange<MarkupLinkClickEventHandler>(ref this.MarkupLinkClick, handler3, comparand);
                    if (ReferenceEquals(markupLinkClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public PanelControl()
        {
            if (!ColorFunctions.ColorsLoaded)
            {
                NativeFunctions.RefreshSettings();
                NativeFunctions.OnDisplayChange();
                ColorFunctions.LoadColors();
            }
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            base.SetStyle(ControlStyles.ContainerControl, true);
            base.SetStyle(ControlStyles.Selectable, true);
            base.SetStyle(ControlStyles.StandardDoubleClick, false);
            this.m_ColorScheme = new FastReport.DevComponents.DotNetBar.ColorScheme(this.m_ColorSchemeStyle);
            this.ResetStyle();
            this.ResetStyleMouseOver();
            this.ResetStyleMouseDown();
            StyleManager.Register(this);
        }

        public void ApplyButtonStyle()
        {
            this.ColorSchemeStyle = eDotNetBarStyle.Office2003;
            this.ResetStyle();
            this.ResetStyleMouseDown();
            this.ResetStyleMouseOver();
            this.Style.TextAlignment = eStyleTextAlignment.Center;
            this.Style.TextLineAlignment = eStyleTextAlignment.Center;
            this.Style.BackColorSchemePart = eColorSchemePart.BarBackground;
            this.Style.BackColor2SchemePart = eColorSchemePart.BarBackground2;
            this.Style.BackgroundImagePosition = eStyleBackgroundImage.Tile;
            this.Style.Border = eStyleBorderType.Solid;
            this.Style.BorderWidth = 1;
            this.Style.BorderColorSchemePart = eColorSchemePart.BarDockedBorder;
            this.Style.TextColorSchemePart = eColorSchemePart.ItemText;
            this.Style.BackColorGradientAngle = 90;
            this.StyleMouseDown.BackColorSchemePart = eColorSchemePart.ItemPressedBackground;
            this.StyleMouseDown.BackColor2SchemePart = eColorSchemePart.ItemPressedBackground2;
            this.StyleMouseDown.BorderColorSchemePart = eColorSchemePart.ItemPressedBorder;
            this.StyleMouseDown.TextColorSchemePart = eColorSchemePart.ItemPressedText;
            this.StyleMouseOver.BackColorSchemePart = eColorSchemePart.ItemHotBackground;
            this.StyleMouseOver.BackColor2SchemePart = eColorSchemePart.ItemHotBackground2;
            this.StyleMouseOver.BorderColorSchemePart = eColorSchemePart.ItemHotBorder;
            this.StyleMouseOver.TextColorSchemePart = eColorSchemePart.ItemHotText;
            base.Invalidate();
        }

        public void ApplyLabelStyle()
        {
            this.ResetStyleMouseDown();
            this.ResetStyleMouseOver();
            this.ApplyLabelStyle(this.Style);
            base.Invalidate();
        }

        protected virtual void ApplyLabelStyle(ElementStyle style)
        {
            style.Reset();
            style.TextAlignment = eStyleTextAlignment.Center;
            style.BackColorSchemePart = eColorSchemePart.BarBackground;
            style.BackColor2SchemePart = eColorSchemePart.BarBackground2;
            style.BackgroundImagePosition = eStyleBackgroundImage.Tile;
            style.BorderColorSchemePart = eColorSchemePart.BarDockedBorder;
            style.BorderWidth = 1;
            style.TextColorSchemePart = eColorSchemePart.ItemText;
            style.BackColorGradientAngle = 90;
        }

        public void ApplyPanelStyle()
        {
            this.ApplyPanelStyle(eDotNetBarStyle.Office2003);
        }

        public void ApplyPanelStyle(eDotNetBarStyle style)
        {
            this.ColorSchemeStyle = style;
            this.ResetStyle();
            this.ResetStyleMouseDown();
            this.ResetStyleMouseOver();
            this.m_Style.Border = eStyleBorderType.Solid;
            this.m_Style.BorderWidth = 1;
            this.m_Style.BorderColorSchemePart = eColorSchemePart.PanelBorder;
            this.m_Style.BackColorSchemePart = eColorSchemePart.PanelBackground;
            this.m_Style.BackColor2SchemePart = eColorSchemePart.PanelBackground2;
            this.m_Style.BackColorGradientAngle = this.GetColorScheme().PanelBackgroundGradientAngle;
            this.m_Style.TextColorSchemePart = eColorSchemePart.PanelText;
            this.m_Style.TextAlignment = eStyleTextAlignment.Center;
            this.m_Style.TextLineAlignment = eStyleTextAlignment.Center;
            base.Invalidate();
        }

        protected virtual void BaseWndProc(ref Message m)
        {
            base.WndProc(ref m);
        }

        public Graphics CreateGraphics()
        {
            Graphics graphics = base.CreateGraphics();
            if (this.m_AntiAlias)
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                if (!SystemInformation.IsFontSmoothingEnabled)
                {
                    graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                }
            }
            return graphics;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StyleManager.Unregister(this);
            }
            base.Dispose(disposing);
        }

        protected void DisposeThemeCachedBitmap()
        {
            if (this.m_ThemeCachedBitmap != null)
            {
                this.m_ThemeCachedBitmap.Dispose();
                this.m_ThemeCachedBitmap = null;
            }
        }

        private void DisposeThemes()
        {
            if (this.m_ThemeTab != null)
            {
                this.m_ThemeTab.Dispose();
                this.m_ThemeTab = null;
            }
            this.DisposeThemeCachedBitmap();
        }

        internal FastReport.DevComponents.DotNetBar.ColorScheme GetColorScheme()
        {
            if (BarFunctions.IsOffice2007Style(this.m_ColorSchemeStyle))
            {
                Office2007Renderer renderer = GlobalManager.Renderer as Office2007Renderer;
                if ((renderer != null) && (renderer.ColorTable.LegacyColors != null))
                {
                    return renderer.ColorTable.LegacyColors;
                }
            }
            return this.m_ColorScheme;
        }

        protected virtual ElementStyle GetStyle() => 
            this.m_Style;

        protected virtual ElementStyle GetStyleMouseDown() => 
            this.m_StyleMouseDown;

        protected virtual ElementStyle GetStyleMouseOver() => 
            this.m_StyleMouseOver;

        public void NotifyDefault(bool value)
        {
            if (this.m_IsDefault != value)
            {
                this.m_IsDefault = value;
            }
        }

        protected override void NotifyInvalidate(Rectangle invalidatedArea)
        {
            base.NotifyInvalidate(invalidatedArea);
            this.SetRegion(true);
        }

        protected override void OnChangeUICues(UICuesEventArgs e)
        {
            if (this.m_ShowFocusRectangle && e.ChangeFocus)
            {
                base.Invalidate();
            }
        }

        protected override void OnClick(EventArgs e)
        {
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.Click(this);
            }
            base.OnClick(e);
        }

        protected virtual void OnColorSchemeChanged()
        {
            this.RefreshStyleSystemColors();
        }

        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            if (base.DesignMode)
            {
                base.Invalidate();
            }
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);
            if (this.m_TextDockConstrained && base.DesignMode)
            {
                base.Invalidate();
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.InvalidateElementsSize();
            }
            this.RefreshTextClientRectangle();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.SetRegion(true);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            this.DisposeThemes();
            base.OnHandleDestroyed(e);
        }

        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e)
        {
            if (this.MarkupLinkClick != null)
            {
                this.MarkupLinkClick(this, e);
            }
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.MouseDown(this, e);
            }
            if ((e.Button == MouseButtons.Left) && !this.m_MouseDown)
            {
                this.m_MouseDown = true;
                if (this.GetStyleMouseDown().Custom)
                {
                    base.Invalidate(false);
                }
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            if (!this.m_MouseOver)
            {
                this.m_MouseOver = true;
                if (this.GetStyleMouseOver().Custom)
                {
                    base.Invalidate(false);
                }
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.MouseLeave(this);
            }
            base.OnMouseLeave(e);
            if (this.m_MouseOver)
            {
                this.m_MouseOver = false;
                if (this.GetStyleMouseOver().Custom)
                {
                    base.Invalidate(false);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.MouseMove(this, e);
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.MouseUp(this, e);
            }
            base.OnMouseUp(e);
            if (this.m_MouseDown)
            {
                this.m_MouseDown = false;
                if (this.GetStyleMouseDown().Custom)
                {
                    base.Invalidate(false);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (!this.m_SuspendPaint && !this.m_Painting)
            {
                this.m_Painting = true;
                try
                {
                    SmoothingMode smoothingMode = e.Graphics.SmoothingMode;
                    TextRenderingHint textRenderingHint = e.Graphics.TextRenderingHint;
                    this.PaintPrepare(e);
                    if (this.DrawThemedPane && BarFunctions.ThemedOS)
                    {
                        this.PaintThemed(e);
                    }
                    else
                    {
                        this.PaintStyled(e);
                    }
                    e.Graphics.SmoothingMode = smoothingMode;
                    e.Graphics.TextRenderingHint = textRenderingHint;
                    base.OnPaint(e);
                }
                finally
                {
                    this.m_Painting = false;
                }
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            this.RefreshTextClientRectangle();
            this.SetRegion(true);
        }

        protected override void OnRightToLeftChanged(EventArgs e)
        {
            base.Invalidate();
            base.OnRightToLeftChanged(e);
        }

        protected override void OnSystemColorsChanged(EventArgs e)
        {
            base.OnSystemColorsChanged(e);
            Application.DoEvents();
            this.m_ColorScheme.Refresh(null, true);
            this.RefreshStyleSystemColors();
            if (this.m_ThemeTab != null)
            {
                this.RefreshThemes();
            }
            base.Invalidate(true);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            string text = this.Text;
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.MouseLeave(this);
                this.m_TextMarkup.HyperLinkClick -= new EventHandler(this.TextMarkupLinkClicked);
                this.m_TextMarkup = null;
            }
            if (MarkupParser.IsMarkup(ref text))
            {
                this.m_TextMarkup = MarkupParser.Parse(text);
            }
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.HyperLinkClick += new EventHandler(this.TextMarkupLinkClicked);
                this.RefreshTextClientRectangle();
            }
            base.Invalidate();
            base.OnTextChanged(e);
        }

        private void OnVisualPropertyChanged(object sender, EventArgs e)
        {
            this.RefreshStyleSystemColors();
            this.SetRegion();
            base.Invalidate();
        }

        protected virtual void PaintInnerContent(PaintEventArgs e, ElementStyle style, bool paintText)
        {
            Graphics g = e.Graphics;
            if (this.m_TextMarkup == null)
            {
                this.RefreshTextClientRectangle();
            }
            Rectangle bounds = new Rectangle(0, 0, base.Width, base.Height);
            Rectangle clientTextRectangle = this.m_ClientTextRectangle;
            if (!base.Enabled)
            {
                style.TextColor = this.GetColorScheme().ItemDisabledText;
            }
            ElementStyleDisplayInfo info = new ElementStyleDisplayInfo(style, g, bounds) {
                RightToLeft = this.RightToLeft == RightToLeft.Yes
            };
            ElementStyleDisplay.Paint(info);
            if (paintText)
            {
                if (this.m_TextMarkup == null)
                {
                    info.Bounds = clientTextRectangle;
                    ElementStyleDisplay.PaintText(info, this.Text, this.Font);
                }
                else
                {
                    MarkupDrawContext d = new MarkupDrawContext(g, this.Font, style.TextColor, this.RightToLeft == RightToLeft.Yes, e.ClipRectangle, true);
                    this.m_TextMarkup.Render(d);
                }
            }
        }

        protected virtual void PaintPrepare(PaintEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(this.m_CanvasColor))
            {
                e.Graphics.FillRectangle(brush, new Rectangle(0, 0, base.Width, base.Height));
            }
            ElementStyle style = this.GetStyle();
            if ((style.BackColor.IsEmpty || (style.BackColor.A < 0xff)) && (style.BackColor2.IsEmpty || (style.BackColor2.A < 0xff)))
            {
                base.OnPaintBackground(e);
            }
            if (this.m_AntiAlias)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
            }
        }

        protected virtual void PaintStyled(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            using (ElementStyle style = this.GetStyle().Copy())
            {
                if (this.m_MouseDown && base.Enabled)
                {
                    style.ApplyStyle(this.GetStyleMouseDown());
                }
                else if (this.m_MouseOver && base.Enabled)
                {
                    style.ApplyStyle(this.GetStyleMouseOver());
                }
                this.PaintInnerContent(e, style, true);
                if (this.Focused && this.m_ShowFocusRectangle)
                {
                    Rectangle clientRectangle = base.ClientRectangle;
                    clientRectangle.Inflate(-2, -2);
                    if ((clientRectangle.Width > 0) && (clientRectangle.Height > 0))
                    {
                        ControlPaint.DrawFocusRectangle(graphics, clientRectangle);
                    }
                }
            }
        }

        protected virtual void PaintThemed(PaintEventArgs e)
        {
            if ((this.m_ThemeCachedBitmap != null) && (this.m_ThemeCachedBitmap.Size == base.ClientRectangle.Size))
            {
                e.Graphics.DrawImage(this.m_ThemeCachedBitmap, 0, 0, this.m_ThemeCachedBitmap.Width, this.m_ThemeCachedBitmap.Height);
            }
            else
            {
                this.DisposeThemeCachedBitmap();
                Bitmap image = new Bitmap(base.ClientRectangle.Width, base.ClientRectangle.Height, e.Graphics);
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    this.ThemeTab.DrawBackground(graphics, ThemeTabParts.Pane, ThemeTabStates.Normal, new Rectangle(0, 0, image.Width, image.Height));
                }
                e.Graphics.DrawImage(image, 0, 0, image.Width, image.Height);
                ElementStyle style = this.GetStyle();
                if (style.BackgroundImage != null)
                {
                    BarFunctions.PaintBackgroundImage(e.Graphics, base.ClientRectangle, style.BackgroundImage, style.BackgroundImagePosition, style.BackgroundImageAlpha);
                }
                this.m_ThemeCachedBitmap = image;
            }
        }

        public void PerformClick()
        {
            if (base.CanSelect)
            {
                this.OnClick(EventArgs.Empty);
            }
        }

        protected override bool ProcessMnemonic(char charCode)
        {
            if (!IsMnemonic(charCode, this.Text))
            {
                return base.ProcessMnemonic(charCode);
            }
            this.OnClick(new EventArgs());
            return true;
        }

        public void RefreshStyleSystemColors()
        {
            FastReport.DevComponents.DotNetBar.ColorScheme colorScheme = this.GetColorScheme();
            if (this.m_Style != null)
            {
                this.m_Style.SetColorScheme(colorScheme);
            }
            if (this.m_StyleMouseOver != null)
            {
                this.m_StyleMouseOver.SetColorScheme(colorScheme);
            }
            if (this.m_StyleMouseDown != null)
            {
                this.m_StyleMouseDown.SetColorScheme(colorScheme);
            }
        }

        protected virtual unsafe void RefreshTextClientRectangle()
        {
            Rectangle displayRectangle = this.DisplayRectangle;
            if (this.m_TextDockConstrained)
            {
                foreach (Control control in base.Controls)
                {
                    if (control.Dock != DockStyle.None)
                    {
                        if (control.Dock == DockStyle.Fill)
                        {
                            displayRectangle = Rectangle.Empty;
                            break;
                        }
                        switch (control.Dock)
                        {
                            case DockStyle.Top:
                            {
                                Rectangle* rectanglePtr4 = &displayRectangle;
                                rectanglePtr4.Y += control.Height;
                                Rectangle* rectanglePtr5 = &displayRectangle;
                                rectanglePtr5.Height -= control.Height;
                                continue;
                            }
                            case DockStyle.Bottom:
                            {
                                Rectangle* rectanglePtr6 = &displayRectangle;
                                rectanglePtr6.Height -= control.Height;
                                continue;
                            }
                            case DockStyle.Left:
                            {
                                Rectangle* rectanglePtr1 = &displayRectangle;
                                rectanglePtr1.X += control.Width;
                                Rectangle* rectanglePtr2 = &displayRectangle;
                                rectanglePtr2.Width -= control.Width;
                                continue;
                            }
                            case DockStyle.Right:
                            {
                                Rectangle* rectanglePtr3 = &displayRectangle;
                                rectanglePtr3.Width -= control.Width;
                                continue;
                            }
                        }
                    }
                }
                if ((displayRectangle.Width <= 0) || (displayRectangle.Height <= 0))
                {
                    displayRectangle = Rectangle.Empty;
                }
                this.m_ClientTextRectangle = displayRectangle;
                this.ResizeMarkup();
            }
        }

        private void RefreshThemes()
        {
            this.DisposeThemeCachedBitmap();
            if (this.m_ThemeTab != null)
            {
                this.m_ThemeTab.Dispose();
                this.m_ThemeTab = new FastReport.DevComponents.DotNetBar.ThemeTab(this);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetCanvasColor()
        {
            this.m_CanvasColor = Color.White;
        }

        public void ResetMouseTracking()
        {
            this.m_MouseOver = false;
            this.m_MouseDown = false;
            base.Invalidate();
        }

        public void ResetStyle()
        {
            if (this.m_Style != null)
            {
                this.m_Style.Reset();
            }
            else
            {
                this.m_Style = new ElementStyle();
                this.m_Style.SetColorScheme(this.GetColorScheme());
                this.m_Style.StyleChanged += new EventHandler(this.OnVisualPropertyChanged);
            }
            this.RefreshStyleSystemColors();
            base.Invalidate();
        }

        public void ResetStyleMouseDown()
        {
            if (this.m_StyleMouseDown != null)
            {
                this.m_StyleMouseDown.Reset();
            }
            else
            {
                this.m_StyleMouseDown = new ElementStyle();
                this.m_StyleMouseDown.SetColorScheme(this.GetColorScheme());
                this.m_StyleMouseDown.StyleChanged += new EventHandler(this.OnVisualPropertyChanged);
            }
            base.Invalidate();
        }

        public void ResetStyleMouseOver()
        {
            if (this.m_StyleMouseOver != null)
            {
                this.m_StyleMouseOver.Reset();
            }
            else
            {
                this.m_StyleMouseOver = new ElementStyle();
                this.m_StyleMouseOver.SetColorScheme(this.GetColorScheme());
                this.m_StyleMouseOver.StyleChanged += new EventHandler(this.OnVisualPropertyChanged);
            }
            base.Invalidate();
        }

        protected virtual unsafe void ResizeMarkup()
        {
            if (this.m_TextMarkup != null)
            {
                Rectangle clientTextRectangle = this.ClientTextRectangle;
                clientTextRectangle.Inflate(-2, 0);
                Rectangle* rectanglePtr1 = &clientTextRectangle;
                rectanglePtr1.X += ElementStyleLayout.LeftWhiteSpace(this.Style);
                Rectangle* rectanglePtr2 = &clientTextRectangle;
                rectanglePtr2.Width -= ElementStyleLayout.HorizontalStyleWhiteSpace(this.Style);
                Rectangle* rectanglePtr3 = &clientTextRectangle;
                rectanglePtr3.Y += ElementStyleLayout.TopWhiteSpace(this.Style);
                Rectangle* rectanglePtr4 = &clientTextRectangle;
                rectanglePtr4.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(this.Style);
                if ((clientTextRectangle.Width > 0) && (clientTextRectangle.Height > 0))
                {
                    using (Graphics graphics = this.CreateGraphics())
                    {
                        if (this.m_AntiAlias)
                        {
                            graphics.SmoothingMode = SmoothingMode.AntiAlias;
                            graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                        }
                        MarkupDrawContext d = new MarkupDrawContext(graphics, this.Font, SystemColors.Control, this.RightToLeft == RightToLeft.Yes);
                        this.m_TextMarkup.Measure(clientTextRectangle.Size, d);
                        this.m_TextMarkup.Arrange(clientTextRectangle, d);
                        if (!this.AutoScroll)
                        {
                            if (!base.AutoScrollMinSize.IsEmpty)
                            {
                                base.AutoScrollMinSize = Size.Empty;
                            }
                        }
                        else
                        {
                            Size empty = Size.Empty;
                            if (this.m_TextMarkup.Bounds.Height > clientTextRectangle.Height)
                            {
                                empty.Height = ((this.m_TextMarkup.Bounds.Height + this.m_Style.MarginTop) + this.m_Style.MarginBottom) + 2;
                            }
                            if (this.m_TextMarkup.Bounds.Width > clientTextRectangle.Width)
                            {
                                empty.Width = ((this.m_TextMarkup.Bounds.Width + this.m_Style.MarginLeft) + this.m_Style.MarginRight) + 2;
                            }
                            if (base.AutoScrollMinSize != empty)
                            {
                                base.AutoScrollMinSize = empty;
                            }
                        }
                    }
                }
            }
        }

        protected virtual void SetRegion()
        {
            this.SetRegion(false);
        }

        private void SetRegion(bool bResize)
        {
            if (this.CanSetRegion)
            {
                ElementStyle style = this.GetStyle();
                if (bResize || ((this.m_CurrentCornerType != style.CornerType) || (this.m_CornerDiameter != style.CornerDiameter)))
                {
                    this.m_CurrentCornerType = style.CornerType;
                    this.m_CornerDiameter = style.CornerDiameter;
                    if (((style != null) && (!this.DrawThemedPane || !BarFunctions.ThemedOS)) && (style.CornerType != eCornerType.Square))
                    {
                        base.Region = ElementStyleDisplay.GetStyleRegion(new ElementStyleDisplayInfo(style, null, new Rectangle(0, 0, base.Width, base.Height)));
                    }
                    else
                    {
                        base.Region = null;
                    }
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCanvasColor() => 
            this.m_CanvasColor != Color.White;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeColorScheme() => 
            this.m_ColorScheme.SchemeChanged;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
        {
            this.OnColorSchemeChanged();
        }

        private void TextMarkupLinkClicked(object sender, EventArgs e)
        {
            HyperLink link = sender as HyperLink;
            if (link != null)
            {
                this.OnMarkupLinkClick(new MarkupLinkClickEventArgs(link.Name, link.HRef));
            }
        }

        protected override void WndProc(ref Message m)
        {
            int msg = m.Msg;
            switch (msg)
            {
                case 0x114:
                case 0x115:
                    break;

                default:
                    if (msg == 0x20a)
                    {
                        break;
                    }
                    goto TR_0000;
            }
            if (base.Controls.Count != 0)
            {
                base.WndProc(ref m);
                this.Refresh();
                return;
            }
            this.RefreshTextClientRectangle();
            base.Invalidate();
        TR_0000:
            base.WndProc(ref m);
        }

        internal BodyElement TextMarkupElement =>
            this.m_TextMarkup;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public System.Windows.Forms.BorderStyle BorderStyle
        {
            get => 
                base.BorderStyle;
            set => 
                base.BorderStyle = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(false), Category("Appearance"), Description("Gets or sets Bar Color Scheme.")]
        public FastReport.DevComponents.DotNetBar.ColorScheme ColorScheme
        {
            get => 
                this.m_ColorScheme;
            set
            {
                if (value == null)
                {
                    throw new ArgumentException("NULL is not a valid value for this property.");
                }
                this.m_ColorScheme = value;
                this.OnColorSchemeChanged();
                if (base.Visible)
                {
                    base.Invalidate();
                }
            }
        }

        [Description("Indicates whether focus rectangle is displayed when control has focus."), Browsable(true), DevCoBrowsable(true), DefaultValue(false), Category("Appearance")]
        public bool ShowFocusRectangle
        {
            get => 
                this.m_ShowFocusRectangle;
            set
            {
                this.m_ShowFocusRectangle = value;
                if (base.DesignMode)
                {
                    base.Invalidate();
                }
            }
        }

        [Category("Background"), Description("Gets or sets the canvas color."), Browsable(true)]
        public Color CanvasColor
        {
            get => 
                this.m_CanvasColor;
            set
            {
                this.m_CanvasColor = value;
                if (base.DesignMode)
                {
                    base.Invalidate();
                }
            }
        }

        [Category("Style"), DevCoBrowsable(true), Description("Indicates panel style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true)]
        public virtual ElementStyle Style =>
            this.m_Style;

        [NotifyParentProperty(true), Description("Gets or sets the panel style when mouse hovers over the panel."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), DevCoBrowsable(true), Category("Style")]
        public virtual ElementStyle StyleMouseOver =>
            this.m_StyleMouseOver;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true), Browsable(true), NotifyParentProperty(true), Category("Style"), Description("Gets or sets the panel style when mouse button is pressed on the panel.")]
        public virtual ElementStyle StyleMouseDown =>
            this.m_StyleMouseDown;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override Color BackColor
        {
            get => 
                base.BackColor;
            set => 
                base.BackColor = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override Image BackgroundImage
        {
            get => 
                base.BackgroundImage;
            set => 
                base.BackgroundImage = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public override ImageLayout BackgroundImageLayout
        {
            get => 
                base.BackgroundImageLayout;
            set => 
                base.BackgroundImageLayout = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override Color ForeColor
        {
            get => 
                base.ForeColor;
            set => 
                base.ForeColor = value;
        }

        [Browsable(true), Category("Appearance"), Description("Gets or sets whether anti-aliasing is used while painting."), DefaultValue(true)]
        public bool AntiAlias
        {
            get => 
                this.m_AntiAlias;
            set
            {
                if (this.m_AntiAlias != value)
                {
                    this.m_AntiAlias = value;
                    base.Invalidate();
                }
            }
        }

        internal eDotNetBarStyle EffectiveColorSchemeStyle =>
            (this.m_ColorSchemeStyle != eDotNetBarStyle.StyleManagerControlled) ? this.m_ColorSchemeStyle : StyleManager.GetEffectiveStyle();

        [Category("Style"), Browsable(true), DevCoBrowsable(true), Description("Gets or sets color scheme style."), DefaultValue(2)]
        public eDotNetBarStyle ColorSchemeStyle
        {
            get => 
                this.m_ColorSchemeStyle;
            set
            {
                this.m_ColorSchemeStyle = value;
                this.m_ColorScheme = new FastReport.DevComponents.DotNetBar.ColorScheme(this.EffectiveColorSchemeStyle);
                this.OnColorSchemeChanged();
                base.Invalidate();
            }
        }

        [Bindable(true), EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(""), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [DefaultValue(true), Description("Indicates whether text rectangle painted on panel is considering docked controls inside the panel."), Category("Appearance")]
        public virtual bool TextDockConstrained
        {
            get => 
                this.m_TextDockConstrained;
            set
            {
                this.m_TextDockConstrained = value;
                if (base.DesignMode)
                {
                    base.Invalidate();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Rectangle ClientTextRectangle
        {
            get => 
                this.m_ClientTextRectangle;
            set => 
                this.m_ClientTextRectangle = value;
        }

        protected virtual bool SuspendPaint
        {
            get => 
                this.m_SuspendPaint;
            set => 
                this.m_SuspendPaint = value;
        }

        [Browsable(true), Category("Behavior"), Description("Gets or sets the value returned to the parent form when the button is clicked."), DefaultValue(0)]
        public System.Windows.Forms.DialogResult DialogResult
        {
            get => 
                this.m_DialogResult;
            set
            {
                if (Enum.IsDefined(typeof(System.Windows.Forms.DialogResult), value))
                {
                    this.m_DialogResult = value;
                }
            }
        }

        [Description("Specifies whether item is drawn using Themes when running on OS that supports themes like Windows XP."), DefaultValue(false), DevCoBrowsable(true), Category("Appearance"), Browsable(true)]
        public virtual bool ThemeAware
        {
            get => 
                this.DrawThemedPane;
            set
            {
                this.DisposeThemeCachedBitmap();
                this.DrawThemedPane = value;
                base.Invalidate();
            }
        }

        internal FastReport.DevComponents.DotNetBar.ThemeTab ThemeTab
        {
            get
            {
                this.m_ThemeTab ??= new FastReport.DevComponents.DotNetBar.ThemeTab(this);
                return this.m_ThemeTab;
            }
        }
    }
}

