namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    [ToolboxItem(false), ComVisible(false), ToolboxBitmap(typeof(DataGridViewLabelXColumn), "Controls.LabelX.ico")]
    public class DataGridViewLabelXColumn : DataGridViewButtonColumn, IDataGridViewColumn
    {
        private EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;
        private EventHandler<EventArgs> Click;
        private FastReport.DevComponents.DotNetBar.LabelX _LabelX;
        private Bitmap _CellBitmap;
        private bool _InCellCallBack;

        [Description("Occurs right before a LabelX Cell is painted.")]
        public event EventHandler<BeforeCellPaintEventArgs> BeforeCellPaint;

        [Description("Occurs when a LabelX Cell is Clicked.")]
        public event EventHandler<EventArgs> Click;

        public DataGridViewLabelXColumn();
        public override object Clone();
        protected override void Dispose(bool disposing);
        internal Bitmap GetCellBitmap(Rectangle cellBounds);
        private void HookEvents(bool hook);
        private void LabelItemClick(object sender, EventArgs e);
        internal void OnBeforeCellPaint(int rowIndex, int columnIndex);
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetSingleLineColor();
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeSingleLineColor();

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.FlatStyle FlatStyle { get; set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseColumnTextForButtonValue { get; set; }

        internal bool InCallBack { get; set; }

        internal FastReport.DevComponents.DotNetBar.LabelX LabelX { get; }

        [Browsable(true), DefaultValue(true), Category("Appearance"), Description("Indicates whether text-markup support is enabled for the item's Text property.")]
        public bool EnableMarkup { get; set; }

        [Description("Indicates whether control displays focus cues when focused."), Browsable(true), DefaultValue(false), Category("Behavior")]
        public bool FocusCuesEnabled { get; set; }

        [Browsable(false), Category("Appearance"), DefaultValue(15), Description("Specifies border sides that are displayed.")]
        public eBorderSide BorderSide { get; set; }

        [Description("Indicates the type of the border drawn around the label."), Browsable(false), Category("Appearance"), DefaultValue(0)]
        public eBorderType BorderType { get; set; }

        [Description("The image that will be displayed on the face of the item."), Browsable(true), Category("Appearance"), DefaultValue((string) null)]
        public System.Drawing.Image Image { get; set; }

        [Category("Appearance"), Browsable(true), Description("The alignment of the image in relation to text displayed by this item."), DefaultValue(0)]
        public eImagePosition ImagePosition { get; set; }

        [Browsable(true), Description("Indicates bottom padding in pixels."), DefaultValue(0), Category("Layout")]
        public int PaddingBottom { get; set; }

        [Browsable(true), Description("Indicates left padding in pixels."), DefaultValue(0), Category("Layout")]
        public int PaddingLeft { get; set; }

        [DefaultValue(0), Browsable(true), Description("Indicates top padding in pixels."), Category("Layout")]
        public int PaddingTop { get; set; }

        [Browsable(true), Description("Indicates right padding in pixels."), DefaultValue(0), Category("Layout")]
        public int PaddingRight { get; set; }

        [Category("Appearance"), Browsable(true), Description("Indicates border line color when border is single line.")]
        public Color SingleLineColor { get; set; }

        [Browsable(true), Category("Appearance"), Editor("FastReport.DevComponents.DotNetBar.Design.TextMarkupUIEditor, FastReport.DevComponents.DotNetBar.Design, Version=12.0.0.4, Culture=neutral,  PublicKeyToken=90f470f34c89ccaf", typeof(UITypeEditor)), Description("The text contained in the item.")]
        public string Text { get; set; }

        [Browsable(true), Description("Indicates the horizontal text alignment."), DefaultValue(0), DevCoBrowsable(true), Category("Layout")]
        public StringAlignment TextAlignment { get; set; }

        [Description("Indicates vertical text line alignment."), Browsable(true), DefaultValue(1), DevCoBrowsable(true), Category("Layout")]
        public StringAlignment TextLineAlignment { get; set; }

        [Category("Appearance"), Browsable(true), DefaultValue(true), Description("Indicates whether the control interprets an ampersand character (&) in the control's Text property to be an access key prefix character.")]
        public bool UseMnemonic { get; set; }

        [Browsable(true), Category("Style"), DefaultValue(false), Description("Indicates whether text is displayed in multiple lines or one long line.")]
        public bool WordWrap { get; set; }

        [Browsable(false)]
        public bool OwnerPaintCell { get; }
    }
}

