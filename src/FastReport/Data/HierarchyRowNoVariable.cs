namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class HierarchyRowNoVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HierarchyRowNoVariable()
        {
            this.Name = "HierarchyRow#";
            base.DataType = typeof(string);
        }

        public override object Value =>
            base.Report.Engine.HierarchyRowNo;
    }
}

