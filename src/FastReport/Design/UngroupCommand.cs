namespace FastReport.Design
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class UngroupCommand : GroupCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal UngroupCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            foreach (Base base2 in base.iBIIF1EP8MK())
            {
                if (base2 is ComponentBase)
                {
                    (base2 as ComponentBase).GroupIndex = 0;
                }
            }
        }
    }
}

