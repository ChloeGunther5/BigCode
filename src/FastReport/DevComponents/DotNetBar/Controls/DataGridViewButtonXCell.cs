namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class DataGridViewButtonXCell : DataGridViewButtonCell
    {
        internal void DoMouseEnter(int rowIndex);
        private Rectangle GetBackBounds(Rectangle cellBounds, DataGridViewAdvancedBorderStyle advancedBorderStyle);
        private Rectangle GetButtonBounds(Rectangle cellBounds, bool localize);
        protected override Rectangle GetContentBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex);
        private string GetValue(object value);
        protected override void OnMouseDown(DataGridViewCellMouseEventArgs e);
        protected override void OnMouseEnter(int rowIndex);
        protected override void OnMouseLeave(int rowIndex);
        protected override void OnMouseMove(DataGridViewCellMouseEventArgs e);
        protected override void OnMouseUp(DataGridViewCellMouseEventArgs e);
        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates elementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts);
        private void PaintButtonBackground(Graphics g, DataGridViewCellStyle cellStyle, Rectangle rBack);
        private void PaintButtonContent(Rectangle cellBounds, int rowIndex, object value, DataGridViewCellStyle cellStyle, DataGridViewPaintParts paintParts, Bitmap bm);
        private bool PartsSet(DataGridViewPaintParts paintParts, DataGridViewPaintParts parts);
        private void RefreshButton(int columnIndex, int rowIndex);

        public override Type EditType { get; }

        public override Type FormattedValueType { get; }
    }
}

