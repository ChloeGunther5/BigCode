namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class DuplicateNameException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal DuplicateNameException(string name) : base(string.Format(Res.Get("Messages,DuplicateName"), name))
        {
        }
    }
}

