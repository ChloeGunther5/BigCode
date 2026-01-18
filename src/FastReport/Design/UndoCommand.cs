namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class UndoCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal UndoCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            (base.avoIFMTCwiT() != null) && base.XIEIFSiCiiU().NkG2oiFP10D();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            this.Undo(1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Undo(int actionsCount)
        {
            base.XIEIFSiCiiU().mUp2V6aarYZ(actionsCount);
        }
    }
}

