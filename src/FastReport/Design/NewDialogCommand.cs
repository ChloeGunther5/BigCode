namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class NewDialogCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal NewDialogCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontCreatePage && !ReferenceEquals(base.avoIFMTCwiT(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            base.XIEIFSiCiiU().OqL2VuGJkjZ();
        }
    }
}

