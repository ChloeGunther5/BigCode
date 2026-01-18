namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class PreviewCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal PreviewCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontPreviewReport && !ReferenceEquals(base.avoIFMTCwiT(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            base.XIEIFSiCiiU().dSA2Vdu0Tn8();
        }
    }
}

