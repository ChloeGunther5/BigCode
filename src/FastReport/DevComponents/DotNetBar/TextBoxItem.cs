namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    [ToolboxItem(false), Designer("FastReport.DevComponents.DotNetBar.Design.TextBoxItemDesigner, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf"), DesignTimeVisible(false)]
    public class TextBoxItem : ImageItem, IPersonalizedMenuItem
    {
        private TextBoxItem.TextChangedEventHandler InputTextChanged;
        private KeyEventHandler KeyDown;
        private KeyPressEventHandler KeyPress;
        private KeyEventHandler KeyUp;
        private EventHandler ButtonCustomClick;
        private EventHandler ButtonCustom2Click;
        private TextBoxX m_TextBox;
        private bool m_MouseOver;
        private bool m_AlwaysShowCaption;
        private int m_TextBoxWidth;
        private eMenuVisibility m_MenuVisibility;
        private bool m_RecentlyUsed;
        private static RoundRectangleShapeDescriptor _MenuShape;
        private int _TextBoxHeight;
        private string _Caption;

        public event EventHandler ButtonCustom2Click;

        public event EventHandler ButtonCustomClick;

        public event TextBoxItem.TextChangedEventHandler InputTextChanged;

        public event KeyEventHandler KeyDown;

        public event KeyPressEventHandler KeyPress;

        public event KeyEventHandler KeyUp;

        static TextBoxItem();
        public TextBoxItem();
        public TextBoxItem(string sName);
        public TextBoxItem(string sName, string ItemText);
        public override BaseItem Copy();
        protected override void CopyToItem(BaseItem copy);
        private void CreateTextBox();
        private void CustomizeChanged();
        public override void Deserialize(ItemSerializationContext context);
        protected override void Dispose(bool disposing);
        protected virtual Font GetFont();
        private Size GetMaxImageSize();
        private eTextFormat GetStringFormat();
        private ElementStyle GetTextBoxElementStyle();
        public override void InternalKeyDown(KeyEventArgs objArg);
        public override void InternalMouseEnter();
        public override void InternalMouseLeave();
        protected internal override void OnAfterItemRemoved(BaseItem item);
        protected internal override void OnContainerChanged(object objOldContainer);
        protected override void OnDesignModeChanged();
        protected override void OnDisplayedChanged();
        protected override void OnEnabledChanged();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override void OnGotFocus();
        protected override void OnIsOnCustomizeDialogChanged();
        protected override void OnIsOnCustomizeMenuChanged();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override void OnLostFocus();
        protected override void OnTextChanged();
        protected internal override void OnVisibleChanged(bool newValue);
        public override void Paint(ItemPaintArgs pa);
        public override void RecalcSize();
        public override void ReleaseFocus();
        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor();
        protected internal override void Serialize(ItemSerializationContext context);
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor();
        private void TextBoxButtonCustom2Click(object sender, EventArgs e);
        private void TextBoxButtonCustomClick(object sender, EventArgs e);
        private void TextBoxClick(object sender, EventArgs e);
        private void TextBoxGotFocus(object sender, EventArgs e);
        private void TextBoxKeyDown(object sender, KeyEventArgs e);
        private void TextBoxKeyPress(object sender, KeyPressEventArgs e);
        private void TextBoxKeyUp(object sender, KeyEventArgs e);
        private void TextBoxLostFocus(object sender, EventArgs e);
        private void TextBoxMouseDown(object sender, MouseEventArgs e);
        private void TextBoxMouseEnter(object sender, EventArgs e);
        private void TextBoxMouseHover(object sender, EventArgs e);
        private void TextBoxMouseLeave(object sender, EventArgs e);
        private void TextBoxMouseUp(object sender, MouseEventArgs e);
        private void TextBoxTextChanged(object sender, EventArgs e);
        private void UpdateControlLocation();

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never), DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Rectangle Bounds { get; set; }

        [Category("Behavior"), DefaultValue(false), Browsable(true), DevCoBrowsable(true), Description("Indicates whether item caption is always shown.")]
        public bool AlwaysShowCaption { get; set; }

        [DefaultValue(0x40), Category("Layout"), Description("Indicates the Width of the Text Box part of the item."), DevCoBrowsable(true), Browsable(true)]
        public int TextBoxWidth { get; set; }

        [Description("Indicates explicit height of TextBox."), DefaultValue(0), Category("Layout")]
        public int TextBoxHeight { get; set; }

        [DefaultValue(false), Category("Behavior"), Description("Gets or sets a value indicating whether the text in the TextBox control should appear as the default password character."), RefreshProperties(RefreshProperties.Repaint)]
        public bool UseSystemPasswordChar { get; set; }

        [Description("Gets or sets the character used to mask characters of a password in a single-line TextBox control."), Localizable(true), RefreshProperties(RefreshProperties.Repaint), Category("Behavior"), DefaultValue('\0')]
        public char PasswordChar { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false), Obsolete("Please use Text property instead to access TextBox text.")]
        public virtual string ControlText { get; set; }

        [Browsable(true), DefaultValue(""), Category("Appearance"), Description("The text contained in the text box that user can edit.")]
        public override string Text { get; set; }

        [Localizable(true), Category("Appearance"), Description("Indicates the item Caption displayed next to the text input."), DefaultValue("")]
        public string Caption { get; set; }

        [Browsable(false)]
        public System.Windows.Forms.TextBox TextBox { get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionStart { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public int SelectionLength { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedText { get; set; }

        [Description("Indicates maximum number of characters the user can type or paste into the text box control. "), DefaultValue(0x7fff)]
        public int MaxLength { get; set; }

        [Description("Indicates item's visibility when on pop-up menu."), Browsable(true), DevCoBrowsable(true), Category("Appearance"), DefaultValue(0)]
        public eMenuVisibility MenuVisibility { get; set; }

        [Browsable(false), DefaultValue(false)]
        public bool RecentlyUsed { get; set; }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public override bool IsWindowed { get; }

        [DefaultValue(true), Description("Indicates whether watermark text is displayed when control is empty.")]
        public virtual bool WatermarkEnabled { get; set; }

        [Category("Appearance"), DefaultValue((string) null), Description("Indicates watermark image displayed inside of the control when Text is not set and control does not have input focus.")]
        public Image WatermarkImage { get; set; }

        [DefaultValue(0x10), Category("Appearance"), Description("Indicates watermark image alignment.")]
        public ContentAlignment WatermarkImageAlignment { get; set; }

        [Localizable(true), DefaultValue(""), Browsable(true), Category("Appearance"), Description("Indicates watermark text displayed inside of the control when Text is not set and control does not have input focus."), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string WatermarkText { get; set; }

        [Browsable(true), Category("Appearance"), Description("Indicates watermark font."), DefaultValue((string) null)]
        public Font WatermarkFont { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates watermark text color.")]
        public Color WatermarkColor { get; set; }

        [DefaultValue(0), Category("Behavior"), Description("Indicates watermark hiding behaviour.")]
        public eWatermarkBehavior WatermarkBehavior { get; set; }

        [DefaultValue(false), Browsable(true), Category("Appearance"), Description("Indicates whether FocusHighlightColor is used as background color to highlight text box when it has input focus.")]
        public bool FocusHighlightEnabled { get; set; }

        [Browsable(true), Category("Appearance"), Description("Indicates color used as background color to highlight text box when it has input focus and focus highlight is enabled.")]
        public Color FocusHighlightColor { get; set; }

        [RefreshProperties(RefreshProperties.All), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), ParenthesizePropertyName(true)]
        public ControlBindingsCollection DataBindings { get; }

        [Description("Indicates text-alignment inside of the text box."), Localizable(true), Category("Appearance"), DefaultValue(0)]
        public HorizontalAlignment TextAlign { get; set; }

        [Browsable(true), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonCustom { get; }

        [Browsable(true), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonCustom2 { get; }

        public delegate void TextChangedEventHandler(object sender);
    }
}

