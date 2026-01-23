namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(false), ToolboxBitmap(typeof(DataGridViewButtonXColumn), "IpAddressInput.ico"), ComVisible(false)]
    public class DataGridViewIpAddressInputColumn : DataGridViewTextBoxColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<CancelEventArgs> ButtonClearClick;
        private EventHandler<EventArgs> ButtonCustomClick;
        private EventHandler<EventArgs> ButtonCustom2Click;
        private EventHandler<CancelEventArgs> ButtonDropDownClick;
        private FastReport.DevComponents.Editors.IpAddressInput _IpAddressInput;
        private Bitmap _CellBitmap;
        private bool _DisplayControlForCurrentCellOnly;

        [Description("Occurs right before a IpAddressInput Cell is painted.")]
        public event EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;

        [Description("Occurs when Clear button is clicked and allows you to cancel the default action performed by the button.")]
        public event EventHandler<CancelEventArgs> ButtonClearClick;

        [Description("Occurs when ButtonCustom2 control is clicked.")]
        public event EventHandler<EventArgs> ButtonCustom2Click;

        [Description("Occurs when ButtonCustom control is clicked.")]
        public event EventHandler<EventArgs> ButtonCustomClick;

        [Description("Occurs when Drop-Down button that shows calendar is clicked and allows you to cancel showing of the popup.")]
        public event EventHandler<CancelEventArgs> ButtonDropDownClick;

        public DataGridViewIpAddressInputColumn();
        public override object Clone();
        protected override void Dispose(bool disposing);
        internal void DoButtonClearClick(object sender, CancelEventArgs e);
        internal void DoButtonCustom2Click(object sender, EventArgs e);
        internal void DoButtonCustomClick(object sender, EventArgs e);
        internal void DoButtonDropDownClick(object sender, CancelEventArgs e);
        internal Bitmap GetCellBitmap(Rectangle cellBounds);
        internal void OnBeforeCellPaint(int rowIndex, int columnIndex);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor();
        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeFocusHighlightColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor();

        [Browsable(false)]
        internal FastReport.DevComponents.Editors.IpAddressInput IpAddressInput { get; }

        [Description("Indicates whether empty null/nothing state of the control is allowed."), Browsable(true), DefaultValue(true)]
        public bool AllowEmptyState { get; set; }

        [Category("Free-Text"), Browsable(true), DefaultValue(false), Description("Indicates whether free-text entry is automatically turned off when control loses input focus.")]
        public bool AutoOffFreeTextEntry { get; set; }

        [Description("Indicates whether auto-overwrite functionality for input is enabled."), Browsable(true), DefaultValue(false)]
        public bool AutoOverwrite { get; set; }

        [Browsable(true), Category("Free-Text"), Description("Indicates whether free text entries are attempted to be auto-resolved to IP address as host/domain names."), DefaultValue(true)]
        public bool AutoResolveFreeTextEntries { get; set; }

        [Browsable(false)]
        public Color BackColor { get; set; }

        [Description("Gets or sets control background style."), Category("Style"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackgroundStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Buttons"), Description("Describes the settings for the button that clears the content of the control when clicked.")]
        public InputButtonSettings ButtonClear { get; }

        [Browsable(true), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons")]
        public InputButtonSettings ButtonCustom { get; }

        [Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Buttons")]
        public InputButtonSettings ButtonCustom2 { get; }

        [Browsable(true), Description("Describes the settings for the button that shows drop-down when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons")]
        public InputButtonSettings ButtonDropDown { get; }

        [Description("Indicates whether the control will be displayed for the current cell only."), Category("Appearance"), Browsable(true), DefaultValue(true)]
        public bool DisplayControlForCurrentCellOnly { get; set; }

        [Description("Indicates reference of the control that will be displayed on popup that is shown when the drop-down button is clicked."), DefaultValue((string) null)]
        public Control DropDownControl { get; set; }

        [DevCoBrowsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public SubItemsCollection DropDownItems { get; }

        [DefaultValue(true), Description("Indicates whether the control can respond to user interaction."), Browsable(true), Category("Behavior")]
        public bool Enabled { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates color used as background color to highlight the text box when it has input focus and FocusHighlight is enabled.")]
        public Color FocusHighlightColor { get; set; }

        [Browsable(true), DefaultValue(false), Category("Appearance"), Description("Indicates whether FocusHighlightColor is used as background color to highlight the text box when it has input focus.")]
        public bool FocusHighlightEnabled { get; set; }

        [Browsable(false)]
        public Color ForeColor { get; set; }

        [DefaultValue(false), Category("Free-Text"), Description("Indicates whether control input is in free-text input mode."), Browsable(true)]
        public bool FreeTextEntryMode { get; set; }

        [Browsable(true), Description("Indicates the Input Method Editor (IME) mode of the control."), DefaultValue(-1)]
        public System.Windows.Forms.ImeMode ImeMode { get; set; }

        [Description("Indicates whether input part of the control is read-only."), DefaultValue(false), Browsable(true)]
        public bool IsInputReadOnly { get; set; }

        [Description("Indicates whether check box shown using ShowCheckBox property which locks/unlocks the control update is checked."), DefaultValue(false), Browsable(true)]
        public bool LockUpdateChecked { get; set; }

        [DefaultValue(2), Description("Indicates the control's elements are aligned to support locales using right-to-left fonts."), Browsable(true)]
        public System.Windows.Forms.RightToLeft RightToLeft { get; set; }

        [Description("List of characters that when pressed would select next input field."), DefaultValue("."), Category("Behavior")]
        public string SelectNextInputCharacters { get; set; }

        [DefaultValue(false), Browsable(true), Description("Indicates whether a check box is displayed to the left of the input value which allows locking of the control.")]
        public bool ShowCheckBox { get; set; }

        [Browsable(false)]
        public string Text { get; set; }

        [Description("Indicates watermark text color."), Browsable(true), Category("Appearance")]
        public Color WatermarkColor { get; set; }

        [Description("Indicates whether watermark text is displayed when control is empty."), Browsable(true), DefaultValue(true)]
        public virtual bool WatermarkEnabled { get; set; }

        [DefaultValue((string) null), Category("Appearance"), Description("Indicates watermark font."), Browsable(true)]
        public Font WatermarkFont { get; set; }

        [Browsable(true), Localizable(true), DefaultValue(""), Category("Appearance"), Description("Indicates watermark text displayed inside of the control when Text is not set and control does not have input focus."), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor))]
        public string WatermarkText { get; set; }

        [Browsable(false)]
        public bool OwnerPaintCell { get; }
    }
}

