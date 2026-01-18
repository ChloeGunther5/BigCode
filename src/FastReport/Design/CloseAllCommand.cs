namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;
    using uAgmdyGsjuS4J1qE4BU;
    using VFrm7NH3fRSC7VZeRUo;

    public class CloseAllCommand : CloseCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CloseAllCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            int num = 0;
            while (num < base.Designer.cS027lEHExO().Count)
            {
                MtnZLNHIyeQj1IO87JF qjiojf = base.Designer.cS027lEHExO()[num];
                if ((qjiojf is Q2V2BbWzEEwbDTIJGhD) || !base.Designer.fxe2SFgy7uO(qjiojf))
                {
                    num++;
                }
            }
        }
    }
}

