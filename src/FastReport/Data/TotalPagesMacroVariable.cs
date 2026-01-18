namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class TotalPagesMacroVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal TotalPagesMacroVariable()
        {
            this.Name = "TotalPages#";
            base.DataType = typeof(int);
        }

        public override object Value =>
            "[TOTALPAGES#]";
    }
}

