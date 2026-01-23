namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class ColumnEventArgs : EventArgs
    {
        public readonly ColumnHeader Column;

        public ColumnEventArgs(ColumnHeader column)
        {
            this.Column = column;
        }
    }
}

