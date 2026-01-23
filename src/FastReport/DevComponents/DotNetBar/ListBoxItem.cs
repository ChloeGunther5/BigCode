namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class ListBoxItem : BaseItem
    {
        private const int DefaultPadding = 2;
        internal const int ImageTextSpacing = 4;
        internal const int CheckBoxTextSpacing = 6;
        private System.Windows.Forms.CheckState _CheckState;
        private bool _HotTracking;
        private Size _CheckBoxSize = new Size(13, 13);
        private FastReport.DevComponents.DotNetBar.Padding _Padding = new FastReport.DevComponents.DotNetBar.Padding(2);
        private Rectangle _CheckBoxBounds = Rectangle.Empty;
        private Size _ActualSymbolSize = Size.Empty;
        private bool _MouseOver;
        private eMouseState _CheckBoxMouseState;
        private System.Drawing.Image _Image;
        private bool _IsSelected;
        private Color _SymbolColor = Color.Empty;
        private string _Symbol = "";
        private float _SymbolSize = 13f;
        private Color[] _BackColors;
        private Color _TextColor = Color.Empty;
        private eButtonTextAlignment _TextAlignment;
        private bool _EnableMarkup = true;

        public override BaseItem Copy()
        {
            ListBoxItem objCopy = new ListBoxItem();
            this.CopyToItem(objCopy);
            return objCopy;
        }

        protected override void CopyToItem(BaseItem copy)
        {
            base.CopyToItem(copy);
            (copy as ListBoxItem).IsSelected = this._IsSelected;
        }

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

        internal void InternalCopyToItem(ListBoxItem copy)
        {
            this.CopyToItem(copy);
        }

        public override void InternalMouseDown(MouseEventArgs objArg)
        {
            if ((objArg.Button == MouseButtons.Left) && (!this._CheckBoxBounds.IsEmpty && this._CheckBoxBounds.Contains(objArg.Location)))
            {
                this.CheckBoxMouseState = eMouseState.Down;
            }
            base.InternalMouseDown(objArg);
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
                this.CheckBoxMouseState = eMouseState.None;
                if (base.GetEnabled() && this._HotTracking)
                {
                    this.Refresh();
                }
            }
        }

        public override void InternalMouseMove(MouseEventArgs objArg)
        {
            this.CheckBoxMouseState = !this._CheckBoxBounds.Contains(objArg.Location) ? eMouseState.None : eMouseState.Hot;
            base.InternalMouseMove(objArg);
        }

        public override void InternalMouseUp(MouseEventArgs objArg)
        {
            if ((objArg.Button == MouseButtons.Left) && (!this._CheckBoxBounds.IsEmpty && this._CheckBoxBounds.Contains(objArg.Location)))
            {
                this.CheckState = (this.CheckState == System.Windows.Forms.CheckState.Checked) ? System.Windows.Forms.CheckState.Unchecked : System.Windows.Forms.CheckState.Checked;
                this.CheckBoxMouseState = eMouseState.Hot;
            }
            else if ((objArg.Button == MouseButtons.Left) && this.Bounds.Contains(objArg.Location))
            {
                ListBoxAdv containerControl = this.ContainerControl as ListBoxAdv;
                if (containerControl == null)
                {
                    this.SetIsSelected(true, eEventSource.Mouse);
                }
                else if (containerControl.SelectionMode != eSelectionMode.None)
                {
                    if (containerControl.SelectionMode == eSelectionMode.MultiSimple)
                    {
                        this.SetIsSelected(!this.IsSelected, eEventSource.Mouse);
                    }
                    else if (containerControl.SelectionMode != eSelectionMode.MultiExtended)
                    {
                        if (!this.IsSelected)
                        {
                            this.SetIsSelected(true, eEventSource.Mouse);
                        }
                    }
                    else if ((Control.ModifierKeys & Keys.Control) == Keys.Control)
                    {
                        this.SetIsSelected(!this.IsSelected, eEventSource.Mouse);
                    }
                    else if ((Control.ModifierKeys & Keys.Shift) != Keys.Shift)
                    {
                        containerControl.ClearSelectedItems(eEventSource.Mouse);
                        this.SetIsSelected(true, eEventSource.Mouse);
                    }
                    else
                    {
                        BaseItem baseItemContainer = containerControl.GetBaseItemContainer();
                        int index = baseItemContainer.SubItems.IndexOf(this);
                        int num2 = -1;
                        int num3 = -1;
                        int num4 = 0;
                        while (true)
                        {
                            if (num4 >= containerControl.SelectedItems.Count)
                            {
                                if ((num2 < 0) || (num3 < 0))
                                {
                                    this.SetIsSelected(true, eEventSource.Mouse);
                                }
                                else if (index < num3)
                                {
                                    for (int i = num3; i >= index; i--)
                                    {
                                        ListBoxItem item2 = baseItemContainer.SubItems[i] as ListBoxItem;
                                        if (item2 != null)
                                        {
                                            item2.SetIsSelected(true, eEventSource.Mouse);
                                        }
                                    }
                                }
                                else if (index > num2)
                                {
                                    for (int i = num2; i <= index; i++)
                                    {
                                        ListBoxItem item3 = baseItemContainer.SubItems[i] as ListBoxItem;
                                        if (item3 != null)
                                        {
                                            item3.SetIsSelected(true, eEventSource.Mouse);
                                        }
                                    }
                                }
                                break;
                            }
                            int num5 = baseItemContainer.SubItems.IndexOf(containerControl.SelectedItems[num4]);
                            if ((num5 > num2) || (num2 < 0))
                            {
                                num2 = num5;
                            }
                            if ((num5 < num3) || (num3 < 0))
                            {
                                num3 = num5;
                            }
                            num4++;
                        }
                    }
                }
            }
            base.InternalMouseUp(objArg);
        }

        protected virtual void OnCheckStateChanged(System.Windows.Forms.CheckState oldValue, System.Windows.Forms.CheckState newValue)
        {
            ListBoxAdv containerControl = this.ContainerControl as ListBoxAdv;
            if (containerControl != null)
            {
                ListBoxAdvItemCheckEventArgs e = new ListBoxAdvItemCheckEventArgs(this, newValue);
                containerControl.ListItemCheckStateChanged(e);
                if (e.Cancel)
                {
                    this._CheckState = oldValue;
                }
            }
            this.Refresh();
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

        protected virtual void OnIsSelectedChanged(bool oldValue, bool newValue)
        {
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

        public override void Paint(ItemPaintArgs p)
        {
            BaseRenderer renderer = p.Renderer;
            if (renderer != null)
            {
                ListBoxItemRendererEventArgs e = new ListBoxItemRendererEventArgs(this, p.Graphics) {
                    ItemPaintArgs = p
                };
                renderer.DrawListBoxItem(e);
            }
            else
            {
                ListBoxItemPainter painter = PainterFactory.CreateListBoxItemPainter(this);
                if (painter != null)
                {
                    ListBoxItemRendererEventArgs e = new ListBoxItemRendererEventArgs(this, p.Graphics) {
                        ItemPaintArgs = p
                    };
                    painter.Paint(e);
                }
            }
            if (this.DesignMode && this.Focused)
            {
                Rectangle rect = base.m_Rect;
                rect.Inflate(-1, -1);
                DesignTime.DrawDesignTimeSelection(p.Graphics, rect, p.Colors.ItemDesignTimeBorder);
            }
            else if (this.Focused)
            {
                Rectangle rect = base.m_Rect;
                rect.Inflate(-1, -1);
                Color control = SystemColors.Control;
                if (renderer is Office2007Renderer)
                {
                    control = ((Office2007Renderer) renderer).ColorTable.ListBoxItem.Default.TextColor;
                }
                using (Pen pen = new Pen(control, 1f))
                {
                    pen.DashStyle = DashStyle.Dot;
                    SmoothingMode smoothingMode = p.Graphics.SmoothingMode;
                    p.Graphics.SmoothingMode = SmoothingMode.None;
                    p.Graphics.DrawRectangle(pen, rect);
                    p.Graphics.SmoothingMode = smoothingMode;
                }
            }
            base.DrawInsertMarker(p.Graphics);
        }

        public override unsafe void RecalcSize()
        {
            ListBoxAdv containerControl = this.ContainerControl as ListBoxAdv;
            if ((containerControl != null) && (!containerControl.Disposing && !containerControl.IsDisposed))
            {
                bool checkBoxesVisible = containerControl.CheckBoxesVisible;
                int itemHeight = containerControl.ItemHeight;
                Size empty = Size.Empty;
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
                                sizePtr2.Width += 4;
                            }
                        }
                        Size* sizePtr3 = &empty;
                        sizePtr3.Width += this._Padding.Horizontal;
                        Size* sizePtr4 = &empty;
                        sizePtr4.Height += this._Padding.Vertical;
                        base.RecalcSize();
                    }
                    finally
                    {
                        g.Dispose();
                    }
                    if (checkBoxesVisible)
                    {
                        Size* sizePtr5 = &empty;
                        sizePtr5.Width += this._CheckBoxSize.Width + 6;
                        empty.Height = Math.Max(this._CheckBoxSize.Height, empty.Height);
                    }
                    if (itemHeight > 0)
                    {
                        empty.Height = itemHeight;
                    }
                    this._CheckBoxBounds = Rectangle.Empty;
                    base.m_Rect.Size = empty;
                    base.RecalcSize();
                }
            }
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

        public void SetIsSelected(bool isSelected, eEventSource source)
        {
            bool oldValue = this._IsSelected;
            ListBoxAdv containerControl = this.ContainerControl as ListBoxAdv;
            this._IsSelected = isSelected;
            if (containerControl != null)
            {
                containerControl.OnListBoxItemSelectedChanged(this, source);
            }
            this.OnIsSelectedChanged(oldValue, isSelected);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSymbolColor() => 
            !this._SymbolColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor() => 
            !this._TextColor.IsEmpty;

        internal Rectangle CheckBoxBounds
        {
            get => 
                this._CheckBoxBounds;
            set => 
                this._CheckBoxBounds = value;
        }

        internal Size ActualSymbolSize =>
            this._ActualSymbolSize;

        [Browsable(false)]
        public bool IsMouseOver
        {
            get => 
                this._MouseOver;
            internal set => 
                this._MouseOver = value;
        }

        internal Size CheckBoxSize =>
            this._CheckBoxSize;

        [Browsable(false)]
        public eMouseState CheckBoxMouseState
        {
            get => 
                this._CheckBoxMouseState;
            internal set
            {
                if (this._CheckBoxMouseState != value)
                {
                    this._CheckBoxMouseState = value;
                    this.Refresh();
                }
            }
        }

        [Description("Indicates check-box state if visible."), DefaultValue(0), Category("Appearance")]
        public System.Windows.Forms.CheckState CheckState
        {
            get => 
                this._CheckState;
            set
            {
                if (value != this._CheckState)
                {
                    System.Windows.Forms.CheckState oldValue = this._CheckState;
                    this._CheckState = value;
                    this.OnCheckStateChanged(oldValue, value);
                }
            }
        }

        [DefaultValue(false), Browsable(false)]
        public bool IsSelected
        {
            get => 
                this._IsSelected;
            set
            {
                if (value != this._IsSelected)
                {
                    this.SetIsSelected(value, eEventSource.Code);
                }
            }
        }

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether item changes its background colors when mouse is over the item")]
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

        [DefaultValue((string) null), Category("Appearance"), Description("Specifies image displayed on the item.")]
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

        [Description("Indicates color of the Symbol."), Category("Appearance")]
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

        [Editor("FastReport.DevComponents.DotNetBar.Design.SymbolTypeEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates the symbol displayed on face of the button instead of the image. Setting the symbol overrides the image setting."), DefaultValue(""), Category("Appearance")]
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

        [Category("Appearance"), DefaultValue((float) 13f), Description("Indicates the size of the symbol in points.")]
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

        [DefaultValue((string) null), Description("Indicates the array of colors that when set are used to draw the background of the item."), TypeConverter(typeof(ArrayConverter)), Category("Appearance")]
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

        [Description("Indicates color of text."), Category("Columns")]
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

        [Description("The text contained in the item."), DefaultValue(""), Browsable(true), DevCoBrowsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Category("Appearance"), Localizable(true)]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [Browsable(true), DefaultValue(0), Category("Appearance"), Description("Indicates text alignment.")]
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

        protected override bool IsMarkupSupported =>
            this._EnableMarkup;

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether text-markup support is enabled for items Text property.")]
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

