namespace FastReport.Cloud.StorageClient.SkyDrive
{
    using FastReport;
    using FastReport.Cloud;
    using FastReport.Cloud.OAuth;
    using FastReport.Cloud.StorageClient;
    using FastReport.Export;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Runtime.CompilerServices;
    using System.Text;
    using Vq5ceLfP8YnqSCuwcwy;

    public class SkyDriveStorageClient : CloudStorageClient
    {
        private FastReport.Cloud.StorageClient.SkyDrive.ClientInfo PvlIuqEqKTD;
        private string zhxIuKLv1vc;
        private string NDxIuaFQPkb;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SkyDriveStorageClient()
        {
            this.PvlIuqEqKTD = new FastReport.Cloud.StorageClient.SkyDrive.ClientInfo("", "", "");
            this.zhxIuKLv1vc = "";
            this.NDxIuaFQPkb = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SkyDriveStorageClient(FastReport.Cloud.StorageClient.SkyDrive.ClientInfo clientInfo)
        {
            this.PvlIuqEqKTD = clientInfo;
            this.zhxIuKLv1vc = "";
            this.NDxIuaFQPkb = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetAccessToken()
        {
            $"?client_id={this.PvlIuqEqKTD.Id}&client_secret={this.PvlIuqEqKTD.Secret}&redirect_uri=https://login.live.com/oauth20_desktop.srf&grant_type=authorization_code&code={this.zhxIuKLv1vc}";
            WebRequest request = WebRequest.Create("https://login.live.com/oauth20_token.srf");
            request.Method = "POST";
            RequestUtils.SetProxySettings(request, base.ProxySettings);
            request.ContentType = "application/x-www-form-urlencoded";
            byte[] buffer = this.pPaIuD1DSw7();
            request.ContentLength = buffer.Length;
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(buffer, 0, buffer.Length);
            }
            this.NDxIuaFQPkb = Parser.ParseSkyDriveToken(request.GetResponse().GetResponseStream());
            return this.NDxIuaFQPkb;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetAuthorizationUrl() => 
            $"https://login.live.com/oauth20_authorize.srf?client_id={this.PvlIuqEqKTD.Id}&redirect_uri=https://login.live.com/oauth20_desktop.srf&response_type=code&scope=wl.skydrive_update";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private byte[] pPaIuD1DSw7()
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string> {
                { 
                    "client_id",
                    this.PvlIuqEqKTD.Id
                },
                { 
                    "client_secret",
                    this.PvlIuqEqKTD.Secret
                },
                { 
                    "redirect_uri",
                    "https://login.live.com/oauth20_desktop.srf"
                },
                { 
                    "grant_type",
                    "authorization_code"
                },
                { 
                    "code",
                    this.zhxIuKLv1vc
                }
            };
            return Encoding.UTF8.GetBytes(sSm26Cf6xvYvivLBfN6.BniIs9FpbSv(dictionary));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool SaveReport(Report report, ExportBase export)
        {
            bool flag = true;
            using (MemoryStream stream = base.PrepareToSave(report, export))
            {
                string requestUriString = $"https://apis.live.net/v5.0/me/skydrive/files/{base.Filename}?access_token={this.NDxIuaFQPkb}";
                try
                {
                    WebRequest request = WebRequest.Create(requestUriString);
                    request.Method = "PUT";
                    RequestUtils.SetProxySettings(request, base.ProxySettings);
                    int count = Convert.ToInt32(stream.Length);
                    byte[] buffer = new byte[count];
                    stream.Read(buffer, 0, count);
                    request.ContentLength = buffer.Length;
                    using (Stream stream2 = request.GetRequestStream())
                    {
                        stream2.Write(buffer, 0, count);
                    }
                    request.GetResponse().GetResponseStream();
                }
                catch
                {
                    flag = false;
                }
            }
            return flag;
        }

        public FastReport.Cloud.StorageClient.SkyDrive.ClientInfo ClientInfo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.PvlIuqEqKTD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.PvlIuqEqKTD = value;
        }

        public string AuthCode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zhxIuKLv1vc;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zhxIuKLv1vc = value;
        }

        public string AccessToken
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NDxIuaFQPkb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NDxIuaFQPkb = value;
        }
    }
}

