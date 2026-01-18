namespace FastReport.Utils
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    public class ParentException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ParentException(Base parent, Base child) : base(string.Format(Res.Get("Messages,ParentError"), parent.GetType().Name, child.GetType().Name))
        {
        }
    }
}

