namespace FastReport.Utils
{
    using System;
    using System.Runtime.CompilerServices;

    public class MatrixValueException : Exception
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal MatrixValueException(int count) : base(string.Format(Res.Get("Messages,MatrixValueError"), count))
        {
        }
    }
}

