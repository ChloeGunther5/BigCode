namespace FastReport.Cloud.StorageClient.Ftp
{
    using FastReport;
    using FastReport.Cloud;
    using FastReport.Cloud.StorageClient;
    using FastReport.Export;
    using FastReport.Utils;
    using System;
    using System.IO;
    using System.Net;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class FtpStorageClient : CloudStorageClient
    {
        private string qGn2UY6EN89;
        private string JID2UAsZcnX;
        private string Fvv2Ul0HpL4;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FtpStorageClient()
        {
            this.qGn2UY6EN89 = "";
            this.JID2UAsZcnX = "";
            this.Fvv2Ul0HpL4 = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FtpStorageClient(string server, string username, string password)
        {
            this.qGn2UY6EN89 = server;
            this.JID2UAsZcnX = username;
            this.Fvv2Ul0HpL4 = password;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool SaveReport(Report report, ExportBase export)
        {
            bool flag = true;
            MemoryStream stream = base.PrepareToSave(report, export);
            try
            {
                FtpWebRequest request = WebRequest.Create((this.qGn2UY6EN89.StartsWith("ftp://") ? this.qGn2UY6EN89 : ("ftp://" + this.qGn2UY6EN89)) + "/" + Path.GetFileName(base.Filename)) as FtpWebRequest;
                request.Method = "STOR";
                RequestUtils.SetProxySettings(request, base.ProxySettings);
                request.Credentials = new NetworkCredential(this.JID2UAsZcnX, this.Fvv2Ul0HpL4);
                request.UsePassive = true;
                request.UseBinary = true;
                request.KeepAlive = false;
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
            catch (WebException exception)
            {
                MyRes res = new MyRes("Cloud,Ftp");
                if (exception.Status == WebExceptionStatus.NameResolutionFailure)
                {
                    MessageBox.Show(res.Get("ServerNotFoundError"));
                }
                else if (exception.Status == WebExceptionStatus.ProtocolError)
                {
                    MessageBox.Show(res.Get("AccessDeniedError"));
                }
                else
                {
                    MessageBox.Show(res.Get("ServerConnectionFiledError"));
                }
                flag = false;
            }
            finally
            {
                if (stream != null)
                {
                    stream.Dispose();
                }
            }
            return flag;
        }

        public string Server
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.qGn2UY6EN89;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.qGn2UY6EN89 = value;
        }

        public string Username
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JID2UAsZcnX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JID2UAsZcnX = value;
        }

        public string Password
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Fvv2Ul0HpL4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Fvv2Ul0HpL4 = value;
        }
    }
}

