namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(DataGridViewButtonXColumn), "Controls.Slider.ico"), ToolboxItem(false), ComVisible(false)]
    public class DataGridViewSliderColumn : DataGridViewTextBoxColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<EventArgs> Click;
        private FastReport.DevComponents.DotNetBar.Controls.Slider _Slider;
        private Bitmap _CellBitmap;
        private int _ActiveRowIndex;
        private bool _BindingComplete;

        [Description("Occurs right before a Slider Cell is painted.")]
        public event EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;

        [Description("Occurs when a Slider Cell is Clicked.")]
        public event EventHandler<EventArgs> Click;

        public DataGridViewSliderColumn();
        public override object Clone();
        protected override void Dispose(bool disposing);
        internal Bitmap GetCellBitmap(Rectangle cellBounds);
        private void HookEvents(bool hook);
        internal void OnBeforeCellPaint(int rowIndex, int columnIndex);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetTextColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeTextColor();
        private void SliderItem_Click(object sender, EventArgs e);
        private void SliderItem_ValueChanged(object sender, EventArgs e);

        internal int ActiveRowIndex { get; set; }

        internal bool BindingComplete { get; set; }

        internal FastReport.DevComponents.DotNetBar.Controls.Slider Slider { get; }

        [DefaultValue(true), Description("Indicates whether the control can respond to user interaction."), Browsable(true), Category("Behavior")]
        public bool Enabled { get; set; }

        [DefaultValue(true), Description("Indicates whether text-markup support is enabled for items Text property."), Category("Appearance")]
        public bool EnableMarkup { get; set; }

        [Browsable(true), Description("Indicates text label position in relationship to the slider"), DefaultValue(0), Category("Layout")]
        public eSliderLabelPosition LabelPosition { get; set; }

        [Browsable(true), DefaultValue(true), DevCoBrowsable(true), Description("Gets or sets whether the label text is displayed."), Category("Behavior")]
        public bool LabelVisible { get; set; }

        [DefaultValue(0x26), Description("Indicates width of the label part of the item in pixels."), Category("Layout"), Browsable(true), DevCoBrowsable(true)]
        public int LabelWidth { get; set; }

        [DevCoBrowsable(true), Category("Behavior"), Description("Gets or sets the maximum value of the range of the control."), Browsable(true), DefaultValue(100)]
        public int Maximum { get; set; }

        [Category("Behavior"), DevCoBrowsable(true), Browsable(true), Description("Gets or sets the minimum value of the range of the control."), DefaultValue(0)]
        public int Minimum { get; set; }

        [Description("Gets or sets the amount by which a call to the PerformStep method increases the current position of the slider."), DevCoBrowsable(true), Browsable(true), Category("Behavior"), DefaultValue(1)]
        public int Step { get; set; }

        [DevCoBrowsable(false), Description("The text contained in the item."), Browsable(false), DefaultValue(""), Category("Appearance")]
        public string Text { get; set; }

        [Browsable(true), Description("Indicates color of the label text."), Category("Appearance")]
        public Color TextColor { get; set; }

        [DefaultValue(true), Category("Appearance"), Description("Indicates whether vertical line track marker is displayed on the slide line."), Browsable(true)]
        public virtual bool TrackMarker { get; set; }

        [Description("Indicates the current position of the slider."), Browsable(false)]
        public int Value { get; set; }

        [Browsable(false)]
        public bool OwnerPaintCell { get; }
    }
}

