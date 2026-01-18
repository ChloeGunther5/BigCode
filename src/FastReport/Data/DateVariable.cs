namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class DateVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DateVariable()
        {
            this.Name = "Date";
            base.DataType = typeof(DateTime);
        }

        public override object Value =>
            base.Report.Engine.Date;
    }
}

