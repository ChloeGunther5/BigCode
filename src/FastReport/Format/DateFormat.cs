namespace FastReport.Format
{
    using System;
    using System.Runtime.CompilerServices;

    public class DateFormat : CustomFormat
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public DateFormat()
        {
            base.Format = "d";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string AACjmAi3jcE() => 
            this.FormatValue(new DateTime(0x7d7, 11, 30, 13, 30, 0));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override FormatBase Clone() => 
            new DateFormat { Format = base.Format };
    }
}

