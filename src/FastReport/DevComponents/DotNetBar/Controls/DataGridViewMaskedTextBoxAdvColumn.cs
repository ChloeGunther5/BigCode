namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Rendering;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Threading;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxBitmap(typeof(DataGridViewMaskedTextBoxAdvColumn), "Controls.MaskedTextBoxAdv.ico"), ToolboxItem(false)]
    public class DataGridViewMaskedTextBoxAdvColumn : DataGridViewTextBoxColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<CancelEventArgs> ButtonClearClick;
        private EventHandler<EventArgs> ButtonCustomClick;
        private EventHandler<EventArgs> ButtonCustom2Click;
        private EventHandler<CancelEventArgs> ButtonDropDownClick;
        private FastReport.DevComponents.DotNetBar.Controls.MaskedTextBoxAdv _MaskedTextBoxAdv;
        private Bitmap _CellBitmap;
        private bool _DisplayControlForCurrentCellOnly = true;

        [Description("Occurs right before a MaskedTextBoxAdv Cell is painted.")]
        public event EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint
        {
            add
            {
                EventHandler<BeforeCellPaintEventArgs> beforeCellPaint = this.BeforeCellPaint;
                while (true)
                {
                    EventHandler<BeforeCellPaintEventArgs> comparand = beforeCellPaint;
                    EventHandler<BeforeCellPaintEventArgs> handler3 = comparand + value;
                    beforeCellPaint = Interlocked.CompareExchange<EventHandler<BeforeCellPaintEventArgs>>(ref this.BeforeCellPaint, handler3, comparand);
                    if (ReferenceEquals(beforeCellPaint, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<BeforeCellPaintEventArgs> beforeCellPaint = this.BeforeCellPaint;
                while (true)
                {
                    EventHandler<BeforeCellPaintEventArgs> comparand = beforeCellPaint;
                    EventHandler<BeforeCellPaintEventArgs> handler3 = comparand - value;
                    beforeCellPaint = Interlocked.CompareExchange<EventHandler<BeforeCellPaintEventArgs>>(ref this.BeforeCellPaint, handler3, comparand);
                    if (ReferenceEquals(beforeCellPaint, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Clear button is clicked and allows you to cancel the default action performed by the button.")]
        public event EventHandler<CancelEventArgs> ButtonClearClick
        {
            add
            {
                EventHandler<CancelEventArgs> buttonClearClick = this.ButtonClearClick;
                while (true)
                {
                    EventHandler<CancelEventArgs> comparand = buttonClearClick;
                    EventHandler<CancelEventArgs> handler3 = comparand + value;
                    buttonClearClick = Interlocked.CompareExchange<EventHandler<CancelEventArgs>>(ref this.ButtonClearClick, handler3, comparand);
                    if (ReferenceEquals(buttonClearClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<CancelEventArgs> buttonClearClick = this.ButtonClearClick;
                while (true)
                {
                    EventHandler<CancelEventArgs> comparand = buttonClearClick;
                    EventHandler<CancelEventArgs> handler3 = comparand - value;
                    buttonClearClick = Interlocked.CompareExchange<EventHandler<CancelEventArgs>>(ref this.ButtonClearClick, handler3, comparand);
                    if (ReferenceEquals(buttonClearClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when ButtonCustom2 control is clicked.")]
        public event EventHandler<EventArgs> ButtonCustom2Click
        {
            add
            {
                EventHandler<EventArgs> objA = this.ButtonCustom2Click;
                while (true)
                {
                    EventHandler<EventArgs> comparand = objA;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ButtonCustom2Click, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> objA = this.ButtonCustom2Click;
                while (true)
                {
                    EventHandler<EventArgs> comparand = objA;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ButtonCustom2Click, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when ButtonCustom control is clicked.")]
        public event EventHandler<EventArgs> ButtonCustomClick
        {
            add
            {
                EventHandler<EventArgs> buttonCustomClick = this.ButtonCustomClick;
                while (true)
                {
                    EventHandler<EventArgs> comparand = buttonCustomClick;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    buttonCustomClick = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ButtonCustomClick, handler3, comparand);
                    if (ReferenceEquals(buttonCustomClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> buttonCustomClick = this.ButtonCustomClick;
                while (true)
                {
                    EventHandler<EventArgs> comparand = buttonCustomClick;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    buttonCustomClick = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ButtonCustomClick, handler3, comparand);
                    if (ReferenceEquals(buttonCustomClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [Description("Occurs when Drop-Down button is clicked and allows you to cancel showing of the popup.")]
        public event EventHandler<CancelEventArgs> ButtonDropDownClick
        {
            add
            {
                EventHandler<CancelEventArgs> buttonDropDownClick = this.ButtonDropDownClick;
                while (true)
                {
                    EventHandler<CancelEventArgs> comparand = buttonDropDownClick;
                    EventHandler<CancelEventArgs> handler3 = comparand + value;
                    buttonDropDownClick = Interlocked.CompareExchange<EventHandler<CancelEventArgs>>(ref this.ButtonDropDownClick, handler3, comparand);
                    if (ReferenceEquals(buttonDropDownClick, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<CancelEventArgs> buttonDropDownClick = this.ButtonDropDownClick;
                while (true)
                {
                    EventHandler<CancelEventArgs> comparand = buttonDropDownClick;
                    EventHandler<CancelEventArgs> handler3 = comparand - value;
                    buttonDropDownClick = Interlocked.CompareExchange<EventHandler<CancelEventArgs>>(ref this.ButtonDropDownClick, handler3, comparand);
                    if (ReferenceEquals(buttonDropDownClick, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public DataGridViewMaskedTextBoxAdvColumn()
        {
            this.CellTemplate = new DataGridViewMaskedTextBoxAdvCell();
            this._MaskedTextBoxAdv = new FastReport.DevComponents.DotNetBar.Controls.MaskedTextBoxAdv();
            this._MaskedTextBoxAdv.BackgroundStyle.Class = ElementStyleClassKeys.DataGridViewBorderKey;
        }

        public override object Clone()
        {
            DataGridViewMaskedTextBoxAdvColumn column = base.Clone() as DataGridViewMaskedTextBoxAdvColumn;
            if (column != null)
            {
                column.AllowPromptAsInput = this.AllowPromptAsInput;
                column.AsciiOnly = this.AsciiOnly;
                column.BeepOnError = this.BeepOnError;
                column.Culture = this.Culture;
                column.CutCopyMaskFormat = this.CutCopyMaskFormat;
                column.DropDownControl = this.DropDownControl;
                column.Enabled = this.Enabled;
                column.FocusHighlightColor = this.FocusHighlightColor;
                column.FocusHighlightEnabled = this.FocusHighlightEnabled;
                column.HidePromptOnLeave = this.HidePromptOnLeave;
                column.ImeMode = this.ImeMode;
                column.InsertKeyMode = this.InsertKeyMode;
                column.Mask = this.Mask;
                column.PasswordChar = this.PasswordChar;
                column.PromptChar = this.PromptChar;
                column.RejectInputOnFirstFailure = this.RejectInputOnFirstFailure;
                column.ResetOnPrompt = this.ResetOnPrompt;
                column.ResetOnSpace = this.ResetOnSpace;
                column.RightToLeft = this.RightToLeft;
                column.SkipLiterals = this.SkipLiterals;
                column.TextAlign = this.TextAlign;
                column.TextMaskFormat = this.TextMaskFormat;
                column.UseSystemPasswordChar = this.UseSystemPasswordChar;
                column.ValidatingType = this.ValidatingType;
                column.WatermarkBehavior = this.WatermarkBehavior;
                column.WatermarkColor = this.WatermarkColor;
                column.WatermarkEnabled = this.WatermarkEnabled;
                column.WatermarkFont = this.WatermarkFont;
                column.WatermarkText = this.WatermarkText;
                column.DisplayControlForCurrentCellOnly = this.DisplayControlForCurrentCellOnly;
                column.BackgroundStyle.ApplyStyle(this.MaskedTextBoxAdv.BackgroundStyle);
                column.BackgroundStyle.Class = this.MaskedTextBoxAdv.BackgroundStyle.Class;
                this.MaskedTextBoxAdv.ButtonClear.CopyToItem(column.MaskedTextBoxAdv.ButtonClear);
                this.MaskedTextBoxAdv.ButtonDropDown.CopyToItem(column.MaskedTextBoxAdv.ButtonDropDown);
                this.MaskedTextBoxAdv.ButtonCustom.CopyToItem(column.MaskedTextBoxAdv.ButtonCustom);
                this.MaskedTextBoxAdv.ButtonCustom2.CopyToItem(column.MaskedTextBoxAdv.ButtonCustom2);
            }
            return column;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this._MaskedTextBoxAdv.Dispose();
            }
            if (this._CellBitmap != null)
            {
                this._CellBitmap.Dispose();
                this._CellBitmap = null;
            }
            base.Dispose(disposing);
        }

        internal void DoButtonClearClick(object sender, CancelEventArgs e)
        {
            if (this.ButtonClearClick != null)
            {
                this.ButtonClearClick(this, e);
            }
        }

        internal void DoButtonCustom2Click(object sender, EventArgs e)
        {
            if (this.ButtonCustom2Click != null)
            {
                this.ButtonCustom2Click(this, e);
            }
        }

        internal void DoButtonCustomClick(object sender, EventArgs e)
        {
            if (this.ButtonCustomClick != null)
            {
                this.ButtonCustomClick(this, e);
            }
        }

        internal void DoButtonDropDownClick(object sender, CancelEventArgs e)
        {
            if (this.ButtonDropDownClick != null)
            {
                this.ButtonDropDownClick(this, e);
            }
        }

        internal Bitmap GetCellBitmap(Rectangle cellBounds)
        {
            if ((this._CellBitmap == null) || ((this._CellBitmap.Width != cellBounds.Width) || (this._CellBitmap.Height < cellBounds.Height)))
            {
                if (this._CellBitmap != null)
                {
                    this._CellBitmap.Dispose();
                }
                this._CellBitmap = new Bitmap(cellBounds.Width, cellBounds.Height);
            }
            return this._CellBitmap;
        }

        internal void OnBeforeCellPaint(int rowIndex, int columnIndex)
        {
            if (this.BeforeCellPaint != null)
            {
                this.BeforeCellPaint(this, new BeforeCellPaintEventArgs(rowIndex, columnIndex));
            }
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle()
        {
            this._MaskedTextBoxAdv.ResetBackgroundStyle();
            this._MaskedTextBoxAdv.BackgroundStyle.Class = "TextBoxBorder";
            this._MaskedTextBoxAdv.BackgroundStyle.CornerType = eCornerType.Square;
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetFocusHighlightColor()
        {
            this._MaskedTextBoxAdv.ResetFocusHighlightColor();
        }

        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor()
        {
            this._MaskedTextBoxAdv.ResetWatermarkColor();
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFocusHighlightColor() => 
            this._MaskedTextBoxAdv.ShouldSerializeFocusHighlightColor();

        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor() => 
            this._MaskedTextBoxAdv.ShouldSerializeWatermarkColor();

        [Browsable(false)]
        internal FastReport.DevComponents.DotNetBar.Controls.MaskedTextBoxAdv MaskedTextBoxAdv =>
            this._MaskedTextBoxAdv;

        [Browsable(true), Description("Indicates whether PromptChar can be entered as valid data."), DefaultValue(true)]
        public bool AllowPromptAsInput
        {
            get => 
                this._MaskedTextBoxAdv.AllowPromptAsInput;
            set => 
                this._MaskedTextBoxAdv.AllowPromptAsInput = value;
        }

        [Browsable(true), DefaultValue(false), Description("Indicates whether whether characters outside of the ASCII character set will be accepted.")]
        public bool AsciiOnly
        {
            get => 
                this._MaskedTextBoxAdv.AsciiOnly;
            set => 
                this._MaskedTextBoxAdv.AsciiOnly = value;
        }

        [Browsable(false)]
        public Color BackColor
        {
            get => 
                this._MaskedTextBoxAdv.BackColor;
            set => 
                this._MaskedTextBoxAdv.BackColor = value;
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Style"), Description("Gets or sets control background style."), Browsable(true)]
        public ElementStyle BackgroundStyle =>
            this._MaskedTextBoxAdv.BackgroundStyle;

        [Description("Indicates whether the masked text box control raises the system beep for each user key stroke that it rejects."), DefaultValue(false), Browsable(true)]
        public bool BeepOnError
        {
            get => 
                this._MaskedTextBoxAdv.BeepOnError;
            set => 
                this._MaskedTextBoxAdv.BeepOnError = value;
        }

        [Description("Describes the settings for the button that clears the content of the control when clicked."), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons")]
        public InputButtonSettings ButtonClear =>
            this._MaskedTextBoxAdv.ButtonClear;

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom =>
            this._MaskedTextBoxAdv.ButtonCustom;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom2 =>
            this._MaskedTextBoxAdv.ButtonCustom2;

        [Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Description("Describes the settings for the button that shows drop-down when clicked.")]
        public InputButtonSettings ButtonDropDown =>
            this._MaskedTextBoxAdv.ButtonDropDown;

        [Browsable(true), Description("Indicates the culture information associated with the masked text box."), DefaultValue(false)]
        public CultureInfo Culture
        {
            get => 
                this._MaskedTextBoxAdv.Culture;
            set => 
                this._MaskedTextBoxAdv.Culture = value;
        }

        [Description("Indicates whether literals and prompt characters are copied to the clipboard."), Browsable(true), DefaultValue(2)]
        public MaskFormat CutCopyMaskFormat
        {
            get => 
                this._MaskedTextBoxAdv.CutCopyMaskFormat;
            set => 
                this._MaskedTextBoxAdv.CutCopyMaskFormat = value;
        }

        [Browsable(true), Category("Appearance"), Description("Indicates whether the control will be displayed for the current cell only."), DefaultValue(true)]
        public bool DisplayControlForCurrentCellOnly
        {
            get => 
                this._DisplayControlForCurrentCellOnly;
            set
            {
                if (this._DisplayControlForCurrentCellOnly != value)
                {
                    this._DisplayControlForCurrentCellOnly = value;
                    this._MaskedTextBoxAdv.Invalidate();
                }
            }
        }

        [Description("Indicates reference of the control that will be displayed on popup that is shown when the drop-down button is clicked."), DefaultValue((string) null)]
        public Control DropDownControl
        {
            get => 
                this._MaskedTextBoxAdv.DropDownControl;
            set => 
                this._MaskedTextBoxAdv.DropDownControl = value;
        }

        [Category("Behavior"), Browsable(true), DefaultValue(true), Description("Indicates whether the control can respond to user interaction.")]
        public bool Enabled
        {
            get => 
                this._MaskedTextBoxAdv.Enabled;
            set => 
                this._MaskedTextBoxAdv.Enabled = value;
        }

        [Category("Appearance"), Description("Indicates color used as background color to highlight the text box when it has input focus and FocusHighlight is enabled."), Browsable(true)]
        public Color FocusHighlightColor
        {
            get => 
                this._MaskedTextBoxAdv.FocusHighlightColor;
            set => 
                this._MaskedTextBoxAdv.FocusHighlightColor = value;
        }

        [Category("Appearance"), Description("Indicates whether FocusHighlightColor is used as background color to highlight the text box when it has input focus."), Browsable(true), DefaultValue(false)]
        public bool FocusHighlightEnabled
        {
            get => 
                this._MaskedTextBoxAdv.FocusHighlightEnabled;
            set => 
                this._MaskedTextBoxAdv.FocusHighlightEnabled = value;
        }

        [Browsable(false)]
        public Color ForeColor
        {
            get => 
                this._MaskedTextBoxAdv.ForeColor;
            set => 
                this._MaskedTextBoxAdv.ForeColor = value;
        }

        [Description("Indicates whether the prompt characters in the input mask are hidden when the masked text box loses focus."), Browsable(true), DefaultValue(false)]
        public bool HidePromptOnLeave
        {
            get => 
                this._MaskedTextBoxAdv.HidePromptOnLeave;
            set => 
                this._MaskedTextBoxAdv.HidePromptOnLeave = value;
        }

        [Browsable(true), Description("Indicates the Input Method Editor (IME) mode of the control."), DefaultValue(-1)]
        public System.Windows.Forms.ImeMode ImeMode
        {
            get => 
                this._MaskedTextBoxAdv.ImeMode;
            set => 
                this._MaskedTextBoxAdv.ImeMode = value;
        }

        [Description("Indicates the text insertion mode of the masked text box control."), Browsable(true), DefaultValue(0)]
        public System.Windows.Forms.InsertKeyMode InsertKeyMode
        {
            get => 
                this._MaskedTextBoxAdv.InsertKeyMode;
            set => 
                this._MaskedTextBoxAdv.InsertKeyMode = value;
        }

        [DefaultValue((string) null), Description("Indicates the input mask to use at run time."), Browsable(true)]
        public string Mask
        {
            get => 
                this._MaskedTextBoxAdv.Mask;
            set => 
                this._MaskedTextBoxAdv.Mask = value;
        }

        [DefaultValue((string) null), Description("Indicates the character to be displayed in substitute for user input."), Browsable(true)]
        public char PasswordChar
        {
            get => 
                this._MaskedTextBoxAdv.PasswordChar;
            set => 
                this._MaskedTextBoxAdv.PasswordChar = value;
        }

        [Browsable(true), DefaultValue('_'), Description("Indicates the character used to represent the absence of user input.")]
        public char PromptChar
        {
            get => 
                this._MaskedTextBoxAdv.PromptChar;
            set => 
                this._MaskedTextBoxAdv.PromptChar = value;
        }

        [Description("Indicates the parsing of user input should stop after the first invalid character is reached."), Browsable(true), DefaultValue(false)]
        public bool RejectInputOnFirstFailure
        {
            get => 
                this._MaskedTextBoxAdv.RejectInputOnFirstFailure;
            set => 
                this._MaskedTextBoxAdv.RejectInputOnFirstFailure = value;
        }

        [DefaultValue(true), Browsable(true), Description("Indicates how an input character that matches the prompt character should be handled.")]
        public bool ResetOnPrompt
        {
            get => 
                this._MaskedTextBoxAdv.ResetOnPrompt;
            set => 
                this._MaskedTextBoxAdv.ResetOnPrompt = value;
        }

        [Browsable(true), Description("Indicates how a space input character should be handled."), DefaultValue(true)]
        public bool ResetOnSpace
        {
            get => 
                this._MaskedTextBoxAdv.ResetOnSpace;
            set => 
                this._MaskedTextBoxAdv.ResetOnSpace = value;
        }

        [Description("Indicates the control's elements are aligned to support locales using right-to-left fonts."), Browsable(true), DefaultValue(2)]
        public System.Windows.Forms.RightToLeft RightToLeft
        {
            get => 
                this._MaskedTextBoxAdv.RightToLeft;
            set => 
                this._MaskedTextBoxAdv.RightToLeft = value;
        }

        [DefaultValue(true), Browsable(true), Description("Indicates the user is allowed to reenter literal values.")]
        public bool SkipLiterals
        {
            get => 
                this._MaskedTextBoxAdv.SkipLiterals;
            set => 
                this._MaskedTextBoxAdv.SkipLiterals = value;
        }

        [Browsable(false)]
        public string Text
        {
            get => 
                this._MaskedTextBoxAdv.Text;
            set => 
                this._MaskedTextBoxAdv.Text = value;
        }

        [DefaultValue(0), Description("Indicates how text is aligned in a masked text box control."), Browsable(true)]
        public HorizontalAlignment TextAlign
        {
            get => 
                this._MaskedTextBoxAdv.TextAlign;
            set => 
                this._MaskedTextBoxAdv.TextAlign = value;
        }

        [Description("Indicates whether literals and prompt characters are included in the formatted string."), DefaultValue(2), Browsable(true)]
        public MaskFormat TextMaskFormat
        {
            get => 
                this._MaskedTextBoxAdv.TextMaskFormat;
            set => 
                this._MaskedTextBoxAdv.TextMaskFormat = value;
        }

        [DefaultValue(false), Description("Indicates whether the operating system-supplied password character should be used."), Browsable(true)]
        public bool UseSystemPasswordChar
        {
            get => 
                this._MaskedTextBoxAdv.UseSystemPasswordChar;
            set => 
                this._MaskedTextBoxAdv.UseSystemPasswordChar = value;
        }

        [Description("Indicates the data type used to verify the data input by the user."), Browsable(false), DefaultValue((string) null)]
        public System.Type ValidatingType
        {
            get => 
                this._MaskedTextBoxAdv.ValidatingType;
            set => 
                this._MaskedTextBoxAdv.ValidatingType = value;
        }

        [Category("Behavior"), Browsable(true), DefaultValue(0), Description("Indicates watermark hiding behaviour.")]
        public eWatermarkBehavior WatermarkBehavior
        {
            get => 
                this._MaskedTextBoxAdv.WatermarkBehavior;
            set => 
                this._MaskedTextBoxAdv.WatermarkBehavior = value;
        }

        [Description("Indicates watermark text color."), Browsable(true), Category("Appearance")]
        public Color WatermarkColor
        {
            get => 
                this._MaskedTextBoxAdv.WatermarkColor;
            set => 
                this._MaskedTextBoxAdv.WatermarkColor = value;
        }

        [DefaultValue(true), Browsable(true), Description("Indicates whether watermark text is displayed when control is empty.")]
        public virtual bool WatermarkEnabled
        {
            get => 
                this._MaskedTextBoxAdv.WatermarkEnabled;
            set => 
                this._MaskedTextBoxAdv.WatermarkEnabled = value;
        }

        [Category("Appearance"), DefaultValue((string) null), Description("Indicates watermark font."), Browsable(true)]
        public Font WatermarkFont
        {
            get => 
                this._MaskedTextBoxAdv.WatermarkFont;
            set => 
                this._MaskedTextBoxAdv.WatermarkFont = value;
        }

        [Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Browsable(true), DefaultValue(""), Description("Indicates watermark text displayed inside of the control when Text is not set and control does not have input focus."), Localizable(true), Category("Appearance")]
        public string WatermarkText
        {
            get => 
                this._MaskedTextBoxAdv.WatermarkText;
            set => 
                this._MaskedTextBoxAdv.WatermarkText = value;
        }

        [Browsable(false)]
        public bool OwnerPaintCell =>
            true;
    }
}

