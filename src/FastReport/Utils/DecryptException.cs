namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class DecryptException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DecryptException() : base(Res.Get("Messages,DecryptError"))
        {
        }
    }
}

