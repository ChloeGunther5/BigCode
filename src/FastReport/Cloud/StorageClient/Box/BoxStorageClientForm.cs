namespace FastReport.Cloud.StorageClient.Box
{
    using FastReport;
    using FastReport.Cloud.StorageClient;
    using FastReport.Cloud.StorageClient.SkyDrive;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class BoxStorageClientForm : CloudStorageClientForm
    {
        private BoxStorageClient oF0IH6qRDpR;
        private IContainer vl5IHBheSvu;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BoxStorageClientForm()
        {
            this.oF0IH6qRDpR = new BoxStorageClient();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BoxStorageClientForm(ClientInfo clientInfo, Report report) : base(report)
        {
            this.oF0IH6qRDpR = new BoxStorageClient(clientInfo);
            this.Init();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void btnOk_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            if (!this.oF0IH6qRDpR.IsUserAuthorized || string.IsNullOrEmpty(this.oF0IH6qRDpR.AccessToken))
            {
                WebBrowserForm form = new WebBrowserForm(this.oF0IH6qRDpR.GetAuthorizationUrl());
                form.ShowDialog();
                this.oF0IH6qRDpR.AuthCode = form.AuthCode;
                this.oF0IH6qRDpR.IsUserAuthorized = true;
                this.oF0IH6qRDpR.GetAccessToken();
            }
            this.oF0IH6qRDpR.ProxySettings = base.GetProxySettings();
            if (!this.oF0IH6qRDpR.SaveReport(base.Report, base.Exports[base.cbFileType.SelectedIndex]))
            {
                WebBrowserForm form2 = new WebBrowserForm(this.oF0IH6qRDpR.GetAuthorizationUrl());
                form2.ShowDialog();
                this.oF0IH6qRDpR.AuthCode = form2.AuthCode;
                this.oF0IH6qRDpR.IsUserAuthorized = true;
                this.oF0IH6qRDpR.GetAccessToken();
                this.oF0IH6qRDpR.ProxySettings = base.GetProxySettings();
                this.oF0IH6qRDpR.SaveReport(base.Report, base.Exports[base.cbFileType.SelectedIndex]);
            }
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.vl5IHBheSvu != null))
            {
                this.vl5IHBheSvu.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool Done()
        {
            if (!base.Done())
            {
                return false;
            }
            XmlItem item = Config.Root.FindItem("BoxCloud").FindItem("StorageSettings");
            item.SetProp("ClientId", this.oF0IH6qRDpR.ClientInfo.Id);
            item.SetProp("ClientSecret", this.oF0IH6qRDpR.ClientInfo.Secret);
            item.SetProp("AuthCode", this.oF0IH6qRDpR.AuthCode);
            item.SetProp("IsUserAuthorized", this.oF0IH6qRDpR.IsUserAuthorized.ToString());
            item.SetProp("AccessToken", this.oF0IH6qRDpR.AccessToken);
            item.SetProp("Server", base.tbServer.Text);
            item.SetProp("Port", base.tbPort.Text);
            item.SetProp("Username", base.tbUsername.Text);
            item.SetProp("Password", base.tbPassword.Text);
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Init()
        {
            base.Init();
            this.oF0IH6qRDpR ??= new BoxStorageClient();
            XmlItem item = Config.Root.FindItem("BoxCloud").FindItem("StorageSettings");
            string prop = item.GetProp("ClientId");
            string str2 = item.GetProp("ClientSecret");
            if (!string.IsNullOrEmpty(prop) && !string.IsNullOrEmpty(str2))
            {
                this.oF0IH6qRDpR.ClientInfo.Id = prop;
                this.oF0IH6qRDpR.ClientInfo.Secret = str2;
            }
            this.oF0IH6qRDpR.AuthCode = item.GetProp("AuthCode");
            string str3 = item.GetProp("IsUserAuthorized");
            this.oF0IH6qRDpR.IsUserAuthorized = !string.IsNullOrEmpty(str3) ? Convert.ToBoolean(str3) : false;
            string str4 = item.GetProp("AccessToken");
            if (!string.IsNullOrEmpty(str4))
            {
                this.oF0IH6qRDpR.AccessToken = str4;
            }
            base.tbServer.Text = item.GetProp("Server");
            base.tbPort.Text = item.GetProp("Port");
            base.tbUsername.Text = item.GetProp("Username");
            base.tbPassword.Text = item.GetProp("Password");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Cloud,Box").Get("");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RVQIHdqhw2K()
        {
            base.pgFile.SuspendLayout();
            base.pgProxy.SuspendLayout();
            base.pageControl1.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Click += new EventHandler(this.btnOk_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.ClientSize = new Size(0x218, 0xad);
            base.Name = "BoxStorageClientForm";
            base.pgFile.ResumeLayout(false);
            base.pgFile.PerformLayout();
            base.pgProxy.ResumeLayout(false);
            base.pgProxy.PerformLayout();
            base.pageControl1.ResumeLayout(false);
            base.ResumeLayout(false);
        }
    }
}

