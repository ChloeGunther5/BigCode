namespace FastReport.Data
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class SystemVariables : ParameterCollection
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SystemVariables(Base owner) : base(owner)
        {
            base.Add(new DateVariable());
            base.Add(new PageVariable());
            base.Add(new TotalPagesVariable());
            base.Add(new PageNVariable());
            base.Add(new PageNofMVariable());
            base.Add(new RowVariable());
            base.Add(new AbsRowVariable());
            base.Add(new PageMacroVariable());
            base.Add(new TotalPagesMacroVariable());
            base.Add(new CopyNameMacroVariable());
            base.Add(new HierarchyLevelVariable());
            base.Add(new HierarchyRowNoVariable());
        }
    }
}

