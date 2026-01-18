namespace FastReport.Cloud
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    public class RequestParameterComparer : IComparer<RequestParameter>
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Compare(RequestParameter x, RequestParameter y) => 
            (x.Name != y.Name) ? string.Compare(x.Name, y.Name) : string.Compare(x.Value, y.Value);
    }
}

