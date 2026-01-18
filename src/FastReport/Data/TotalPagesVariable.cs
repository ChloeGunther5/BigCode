namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class TotalPagesVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal TotalPagesVariable()
        {
            this.Name = "TotalPages";
            base.DataType = typeof(int);
        }

        public override object Value =>
            base.Report.Engine.TotalPages;
    }
}

