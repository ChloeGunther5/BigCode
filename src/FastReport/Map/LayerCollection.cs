namespace FastReport.Map
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class LayerCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal LayerCollection(Base owner) : base(owner)
        {
        }

        public MapLayer this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as MapLayer;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

