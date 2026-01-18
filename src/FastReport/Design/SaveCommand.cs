namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class SaveCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SaveCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontSaveReport && ((base.XIEIFSiCiiU() != null) && base.XIEIFSiCiiU().Modified);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            base.XIEIFSiCiiU().Ovm2VfUD9FL(false);
        }
    }
}

