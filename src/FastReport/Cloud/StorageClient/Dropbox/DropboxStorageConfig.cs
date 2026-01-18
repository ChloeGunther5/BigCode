namespace FastReport.Cloud.StorageClient.Dropbox
{
    using System;
    using System.Runtime.CompilerServices;

    public class DropboxStorageConfig
    {
        private string jmOIFwlueOo;
        private string pW8IFh5IuUU;
        private string nN1IFFBEwm0;
        private string MOUIFDf8jiW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DropboxStorageConfig(string callbackUrl)
        {
            this.jmOIFwlueOo = "https://api.dropbox.com/1/oauth/request_token";
            this.pW8IFh5IuUU = "https://www.dropbox.com/1/oauth/authorize";
            this.nN1IFFBEwm0 = callbackUrl;
            this.MOUIFDf8jiW = "https://api.dropbox.com/1/oauth/access_token";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DropboxStorageConfig(string requestTokenUrl, string userAuthorizationUrl, string callbackUrl, string accessTokenUrl)
        {
            this.jmOIFwlueOo = requestTokenUrl;
            this.pW8IFh5IuUU = userAuthorizationUrl;
            this.nN1IFFBEwm0 = callbackUrl;
            this.MOUIFDf8jiW = accessTokenUrl;
        }

        public string RequestTokenUrl =>
            this.jmOIFwlueOo;

        public string UserAuthorizationUrl =>
            this.pW8IFh5IuUU;

        public string CallbackUrl =>
            this.nN1IFFBEwm0;

        public string AccessTokenUrl =>
            this.MOUIFDf8jiW;
    }
}

