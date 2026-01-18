namespace FastReport.Cloud.OAuth
{
    using System;
    using System.Runtime.CompilerServices;

    public class ServiceContext
    {
        private string TWP2D9FL2xY;
        private string Www2DGrtY60;
        private string oEM2D3LhDJO;
        private string Ni22DWm798P;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ServiceContext(string requestTokenUrl, string userAuthorizationUrl, string callbackUrl, string accessTokenUrl)
        {
            this.TWP2D9FL2xY = requestTokenUrl;
            this.Www2DGrtY60 = userAuthorizationUrl;
            this.oEM2D3LhDJO = callbackUrl;
            this.Ni22DWm798P = accessTokenUrl;
        }

        public string RequestTokenUrl =>
            this.TWP2D9FL2xY;

        public string UserAuthorizationUrl =>
            this.Www2DGrtY60;

        public string CallbackUrl =>
            this.oEM2D3LhDJO;

        public string AccessTokenUrl =>
            this.Ni22DWm798P;
    }
}

