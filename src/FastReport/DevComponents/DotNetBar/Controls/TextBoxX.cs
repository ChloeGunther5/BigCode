namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.AdvTree.Interop;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using FastReport.DevComponents.Editors;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Reflection;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [Designer("FastReport.DevComponents.DotNetBar.Design.TextBoxXDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxBitmap(typeof(TextBoxX), "Controls.TextBoxX.ico"), ToolboxItem(true)]
    public class TextBoxX : TextBox, INonClientControl, IInputButtonControl
    {
        private NonClientPaintHandler m_NCPainter;
        private string m_WatermarkText;
        private bool m_Focused;
        private Font m_WatermarkFont;
        private Color m_WatermarkColor;
        private ElementStyle m_BorderStyle;
        private IntPtr m_LastFocusWindow;
        private string m_OriginalText;
        private bool m_IsTextBoxItem;
        private Color m_FocusHighlightColor;
        private bool m_FocusHighlightEnabled;
        private Color m_LastBackColor;
        private EventHandler ButtonCustomClick;
        private EventHandler ButtonCustom2Click;
        private bool m_IgnoreFocus;
        private bool _MouseOverButtons;
        private bool _AutoSelectAll;
        private bool _PreventEnterBeep;
        private KeyEventHandler CommandKeyDown;
        private BodyElement m_TextMarkup;
        private BaseRenderer m_DefaultRenderer;
        private BaseRenderer m_Renderer;
        private eRenderMode m_RenderMode;
        private bool _WatermarkEnabled;
        private Image _WatermarkImage;
        private ContentAlignment _WatermarkImageAlignment;
        private eWatermarkBehavior _WatermarkBehavior;
        private InputButtonSettings _ButtonCustom;
        private InputButtonSettings _ButtonCustom2;
        private VisualGroup _ButtonGroup;
        private bool _MouseOver;
        private Cursor _ControlCursor;
        private bool _InternalCursorChange;
        private ColorScheme m_ColorScheme;
        private Color _DisabledBackColor;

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

        [Description("Occurs during preprocessing to handle command keys. Command keys are keys that always take precedence over regular input keys. Examples of command keys include accelerators and menu shortcuts. Set Handled=true to indicate that you handled the key and that it should not be passed for further processing.")]
        public event KeyEventHandler CommandKeyDown
        {
            add
            {
                KeyEventHandler commandKeyDown = this.CommandKeyDown;
                while (true)
                {
                    KeyEventHandler comparand = commandKeyDown;
                    KeyEventHandler handler3 = comparand + value;
                    commandKeyDown = Interlocked.CompareExchange<KeyEventHandler>(ref this.CommandKeyDown, handler3, comparand);
                    if (ReferenceEquals(commandKeyDown, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                KeyEventHandler commandKeyDown = this.CommandKeyDown;
                while (true)
                {
                    KeyEventHandler comparand = commandKeyDown;
                    KeyEventHandler handler3 = comparand - value;
                    commandKeyDown = Interlocked.CompareExchange<KeyEventHandler>(ref this.CommandKeyDown, handler3, comparand);
                    if (ReferenceEquals(commandKeyDown, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public TextBoxX()
        {
            this.m_WatermarkText = "";
            this.m_WatermarkColor = SystemColors.GrayText;
            this.m_FocusHighlightColor = ColorScheme.GetColor(0xffff88);
            this.m_LastBackColor = Color.Empty;
            this.m_RenderMode = eRenderMode.Global;
            this._WatermarkEnabled = true;
            this._WatermarkImageAlignment = ContentAlignment.MiddleLeft;
            this._DisabledBackColor = Color.Empty;
            this._ButtonCustom = new InputButtonSettings(this);
            this._ButtonCustom2 = new InputButtonSettings(this);
            this.CreateButtonGroup();
            this.m_BorderStyle = new ElementStyle();
            this.m_BorderStyle.StyleChanged += new EventHandler(this.BorderStyle_StyleChanged);
            this.m_NCPainter = new NonClientPaintHandler(this, eScrollBarSkin.Optimized);
            base.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.AutoSize = false;
            StyleManager.Register(this);
        }

        internal TextBoxX(bool isTextBoxItem) : this()
        {
            this.m_IsTextBoxItem = isTextBoxItem;
        }

        protected virtual void ApplyButtonSettings(InputButtonSettings buttonSettings, VisualButton button)
        {
            button.Text = buttonSettings.Text;
            button.Image = buttonSettings.Image;
            button.ItemType = eSystemItemType.SystemButton;
            button.Enabled = buttonSettings.Enabled;
            button.Shortcut = buttonSettings.Shortcut;
            button.Tooltip = buttonSettings.Tooltip;
            button.Symbol = buttonSettings.Symbol;
            button.SymbolColor = buttonSettings.SymbolColor;
        }

        private void BorderStyle_StyleChanged(object sender, EventArgs e)
        {
            this.InvalidateNonClient();
        }

        private void ButtonGroupArrangeInvalid(object sender, EventArgs e)
        {
            this.InvalidateNonClient();
        }

        private void ButtonGroupRenderInvalid(object sender, EventArgs e)
        {
            this.InvalidateNonClient();
        }

        private void ButtonGroupResetMouseHover(object sender, EventArgs e)
        {
            FastReport.DevComponents.AdvTree.Interop.WinApi.ResetHover(this);
        }

        protected virtual VisualItem CreateButton(InputButtonSettings buttonSettings)
        {
            VisualCustomButton button = new VisualCustomButton();
            this.ApplyButtonSettings(buttonSettings, button);
            return button;
        }

        private void CreateButtonGroup()
        {
            VisualGroup group = new VisualGroup {
                HorizontalItemSpacing = 0
            };
            group.ArrangeInvalid += new EventHandler(this.ButtonGroupArrangeInvalid);
            group.RenderInvalid += new EventHandler(this.ButtonGroupRenderInvalid);
            group.ResetMouseHover += new EventHandler(this.ButtonGroupResetMouseHover);
            this._ButtonGroup = group;
        }

        private VisualItem[] CreateOrderedButtonList()
        {
            SortedList list = this.CreateSortedButtonList();
            VisualItem[] array = new VisualItem[list.Count];
            list.Values.CopyTo(array, 0);
            return array;
        }

        private unsafe PaintInfo CreatePaintInfo(Graphics g)
        {
            PaintInfo info = new PaintInfo {
                Graphics = g,
                DefaultFont = this.Font,
                ForeColor = this.ForeColor
            };
            Point point = new Point();
            info.RenderOffset = point;
            Size size = base.Size;
            bool disposeStyle = false;
            ElementStyle borderStyle = this.GetBorderStyle(out disposeStyle);
            Size* sizePtr1 = &size;
            sizePtr1.Height -= (ElementStyleLayout.TopWhiteSpace(borderStyle, eSpacePart.Border) + ElementStyleLayout.BottomWhiteSpace(borderStyle, eSpacePart.Border)) + 2;
            Size* sizePtr2 = &size;
            sizePtr2.Width -= (ElementStyleLayout.LeftWhiteSpace(borderStyle, eSpacePart.Border) + ElementStyleLayout.RightWhiteSpace(borderStyle, eSpacePart.Border)) + 2;
            info.AvailableSize = size;
            info.ParentEnabled = base.Enabled;
            info.MouseOver = this._MouseOver || this.Focused;
            if (disposeStyle)
            {
                borderStyle.Dispose();
            }
            return info;
        }

        protected virtual SortedList CreateSortedButtonList()
        {
            SortedList list = new SortedList(4);
            if (this._ButtonCustom.Visible)
            {
                VisualItem item = this.CreateButton(this._ButtonCustom);
                if (this._ButtonCustom.ItemReference != null)
                {
                    this._ButtonCustom.ItemReference.MouseUp -= new MouseEventHandler(this.CustomButtonClick);
                    this._ButtonCustom.ItemReference.Click -= new EventHandler(this.CustomButtonKeyClick);
                }
                this._ButtonCustom.ItemReference = item;
                item.Click += new EventHandler(this.CustomButtonKeyClick);
                item.MouseUp += new MouseEventHandler(this.CustomButtonClick);
                item.Enabled = this._ButtonCustom.Enabled;
                list.Add(this._ButtonCustom, item);
            }
            if (this._ButtonCustom2.Visible)
            {
                VisualItem item2 = this.CreateButton(this._ButtonCustom2);
                if (this._ButtonCustom2.ItemReference != null)
                {
                    this._ButtonCustom2.ItemReference.MouseUp -= new MouseEventHandler(this.CustomButton2Click);
                    this._ButtonCustom2.ItemReference.Click -= new EventHandler(this.CustomButton2KeyClick);
                }
                this._ButtonCustom2.ItemReference = item2;
                item2.Click += new EventHandler(this.CustomButton2KeyClick);
                item2.MouseUp += new MouseEventHandler(this.CustomButton2Click);
                item2.Enabled = this._ButtonCustom2.Enabled;
                list.Add(this._ButtonCustom2, item2);
            }
            return list;
        }

        private void CustomButton2Click(object sender, MouseEventArgs e)
        {
            if (this._ButtonCustom2.ItemReference.RenderBounds.Contains(e.X, e.Y))
            {
                this.OnButtonCustom2Click(e);
            }
        }

        private void CustomButton2KeyClick(object sender, EventArgs e)
        {
            if (e is KeyEventArgs)
            {
                this.OnButtonCustom2Click(e);
            }
        }

        private void CustomButtonClick(object sender, MouseEventArgs e)
        {
            if (this._ButtonCustom.ItemReference.RenderBounds.Contains(e.X, e.Y))
            {
                this.OnButtonCustomClick(e);
            }
        }

        private void CustomButtonKeyClick(object sender, EventArgs e)
        {
            if (e is KeyEventArgs)
            {
                this.OnButtonCustomClick(e);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (this.m_NCPainter != null)
            {
                this.m_NCPainter.Dispose();
            }
            if (this.m_BorderStyle != null)
            {
                this.m_BorderStyle.StyleChanged -= new EventHandler(this.BorderStyle_StyleChanged);
            }
            StyleManager.Unregister(this);
            base.Dispose(disposing);
        }

        private void DrawWatermark()
        {
            using (Graphics graphics = base.CreateGraphics())
            {
                Rectangle watermarkBounds = this.GetWatermarkBounds();
                if (this._WatermarkImage != null)
                {
                    Rectangle rect = new Rectangle(Point.Empty, this._WatermarkImage.Size);
                    if (this._WatermarkImageAlignment == ContentAlignment.BottomCenter)
                    {
                        rect.Location = new Point(watermarkBounds.X + ((watermarkBounds.Width - rect.Width) / 2), watermarkBounds.Bottom - rect.Height);
                    }
                    else if (this._WatermarkImageAlignment == ContentAlignment.BottomLeft)
                    {
                        rect.Location = new Point(watermarkBounds.X, watermarkBounds.Bottom - rect.Height);
                    }
                    else if (this._WatermarkImageAlignment == ContentAlignment.BottomRight)
                    {
                        rect.Location = new Point(watermarkBounds.Right - rect.Width, watermarkBounds.Bottom - rect.Height);
                    }
                    else if (this._WatermarkImageAlignment == ContentAlignment.MiddleCenter)
                    {
                        rect.Location = new Point(watermarkBounds.X + ((watermarkBounds.Width - rect.Width) / 2), watermarkBounds.Y + ((watermarkBounds.Height - rect.Height) / 2));
                    }
                    else if (this._WatermarkImageAlignment == ContentAlignment.MiddleLeft)
                    {
                        rect.Location = new Point(watermarkBounds.X, watermarkBounds.Y + ((watermarkBounds.Height - rect.Height) / 2));
                    }
                    else if (this._WatermarkImageAlignment == ContentAlignment.MiddleRight)
                    {
                        rect.Location = new Point(watermarkBounds.Right - rect.Width, watermarkBounds.Y + ((watermarkBounds.Height - rect.Height) / 2));
                    }
                    else if (this._WatermarkImageAlignment == ContentAlignment.TopCenter)
                    {
                        rect.Location = new Point(watermarkBounds.X + ((watermarkBounds.Width - rect.Width) / 2), watermarkBounds.Y);
                    }
                    else if (this._WatermarkImageAlignment == ContentAlignment.TopLeft)
                    {
                        rect.Location = new Point(watermarkBounds.X, watermarkBounds.Y);
                    }
                    else if (this._WatermarkImageAlignment == ContentAlignment.TopRight)
                    {
                        rect.Location = new Point(watermarkBounds.Right - rect.Width, watermarkBounds.Y);
                    }
                    graphics.DrawImage(this._WatermarkImage, rect);
                    if ((this._WatermarkImageAlignment == ContentAlignment.BottomLeft) || ((this._WatermarkImageAlignment == ContentAlignment.MiddleLeft) || (this._WatermarkImageAlignment == ContentAlignment.TopLeft)))
                    {
                        watermarkBounds.X = rect.Right;
                        watermarkBounds.Width = Math.Max(0, watermarkBounds.Width - rect.Width);
                    }
                    else if ((this._WatermarkImageAlignment == ContentAlignment.BottomRight) || ((this._WatermarkImageAlignment == ContentAlignment.MiddleRight) || (this._WatermarkImageAlignment == ContentAlignment.TopRight)))
                    {
                        watermarkBounds.Width = Math.Max(0, watermarkBounds.Width - rect.Width);
                    }
                }
                if (watermarkBounds.Width > 0)
                {
                    if (this.m_TextMarkup != null)
                    {
                        MarkupDrawContext markupDrawContext = this.GetMarkupDrawContext(graphics);
                        this.m_TextMarkup.Render(markupDrawContext);
                    }
                    else
                    {
                        eTextFormat format = eTextFormat.Default;
                        if (this.Multiline)
                        {
                            if (base.TextAlign == HorizontalAlignment.Center)
                            {
                                format |= eTextFormat.VerticalCenter;
                            }
                            else if (base.TextAlign == HorizontalAlignment.Right)
                            {
                                format |= eTextFormat.Bottom;
                            }
                        }
                        if (this.RightToLeft == RightToLeft.Yes)
                        {
                            format |= eTextFormat.RightToLeft;
                        }
                        if (base.TextAlign == HorizontalAlignment.Left)
                        {
                            format = format;
                        }
                        else if (base.TextAlign == HorizontalAlignment.Right)
                        {
                            format |= eTextFormat.Right;
                        }
                        else if (base.TextAlign == HorizontalAlignment.Center)
                        {
                            format |= eTextFormat.HorizontalCenter;
                        }
                        format = (format | eTextFormat.EndEllipsis) | eTextFormat.WordBreak;
                        TextDrawing.DrawString(graphics, this.m_WatermarkText, (this.m_WatermarkFont == null) ? this.Font : this.m_WatermarkFont, this.m_WatermarkColor, watermarkBounds, format);
                    }
                }
            }
        }

        void INonClientControl.AdjustBorderRectangle(ref Rectangle r)
        {
        }

        void INonClientControl.AdjustClientRectangle(ref Rectangle r)
        {
            if (this.RenderButtons)
            {
                if (!this._ButtonGroup.IsLayoutValid)
                {
                    using (Graphics graphics = base.CreateGraphics())
                    {
                        PaintInfo pi = this.CreatePaintInfo(graphics);
                        this._ButtonGroup.PerformLayout(pi);
                    }
                }
                r.Width -= this._ButtonGroup.Size.Width + 1;
            }
        }

        void INonClientControl.BaseWndProc(ref Message m)
        {
            base.WndProc(ref m);
        }

        ItemPaintArgs INonClientControl.GetItemPaintArgs(Graphics g) => 
            new ItemPaintArgs(this as IOwner, this, g, this.GetColorScheme()) { 
                Renderer = this.GetRenderer(),
                DesignerSelection = false,
                GlassEnabled = !base.DesignMode && FastReport.DevComponents.DotNetBar.WinApi.IsGlassEnabled
            };

        void INonClientControl.PaintBackground(PaintEventArgs e)
        {
            if (base.Parent != null)
            {
                System.Type[] types = new System.Type[] { typeof(PaintEventArgs), typeof(Rectangle) };
                MethodInfo info = typeof(Control).GetMethod("PaintTransparentBackground", BindingFlags.InvokeMethod | BindingFlags.NonPublic | BindingFlags.Instance, null, types, null);
                if (info != null)
                {
                    object[] parameters = new object[] { e, new Rectangle(0, 0, base.Width, base.Height) };
                    info.Invoke(this, parameters);
                }
            }
        }

        Point INonClientControl.PointToScreen(Point client) => 
            base.PointToScreen(client);

        void INonClientControl.RenderNonClient(Graphics g)
        {
            if (this.RenderButtons)
            {
                this.PaintButtons(g);
            }
        }

        void IInputButtonControl.InputButtonSettingsChanged(InputButtonSettings inputButtonSettings)
        {
            this.OnInputButtonSettingsChanged(inputButtonSettings);
        }

        private ElementStyle GetBorderStyle(out bool disposeStyle)
        {
            disposeStyle = false;
            this.m_BorderStyle.SetColorScheme(this.GetColorScheme());
            return ElementStyleDisplay.GetElementStyle(this.m_BorderStyle, out disposeStyle);
        }

        protected virtual ColorScheme GetColorScheme()
        {
            BaseRenderer renderer = this.GetRenderer();
            if (renderer is Office2007Renderer)
            {
                return ((Office2007Renderer) renderer).ColorTable.LegacyColors;
            }
            this.m_ColorScheme ??= new ColorScheme(eDotNetBarStyle.Office2007);
            return this.m_ColorScheme;
        }

        private MarkupDrawContext GetMarkupDrawContext(Graphics g) => 
            new MarkupDrawContext(g, (this.m_WatermarkFont == null) ? this.Font : this.m_WatermarkFont, this.m_WatermarkColor, this.RightToLeft == RightToLeft.Yes);

        public virtual BaseRenderer GetRenderer()
        {
            if ((this.m_RenderMode == eRenderMode.Global) && (GlobalManager.Renderer != null))
            {
                return GlobalManager.Renderer;
            }
            if ((this.m_RenderMode == eRenderMode.Custom) && (this.m_Renderer != null))
            {
                return this.m_Renderer;
            }
            this.m_DefaultRenderer ??= new Office2007Renderer();
            return this.m_DefaultRenderer;
        }

        private Rectangle GetWatermarkBounds()
        {
            Rectangle clientRectangle = base.ClientRectangle;
            clientRectangle.Inflate(-1, 0);
            return clientRectangle;
        }

        public void InvalidateNonClient()
        {
            if (BarFunctions.IsHandleValid(this))
            {
                NativeFunctions.SetWindowPos(base.Handle, IntPtr.Zero, 0, 0, 0, 0, 0x37);
                this.SetAutoHeight();
                NativeFunctions.RECT lprcUpdate = new NativeFunctions.RECT(0, 0, base.Width, base.Height);
                NativeFunctions.RedrawWindow(base.Handle, ref lprcUpdate, IntPtr.Zero, 0x401);
            }
        }

        private void MarkupTextChanged()
        {
            this.m_TextMarkup = null;
            if (MarkupParser.IsMarkup(ref this.m_WatermarkText))
            {
                this.m_TextMarkup = MarkupParser.Parse(this.m_WatermarkText);
                this.ResizeMarkup();
            }
        }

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

        protected virtual void OnCommandKeyDown(KeyEventArgs e)
        {
            KeyEventHandler commandKeyDown = this.CommandKeyDown;
            if (commandKeyDown != null)
            {
                commandKeyDown(this, e);
            }
        }

        protected override void OnCursorChanged(EventArgs e)
        {
            if ((this._ControlCursor != null) && !this._InternalCursorChange)
            {
                this._ControlCursor = this.Cursor;
            }
            base.OnCursorChanged(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            if (this.m_WatermarkText.Length > 0)
            {
                base.Invalidate();
            }
            base.OnEnabledChanged(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            this.SetAutoHeight();
            base.OnFontChanged(e);
        }

        protected override void OnGotFocus(EventArgs e)
        {
            if (this._AutoSelectAll)
            {
                base.SelectAll();
            }
            base.OnGotFocus(e);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
        }

        protected virtual void OnInputButtonSettingsChanged(InputButtonSettings inputButtonSettings)
        {
            this.UpdateButtons();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            this._ButtonGroup.ProcessKeyDown(e);
            base.OnKeyDown(e);
            if (this.m_IsTextBoxItem && (!e.Handled && (e.KeyCode == Keys.Escape)))
            {
                this.Text = this.m_OriginalText;
                base.SelectionStart = 0;
                this.ReleaseFocus();
            }
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            this._ButtonGroup.ProcessKeyPress(e);
            if (!this.Multiline && (this._PreventEnterBeep && (e.KeyChar == '\r')))
            {
                e.Handled = true;
            }
            base.OnKeyPress(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            this._ButtonGroup.ProcessKeyUp(e);
            base.OnKeyUp(e);
        }

        protected override void OnLostFocus(EventArgs e)
        {
            this.m_LastFocusWindow = IntPtr.Zero;
            base.OnLostFocus(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            if (this.RenderButtons)
            {
                this._ButtonGroup.ProcessMouseDown(e);
            }
            base.OnMouseDown(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            this._MouseOver = true;
            base.OnMouseEnter(e);
        }

        protected override void OnMouseHover(EventArgs e)
        {
            if (this.RenderButtons)
            {
                this._ButtonGroup.ProcessMouseHover(e);
            }
            base.OnMouseHover(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            this._MouseOver = false;
            if (this.RenderButtons)
            {
                this._ButtonGroup.ProcessMouseLeave();
                if (this._ControlCursor != null)
                {
                    this._InternalCursorChange = true;
                    this.Cursor = this._ControlCursor;
                    this._ControlCursor = null;
                    this._InternalCursorChange = false;
                }
            }
            base.OnMouseLeave(e);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            if (this.RenderButtons)
            {
                this._ButtonGroup.ProcessMouseMove(e);
                if (this._ButtonGroup.RenderBounds.Contains(e.X, e.Y))
                {
                    if (this._ControlCursor == null)
                    {
                        this._InternalCursorChange = true;
                        this._ControlCursor = this.Cursor;
                        this.Cursor = Cursors.Arrow;
                        this._InternalCursorChange = false;
                    }
                }
                else if (this._ControlCursor != null)
                {
                    this._InternalCursorChange = true;
                    this.Cursor = this._ControlCursor;
                    this._ControlCursor = null;
                    this._InternalCursorChange = false;
                }
            }
            base.OnMouseMove(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            if (this.RenderButtons)
            {
                this._ButtonGroup.ProcessMouseUp(e);
            }
            base.OnMouseUp(e);
        }

        protected override void OnReadOnlyChanged(EventArgs e)
        {
            this.InvalidateNonClient();
            base.OnReadOnlyChanged(e);
        }

        protected override void OnResize(EventArgs e)
        {
            this.ResizeMarkup();
            this._ButtonGroup.InvalidateArrange();
            base.OnResize(e);
        }

        protected override void OnTextAlignChanged(EventArgs e)
        {
            if (this.m_WatermarkText.Length > 0)
            {
                base.Invalidate();
            }
            base.OnTextAlignChanged(e);
        }

        protected override void OnTextChanged(EventArgs e)
        {
            if (this.m_WatermarkText.Length > 0)
            {
                base.Invalidate();
            }
            base.OnTextChanged(e);
        }

        private void PaintButtons(Graphics g)
        {
            PaintInfo pi = this.CreatePaintInfo(g);
            if (!this._ButtonGroup.IsLayoutValid)
            {
                this._ButtonGroup.PerformLayout(pi);
            }
            bool disposeStyle = false;
            ElementStyle borderStyle = this.GetBorderStyle(out disposeStyle);
            this._ButtonGroup.RenderBounds = new Rectangle((base.Width - (ElementStyleLayout.RightWhiteSpace(borderStyle, eSpacePart.Border) + 1)) - this._ButtonGroup.Size.Width, ElementStyleLayout.TopWhiteSpace(borderStyle, eSpacePart.Border) + 1, this._ButtonGroup.Size.Width, this._ButtonGroup.Size.Height);
            this._ButtonGroup.ProcessPaint(pi);
            if (disposeStyle)
            {
                borderStyle.Dispose();
            }
        }

        public void PerformButtonCustom2Click()
        {
            this.OnButtonCustom2Click(EventArgs.Empty);
        }

        public void PerformButtonCustomClick()
        {
            this.OnButtonCustomClick(EventArgs.Empty);
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (((keyData & Keys.A) == Keys.A) && (Control.ModifierKeys == Keys.ControlKey))
            {
                base.SelectAll();
                return true;
            }
            if (this._ButtonGroup.ProcessCmdKey(ref msg, keyData))
            {
                return true;
            }
            if (this.CommandKeyDown != null)
            {
                KeyEventArgs e = new KeyEventArgs(keyData);
                this.OnCommandKeyDown(e);
                if (e.Handled)
                {
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        protected virtual void RecreateButtons()
        {
            VisualItem[] items = this.CreateOrderedButtonList();
            VisualGroup group = this._ButtonGroup;
            VisualItem[] array = new VisualItem[group.Items.Count];
            group.Items.CopyTo(array);
            foreach (VisualItem item in array)
            {
                if (item.ItemType == eSystemItemType.SystemButton)
                {
                    group.Items.Remove(item);
                    if (ReferenceEquals(item, this._ButtonCustom.ItemReference))
                    {
                        item.MouseUp -= new MouseEventHandler(this.CustomButtonClick);
                    }
                    else if (ReferenceEquals(item, this._ButtonCustom2.ItemReference))
                    {
                        item.MouseUp -= new MouseEventHandler(this.CustomButton2Click);
                    }
                }
            }
            group.Items.AddRange(items);
        }

        internal void ReleaseFocus()
        {
            if (this.Focused && (this.m_LastFocusWindow != IntPtr.Zero))
            {
                IntPtr lastFocusWindow = this.m_LastFocusWindow;
                this.m_LastFocusWindow = IntPtr.Zero;
                Control objA = FromChildHandle(lastFocusWindow);
                if (!ReferenceEquals(objA, this))
                {
                    Control parent = base.Parent;
                    while (true)
                    {
                        if (parent == null)
                        {
                            if (objA == null)
                            {
                                NativeFunctions.SetFocus(lastFocusWindow);
                                break;
                            }
                            objA.Focus();
                            return;
                        }
                        if (ReferenceEquals(parent, objA))
                        {
                            if (objA is MenuPanel)
                            {
                                objA.Focus();
                            }
                            return;
                        }
                        parent = parent.Parent;
                    }
                }
            }
        }

        public void ResetDisabledBackColor()
        {
            this.DisabledBackColor = Color.Empty;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetFocusHighlightColor()
        {
            this.FocusHighlightColor = ColorScheme.GetColor(0xffff88);
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor()
        {
            this.WatermarkColor = SystemColors.GrayText;
        }

        private void ResizeMarkup()
        {
            if (this.m_TextMarkup != null)
            {
                using (Graphics graphics = base.CreateGraphics())
                {
                    MarkupDrawContext markupDrawContext = this.GetMarkupDrawContext(graphics);
                    this.m_TextMarkup.Measure(this.GetWatermarkBounds().Size, markupDrawContext);
                    Size size = this.m_TextMarkup.Bounds.Size;
                    this.m_TextMarkup.Arrange(new Rectangle(this.GetWatermarkBounds().Location, size), markupDrawContext);
                }
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetAutoHeight()
        {
            if (!this.AutoSize && (!this.Multiline && ((this.BorderStyle == System.Windows.Forms.BorderStyle.None) && (!base.IsDisposed && ((base.Parent != null) && !this.m_IsTextBoxItem)))))
            {
                int fontHeight = base.FontHeight;
                if (this.Font != null)
                {
                    fontHeight = Math.Max(fontHeight, this.Font.Height);
                }
                fontHeight++;
                bool disposeStyle = false;
                ElementStyle borderStyle = this.GetBorderStyle(out disposeStyle);
                if (borderStyle != null)
                {
                    if (borderStyle.PaintTopBorder)
                    {
                        fontHeight = ((borderStyle.CornerType == eCornerType.Rounded) || (borderStyle.CornerType == eCornerType.Diagonal)) ? (fontHeight + Math.Max(borderStyle.BorderTopWidth, (borderStyle.CornerDiameter / 2) + 1)) : (fontHeight + borderStyle.BorderTopWidth);
                    }
                    if (borderStyle.PaintBottomBorder)
                    {
                        fontHeight = ((borderStyle.CornerType == eCornerType.Rounded) || (borderStyle.CornerType == eCornerType.Diagonal)) ? (fontHeight + Math.Max(borderStyle.BorderBottomWidth, (borderStyle.CornerDiameter / 2) + 1)) : (fontHeight + borderStyle.BorderBottomWidth);
                    }
                    fontHeight += borderStyle.PaddingTop + borderStyle.PaddingBottom;
                    if (disposeStyle)
                    {
                        borderStyle.Dispose();
                    }
                }
                if ((this._ButtonCustom != null) && (this._ButtonCustom.Visible && (this._ButtonCustom.Image != null)))
                {
                    fontHeight = Math.Max(fontHeight, this._ButtonCustom.Image.Height + 6);
                }
                if ((this._ButtonCustom2 != null) && (this._ButtonCustom2.Visible && (this._ButtonCustom2.Image != null)))
                {
                    fontHeight = Math.Max(fontHeight, this._ButtonCustom2.Image.Height + 6);
                }
                base.Height = fontHeight;
            }
        }

        public bool ShouldSerializeDisabledBackColor() => 
            !this._DisabledBackColor.IsEmpty;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFocusHighlightColor() => 
            !this.m_FocusHighlightColor.Equals(ColorScheme.GetColor(0xffff88));

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor() => 
            this.m_WatermarkColor != SystemColors.GrayText;

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void StyleManagerStyleChanged(eDotNetBarStyle newStyle)
        {
            if (StyleManager.IsMetro(newStyle) || (StyleManager.IsMetro(StyleManager.PreviousStyle) && !StyleManager.IsMetro(newStyle)))
            {
                StyleManager.UpdateAmbientColors(this);
            }
        }

        private void UpdateButtons()
        {
            this.RecreateButtons();
            this._ButtonGroup.InvalidateArrange();
            this.InvalidateNonClient();
        }

        protected override void WndProc(ref Message m)
        {
            if (base.IsDisposed)
            {
                base.WndProc(ref m);
            }
            else
            {
                if (this.m_NCPainter == null)
                {
                    base.WndProc(ref m);
                }
                else if (this.m_NCPainter.WndProc(ref m))
                {
                    base.WndProc(ref m);
                }
                if (this.RenderButtons)
                {
                    int num = m.Msg;
                    if (((num == 0x84) || (num == 160)) && this._ButtonGroup.RenderBounds.Contains(base.PointToClient(new Point(FastReport.DevComponents.DotNetBar.WinApi.LOWORD(m.LParam), FastReport.DevComponents.DotNetBar.WinApi.HIWORD(m.LParam)))))
                    {
                        m.Result = new IntPtr(1);
                        return;
                    }
                }
                int msg = m.Msg;
                switch (msg)
                {
                    case 7:
                        if (this.m_IgnoreFocus)
                        {
                            this.m_IgnoreFocus = false;
                            return;
                        }
                        this.m_Focused = true;
                        this.m_LastFocusWindow = m.WParam;
                        this.m_OriginalText = this.Text;
                        if (!this.FocusHighlightEnabled || !base.Enabled)
                        {
                            break;
                        }
                        this.m_LastBackColor = this.BackColor;
                        this.BackColor = this.FocusHighlightColor;
                        this.InvalidateNonClient();
                        return;

                    case 8:
                        if (!this.m_Focused)
                        {
                            this.m_IgnoreFocus = true;
                            return;
                        }
                        this.m_Focused = false;
                        if (this.Text.Length == 0)
                        {
                            base.Invalidate();
                        }
                        if (!this.FocusHighlightEnabled || this.m_LastBackColor.IsEmpty)
                        {
                            break;
                        }
                        this.BackColor = this.m_LastBackColor;
                        this.InvalidateNonClient();
                        return;

                    default:
                        if (msg != 15)
                        {
                            return;
                        }
                        if (this.RenderWatermark)
                        {
                            this.DrawWatermark();
                        }
                        if (base.Parent is ItemControl)
                        {
                            ((ItemControl) base.Parent).UpdateKeyTipsCanvas();
                        }
                        break;
                }
            }
        }

        private bool RenderWatermark =>
            this._WatermarkEnabled ? ((this._WatermarkBehavior != eWatermarkBehavior.HideOnFocus) ? (base.Enabled && ((this.Text != null) && ((this.Text.Length == 0) && ((this.m_WatermarkText.Length > 0) || !ReferenceEquals(this._WatermarkImage, null))))) : (!this.m_Focused && (base.Enabled && ((this.Text != null) && ((this.Text.Length == 0) && ((this.m_WatermarkText.Length > 0) || !ReferenceEquals(this._WatermarkImage, null))))))) : false;

        [Category("Behavior"), DefaultValue(false), Description("Indicates whether all text is auto-selected when control gets input focus.")]
        public bool AutoSelectAll
        {
            get => 
                this._AutoSelectAll;
            set => 
                this._AutoSelectAll = value;
        }

        [Category("Behavior"), DefaultValue(false), Description("Gets or sets whether control prevents Beep sound when Enter key is pressed.")]
        public bool PreventEnterBeep
        {
            get => 
                this._PreventEnterBeep;
            set => 
                this._PreventEnterBeep = value;
        }

        [Description("Indicates whether FocusHighlightColor is used as background color to highlight text box when it has input focus."), DefaultValue(false), Browsable(true), Category("Appearance")]
        public bool FocusHighlightEnabled
        {
            get => 
                this.m_FocusHighlightEnabled;
            set
            {
                if (this.m_FocusHighlightEnabled != value)
                {
                    this.m_FocusHighlightEnabled = value;
                    if (this.Focused)
                    {
                        base.Invalidate();
                    }
                    if (!this.m_FocusHighlightEnabled)
                    {
                        this.ResetBackColor();
                    }
                }
            }
        }

        [Description("Indicates color used as background color to highlight text box when it has input focus and focus highlight is enabled."), Category("Appearance"), Browsable(true)]
        public Color FocusHighlightColor
        {
            get => 
                this.m_FocusHighlightColor;
            set
            {
                if (this.m_FocusHighlightColor != value)
                {
                    this.m_FocusHighlightColor = value;
                    if (this.Focused)
                    {
                        base.Invalidate();
                    }
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public eScrollBarSkin ScrollbarSkin
        {
            get => 
                this.m_NCPainter.SkinScrollbars;
            set => 
                this.m_NCPainter.SkinScrollbars = value;
        }

        [Browsable(true), Category("Style"), Description("Specifies the control border style. Default value has Class property set so the system style for the control is used."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle Border =>
            this.m_BorderStyle;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.BorderStyle BorderStyle
        {
            get => 
                base.BorderStyle;
            set
            {
            }
        }

        [Browsable(false), DefaultValue(1)]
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

        [DefaultValue((string) null), Browsable(false)]
        public BaseRenderer Renderer
        {
            get => 
                this.m_Renderer;
            set => 
                this.m_Renderer = value;
        }

        [Description("Indicates whether watermark text is displayed when control is empty."), DefaultValue(true)]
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

        [DefaultValue((string) null), Category("Appearance"), Description("Indicates watermark image displayed inside of the control when Text is not set and control does not have input focus.")]
        public Image WatermarkImage
        {
            get => 
                this._WatermarkImage;
            set
            {
                this._WatermarkImage = value;
                base.Invalidate();
            }
        }

        [Description("Indicates watermark image alignment."), DefaultValue(0x10), Category("Appearance")]
        public ContentAlignment WatermarkImageAlignment
        {
            get => 
                this._WatermarkImageAlignment;
            set
            {
                this._WatermarkImageAlignment = value;
                base.Invalidate();
            }
        }

        [Category("Appearance"), DefaultValue(""), Localizable(true), Browsable(true), Description("Indicates watermark text displayed inside of the control when Text is not set and control does not have input focus."), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string WatermarkText
        {
            get => 
                this.m_WatermarkText;
            set
            {
                value ??= "";
                this.m_WatermarkText = value;
                this.MarkupTextChanged();
                base.Invalidate();
            }
        }

        [Browsable(true), Category("Appearance"), Description("Indicates watermark font."), DefaultValue((string) null)]
        public Font WatermarkFont
        {
            get => 
                this.m_WatermarkFont;
            set
            {
                this.m_WatermarkFont = value;
                base.Invalidate();
            }
        }

        [Browsable(true), Description("Indicates watermark text color."), Category("Appearance")]
        public Color WatermarkColor
        {
            get => 
                this.m_WatermarkColor;
            set
            {
                this.m_WatermarkColor = value;
                base.Invalidate();
            }
        }

        [Description("Indicates watermark hiding behaviour."), DefaultValue(0), Category("Behavior")]
        public eWatermarkBehavior WatermarkBehavior
        {
            get => 
                this._WatermarkBehavior;
            set
            {
                this._WatermarkBehavior = value;
                base.Invalidate();
            }
        }

        [Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom =>
            this._ButtonCustom;

        [Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom2 =>
            this._ButtonCustom2;

        private bool RenderButtons =>
            (base.ScrollBars == ScrollBars.None) && (((this._ButtonCustom == null) || !this._ButtonCustom.Visible) ? ((this._ButtonCustom2 != null) && this._ButtonCustom2.Visible) : true);

        ElementStyle INonClientControl.BorderStyle
        {
            get
            {
                bool disposeStyle = false;
                return this.GetBorderStyle(out disposeStyle);
            }
        }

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

        [Description("Specifies back color when Enabled=false"), Browsable(true), Category("Appearance")]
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

