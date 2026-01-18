namespace FastReport.Cloud.StorageClient.Dropbox
{
    using FastReport.Cloud;
    using FastReport.Cloud.OAuth;
    using System;
    using System.IO;
    using System.Net;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;
    using Vq5ceLfP8YnqSCuwcwy;

    public class Session
    {
        private CloudProxySettings K2IIFbL51xl;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Session(CloudProxySettings proxySettings)
        {
            this.K2IIFbL51xl = proxySettings;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string lTjIFESvHQa(ServiceContext  , ConsumerContext  ) => 
            new Auth().BuildSignedUrl( .RequestTokenUrl, "GET",  , new Token("", ""));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string MvyIFUketZw(string  , string  , Token  )
        {
            StringBuilder builder = new StringBuilder( );
            builder.AppendFormat("?oauth_token={0}", sSm26Cf6xvYvivLBfN6.I1MIsUTOwBy( .TokenKey));
            builder.AppendFormat("&oauth_callback={0}", sSm26Cf6xvYvivLBfN6.I1MIsUTOwBy( ));
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string ObtainAuthorizationUrl(DropboxStorageConfig config, Token requestToken) => 
            this.MvyIFUketZw(config.UserAuthorizationUrl, config.CallbackUrl, requestToken);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Token ObtainDropboxAccessToken(DropboxStorageConfig config, ConsumerContext consumer, Token requestToken)
        {
            ServiceContext context = new ServiceContext(config.RequestTokenUrl, config.UserAuthorizationUrl, config.CallbackUrl, config.AccessTokenUrl);
            return this.xKvIFet7YMK(context, consumer, requestToken);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Token ObtainDropboxRequestToken(DropboxStorageConfig config, ConsumerContext consumer)
        {
            ServiceContext context = new ServiceContext(config.RequestTokenUrl, config.UserAuthorizationUrl, config.CallbackUrl, config.AccessTokenUrl);
            return this.x9LIFW0GFId(context, consumer);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string ObtainFilesPutUrl(string baseFilesPutUrl, string root, string filename, ConsumerContext consumer, Token accessToken)
        {
            StringBuilder builder = new StringBuilder(baseFilesPutUrl);
            builder.AppendFormat("/{0}/{1}", root, filename);
            return new Auth().BuildSignedUrl(builder.ToString(), "PUT", consumer, accessToken);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string ockIF90H7nD(string  , ConsumerContext  , Token  ) => 
            new Auth().BuildSignedUrl( , "GET",  ,  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool Oh3IFGj2GRL(Stream  , Stream  )
        {
            if ((  == null) || (  == null))
            {
                return false;
            }
            if (! .CanRead || ! .CanWrite)
            {
                return false;
            }
            byte[] buffer = new byte[ .Length];
             .Write(buffer, 0,  .Read(buffer, 0, Convert.ToInt32( .Length)));
             .Position = 0L;
             .Position = 0L;
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Token x9LIFW0GFId(ServiceContext  , ConsumerContext  )
        {
            string str = this.lTjIFESvHQa( ,  );
            return this.y8UIF3GYqKp(str);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Token xKvIFet7YMK(ServiceContext  , ConsumerContext  , Token  )
        {
            string str = this.ockIF90H7nD( .AccessTokenUrl,  ,  );
            return this.y8UIF3GYqKp(str);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Token y8UIF3GYqKp(string  )
        {
            Token token = null;
            try
            {
                WebRequest request = WebRequest.Create(new Uri( ));
                request.Method = "GET";
                RequestUtils.SetProxySettings(request, this.K2IIFbL51xl);
                token = Parser.ParseToken(request.GetResponse().GetResponseStream());
            }
            catch (Exception exception1)
            {
                MessageBox.Show(exception1.Message);
            }
            return token;
        }
    }
}

