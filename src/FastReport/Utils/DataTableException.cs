namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class DataTableException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DataTableException(string alias) : base(alias + ": " + Res.Get("Messages,TableIsNull"))
        {
        }
    }
}

