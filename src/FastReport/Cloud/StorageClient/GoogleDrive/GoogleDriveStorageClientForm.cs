namespace FastReport.Cloud.StorageClient.GoogleDrive
{
    using FastReport;
    using FastReport.Cloud.StorageClient;
    using FastReport.Cloud.StorageClient.SkyDrive;
    using FastReport.Controls;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class GoogleDriveStorageClientForm : CloudStorageClientForm
    {
        private IContainer iED2EUkUWud;
        private GoogleDriveStorageClient M7U2E9Y2q0e;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GoogleDriveStorageClientForm()
        {
            this.M7U2E9Y2q0e = new GoogleDriveStorageClient();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GoogleDriveStorageClientForm(ClientInfo clientInfo, Report report) : base(report)
        {
            this.M7U2E9Y2q0e = new GoogleDriveStorageClient(clientInfo);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void btnOk_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            if (!this.M7U2E9Y2q0e.IsUserAuthorized || string.IsNullOrEmpty(this.M7U2E9Y2q0e.AccessToken))
            {
                WebBrowserForm form = new WebBrowserForm(this.M7U2E9Y2q0e.GetAuthorizationUrl());
                form.ShowDialog();
                this.M7U2E9Y2q0e.AuthCode = form.AuthCode;
                this.M7U2E9Y2q0e.IsUserAuthorized = true;
                this.M7U2E9Y2q0e.GetAccessToken();
            }
            this.M7U2E9Y2q0e.ProxySettings = base.GetProxySettings();
            if (!this.M7U2E9Y2q0e.SaveReport(base.Report, base.Exports[base.cbFileType.SelectedIndex]))
            {
                WebBrowserForm form2 = new WebBrowserForm(this.M7U2E9Y2q0e.GetAuthorizationUrl());
                form2.ShowDialog();
                this.M7U2E9Y2q0e.AuthCode = form2.AuthCode;
                this.M7U2E9Y2q0e.IsUserAuthorized = true;
                this.M7U2E9Y2q0e.GetAccessToken();
                this.M7U2E9Y2q0e.ProxySettings = base.GetProxySettings();
                this.M7U2E9Y2q0e.SaveReport(base.Report, base.Exports[base.cbFileType.SelectedIndex]);
            }
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.iED2EUkUWud != null))
            {
                this.iED2EUkUWud.Dispose();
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
            XmlItem item = Config.Root.FindItem("GoogleDriveCloud").FindItem("StorageSettings");
            item.SetProp("ClientId", this.M7U2E9Y2q0e.ClientInfo.Id);
            item.SetProp("ClientSecret", this.M7U2E9Y2q0e.ClientInfo.Secret);
            item.SetProp("AuthCode", this.M7U2E9Y2q0e.AuthCode);
            item.SetProp("IsUserAuthorized", this.M7U2E9Y2q0e.IsUserAuthorized.ToString());
            item.SetProp("AccessToken", this.M7U2E9Y2q0e.AccessToken);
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
            this.M7U2E9Y2q0e ??= new GoogleDriveStorageClient();
            XmlItem item = Config.Root.FindItem("GoogleDriveCloud").FindItem("StorageSettings");
            string prop = item.GetProp("ClientId");
            string str2 = item.GetProp("ClientSecret");
            if (!string.IsNullOrEmpty(prop) && !string.IsNullOrEmpty(str2))
            {
                this.M7U2E9Y2q0e.ClientInfo.Id = prop;
                this.M7U2E9Y2q0e.ClientInfo.Secret = str2;
            }
            this.M7U2E9Y2q0e.AuthCode = item.GetProp("AuthCode");
            string str3 = item.GetProp("IsUserAuthorized");
            this.M7U2E9Y2q0e.IsUserAuthorized = !string.IsNullOrEmpty(str3) ? Convert.ToBoolean(str3) : false;
            string str4 = item.GetProp("AccessToken");
            if (!string.IsNullOrEmpty(str4))
            {
                this.M7U2E9Y2q0e.AccessToken = str4;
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
            this.Text = new MyRes("Cloud,GoogleDrive").Get("");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VnV2EElFi7T()
        {
            base.pageControl1 = new PageControl();
            base.pgFile.SuspendLayout();
            base.pgProxy.SuspendLayout();
            base.pageControl1.SuspendLayout();
            base.SuspendLayout();
            base.pageControl1.Controls.Add(base.pgFile);
            base.pageControl1.Controls.Add(base.pgProxy);
            base.pageControl1.HighlightPageIndex = -1;
            base.pageControl1.Location = new Point(12, 12);
            base.pageControl1.Name = "pageControl1";
            base.pageControl1.SelectorWidth = 100;
            base.pageControl1.Size = new Size(0x200, 120);
            base.pageControl1.TabIndex = 0x13;
            base.pageControl1.Text = "pageControl1";
            base.btnOk.Click += new EventHandler(this.btnOk_Click);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x218, 0xad);
            base.Controls.Add(base.pageControl1);
            base.Name = "GoogleDriveStorageClientForm";
            this.Text = "Save to Google Drive";
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.pageControl1, 0);
            base.pgFile.ResumeLayout(false);
            base.pgFile.PerformLayout();
            base.pgProxy.ResumeLayout(false);
            base.pgProxy.PerformLayout();
            base.pageControl1.ResumeLayout(false);
            base.ResumeLayout(false);
        }
    }
}

