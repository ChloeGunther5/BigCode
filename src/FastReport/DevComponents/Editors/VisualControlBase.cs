namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.AdvTree.Interop;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class VisualControlBase : PopupItemControl, IInputButtonControl, ISupportInitialize
    {
        private VisualItem _RootVisual;
        private bool _FocusHighlightEnabled;
        private Color _LastBackColor = Color.Empty;
        private static Color _DefaultHighlightColor = Color.FromArgb(0xff, 0xff, 0x88);
        private Color _FocusHighlightColor = _DefaultHighlightColor;
        private bool _MouseOver;
        private EventHandler ButtonCustomClick;
        private EventHandler ButtonCustom2Click;
        private bool _RenderControlButtons = true;
        private bool _CallBasePaintBackground = true;
        private bool _InputMouseWheelEnabled = true;
        private bool _IsKeyboardFocusWithin;
        private eHorizontalAlignment _InputHorizontalAlignment;
        private Font _WatermarkFont;
        private Color _WatermarkColor = SystemColors.GrayText;
        private bool _WatermarkEnabled = true;
        private string _WatermarkText = "";
        private eTextAlignment _WatermarkAlignment;
        private InputButtonSettings _ButtonCustom;
        private InputButtonSettings _ButtonCustom2;
        private ElementStyle _BackgroundStyle = new ElementStyle();
        private int _PreferredHeight = -1;
        private int _AutoBorderSize;
        private eInputFieldNavigation _FieldNavigation = eInputFieldNavigation.All;
        private Color _DisabledBackColor = Color.Empty;
        private Color _DisabledForeColor = Color.Empty;
        private InputControlColors _Colors;
        private bool _Initializing;

        public event EventHandler ButtonCustom2Click
        {
            add
            {
                EventHandler objA = this.ButtonCustom2Click;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.ButtonCustom2Click, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler objA = this.ButtonCustom2Click;
                while (true)
                {
                    EventHandler comparand = objA;
                    EventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler>(ref this.ButtonCustom2Click, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler ButtonCustomClick
        {
            add
            {
                EventHandler buttonCustomClick = this.ButtonCustomClick;
                while (true)
                {
                    EventHandler comparand = buttonCustomClick;
                    EventHandler handler3 = comparand + value;
                    buttonCustomClick = Interlocked.CompareExchange<EventHandler>(ref this.ButtonCustomClick, handler3, comparand);
                    if (ReferenceEquals(buttonCustomClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler buttonCustomClick = this.ButtonCustomClick;
                while (true)
                {
                    EventHandler comparand = buttonCustomClick;
                    EventHandler handler3 = comparand - value;
                    buttonCustomClick = Interlocked.CompareExchange<EventHandler>(ref this.ButtonCustomClick, handler3, comparand);
                    if (ReferenceEquals(buttonCustomClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public VisualControlBase()
        {
            base.SetStyle(ControlStyles.UserPaint, true);
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.Opaque, true);
            base.SetStyle(ControlStyles.ResizeRedraw, true);
            base.SetStyle(SystemOptions.DoubleBufferFlag, true);
            base.SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            base.SetStyle(ControlStyles.Selectable, true);
            base.IsAccessible = true;
            this._Colors = new InputControlColors();
            this._Colors.ColorChanged += new EventHandler(this.ColorsColorChanged);
            this._ButtonCustom = new InputButtonSettings(this);
            this._ButtonCustom2 = new InputButtonSettings(this);
            this._RootVisual = this.CreateRootVisual();
            this._RootVisual.ArrangeInvalid += new EventHandler(this.VisualArrangeInvalid);
            this._RootVisual.RenderInvalid += new EventHandler(this.VisualRenderInvalid);
            this._RootVisual.ResetMouseHover += new EventHandler(this.VisualResetMouseHover);
            this._BackgroundStyle.Class = ElementStyleClassKeys.DateTimeInputBackgroundKey;
            this._BackgroundStyle.SetColorScheme(base.ColorScheme);
            this._BackgroundStyle.StyleChanged += new EventHandler(this.VisualPropertyChanged);
            this.ApplyFieldNavigation();
        }

        protected virtual void ApplyButtonSettings(InputButtonSettings buttonSettings, VisualButton button)
        {
            button.Text = buttonSettings.Text;
            button.Image = buttonSettings.Image;
            button.Alignment = FastReport.DevComponents.Editors.eItemAlignment.Right;
            button.ItemType = eSystemItemType.SystemButton;
            button.Enabled = buttonSettings.Enabled;
            button.Shortcut = buttonSettings.Shortcut;
            button.Tooltip = buttonSettings.Tooltip;
            button.Symbol = buttonSettings.Symbol;
            button.SymbolColor = buttonSettings.SymbolColor;
        }

        protected virtual void ApplyFieldNavigation()
        {
            if (this._RootVisual is VisualInputGroup)
            {
                VisualInputGroup group = this._RootVisual as VisualInputGroup;
                group.ArrowNavigationEnabled = (this._FieldNavigation & eInputFieldNavigation.Arrows) == eInputFieldNavigation.Arrows;
                group.TabNavigationEnabled = (this._FieldNavigation & eInputFieldNavigation.Tab) == eInputFieldNavigation.Tab;
                group.EnterNavigationEnabled = (this._FieldNavigation & eInputFieldNavigation.Enter) == eInputFieldNavigation.Enter;
            }
        }

        private void AutoAdjustHeight()
        {
            if (base.Height != this.PreferredHeight)
            {
                base.Height = this.PreferredHeight;
            }
        }

        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void BeginInit()
        {
            this._Initializing = true;
        }

        private void ColorsColorChanged(object sender, EventArgs e)
        {
            base.Invalidate();
        }

        protected virtual VisualItem CreateButton(InputButtonSettings buttonSettings)
        {
            VisualCustomButton button = new VisualCustomButton();
            this.ApplyButtonSettings(buttonSettings, button);
            return button;
        }

        private VisualItem[] CreateOrderedButtonList()
        {
            SortedList list = this.CreateSortedButtonList();
            VisualItem[] array = new VisualItem[list.Count];
            list.Values.CopyTo(array, 0);
            return array;
        }

        protected virtual PaintInfo CreatePaintInfo(PaintEventArgs e)
        {
            PaintInfo info = new PaintInfo {
                Graphics = e.Graphics,
                DefaultFont = this.Font,
                ForeColor = this.ForeColor
            };
            Point point = new Point();
            info.RenderOffset = point;
            info.WatermarkColor = this._WatermarkColor;
            info.WatermarkEnabled = this._WatermarkEnabled;
            info.WatermarkFont = this._WatermarkFont;
            info.AvailableSize = base.ClientRectangle.Size;
            info.ParentEnabled = base.Enabled;
            info.MouseOver = this._MouseOver || this.Focused;
            info.Colors = this._Colors;
            if (!this._DisabledForeColor.IsEmpty)
            {
                info.DisabledForeColor = this._DisabledForeColor;
            }
            return info;
        }

        protected override PopupItem CreatePopupItem() => 
            new ButtonItem();

        protected virtual VisualItem CreateRootVisual() => 
            null;

        protected virtual SortedList CreateSortedButtonList()
        {
            SortedList list = new SortedList(4);
            if (this._ButtonCustom.Visible)
            {
                VisualItem item = this.CreateButton(this._ButtonCustom);
                if (this._ButtonCustom.ItemReference != null)
                {
                    this._ButtonCustom.ItemReference.Click -= new EventHandler(this.CustomButtonClick);
                }
                this._ButtonCustom.ItemReference = item;
                item.Click += new EventHandler(this.CustomButtonClick);
                item.Enabled = this._ButtonCustom.Enabled;
                list.Add(this._ButtonCustom, item);
            }
            if (this._ButtonCustom2.Visible)
            {
                VisualItem item2 = this.CreateButton(this._ButtonCustom2);
                if (this._ButtonCustom.ItemReference != null)
                {
                    this._ButtonCustom.ItemReference.Click -= new EventHandler(this.CustomButton2Click);
                }
                this._ButtonCustom2.ItemReference = item2;
                item2.Click += new EventHandler(this.CustomButton2Click);
                item2.Enabled = this._ButtonCustom2.Enabled;
                list.Add(this._ButtonCustom2, item2);
            }
            return list;
        }

        private void CustomButton2Click(object sender, EventArgs e)
        {
            this.OnButtonCustom2Click(e);
        }

        private void CustomButtonClick(object sender, EventArgs e)
        {
            this.OnButtonCustomClick(e);
        }

        protected override void Dispose(bool disposing)
        {
            if (this._BackgroundStyle != null)
            {
                this._BackgroundStyle.StyleChanged -= new EventHandler(this.VisualPropertyChanged);
            }
            this._BackgroundStyle.Dispose();
            base.Dispose(disposing);
        }

        protected virtual void DrawWatermark(PaintInfo p, Rectangle r)
        {
            if (this.WatermarkText.Length != 0)
            {
                Font defaultFont = p.DefaultFont;
                if (this.WatermarkFont != null)
                {
                    defaultFont = this.WatermarkFont;
                }
                eTextFormat format = eTextFormat.Default;
                if (this._WatermarkAlignment == eTextAlignment.Center)
                {
                    format |= eTextFormat.HorizontalCenter;
                }
                else if (this._WatermarkAlignment == eTextAlignment.Right)
                {
                    format |= eTextFormat.Right;
                }
                TextDrawing.DrawString(p.Graphics, this.WatermarkText, defaultFont, this.WatermarkColor, r, format);
            }
        }

        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void EndInit()
        {
            this._Initializing = false;
        }

        void IInputButtonControl.InputButtonSettingsChanged(InputButtonSettings inputButtonSettings)
        {
            this.OnInputButtonSettingsChanged(inputButtonSettings);
        }

        private ElementStyle GetBackgroundStyle(out bool disposeStyle)
        {
            disposeStyle = false;
            this._BackgroundStyle.SetColorScheme(base.ColorScheme);
            return ElementStyleDisplay.GetElementStyle(this._BackgroundStyle, out disposeStyle);
        }

        protected virtual unsafe Rectangle GetFreeTextBounds(Size preferedSize, Rectangle clientRect)
        {
            Rectangle empty = Rectangle.Empty;
            if (this._RootVisual != null)
            {
                empty = clientRect;
                foreach (VisualItem item in (this._RootVisual as VisualGroup).Items)
                {
                    if (item.ItemType == eSystemItemType.SystemButton)
                    {
                        DisplayHelp.ExcludeEdgeRect(ref empty, item.RenderBounds);
                    }
                }
                if (empty.Width != clientRect.Width)
                {
                    empty.Inflate(-1, 0);
                }
                if ((preferedSize.Height > 0) && (preferedSize.Height < empty.Height))
                {
                    Rectangle* rectanglePtr1 = &empty;
                    rectanglePtr1.Y += (empty.Height - preferedSize.Height) / 2;
                    empty.Height = preferedSize.Height;
                }
            }
            return empty;
        }

        protected virtual Control GetFreeTextBox()
        {
            throw new Exception("The method or operation is not implemented.");
        }

        protected virtual int GetPreferredHeight()
        {
            if (this._PreferredHeight > -1)
            {
                return this._PreferredHeight;
            }
            bool disposeStyle = false;
            ElementStyle backgroundStyle = this.GetBackgroundStyle(out disposeStyle);
            int num = 0;
            num = ((this._AutoBorderSize != 0) || ((backgroundStyle.BorderTopWidth == 0) && (backgroundStyle.BorderBottomWidth == 0))) ? (this.Font.Height + ((this._AutoBorderSize != 0) ? this._AutoBorderSize : ((SystemInformation.BorderSize.Height * 4) + 3))) : ((this.Font.Height + ((backgroundStyle.BorderTopWidth * 2) + (backgroundStyle.BorderBottomWidth * 2))) + 3);
            this._PreferredHeight = num;
            if (disposeStyle)
            {
                backgroundStyle.Dispose();
            }
            return num;
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            Size size = new Size(0, this.GetPreferredHeight());
            if (!this._RootVisual.IsLayoutValid)
            {
                this.PerformRootVisualLayout();
            }
            size.Width = this._RootVisual.CalculatedSize.Width + 4;
            return size;
        }

        protected virtual void HideFreeTextBoxEntry()
        {
        }

        internal void InternalPaint(PaintEventArgs e)
        {
            this.OnPaint(e);
        }

        protected override bool IsInputChar(char charCode) => 
            true;

        protected virtual bool IsNull(object value) => 
            (value == null) || (value is DBNull);

        protected virtual void OnButtonCustom2Click(EventArgs e)
        {
            if (this.ButtonCustom2Click != null)
            {
                this.ButtonCustom2Click(this, e);
            }
        }

        protected virtual void OnButtonCustomClick(EventArgs e)
        {
            if (this.ButtonCustomClick != null)
            {
                this.ButtonCustomClick(this, e);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            this._RootVisual.ProcessClick();
            base.OnClick(e);
        }

        protected override void OnEnter(EventArgs e)
        {
            this.IsKeyboardFocusWithin = true;
            base.OnEnter(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            this._PreferredHeight = -1;
            base.Height = this.PreferredHeight;
            base.OnFontChanged(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            this._RootVisual.ProcessGotFocus();
            base.OnGotFocus(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            this.AutoAdjustHeight();
            base.OnHandleCreated(e);
        }

        protected virtual void OnInputButtonSettingsChanged(InputButtonSettings inputButtonSettings)
        {
            this.RecreateButtons();
        }

        protected virtual void OnInputHorizontalAlignmentChanged(eHorizontalAlignment oldValue, eHorizontalAlignment newValue)
        {
        }

        protected virtual void OnIsKeyboardFocusWithinChanged()
        {
            if (this.SupportsFreeTextEntry && !this.IsKeyboardFocusWithin)
            {
                this._RootVisual.ProcessLostFocus();
            }
            if (this.FocusHighlightEnabled)
            {
                base.Invalidate();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!e.Handled)
            {
                this._RootVisual.ProcessKeyDown(e);
            }
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);
            if (!e.Handled)
            {
                this._RootVisual.ProcessKeyPress(e);
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (!e.Handled)
            {
                this._RootVisual.ProcessKeyUp(e);
            }
        }

        protected override void OnLeave(EventArgs e)
        {
            this.IsKeyboardFocusWithin = false;
            base.OnLeave(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            this._RootVisual.ProcessLostFocus();
            base.OnLostFocus(e);
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            this._RootVisual.ProcessMouseClick(e);
            base.OnMouseClick(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (!this.Focused)
            {
                if (base.Parent is MenuPanel)
                {
                    base.Focus();
                }
                else
                {
                    base.Select();
                }
            }
            this._RootVisual.ProcessMouseDown(e);
            base.OnMouseDown(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            this._MouseOver = true;
            base.Invalidate();
            base.OnMouseEnter(e);
        }

        protected override void OnMouseHover(EventArgs e)
        {
            this._RootVisual.ProcessMouseHover(e);
            base.OnMouseHover(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            this._MouseOver = false;
            this._RootVisual.ProcessMouseLeave();
            base.Invalidate();
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            this._RootVisual.ProcessMouseMove(e);
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            this._RootVisual.ProcessMouseUp(e);
            base.OnMouseUp(e);
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (this._InputMouseWheelEnabled)
            {
                this._RootVisual.ProcessMouseWheel(e);
            }
            base.OnMouseWheel(e);
        }

        protected override unsafe void OnPaint(PaintEventArgs e)
        {
            Rectangle clientRectangle = base.ClientRectangle;
            PaintInfo pi = this.CreatePaintInfo(e);
            bool enabled = base.Enabled;
            if (enabled)
            {
                if (this.BackColor != Color.Transparent)
                {
                    e.Graphics.FillRectangle(SystemBrushes.Window, clientRectangle);
                }
                else if ((this.BackColor == Color.Transparent) && this._CallBasePaintBackground)
                {
                    base.OnPaintBackground(e);
                }
            }
            else
            {
                Color control = this._DisabledBackColor;
                if (control.IsEmpty)
                {
                    control = SystemColors.Control;
                }
                using (SolidBrush brush = new SolidBrush(control))
                {
                    e.Graphics.FillRectangle(brush, clientRectangle);
                }
            }
            bool disposeStyle = false;
            ElementStyle backgroundStyle = this.GetBackgroundStyle(out disposeStyle);
            if (backgroundStyle.Custom)
            {
                ElementStyleDisplayInfo info2 = new ElementStyleDisplayInfo(backgroundStyle, e.Graphics, clientRectangle);
                if (!enabled)
                {
                    ElementStyleDisplay.PaintBorder(info2);
                }
                else
                {
                    ElementStyleDisplay.Paint(info2);
                }
                Rectangle* rectanglePtr1 = &clientRectangle;
                rectanglePtr1.X += ElementStyleLayout.LeftWhiteSpace(backgroundStyle);
                Rectangle* rectanglePtr2 = &clientRectangle;
                rectanglePtr2.Y += ElementStyleLayout.TopWhiteSpace(backgroundStyle);
                Rectangle* rectanglePtr3 = &clientRectangle;
                rectanglePtr3.Width -= ElementStyleLayout.HorizontalStyleWhiteSpace(backgroundStyle);
                Rectangle* rectanglePtr4 = &clientRectangle;
                rectanglePtr4.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(backgroundStyle);
                pi.RenderOffset = clientRectangle.Location;
                pi.AvailableSize = clientRectangle.Size;
            }
            if (this._FocusHighlightEnabled && (this.Focused && !this._FocusHighlightColor.IsEmpty))
            {
                using (SolidBrush brush2 = new SolidBrush(this._FocusHighlightColor))
                {
                    e.Graphics.FillRectangle(brush2, clientRectangle);
                }
            }
            if (!this._RootVisual.IsLayoutValid)
            {
                if (this._RootVisual is VisualGroup)
                {
                    ((VisualGroup) this._RootVisual).HorizontalItemAlignment = this._InputHorizontalAlignment;
                }
                this._RootVisual.PerformLayout(pi);
            }
            if (this.SupportsFreeTextEntry)
            {
                if (!this.IsFreeTextEntryVisible)
                {
                    this.HideFreeTextBoxEntry();
                }
                else
                {
                    Control freeTextBox = this.GetFreeTextBox();
                    Rectangle freeTextBounds = this.GetFreeTextBounds(freeTextBox.PreferredSize, clientRectangle);
                    if (freeTextBox.Bounds != freeTextBounds)
                    {
                        freeTextBox.Bounds = freeTextBounds;
                    }
                    pi.RenderSystemItemsOnly = true;
                }
            }
            pi.RenderOffset = (this._InputHorizontalAlignment == eHorizontalAlignment.Left) ? new Point(0, (clientRectangle.Height - this._RootVisual.Size.Height) / 2) : ((this._InputHorizontalAlignment != eHorizontalAlignment.Right) ? new Point((clientRectangle.Width - this._RootVisual.Size.Width) / 2, (clientRectangle.Height - this._RootVisual.Size.Height) / 2) : new Point(clientRectangle.Width - this._RootVisual.Size.Width, (clientRectangle.Height - this._RootVisual.Size.Height) / 2));
            if (!this.WatermarkEnabled || ((this.WatermarkText.Length <= 0) || !this.IsWatermarkRendered))
            {
                this._RootVisual.ProcessPaint(pi);
            }
            else
            {
                Rectangle r = clientRectangle;
                r.Inflate(-1, -1);
                this.DrawWatermark(pi, r);
            }
            base.OnPaint(e);
            if (disposeStyle)
            {
                backgroundStyle.Dispose();
            }
        }

        private void OnRenderControlButtonsChanged()
        {
            if (this._RootVisual is VisualGroup)
            {
                VisualGroup group = (VisualGroup) this._RootVisual;
                VisualItem[] array = new VisualItem[group.Items.Count];
                group.Items.CopyTo(array);
                foreach (VisualItem item in array)
                {
                    if ((item.ItemType == eSystemItemType.SystemButton) || ((item is VisualUpDownButton) || (item is LockUpdateCheckBox)))
                    {
                        item.IsRendered = this._RenderControlButtons;
                    }
                }
            }
            base.Invalidate();
        }

        protected override void OnResize(EventArgs e)
        {
            this.AutoAdjustHeight();
            this._RootVisual.InvalidateArrange();
            base.OnResize(e);
        }

        protected virtual void OnVisualPropertyChanged()
        {
            this._RootVisual.InvalidateArrange();
            base.Invalidate();
        }

        public override void PerformClick()
        {
        }

        private unsafe void PerformRootVisualLayout()
        {
            MethodInvoker method = null;
            if (base.InvokeRequired)
            {
                if (method == null)
                {
                    method = () => this.PerformRootVisualLayout();
                }
                this.BeginInvoke(method);
            }
            else
            {
                using (Graphics graphics = base.CreateGraphics())
                {
                    PaintEventArgs e = new PaintEventArgs(graphics, Rectangle.Empty);
                    PaintInfo pi = this.CreatePaintInfo(e);
                    Rectangle clientRectangle = base.ClientRectangle;
                    bool disposeStyle = false;
                    ElementStyle backgroundStyle = this.GetBackgroundStyle(out disposeStyle);
                    if (backgroundStyle.Custom)
                    {
                        ElementStyleDisplayInfo info1 = new ElementStyleDisplayInfo(backgroundStyle, e.Graphics, clientRectangle);
                        Rectangle* rectanglePtr1 = &clientRectangle;
                        rectanglePtr1.X += ElementStyleLayout.LeftWhiteSpace(backgroundStyle);
                        Rectangle* rectanglePtr2 = &clientRectangle;
                        rectanglePtr2.Y += ElementStyleLayout.TopWhiteSpace(backgroundStyle);
                        Rectangle* rectanglePtr3 = &clientRectangle;
                        rectanglePtr3.Width -= ElementStyleLayout.HorizontalStyleWhiteSpace(backgroundStyle);
                        Rectangle* rectanglePtr4 = &clientRectangle;
                        rectanglePtr4.Height -= ElementStyleLayout.VerticalStyleWhiteSpace(backgroundStyle);
                        pi.RenderOffset = clientRectangle.Location;
                        pi.AvailableSize = clientRectangle.Size;
                    }
                    this._RootVisual.PerformLayout(pi);
                    e.Dispose();
                    if (disposeStyle)
                    {
                        backgroundStyle.Dispose();
                    }
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) => 
            (this.IsFreeTextEntryVisible || !this._RootVisual.ProcessCmdKey(ref msg, keyData)) ? base.ProcessCmdKey(ref msg, keyData) : true;

        protected override bool ProcessDialogKey(Keys keyData) => 
            ((!this.SupportsFreeTextEntry || (((keyData & (Keys.Alt | Keys.Control)) != Keys.None) || (((keyData & Keys.Shift) != Keys.Shift) || !this.IsFreeTextEntryVisible))) || (((keyData & Keys.KeyCode) != Keys.Tab) || !this.ProcessTabKey(false))) ? base.ProcessDialogKey(keyData) : true;

        protected virtual bool ProcessTabKey(bool forward) => 
            base.Parent.SelectNextControl(this, forward, true, false, false);

        protected override void RecalcSize()
        {
        }

        protected virtual void RecreateButtons()
        {
            VisualItem[] items = this.CreateOrderedButtonList();
            if (this._RootVisual is VisualGroup)
            {
                VisualGroup group = this._RootVisual as VisualGroup;
                VisualItem[] array = new VisualItem[group.Items.Count];
                group.Items.CopyTo(array);
                VisualItem[] itemArray3 = array;
                int index = 0;
                while (true)
                {
                    if (index >= itemArray3.Length)
                    {
                        group.Items.AddRange(items);
                        break;
                    }
                    VisualItem item = itemArray3[index];
                    if (item.ItemType == eSystemItemType.SystemButton)
                    {
                        group.Items.Remove(item);
                        if (ReferenceEquals(item, this._ButtonCustom.ItemReference))
                        {
                            item.Click -= new EventHandler(this.CustomButtonClick);
                        }
                        else if (ReferenceEquals(item, this._ButtonCustom2.ItemReference))
                        {
                            item.Click -= new EventHandler(this.CustomButton2Click);
                        }
                        item.IsRendered = this._RenderControlButtons;
                    }
                    index++;
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle()
        {
            this._BackgroundStyle.StyleChanged -= new EventHandler(this.VisualPropertyChanged);
            this._BackgroundStyle = new ElementStyle();
            this._BackgroundStyle.StyleChanged += new EventHandler(this.VisualPropertyChanged);
            base.Invalidate();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDisabledBackColor()
        {
            this.DisabledBackColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetDisabledForeColor()
        {
            this.DisabledForeColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetFocusHighlightColor()
        {
            this.FocusHighlightColor = _DefaultHighlightColor;
        }

        public void ResetInputPosition()
        {
            if (this._RootVisual is VisualInputBase)
            {
                ((VisualInputBase) this._RootVisual).ResetInputPosition();
            }
            else if (this._RootVisual is VisualInputGroup)
            {
                ((VisualInputGroup) this._RootVisual).ResetInputPosition();
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor()
        {
            this.WatermarkColor = SystemColors.GrayText;
        }

        public bool SelectNextInputField()
        {
            VisualInputGroup group = this._RootVisual as VisualInputGroup;
            return ((group != null) && group.SelectNextInput());
        }

        public bool SelectPreviousInputField()
        {
            VisualInputGroup group = this._RootVisual as VisualInputGroup;
            return ((group != null) && group.SelectPreviousInput());
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDisabledBackColor() => 
            !this._DisabledBackColor.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeDisabledForeColor() => 
            !this._DisabledForeColor.IsEmpty;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFocusHighlightColor() => 
            !this._FocusHighlightColor.Equals(_DefaultHighlightColor);

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor() => 
            this._WatermarkColor != SystemColors.GrayText;

        private void VisualArrangeInvalid(object sender, EventArgs e)
        {
            base.Invalidate();
        }

        private void VisualPropertyChanged(object sender, EventArgs e)
        {
            this.OnVisualPropertyChanged();
        }

        private void VisualRenderInvalid(object sender, EventArgs e)
        {
            base.Invalidate();
        }

        private void VisualResetMouseHover(object sender, EventArgs e)
        {
            FastReport.DevComponents.AdvTree.Interop.WinApi.ResetHover(this);
        }

        internal bool RenderControlButtons
        {
            get => 
                this._RenderControlButtons;
            set
            {
                this._RenderControlButtons = value;
                this.OnRenderControlButtonsChanged();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        internal bool CallBasePaintBackground
        {
            get => 
                this._CallBasePaintBackground;
            set => 
                this._CallBasePaintBackground = value;
        }

        protected virtual bool IsWatermarkRendered =>
            false;

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether mouse wheel affects the input control.")]
        public bool InputMouseWheelEnabled
        {
            get => 
                this._InputMouseWheelEnabled;
            set => 
                this._InputMouseWheelEnabled = value;
        }

        [Browsable(false)]
        public bool IsKeyboardFocusWithin
        {
            get => 
                this._IsKeyboardFocusWithin;
            internal set
            {
                this._IsKeyboardFocusWithin = value;
                this.OnIsKeyboardFocusWithinChanged();
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual VisualItem RootVisualItem =>
            this._RootVisual;

        [Browsable(true), Description("Indicates alignment of input fields inside of the control."), DefaultValue(0), Category("Appearance")]
        public virtual eHorizontalAlignment InputHorizontalAlignment
        {
            get => 
                this._InputHorizontalAlignment;
            set
            {
                if (this._InputHorizontalAlignment != value)
                {
                    eHorizontalAlignment oldValue = this._InputHorizontalAlignment;
                    this._InputHorizontalAlignment = value;
                    this._RootVisual.InvalidateArrange();
                    this.OnInputHorizontalAlignmentChanged(oldValue, value);
                    base.Invalidate();
                }
            }
        }

        [Description("Indicates watermark font."), Browsable(true), Category("Appearance"), DefaultValue((string) null)]
        public virtual Font WatermarkFont
        {
            get => 
                this._WatermarkFont;
            set
            {
                this._WatermarkFont = value;
                base.Invalidate();
            }
        }

        [Browsable(true), Category("Appearance"), Description("Indicates watermark text color.")]
        public virtual Color WatermarkColor
        {
            get => 
                this._WatermarkColor;
            set
            {
                this._WatermarkColor = value;
                base.Invalidate();
            }
        }

        [DefaultValue(true), Description("Indicates whether watermark text is displayed if set for the input items.")]
        public virtual bool WatermarkEnabled
        {
            get => 
                this._WatermarkEnabled;
            set
            {
                this._WatermarkEnabled = value;
                base.Invalidate();
            }
        }

        [Localizable(true), DefaultValue(""), Description("Indicates watermark text displayed on the input control when control is empty."), Category("Watermark")]
        public string WatermarkText
        {
            get => 
                this._WatermarkText;
            set
            {
                if (value != null)
                {
                    this._WatermarkText = value;
                    base.Invalidate();
                }
            }
        }

        [Browsable(true), DefaultValue(0), Description("Indicates watermark text alignment."), Category("Watermark")]
        public eTextAlignment WatermarkAlignment
        {
            get => 
                this._WatermarkAlignment;
            set
            {
                if (this._WatermarkAlignment != value)
                {
                    this._WatermarkAlignment = value;
                    base.Invalidate();
                }
            }
        }

        [DefaultValue(false), Description("Indicates whether FocusHighlightColor is used as background color to highlight text box when it has input focus."), Browsable(true), Category("Appearance")]
        public virtual bool FocusHighlightEnabled
        {
            get => 
                this._FocusHighlightEnabled;
            set
            {
                if (this._FocusHighlightEnabled != value)
                {
                    this._FocusHighlightEnabled = value;
                    if (this.Focused)
                    {
                        base.Invalidate();
                    }
                }
            }
        }

        [Browsable(true), Description("Indicates color used as background color to highlight text box when it has input focus and focus highlight is enabled."), Category("Appearance")]
        public virtual Color FocusHighlightColor
        {
            get => 
                this._FocusHighlightColor;
            set
            {
                if (this._FocusHighlightColor != value)
                {
                    this._FocusHighlightColor = value;
                    if (this.Focused)
                    {
                        base.Invalidate();
                    }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom =>
            this._ButtonCustom;

        [Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom2 =>
            this._ButtonCustom2;

        [Description("Gets or sets control background style."), Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackgroundStyle =>
            this._BackgroundStyle;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override string Text
        {
            get => 
                base.Text;
            set => 
                base.Text = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int PreferredHeight =>
            this.GetPreferredHeight();

        internal int AutoBorderSize
        {
            get => 
                this._AutoBorderSize;
            set
            {
                this._AutoBorderSize = value;
                this._PreferredHeight = -1;
            }
        }

        protected override Size DefaultSize =>
            new Size(80, this.GetPreferredHeight());

        [Description("Indicates keys used to navigate between the input fields provided by this control"), DefaultValue(7)]
        public eInputFieldNavigation FieldNavigation
        {
            get => 
                this._FieldNavigation;
            set
            {
                if (this._FieldNavigation != value)
                {
                    this._FieldNavigation = value;
                    this.ApplyFieldNavigation();
                }
            }
        }

        [Category("Appearance"), Description("Indicates control background color when control is disabled")]
        public Color DisabledBackColor
        {
            get => 
                this._DisabledBackColor;
            set
            {
                if (this._DisabledBackColor != value)
                {
                    this._DisabledBackColor = value;
                    if (!base.Enabled)
                    {
                        base.Invalidate();
                    }
                }
            }
        }

        [Description("Indicates control background color when control is disabled"), Category("Appearance")]
        public Color DisabledForeColor
        {
            get => 
                this._DisabledForeColor;
            set
            {
                if (this._DisabledForeColor != value)
                {
                    this._DisabledForeColor = value;
                    if (!base.Enabled)
                    {
                        base.Invalidate();
                    }
                }
            }
        }

        [Category("Colors"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("System colors used by the control.")]
        public InputControlColors Colors =>
            this._Colors;

        protected virtual bool SupportsFreeTextEntry =>
            false;

        protected virtual bool IsFreeTextEntryVisible =>
            false;

        [Browsable(false)]
        public override Color BackColor
        {
            get => 
                base.BackColor;
            set => 
                base.BackColor = value;
        }

        [Browsable(false)]
        public override Image BackgroundImage
        {
            get => 
                base.BackgroundImage;
            set => 
                base.BackgroundImage = value;
        }

        [Browsable(false)]
        public override ImageLayout BackgroundImageLayout
        {
            get => 
                base.BackgroundImageLayout;
            set => 
                base.BackgroundImageLayout = value;
        }

        [Browsable(false)]
        public override bool DisabledImagesGrayScale
        {
            get => 
                base.DisabledImagesGrayScale;
            set => 
                base.DisabledImagesGrayScale = value;
        }

        [Browsable(false)]
        public System.Windows.Forms.Padding Padding
        {
            get => 
                base.Padding;
            set => 
                base.Padding = value;
        }

        [Browsable(false)]
        public override eDotNetBarStyle Style
        {
            get => 
                base.Style;
            set => 
                base.Style = value;
        }

        [Browsable(false)]
        public override bool ThemeAware
        {
            get => 
                base.ThemeAware;
            set => 
                base.ThemeAware = value;
        }

        protected virtual bool IsInitializing =>
            this._Initializing;
    }
}

