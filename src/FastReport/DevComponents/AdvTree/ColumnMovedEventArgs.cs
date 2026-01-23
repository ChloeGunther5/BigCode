namespace FastReport.DevComponents.AdvTree
{
    using System;

    public class ColumnMovedEventArgs : ColumnEventArgs
    {
        public readonly int OldColumnDisplayIndex;
        public readonly int NewColumnDisplayIndex;

        public ColumnMovedEventArgs(ColumnHeader column, int oldColumnDisplayIndex, int newColumnDisplayIndex) : base(column)
        {
            this.OldColumnDisplayIndex = oldColumnDisplayIndex;
            this.NewColumnDisplayIndex = newColumnDisplayIndex;
        }
    }
}

