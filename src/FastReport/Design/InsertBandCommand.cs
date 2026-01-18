namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class InsertBandCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal InsertBandCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontInsertObject && (!base.Restrictions.DontInsertBand && ((base.XIEIFSiCiiU() != null) && !ReferenceEquals(base.XIEIFSiCiiU().zvj2o2lR4KP(), null)));
    }
}

