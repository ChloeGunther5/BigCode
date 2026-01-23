namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Editors;
    using FastReport.DevComponents.Editors.DateTimeAdv;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(false), ComVisible(false), ToolboxBitmap(typeof(DataGridViewButtonXColumn), "DateTimeInput.ico")]
    public class DataGridViewDateTimeInputColumn : DataGridViewTextBoxColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<CancelEventArgs> ButtonClearClick;
        private EventHandler<EventArgs> ButtonCustomClick;
        private EventHandler<EventArgs> ButtonCustom2Click;
        private EventHandler<CancelEventArgs> ButtonDropDownClick;
        private EventHandler<CancelEventArgs> ButtonFreeTextClick;
        private EventHandler<FreeTextEntryConversionEventArgs> ConvertFreeTextEntry;
        private FastReport.DevComponents.Editors.DateTimeAdv.DateTimeInput _DateTimeInput;
        private Bitmap _CellBitmap;
        private bool _DisplayControlForCurrentCellOnly;

        [Description("Occurs right before a DateTimeInput Cell is painted.")]
        public event EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;

        [Description("Occurs when Clear button is clicked and allows you to cancel the default action performed by the button.")]
        public event EventHandler<CancelEventArgs> ButtonClearClick;

        [Description("Occurs when ButtonCustom2 control is clicked.")]
        public event EventHandler<EventArgs> ButtonCustom2Click;

        [Description("Occurs when ButtonCustom control is clicked.")]
        public event EventHandler<EventArgs> ButtonCustomClick;

        [Description("Occurs when Drop-Down button that shows calendar is clicked and allows you to cancel showing of the popup.")]
        public event EventHandler<CancelEventArgs> ButtonDropDownClick;

        [Description("Occurs when Free-Text button is clicked and allows you to cancel its default action.")]
        public event EventHandler<CancelEventArgs> ButtonFreeTextClick;

        [Description("Occurs if Free-Text entry value is not natively recognized by the control and provides you with opportunity to convert that value to the value the control expects.")]
        public event EventHandler<FreeTextEntryConversionEventArgs> ConvertFreeTextEntry;

        public DataGridViewDateTimeInputColumn();
        public override object Clone();
        protected override void Dispose(bool disposing);
        internal void DoButtonClearClick(object sender, CancelEventArgs e);
        internal void DoButtonCustom2Click(object sender, EventArgs e);
        internal void DoButtonCustomClick(object sender, EventArgs e);
        internal void DoButtonDropDownClick(object sender, CancelEventArgs e);
        internal void DoButtonFreeTextClick(object sender, CancelEventArgs e);
        internal void DoConvertFreeTextEntry(object sender, FreeTextEntryConversionEventArgs e);
        internal Bitmap GetCellBitmap(Rectangle cellBounds);
        internal void OnBeforeCellPaint(int rowIndex, int columnIndex);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetBackgroundStyle();
        public bool ShouldSerializeMaxDate();
        public bool ShouldSerializeMinDate();

        internal FastReport.DevComponents.Editors.DateTimeAdv.DateTimeInput DateTimeInput { get; }

        [Description("Indicates whether empty null/nothing state of the control is allowed."), Browsable(true), DefaultValue(true)]
        public bool AllowEmptyState { get; set; }

        [DefaultValue(false), Category("Behavior"), Description("Indicates whether input focus is automatically advanced to next input field when input is complete in current one."), Browsable(true)]
        public bool AutoAdvance { get; set; }

        [Browsable(true), Category("Behavior"), Description("Indicates whether first day in month is automatically selected on popup date picker when month or year is changed."), DefaultValue(false)]
        public bool AutoSelectDate { get; set; }

        [Description("Indicates whether auto-overwrite functionality for input is enabled."), DefaultValue(true), Browsable(true)]
        public bool AutoOverwrite { get; set; }

        [Category("Style"), Browsable(true), Description("Gets or sets control background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackgroundStyle { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the button that clears the content of the control when clicked."), Browsable(true)]
        public InputButtonSettings ButtonClear { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked."), Browsable(true), Category("Buttons")]
        public InputButtonSettings ButtonCustom { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom2 { get; }

        [Browsable(true), Category("Buttons"), Description("Describes the settings for the button that shows drop-down when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonDropDown { get; }

        [Category("Buttons"), Description("Describes the settings for the button that switches the control into the free-text entry mode when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true)]
        public InputButtonSettings ButtonFreeText { get; }

        [Localizable(true), Browsable(true), Description("Indicates the custom date/time format string. "), DefaultValue("")]
        public string CustomFormat { get; set; }

        [DefaultValue(true), Browsable(true), Category("Appearance"), Description("Indicates whether the control will be displayed for the current cell only.")]
        public bool DisplayControlForCurrentCellOnly { get; set; }

        [Browsable(true), Description("Indicates whether empty input values (year, month or day) are set to defaults while user is entering data"), DefaultValue(true), Category("Behavior")]
        public bool DefaultInputValues { get; set; }

        [Browsable(true), Category("Behavior"), DefaultValue(true), Description("Indicates whether the control can respond to user interaction.")]
        public bool Enabled { get; set; }

        [Description("Indicates the format date/time is displayed in. To specify custom format set this value to Custom and specify custom format using CustomFormat property."), Browsable(true), DefaultValue(2)]
        public eDateTimePickerFormat Format { get; set; }

        [Browsable(true), Description("Indicates alignment of input fields inside of the control."), DefaultValue(2), Category("Appearance")]
        public eHorizontalAlignment InputHorizontalAlignment { get; set; }

        [Description("Indicates whether input part of the control is read-only."), Browsable(true), DefaultValue(false)]
        public bool IsInputReadOnly { get; set; }

        [DefaultValue(true), Browsable(true), Description("Indicates whether check box shown using ShowCheckBox property which locks/unlocks the control update is checked.")]
        public bool LockUpdateChecked { get; set; }

        [Browsable(true), Description("Indicates maximum date and time that can be selected in the control.")]
        public DateTime MaxDate { get; set; }

        [Description("Indicates minimum date and time that can be selected in the control."), Browsable(true)]
        public DateTime MinDate { get; set; }

        [Description("Gets the reference to the internal MonthCalendarAdv control which is used to display calendar when drop-down is open."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public MonthCalendarItem MonthCalendar { get; }

        [DefaultValue(""), Browsable(true), Category("Behavior"), Description("List of characters that when pressed would select next input field.")]
        public string SelectNextInputCharacters { get; set; }

        [Browsable(true), DefaultValue(false), Description("Indicates whether a check box is displayed to the left of the input value which allows locking of the control.")]
        public bool ShowCheckBox { get; set; }

        [Browsable(true), DefaultValue(false)]
        public bool ShowUpDown { get; set; }

        [Browsable(false)]
        public bool OwnerPaintCell { get; }
    }
}

