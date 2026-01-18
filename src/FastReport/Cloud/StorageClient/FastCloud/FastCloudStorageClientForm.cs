namespace FastReport.Cloud.StorageClient.FastCloud
{
    using FastReport;
    using FastReport.Cloud.StorageClient;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class FastCloudStorageClientForm : CloudStorageClientForm
    {
        private IContainer WZO2U8VuEGy;
        private FastCloudStorageClient nhK2U5CJikw;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FastCloudStorageClientForm()
        {
            this.nhK2U5CJikw = new FastCloudStorageClient();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FastCloudStorageClientForm(Report report) : base(report)
        {
            this.nhK2U5CJikw = new FastCloudStorageClient();
            this.Init();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void btnOk_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            this.nhK2U5CJikw.ProxySettings = base.GetProxySettings();
            this.nhK2U5CJikw.GetAccessToken("test@fast-report.com", "testtest");
            this.nhK2U5CJikw.SaveReport(base.Report, base.Exports[base.cbFileType.SelectedIndex]);
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.WZO2U8VuEGy != null))
            {
                this.WZO2U8VuEGy.Dispose();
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
            XmlItem item = Config.Root.FindItem("FastCloud").FindItem("StorageSettings");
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
            this.nhK2U5CJikw ??= new FastCloudStorageClient();
            XmlItem item = Config.Root.FindItem("FastCloud").FindItem("StorageSettings");
            this.nhK2U5CJikw.IsUserAuthorized = true;
            base.tbServer.Text = item.GetProp("Server");
            base.tbPort.Text = item.GetProp("Port");
            base.tbUsername.Text = item.GetProp("Username");
            base.tbPassword.Text = item.GetProp("Password");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = new MyRes("Cloud,FastCloud").Get("");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vA02Ukqj6SK()
        {
            base.pgFile.SuspendLayout();
            base.pgProxy.SuspendLayout();
            base.pageControl1.SuspendLayout();
            base.SuspendLayout();
            base.pgFile.Enabled = false;
            base.pgFile.Visible = false;
            base.cbFileType.Location = new Point(0xb3, 13);
            base.buttonSettings.Location = new Point(0x13a, 0x27);
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.ClientSize = new Size(0x218, 0xad);
            base.Name = "FastCloudStorageClientForm";
            base.pgFile.ResumeLayout(false);
            base.pgFile.PerformLayout();
            base.pgProxy.ResumeLayout(false);
            base.pgProxy.PerformLayout();
            base.pageControl1.ResumeLayout(false);
            base.ResumeLayout(false);
        }
    }
}

