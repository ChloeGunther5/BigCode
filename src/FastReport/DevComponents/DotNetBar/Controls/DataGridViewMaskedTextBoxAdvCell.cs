namespace FastReport.DevComponents.DotNetBar.Controls
{
    using FastReport.DevComponents.Editors;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class DataGridViewMaskedTextBoxAdvCell : DataGridViewTextBoxCell
    {
        private void ButtonClearClick(object sender, CancelEventArgs e);
        private void ButtonCustom2Click(object sender, EventArgs e);
        private void ButtonCustomClick(object sender, EventArgs e);
        private void ButtonDropDownClick(object sender, CancelEventArgs e);
        public override void DetachEditingControl();
        private void DrawControl(MaskedTextBoxAdv di, DataGridViewCellStyle cellStyle, Rectangle r, Bitmap bm, Graphics g, DataGridViewMaskedTextBoxAdvColumn oc);
        private void DrawText(MaskedTextBoxAdv di, DataGridViewCellStyle cellStyle, Rectangle r, Graphics g);
        private Rectangle GetAdjustedEditingControlBounds(Rectangle editingControlBounds, DataGridViewCellStyle cellStyle);
        private Rectangle GetBackBounds(Rectangle cellBounds, DataGridViewAdvancedBorderStyle advancedBorderStyle);
        private Rectangle GetCellBounds(Rectangle cellBounds);
        protected override object GetFormattedValue(object value, int rowIndex, ref DataGridViewCellStyle cellStyle, TypeConverter valueTypeConverter, TypeConverter formattedValueTypeConverter, DataGridViewDataErrorContexts context);
        private int GetImageWidth(InputButtonSettings ibs);
        protected override Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize);
        private HorizontalAlignment GetTextAlignment(DataGridViewContentAlignment alignment);
        private string GetValue(object value);
        public override void InitializeEditingControl(int rowIndex, object initialFormattedValue, DataGridViewCellStyle dataGridViewCellStyle);
        private void KeyDown(object sender, KeyEventArgs e);
        private bool MustRenderVisibleControl();
        protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates elementState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts);
        private void PaintCellBackground(Graphics g, DataGridViewCellStyle cellStyle, Rectangle rBack);
        private void PaintCellContent(Graphics g, Rectangle cellBounds, int rowIndex, object value, DataGridViewCellStyle cellStyle, DataGridViewPaintParts paintParts, Bitmap bm);
        private bool PartsSet(DataGridViewPaintParts paintParts, DataGridViewPaintParts parts);
        public override void PositionEditingControl(bool setLocation, bool setSize, Rectangle cellBounds, Rectangle cellClip, DataGridViewCellStyle cellStyle, bool singleVerticalBorderAdded, bool singleHorizontalBorderAdded, bool isFirstDisplayedColumn, bool isFirstDisplayedRow);
        [DllImport("user32.dll", CharSet=CharSet.Auto)]
        private static extern IntPtr PostMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        public override Type EditType { get; }
    }
}

