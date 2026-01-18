namespace FastReport.Cloud.StorageClient.Ftp
{
    using FastReport;
    using FastReport.Cloud.StorageClient;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class FtpStorageClientForm : CloudStorageClientForm
    {
        private FtpStorageClient diW2Zj1y7D8;
        private IContainer BQN2ZEbVjBG;
        private Label h9A2ZUFI5yP;
        private Label FGF2Z9CU3Eq;
        private Label suY2ZGTC5bR;
        private TextBox gdj2Z3eXwHH;
        private TextBox xp12ZWwYBcK;
        private TextBox kos2ZevhtJX;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FtpStorageClientForm()
        {
            this.diW2Zj1y7D8 = new FtpStorageClient();
            this.GRL2ZCVI3Sd();
            this.Localize();
            this.Init();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FtpStorageClientForm(string server, string username, string password, Report report) : base(report)
        {
            server = string.IsNullOrEmpty(server) ? "ftp://" : server;
            this.diW2Zj1y7D8 = new FtpStorageClient(server, username, password);
            this.GRL2ZCVI3Sd();
            this.Localize();
            this.Init();
            this.kos2ZevhtJX.Text = server;
            this.xp12ZWwYBcK.Text = username;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void btnOk_Click(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            this.diW2Zj1y7D8.Server = this.kos2ZevhtJX.Text;
            this.diW2Zj1y7D8.Username = this.xp12ZWwYBcK.Text;
            this.diW2Zj1y7D8.Password = this.gdj2Z3eXwHH.Text;
            this.diW2Zj1y7D8.ProxySettings = base.GetProxySettings();
            this.diW2Zj1y7D8.SaveReport(base.Report, base.Exports[base.cbFileType.SelectedIndex]);
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.BQN2ZEbVjBG != null))
            {
                this.BQN2ZEbVjBG.Dispose();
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
            XmlItem item = Config.Root.FindItem("FtpServer").FindItem("StorageSettings");
            item.SetProp("FtpServer", this.kos2ZevhtJX.Text);
            item.SetProp("FtpUsername", this.xp12ZWwYBcK.Text);
            item.SetProp("ProxyServer", base.tbServer.Text);
            item.SetProp("ProxyPort", base.tbPort.Text);
            item.SetProp("ProxyUsername", base.tbUsername.Text);
            item.SetProp("ProxyPassword", base.tbPassword.Text);
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GRL2ZCVI3Sd()
        {
            this.kos2ZevhtJX = new TextBox();
            this.xp12ZWwYBcK = new TextBox();
            this.gdj2Z3eXwHH = new TextBox();
            this.suY2ZGTC5bR = new Label();
            this.FGF2Z9CU3Eq = new Label();
            this.h9A2ZUFI5yP = new Label();
            base.pgFile.SuspendLayout();
            base.pgProxy.SuspendLayout();
            base.pageControl1.SuspendLayout();
            base.SuspendLayout();
            base.pgFile.Controls.Add(this.kos2ZevhtJX);
            base.pgFile.Controls.Add(this.xp12ZWwYBcK);
            base.pgFile.Controls.Add(this.suY2ZGTC5bR);
            base.pgFile.Controls.Add(this.h9A2ZUFI5yP);
            base.pgFile.Controls.Add(this.gdj2Z3eXwHH);
            base.pgFile.Controls.Add(this.FGF2Z9CU3Eq);
            base.pgFile.Size = new Size(0x19b, 0xb2);
            base.pgFile.Controls.SetChildIndex(this.FGF2Z9CU3Eq, 0);
            base.pgFile.Controls.SetChildIndex(this.gdj2Z3eXwHH, 0);
            base.pgFile.Controls.SetChildIndex(this.h9A2ZUFI5yP, 0);
            base.pgFile.Controls.SetChildIndex(base.cbFileType, 0);
            base.pgFile.Controls.SetChildIndex(this.suY2ZGTC5bR, 0);
            base.pgFile.Controls.SetChildIndex(this.xp12ZWwYBcK, 0);
            base.pgFile.Controls.SetChildIndex(base.buttonSettings, 0);
            base.pgFile.Controls.SetChildIndex(base.labelFileType, 0);
            base.pgFile.Controls.SetChildIndex(this.kos2ZevhtJX, 0);
            base.pgProxy.Size = new Size(0x19b, 0xb2);
            base.cbFileType.Location = new Point(0xb3, 0x6c);
            base.labelFileType.Location = new Point(0x17, 0x6f);
            base.buttonSettings.Location = new Point(0x13a, 140);
            base.pageControl1.Size = new Size(0x200, 180);
            base.btnOk.Location = new Point(0x16f, 0xc6);
            base.btnCancel.Location = new Point(0x1c0, 0xc6);
            this.kos2ZevhtJX.Location = new Point(0xb3, 12);
            this.kos2ZevhtJX.Name = "tbFtpServer";
            this.kos2ZevhtJX.Size = new Size(220, 20);
            this.kos2ZevhtJX.TabIndex = 3;
            this.kos2ZevhtJX.Text = "ftp://";
            this.xp12ZWwYBcK.Location = new Point(0xb3, 0x2f);
            this.xp12ZWwYBcK.Name = "tbFtpUsername";
            this.xp12ZWwYBcK.Size = new Size(220, 20);
            this.xp12ZWwYBcK.TabIndex = 4;
            this.gdj2Z3eXwHH.Location = new Point(0xb3, 0x49);
            this.gdj2Z3eXwHH.Name = "tbFtpPassword";
            this.gdj2Z3eXwHH.Size = new Size(220, 20);
            this.gdj2Z3eXwHH.TabIndex = 5;
            this.gdj2Z3eXwHH.UseSystemPasswordChar = true;
            this.suY2ZGTC5bR.AutoSize = true;
            this.suY2ZGTC5bR.Location = new Point(0x17, 15);
            this.suY2ZGTC5bR.Name = "labelFtpServer";
            this.suY2ZGTC5bR.Size = new Size(0x40, 13);
            this.suY2ZGTC5bR.TabIndex = 6;
            this.suY2ZGTC5bR.Text = "FTP Server:";
            this.FGF2Z9CU3Eq.AutoSize = true;
            this.FGF2Z9CU3Eq.Location = new Point(0x17, 50);
            this.FGF2Z9CU3Eq.Name = "labelFtpUsername";
            this.FGF2Z9CU3Eq.Size = new Size(0x3b, 13);
            this.FGF2Z9CU3Eq.TabIndex = 7;
            this.FGF2Z9CU3Eq.Text = "Username:";
            this.h9A2ZUFI5yP.AutoSize = true;
            this.h9A2ZUFI5yP.Location = new Point(0x17, 0x4c);
            this.h9A2ZUFI5yP.Name = "labelFtpPassword";
            this.h9A2ZUFI5yP.Size = new Size(0x21, 13);
            this.h9A2ZUFI5yP.TabIndex = 8;
            this.h9A2ZUFI5yP.Text = "Pass:";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.ClientSize = new Size(0x218, 0xe9);
            base.Name = "FtpStorageClientForm";
            this.Text = "Save to FTP";
            base.pgFile.ResumeLayout(false);
            base.pgFile.PerformLayout();
            base.pgProxy.ResumeLayout(false);
            base.pgProxy.PerformLayout();
            base.pageControl1.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Init()
        {
            base.Init();
            this.diW2Zj1y7D8 ??= new FtpStorageClient();
            XmlItem item = Config.Root.FindItem("FtpServer").FindItem("StorageSettings");
            string prop = item.GetProp("FtpServer");
            string str2 = item.GetProp("FtpUsername");
            if (!string.IsNullOrEmpty(prop) && !string.IsNullOrEmpty(str2))
            {
                this.diW2Zj1y7D8.Server = prop;
                this.diW2Zj1y7D8.Username = str2;
            }
            base.tbServer.Text = item.GetProp("ProxyServer");
            base.tbPort.Text = item.GetProp("ProxyPort");
            base.tbUsername.Text = item.GetProp("ProxyUsername");
            base.tbPassword.Text = item.GetProp("ProxyPassword");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.GRL2ZCVI3Sd();
            MyRes res = new MyRes("Cloud,Ftp");
            this.Text = res.Get("");
            this.suY2ZGTC5bR.Text = res.Get("FtpServer");
            this.FGF2Z9CU3Eq.Text = res.Get("FtpUsername");
            this.h9A2ZUFI5yP.Text = res.Get("FtpPassword");
        }
    }
}

