namespace FastReport.Table
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class TableColumnCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal TableColumnCollection(Base owner) : base(owner)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnInsert(int index, object value)
        {
            base.OnInsert(index, value);
            if (base.Owner != null)
            {
                (base.Owner as TableBase).VWI28KBteDP(index, 1);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnRemove(int index, object value)
        {
            base.OnRemove(index, value);
            if (base.Owner != null)
            {
                (base.Owner as TableBase).VWI28KBteDP(index, -1);
            }
        }

        public TableColumn this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                TableColumn column = base.List[index] as TableColumn;
                column.RdIIDXZg1LY(index);
                return column;
            }
        }
    }
}

