namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class BandCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public BandCollection() : this(null)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BandCollection(Base owner) : base(owner)
        {
        }

        public BandBase this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as BandBase;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

