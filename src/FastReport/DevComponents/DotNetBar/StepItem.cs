namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    [DefaultEvent("Click"), ToolboxItem(false)]
    public class StepItem : BaseItem
    {
        private const int DefaultPadding = 4;
        private Size _ActualSymbolSize;
        private GraphicsPath _ItemPath;
        private bool _IsFirst;
        private int _Minimum;
        private int _Maximum;
        private int _Value;
        private Color _SymbolColor;
        private string _Symbol;
        private float _SymbolSize;
        private System.Drawing.Image _Image;
        private bool _IsLast;
        private Size _MinimumSize;
        private bool _HotTracking;
        private bool _MouseOver;
        private bool _MouseDown;
        private int _ImageTextSpacing;
        private FastReport.DevComponents.DotNetBar.Padding _Padding;
        private Color[] _ProgressColors;
        private Color[] _BackColors;
        private eButtonTextAlignment _TextAlignment;
        private Color _TextColor;
        private bool _EnableMarkup;

        public StepItem() : this("", "")
        {
        }

        public StepItem(string sItemName) : this(sItemName, "")
        {
        }

        public StepItem(string sItemName, string ItemText) : base(sItemName, ItemText)
        {
            this._ActualSymbolSize = Size.Empty;
            this._Maximum = 100;
            this._SymbolColor = Color.Empty;
            this._Symbol = "";
            this._SymbolSize = 13f;
            this._MinimumSize = Size.Empty;
            this._HotTracking = true;
            this._ImageTextSpacing = 4;
            this._Padding = new FastReport.DevComponents.DotNetBar.Padding(4);
            this._TextColor = Color.Empty;
            this._EnableMarkup = true;
            base.MouseUpNotification = true;
            this._Padding.PropertyChanged += new PropertyChangedEventHandler(this.PaddingPropertyChanged);
        }

        public override BaseItem Copy()
        {
            StepItem objCopy = new StepItem(base.m_Name);
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            StepItem objCopy = copy as StepItem;
            base.CopyToItem(objCopy);
        }

        protected override void Dispose(bool disposing)
        {
            if (this._ItemPath != null)
            {
                this._ItemPath.Dispose();
                this._ItemPath = null;
            }
            base.Dispose(disposing);
        }

        private Font GetFont(ItemPaintArgs pa)
        {
            Font font = null;
            if (pa != null)
            {
                font = pa.Font;
            }
            if (font == null)
            {
                Control containerControl = null;
                if (pa != null)
                {
                    containerControl = pa.ContainerControl;
                }
                containerControl ??= (this.ContainerControl as Control);
                font = ((containerControl == null) || (containerControl.Font == null)) ? SystemFonts.DefaultFont : containerControl.Font;
            }
            return font;
        }

        internal int GetPointerSize() => 
            !(this.Parent is StepItemContainer) ? 10 : ((StepItemContainer) this.Parent).PointerSize;

        private unsafe Size GetSymbolSize(Graphics g)
        {
            Size empty = Size.Empty;
            if ((g != null) && !string.IsNullOrEmpty(this._Symbol))
            {
                Font fontAwesome = Symbols.GetFontAwesome(this.SymbolSize);
                empty = TextDrawing.MeasureString(g, "", fontAwesome);
                int num = (int) Math.Ceiling((double) ((fontAwesome.FontFamily.GetCellDescent(fontAwesome.Style) * fontAwesome.Size) / ((float) fontAwesome.FontFamily.GetEmHeight(fontAwesome.Style))));
                Size* sizePtr1 = &empty;
                sizePtr1.Height -= num;
            }
            return empty;
        }

        internal void InternalCopyToItem(StepItem copy)
        {
            this.CopyToItem(copy);
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            base.InternalMouseDown(objArg);
            if ((objArg.Button == MouseButtons.Left) && !this.DesignMode)
            {
                this._MouseDown = true;
                if (base.GetEnabled() && this._HotTracking)
                {
                    this.Refresh();
                }
            }
        }

        public override void InternalMouseEnter()
        {
            base.InternalMouseEnter();
            if (!this.DesignMode)
            {
                this._MouseOver = true;
                if (base.GetEnabled() && this._HotTracking)
                {
                    this.Refresh();
                }
            }
        }

        public override void InternalMouseLeave()
        {
            base.InternalMouseLeave();
            if (!this.DesignMode)
            {
                this._MouseOver = false;
                this._MouseDown = false;
                if (base.GetEnabled() && this._HotTracking)
                {
                    this.Refresh();
                }
            }
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            base.InternalMouseUp(objArg);
            if (this._MouseDown && !this.DesignMode)
            {
                this._MouseDown = false;
                if (base.GetEnabled() && this._HotTracking)
                {
                    this.Refresh();
                }
            }
        }

        protected virtual void OnHotTrackingChanged(bool oldValue, bool newValue)
        {
        }

        protected virtual void OnImageChanged(System.Drawing.Image oldValue, System.Drawing.Image newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
            this.Refresh();
        }

        protected virtual void OnImageTextSpacingChanged(int oldValue, int newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
            this.Refresh();
        }

        protected virtual void OnMaximumChanged(int oldValue, int newValue)
        {
            base.OnAppearanceChanged();
            this.Refresh();
        }

        protected virtual void OnMinimumChanged(int oldValue, int newValue)
        {
            base.OnAppearanceChanged();
            this.Refresh();
        }

        protected virtual void OnMinimumSizeChanged(Size oldValue, Size newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
            this.Refresh();
        }

        protected virtual void OnSymbolChanged(string oldValue, string newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
            this.Refresh();
        }

        protected virtual void OnSymbolSizeChanged(float oldValue, float newValue)
        {
            this.NeedRecalcSize = true;
            base.OnAppearanceChanged();
            this.Refresh();
        }

        protected virtual void OnValueChanged(int oldValue, int newValue)
        {
            base.OnAppearanceChanged();
            this.Refresh();
        }

        private void PaddingPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            this.NeedRecalcSize = true;
            this.Refresh();
        }

        public override void Paint(ItemPaintArgs p)
        {
            BaseRenderer renderer = p.Renderer;
            if (renderer != null)
            {
                StepItemRendererEventArgs e = new StepItemRendererEventArgs(this, p.Graphics) {
                    ItemPaintArgs = p
                };
                renderer.DrawStepItem(e);
            }
            else
            {
                StepItemPainter painter = PainterFactory.CreateStepItemPainter(this);
                if (painter != null)
                {
                    StepItemRendererEventArgs e = new StepItemRendererEventArgs(this, p.Graphics) {
                        ItemPaintArgs = p
                    };
                    painter.Paint(e);
                }
            }
            if (this.DesignMode && this.Focused)
            {
                Rectangle r = Rectangle.Round(this._ItemPath.GetBounds());
                r.Inflate(-1, -1);
                DesignTime.DrawDesignTimeSelection(p.Graphics, r, p.Colors.ItemDesignTimeBorder);
            }
            base.DrawInsertMarker(p.Graphics);
        }

        public override unsafe void RecalcSize()
        {
            this.GetFont(null);
            Size empty = Size.Empty;
            Control containerControl = this.ContainerControl as Control;
            if ((containerControl != null) && (!containerControl.Disposing && !containerControl.IsDisposed))
            {
                Graphics g = BarFunctions.CreateGraphics(containerControl);
                if (g != null)
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(this._Symbol))
                        {
                            this._ActualSymbolSize = this.GetSymbolSize(g);
                            empty = this._ActualSymbolSize;
                        }
                        else if (this._Image != null)
                        {
                            empty = this._Image.Size;
                        }
                        if (string.IsNullOrEmpty(this.Text))
                        {
                            if (string.IsNullOrEmpty(this._Symbol) && (this._Image == null))
                            {
                                empty = new Size(0x10, 0x10);
                            }
                        }
                        else
                        {
                            Size size2 = ButtonItemLayout.MeasureItemText(this, g, 0, containerControl.Font, eTextFormat.Default, containerControl.RightToLeft == RightToLeft.Yes);
                            Size* sizePtr1 = &empty;
                            sizePtr1.Width += size2.Width;
                            empty.Height = Math.Max(empty.Height, size2.Height);
                            if ((this._Image != null) || !string.IsNullOrEmpty(this._Symbol))
                            {
                                Size* sizePtr2 = &empty;
                                sizePtr2.Width += this._ImageTextSpacing;
                            }
                        }
                        Size* sizePtr3 = &empty;
                        sizePtr3.Width += this.GetPointerSize();
                        if (!this._IsFirst && !this._IsLast)
                        {
                            Size* sizePtr4 = &empty;
                            sizePtr4.Width += this.GetPointerSize();
                        }
                        Size* sizePtr5 = &empty;
                        sizePtr5.Width += this._Padding.Horizontal;
                        Size* sizePtr6 = &empty;
                        sizePtr6.Height += this._Padding.Vertical;
                        base.RecalcSize();
                    }
                    finally
                    {
                        g.Dispose();
                    }
                    if (!this._MinimumSize.IsEmpty)
                    {
                        if (empty.Width < this._MinimumSize.Width)
                        {
                            empty.Width = this._MinimumSize.Width;
                        }
                        if (empty.Height < this._MinimumSize.Height)
                        {
                            empty.Height = this._MinimumSize.Height;
                        }
                    }
                    base.m_Rect.Size = empty;
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetMinimumSize()
        {
            this.Size = Size.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetPadding()
        {
            this._Padding.All = 4;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSymbolColor()
        {
            this.SymbolColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor()
        {
            this.TextColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeMinimumSize() => 
            !this._MinimumSize.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializePadding() => 
            (this._Padding.Bottom != 4) || ((this._Padding.Top != 4) || ((this._Padding.Left != 4) || (this._Padding.Right != 4)));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSymbolColor() => 
            !this._SymbolColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor() => 
            !this._TextColor.IsEmpty;

        internal Size ActualSymbolSize =>
            this._ActualSymbolSize;

        [Browsable(false)]
        public GraphicsPath ItemPath
        {
            get => 
                this._ItemPath;
            internal set
            {
                if (this._ItemPath != null)
                {
                    this._ItemPath.Dispose();
                }
                this._ItemPath = value;
            }
        }

        [Description("Gets or sets the minimum value of the range of the control."), DefaultValue(0), Browsable(true), Category("Behavior")]
        public int Minimum
        {
            get => 
                this._Minimum;
            set
            {
                if (value != this._Minimum)
                {
                    int oldValue = this._Minimum;
                    this._Minimum = value;
                    this.OnMinimumChanged(oldValue, value);
                }
            }
        }

        [Description("Gets or sets the maximum value of the range of the control."), Browsable(true), DefaultValue(100), Category("Behavior")]
        public int Maximum
        {
            get => 
                this._Maximum;
            set
            {
                if (value != this._Maximum)
                {
                    int oldValue = this._Maximum;
                    this._Maximum = value;
                    this.OnMaximumChanged(oldValue, value);
                }
            }
        }

        [Browsable(true), DefaultValue(0), Description("Gets or sets the current position of the progress bar."), Category("Behavior")]
        public int Value
        {
            get => 
                this._Value;
            set
            {
                if (value != this._Value)
                {
                    int oldValue = this._Value;
                    this._Value = value;
                    this.OnValueChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Description("Indicates color of the Symbol.")]
        public Color SymbolColor
        {
            get => 
                this._SymbolColor;
            set
            {
                this._SymbolColor = value;
                this.Refresh();
            }
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue(""), Category("Appearance"), Description("Indicates the symbol displayed on face of the button instead of the image. Setting the symbol overrides the image setting.")]
        public string Symbol
        {
            get => 
                this._Symbol;
            set
            {
                if (value != this._Symbol)
                {
                    string oldValue = this._Symbol;
                    this._Symbol = value;
                    this.OnSymbolChanged(oldValue, value);
                }
            }
        }

        [DefaultValue((float) 12f), Description("Indicates the size of the symbol in points."), Category("Appearance")]
        public float SymbolSize
        {
            get => 
                this._SymbolSize;
            set
            {
                if (value != this._SymbolSize)
                {
                    float oldValue = this._SymbolSize;
                    this._SymbolSize = value;
                    this.OnSymbolSizeChanged(oldValue, value);
                }
            }
        }

        [DefaultValue((string) null), Category("Appearance"), Description("Indicates the image that is displayed next to the item text label.")]
        public System.Drawing.Image Image
        {
            get => 
                this._Image;
            set
            {
                if (!ReferenceEquals(value, this._Image))
                {
                    System.Drawing.Image oldValue = this._Image;
                    this._Image = value;
                    this.OnImageChanged(oldValue, value);
                }
            }
        }

        internal bool IsFirst
        {
            get => 
                this._IsFirst;
            set => 
                this._IsFirst = value;
        }

        internal bool IsLast
        {
            get => 
                this._IsLast;
            set => 
                this._IsLast = value;
        }

        [Description("Indicates minimum size of the item"), Category("Appearance")]
        public Size MinimumSize
        {
            get => 
                this._MinimumSize;
            set
            {
                if (value != this._MinimumSize)
                {
                    Size oldValue = this._MinimumSize;
                    this._MinimumSize = value;
                    this.OnMinimumSizeChanged(oldValue, value);
                }
            }
        }

        [Description("Specifies whether item changes its appearance when mouse is moved over the item"), DefaultValue(true), Category("Behavior")]
        public bool HotTracking
        {
            get => 
                this._HotTracking;
            set
            {
                if (value != this._HotTracking)
                {
                    bool oldValue = this._HotTracking;
                    this._HotTracking = value;
                    this.OnHotTrackingChanged(oldValue, value);
                }
            }
        }

        [Browsable(false)]
        public bool IsMouseOver
        {
            get => 
                this._MouseOver;
            internal set => 
                this._MouseOver = value;
        }

        [Browsable(false)]
        public bool IsMouseDown
        {
            get => 
                this._MouseDown;
            internal set => 
                this._MouseDown = value;
        }

        [Description("Indicates the spacing between image and text."), DefaultValue(4), Category("Appearance")]
        public int ImageTextSpacing
        {
            get => 
                this._ImageTextSpacing;
            set
            {
                if (value != this._ImageTextSpacing)
                {
                    int oldValue = this._ImageTextSpacing;
                    this._ImageTextSpacing = value;
                    this.OnImageTextSpacingChanged(oldValue, value);
                }
            }
        }

        [Category("Appearance"), Browsable(true), Description("Gets or sets padding around content of the item."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public FastReport.DevComponents.DotNetBar.Padding Padding =>
            this._Padding;

        [TypeConverter(typeof(ArrayConverter)), Description("Indicates the array of colors that when set are used to draw the current progress, i.e. Value>Minimum"), DefaultValue((string) null), Category("Appearance")]
        public Color[] ProgressColors
        {
            get => 
                this._ProgressColors;
            set
            {
                if (this._ProgressColors != value)
                {
                    this._ProgressColors = value;
                    this.Refresh();
                }
            }
        }

        [TypeConverter(typeof(ArrayConverter)), DefaultValue((string) null), Description("Indicates the array of colors that when set are used to draw the background of the item."), Category("Appearance")]
        public Color[] BackColors
        {
            get => 
                this._BackColors;
            set
            {
                if (this._BackColors != value)
                {
                    this._BackColors = value;
                    this.Refresh();
                }
            }
        }

        [DefaultValue(0), Browsable(true), Category("Appearance"), Description("Indicates text alignment.")]
        public eButtonTextAlignment TextAlignment
        {
            get => 
                this._TextAlignment;
            set
            {
                this._TextAlignment = value;
                this.Refresh();
            }
        }

        [Category("Appearance"), DevCoBrowsable(true), Localizable(true), DefaultValue(""), Description("The text contained in the item."), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true)]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [Category("Columns"), Description("Indicates color of text.")]
        public Color TextColor
        {
            get => 
                this._TextColor;
            set
            {
                this._TextColor = value;
                this.Refresh();
            }
        }

        protected override bool IsMarkupSupported =>
            this._EnableMarkup;

        [DefaultValue(true), Description("Indicates whether text-markup support is enabled for items Text property."), Category("Appearance")]
        public bool EnableMarkup
        {
            get => 
                this._EnableMarkup;
            set
            {
                if (this._EnableMarkup != value)
                {
                    this._EnableMarkup = value;
                    this.NeedRecalcSize = true;
                    this.OnTextChanged();
                }
            }
        }
    }
}

