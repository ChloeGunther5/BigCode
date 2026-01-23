namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(false), ComVisible(false), ToolboxBitmap(typeof(DataGridViewButtonXColumn), "Controls.CheckBoxX.ico")]
    public class DataGridViewCheckBoxXColumn : DataGridViewColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<EventArgs> Click;
        private EventHandler<EventArgs> DoubleClicked;
        private FastReport.DevComponents.DotNetBar.Controls.CheckBoxX _CheckBoxX;
        private int _ActiveRowIndex;
        private int _CurrentRowIndex;
        private int _DownRowIndex;
        private bool _InCellCallBack;
        private Bitmap _CellBitmap;

        [Description("Occurs right before a CheckBoxX Cell is painted.")]
        public event EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;

        [Description("Occurs when a CheckBoxX Cell is Clicked.")]
        public event EventHandler<EventArgs> Click;

        [Description("Occurs when a CheckBoxX Cell is DoubleClicked.")]
        public event EventHandler<EventArgs> DoubleClicked;

        public DataGridViewCheckBoxXColumn();
        private void CheckBoxItem_Click(object sender, EventArgs e);
        private void CheckBoxItem_DoubleClick(object sender, EventArgs e);
        public override object Clone();
        protected override void Dispose(bool disposing);
        internal Bitmap GetCellBitmap(Rectangle cellBounds);
        private void HookEvents(bool hook);
        internal void OnBeforeCellPaint(int rowIndex, int columnIndex);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor();

        internal int ActiveRowIndex { get; set; }

        internal FastReport.DevComponents.DotNetBar.Controls.CheckBoxX CheckBoxX { get; }

        internal int CurrentRowIndex { get; set; }

        internal int DownRowIndex { get; set; }

        internal bool InCellCallBack { get; set; }

        [DefaultValue((string) null), Category("CheckBox Images"), Description("Indicates custom image that is displayed instead default check box representation when check box is checked")]
        public Image CheckBoxImageChecked { get; set; }

        [DefaultValue((string) null), Description("Indicates custom image that is displayed instead default check box representation when check box is unchecked"), Category("CheckBox Images")]
        public Image CheckBoxImageUnChecked { get; set; }

        [Description("Indicates custom image that is displayed instead default check box representation when check box is in indeterminate state"), DefaultValue((string) null), Category("CheckBox Images")]
        public Image CheckBoxImageIndeterminate { get; set; }

        [DefaultValue(0), Browsable(true), Description("Indicates the check box position relative to the text."), Category("Appearance")]
        public eCheckBoxPosition CheckBoxPosition { get; set; }

        [Browsable(false)]
        public virtual bool Checked { get; set; }

        [Browsable(false)]
        public System.Windows.Forms.CheckState CheckState { get; set; }

        [Browsable(false)]
        public object CheckValue { get; set; }

        [Description("Represents the Checked state value of the check box when CheckValue property is set to that value. Note that in the designer, this value type is always a string."), Browsable(true), DefaultValue(true), Category("Behavior"), TypeConverter(typeof(StringConverter))]
        public object CheckValueChecked { get; set; }

        [Browsable(true), DefaultValue((string) null), Category("Behavior"), TypeConverter(typeof(StringConverter)), Description("Represents the Indeterminate state value of the check box when CheckValue property is set to that value. Note that in the designer, this value type is always a string.")]
        public object CheckValueIndeterminate { get; set; }

        [Browsable(true), Description("Represents the Unchecked state value of the check box when CheckValue property is set to that value.  Note that in the designer, this value type is always a string."), DefaultValue(false), Category("Behavior"), TypeConverter(typeof(StringConverter))]
        public object CheckValueUnchecked { get; set; }

        [DefaultValue(true), Description("Indicates whether empty string is consider as null value during CheckValue value comparison."), Category("Behavior"), Browsable(true)]
        public bool ConsiderEmptyStringAsNull { get; set; }

        [Description("Indicates whether the control can respond to user interaction."), Browsable(true), DefaultValue(true), Category("Behavior")]
        public bool Enabled { get; set; }

        [Description("Indicates whether text-markup support is enabled for controls Text property."), Category("Appearance"), Browsable(true), DefaultValue(true)]
        public bool EnableMarkup { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates the default Text to display."), DefaultValue(""), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        public string Text { get; set; }

        [Description("Indicates control text color."), Browsable(true), Category("Appearance")]
        public Color TextColor { get; set; }

        [Description("Indicates whether text assigned to the check box is visible."), Browsable(true), DefaultValue(true), Category("Appearance")]
        public bool TextVisible { get; set; }

        [Browsable(true), Category("Behavior"), DefaultValue(false), Description("Indicates whether the CheckBox will allow three check states rather than two.")]
        public bool ThreeState { get; set; }

        [Browsable(false)]
        public bool OwnerPaintCell { get; }
    }
}

