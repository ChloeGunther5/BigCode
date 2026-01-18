namespace FastReport.Table
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class TableRowCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal TableRowCollection(Base owner) : base(owner)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnInsert(int index, object value)
        {
            base.OnInsert(index, value);
            if (base.Owner != null)
            {
                (base.Owner as TableBase).wCp28qyNmAW(index, 1);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnRemove(int index, object value)
        {
            base.OnRemove(index, value);
            if (base.Owner != null)
            {
                (base.Owner as TableBase).wCp28qyNmAW(index, -1);
            }
        }

        public TableRow this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                TableRow row = base.List[index] as TableRow;
                row.S9wIt5TS1XV(index);
                return row;
            }
        }
    }
}

