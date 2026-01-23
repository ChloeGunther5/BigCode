namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(DataGridViewButtonXColumn), "DoubleInput.ico"), ComVisible(false), ToolboxItem(false)]
    public class DataGridViewDoubleInputColumn : DataGridViewTextBoxColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<CancelEventArgs> ButtonClearClick;
        private EventHandler<EventArgs> ButtonCustomClick;
        private EventHandler<EventArgs> ButtonCustom2Click;
        private EventHandler<CancelEventArgs> ButtonDropDownClick;
        private EventHandler<CancelEventArgs> ButtonFreeTextClick;
        private EventHandler<FreeTextEntryConversionEventArgs> ConvertFreeTextEntry;
        private FastReport.DevComponents.Editors.DoubleInput _DoubleInput;
        private Bitmap _CellBitmap;
        private bool _DisplayControlForCurrentCellOnly;

        [Description("Occurs right before a DoubleInput Cell is painted.")]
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

        public DataGridViewDoubleInputColumn();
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

        internal FastReport.DevComponents.Editors.DoubleInput DoubleInput { get; }

        [Browsable(true), Category("Style"), Description("Gets or sets control background style."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ElementStyle BackgroundStyle { get; }

        [Browsable(true), Category("Buttons"), Description("Describes the settings for the button that clears the content of the control when clicked."), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonClear { get; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom { get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Buttons"), Description("Describes the settings for the custom button that can execute an custom action of your choosing when clicked.")]
        public InputButtonSettings ButtonCustom2 { get; }

        [Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Category("Buttons"), Description("Describes the settings for the button that shows drop-down when clicked.")]
        public InputButtonSettings ButtonDropDown { get; }

        [Browsable(true), Description("Describes the settings for the button that switches the control into the free-text entry mode when clicked."), Category("Buttons"), DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public InputButtonSettings ButtonFreeText { get; }

        [Description("Indicates Numeric String Format that is used to format the numeric value entered for display purpose."), Browsable(true), DefaultValue("")]
        public string DisplayFormat { get; set; }

        [DefaultValue(true), Browsable(true), Category("Appearance"), Description("Indicates whether the control will be displayed for the current cell only.")]
        public bool DisplayControlForCurrentCellOnly { get; set; }

        [Description("Indicates whether the control can respond to user interaction."), DefaultValue(true), Category("Behavior"), Browsable(true)]
        public bool Enabled { get; set; }

        [DefaultValue(1), Browsable(true), Description("Indicates value to increment or decrement the value of the control when the up or down buttons are clicked. ")]
        public double Increment { get; set; }

        [Browsable(true), DefaultValue(2), Category("Appearance"), Description("Indicates alignment of input fields inside of the control.")]
        public eHorizontalAlignment InputHorizontalAlignment { get; set; }

        [DefaultValue(true), Browsable(true), Description("Indicates whether check box shown using ShowCheckBox property which locks/unlocks the control update is checked.")]
        public bool LockUpdateChecked { get; set; }

        [DefaultValue(double.MaxValue), Browsable(true), Description("Indicates maximum value that can be entered.")]
        public double MaxValue { get; set; }

        [Browsable(true), DefaultValue(double.MinValue), Description("Indicates minimum value that can be entered.")]
        public double MinValue { get; set; }

        [Browsable(true), DefaultValue(false), Description("Indicates whether a check box is displayed to the left of the input value which allows locking of the control.")]
        public bool ShowCheckBox { get; set; }

        [DefaultValue(false), Browsable(true)]
        public bool ShowUpDown { get; set; }

        [Browsable(false)]
        public bool OwnerPaintCell { get; }
    }
}

