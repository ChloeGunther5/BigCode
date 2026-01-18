namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class NewPageCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal NewPageCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontCreatePage && !ReferenceEquals(base.avoIFMTCwiT(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            base.XIEIFSiCiiU().lUt2VyJFYnq();
        }
    }
}

