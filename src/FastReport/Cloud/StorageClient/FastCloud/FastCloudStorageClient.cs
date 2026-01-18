namespace FastReport.Cloud.StorageClient.FastCloud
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

    public class FastCloudStorageClient : CloudStorageClient
    {
        private string myJ21G8WDjb = "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetAccessToken(string email, string password)
        {
            HttpWebRequest request = (HttpWebRequest) WebRequest.Create("http://puhoff-laptop:3000/api/v1/tokens.json");
            request.Method = "POST";
            RequestUtils.SetProxySettings(request, base.ProxySettings);
            request.ContentType = "application/x-www-form-urlencoded";
            byte[] buffer = this.TO621ULdRui(email, password);
            request.ContentLength = buffer.Length;
            using (Stream stream = request.GetRequestStream())
            {
                stream.Write(buffer, 0, buffer.Length);
            }
            this.myJ21G8WDjb = Parser.ParseFastCloudToken(request.GetResponse().GetResponseStream());
            return this.myJ21G8WDjb;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool oda219ZwooF(Report  )
        {
            MemoryStream stream = base.PrepareToSave( , null);
            try
            {
                WebRequest request = WebRequest.Create($"http://puhoff-laptop:3000/api/v1/reports?user_token={this.myJ21G8WDjb}");
                request.Method = "POST";
                RequestUtils.SetProxySettings(request, base.ProxySettings);
                request.ContentType = "multipart/form-data; boundary=\"foo_bar_baz\"";
                List<byte> list = new List<byte>();
                StringBuilder builder = new StringBuilder("--foo_bar_baz\r\n");
                builder.Append($"Content-Disposition: form-data; name="report[frx_file]"; filename="{base.Filename}"
");
                builder.Append("Content-Type: application/octet-stream\r\n");
                builder.Append("\r\n");
                list.AddRange(Encoding.UTF8.GetBytes(builder.ToString()));
                int count = Convert.ToInt32(stream.Length);
                byte[] buffer = new byte[count];
                stream.Read(buffer, 0, count);
                list.AddRange(buffer);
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
        public override bool SaveReport(Report report, ExportBase export)
        {
            bool flag = true;
            if (!this.oda219ZwooF(report))
            {
                flag = false;
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private byte[] TO621ULdRui(string  , string  )
        {
            Dictionary<string, string> dictionary = new Dictionary<string, string> {
                { 
                    "email",
                     
                },
                { 
                    "password",
                     
                }
            };
            return Encoding.UTF8.GetBytes(sSm26Cf6xvYvivLBfN6.BniIs9FpbSv(dictionary));
        }

        public string AccessToken
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.myJ21G8WDjb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.myJ21G8WDjb = value;
        }
    }
}

