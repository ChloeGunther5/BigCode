namespace FastReport.Format
{
    using System;
    using System.Runtime.CompilerServices;

    public class TimeFormat : CustomFormat
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public TimeFormat()
        {
            base.Format = "t";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string AACjmAi3jcE() => 
            this.FormatValue(new DateTime(0x7d7, 11, 30, 13, 30, 0));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FormatBase Clone() => 
            new TimeFormat { Format = base.Format };
    }
}

