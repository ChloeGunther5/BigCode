namespace FastReport.Format
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Globalization;
    using System.Runtime.CompilerServices;

    public class NumberFormat : FormatBase
    {
        private bool S19gSsXlvDM;
        private int BscgStVVN7o;
        private string ae9gSRMXbvb;
        private string jGogSCF2Ktb;
        private int fgBgSjHKJLg;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public NumberFormat();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string AACjmAi3jcE();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FormatBase Clone();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool Equals(object obj);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string FormatValue(object value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override int GetHashCode();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void Serialize(FRWriter writer, string prefix, FormatBase format);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal NumberFormatInfo tkegST9BVxA();

        [DefaultValue(true)]
        public bool UseLocale { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(2)]
        public int DecimalDigits { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        public string DecimalSeparator { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        public string GroupSeparator { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(0)]
        public int NegativePattern { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }
    }
}

