namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Reflection;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public abstract class BaseItemControl : Control
    {
        private BaseItem m_Item;
        private ElementStyle m_BackgroundStyle;
        private FastReport.DevComponents.DotNetBar.ColorScheme m_ColorScheme;
        private bool m_DesignModeInternal;
        private bool m_AntiAlias = true;
        private bool _CallBasePaintBackground = true;
        private bool _FocusCuesEnabled = true;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode = eRenderMode.Global;
        private bool m_MouseFocus;
        private int m_UpdateSuspendCount;

        public BaseItemControl()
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
            base.SetStyle(ControlStyles.StandardDoubleClick, true);
            base.SetStyle(DisplayHelp.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            this.m_ColorScheme = new FastReport.DevComponents.DotNetBar.ColorScheme(eDotNetBarStyle.Office2007);
            this.m_BackgroundStyle = new ElementStyle();
            this.m_BackgroundStyle.SetColorScheme(this.m_ColorScheme);
            this.m_BackgroundStyle.StyleChanged += new EventHandler(this.VisualPropertyChanged);
        }

        public void BeginUpdate()
        {
            this.m_UpdateSuspendCount++;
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
            if (disposing && (this.m_Item != null))
            {
                this.m_Item.Dispose();
            }
            base.Dispose(disposing);
        }

        public void EndUpdate()
        {
            this.EndUpdate(true);
        }

        public void EndUpdate(bool callRecalcLayout)
        {
            if (this.m_UpdateSuspendCount > 0)
            {
                this.m_UpdateSuspendCount--;
                if ((this.m_UpdateSuspendCount == 0) && callRecalcLayout)
                {
                    this.RecalcLayout();
                }
            }
        }

        protected virtual ElementStyle GetBackgroundStyle() => 
            this.m_BackgroundStyle;

        protected virtual FastReport.DevComponents.DotNetBar.ColorScheme GetColorScheme()
        {
            if ((this.m_Item != null) && BarFunctions.IsOffice2007Style(this.m_Item.EffectiveStyle))
            {
                BaseRenderer renderer = this.GetRenderer();
                if (renderer is Office2007Renderer)
                {
                    return ((Office2007Renderer) renderer).ColorTable.LegacyColors;
                }
            }
            return this.m_ColorScheme;
        }

        protected bool GetDesignMode() => 
            this.m_DesignModeInternal ? this.m_DesignModeInternal : base.DesignMode;

        protected virtual unsafe Rectangle GetItemBounds()
        {
            Rectangle clientRectangle = base.ClientRectangle;
            Rectangle* rectanglePtr1 = &clientRectangle;
            rectanglePtr1.X += ElementStyleLayout.LeftWhiteSpace(this.BackgroundStyle);
            Rectangle* rectanglePtr2 = &clientRectangle;
            rectanglePtr2.Width -= ElementStyleLayout.HorizontalStyleWhiteSpace(this.BackgroundStyle);
            Rectangle* rectanglePtr3 = &clientRectangle;
            rectanglePtr3.Y += ElementStyleLayout.TopWhiteSpace(this.BackgroundStyle);
            Rectangle* rectanglePtr4 = &clientRectangle;
            rectanglePtr4.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(this.BackgroundStyle);
            return clientRectangle;
        }

        protected virtual ItemPaintArgs GetItemPaintArgs(Graphics g) => 
            new ItemPaintArgs(this as IOwner, this, g, this.GetColorScheme()) { 
                Renderer = this.GetRenderer(),
                DesignerSelection = false,
                GlassEnabled = !base.DesignMode && WinApi.IsGlassEnabled
            };

        public virtual BaseRenderer GetRenderer()
        {
            if ((this.m_RenderMode == eRenderMode.Global) && (GlobalManager.Renderer != null))
            {
                return GlobalManager.Renderer;
            }
            if ((this.m_RenderMode != eRenderMode.Custom) || (this.m_Renderer == null))
            {
                this.m_DefaultRenderer ??= new Office2007Renderer();
            }
            return this.m_Renderer;
        }

        internal void InternalPaint(PaintEventArgs e)
        {
            this.OnPaint(e);
        }

        protected virtual void OnBackgroundStyleChanged()
        {
        }

        protected override void OnBindingContextChanged(EventArgs e)
        {
            base.OnBindingContextChanged(e);
            if (this.m_Item != null)
            {
                this.m_Item.UpdateBindings();
            }
        }

        protected override void OnClick(EventArgs e)
        {
            this.m_Item.InternalClick(Control.MouseButtons, base.PointToClient(Control.MousePosition));
            base.OnClick(e);
        }

        protected override void OnDoubleClick(EventArgs e)
        {
            this.m_Item.InternalDoubleClick(Control.MouseButtons, base.PointToClient(Control.MousePosition));
            base.OnDoubleClick(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            this.m_Item.Enabled = base.Enabled;
            base.OnEnabledChanged(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            BarUtilities.InvalidateFontChange(this.m_Item);
            this.RecalcLayout();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            if (!this.m_MouseFocus)
            {
                this.m_Item.OnGotFocus();
            }
            this.m_MouseFocus = false;
            base.OnGotFocus(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            this.m_Item.InternalKeyDown(e);
            base.OnKeyDown(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            this.m_Item.OnLostFocus();
            base.OnLostFocus(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (((e.Button & this.MouseDownFocusButtons) != MouseButtons.None) && (!this.Focused && base.GetStyle(ControlStyles.Selectable)))
            {
                this.m_MouseFocus = true;
                base.Select();
            }
            this.m_Item.InternalMouseDown(e);
            base.OnMouseDown(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            this.m_Item.InternalMouseEnter();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseHover(EventArgs e)
        {
            this.m_Item.InternalMouseHover();
            base.OnMouseHover(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            this.m_Item.InternalMouseLeave();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            this.m_Item.InternalMouseMove(e);
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            this.m_Item.InternalMouseUp(e);
            base.OnMouseUp(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if ((this.BackColor.IsEmpty || (this.BackColor == Color.Transparent)) && this._CallBasePaintBackground)
            {
                base.OnPaintBackground(e);
            }
            if (this.m_BackgroundStyle != null)
            {
                this.m_BackgroundStyle.SetColorScheme(this.GetColorScheme());
            }
            this.PaintBackground(e);
            this.PaintControl(e);
            if (this.Focused && this.FocusCuesEnabled)
            {
                this.PaintFocusCues(e);
            }
            base.OnPaint(e);
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            if (base.DesignMode && (this.m_Item != null))
            {
                this.m_Item.SetDesignMode(base.DesignMode);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            this.RecalcLayout();
            base.OnResize(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            this.m_Item.Text = this.Text;
            this.RecalcLayout();
            base.OnTextChanged(e);
        }

        protected virtual void OnVisualPropertyChanged()
        {
            if (this.GetDesignMode() || ((base.Parent != null) && ((base.Parent.Site != null) && base.Parent.Site.DesignMode)))
            {
                this.RecalcLayout();
            }
        }

        protected virtual void PaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle clientRectangle = base.ClientRectangle;
            ElementStyle backgroundStyle = this.GetBackgroundStyle();
            if (!this.BackColor.IsEmpty && (this.BackColor != Color.Transparent))
            {
                DisplayHelp.FillRectangle(g, clientRectangle, this.BackColor);
            }
            if (this.BackgroundImage != null)
            {
                base.OnPaintBackground(e);
            }
            if (backgroundStyle.Custom)
            {
                SmoothingMode smoothingMode = g.SmoothingMode;
                if (this.m_AntiAlias)
                {
                    g.SmoothingMode = SmoothingMode.HighQuality;
                }
                ElementStyleDisplay.Paint(new ElementStyleDisplayInfo(backgroundStyle, e.Graphics, clientRectangle));
                if (this.m_AntiAlias)
                {
                    g.SmoothingMode = smoothingMode;
                }
            }
        }

        protected virtual void PaintControl(PaintEventArgs e)
        {
            SmoothingMode smoothingMode = e.Graphics.SmoothingMode;
            TextRenderingHint textRenderingHint = e.Graphics.TextRenderingHint;
            Graphics g = e.Graphics;
            if (this.m_AntiAlias)
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
            }
            ItemPaintArgs itemPaintArgs = this.GetItemPaintArgs(g);
            itemPaintArgs.ClipRectangle = e.ClipRectangle;
            if (this.m_Item != null)
            {
                this.m_Item.Paint(itemPaintArgs);
            }
            if (this.m_AntiAlias)
            {
                g.SmoothingMode = smoothingMode;
                g.TextRenderingHint = textRenderingHint;
            }
        }

        protected virtual void PaintFocusCues(PaintEventArgs e)
        {
            ControlPaint.DrawFocusRectangle(e.Graphics, base.ClientRectangle);
        }

        protected virtual bool ProcessAccelerator()
        {
            this.m_Item.RaiseClick(eEventSource.Keyboard);
            return true;
        }

        protected override bool ProcessMnemonic(char charCode) => 
            (!IsMnemonic(charCode, this.m_Item.Text) || !this.ProcessAccelerator()) ? base.ProcessMnemonic(charCode) : true;

        public virtual void RecalcLayout()
        {
            if (this.m_Item != null)
            {
                Rectangle itemBounds = this.GetItemBounds();
                this.m_Item.Bounds = itemBounds;
                this.RecalcSize();
                this.m_Item.Bounds = itemBounds;
                base.Invalidate();
            }
        }

        protected virtual void RecalcSize()
        {
            this.m_Item.RecalcSize();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle()
        {
            this.m_BackgroundStyle.StyleChanged -= new EventHandler(this.VisualPropertyChanged);
            this.m_BackgroundStyle = new ElementStyle();
            this.m_BackgroundStyle.StyleChanged += new EventHandler(this.VisualPropertyChanged);
            this.OnBackgroundStyleChanged();
            base.Invalidate();
        }

        internal void SetDesignMode(bool mode)
        {
            this.m_DesignModeInternal = mode;
            if (this.m_Item != null)
            {
                this.m_Item.SetDesignMode(mode);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeColorScheme() => 
            this.m_ColorScheme.SchemeChanged;

        private void VisualPropertyChanged(object sender, EventArgs e)
        {
            this.OnVisualPropertyChanged();
        }

        internal bool IsValidationCancelled
        {
            get
            {
                PropertyInfo property = base.GetType().GetProperty("ValidationCancelled", BindingFlags.NonPublic | BindingFlags.Instance);
                return ((property != null) && ((bool) property.GetValue(this, null)));
            }
        }

        protected virtual BaseItem HostItem
        {
            get => 
                this.m_Item;
            set
            {
                this.m_Item = value;
                if (this.m_Item != null)
                {
                    this.m_Item.Displayed = true;
                    this.m_Item.ContainerControl = this;
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool CallBasePaintBackground
        {
            get => 
                this._CallBasePaintBackground;
            set => 
                this._CallBasePaintBackground = value;
        }

        [Category("Behavior"), Description("Indicates whether control displays focus cues when focused."), DefaultValue(true)]
        public virtual bool FocusCuesEnabled
        {
            get => 
                this._FocusCuesEnabled;
            set
            {
                this._FocusCuesEnabled = value;
                if (this.Focused)
                {
                    base.Invalidate();
                }
            }
        }

        [DefaultValue(1), Browsable(false)]
        public eRenderMode RenderMode
        {
            get => 
                this.m_RenderMode;
            set
            {
                if (this.m_RenderMode != value)
                {
                    this.m_RenderMode = value;
                    base.Invalidate(true);
                }
            }
        }

        [Browsable(false), DefaultValue((string) null)]
        public BaseRenderer Renderer
        {
            get => 
                this.m_Renderer;
            set => 
                this.m_Renderer = value;
        }

        [Browsable(true), Category("Style"), Description("Gets or sets bar background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(true)]
        public ElementStyle BackgroundStyle =>
            this.m_BackgroundStyle;

        [Browsable(false), DevCoBrowsable(false), Category("Appearance"), Description("Gets or sets Bar Color Scheme."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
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
                if (base.Visible)
                {
                    this.Refresh();
                }
            }
        }

        [DefaultValue(true), Browsable(true), Category("Appearance"), Description("Gets or sets whether anti-aliasing is used while painting.")]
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

        protected virtual MouseButtons MouseDownFocusButtons =>
            MouseButtons.Left;

        [Category("Appearance"), Browsable(true), DefaultValue(4), Description("Specifies the visual style of the control.")]
        public virtual eDotNetBarStyle Style
        {
            get => 
                this.m_Item.Style;
            set
            {
                this.m_Item.Style = value;
                if (!BarFunctions.IsOffice2007Style(value))
                {
                    this.GetColorScheme().Style = value;
                }
                this.RecalcLayout();
            }
        }

        [Browsable(false)]
        public bool IsUpdateSuspended =>
            this.m_UpdateSuspendCount > 0;
    }
}

