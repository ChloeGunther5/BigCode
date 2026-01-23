namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Security.Permissions;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(DataGridViewTextBoxDropDownColumn), "Controls.TextBoxDropDown.ico"), ComVisible(false), ToolboxItem(false)]
    public class DataGridViewTextBoxDropDownColumn : DataGridViewTextBoxColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<CancelEventArgs> ButtonClearClick;
        private EventHandler<EventArgs> ButtonCustomClick;
        private EventHandler<EventArgs> ButtonCustom2Click;
        private EventHandler<CancelEventArgs> ButtonDropDownClick;
        private FastReport.DevComponents.DotNetBar.Controls.TextBoxDropDown _TextBoxDropDown;
        private Bitmap _CellBitmap;
        private bool _DisplayControlForCurrentCellOnly;

        [Description("Occurs right before a TextBoxDropDown Cell is painted.")]
        public event EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;

        [Description("Occurs when Clear button is clicked and allows you to cancel the default action performed by the button.")]
        public event EventHandler<CancelEventArgs> ButtonClearClick;

        [Description("Occurs when ButtonCustom2 control is clicked.")]
        public event EventHandler<EventArgs> ButtonCustom2Click;

        [Description("Occurs when ButtonCustom control is clicked.")]
        public event EventHandler<EventArgs> ButtonCustomClick;

        [Description("Occurs when Drop-Down button is clicked and allows you to cancel showing of the popup.")]
        public event EventHandler<CancelEventArgs> ButtonDropDownClick;

        public DataGridViewTextBoxDropDownColumn();
        public void AppendText(string text);
        public void Clear();
        public void ClearUndo();
        public override object Clone();
        [UIPermission(SecurityAction.Demand, Clipboard=UIPermissionClipboard.OwnClipboard)]
        public void Copy();
        public void Cut();
        public void DeselectAll();
        protected override void Dispose(bool disposing);
        internal void DoButtonClearClick(object sender, CancelEventArgs e);
        internal void DoButtonCustom2Click(object sender, EventArgs e);
        internal void DoButtonCustomClick(object sender, EventArgs e);
        internal void DoButtonDropDownClick(object sender, CancelEventArgs e);
        internal Bitmap GetCellBitmap(Rectangle cellBounds);
        public char GetCharFromPosition(Point pt);
        public int GetCharIndexFromPosition(Point pt);
        public int GetFirstCharIndexFromLine(int lineNumber);
        public int GetFirstCharIndexOfCurrentLine();
        public int GetLineFromCharIndex(int index);
        public virtual Point GetPositionFromCharIndex(int index);
        internal void OnBeforeCellPaint(int rowIndex, int columnIndex);
        [UIPermission(SecurityAction.Demand, Clipboard=UIPermissionClipboard.OwnClipboard)]
        public void Paste();
        public void Paste(string text);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor();
        public void Select(int start, int length);
        public void SelectAll();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor();
        public void Undo();

        [Browsable(false)]
        internal FastReport.DevComponents.DotNetBar.Controls.TextBoxDropDown TextBoxDropDown { get; }

        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Localizable(true), Description("Indicates custom StringCollection to use when the AutoCompleteSource property is set to CustomSource.")]
        public AutoCompleteStringCollection AutoCompleteCustomSource { get; set; }

        [Browsable(true), EditorBrowsable(EditorBrowsableState.Always), DefaultValue(0), Description("Gets or sets an option that controls how automatic completion works for the TextBox.")]
        public System.Windows.Forms.AutoCompleteMode AutoCompleteMode { get; set; }

        [EditorBrowsable(EditorBrowsableState.Always), Browsable(true), DefaultValue(0x80), TypeConverter(typeof(TextBoxAutoCompleteSourceConverter)), Description("Gets or sets a value specifying the source of complete strings used for automatic completion.")]
        public System.Windows.Forms.AutoCompleteSource AutoCompleteSource { get; set; }

        [Browsable(false)]
        public Color BackColor { get; set; }

        [Description("Gets or sets control background style."), Browsable(true), Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackgroundStyle { get; }

        [Category("Buttons"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Describes the settings for the button that clears the content of the control when clicked.")]
        public InputButtonSettings ButtonClear { get; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom { get; }

        [Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom2 { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Buttons"), Description("Describes the settings for the button that shows drop-down when clicked.")]
        public InputButtonSettings ButtonDropDown { get; }

        [Category("Behavior"), Browsable(true), Description("Indicates whether the TextBox control modifies the case of characters as they are typed."), DefaultValue(0)]
        public System.Windows.Forms.CharacterCasing CharacterCasing { get; set; }

        [Browsable(true), Description("Indicates whether the control will be displayed for the current cell only."), DefaultValue(true), Category("Appearance")]
        public bool DisplayControlForCurrentCellOnly { get; set; }

        [Description("Indicates reference of the control that will be displayed on popup that is shown when the drop-down button is clicked."), DefaultValue((string) null)]
        public Control DropDownControl { get; set; }

        [Category("Behavior"), DefaultValue(true), Browsable(true), Description("Indicates whether the control can respond to user interaction.")]
        public bool Enabled { get; set; }

        [Browsable(true), Category("Appearance"), Description("Indicates color used as background color to highlight the text box when it has input focus and FocusHighlight is enabled.")]
        public Color FocusHighlightColor { get; set; }

        [Browsable(true), DefaultValue(false), Category("Appearance"), Description("Indicates whether FocusHighlightColor is used as background color to highlight the text box when it has input focus.")]
        public bool FocusHighlightEnabled { get; set; }

        [Browsable(false)]
        public Color ForeColor { get; set; }

        [Browsable(true), DefaultValue(true), Category("Behavior"), Description("Gets or sets a value indicating whether the selected text in the text box control remains highlighted when the control loses focus.")]
        public bool HideSelection { get; set; }

        [Description("Indicates the Input Method Editor (IME) mode of the control."), Browsable(true), DefaultValue(-1)]
        public System.Windows.Forms.ImeMode ImeMode { get; set; }

        [Localizable(true), Category("Behavior"), DefaultValue(0x7fff), Description("Gets or sets the maximum number of characters the user can type or paste into the text box control.")]
        public int MaxLength { get; set; }

        [Browsable(true), DefaultValue((string) null), Description("Indicates the character to be displayed in substitute for user input.")]
        public char PasswordChar { get; set; }

        [Description("Indicates the control's elements are aligned to support locales using right-to-left fonts."), DefaultValue(2), Browsable(true)]
        public System.Windows.Forms.RightToLeft RightToLeft { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Category("Appearance"), Browsable(false), Description("Gets or sets a value indicating the currently selected text in the control.")]
        public virtual string SelectedText { get; set; }

        [Browsable(false), Category("Appearance"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Description("Gets or sets the number of characters selected in the text box.")]
        public int SelectionLength { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), Category("Appearance"), Description("Gets or sets the starting point of text selected in the text box.")]
        public int SelectionStart { get; set; }

        [Browsable(false)]
        public string Text { get; set; }

        [DefaultValue(0), Browsable(true), Description("Indicates how text is aligned in a masked text box control.")]
        public HorizontalAlignment TextAlign { get; set; }

        [Browsable(false)]
        public virtual int TextLength { get; }

        [Browsable(true), DefaultValue(false), Description("Indicates whether the operating system-supplied password character should be used.")]
        public bool UseSystemPasswordChar { get; set; }

        [Browsable(true), Description("Indicates watermark hiding behaviour."), DefaultValue(0), Category("Behavior")]
        public eWatermarkBehavior WatermarkBehavior { get; set; }

        [Description("Indicates watermark text color."), Browsable(true), Category("Appearance")]
        public Color WatermarkColor { get; set; }

        [DefaultValue(true), Browsable(true), Description("Indicates whether watermark text is displayed when control is empty.")]
        public virtual bool WatermarkEnabled { get; set; }

        [Description("Indicates watermark font."), Browsable(true), Category("Appearance"), DefaultValue((string) null)]
        public Font WatermarkFont { get; set; }

        [Browsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), DefaultValue(""), Localizable(true), Category("Appearance"), Description("Indicates watermark text displayed inside of the control when Text is not set and control does not have input focus.")]
        public string WatermarkText { get; set; }

        [Browsable(false)]
        public bool OwnerPaintCell { get; }
    }
}

