namespace FastReport.Cloud.StorageClient.GoogleDrive
{
    using FastReport;
    using FastReport.Cloud;
    using FastReport.Cloud.OAuth;
    using FastReport.Cloud.StorageClient;
    using FastReport.Cloud.StorageClient.SkyDrive;
    using FastReport.Export;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net;
    using System.Runtime.CompilerServices;
    using System.Text;
    using Vq5ceLfP8YnqSCuwcwy;

    public class GoogleDriveStorageClient : CloudStorageClient
    {
        private FastReport.Cloud.StorageClient.SkyDrive.ClientInfo ssi2E3OPO8O;
        private string yUL2EWY2SJY;
        private string PZx2EeR1BeU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GoogleDriveStorageClient()
        {
            this.ssi2E3OPO8O = new FastReport.Cloud.StorageClient.SkyDrive.ClientInfo("", "", "");
            this.yUL2EWY2SJY = "";
            this.PZx2EeR1BeU = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GoogleDriveStorageClient(FastReport.Cloud.StorageClient.SkyDrive.ClientInfo clientInfo)
        {
            this.ssi2E3OPO8O = clientInfo;
            this.yUL2EWY2SJY = "";
            this.PZx2EeR1BeU = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetAccessToken()
        {
            $"?client_id={this.ssi2E3OPO8O.Id}&client_secret={this.ssi2E3OPO8O.Secret}&redirect_uri=urn:ietf:wg:oauth:2.0:oob&grant_type=authorization_code&code={this.yUL2EWY2SJY}";
            WebRequest request = WebRequest.Create("https://accounts.google.com/o/oauth2/token");
            request.Method = "POST";
            RequestUtils.SetProxySettings(request, base.ProxySettings);
            request.ContentType = "application/x-www-form-urlencoded";
            byte[] buffer = this.hc02EGN4Kw2();
            request.ContentLength = buffer.Length;
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(buffer, 0, buffer.Length);
            }
            this.PZx2EeR1BeU = Parser.ParseGoogleDriveToken(request.GetResponse().GetResponseStream());
            return this.PZx2EeR1BeU;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetAuthorizationUrl() => 
            $"https://accounts.google.com/o/oauth2/auth?scope={"https%3A%2F%2Fwww.googleapis.com%2Fauth%2Fdrive.file"}&redirect_uri={"urn:ietf:wg:oauth:2.0:oob"}&response_type=code&client_id={this.ssi2E3OPO8O.Id}";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private byte[] hc02EGN4Kw2()
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string> {
                { 
                    "code",
                    this.yUL2EWY2SJY
                },
                { 
                    "client_id",
                    this.ssi2E3OPO8O.Id
                },
                { 
                    "client_secret",
                    this.ssi2E3OPO8O.Secret
                },
                { 
                    "redirect_uri",
                    "urn:ietf:wg:oauth:2.0:oob"
                },
                { 
                    "grant_type",
                    "authorization_code"
                }
            };
            return Encoding.UTF8.GetBytes(sSm26Cf6xvYvivLBfN6.BniIs9FpbSv(dictionary));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool SaveReport(Report report, ExportBase export)
        {
            MemoryStream stream = base.PrepareToSave(report, export);
            try
            {
                WebRequest request = WebRequest.Create($"https://www.googleapis.com/upload/drive/v2/files?uploadType=multipart&access_token={this.PZx2EeR1BeU}");
                request.Method = "POST";
                RequestUtils.SetProxySettings(request, base.ProxySettings);
                request.ContentType = "multipart/related; boundary=foo_bar_baz";
                List<byte> list = new List<byte>();
                StringBuilder builder = new StringBuilder("--foo_bar_baz\r\n");
                builder.Append("Content-Type: application/json; charset=UTF-8\r\n");
                builder.Append("\r\n");
                builder.Append("{\r\n");
                builder.AppendFormat("\"title\": \"{0}\"\r\n", base.Filename);
                builder.Append("}\r\n");
                builder.Append("\r\n");
                builder.Append("--foo_bar_baz\r\n");
                builder.Append("Content-Type: application/octet-stream\r\n");
                builder.Append("\r\n");
                list.AddRange(Encoding.UTF8.GetBytes(builder.ToString()));
                int count = Convert.ToInt32(stream.Length);
                byte[] buffer = new byte[count];
                stream.Read(buffer, 0, count);
                list.AddRange(buffer);
                builder = new StringBuilder("\r\n");
                builder.Append("--foo_bar_baz--");
                list.AddRange(Encoding.UTF8.GetBytes(builder.ToString()));
                byte[] buffer2 = new byte[list.Count];
                buffer2 = list.ToArray();
                request.ContentLength = buffer2.Length;
                using (Stream stream2 = request.GetRequestStream())
                {
                    stream2.Write(buffer2, 0, buffer2.Length);
                }
                request.GetResponse().GetResponseStream();
            }
            catch
            {
                return false;
            }
            finally
            {
                if (stream != null)
                {
                    stream.Dispose();
                }
            }
            return true;
        }

        public FastReport.Cloud.StorageClient.SkyDrive.ClientInfo ClientInfo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ssi2E3OPO8O;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ssi2E3OPO8O = value;
        }

        public string AuthCode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.yUL2EWY2SJY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.yUL2EWY2SJY = value;
        }

        public string AccessToken
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.PZx2EeR1BeU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.PZx2EeR1BeU = value;
        }
    }
}

