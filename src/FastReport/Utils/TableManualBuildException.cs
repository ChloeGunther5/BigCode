namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class TableManualBuildException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal TableManualBuildException() : base(Res.Get("Messages,TableManualBuildError"))
        {
        }
    }
}

