namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;

    public class DropDownChangeEventArgs : EventArgs
    {
        private int _RowIndex;
        private int _ColumnIndex;
        private bool _Expanded;

        public DropDownChangeEventArgs(int rowIndex, int columnIndex, bool expanded);

        public int ColumnIndex { get; }

        public bool Expanded { get; }

        public int RowIndex { get; }
    }
}

