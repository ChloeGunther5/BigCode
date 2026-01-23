namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;

    public class BeforeCellPaintEventArgs : EventArgs
    {
        private int _RowIndex;
        private int _ColumnIndex;

        public BeforeCellPaintEventArgs(int rowIndex, int columnIndex)
        {
            this._RowIndex = rowIndex;
            this._ColumnIndex = columnIndex;
        }

        public int RowIndex =>
            this._RowIndex;

        public int ColumnIndex =>
            this._ColumnIndex;
    }
}

