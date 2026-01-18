namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class SortCollection : CollectionBase, IFRSerializable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Add(Sort value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRange(Sort[] range);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(SortCollection source);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(Sort value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(Sort value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Insert(int index, Sort value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Remove(Sort value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer);

        public Sort this[int index] { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }
    }
}

