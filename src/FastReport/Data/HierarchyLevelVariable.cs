namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class HierarchyLevelVariable : SystemVariable
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal HierarchyLevelVariable()
        {
            this.Name = "HierarchyLevel";
            base.DataType = typeof(int);
        }

        public override object Value =>
            base.Report.Engine.HierarchyLevel;
    }
}

