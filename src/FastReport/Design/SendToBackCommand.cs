namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class SendToBackCommand : BringToFrontCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal SendToBackCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            foreach (Base base2 in base.iBIIF1EP8MK())
            {
                base2.ZOrder = 0;
            }
            base.CkOIFnZEIld("Change");
        }
    }
}

