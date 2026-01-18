namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class PageNVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PageNVariable()
        {
            this.Name = "PageN";
            base.DataType = typeof(string);
        }

        public override object Value =>
            base.Report.Engine.PageN;
    }
}

