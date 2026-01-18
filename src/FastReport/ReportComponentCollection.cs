namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class ReportComponentCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportComponentCollection() : this(null)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportComponentCollection(Base owner) : base(owner)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ReportComponentCollection E5wI2T3I9n()
        {
            ReportComponentCollection list = new ReportComponentCollection();
            base.CopyTo(list);
            list.InnerList.Sort(new qpkM4daA8oXvBophDC());
            return list;
        }

        public ReportComponentBase this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as ReportComponentBase;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }

        private class qpkM4daA8oXvBophDC : IComparer
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            public int Compare(object  , object  ) => 
                (  as ReportComponentBase).Top.CompareTo((  as ReportComponentBase).Top);
        }
    }
}

