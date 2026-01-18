namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class InsertCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal InsertCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontInsertObject && ((base.XIEIFSiCiiU() != null) && !ReferenceEquals(base.XIEIFSiCiiU().zvj2o2lR4KP(), null));
    }
}

