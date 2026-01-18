namespace FastReport.Data
{
    using System;
    using System.Runtime.CompilerServices;

    public class LoadBusinessObjectEventArgs
    {
        public object Parent;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal LoadBusinessObjectEventArgs(object parent)
        {
            this.Parent = parent;
        }
    }
}

