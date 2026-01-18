namespace FastReport.Format
{
    using System;
    using System.Runtime.CompilerServices;

    public class GeneralFormat : FormatBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string AACjmAi3jcE() => 
            "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FormatBase Clone() => 
            new GeneralFormat();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj) => 
            !ReferenceEquals(obj as GeneralFormat, null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string FormatValue(object value) => 
            (value == null) ? "" : value.ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode() => 
            base.GetHashCode();
    }
}

