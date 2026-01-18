namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class FileFormatException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal FileFormatException() : base(Res.Get("Messages,WrongFileFormat"))
        {
        }
    }
}

