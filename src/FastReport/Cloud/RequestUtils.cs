namespace FastReport.Cloud
{
    using System;
    using System.Net;
    using System.Runtime.CompilerServices;

    public static class RequestUtils
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void SetProxySettings(WebRequest request, CloudProxySettings settings);
    }
}

