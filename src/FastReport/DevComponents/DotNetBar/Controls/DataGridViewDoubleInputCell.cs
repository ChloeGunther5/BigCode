namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Windows.Forms;

    public class DataGridViewDoubleInputCell : DataGridViewTextBoxCell
    {
        private void ButtonClearClick(object sender, CancelEventArgs e);
        private void ButtonCustom2Click(object sender, EventArgs e);
        private void ButtonCustomClick(object sender, EventArgs e);
        private void ButtonDropDownClick(object sender, CancelEventArgs e);
        private void ButtonFreeTextClick(object sender, CancelEventArgs e);
        private void ConvertFreeTextEntry(object sender, FreeTextEntryConversionEventArgs e);
        public override void DetachEditingControl();
        private void DrawControl(DoubleInput di, Rectangle r, Graphics g);
        private void DrawText(DoubleInput di, Rectangle r, Graphics g);
        private Rectangle GetAdjustedEditingControlBounds(Rectangle editingControlBounds, DataGridViewCellStyle cellStyle);
        private Rectangle GetBackBounds(Rectangle cellBounds, DataGridViewAdvancedBorderStyle advancedBorderStyle);
        private Rectangle GetCellBounds(Rectangle cellBounds);
        protected override object GetFormattedValue(object value, int rowIndex, ref DataGridViewCellStyle cellStyle, TypeConverter valueTypeConverter, TypeConverter formattedValueTypeConverter, DataGridViewDataErrorContexts context);
        private eHorizontalAlignment GetHorizontalAlignment(DataGridViewContentAlignment alignment);
        private int GetImageWidth(InputButtonSettings ibs);
        protected override Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize);
        private double GetValue(object value);
        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle);
        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates elementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts);
        private void PaintCellBackground(Graphics g, DataGridViewCellStyle cellStyle, Rectangle rBack);
        private void PaintCellContent(Graphics g, Rectangle cellBounds, int rowIndex, object value, DataGridViewCellStyle cellStyle, DataGridViewPaintParts paintParts);
        private bool PartsSet(DataGridViewPaintParts paintParts, DataGridViewPaintParts parts);
        public override void PositionEditingControl(bool setLocation, bool setSize, Rectangle cellBounds, Rectangle cellClip, DataGridViewCellStyle cellStyle, bool singleVerticalBorderAdded, bool singleHorizontalBorderAdded, bool isFirstDisplayedColumn, bool isFirstDisplayedRow);

        public override Type EditType { get; }

        public override Type FormattedValueType { get; }

        public override Type ValueType { get; }
    }
}

