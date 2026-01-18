namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class CloseCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CloseCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            base.Designer.MdiMode && (base.Designer.cS027lEHExO().Count > 0);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            if (base.Designer.hAp27oTompN() != null)
            {
                base.Designer.fxe2SFgy7uO(base.XIEIFSiCiiU());
            }
            else if (base.Designer.IXT27gao9dw() != null)
            {
                base.Designer.fxe2SFgy7uO(base.Designer.IXT27gao9dw());
            }
        }
    }
}

