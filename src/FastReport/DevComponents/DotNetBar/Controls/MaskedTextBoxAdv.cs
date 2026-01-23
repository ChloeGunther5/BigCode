namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.TextMarkup;
    using FastReport.DevComponents.Editors;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Globalization;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(MaskedTextBoxAdv), "Controls.MaskedTextBoxAdv.ico"), Designer("FastReport.DevComponents.DotNetBar.Design.MaskedTextBoxAdvDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), ToolboxItem(true), DefaultBindingProperty("Text"), DefaultEvent("MaskInputRejected"), DefaultProperty("Mask")]
    public class MaskedTextBoxAdv : PopupItemControl, IInputButtonControl, ICommandSource
    {
        private System.Windows.Forms.MaskedTextBox _MaskedTextBox;
        private ButtonItem _PopupItem;
        private static string _DropDownItemContainerName;
        private static string _DropDownControlContainerName;
        private Color _FocusHighlightColor;
        private bool _FocusHighlightEnabled;
        private string _WatermarkText;
        private Font _WatermarkFont;
        private Color _WatermarkColor;
        private CancelEventHandler ButtonClearClick;
        private CancelEventHandler ButtonDropDownClick;
        private EventHandler ButtonCustomClick;
        private EventHandler ButtonCustom2Click;
        private EventHandler IsOverwriteModeChanged;
        private EventHandler MaskChanged;
        private MaskInputRejectedEventHandler MaskInputRejected;
        private EventHandler TextAlignChanged;
        private TypeValidationEventHandler TypeValidationCompleted;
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
        private Control _DropDownControl;
        private bool _WatermarkEnabled;
        private eWatermarkBehavior _WatermarkBehavior;
        private BodyElement _TextMarkup;
        private ICommand _Command;
        private object _CommandParameter;

        public event CancelEventHandler ButtonClearClick;

        public event EventHandler ButtonCustom2Click;

        public event EventHandler ButtonCustomClick;

        public event CancelEventHandler ButtonDropDownClick;

        [Description("Occurs after the insert mode has changed")]
        public event EventHandler IsOverwriteModeChanged;

        [Description("Occurs after the input mask is changed.")]
        public event EventHandler MaskChanged;

        [Description("Occurs when the user's input or assigned character does not match the corresponding format element of the input mask."), Category("Behavior")]
        public event MaskInputRejectedEventHandler MaskInputRejected;

        [Description("Occurs when the text alignment is changed.")]
        public event EventHandler TextAlignChanged;

        [Category("Focus"), Description("Occurs when MaskedTextBox has finished parsing the current value using the ValidatingType property.")]
        public event TypeValidationEventHandler TypeValidationCompleted;

        static MaskedTextBoxAdv();
        public MaskedTextBoxAdv();
        public MaskedTextBoxAdv(System.ComponentModel.MaskedTextProvider maskedTextProvider);
        public MaskedTextBoxAdv(string mask);
        protected virtual void ApplyButtonSettings(InputButtonSettings buttonSettings, VisualButton button);
        private void ButtonGroupArrangeInvalid(object sender, EventArgs e);
        private void ButtonGroupRenderInvalid(object sender, EventArgs e);
        private void ButtonGroupRenderMouseHover(object sender, EventArgs e);
        private void ClearButtonClick(object sender, EventArgs e);
        public void CloseDropDown();
        protected virtual VisualItem CreateButton(InputButtonSettings buttonSettings);
        private void CreateButtonGroup();
        private VisualItem[] CreateOrderedButtonList();
        private PaintInfo CreatePaintInfo(Graphics g);
        protected override PopupItem CreatePopupItem();
        protected virtual SortedList CreateSortedButtonList();
        private void CustomButton2Click(object sender, MouseEventArgs e);
        private void CustomButtonClick(object sender, MouseEventArgs e);
        protected override void Dispose(bool disposing);
        private void DropDownButtonMouseDown(object sender, MouseEventArgs e);
        private void DropDownPopupClose(object sender, EventArgs e);
        protected virtual void ExecuteCommand();
        void IInputButtonControl.InputButtonSettingsChanged(InputButtonSettings inputButtonSettings);
        private ElementStyle GetBackgroundStyle(out bool disposeStyle);
        private Rectangle GetButtonsRenderBounds(ElementStyle style);
        private MarkupDrawContext GetMarkupDrawContext(Graphics g);
        public override Size GetPreferredSize(Size proposedSize);
        private Rectangle GetWatermarkBounds();
        private void InitControl();
        private void MarkupTextChanged();
        private void MaskedTextBoxIsOverwriteModeChanged(object sender, EventArgs e);
        private void MaskedTextBoxMaskChanged(object sender, EventArgs e);
        private void MaskedTextBoxMaskInputRejected(object sender, MaskInputRejectedEventArgs e);
        private void MaskedTextBoxSizeChanged(object sender, EventArgs e);
        private void MaskedTextBoxTextAlignChanged(object sender, EventArgs e);
        private void MaskedTextBoxTextChanged(object sender, EventArgs e);
        private void MaskedTextBoxTypeValidationCompleted(object sender, TypeValidationEventArgs e);
        protected override void OnBackColorChanged(EventArgs e);
        protected virtual void OnButtonClearClick(CancelEventArgs e);
        protected virtual void OnButtonCustom2Click(EventArgs e);
        protected virtual void OnButtonCustomClick(EventArgs e);
        protected virtual void OnButtonDropDownClick(CancelEventArgs e);
        protected virtual void OnCommandChanged();
        protected override void OnFontChanged(EventArgs e);
        protected override void OnForeColorChanged(EventArgs e);
        protected override void OnGotFocus(EventArgs e);
        protected virtual void OnInputButtonSettingsChanged(InputButtonSettings inputButtonSettings);
        protected virtual void OnIsOverwriteModeChanged(EventArgs e);
        protected virtual void OnMaskChanged(EventArgs e);
        protected virtual void OnMaskInputRejected(MaskInputRejectedEventArgs e);
        protected override void OnMouseDown(MouseEventArgs e);
        protected override void OnMouseHover(EventArgs e);
        protected override void OnMouseLeave(EventArgs e);
        protected override void OnMouseMove(MouseEventArgs e);
        protected override void OnMouseUp(MouseEventArgs e);
        protected override void OnPaint(PaintEventArgs e);
        protected override void OnResize(EventArgs e);
        protected override void OnRightToLeftChanged(EventArgs e);
        protected virtual void OnTextAlignChanged(EventArgs e);
        protected virtual void OnTypeValidationCompleted(TypeValidationEventArgs e);
        protected virtual void OnVisualPropertyChanged();
        private void PaintButtons(Graphics g);
        public override void PerformClick();
        protected override void RecalcSize();
        protected virtual void RecreateButtons();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor();
        private void ResizeMarkup();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeBackColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeCulture();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor();
        public void ShowDropDown();
        public override string ToString();
        private void UpdateButtons();
        private void UpdateLayout();
        private void UpdateLayout(PaintInfo p);
        public object ValidateText();
        private void VisualPropertyChanged(object sender, EventArgs e);

        [Browsable(true), DefaultValue(false), Category("Appearance"), Description("Indicates whether FocusHighlightColor is used as background color to highlight text box when it has input focus.")]
        public bool FocusHighlightEnabled { get; set; }

        [Browsable(true), Description("Indicates color used as background color to highlight text box when it has input focus and focus highlight is enabled."), Category("Appearance")]
        public Color FocusHighlightColor { get; set; }

        [Category("Style"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Gets or sets control background style.")]
        public ElementStyle BackgroundStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the button that shows drop-down when clicked.")]
        public InputButtonSettings ButtonDropDown { get; }

        [Description("Describes the settings for the button that clears the content of the control when clicked."), Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonClear { get; }

        [Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonCustom { get; }

        [Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonCustom2 { get; }

        internal VisualGroup ButtonGroup { get; }

        public override Color BackColor { get; set; }

        [DefaultValue((string) null), Description("Indicates reference of the control that will be displayed on popup that is shown when drop-down button is clicked.")]
        public Control DropDownControl { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public SubItemsCollection DropDownItems { get; }

        private bool RenderButtons { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public System.Windows.Forms.MaskedTextBox MaskedTextBox { get; }

        [DefaultValue(true), Description("Indicates whether watermark text is displayed when control is empty.")]
        public virtual bool WatermarkEnabled { get; set; }

        [Category("Appearance"), Browsable(true), DefaultValue(""), Localizable(true), Description("Indicates watermark text displayed inside of the control when Text is not set and control does not have input focus."), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string WatermarkText { get; set; }

        [Browsable(true), Description("Indicates watermark font."), Category("Appearance"), DefaultValue((string) null)]
        public Font WatermarkFont { get; set; }

        [Description("Indicates watermark text color."), Browsable(true), Category("Appearance")]
        public Color WatermarkColor { get; set; }

        [DefaultValue(0), Description("Indicates watermark hiding behaviour."), Category("Behavior")]
        public eWatermarkBehavior WatermarkBehavior { get; set; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether PromptChar can be entered as valid data by the user")]
        public bool AllowPromptAsInput { get; set; }

        [RefreshProperties(RefreshProperties.Repaint), DefaultValue(false), Category("Behavior"), Description("Indicates whether the MaskedTextBox control accepts characters outside of the ASCII character set")]
        public bool AsciiOnly { get; set; }

        [Category("Behavior"), Description("Indicates whether the masked text box control raises the system beep for each user key stroke that it rejects"), DefaultValue(false)]
        public bool BeepOnError { get; set; }

        [Description("Indicates culture information associated with the masked text box."), Category("Behavior"), RefreshProperties(RefreshProperties.Repaint)]
        public CultureInfo Culture { get; set; }

        [Category("Behavior"), DefaultValue(2), Description("Indicates a value that determines whether literals and prompt characters are copied to the clipboard"), RefreshProperties(RefreshProperties.Repaint)]
        public MaskFormat CutCopyMaskFormat { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public IFormatProvider FormatProvider { get; set; }

        [Category("Behavior"), Description("Indicates whether the prompt characters in the input mask are hidden when the masked text box loses focus."), RefreshProperties(RefreshProperties.Repaint), DefaultValue(false)]
        public bool HidePromptOnLeave { get; set; }

        [Category("Behavior"), DefaultValue(0), Description("Indicates text insertion mode of the masked text box control.")]
        public System.Windows.Forms.InsertKeyMode InsertKeyMode { get; set; }

        [Category("Behavior"), Editor("FastReport.DevComponents.DotNetBar.Design.MaskAdvPropertyEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("Indicates input mask to use at run time."), MergableProperty(false), RefreshProperties(RefreshProperties.Repaint), DefaultValue(""), Localizable(true)]
        public string Mask { get; set; }

        [Browsable(false)]
        public bool MaskCompleted { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public System.ComponentModel.MaskedTextProvider MaskedTextProvider { get; }

        [Browsable(false)]
        public bool MaskFull { get; }

        [Category("Behavior"), DefaultValue('\0'), RefreshProperties(RefreshProperties.Repaint), Description("Indicates character to be displayed in substitute for user input.")]
        public char PasswordChar { get; set; }

        [Description("Indicates character used to represent the absence of user input in MaskedTextBox."), Category("Appearance"), Localizable(true), DefaultValue('_'), RefreshProperties(RefreshProperties.Repaint)]
        public char PromptChar { get; set; }

        [Description("Indicates whether text in control is read only."), DefaultValue(false), Category("Behavior")]
        public bool ReadOnly { get; set; }

        [Description("Indicates whether the parsing of user input should stop after the first invalid character is reached."), Category("Behavior"), DefaultValue(false)]
        public bool RejectInputOnFirstFailure { get; set; }

        [Description("Indicates value that determines how an input character that matches the prompt character should be handled."), DefaultValue(true), Category("Behavior")]
        public bool ResetOnPrompt { get; set; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates value that determines how a space input character should be handled.")]
        public bool ResetOnSpace { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual string SelectedText { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public virtual int SelectionLength { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionStart { get; set; }

        [Description("Indicates whether the defined shortcuts are enabled."), Category("Behavior"), DefaultValue(true)]
        public virtual bool ShortcutsEnabled { get; set; }

        [Category("CatBehavior"), Description("MaskedTextBoxSkipLiterals"), DefaultValue(true)]
        public bool SkipLiterals { get; set; }

        [Editor("System.Windows.Forms.Design.MaskedTextBoxTextEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), DefaultValue("Indicates text as it is currently displayed to the user"), Bindable(true), RefreshProperties(RefreshProperties.Repaint), Category("Appearance"), Localizable(true)]
        public override string Text { get; set; }

        [DefaultValue(0), Localizable(true), Description("Indicates how text is aligned in a masked text box control."), Category("Appearance")]
        public HorizontalAlignment TextAlign { get; set; }

        [Browsable(false)]
        public virtual int TextLength { get; }

        [DefaultValue(2), RefreshProperties(RefreshProperties.Repaint), Category("Behavior"), Description("Indicates a value that determines whether literals and prompt characters are included in the formatted string.")]
        public MaskFormat TextMaskFormat { get; set; }

        [Category("Behavior"), RefreshProperties(RefreshProperties.Repaint), DefaultValue(false), Description("Indicates whether the operating system-supplied password character should be used")]
        public bool UseSystemPasswordChar { get; set; }

        [DefaultValue((string) null), Browsable(false)]
        public Type ValidatingType { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), EditorBrowsable(EditorBrowsableState.Advanced)]
        public int PreferredHeight { get; }

        [Description("Indicates the command assigned to the item."), Category("Commands"), DefaultValue((string) null)]
        public FastReport.DevComponents.DotNetBar.Command Command { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        ICommand ICommandSource.Command { get; set; }

        [Description("Indicates user defined data value that can be passed to the command when it is executed."), DefaultValue((string) null), Category("Commands"), Browsable(true), TypeConverter(typeof(StringConverter)), Localizable(true)]
        public object CommandParameter { get; set; }

        private class MaskedTextBoxInternal : MaskedTextBox
        {
            private bool _IgnoreFocus;
            private bool _Focused;
            private Color _LastBackColor;

            public MaskedTextBoxInternal();
            private void DrawWatermark();
            protected override void OnTextChanged(EventArgs e);
            protected override void WndProc(ref Message m);

            private bool RenderWatermark { get; }

            private FastReport.DevComponents.DotNetBar.Controls.MaskedTextBoxAdv MaskedTextBoxAdv { get; }
        }
    }
}

