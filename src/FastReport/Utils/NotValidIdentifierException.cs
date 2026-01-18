namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class NotValidIdentifierException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal NotValidIdentifierException(string value) : base($"'{value}' is not valid identifier name")
        {
        }
    }
}

