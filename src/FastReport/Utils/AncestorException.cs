namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class AncestorException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal AncestorException(string name) : base(string.Format(Res.Get("Messages,RenameAncestor"), name))
        {
        }
    }
}

