namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Threading;
    using System.Windows.Forms;

    [DefaultEvent("Click"), ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.PanelExDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class PanelEx : Panel, IButtonControl, INonClientControl
    {
        private ItemStyle m_Style;
        private ItemStyle m_StyleMouseOver;
        private ItemStyle m_StyleMouseDown;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private eDotNetBarStyle m_ColorSchemeStyle = eDotNetBarStyle.Office2003;
        private bool m_MouseOver;
        private bool m_MouseDown;
        private Rectangle m_ClientTextRectangle = Rectangle.Empty;
        private bool m_TextDockConstrained = true;
        private bool m_ShowFocusRectangle;
        private string m_Text = "";
        private FastReport.DevComponents.DotNetBar.ThemeTab m_ThemeTab;
        private System.Windows.Forms.DialogResult m_DialogResult;
        private bool m_IsDefault;
        private bool m_AntiAlias = true;
        private Color m_CanvasColor = Color.White;
        protected Bitmap m_ThemeCachedBitmap;
        private bool m_SuspendPaint;
        private BodyElement m_TextMarkup;
        private bool m_RenderText = true;
        private bool m_RightToLeftLayout;
        private bool m_MarkupUsesStyleAlignment;
        private NonClientPaintHandler m_NCPainter;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private eCornerType m_CurrentCornerType = eCornerType.Square;
        private int m_CornerDiameter = 8;
        private bool _TextMarkupEnabled = true;
        private bool _ResizeMarkupDelayed;
        internal bool DrawThemedPane;
        private BaseRenderer m_DefaultRenderer;
        private Color _DisabledBackColor = Color.Empty;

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

        public PanelEx()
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
            this.m_ColorScheme = new FastReport.DevComponents.DotNetBar.ColorScheme(this.m_ColorSchemeStyle);
            this.ResetStyle();
            this.ResetStyleMouseOver();
            this.ResetStyleMouseDown();
            this.m_NCPainter = new NonClientPaintHandler(this, eScrollBarSkin.Optimized);
            this.BackColor = Color.Transparent;
            StyleManager.Register(this);
        }

        public void ApplyButtonStyle()
        {
            this.ResetStyle();
            this.ResetStyleMouseDown();
            this.ResetStyleMouseOver();
            this.Style.Alignment = StringAlignment.Center;
            this.Style.BackColor1.ColorSchemePart = eColorSchemePart.BarBackground;
            this.Style.BackColor2.ColorSchemePart = eColorSchemePart.BarBackground2;
            this.Style.Border = eBorderType.SingleLine;
            this.Style.BorderColor.ColorSchemePart = eColorSchemePart.BarDockedBorder;
            this.Style.ForeColor.ColorSchemePart = eColorSchemePart.ItemText;
            this.Style.GradientAngle = 90;
            this.StyleMouseDown.Alignment = StringAlignment.Center;
            this.StyleMouseDown.BackColor1.ColorSchemePart = eColorSchemePart.ItemPressedBackground;
            this.StyleMouseDown.BackColor2.ColorSchemePart = eColorSchemePart.ItemPressedBackground2;
            this.StyleMouseDown.BorderColor.ColorSchemePart = eColorSchemePart.ItemPressedBorder;
            this.StyleMouseDown.ForeColor.ColorSchemePart = eColorSchemePart.ItemPressedText;
            this.StyleMouseOver.Alignment = StringAlignment.Center;
            this.StyleMouseOver.BackColor1.ColorSchemePart = eColorSchemePart.ItemHotBackground;
            this.StyleMouseOver.BackColor2.ColorSchemePart = eColorSchemePart.ItemHotBackground2;
            this.StyleMouseOver.BorderColor.ColorSchemePart = eColorSchemePart.ItemHotBorder;
            this.StyleMouseOver.ForeColor.ColorSchemePart = eColorSchemePart.ItemHotText;
            this.Refresh();
        }

        public void ApplyLabelStyle()
        {
            this.ResetStyle();
            this.ResetStyleMouseDown();
            this.ResetStyleMouseOver();
            TypeDescriptor.GetProperties(this.Style)["Alignment"].SetValue(this.Style, StringAlignment.Center);
            TypeDescriptor.GetProperties(this.Style.BackColor1)["ColorSchemePart"].SetValue(this.Style.BackColor1, eColorSchemePart.BarBackground);
            TypeDescriptor.GetProperties(this.Style.BorderColor)["ColorSchemePart"].SetValue(this.Style.BorderColor, eColorSchemePart.BarDockedBorder);
            TypeDescriptor.GetProperties(this.Style.ForeColor)["ColorSchemePart"].SetValue(this.Style.ForeColor, eColorSchemePart.ItemText);
            TypeDescriptor.GetProperties(this.Style)["GradientAngle"].SetValue(this.Style, (int) 90);
            this.Refresh();
        }

        public void ApplyPanelStyle()
        {
            this.ResetStyle();
            this.ResetStyleMouseDown();
            this.ResetStyleMouseOver();
            this.m_Style.Border = eBorderType.SingleLine;
            this.m_Style.BorderColor.ColorSchemePart = eColorSchemePart.PanelBorder;
            this.m_Style.BackColor1.ColorSchemePart = eColorSchemePart.PanelBackground;
            this.m_Style.BackColor2.ColorSchemePart = eColorSchemePart.PanelBackground2;
            this.m_Style.GradientAngle = this.m_ColorScheme.PanelBackgroundGradientAngle;
            this.m_Style.ForeColor.ColorSchemePart = eColorSchemePart.PanelText;
            this.m_Style.Alignment = StringAlignment.Center;
            this.m_Style.LineAlignment = StringAlignment.Center;
            this.Refresh();
        }

        internal void DisableSelection()
        {
            base.SetStyle(ControlStyles.Selectable, false);
            base.TabStop = false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StyleManager.Unregister(this);
            }
            if (this.m_NCPainter != null)
            {
                this.m_NCPainter.Dispose();
            }
            if (this.m_Style != null)
            {
                this.m_Style.VisualPropertyChanged -= new EventHandler(this.OnVisualPropertyChanged);
            }
            if (this.m_StyleMouseDown != null)
            {
                this.m_StyleMouseDown.VisualPropertyChanged -= new EventHandler(this.OnVisualPropertyChanged);
            }
            if (this.m_StyleMouseOver != null)
            {
                this.m_StyleMouseOver.VisualPropertyChanged -= new EventHandler(this.OnVisualPropertyChanged);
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

        void INonClientControl.AdjustBorderRectangle(ref Rectangle r)
        {
        }

        void INonClientControl.AdjustClientRectangle(ref Rectangle r)
        {
        }

        void INonClientControl.BaseWndProc(ref Message m)
        {
            base.WndProc(ref m);
        }

        ItemPaintArgs INonClientControl.GetItemPaintArgs(Graphics g) => 
            new ItemPaintArgs(this as IOwner, this, g, this.GetColorScheme()) { 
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

        public Size GetAutoSize() => 
            this.GetAutoSize(0);

        public unsafe Size GetAutoSize(int preferedWidth)
        {
            if ((this.m_TextMarkup == null) && (this.Text.Length == 0))
            {
                return new Size(0x10, 0x10);
            }
            Size empty = Size.Empty;
            if (this.m_TextMarkup != null)
            {
                empty = (preferedWidth != 0) ? this.GetMarkupSize(preferedWidth) : this.m_TextMarkup.Bounds.Size;
                Size* sizePtr1 = &empty;
                sizePtr1.Width += 4;
                Size* sizePtr2 = &empty;
                sizePtr2.Height += 6;
            }
            else if (this.Text.Length > 0)
            {
                Font font = this.Font;
                if (this.m_Style.Font != null)
                {
                    font = this.m_Style.Font;
                }
                using (Graphics graphics = BarFunctions.CreateGraphics(this))
                {
                    empty = (preferedWidth > 0) ? TextDrawing.MeasureString(graphics, this.Text, font, preferedWidth, this.Style.UseMnemonic ? eTextFormat.Default : eTextFormat.NoPrefix) : TextDrawing.MeasureString(graphics, this.Text, font, 0, this.Style.UseMnemonic ? eTextFormat.Default : eTextFormat.NoPrefix);
                }
                Size* sizePtr3 = &empty;
                sizePtr3.Width += 2;
                Size* sizePtr4 = &empty;
                sizePtr4.Height += 2;
            }
            if (!empty.IsEmpty)
            {
                Size* sizePtr5 = &empty;
                sizePtr5.Width += this.m_Style.MarginLeft + this.m_Style.MarginRight;
                Size* sizePtr6 = &empty;
                sizePtr6.Height += this.m_Style.MarginTop + this.m_Style.MarginBottom;
            }
            return empty;
        }

        protected FastReport.DevComponents.DotNetBar.ColorScheme GetColorScheme()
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

        private unsafe Size GetMarkupSize(int proposedWidth)
        {
            Size empty = Size.Empty;
            if (this.m_TextMarkup != null)
            {
                Rectangle rectangle = new Rectangle(0, 0, proposedWidth, 500);
                rectangle.Inflate(-2, -2);
                rectangle.Inflate(-(this.m_Style.MarginLeft + this.m_Style.MarginRight), -(this.m_Style.MarginTop + this.m_Style.MarginBottom));
                if (this.IsThemed)
                {
                    Rectangle* rectanglePtr1 = &rectangle;
                    rectanglePtr1.Height -= 4;
                }
                Graphics g = base.CreateGraphics();
                SmoothingMode smoothingMode = g.SmoothingMode;
                TextRenderingHint textRenderingHint = g.TextRenderingHint;
                BodyElement element = MarkupParser.Parse(this.Text);
                try
                {
                    if (this.m_AntiAlias)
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
                    g.SmoothingMode = smoothingMode;
                    g.TextRenderingHint = textRenderingHint;
                    g.Dispose();
                }
            }
            return empty;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            if (base.Controls.Count != 0)
            {
                return base.GetPreferredSize(proposedSize);
            }
            if (!BarFunctions.IsHandleValid(this))
            {
                return proposedSize;
            }
            Size autoSize = this.GetAutoSize();
            return (!autoSize.IsEmpty ? autoSize : proposedSize);
        }

        private BaseRenderer GetRenderer()
        {
            if (GlobalManager.Renderer != null)
            {
                return GlobalManager.Renderer;
            }
            this.m_DefaultRenderer ??= new Office2007Renderer();
            return this.m_DefaultRenderer;
        }

        public void NotifyDefault(bool value)
        {
            if (this.m_IsDefault != value)
            {
                this.m_IsDefault = value;
            }
        }

        protected virtual void OnAntiAliasChanged()
        {
        }

        protected override void OnChangeUICues(UICuesEventArgs e)
        {
            base.OnChangeUICues(e);
            if (this.m_ShowFocusRectangle)
            {
                this.Refresh();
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
            this.RefreshTextClientRectangle();
            if (base.DesignMode)
            {
                this.Refresh();
            }
        }

        protected override void OnControlRemoved(ControlEventArgs e)
        {
            base.OnControlRemoved(e);
            this.RefreshTextClientRectangle();
            if (this.m_TextDockConstrained && base.DesignMode)
            {
                this.Refresh();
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

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            if (this.m_ShowFocusRectangle)
            {
                this.Refresh();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            if (this._ResizeMarkupDelayed)
            {
                this.ResizeMarkup();
            }
            base.OnHandleCreated(e);
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            this.DisposeThemes();
            base.OnHandleDestroyed(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            if (this.m_ShowFocusRectangle)
            {
                this.Refresh();
            }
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
            if (e.Button == MouseButtons.Left)
            {
                this.SetMouseDown(true);
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.SetMouseOver(true);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.MouseLeave(this);
            }
            this.SetMouseOver(false);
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
            base.OnMouseUp(e);
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.MouseUp(this, e);
            }
            this.SetMouseDown(false);
        }

        protected override unsafe void OnPaint(PaintEventArgs e)
        {
            if ((base.ClientRectangle.Width != 0) && ((base.ClientRectangle.Height != 0) && !this.m_SuspendPaint))
            {
                using (SolidBrush brush = new SolidBrush(this.m_CanvasColor))
                {
                    e.Graphics.FillRectangle(brush, base.ClientRectangle);
                }
                if ((this.m_Style.BackColor1.Color.IsEmpty || (this.m_Style.BackColor1.Color.A < 0xff)) && (this.m_Style.BackColor2.Color.IsEmpty || (this.m_Style.BackColor2.Color.A < 0xff)))
                {
                    base.OnPaintBackground(e);
                }
                SmoothingMode smoothingMode = e.Graphics.SmoothingMode;
                TextRenderingHint textRenderingHint = e.Graphics.TextRenderingHint;
                if (this.m_AntiAlias)
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                }
                ItemStyle style = this.m_Style.Clone() as ItemStyle;
                if (this.m_MouseDown && (base.Enabled && this.m_StyleMouseDown.Custom))
                {
                    style.ApplyStyle(this.m_StyleMouseDown);
                }
                else if (this.m_MouseOver && (base.Enabled && this.m_StyleMouseOver.Custom))
                {
                    style.ApplyStyle(this.m_StyleMouseOver);
                }
                if (this.m_TextMarkup == null)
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
                Rectangle clientTextRectangle = this.m_ClientTextRectangle;
                clientTextRectangle.Inflate(-1, -1);
                if (!base.Enabled)
                {
                    style.ForeColor.Color = this.m_ColorScheme.ItemDisabledText;
                }
                Graphics g = e.Graphics;
                if (!this.IsThemed)
                {
                    if (this.m_TextMarkup == null)
                    {
                        if (this.m_RenderText)
                        {
                            style.Paint(g, displayRectangle, this.Text, clientTextRectangle, this.Font);
                        }
                        else
                        {
                            style.Paint(g, displayRectangle);
                        }
                    }
                    else
                    {
                        style.Paint(g, displayRectangle);
                        if (this.m_RenderText)
                        {
                            Rectangle clipRectangle = e.ClipRectangle;
                            if ((clipRectangle.Height == base.ClientRectangle.Height) && (clipRectangle.Width < base.ClientRectangle.Width))
                            {
                                clipRectangle.Width = base.ClientRectangle.Width;
                            }
                            MarkupDrawContext d = new MarkupDrawContext(g, this.Font, style.ForeColor.Color, this.RightToLeft == RightToLeft.Yes, clipRectangle, true);
                            this.m_TextMarkup.Render(d);
                        }
                    }
                }
                else
                {
                    if ((this.m_ThemeCachedBitmap != null) && (this.m_ThemeCachedBitmap.Size == base.ClientRectangle.Size))
                    {
                        e.Graphics.DrawImage(this.m_ThemeCachedBitmap, 0, 0, this.m_ThemeCachedBitmap.Width, this.m_ThemeCachedBitmap.Height);
                    }
                    else
                    {
                        this.DisposeThemeCachedBitmap();
                        Bitmap image = new Bitmap(base.ClientRectangle.Width, base.ClientRectangle.Height, e.Graphics);
                        using (Graphics graphics2 = Graphics.FromImage(image))
                        {
                            this.ThemeTab.DrawBackground(graphics2, ThemeTabParts.Pane, ThemeTabStates.Normal, new Rectangle(0, 0, image.Width, image.Height));
                        }
                        e.Graphics.DrawImage(image, 0, 0, image.Width, image.Height);
                        if (this.m_Style.BackgroundImage != null)
                        {
                            BarFunctions.PaintBackgroundImage(e.Graphics, base.ClientRectangle, this.m_Style.BackgroundImage, this.m_Style.BackgroundImagePosition, this.m_Style.BackgroundImageAlpha);
                        }
                        this.m_ThemeCachedBitmap = image;
                    }
                    if (this.RenderText)
                    {
                        Region clip = g.Clip;
                        Rectangle clientRectangle = base.ClientRectangle;
                        clientRectangle.Inflate(-2, -2);
                        Rectangle* rectanglePtr5 = &clientRectangle;
                        rectanglePtr5.Height -= 3;
                        g.SetClip(clientRectangle);
                        if (this.m_TextMarkup == null)
                        {
                            style.PaintText(g, this.Text, clientTextRectangle, this.Font);
                        }
                        else
                        {
                            Rectangle clipRectangle = e.ClipRectangle;
                            if ((clipRectangle.Height == base.ClientRectangle.Height) && (clipRectangle.Width < base.ClientRectangle.Width))
                            {
                                clipRectangle.Width = base.ClientRectangle.Width;
                            }
                            MarkupDrawContext d = new MarkupDrawContext(g, this.Font, style.ForeColor.Color, this.RightToLeft == RightToLeft.Yes, clipRectangle, true);
                            this.m_TextMarkup.Render(d);
                        }
                        g.Clip = clip;
                    }
                }
                if (this.Focused && this.m_ShowFocusRectangle)
                {
                    displayRectangle = base.ClientRectangle;
                    displayRectangle.Inflate(-2, -2);
                    if ((displayRectangle.Width > 0) && (displayRectangle.Height > 0))
                    {
                        ControlPaint.DrawFocusRectangle(g, displayRectangle);
                    }
                }
                e.Graphics.SmoothingMode = smoothingMode;
                e.Graphics.TextRenderingHint = textRenderingHint;
                base.OnPaint(e);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            if (this.m_NCPainter != null)
            {
                this.m_NCPainter.PaintNonClientAreaBuffered();
            }
            base.OnResize(e);
            this.RefreshTextClientRectangle();
            this.SetRegion(true);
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
            if (this._TextMarkupEnabled && MarkupParser.IsMarkup(ref text))
            {
                this.m_TextMarkup = MarkupParser.Parse(text);
            }
            if (this.m_TextMarkup != null)
            {
                this.m_TextMarkup.HyperLinkClick += new EventHandler(this.TextMarkupLinkClicked);
                this.RefreshTextClientRectangle();
            }
            base.OnTextChanged(e);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            if (BarFunctions.IsOffice2007Style(this.m_ColorSchemeStyle))
            {
                this.RefreshStyleSystemColors();
            }
            base.OnVisibleChanged(e);
        }

        private void OnVisualPropertyChanged(object sender, EventArgs e)
        {
            if (this.m_MarkupUsesStyleAlignment)
            {
                this.ResizeMarkup();
            }
            if (!this.m_SuspendPaint)
            {
                this.RefreshStyleSystemColors();
                this.SetRegion();
                base.Invalidate();
            }
        }

        private void PaintScrollCorner()
        {
            IntPtr windowDC = WinApi.GetWindowDC(base.Handle);
            try
            {
                using (Graphics graphics = Graphics.FromHdc(windowDC))
                {
                    graphics.FillRectangle(SystemBrushes.Control, base.Width - SystemInformation.VerticalScrollBarWidth, base.Height - SystemInformation.HorizontalScrollBarHeight, SystemInformation.VerticalScrollBarWidth, SystemInformation.HorizontalScrollBarHeight);
                }
            }
            finally
            {
                WinApi.ReleaseDC(base.Handle, windowDC);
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
                this.m_Style.ApplyColorScheme(colorScheme);
            }
            if (this.m_StyleMouseOver != null)
            {
                this.m_StyleMouseOver.ApplyColorScheme(colorScheme);
            }
            if (this.m_StyleMouseDown != null)
            {
                this.m_StyleMouseDown.ApplyColorScheme(colorScheme);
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
            }
            this.m_ClientTextRectangle = displayRectangle;
            this.ResizeMarkup();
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
            this.Refresh();
        }

        public void ResetStyle()
        {
            if (this.m_Style != null)
            {
                this.m_Style.VisualPropertyChanged -= new EventHandler(this.OnVisualPropertyChanged);
            }
            this.m_Style = new ItemStyle();
            this.m_Style.VisualPropertyChanged += new EventHandler(this.OnVisualPropertyChanged);
            this.RefreshStyleSystemColors();
        }

        public void ResetStyleMouseDown()
        {
            if (this.m_StyleMouseDown != null)
            {
                this.m_StyleMouseDown.VisualPropertyChanged -= new EventHandler(this.OnVisualPropertyChanged);
            }
            this.m_StyleMouseDown = new ItemStyle();
            this.m_StyleMouseDown.VisualPropertyChanged += new EventHandler(this.OnVisualPropertyChanged);
        }

        public void ResetStyleMouseOver()
        {
            if (this.m_StyleMouseOver != null)
            {
                this.m_StyleMouseOver.VisualPropertyChanged -= new EventHandler(this.OnVisualPropertyChanged);
            }
            this.m_StyleMouseOver = new ItemStyle();
            this.m_StyleMouseOver.VisualPropertyChanged += new EventHandler(this.OnVisualPropertyChanged);
        }

        protected virtual unsafe void ResizeMarkup()
        {
            if (this.m_TextMarkup != null)
            {
                if (!BarFunctions.IsHandleValid(this))
                {
                    this._ResizeMarkupDelayed = true;
                }
                else
                {
                    this._ResizeMarkupDelayed = false;
                    Rectangle clientTextRectangle = this.ClientTextRectangle;
                    clientTextRectangle.Inflate(-2, -2);
                    clientTextRectangle.Inflate(-(this.m_Style.MarginLeft + this.m_Style.MarginRight), -(this.m_Style.MarginTop + this.m_Style.MarginBottom));
                    if (this.IsThemed)
                    {
                        Rectangle* rectanglePtr1 = &clientTextRectangle;
                        rectanglePtr1.Height -= 4;
                    }
                    if ((clientTextRectangle.Width > 0) && (clientTextRectangle.Height > 0))
                    {
                        Graphics g = base.CreateGraphics();
                        SmoothingMode smoothingMode = g.SmoothingMode;
                        TextRenderingHint textRenderingHint = g.TextRenderingHint;
                        try
                        {
                            if (this.m_AntiAlias)
                            {
                                g.SmoothingMode = SmoothingMode.AntiAlias;
                                g.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
                            }
                            MarkupDrawContext d = new MarkupDrawContext(g, this.Font, SystemColors.Control, this.RightToLeft == RightToLeft.Yes);
                            this.m_TextMarkup.Measure(clientTextRectangle.Size, d);
                            if (this.m_MarkupUsesStyleAlignment)
                            {
                                if (this.m_TextMarkup.Bounds.Height < clientTextRectangle.Height)
                                {
                                    if (this.Style.LineAlignment == StringAlignment.Center)
                                    {
                                        Rectangle* rectanglePtr2 = &clientTextRectangle;
                                        rectanglePtr2.Y += (clientTextRectangle.Height - this.m_TextMarkup.Bounds.Height) / 2;
                                        clientTextRectangle.Height = this.m_TextMarkup.Bounds.Height;
                                    }
                                    else if (this.Style.LineAlignment == StringAlignment.Far)
                                    {
                                        clientTextRectangle.Y = clientTextRectangle.Bottom - this.m_TextMarkup.Bounds.Height;
                                        clientTextRectangle.Height = this.m_TextMarkup.Bounds.Height;
                                    }
                                }
                                if (this.m_TextMarkup.Bounds.Width < clientTextRectangle.Width)
                                {
                                    if (this.Style.Alignment == StringAlignment.Center)
                                    {
                                        Rectangle* rectanglePtr3 = &clientTextRectangle;
                                        rectanglePtr3.X += (clientTextRectangle.Width - this.m_TextMarkup.Bounds.Width) / 2;
                                        clientTextRectangle.Width = this.m_TextMarkup.Bounds.Width;
                                    }
                                    else if (((this.Style.Alignment == StringAlignment.Far) && (this.RightToLeft == RightToLeft.No)) || ((this.Style.Alignment == StringAlignment.Near) && (this.RightToLeft == RightToLeft.Yes)))
                                    {
                                        clientTextRectangle.X = clientTextRectangle.Right - this.m_TextMarkup.Bounds.Width;
                                        clientTextRectangle.Width = this.m_TextMarkup.Bounds.Width;
                                    }
                                }
                            }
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
                        finally
                        {
                            g.SmoothingMode = smoothingMode;
                            g.TextRenderingHint = textRenderingHint;
                            g.Dispose();
                        }
                    }
                }
            }
        }

        public void SetMouseDown(bool mouseDown)
        {
            if (this.m_MouseDown != mouseDown)
            {
                this.m_MouseDown = mouseDown;
                if (this.m_StyleMouseDown.Custom)
                {
                    base.Invalidate(false);
                }
            }
        }

        public void SetMouseOver(bool mouseOver)
        {
            if (this.m_MouseOver != mouseOver)
            {
                this.m_MouseOver = mouseOver;
                if (this.m_StyleMouseOver.Custom)
                {
                    base.Invalidate(false);
                }
            }
        }

        private void SetRegion()
        {
            this.SetRegion(false);
        }

        private void SetRegion(bool bResize)
        {
            if (bResize || ((this.m_CurrentCornerType != this.m_Style.CornerType) || (this.m_CornerDiameter != this.m_Style.CornerDiameter)))
            {
                this.m_CurrentCornerType = this.m_Style.CornerType;
                this.m_CornerDiameter = this.m_Style.CornerDiameter;
                if (((this.m_Style != null) && (!this.DrawThemedPane || !BarFunctions.ThemedOS)) && (this.m_Style.CornerType != eCornerType.Square))
                {
                    Region region = this.m_Style.GetRegion(base.ClientRectangle);
                    base.Region = region;
                }
                else
                {
                    base.Region = null;
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCanvasColor() => 
            this.m_CanvasColor != Color.White;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeColorScheme() => 
            this.m_ColorScheme.SchemeChanged && !BarFunctions.IsOffice2007Style(this.m_ColorSchemeStyle);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public virtual void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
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

        public void UpdateMarkupSize()
        {
            this.RefreshTextClientRectangle();
            base.Invalidate();
        }

        protected override void WndProc(ref Message m)
        {
            bool flag = true;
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
                    if (this.m_NCPainter != null)
                    {
                        flag = this.m_NCPainter.WndProc(ref m);
                    }
                    if ((((m.Msg == 0x85) || (m.Msg == 15)) && this.AutoScroll) && (base.VScroll && base.HScroll))
                    {
                        this.PaintScrollCorner();
                    }
                    if (flag)
                    {
                        base.WndProc(ref m);
                    }
                    return;
            }
            if (base.Controls.Count == 0)
            {
                this.m_SuspendPaint = true;
            }
            if (this.m_NCPainter != null)
            {
                this.m_NCPainter.SuspendPaint = true;
            }
            try
            {
                if (this.m_NCPainter != null)
                {
                    flag = this.m_NCPainter.WndProc(ref m);
                }
                if (flag)
                {
                    base.WndProc(ref m);
                }
            }
            finally
            {
                if (base.Controls.Count == 0)
                {
                    this.m_SuspendPaint = false;
                }
                if (this.m_NCPainter != null)
                {
                    this.m_NCPainter.SuspendPaint = false;
                }
            }
            if (this.m_NCPainter != null)
            {
                this.m_NCPainter.PaintNonClientAreaBuffered();
            }
            if (base.Controls.Count == 0)
            {
                this.RefreshTextClientRectangle();
                base.Invalidate();
            }
        }

        [Category("Layout"), DefaultValue(false), Description("Indicates whether right-to-left mirror placement is turned on. "), Browsable(true)]
        public bool RightToLeftLayout
        {
            get => 
                this.m_RightToLeftLayout;
            set
            {
                if (this.m_RightToLeftLayout != value)
                {
                    this.m_RightToLeftLayout = value;
                    if (base.IsHandleCreated)
                    {
                        base.RecreateHandle();
                    }
                }
            }
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public System.Windows.Forms.BorderStyle BorderStyle
        {
            get => 
                base.BorderStyle;
            set => 
                base.BorderStyle = value;
        }

        [DevCoBrowsable(false), Category("Appearance"), Browsable(false), Description("Gets or sets Bar Color Scheme."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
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
                    this.Refresh();
                }
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SuspendPaint
        {
            get => 
                this.m_SuspendPaint;
            set
            {
                if (this.m_SuspendPaint != value)
                {
                    this.m_SuspendPaint = value;
                    if (!this.m_SuspendPaint)
                    {
                        this.SetRegion();
                        base.Invalidate();
                    }
                }
            }
        }

        private bool IsThemed =>
            this.DrawThemedPane && BarFunctions.ThemedOS;

        internal bool RenderText
        {
            get => 
                this.m_RenderText;
            set => 
                this.m_RenderText = value;
        }

        [Category("Behavior"), Description("Gets or sets whether Text supports and renders text markup."), DefaultValue(true)]
        public bool TextMarkupEnabled
        {
            get => 
                this._TextMarkupEnabled;
            set
            {
                if (this._TextMarkupEnabled != value)
                {
                    this._TextMarkupEnabled = value;
                    this.OnTextChanged(EventArgs.Empty);
                    if (this._TextMarkupEnabled)
                    {
                        this.ResizeMarkup();
                    }
                    base.Invalidate();
                }
            }
        }

        [Browsable(true), Description("Gets or sets the text displayed on panel."), EditorBrowsable(EditorBrowsableState.Always), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DevCoBrowsable(true), Category("Appearance")]
        public override string Text
        {
            get => 
                this.m_Text;
            set
            {
                if (this.m_Text != value)
                {
                    base.Text = value;
                    this.m_Text = value;
                    this.OnTextChanged(new EventArgs());
                    this.Refresh();
                }
            }
        }

        [DevCoBrowsable(true), Browsable(true), DefaultValue(false), Category("Appearance"), Description("Indicates whether focus rectangle is displayed when control has focus.")]
        public bool ShowFocusRectangle
        {
            get => 
                this.m_ShowFocusRectangle;
            set
            {
                this.m_ShowFocusRectangle = value;
                if (base.DesignMode)
                {
                    this.Refresh();
                }
            }
        }

        [Description("Gets or sets the canvas color."), Category("Background"), Browsable(true)]
        public Color CanvasColor
        {
            get => 
                this.m_CanvasColor;
            set
            {
                this.m_CanvasColor = value;
                if (base.DesignMode)
                {
                    this.Refresh();
                }
            }
        }

        [DevCoBrowsable(true), Browsable(true), NotifyParentProperty(true), Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets or sets panel style.")]
        public ItemStyle Style =>
            this.m_Style;

        [Browsable(true), DevCoBrowsable(true), Category("Style"), Description("Gets or sets the panel style when mouse hovers over the panel."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), NotifyParentProperty(true)]
        public ItemStyle StyleMouseOver =>
            this.m_StyleMouseOver;

        [DevCoBrowsable(true), NotifyParentProperty(true), Category("Style"), Description("Gets or sets the panel style when mouse button is pressed on the panel."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true)]
        public ItemStyle StyleMouseDown =>
            this.m_StyleMouseDown;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override Color BackColor
        {
            get => 
                base.BackColor;
            set => 
                base.BackColor = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Image BackgroundImage
        {
            get => 
                base.BackgroundImage;
            set => 
                base.BackgroundImage = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Never)]
        public override Color ForeColor
        {
            get => 
                base.ForeColor;
            set => 
                base.ForeColor = value;
        }

        [Description("Gets or sets whether anti-aliasing is used while painting."), Category("Appearance"), DefaultValue(true), Browsable(true)]
        public bool AntiAlias
        {
            get => 
                this.m_AntiAlias;
            set
            {
                if (this.m_AntiAlias != value)
                {
                    this.m_AntiAlias = value;
                    this.OnAntiAliasChanged();
                    this.Refresh();
                }
            }
        }

        [Browsable(true), DevCoBrowsable(true), Category("Style"), Description("Gets or sets color scheme style."), DefaultValue(2)]
        public eDotNetBarStyle ColorSchemeStyle
        {
            get => 
                this.m_ColorSchemeStyle;
            set
            {
                this.m_ColorSchemeStyle = value;
                this.m_ColorScheme = (!BarFunctions.IsOffice2007Style(this.m_ColorSchemeStyle) || !(GlobalManager.Renderer is Office2007Renderer)) ? new FastReport.DevComponents.DotNetBar.ColorScheme(this.m_ColorSchemeStyle) : ((Office2007Renderer) GlobalManager.Renderer).ColorTable.LegacyColors;
                if (this.m_NCPainter != null)
                {
                    this.m_NCPainter.SkinScrollbars = !BarFunctions.IsOffice2007Style(value) ? eScrollBarSkin.None : eScrollBarSkin.Optimized;
                }
                this.OnColorSchemeChanged();
                base.Invalidate();
            }
        }

        [DefaultValue(false), Browsable(true)]
        public override bool AutoScroll
        {
            get => 
                base.AutoScroll;
            set
            {
                if (!value)
                {
                    base.AutoScrollMinSize = Size.Empty;
                }
                base.AutoScroll = value;
                this.RefreshTextClientRectangle();
            }
        }

        [Description("Indicates whether text rectangle painted on panel is considering docked controls inside the panel."), DefaultValue(true), Category("Appearance")]
        public bool TextDockConstrained
        {
            get => 
                this.m_TextDockConstrained;
            set
            {
                this.m_TextDockConstrained = value;
                if (base.DesignMode)
                {
                    this.Refresh();
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public Rectangle ClientTextRectangle
        {
            get => 
                this.m_ClientTextRectangle;
            set => 
                this.m_ClientTextRectangle = value;
        }

        protected override System.Windows.Forms.CreateParams CreateParams
        {
            get
            {
                System.Windows.Forms.CreateParams createParams = base.CreateParams;
                if (this.m_RightToLeftLayout)
                {
                    createParams.ExStyle |= 0x500000;
                }
                return createParams;
            }
        }

        [DefaultValue(false), Category("Appearance"), Browsable(true), Description("Indicates whether text markup if it occupies less space than control provides uses the Style Alignment and LineAlignment properties to align the markup inside of the control.")]
        public virtual bool MarkupUsesStyleAlignment
        {
            get => 
                this.m_MarkupUsesStyleAlignment;
            set
            {
                if (this.m_MarkupUsesStyleAlignment != value)
                {
                    this.m_MarkupUsesStyleAlignment = value;
                    if (BarFunctions.IsHandleValid(this) && (this.m_TextMarkup != null))
                    {
                        this.ResizeMarkup();
                        base.Invalidate();
                    }
                }
            }
        }

        [DefaultValue(0), Category("Behavior"), Browsable(true), Description("Gets or sets the value returned to the parent form when the button is clicked.")]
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

        [DefaultValue(false), Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("Specifies whether item is drawn using Themes when running on OS that supports themes like Windows XP.")]
        public virtual bool ThemeAware
        {
            get => 
                this.DrawThemedPane;
            set
            {
                this.DisposeThemeCachedBitmap();
                this.DrawThemedPane = value;
                this.Refresh();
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

        ElementStyle INonClientControl.BorderStyle =>
            null;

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

        [Description("Specifies back color when Enabled=false"), Browsable(false), Category("Appearance")]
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

