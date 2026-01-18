namespace FastReport.Map
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class ShapeCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ShapeCollection() : this(null)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ShapeCollection(Base owner) : base(owner)
        {
        }

        public ShapeBase this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as ShapeBase;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

