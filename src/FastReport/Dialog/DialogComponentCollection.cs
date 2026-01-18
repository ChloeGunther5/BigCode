namespace FastReport.Dialog
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class DialogComponentCollection : FRCollectionBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public DialogComponentCollection() : this(null)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DialogComponentCollection(Base owner) : base(owner)
        {
        }

        public DialogComponentBase this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as DialogComponentBase;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }
    }
}

