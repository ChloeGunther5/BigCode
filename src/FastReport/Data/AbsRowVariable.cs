namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class AbsRowVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal AbsRowVariable()
        {
            this.Name = "AbsRow#";
            base.DataType = typeof(int);
        }

        public override object Value =>
            base.Report.Engine.AbsRowNo;
    }
}

