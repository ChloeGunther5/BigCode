namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class RedoCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal RedoCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            (base.avoIFMTCwiT() != null) && base.XIEIFSiCiiU().guP2o71ZsUp();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            this.Redo(1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Redo(int actionsCount)
        {
            base.XIEIFSiCiiU().iya2VBhgr7Q(actionsCount);
        }
    }
}

