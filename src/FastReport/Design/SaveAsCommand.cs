namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class SaveAsCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SaveAsCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontSaveReport && !ReferenceEquals(base.XIEIFSiCiiU(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            base.XIEIFSiCiiU().Ovm2VfUD9FL(true);
        }
    }
}

