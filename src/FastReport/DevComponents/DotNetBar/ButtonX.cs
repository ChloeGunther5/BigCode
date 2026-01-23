namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Drawing.Text;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(true), Designer("FastReport.DevComponents.DotNetBar.Design.ButtonXDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ComVisible(false), DefaultEvent("Click"), ToolboxBitmap(typeof(ButtonX), "ButtonX.ButtonX.ico")]
    public class ButtonX : PopupItemControl, IButtonControl, ICommandSource
    {
        private EventHandler CheckedChanged;
        private FastReport.DevComponents.DotNetBar.ButtonItem m_Button;
        private ColorScheme m_ColorScheme;
        private System.Windows.Forms.DialogResult m_DialogResult;
        private bool m_IsDefault;
        private bool m_FadeEffect = true;
        private eButtonTextAlignment m_TextAlignment = eButtonTextAlignment.Center;
        private Size m_PreferredSize = Size.Empty;
        private bool _CallBasePaintBackground = true;
        private bool _IsSpaceKeyDown;
        private Point _MouseDownPoint = Point.Empty;
        private bool _FocusOnLeftMouseButtonDown = true;
        private bool _EnableMnemonicWithAltKeyOnly;
        private bool _UseMnemonic = true;
        private static RoundRectangleShapeDescriptor _DefaultButtonShape = new RoundRectangleShapeDescriptor(2);
        private static RoundRectangleShapeDescriptor _DefaultMetroButtonShape = new RoundRectangleShapeDescriptor(0);
        private ShapeDescriptor _Shape;
        private bool _FocusCuesEnabled = true;
        private System.Windows.Forms.AutoSizeMode m_AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowOnly;
        private int _ImageTextSpacing;
        private static readonly Color DefaultTextColor = Color.Empty;
        private Color _TextColor = DefaultTextColor;
        private ICommand _Command;
        private object _CommandParameter;

        [Description("Occurs when Checked property has changed.")]
        public event EventHandler CheckedChanged
        {
            add
            {
                EventHandler checkedChanged = this.CheckedChanged;
                while (true)
                {
                    EventHandler comparand = checkedChanged;
                    EventHandler handler3 = comparand + value;
                    checkedChanged = Interlocked.CompareExchange<EventHandler>(ref this.CheckedChanged, handler3, comparand);
                    if (ReferenceEquals(checkedChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler checkedChanged = this.CheckedChanged;
                while (true)
                {
                    EventHandler comparand = checkedChanged;
                    EventHandler handler3 = comparand - value;
                    checkedChanged = Interlocked.CompareExchange<EventHandler>(ref this.CheckedChanged, handler3, comparand);
                    if (ReferenceEquals(checkedChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public ButtonX()
        {
            base.IsAccessible = true;
            base.AccessibleRole = AccessibleRole.PushButton;
            base.SetStyle(ControlStyles.StandardDoubleClick | ControlStyles.StandardClick, false);
            StyleManager.Register(this);
        }

        protected override void AdjustSize()
        {
            if (this.AutoSize)
            {
                Size preferredSize = base.PreferredSize;
                if ((preferredSize.Width > 0) && (preferredSize.Height > 0))
                {
                    base.Size = base.PreferredSize;
                }
            }
        }

        protected override AccessibleObject CreateAccessibilityInstance() => 
            new ButtonXAccessibleObject(this);

        protected virtual FastReport.DevComponents.DotNetBar.ButtonItem CreateButtonItem() => 
            new FastReport.DevComponents.DotNetBar.ButtonItem();

        protected override PopupItem CreatePopupItem()
        {
            this.m_Button = this.CreateButtonItem();
            this.m_Button.GlobalItem = false;
            this.m_Button.Displayed = true;
            this.m_Button.ContainerControl = this;
            this.m_Button.ColorTable = eButtonColor.BlueWithBackground;
            this.m_Button.ButtonStyle = eButtonStyle.ImageAndText;
            this.m_Button._FitContainer = true;
            this.m_Button.Style = eDotNetBarStyle.Office2007;
            this.m_Button.SetOwner(this);
            this.m_Button.CheckedChanged += new EventHandler(this.OnCheckedChanged);
            return this.m_Button;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                StyleManager.Unregister(this);
            }
            base.Dispose(disposing);
        }

        protected virtual void ExecuteCommand()
        {
            if (this._Command != null)
            {
                CommandManager.ExecuteCommand(this);
            }
        }

        internal IShapeDescriptor GetButtonShape() => 
            (this.Shape == null) ? (!StyleManager.IsMetro(this.m_Button.EffectiveStyle) ? _DefaultButtonShape : _DefaultMetroButtonShape) : this.Shape;

        internal override ItemPaintArgs GetItemPaintArgs(Graphics g)
        {
            ItemPaintArgs itemPaintArgs = base.GetItemPaintArgs(g);
            itemPaintArgs.IsDefaultButton = this.m_IsDefault && this._FocusCuesEnabled;
            return itemPaintArgs;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            if (this.m_PreferredSize.IsEmpty)
            {
                if (!BarFunctions.IsHandleValid(this))
                {
                    return base.GetPreferredSize(proposedSize);
                }
                if ((this.Text.Length == 0) && (this.Image == null))
                {
                    return base.GetPreferredSize(proposedSize);
                }
                int widthInternal = this.m_Button.WidthInternal;
                int heightInternal = this.m_Button.HeightInternal;
                this.m_Button._FitContainer = false;
                this.m_Button.RecalcSize();
                Size size = this.m_Button.Size;
                if (size.Width < this.MinimumSize.Width)
                {
                    size.Width = this.MinimumSize.Width;
                }
                if (size.Height < this.MinimumSize.Height)
                {
                    size.Height = this.MinimumSize.Height;
                }
                if (this.m_AutoSizeMode == System.Windows.Forms.AutoSizeMode.GrowOnly)
                {
                    if (size.Width < base.Size.Width)
                    {
                        size.Width = base.Size.Width;
                    }
                    if (size.Height < base.Size.Height)
                    {
                        size.Height = base.Size.Height;
                    }
                    if ((proposedSize.Width > 0) && ((proposedSize.Width < 0xc350) && (size.Width < proposedSize.Width)))
                    {
                        size.Width = proposedSize.Width;
                    }
                    if ((proposedSize.Height > 0) && ((proposedSize.Height < 0xc350) && (size.Height < proposedSize.Height)))
                    {
                        size.Height = proposedSize.Height;
                    }
                }
                this.m_Button._FitContainer = true;
                this.RecalcSize();
                this.m_PreferredSize = size;
            }
            return this.m_PreferredSize;
        }

        internal void InternalPaint(PaintEventArgs e)
        {
            this.OnPaint(e);
        }

        protected override void InvalidateAutoSize()
        {
            this.m_PreferredSize = Size.Empty;
        }

        public void NotifyDefault(bool value)
        {
            if (this.m_IsDefault != value)
            {
                this.m_IsDefault = value;
                base.Invalidate();
            }
        }

        private void OnCheckedChanged(object sender, EventArgs e)
        {
            if (this.CheckedChanged != null)
            {
                this.CheckedChanged(this, e);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            if ((this.m_Button.SubItemsRect.IsEmpty || !this.m_Button.SubItemsRect.Contains(base.PointToClient(Control.MousePosition))) && (!this.SplitButton || ((this.m_Button.TextDrawRect.IsEmpty || !this.IsImageSet) || !this.m_Button.TextDrawRect.Contains(base.PointToClient(Control.MousePosition)))))
            {
                Form form = base.FindForm();
                if (form != null)
                {
                    form.DialogResult = this.DialogResult;
                }
                base.OnClick(e);
                if (this.ExecuteCommandOnClick)
                {
                    this.ExecuteCommand();
                }
            }
        }

        protected virtual void OnCommandChanged()
        {
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            if (!base.Enabled && this.IsPulsing)
            {
                this.StopPulse();
            }
            base.OnEnabledChanged(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            this.InvalidateAutoSize();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            this.m_Button.OnGotFocus();
            base.OnGotFocus(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Space) && !this.m_Button.Expanded)
            {
                if (this.m_Button.GetShouldAutoExpandOnClick())
                {
                    this.m_Button.Expanded = true;
                }
                else
                {
                    this.m_Button.SetMouseDown(true);
                }
                base.Invalidate();
            }
            this._IsSpaceKeyDown = e.KeyCode == Keys.Space;
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            if ((e.KeyCode == Keys.Space) && (this._IsSpaceKeyDown && !this.m_Button.Expanded))
            {
                this.m_Button.SetMouseDown(false);
                base.Invalidate();
                this.PerformClick();
            }
            this._IsSpaceKeyDown = false;
            base.OnKeyUp(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            this.m_Button.OnLostFocus();
            base.OnLostFocus(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (!this.Focused && (base.CanSelect && (this._FocusOnLeftMouseButtonDown && !base.Focus())))
                {
                    return;
                }
                this._MouseDownPoint = new Point(e.X, e.Y);
            }
            this.m_Button.InternalMouseDown(e);
            base.OnMouseDown(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            this.m_Button.InternalMouseEnter();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseHover(EventArgs e)
        {
            this.m_Button.InternalMouseHover();
            base.OnMouseHover(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            this.m_Button.InternalMouseLeave();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            this.m_Button.InternalMouseMove(e);
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            this.m_Button.InternalMouseUp(e);
            if ((e.Button == MouseButtons.Left) && (base.ClientRectangle.Contains(e.X, e.Y) && !this._MouseDownPoint.IsEmpty))
            {
                this.OnMouseClick(e);
                this.OnClick(e);
            }
            this._MouseDownPoint = Point.Empty;
            base.OnMouseUp(e);
        }

        protected override unsafe void OnPaint(PaintEventArgs e)
        {
            if ((this.BackColor.IsEmpty || ((this.BackColor == Color.Transparent) || (this.BackgroundImage != null))) && this._CallBasePaintBackground)
            {
                base.OnPaintBackground(e);
            }
            else
            {
                DisplayHelp.FillRectangle(e.Graphics, base.ClientRectangle, this.BackColor, Color.Empty);
            }
            Rectangle clientRectangle = base.ClientRectangle;
            Graphics g = e.Graphics;
            ColorScheme colorScheme = this.GetColorScheme();
            if (!base.IsThemed && !BarFunctions.IsOffice2007Style(this.m_Button.EffectiveStyle))
            {
                DisplayHelp.FillRectangle(g, clientRectangle, colorScheme.BarBackground, colorScheme.BarBackground2, colorScheme.BarBackgroundGradientAngle);
                DisplayHelp.DrawRectangle(g, colorScheme.BarDockedBorder, clientRectangle);
            }
            SmoothingMode smoothingMode = g.SmoothingMode;
            TextRenderingHint textRenderingHint = g.TextRenderingHint;
            ItemPaintArgs itemPaintArgs = this.GetItemPaintArgs(g);
            if (base.AntiAlias)
            {
                itemPaintArgs.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                itemPaintArgs.Graphics.TextRenderingHint = DisplayHelp.AntiAliasTextRenderingHint;
            }
            IShapeDescriptor buttonShape = this.GetButtonShape();
            if (!(buttonShape is RoundRectangleShapeDescriptor))
            {
                Rectangle bounds = base.ClientRectangle;
                Rectangle* rectanglePtr1 = &bounds;
                rectanglePtr1.Y--;
                Rectangle* rectanglePtr2 = &bounds;
                rectanglePtr2.X--;
                Rectangle* rectanglePtr3 = &bounds;
                rectanglePtr3.Width++;
                Rectangle* rectanglePtr4 = &bounds;
                rectanglePtr4.Height++;
                if (buttonShape.CanDrawShape(bounds))
                {
                    using (GraphicsPath path = buttonShape.GetShape(bounds))
                    {
                        g.SetClip(path);
                    }
                }
            }
            this.m_Button.Paint(itemPaintArgs);
            g.SmoothingMode = smoothingMode;
            g.TextRenderingHint = textRenderingHint;
            base.OnPaint(e);
        }

        protected override void OnResize(EventArgs e)
        {
            base.RecalcLayout();
            base.OnResize(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            this.m_Button.Text = this.Text;
            this.UpdateButtonAutoSize();
            base.OnTextChanged(e);
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            if (this.m_Button.IsMouseOver)
            {
                this.m_Button.InternalMouseLeave();
            }
            base.OnVisibleChanged(e);
        }

        public override void PerformClick()
        {
            if (base.Enabled)
            {
                Form form = base.FindForm();
                if (form != null)
                {
                    form.DialogResult = this.DialogResult;
                }
                if (this.AutoCheckOnClick)
                {
                    this.Checked = !this.Checked;
                }
                if (this.ExecuteCommandOnClick)
                {
                    this.ExecuteCommand();
                }
                base.OnClick(EventArgs.Empty);
            }
        }

        public virtual void Popup(Point p)
        {
            this.m_Button.Popup(p);
        }

        public virtual void Popup(int x, int y)
        {
            this.m_Button.Popup(x, y);
        }

        protected override bool ProcessMnemonic(char charCode)
        {
            if (((!base.CanSelect || (!IsMnemonic(charCode, this.Text) || (!base.Enabled || (!this._UseMnemonic || (this._EnableMnemonicWithAltKeyOnly && ((Control.ModifierKeys != Keys.Alt) && !this.Focused)))))) || this.m_Button.IsUsingTextMarkup) || !base.Focus())
            {
                return base.ProcessMnemonic(charCode);
            }
            this.PerformClick();
            return true;
        }

        public void Pulse()
        {
            this.m_Button.Pulse();
        }

        public void Pulse(int pulseBeatCount)
        {
            this.m_Button.Pulse(pulseBeatCount);
        }

        protected override void RecalcSize()
        {
            this.m_Button.Bounds = base.ClientRectangle;
            this.m_Button.RecalcSize();
            this.m_Button.Bounds = base.ClientRectangle;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSymbolColor()
        {
            this.m_Button.ResetSymbolColor();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor()
        {
            this.TextColor = DefaultTextColor;
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (this.AutoSize)
            {
                Size preferredSize = base.PreferredSize;
                if (preferredSize.Width > 0)
                {
                    width = preferredSize.Width;
                }
                if (preferredSize.Height > 0)
                {
                    height = preferredSize.Height;
                }
            }
            base.SetBoundsCore(x, y, width, height, specified);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeImageFixedSize() => 
            this.m_Button.ShouldSerializeImageFixedSize();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSymbolColor() => 
            this.m_Button.ShouldSerializeSymbolColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor() => 
            this._TextColor != DefaultTextColor;

        [EditorBrowsable(EditorBrowsableState.Never)]
        protected void StopFade()
        {
            this.m_Button.StopFade();
        }

        public void StopPulse()
        {
            this.m_Button.StopPulse();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
        {
            this.Style = this.Style;
        }

        private void UpdateButtonAutoSize()
        {
            this.InvalidateAutoSize();
            this.AdjustSize();
            base.RecalcLayout();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        protected internal FastReport.DevComponents.DotNetBar.ButtonItem ButtonItem =>
            this.m_Button;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        protected bool IsMouseDown =>
            this.m_Button.IsMouseDown;

        [Category("Appearance"), Description("Indicates whether text-markup support is enabled for controls Text property."), DefaultValue(true)]
        public bool EnableMarkup
        {
            get => 
                this.m_Button.EnableMarkup;
            set => 
                this.m_Button.EnableMarkup = value;
        }

        [Browsable(false)]
        public bool IsPulsing =>
            this.m_Button.IsPulsing;

        [Browsable(true), Category("Behavior"), Description("Indicates whether pulse effect started with Pulse method stops automatically when mouse moves over the button."), DefaultValue(true)]
        public bool StopPulseOnMouseOver
        {
            get => 
                this.m_Button.StopPulseOnMouseOver;
            set => 
                this.m_Button.StopPulseOnMouseOver = value;
        }

        [DefaultValue(12), Description("Indicates pulse speed. The value must be greater than 0 and less than 128."), Browsable(true), Category("Behavior")]
        public int PulseSpeed
        {
            get => 
                this.m_Button.PulseSpeed;
            set => 
                this.m_Button.PulseSpeed = value;
        }

        [Browsable(true)]
        public Size ImageFixedSize
        {
            get => 
                this.m_Button.ImageFixedSize;
            set
            {
                this.m_Button.ImageFixedSize = value;
                base.RecalcLayout();
            }
        }

        [DefaultValue(1), Browsable(true), Description("Indicates text alignment. Applies only when button text is not composed using text markup. Default value is center."), Category("Appearance")]
        public eButtonTextAlignment TextAlignment
        {
            get => 
                this.m_TextAlignment;
            set
            {
                this.m_TextAlignment = value;
                base.RecalcLayout();
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool CallBasePaintBackground
        {
            get => 
                this._CallBasePaintBackground;
            set => 
                this._CallBasePaintBackground = value;
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool FocusOnLeftMouseButtonDown
        {
            get => 
                this._FocusOnLeftMouseButtonDown;
            set => 
                this._FocusOnLeftMouseButtonDown = value;
        }

        private bool IsImageSet
        {
            get
            {
                if (!string.IsNullOrEmpty(this.Symbol))
                {
                    return true;
                }
                CompositeImage objA = this.m_Button.GetImage();
                bool flag = !ReferenceEquals(objA, null);
                if (objA != null)
                {
                    objA.Dispose();
                }
                return flag;
            }
        }

        protected virtual bool ExecuteCommandOnClick =>
            true;

        [Description("Indicates color of the Symbol."), Category("Appearance")]
        public Color SymbolColor
        {
            get => 
                this.m_Button.SymbolColor;
            set => 
                this.m_Button.SymbolColor = value;
        }

        [DefaultValue(""), Description("Indicates the symbol displayed on face of the button instead of the image. Setting the symbol overrides the image setting."), Category("Appearance"), Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string Symbol
        {
            get => 
                this.m_Button.Symbol;
            set => 
                this.m_Button.Symbol = value;
        }

        [Description("Indicates the size of the symbol in points."), DefaultValue((float) 0f), Category("Appearance")]
        public float SymbolSize
        {
            get => 
                this.m_Button.SymbolSize;
            set => 
                this.m_Button.SymbolSize = value;
        }

        [Description("Specifies the Button image which is used when button background is black or very dark. Image is used when button text is white. This is provided for Metro style applications."), Browsable(true), DevCoBrowsable(true), Category("Appearance"), DefaultValue((string) null)]
        public System.Drawing.Image ImageAlt
        {
            get => 
                this.m_Button.ImageAlt;
            set => 
                this.m_Button.ImageAlt = value;
        }

        [DevCoBrowsable(true), Browsable(true), Description("The image that will be displayed on the face of the button."), DefaultValue((string) null), Category("Appearance")]
        public System.Drawing.Image Image
        {
            get => 
                this.m_Button.Image;
            set
            {
                this.m_Button.Image = value;
                this.InvalidateAutoSize();
                this.AdjustSize();
            }
        }

        [DefaultValue((string) null), Description("The image that will be displayed when mouse hovers over the item."), Browsable(true), DevCoBrowsable(true), Category("Appearance")]
        public System.Drawing.Image HoverImage
        {
            get => 
                this.m_Button.HoverImage;
            set => 
                this.m_Button.HoverImage = value;
        }

        [Category("Appearance"), DefaultValue((string) null), DevCoBrowsable(true), Browsable(true), Description("The image that will be displayed when item is disabled.")]
        public System.Drawing.Image DisabledImage
        {
            get => 
                this.m_Button.DisabledImage;
            set => 
                this.m_Button.DisabledImage = value;
        }

        [Description("The image that will be displayed when item is pressed."), DevCoBrowsable(true), Category("Appearance"), DefaultValue((string) null), Browsable(true)]
        public System.Drawing.Image PressedImage
        {
            get => 
                this.m_Button.PressedImage;
            set => 
                this.m_Button.PressedImage = value;
        }

        [Description("Indicates location of popup in relation to it's parent."), DefaultValue(0), DevCoBrowsable(false), Browsable(true)]
        public ePopupSide PopupSide
        {
            get => 
                this.m_Button.PopupSide;
            set
            {
                this.m_Button.PopupSide = value;
                this.InvalidateAutoSize();
            }
        }

        [Description("Collection of sub items."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), DevCoBrowsable(false), Editor("FastReport.DevComponents.DotNetBar.Design.ButtonItemEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Data"), Browsable(true)]
        public virtual SubItemsCollection SubItems =>
            this.m_Button.SubItems;

        [Description("Indicates whether button appears as split button."), Browsable(true), DefaultValue(false), Category("Appearance")]
        public bool SplitButton
        {
            get => 
                this.m_Button.SplitButton;
            set
            {
                this.m_Button.SplitButton = value;
                this.InvalidateAutoSize();
            }
        }

        [Description("Determines whether sub-items are displayed."), DevCoBrowsable(true), Category("Behavior"), Browsable(true), DefaultValue(true)]
        public bool ShowSubItems
        {
            get => 
                this.m_Button.ShowSubItems;
            set => 
                this.m_Button.ShowSubItems = value;
        }

        [Browsable(true), DevCoBrowsable(true), Category("Appearance"), Description("The alignment of the image in relation to text displayed by this item."), DefaultValue(0)]
        public eImagePosition ImagePosition
        {
            get => 
                this.m_Button.ImagePosition;
            set
            {
                this.m_Button.ImagePosition = value;
                this.InvalidateAutoSize();
                base.RecalcLayout();
            }
        }

        [Description("Indicates whether mouse over fade effect is enabled"), DefaultValue(true), Category("Appearance"), Browsable(true)]
        public bool FadeEffect
        {
            get => 
                this.m_FadeEffect;
            set => 
                this.m_FadeEffect = value;
        }

        internal bool IsFadeEnabled =>
            !base.DesignMode && (BarFunctions.IsOffice2007Style(this.m_Button.EffectiveStyle) && ((!this.m_FadeEffect || !NativeFunctions.IsTerminalSession()) && (!base.IsThemed && (!TextDrawing.UseTextRenderer && this.m_FadeEffect))));

        [DevCoBrowsable(true), DefaultValue(0), Browsable(true), Description("Indicates the button mouse over tracking style. Setting the value to Color will render the image in gray-scale when mouse is not over the item."), Category("Appearance")]
        public virtual eHotTrackingStyle HotTrackingStyle
        {
            get => 
                this.m_Button.HotTrackingStyle;
            set => 
                this.m_Button.HotTrackingStyle = value;
        }

        [Description("Indicates the width of the expand part of the button item."), DefaultValue(12), Browsable(true), DevCoBrowsable(true), Category("Behavior")]
        public virtual int SubItemsExpandWidth
        {
            get => 
                this.m_Button.SubItemsExpandWidth;
            set
            {
                this.m_Button.SubItemsExpandWidth = value;
                base.RecalcLayout();
            }
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance"), DefaultValue(""), Browsable(true), Description("Indicates text associated with this button.."), Localizable(true)]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [Localizable(true), Category("Appearance"), Description("Indicates informational text (tooltip) for the button."), Browsable(true), DevCoBrowsable(true), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public virtual string Tooltip
        {
            get => 
                this.m_Button.Tooltip;
            set => 
                this.m_Button.Tooltip = value;
        }

        [Description("Indicates whether mnemonic character assigned to button is processed only if Alt key is pressed"), DefaultValue(false), Category("Behavior")]
        public bool EnableMnemonicWithAltKeyOnly
        {
            get => 
                this._EnableMnemonicWithAltKeyOnly;
            set => 
                this._EnableMnemonicWithAltKeyOnly = value;
        }

        [DefaultValue(true), Browsable(true), Category("Appearance"), Description("Indicates whether the control interprets an ampersand character (&) in the control's Text property to be an access key prefix character.")]
        public bool UseMnemonic
        {
            get => 
                this._UseMnemonic;
            set
            {
                this._UseMnemonic = value;
                if (base.IsHandleCreated)
                {
                    this.UpdateButtonAutoSize();
                }
            }
        }

        [DevCoBrowsable(true), Browsable(true), DefaultValue(false), Description("Indicates whether the button will auto-expand (display pop-up menu or toolbar) when clicked."), Category("Behavior")]
        public virtual bool AutoExpandOnClick
        {
            get => 
                this.InternalAutoExpandOnClick;
            set => 
                this.InternalAutoExpandOnClick = value;
        }

        protected bool InternalAutoExpandOnClick
        {
            get => 
                this.m_Button.AutoExpandOnClick;
            set
            {
                this.m_Button.AutoExpandOnClick = value;
                base.RecalcLayout();
            }
        }

        [Description("Indicates whether Checked property is automatically inverted when button is clicked."), DefaultValue(false), Category("Behavior"), Browsable(true)]
        public bool AutoCheckOnClick
        {
            get => 
                this.m_Button.AutoCheckOnClick;
            set => 
                this.m_Button.AutoCheckOnClick = value;
        }

        [DevCoBrowsable(true), DefaultValue(false), Browsable(true), Category("Appearance"), Description("Indicates whether item is checked or not.")]
        public virtual bool Checked
        {
            get => 
                this.m_Button.Checked;
            set
            {
                this.m_Button.Checked = value;
                base.Invalidate();
            }
        }

        [DefaultValue((string) null), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ShapeStringConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), MergableProperty(false), Editor("FastReport.DevComponents.DotNetBar.Design.ShapeTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public ShapeDescriptor Shape
        {
            get => 
                this._Shape;
            set
            {
                if (!ReferenceEquals(this._Shape, value))
                {
                    this._Shape = value;
                    base.Invalidate();
                }
            }
        }

        [Description("Indicates whether control displays focus cues when focused."), DefaultValue(true), Category("Behavior")]
        public virtual bool FocusCuesEnabled
        {
            get => 
                this.InternalFocusCuesEnabled;
            set => 
                this.InternalFocusCuesEnabled = value;
        }

        protected bool InternalFocusCuesEnabled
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

        internal int CornerSize =>
            2;

        [Category("Appearance"), DevCoBrowsable(false), Description("Indicates custom color table name for the button when Office 2007 style is used."), DefaultValue(""), Browsable(true)]
        public string CustomColorName
        {
            get => 
                this.m_Button.CustomColorName;
            set
            {
                this.m_Button.CustomColorName = value;
                base.Invalidate();
            }
        }

        [Category("Appearance"), Browsable(true), Description("Indicates predefined color of button when Office 2007 style is used."), DevCoBrowsable(false), DefaultValue(1)]
        public eButtonColor ColorTable
        {
            get => 
                this.m_Button.ColorTable;
            set
            {
                if (this.m_Button.ColorTable != value)
                {
                    this.m_Button.ColorTable = value;
                    base.Invalidate();
                }
            }
        }

        [DefaultValue(false), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), EditorBrowsable(EditorBrowsableState.Always)]
        public override bool AutoSize
        {
            get => 
                base.AutoSize;
            set
            {
                if (this.AutoSize != value)
                {
                    base.AutoSize = value;
                    this.InvalidateAutoSize();
                    this.AdjustSize();
                }
            }
        }

        [Description("Indicates the mode by which the Button automatically resizes itself. "), Category("Layout"), Localizable(true), Browsable(true), DefaultValue(1)]
        public System.Windows.Forms.AutoSizeMode AutoSizeMode
        {
            get => 
                this.m_AutoSizeMode;
            set
            {
                if (this.m_AutoSizeMode != value)
                {
                    this.m_AutoSizeMode = value;
                    this.InvalidateAutoSize();
                    this.AdjustSize();
                }
            }
        }

        [Description("Indicates amount of spacing between button image if specified and text."), Browsable(true), Category("Layout"), DefaultValue(0)]
        public virtual int ImageTextSpacing
        {
            get => 
                this._ImageTextSpacing;
            set
            {
                this._ImageTextSpacing = value;
                base.RecalcLayout();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public override Color ForeColor
        {
            get => 
                base.ForeColor;
            set => 
                base.ForeColor = value;
        }

        [Description("Indicates text color."), Category("Appearance")]
        public Color TextColor
        {
            get => 
                this._TextColor;
            set
            {
                this._TextColor = value;
                this.m_Button.ForeColor = value;
            }
        }

        [Description("Gets or sets the value returned to the parent form when the button is clicked."), Category("Behavior"), DefaultValue(0), Browsable(true)]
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

        [DefaultValue(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual bool Expanded
        {
            get => 
                this.m_Button.Expanded;
            set => 
                this.m_Button.Expanded = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Design"), Description("Indicates list of shortcut keys for this button."), Editor("FastReport.DevComponents.DotNetBar.Design.ShortcutsDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), TypeConverter("FastReport.DevComponents.DotNetBar.Design.ShortcutsConverter, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DevCoBrowsable(true)]
        public virtual ShortcutsCollection Shortcuts
        {
            get => 
                this.m_Button.Shortcuts;
            set => 
                this.m_Button.Shortcuts = value;
        }

        [DefaultValue((string) null), Category("Commands"), Description("Indicates the command assigned to the item.")]
        public FastReport.DevComponents.DotNetBar.Command Command
        {
            get => 
                (FastReport.DevComponents.DotNetBar.Command) ((ICommandSource) this).Command;
            set => 
                ((ICommandSource) this).Command = value;
        }

        ICommand ICommandSource.Command
        {
            get => 
                this._Command;
            set
            {
                bool flag = false;
                if (!ReferenceEquals(this._Command, value))
                {
                    flag = true;
                }
                if (this._Command != null)
                {
                    CommandManager.UnRegisterCommandSource(this, this._Command);
                }
                this._Command = value;
                if (value != null)
                {
                    CommandManager.RegisterCommand(this, value);
                }
                if (flag)
                {
                    this.OnCommandChanged();
                }
            }
        }

        [Category("Commands"), Browsable(true), DefaultValue((string) null), Description("Indicates user defined data value that can be passed to the command when it is executed."), TypeConverter(typeof(StringConverter)), Localizable(true)]
        public object CommandParameter
        {
            get => 
                this._CommandParameter;
            set => 
                this._CommandParameter = value;
        }
    }
}

