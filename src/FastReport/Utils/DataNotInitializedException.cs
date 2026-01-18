namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class DataNotInitializedException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DataNotInitializedException(string alias) : base(alias + ": " + Res.Get("Messages,DataNotInitialized"))
        {
        }
    }
}

