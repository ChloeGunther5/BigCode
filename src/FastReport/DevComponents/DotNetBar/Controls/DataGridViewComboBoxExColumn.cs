namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ComVisible(false), ToolboxItem(false), ToolboxBitmap(typeof(DataGridViewButtonXColumn), "Controls.ComboBoxEx.ico")]
    public class DataGridViewComboBoxExColumn : DataGridViewTextBoxColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<EventArgs> Click;
        private EventHandler<DrawItemEventArgs> DrawItem;
        private EventHandler<DropDownChangeEventArgs> DropDownChange;
        private EventHandler<MeasureItemEventArgs> MeasureItem;
        private FastReport.DevComponents.DotNetBar.Controls.ComboBoxEx _ComboBoxEx;
        private Bitmap _CellBitmap;
        private System.Windows.Forms.CurrencyManager _CurrencyManager;
        private bool _DisplayControlForCurrentCellOnly;

        [Description("Occurs right before a ComboBox Cell is painted.")]
        public event EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;

        [Description("Occurs when the ComboBox is clicked.")]
        public event EventHandler<EventArgs> Click;

        [Description("Occurs when a visual aspect of an owner-drawn ComboBox  changes.")]
        public event EventHandler<DrawItemEventArgs> DrawItem;

        [Description("Occurs when drop down portion of the ComboBox is shown or hidden.")]
        public event EventHandler<DropDownChangeEventArgs> DropDownChange;

        [Description("Occurs each time an owner-drawn ComboBox item needs to be drawn and when the sizes of the list items are determined.")]
        public event EventHandler<MeasureItemEventArgs> MeasureItem;

        public DataGridViewComboBoxExColumn();
        public override object Clone();
        private void ComboBoxEx_DataSourceChanged(object sender, EventArgs e);
        protected override void Dispose(bool disposing);
        internal void DoComboBoxEx_Click(object sender, EventArgs e);
        internal void DoComboBoxEx_DrawItem(object sender, DrawItemEventArgs e);
        internal void DoComboBoxEx_DropDownChange(object sender, DropDownChangeEventArgs e);
        internal void DoComboBoxEx_MeasureItem(object sender, MeasureItemEventArgs e);
        internal Bitmap GetCellBitmap(Rectangle cellBounds);
        private void HookEvents(bool hook);
        internal void OnBeforeCellPaint(int rowIndex, int columnIndex);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetWatermarkColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeWatermarkColor();
        public override string ToString();

        internal FastReport.DevComponents.DotNetBar.Controls.ComboBoxEx ComboBoxEx { get; }

        internal System.Windows.Forms.CurrencyManager CurrencyManager { get; set; }

        [Description("Gets or sets a custom Specialized.StringCollection to use when the AutoCompleteSource property is set to CustomSource."), Browsable(true), DefaultValue((string) null)]
        public AutoCompleteStringCollection AutoCompleteCustomSource { get; set; }

        [Browsable(true), Description("Indicates how automatic completion works for the ComboBox."), DefaultValue(0)]
        public System.Windows.Forms.AutoCompleteMode AutoCompleteMode { get; set; }

        [Browsable(true), Description("Indicates the source of complete strings used for automatic completion."), DefaultValue(0x80)]
        public System.Windows.Forms.AutoCompleteSource AutoCompleteSource { get; set; }

        [DefaultValue((string) null), AttributeProvider(typeof(IListSource)), Description("Indicates the data source that populates the selections for the combo box."), Browsable(true), Category("Data")]
        public object DataSource { get; set; }

        [DefaultValue(""), Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), Category("Data"), Description("Indicates a string that specifies the property or column from which to retrieve strings for display in the combo box"), Browsable(true)]
        public string DisplayMember { get; set; }

        [Description("Indicates whether the control will be displayed for the current cell only."), Browsable(true), DefaultValue(true), Category("Appearance")]
        public bool DisplayControlForCurrentCellOnly { get; set; }

        [Browsable(true), Description("Indicates whether user code or operating system code will handle drawing of elements in the list."), DefaultValue(0)]
        public System.Windows.Forms.DrawMode DrawMode { get; set; }

        [Description("Indicates the style of the combo box."), DefaultValue(1), Browsable(true)]
        public ComboBoxStyle DropDownStyle { get; set; }

        [DefaultValue(100), Description("Indicates the height in pixels of the drop-down portion of the ComboBox."), Browsable(true)]
        public int DropDownHeight { get; set; }

        [Browsable(true), Category("Behavior"), Description("Indicates the width of the drop-down lists of the combo box"), DefaultValue(1)]
        public int DropDownWidth { get; set; }

        [DefaultValue(true), Category("Behavior"), Description("Indicates whether the control can respond to user interaction."), Browsable(true)]
        public bool Enabled { get; set; }

        [Browsable(true), Category("Appearance"), DefaultValue(2), Description("Indicates the flat style appearance of the column's cells")]
        public System.Windows.Forms.FlatStyle FlatStyle { get; set; }

        [Category("Behavior"), DefaultValue(true), Description("Indicates whether control displays focus cues when focused.")]
        public bool FocusCuesEnabled { get; set; }

        [DefaultValue(""), Description("Indicates the format-specifier characters that indicate how a value is to be displayed."), Browsable(true)]
        public string FormatString { get; set; }

        [Browsable(true), DefaultValue(false), Description("Indicates whether formatting is applied to the DisplayMember.")]
        public bool FormattingEnabled { get; set; }

        [DefaultValue((string) null), Category("Behavior"), Browsable(true), Description("The ImageList control used by Combo box to draw images.")]
        public ImageList Images { get; set; }

        [DefaultValue(-1), Browsable(true), Description("Indicates the Input Method Editor (IME) mode of the control.")]
        public System.Windows.Forms.ImeMode ImeMode { get; set; }

        [Description("Indicates whether the control should resize to avoid showing partial items."), Browsable(true), DefaultValue(true)]
        public bool IntegralHeight { get; set; }

        [Browsable(true), Description("Indicates the appearance of the control."), DefaultValue(true), Category("Appearance")]
        public bool IsStandalone { get; set; }

        [Description("Indicates the height of an item in the combo box."), DefaultValue(12), Browsable(true)]
        public int ItemHeight { get; set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content), Browsable(true), Category("Data"), Description("Indicates the collection of objects used as selections in the combo box"), Editor("System.Windows.Forms.Design.StringCollectionEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        public ComboBox.ObjectCollection Items { get; }

        [Browsable(true), Category("Behavior"), Description("Indicates the maximum number of items in the drop-down list of the cells in the column."), DefaultValue(8)]
        public int MaxDropDownItems { get; set; }

        [Browsable(true), Description("Indicates the number of characters a user can type into the ComboBox."), DefaultValue(0)]
        public int MaxLength { get; set; }

        [DefaultValue(2), Description("Indicates control's elements are aligned to support locales using right-to-left fonts."), Browsable(true)]
        public System.Windows.Forms.RightToLeft RightToLeft { get; set; }

        [Browsable(true), Category("Behavior"), Description("Indicates whether the items in the combo box are sorted."), DefaultValue(false)]
        public bool Sorted { get; set; }

        [Description("Determines the display of the item when shown."), Category("Appearance"), DefaultValue(4), Browsable(true)]
        public eDotNetBarStyle Style { get; set; }

        [Description("Indicates the text associated with this control."), Browsable(true), DefaultValue("")]
        public string Text { get; set; }

        [Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor)), Description("Indicates a string that specifies the property or column from which to get values that correspond to the selections in the drop-down list."), TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design, Version= 2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), Browsable(true), Category("Data"), DefaultValue("")]
        public string ValueMember { get; set; }

        [Category("Behavior"), Description("Indicates watermark hiding behaviour."), DefaultValue(0)]
        public eWatermarkBehavior WatermarkBehavior { get; set; }

        [Browsable(true), Description("Indicates watermark text color."), Category("Appearance")]
        public Color WatermarkColor { get; set; }

        [Browsable(true), Description("Indicates whether watermark text is displayed when control is empty."), DefaultValue(true)]
        public virtual bool WatermarkEnabled { get; set; }

        [DefaultValue((string) null), Category("Appearance"), Browsable(true), Description("Indicates watermark font.")]
        public Font WatermarkFont { get; set; }

        [Category("Appearance"), Description("Indicates watermark text displayed inside of the control when Text is not set and control does not have input focus."), Browsable(true), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Localizable(true), DefaultValue("")]
        public string WatermarkText { get; set; }

        [Browsable(false)]
        public bool OwnerPaintCell { get; }
    }
}

