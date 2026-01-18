namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class ClassException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ClassException(string name) : base(Res.Get("Messages,CantFindObject") + " " + name)
        {
        }
    }
}

