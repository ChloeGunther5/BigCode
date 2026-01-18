namespace FastReport.Data
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class ConnectionCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ConnectionCollection(Base owner) : base(owner)
        {
        }

        public DataConnectionBase this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as DataConnectionBase;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

