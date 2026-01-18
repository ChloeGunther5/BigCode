namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class RowVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal RowVariable()
        {
            this.Name = "Row#";
            base.DataType = typeof(int);
        }

        public override object Value =>
            base.Report.Engine.RowNo;
    }
}

