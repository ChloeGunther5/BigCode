namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class DeletePageCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DeletePageCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontDeletePage && ((base.avoIFMTCwiT() != null) && ((base.XIEIFSiCiiU().zvj2o2lR4KP() != null) && ((base.avoIFMTCwiT().Pages.Count > 1) && (!base.XIEIFSiCiiU().zvj2o2lR4KP().IsAncestor && (!(base.XIEIFSiCiiU().zvj2o2lR4KP() is ReportPage) || ReferenceEquals((base.XIEIFSiCiiU().zvj2o2lR4KP() as ReportPage).Subreport, null))))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            if (base.Enabled)
            {
                base.XIEIFSiCiiU().yDl2VrkbB83();
            }
        }
    }
}

