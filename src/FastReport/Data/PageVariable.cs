namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class PageVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PageVariable()
        {
            this.Name = "Page";
            base.DataType = typeof(int);
        }

        public override object Value =>
            base.Report.Engine.PageNo;
    }
}

