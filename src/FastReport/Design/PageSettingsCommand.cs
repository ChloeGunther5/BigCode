namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class PageSettingsCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PageSettingsCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontChangePageOptions && ((base.avoIFMTCwiT() != null) && (base.XIEIFSiCiiU().zvj2o2lR4KP() is ReportPage));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            if ((base.XIEIFSiCiiU().zvj2o2lR4KP() as IHasEditor).InvokeEditor())
            {
                base.CkOIFnZEIld("EditPage");
            }
        }
    }
}

