namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Security.Permissions;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(true), ComVisible(false), ToolboxBitmap(typeof(LabelX), "Controls.LabelX.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.LabelXDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf")]
    public class LabelX : BaseItemControl, ICommandSource
    {
        private FastReport.DevComponents.DotNetBar.LabelItem m_Label = new FastReport.DevComponents.DotNetBar.LabelItem();
        private bool m_UseMnemonic = true;
        private Size m_PreferredSize = Size.Empty;
        private MarkupLinkClickEventHandler MarkupLinkClick;
        private ICommand _Command;
        private object _CommandParameter;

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

        public LabelX()
        {
            this.m_Label.Style = eDotNetBarStyle.Office2007;
            this.m_Label.MarkupLinkClick += new MarkupLinkClickEventHandler(this.LabelMarkupLinkClick);
            this.FocusCuesEnabled = false;
            this.HostItem = this.m_Label;
            this.TabStop = false;
            base.SetStyle(ControlStyles.Selectable, false);
        }

        private void AdjustSize()
        {
            if (this.AutoSize)
            {
                base.Size = base.PreferredSize;
            }
        }

        private bool CanProcessMnemonic() => 
            base.Enabled && base.Visible;

        protected virtual void ExecuteCommand()
        {
            if (this._Command != null)
            {
                CommandManager.ExecuteCommand(this);
            }
        }

        public override unsafe Size GetPreferredSize(Size proposedSize)
        {
            if (this.m_PreferredSize.IsEmpty || ((proposedSize.Width != this.m_PreferredSize.Width) && (proposedSize.Width != 0)))
            {
                if (!BarFunctions.IsHandleValid(this) || (base.DesignMode && !this.AutoSize))
                {
                    return base.GetPreferredSize(proposedSize);
                }
                if (this.Text.Length == 0)
                {
                    return base.GetPreferredSize(proposedSize);
                }
                int width = this.m_Label.Width;
                int height = this.m_Label.Height;
                this.m_Label.SuspendPaint = true;
                this.m_Label.Width = 0;
                this.m_Label.Height = 0;
                if ((((proposedSize.Width > 0) && (proposedSize.Width < 0x7a120)) || (this.MaximumSize.Width > 0)) && (this.m_Label.TextMarkupBody != null))
                {
                    if (this.TextOrientation == eOrientation.Horizontal)
                    {
                        this.m_Label.RecalcSizeMarkup((this.MaximumSize.Width > 0) ? this.MaximumSize.Width : proposedSize.Width);
                    }
                    else
                    {
                        this.m_Label.RecalcSizeMarkup((this.MaximumSize.Height > 0) ? this.MaximumSize.Height : proposedSize.Height);
                    }
                }
                else
                {
                    this.m_Label.RecalcSize();
                    if (this.WordWrap && ((this.m_Label.WidthInternal > this.MaximumSize.Width) && (this.MaximumSize.Width > 0)))
                    {
                        this.m_Label.Height = 0;
                        this.m_Label.Width = this.MaximumSize.Width;
                        this.m_Label.RecalcSize();
                    }
                    else if (this.WordWrap && ((this.m_Label.WidthInternal > proposedSize.Width) && (proposedSize.Width > 0)))
                    {
                        this.m_Label.Height = 0;
                        this.m_Label.Width = proposedSize.Width;
                        this.m_Label.RecalcSize();
                    }
                }
                Size size = this.m_Label.Size;
                Size* sizePtr1 = &size;
                sizePtr1.Height += 2;
                if (this.TextOrientation == eOrientation.Vertical)
                {
                    Size* sizePtr2 = &size;
                    sizePtr2.Width += 2;
                }
                if (this.Font.Size > 13f)
                {
                    Size* sizePtr3 = &size;
                    sizePtr3.Height += 2;
                }
                this.m_Label.Width = width;
                this.m_Label.Height = height;
                this.m_Label.SuspendPaint = false;
                this.m_PreferredSize = size;
            }
            return this.m_PreferredSize;
        }

        protected void InvalidateAutoSize()
        {
            this.m_PreferredSize = Size.Empty;
        }

        private void LabelMarkupLinkClick(object sender, MarkupLinkClickEventArgs e)
        {
            this.OnMarkupLinkClick(e);
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            this.m_Label.BackColor = this.BackColor;
            base.OnBackColorChanged(e);
        }

        protected virtual void OnCommandChanged()
        {
        }

        protected override void OnFontChanged(EventArgs e)
        {
            this.InvalidateAutoSize();
            base.OnFontChanged(e);
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            this.m_Label.ForeColor = !(this.ForeColor == SystemColors.ControlText) ? this.ForeColor : Color.Empty;
            base.OnForeColorChanged(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            if (this.AutoSize)
            {
                this.AdjustSize();
            }
            this.RecalcLayout();
            base.OnHandleCreated(e);
        }

        protected virtual void OnMarkupLinkClick(MarkupLinkClickEventArgs e)
        {
            if (this.MarkupLinkClick != null)
            {
                this.MarkupLinkClick(this, e);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            this.m_Label.ShowPrefix = this.m_UseMnemonic;
            if (this.m_Label.NeedRecalcSize)
            {
                this.m_Label.RecalcSize();
            }
            base.OnPaint(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            this.InvalidateAutoSize();
            base.OnTextChanged(e);
            this.AdjustSize();
        }

        [UIPermission(SecurityAction.LinkDemand, Window=UIPermissionWindow.AllWindows)]
        protected override bool ProcessMnemonic(char charCode)
        {
            if (!this.UseMnemonic || (!IsMnemonic(charCode, this.Text) || (!this.CanProcessMnemonic() || ((Control.ModifierKeys != Keys.Alt) || this.m_Label.IsUsingTextMarkup))))
            {
                return false;
            }
            Control parent = base.Parent;
            if ((parent != null) && (parent.SelectNextControl(this, true, false, true, false) && !parent.ContainsFocus))
            {
                parent.Focus();
            }
            return true;
        }

        protected override void RecalcSize()
        {
            this.m_Label.SuspendPaint = true;
            this.m_Label.Width = this.m_Label.Bounds.Width;
            this.m_Label.Height = this.m_Label.Bounds.Height;
            this.m_Label.SuspendPaint = false;
            base.RecalcSize();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSingleLineColor()
        {
            this.m_Label.ResetSingleLineColor();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSymbolColor()
        {
            this.m_Label.ResetSymbolColor();
        }

        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (this.AutoSize)
            {
                Size empty = Size.Empty;
                if ((width == this.m_PreferredSize.Width) || (width <= 0))
                {
                    empty = base.PreferredSize;
                }
                else
                {
                    this.InvalidateAutoSize();
                    empty = this.GetPreferredSize(new Size(width, 0));
                }
                width = empty.Width;
                height = empty.Height;
            }
            base.SetBoundsCore(x, y, width, height, specified);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSingleLineColor() => 
            this.m_Label.ShouldSerializeSingleLineColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSymbolColor() => 
            this.m_Label.ShouldSerializeSymbolColor();

        [DefaultValue(2), Category("Appearance"), Description("Specifies spacing between label image and text.")]
        public int ImageTextSpacing
        {
            get => 
                this.m_Label.ImageTextSpacing;
            set => 
                this.m_Label.ImageTextSpacing = value;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        protected string PlainText =>
            this.m_Label.PlainText;

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether text-markup support is enabled for controls Text property.")]
        public bool EnableMarkup
        {
            get => 
                this.m_Label.EnableMarkup;
            set => 
                this.m_Label.EnableMarkup = value;
        }

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether control displays focus cues when focused.")]
        public override bool FocusCuesEnabled
        {
            get => 
                base.FocusCuesEnabled;
            set => 
                base.FocusCuesEnabled = value;
        }

        [Category("Appearance"), Description("Specifies border sides that are displayed."), Browsable(false), DefaultValue(15)]
        public FastReport.DevComponents.DotNetBar.eBorderSide BorderSide
        {
            get => 
                this.m_Label.BorderSide;
            set
            {
                this.m_Label.BorderSide = value;
                this.InvalidateAutoSize();
            }
        }

        [Browsable(false), Description("Indicates the type of the border drawn around the label."), Category("Appearance"), DefaultValue(0)]
        public eBorderType BorderType
        {
            get => 
                this.m_Label.BorderType;
            set
            {
                this.m_Label.BorderType = value;
                this.InvalidateAutoSize();
            }
        }

        [DefaultValue((string) null), Browsable(true), Category("Appearance"), Description("The image that will be displayed on the face of the item.")]
        public System.Drawing.Image Image
        {
            get => 
                this.m_Label.Image;
            set
            {
                this.m_Label.Image = value;
                this.InvalidateAutoSize();
            }
        }

        [Browsable(true), Description("The alignment of the image in relation to text displayed by this item."), Category("Appearance"), DefaultValue(0)]
        public eImagePosition ImagePosition
        {
            get => 
                this.m_Label.ImagePosition;
            set
            {
                this.m_Label.ImagePosition = value;
                this.InvalidateAutoSize();
            }
        }

        [Description("Indicates border line color when border is single line."), Browsable(true), Category("Appearance")]
        public Color SingleLineColor
        {
            get => 
                this.m_Label.SingleLineColor;
            set => 
                this.m_Label.SingleLineColor = value;
        }

        [Browsable(true), Description("The text contained in the item."), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance")]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [Browsable(true), Description("Indicates text alignment."), DefaultValue(0), DevCoBrowsable(true), Category("Layout")]
        public StringAlignment TextAlignment
        {
            get => 
                this.m_Label.TextAlignment;
            set
            {
                this.m_Label.TextAlignment = value;
                this.RecalcLayout();
            }
        }

        [Category("Layout"), DevCoBrowsable(true), Browsable(true), DefaultValue(1), Description("Indicates text line alignment.")]
        public StringAlignment TextLineAlignment
        {
            get => 
                this.m_Label.TextLineAlignment;
            set
            {
                this.m_Label.TextLineAlignment = value;
                this.RecalcLayout();
            }
        }

        [Description("Gets or sets a value that determines whether text is displayed in multiple lines or one long line."), Browsable(true), Category("Style"), DefaultValue(false)]
        public bool WordWrap
        {
            get => 
                this.m_Label.WordWrap;
            set
            {
                this.m_Label.WordWrap = value;
                this.RecalcLayout();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool TabStop
        {
            get => 
                base.TabStop;
            set => 
                base.TabStop = value;
        }

        [DefaultValue(0), Browsable(true), Category("Layout"), Description("Indicates left padding in pixels.")]
        public int PaddingLeft
        {
            get => 
                this.m_Label.PaddingLeft;
            set
            {
                this.m_Label.PaddingLeft = value;
                this.InvalidateAutoSize();
            }
        }

        [Browsable(true), Description("Indicates right padding in pixels."), DefaultValue(0), Category("Layout")]
        public int PaddingRight
        {
            get => 
                this.m_Label.PaddingRight;
            set
            {
                this.m_Label.PaddingRight = value;
                this.InvalidateAutoSize();
            }
        }

        [Description("Indicates top padding in pixels."), Browsable(true), DefaultValue(0), Category("Layout")]
        public int PaddingTop
        {
            get => 
                this.m_Label.PaddingTop;
            set
            {
                this.m_Label.PaddingTop = value;
                this.InvalidateAutoSize();
            }
        }

        [DefaultValue(0), Browsable(true), Category("Layout"), Description("Indicates bottom padding in pixels.")]
        public int PaddingBottom
        {
            get => 
                this.m_Label.PaddingBottom;
            set
            {
                this.m_Label.PaddingBottom = value;
                this.InvalidateAutoSize();
            }
        }

        [DefaultValue(true), Browsable(true), Category("Appearance"), Description("Indicates whether the control interprets an ampersand character (&) in the control's Text property to be an access key prefix character.")]
        public bool UseMnemonic
        {
            get => 
                this.m_UseMnemonic;
            set
            {
                this.m_UseMnemonic = value;
                this.InvalidateAutoSize();
                base.Invalidate();
            }
        }

        [Localizable(true), Browsable(false)]
        public System.Windows.Forms.Padding Padding
        {
            get => 
                base.Padding;
            set => 
                base.Padding = value;
        }

        internal bool IsUsingTextMarkup =>
            (this.m_Label != null) && !ReferenceEquals(this.m_Label.TextMarkupBody, null);

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public override bool AutoSize
        {
            get => 
                base.AutoSize;
            set
            {
                if (this.AutoSize != value)
                {
                    base.AutoSize = value;
                    this.AdjustSize();
                }
            }
        }

        [DefaultValue(0), Category("Appearance"), Description("Indicates text-orientation")]
        public eOrientation TextOrientation
        {
            get => 
                this.m_Label.TextOrientation;
            set
            {
                this.m_Label.TextOrientation = value;
                this.InvalidateAutoSize();
                this.AdjustSize();
            }
        }

        [DefaultValue(true), Description("Indicates how vertical text is rotated when TextOrientation = Vertical."), Category("Appearance")]
        public bool VerticalTextTopUp
        {
            get => 
                this.m_Label.VerticalTextTopUp;
            set
            {
                this.m_Label.VerticalTextTopUp = value;
                if (this.TextOrientation == eOrientation.Vertical)
                {
                    base.Invalidate();
                }
            }
        }

        internal FastReport.DevComponents.DotNetBar.LabelItem LabelItem =>
            this.m_Label;

        [Category("Appearance"), DefaultValue(""), Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the symbol displayed on face of the tile instead of the image. Setting the symbol overrides the image setting.")]
        public string Symbol
        {
            get => 
                this.m_Label.Symbol;
            set => 
                this.m_Label.Symbol = value;
        }

        [Description("Indicates the size of the symbol in points."), DefaultValue((float) 0f), Category("Appearance")]
        public float SymbolSize
        {
            get => 
                this.m_Label.SymbolSize;
            set => 
                this.m_Label.SymbolSize = value;
        }

        [Category("Appearance"), Description("Indicates color of the symbol.")]
        public Color SymbolColor
        {
            get => 
                this.m_Label.SymbolColor;
            set => 
                this.m_Label.SymbolColor = value;
        }

        [Description("Indicates the command assigned to the item."), DefaultValue((string) null), Category("Commands")]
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

        [Browsable(true), Localizable(true), DefaultValue((string) null), Category("Commands"), Description("Indicates user defined data value that can be passed to the command when it is executed."), TypeConverter(typeof(StringConverter))]
        public object CommandParameter
        {
            get => 
                this._CommandParameter;
            set => 
                this._CommandParameter = value;
        }
    }
}

