namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class TableCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public TableCollection(Base owner) : base(owner)
        {
        }

        public TableDataSource this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as TableDataSource;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

