namespace FastReport.Cloud.StorageClient.Dropbox
{
    using FastReport;
    using FastReport.Cloud.OAuth;
    using FastReport.Cloud.StorageClient;
    using FastReport.Export;
    using System;
    using System.Runtime.CompilerServices;

    public class DropboxStorageClient : CloudStorageClient
    {
        public const string DropboxUrlBase = "https://api.dropbox.com";
        public const string RequestTokenUrlBase = "https://api.dropbox.com/1/oauth/request_token";
        public const string AccessTokenUrlBase = "https://api.dropbox.com/1/oauth/access_token";
        public const string UserAuthorizationUrlBase = "https://www.dropbox.com/1/oauth/authorize";
        public const string FilesPutUrlBase = "https://api-content.dropbox.com/1/files_put";
        private FastReport.Cloud.StorageClient.Dropbox.AppInfo dbWgNlGpODI;
        private DropboxStorageConfig j5dgNk9Zbok;
        private ConsumerContext EjtgN82sdrV;
        private Token mY9gN5Q2Qe8;
        private Token Mf7gNnTrGiT;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DropboxStorageClient();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public DropboxStorageClient(FastReport.Cloud.StorageClient.Dropbox.AppInfo appInfo, DropboxStorageConfig storageConfig);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public Token GetAccessToken();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetAuthorizationUrl();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool SaveReport(Report report, ExportBase export);

        public FastReport.Cloud.StorageClient.Dropbox.AppInfo AppInfo { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        public DropboxStorageConfig StorageConfig { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        public Token AccessToken { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }
    }
}

