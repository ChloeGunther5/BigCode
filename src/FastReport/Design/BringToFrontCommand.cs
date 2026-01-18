namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class BringToFrontCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal BringToFrontCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled()
        {
            bool flag = base.iBIIF1EP8MK().Count > 0;
            if (flag && ((base.iBIIF1EP8MK().Count == 1) && !base.iBIIF1EP8MK()[0].HasFlag(Flags.CanChangeOrder)))
            {
                flag = false;
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            foreach (Base base2 in base.iBIIF1EP8MK())
            {
                base2.ZOrder = 0x3e8;
            }
            base.CkOIFnZEIld("Change");
        }
    }
}

