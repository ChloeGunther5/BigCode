namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class CompilerException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CompilerException(string message) : base(message)
        {
        }
    }
}

