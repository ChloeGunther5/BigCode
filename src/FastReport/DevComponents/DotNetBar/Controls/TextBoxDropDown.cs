namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Editors;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Security.Permissions;
    using System.Windows.Forms;

    [DefaultEvent("TextChanged"), DefaultProperty("Text"), DefaultBindingProperty("Text"), ToolboxBitmap(typeof(TextBoxDropDown), "Controls.TextBoxDropDown.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.TextBoxDropDownDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true)]
    public class TextBoxDropDown : PopupItemControl, IInputButtonControl, ICommandSource
    {
        private TextBoxX _TextBox;
        private ButtonItem _PopupItem;
        private static string _DropDownItemContainerName;
        private static string _DropDownControlContainerName;
        private Color _FocusHighlightColor;
        private bool _FocusHighlightEnabled;
        private CancelEventHandler ButtonClearClick;
        private CancelEventHandler ButtonDropDownClick;
        private EventHandler ButtonCustomClick;
        private EventHandler ButtonCustom2Click;
        private EventHandler TextAlignChanged;
        private EventHandler ModifiedChanged;
        private CancelEventHandler BeforePopupOpen;
        private bool _AutoSelectAll;
        private Color _OldBackColor;
        private ElementStyle _BackgroundStyle;
        private InputButtonSettings _ButtonDropDown;
        private InputButtonSettings _ButtonClear;
        private InputButtonSettings _ButtonCustom;
        private InputButtonSettings _ButtonCustom2;
        private VisualGroup _ButtonGroup;
        private bool _MouseOver;
        private bool _InternalSizeUpdate;
        private Control _PreviousDropDownControlParent;
        private bool _ShowingPopup;
        private DateTime _CloseTime;
        private bool _AutoFocusDropDownControl;
        private Control _DropDownControl;
        private bool _InternalReadOnly;
        private ICommand _Command;
        private object _CommandParameter;

        [Description("Occurs before the popup is opened and it allows canceling of popup by setting CancelEventArgs.Cancel=true.")]
        public event CancelEventHandler BeforePopupOpen;

        public event CancelEventHandler ButtonClearClick;

        public event EventHandler ButtonCustom2Click;

        public event EventHandler ButtonCustomClick;

        public event CancelEventHandler ButtonDropDownClick;

        public event EventHandler ModifiedChanged;

        [Description("Occurs when the text alignment is changed.")]
        public event EventHandler TextAlignChanged;

        static TextBoxDropDown();
        public TextBoxDropDown();
        public void AppendText(string text);
        protected virtual void ApplyButtonSettings(InputButtonSettings buttonSettings, VisualButton button);
        private void ButtonGroupArrangeInvalid(object sender, EventArgs e);
        private void ButtonGroupRenderInvalid(object sender, EventArgs e);
        private void ButtonGroupResetMouseHover(object sender, EventArgs e);
        public void Clear();
        private void ClearButtonClick();
        private void ClearButtonClick(object sender, EventArgs e);
        private void ClearButtonMouseUp(object sender, EventArgs e);
        public void ClearUndo();
        public void CloseDropDown();
        [UIPermission(SecurityAction.Demand, Clipboard=UIPermissionClipboard.OwnClipboard)]
        public void Copy();
        protected virtual VisualItem CreateButton(InputButtonSettings buttonSettings);
        private void CreateButtonGroup();
        private VisualItem[] CreateOrderedButtonList();
        private PaintInfo CreatePaintInfo(Graphics g);
        protected override PopupItem CreatePopupItem();
        protected virtual SortedList CreateSortedButtonList();
        private void CustomButton2Click(object sender, EventArgs e);
        private void CustomButton2MouseUp(object sender, MouseEventArgs e);
        private void CustomButtonClick(object sender, EventArgs e);
        private void CustomButtonMouseUp(object sender, MouseEventArgs e);
        public void Cut();
        public void DeselectAll();
        protected override void Dispose(bool disposing);
        private void DropDownButtonClick(object sender, EventArgs e);
        private void DropDownButtonMouseDown(object sender, MouseEventArgs e);
        private void DropDownPopupClose(object sender, EventArgs e);
        protected virtual void ExecuteCommand();
        void IInputButtonControl.InputButtonSettingsChanged(InputButtonSettings inputButtonSettings);
        private ElementStyle GetBackgroundStyle(out bool disposeStyle);
        private Rectangle GetButtonsRenderBounds(ElementStyle style);
        public virtual char GetCharFromPosition(Point pt);
        public virtual int GetCharIndexFromPosition(Point pt);
        public int GetFirstCharIndexFromLine(int lineNumber);
        public int GetFirstCharIndexOfCurrentLine();
        public virtual int GetLineFromCharIndex(int index);
        public virtual Point GetPositionFromCharIndex(int index);
        public override Size GetPreferredSize(Size proposedSize);
        private void InitControl();
        private void InvokeShowDropDown();
        protected override void OnBackColorChanged(EventArgs e);
        protected virtual void OnBeforePopupOpen(CancelEventArgs e);
        protected override void OnBindingContextChanged(EventArgs e);
        protected virtual void OnButtonClearClick(CancelEventArgs e);
        protected virtual void OnButtonCustom2Click(EventArgs e);
        protected virtual void OnButtonCustomClick(EventArgs e);
        protected virtual void OnButtonDropDownClick(CancelEventArgs e);
        protected virtual void OnCommandChanged();
        protected virtual void OnDropDownControlChanged();
        protected override void OnEnabledChanged(EventArgs e);
        protected override void OnEnter(EventArgs e);
        protected override void OnFontChanged(EventArgs e);
        protected override void OnForeColorChanged(EventArgs e);
        protected override void OnGotFocus(EventArgs e);
        protected override void OnHandleCreated(EventArgs e);
        protected virtual void OnInputButtonSettingsChanged(InputButtonSettings inputButtonSettings);
        protected override void OnLeave(EventArgs e);
        protected virtual void OnModifiedChanged(EventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnRightToLeftChanged(EventArgs e);
        protected virtual void OnTextAlignChanged(EventArgs e);
        protected virtual void OnVisualPropertyChanged();
        private void PaintButtons(Graphics g);
        [UIPermission(SecurityAction.Demand, Clipboard=UIPermissionClipboard.OwnClipboard)]
        public void Paste();
        public void Paste(string text);
        public override void PerformClick();
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData);
        internal void ProcessMouseUpOnGroup();
        protected override void RecalcSize();
        protected virtual void RecreateButtons();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor();
        public void Select(int start, int length);
        public void SelectAll();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor();
        public void ShowDropDown();
        private void TextBoxKeyDown(object sender, KeyEventArgs e);
        private void TextBoxKeyPress(object sender, KeyPressEventArgs e);
        private void TextBoxModifiedChanged(object sender, EventArgs e);
        private void TextBoxSizeChanged(object sender, EventArgs e);
        private void TextBoxTextAlignChanged(object sender, EventArgs e);
        private void TextBoxTextChanged(object sender, EventArgs e);
        public override string ToString();
        public void Undo();
        private void UpdateButtons();
        private void UpdateLayout();
        private void UpdateLayout(PaintInfo p);
        private void VisualPropertyChanged(object sender, EventArgs e);

        [Description("Indicates whether all text is auto-selected when control gets input focus."), Category("Behavior"), DefaultValue(false)]
        public bool AutoSelectAll { get; set; }

        [Description("Indicates whether FocusHighlightColor is used as background color to highlight text box when it has input focus."), Browsable(true), Category("Appearance"), DefaultValue(false)]
        public bool FocusHighlightEnabled { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates color used as background color to highlight text box when it has input focus and focus highlight is enabled.")]
        public Color FocusHighlightColor { get; set; }

        [Category("Style"), Description("Gets or sets control background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackgroundStyle { get; }

        [Description("Describes the settings for the button that shows drop-down when clicked."), Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonDropDown { get; }

        [Description("Describes the settings for the button that clears the content of the control when clicked."), Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonClear { get; }

        [Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonCustom { get; }

        [Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonCustom2 { get; }

        internal VisualGroup ButtonGroup { get; }

        public override Color BackColor { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsPopupOpen { get; set; }

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether DropDownControl is automatically focused when popup is open.")]
        public bool AutoFocusDropDownControl { get; set; }

        [DefaultValue((string) null), Description("Indicates reference of the control that will be displayed on popup that is shown when drop-down button is clicked.")]
        public Control DropDownControl { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SubItemsCollection DropDownItems { get; }

        private bool RenderButtons { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TextBoxX TextBox { get; }

        internal bool InternalReadOnly { get; set; }

        [Description("Indicates whether watermark text is displayed when control is empty."), DefaultValue(true)]
        public virtual bool WatermarkEnabled { get; set; }

        [Description("Indicates watermark text displayed inside of the control when Text is not set and control does not have input focus."), Browsable(true), DefaultValue(""), Localizable(true), Category("Appearance"), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string WatermarkText { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates watermark font."), DefaultValue((string) null)]
        public Font WatermarkFont { get; set; }

        [Browsable(true), Description("Indicates watermark text color."), Category("Appearance")]
        public Color WatermarkColor { get; set; }

        [Description("Indicates watermark hiding behaviour."), DefaultValue(0), Category("Behavior")]
        public eWatermarkBehavior WatermarkBehavior { get; set; }

        [Category("Appearance"), Description("Indicates watermark image displayed inside of the control when Text is not set and control does not have input focus."), DefaultValue((string) null)]
        public Image WatermarkImage { get; set; }

        [Category("Appearance"), DefaultValue(0x10), Description("Indicates watermark image alignment.")]
        public ContentAlignment WatermarkImageAlignment { get; set; }

        [DefaultValue((string) null), Category("Commands"), Description("Indicates the command assigned to the item.")]
        public FastReport.DevComponents.DotNetBar.Command Command { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        ICommand ICommandSource.Command { get; set; }

        [Localizable(true), Browsable(true), DefaultValue((string) null), Category("Commands"), Description("Indicates user defined data value that can be passed to the command when it is executed."), TypeConverter(typeof(StringConverter))]
        public object CommandParameter { get; set; }

        [Category("Appearance"), DefaultValue("Indicates text as it is currently displayed to the user"), Bindable(true), RefreshProperties(RefreshProperties.Repaint), Localizable(true)]
        public override string Text { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), EditorBrowsable(EditorBrowsableState.Advanced), Browsable(false)]
        public int PreferredHeight { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), EditorBrowsable(EditorBrowsableState.Always), Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), Localizable(true), Description("Indicates custom StringCollection to use when the AutoCompleteSource property is set to CustomSource.")]
        public AutoCompleteStringCollection AutoCompleteCustomSource { get; set; }

        [DefaultValue(0), Description("Gets or sets an option that controls how automatic completion works for the TextBox."), Browsable(true), EditorBrowsable(EditorBrowsableState.Always)]
        public System.Windows.Forms.AutoCompleteMode AutoCompleteMode { get; set; }

        [DefaultValue(0x80), Description("Gets or sets a value specifying the source of complete strings used for automatic completion."), TypeConverter(typeof(TextBoxAutoCompleteSourceConverter)), Browsable(true), EditorBrowsable(EditorBrowsableState.Always)]
        public System.Windows.Forms.AutoCompleteSource AutoCompleteSource { get; set; }

        [DefaultValue(0), Category("Behavior"), Description("Indicates whether the TextBox control modifies the case of characters as they are typed.")]
        public System.Windows.Forms.CharacterCasing CharacterCasing { get; set; }

        [Description("Gets or sets the character used to mask characters of a password in a single-line TextBox control."), RefreshProperties(RefreshProperties.Repaint), Localizable(true), DefaultValue('\0'), Category("Behavior")]
        public char PasswordChar { get; set; }

        [DefaultValue(0), Description("Indicates how text is aligned in a TextBox control."), Category("Appearance"), Localizable(true)]
        public HorizontalAlignment TextAlign { get; set; }

        [DefaultValue(false), Category("Behavior"), Description("Gets or sets a value indicating whether the text in the TextBox control should appear as the default password character."), RefreshProperties(RefreshProperties.Repaint)]
        public bool UseSystemPasswordChar { get; set; }

        [Category("Behavior"), DefaultValue(true), Description("Gets or sets a value indicating whether the selected text in the text box control remains highlighted when the control loses focus.")]
        public bool HideSelection { get; set; }

        [DefaultValue(0x7fff), Category("Behavior"), Description("Gets or sets the maximum number of characters the user can type or paste into the text box control."), Localizable(true)]
        public virtual int MaxLength { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public bool Modified { get; set; }

        [DefaultValue(false), Description("Gets or sets a value indicating whether text in the text box is read-only."), RefreshProperties(RefreshProperties.Repaint), Category("Behavior")]
        public bool ReadOnly { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Description("Gets or sets a value indicating the currently selected text in the control."), Browsable(false), Category("Appearance")]
        public virtual string SelectedText { get; set; }

        [Category("Appearance"), Description("Gets or sets the number of characters selected in the text box."), Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public virtual int SelectionLength { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Description("Gets or sets the starting point of text selected in the text box."), Browsable(false), Category("Appearance")]
        public int SelectionStart { get; set; }

        [Browsable(false)]
        public virtual int TextLength { get; }
    }
}

