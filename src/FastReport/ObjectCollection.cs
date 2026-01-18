namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class ObjectCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ObjectCollection() : this(null)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ObjectCollection(Base owner) : base(owner)
        {
        }

        public Base this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as Base;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

