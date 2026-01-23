namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class DataGridViewSliderCell : DataGridViewTextBoxCell
    {
        private DataGridViewCellStyle _CellStyle;

        private Point CellAlignPoint(int x, int y);
        private void DoMouseEnter(int rowIndex, bool refresh);
        private Rectangle GetAdjustedEditingControlBounds(Rectangle editingControlBounds, DataGridViewCellStyle cellStyle);
        private Rectangle GetBackBounds(Rectangle cellBounds, DataGridViewAdvancedBorderStyle advancedBorderStyle);
        private Rectangle GetContentBounds(Rectangle cellBounds);
        protected override Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize);
        internal int GetSliderValue(object value);
        protected override void OnMouseDown(DataGridViewCellMouseEventArgs e);
        protected override void OnMouseEnter(int rowIndex);
        protected override void OnMouseLeave(int rowIndex);
        protected override void OnMouseMove(DataGridViewCellMouseEventArgs e);
        protected override void OnMouseUp(DataGridViewCellMouseEventArgs e);
        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates elementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts);
        private void PaintSliderBackground(Graphics g, DataGridViewCellStyle cellStyle, Rectangle rBack);
        private void PaintSliderContent(Rectangle cellBounds, int rowIndex, object value, DataGridViewCellStyle cellStyle, DataGridViewPaintParts paintParts, Graphics g);
        private bool PartsSet(DataGridViewPaintParts paintParts, DataGridViewPaintParts parts);
        internal void RefreshSlider(int columnIndex, int rowIndex);

        public override Type EditType { get; }

        public override Type ValueType { get; }
    }
}

