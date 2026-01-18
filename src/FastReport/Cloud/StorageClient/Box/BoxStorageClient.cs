namespace FastReport.Cloud.StorageClient.Box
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

    public class BoxStorageClient : CloudStorageClient
    {
        private FastReport.Cloud.StorageClient.SkyDrive.ClientInfo AtaIr5lpjqL;
        private string oE2IrnTJ8wZ;
        private string D0bIrXod35Q;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BoxStorageClient()
        {
            this.AtaIr5lpjqL = new FastReport.Cloud.StorageClient.SkyDrive.ClientInfo("", "", "");
            this.oE2IrnTJ8wZ = "";
            this.D0bIrXod35Q = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BoxStorageClient(FastReport.Cloud.StorageClient.SkyDrive.ClientInfo clientInfo)
        {
            this.AtaIr5lpjqL = clientInfo;
            this.oE2IrnTJ8wZ = "";
            this.D0bIrXod35Q = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetAccessToken()
        {
            $"?client_id={this.AtaIr5lpjqL.Id}&client_secret={this.AtaIr5lpjqL.Secret}&grant_type=authorization_code&code={this.oE2IrnTJ8wZ}";
            WebRequest request = WebRequest.Create("https://www.box.com/api/oauth2/token");
            request.Method = "POST";
            RequestUtils.SetProxySettings(request, base.ProxySettings);
            request.ContentType = "application/x-www-form-urlencoded";
            byte[] buffer = this.VYkIr8ldb0v();
            request.ContentLength = buffer.Length;
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(buffer, 0, buffer.Length);
            }
            this.D0bIrXod35Q = Parser.ParseGoogleDriveToken(request.GetResponse().GetResponseStream());
            return this.D0bIrXod35Q;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetAuthorizationUrl() => 
            $"https://www.box.com/api/oauth2/authorize?response_type=code&redirect_uri={"https%3A%2F%2Fwww.box.com"}&client_id={this.AtaIr5lpjqL.Id}";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool SaveReport(Report report, ExportBase export)
        {
            MemoryStream stream = base.PrepareToSave(report, export);
            try
            {
                WebRequest request = WebRequest.Create(string.Format("https://upload.box.com/api/2.0/files/content", new object[0]));
                request.Method = "POST";
                RequestUtils.SetProxySettings(request, base.ProxySettings);
                request.Headers.Add("Authorization", $"Bearer {this.D0bIrXod35Q}");
                request.ContentType = "multipart/form-data; boundary=\"foo_bar_baz\"";
                List<byte> list = new List<byte>();
                StringBuilder builder = new StringBuilder("--foo_bar_baz\r\n");
                builder.Append($"Content-Disposition: form-data; filename="{base.Filename}"; name="filename"
");
                builder.Append("Content-Type: application/octet-stream\r\n");
                builder.Append("\r\n");
                list.AddRange(Encoding.UTF8.GetBytes(builder.ToString()));
                int count = Convert.ToInt32(stream.Length);
                byte[] buffer = new byte[count];
                stream.Read(buffer, 0, count);
                list.AddRange(buffer);
                builder = new StringBuilder("\r\n--foo_bar_baz\r\n");
                builder.Append("Content-Disposition: form-data; name=\"folder_id\"");
                builder.Append("\r\n\r\n0\r\n");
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

        [MethodImpl(MethodImplOptions.NoInlining)]
        private byte[] VYkIr8ldb0v()
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string> {
                { 
                    "code",
                    this.oE2IrnTJ8wZ
                },
                { 
                    "client_id",
                    this.AtaIr5lpjqL.Id
                },
                { 
                    "client_secret",
                    this.AtaIr5lpjqL.Secret
                },
                { 
                    "grant_type",
                    "authorization_code"
                }
            };
            return Encoding.UTF8.GetBytes(sSm26Cf6xvYvivLBfN6.BniIs9FpbSv(dictionary));
        }

        public FastReport.Cloud.StorageClient.SkyDrive.ClientInfo ClientInfo
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.AtaIr5lpjqL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.AtaIr5lpjqL = value;
        }

        public string AuthCode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.oE2IrnTJ8wZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.oE2IrnTJ8wZ = value;
        }

        public string AccessToken
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.D0bIrXod35Q;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.D0bIrXod35Q = value;
        }
    }
}

