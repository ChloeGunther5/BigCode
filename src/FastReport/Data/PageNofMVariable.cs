namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class PageNofMVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PageNofMVariable()
        {
            this.Name = "PageNofM";
            base.DataType = typeof(string);
        }

        public override object Value =>
            base.Report.Engine.PageNofM;
    }
}

