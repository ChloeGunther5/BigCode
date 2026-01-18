namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;

    public class ReplaceCommand : FindCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ReplaceCommand(Designer designer) : base(designer)
        {
            base.dcwIFRGR52L = true;
        }
    }
}

