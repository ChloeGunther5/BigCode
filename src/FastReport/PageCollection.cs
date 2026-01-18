namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class PageCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public PageCollection() : this(null)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PageCollection(Base owner) : base(owner)
        {
        }

        public PageBase this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as PageBase;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

