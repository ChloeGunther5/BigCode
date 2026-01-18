namespace FastReport.Cloud.StorageClient
{
    using FastReport;
    using FastReport.Cloud;
    using FastReport.Controls;
    using FastReport.Export;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class CloudStorageClientForm : BaseDialogForm
    {
        private FastReport.Report Dn72Zstbffp;
        private List<ExportBase> hXV2ZtpOl7m;
        private IContainer nTB2ZRkqUrJ;
        protected PageControlPage pgFile;
        protected PageControlPage pgProxy;
        protected ComboBox cbFileType;
        protected Label labelFileType;
        protected Button buttonSettings;
        protected Label labelColon;
        protected Label labelPassword;
        protected Label labelUsername;
        protected Label labelServer;
        protected TextBox tbUsername;
        protected TextBox tbPort;
        protected TextBox tbServer;
        protected TextBox tbPassword;
        protected PageControl pageControl1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CloudStorageClientForm()
        {
            this.Dn72Zstbffp = new FastReport.Report();
            this.TbZ2ZT1OWwR();
            this.Localize();
            this.Init();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CloudStorageClientForm(FastReport.Report report)
        {
            this.Dn72Zstbffp = report;
            this.TbZ2ZT1OWwR();
            this.Localize();
            this.Init();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void btnOk_Click(object sender, EventArgs e)
        {
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void buttonSettings_Click(object sender, EventArgs e)
        {
            ExportBase base2 = this.hXV2ZtpOl7m[this.cbFileType.SelectedIndex];
            base2.SetReport(this.Dn72Zstbffp);
            base2.ShowDialog();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void cbFileType_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.buttonSettings.Enabled = this.cbFileType.SelectedIndex != 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void CloudStorageClientForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if ((base.DialogResult == DialogResult.OK) && !this.Done())
            {
                e.Cancel = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.nTB2ZRkqUrJ != null))
            {
                this.nTB2ZRkqUrJ.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual bool Done()
        {
            if (string.IsNullOrEmpty(this.tbPort.Text) || this.IsNumeric(this.tbPort.Text))
            {
                return true;
            }
            Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Cloud,CloudStorage,PortError"));
            this.tbPort.Focus();
            return false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected CloudProxySettings GetProxySettings()
        {
            CloudProxySettings settings = null;
            if (!string.IsNullOrEmpty(this.tbServer.Text))
            {
                int port = 0;
                if (!this.IsNumeric(this.tbPort.Text))
                {
                    Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Cloud,CloudStorage,PortError"));
                }
                else
                {
                    port = Convert.ToInt32(this.tbPort.Text);
                }
                settings = new CloudProxySettings(ProxyType.Http, this.tbServer.Text, port, this.tbUsername.Text, this.tbPassword.Text);
            }
            return settings;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void Init()
        {
            this.InitExports();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void InitExports()
        {
            this.hXV2ZtpOl7m = new List<ExportBase>();
            List<ObjectInfo> list = new List<ObjectInfo>();
            this.cbFileType.Items.Clear();
            RegisteredObjects.Objects.EnumItems(list);
            this.cbFileType.Items.Add(Res.Get("Preview,SaveNative"));
            this.hXV2ZtpOl7m.Add(null);
            foreach (ObjectInfo info in list)
            {
                if ((info.Object != null) && info.Object.IsSubclassOf(typeof(ExportBase)))
                {
                    this.cbFileType.Items.Add(Res.TryGet(info.Text));
                    this.hXV2ZtpOl7m.Add(Activator.CreateInstance(info.Object) as ExportBase);
                }
            }
            this.cbFileType.SelectedIndex = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected bool IsNumeric(string str)
        {
            if (!string.IsNullOrEmpty(str))
            {
                try
                {
                    Convert.ToInt32(str);
                }
                catch
                {
                    return false;
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Cloud,CloudStorage");
            this.Text = res.Get("");
            this.pgFile.Text = res.Get("File");
            this.pgProxy.Text = res.Get("Proxy");
            this.labelFileType.Text = res.Get("FileType");
            this.buttonSettings.Text = res.Get("Settings");
            this.labelServer.Text = res.Get("Server");
            this.labelUsername.Text = res.Get("Username");
            this.labelPassword.Text = res.Get("Password");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TbZ2ZT1OWwR()
        {
            this.pageControl1 = new PageControl();
            this.pgFile = new PageControlPage();
            this.buttonSettings = new Button();
            this.cbFileType = new ComboBox();
            this.labelFileType = new Label();
            this.pgProxy = new PageControlPage();
            this.tbPassword = new TextBox();
            this.tbUsername = new TextBox();
            this.tbPort = new TextBox();
            this.tbServer = new TextBox();
            this.labelColon = new Label();
            this.labelPassword = new Label();
            this.labelUsername = new Label();
            this.labelServer = new Label();
            this.pageControl1.SuspendLayout();
            this.pgFile.SuspendLayout();
            this.pgProxy.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x170, 0x8a);
            base.btnOk.Click += new EventHandler(this.btnOk_Click);
            base.btnCancel.Location = new Point(0x1c1, 0x8a);
            this.pageControl1.Controls.Add(this.pgFile);
            this.pageControl1.Controls.Add(this.pgProxy);
            this.pageControl1.HighlightPageIndex = -1;
            this.pageControl1.Location = new Point(12, 12);
            this.pageControl1.Name = "pageControl1";
            this.pageControl1.SelectorWidth = 100;
            this.pageControl1.Size = new Size(0x200, 120);
            this.pageControl1.TabIndex = 0x13;
            this.pageControl1.Text = "pageControl1";
            this.pgFile.BackColor = SystemColors.Window;
            this.pgFile.Controls.Add(this.buttonSettings);
            this.pgFile.Controls.Add(this.cbFileType);
            this.pgFile.Controls.Add(this.labelFileType);
            this.pgFile.Dock = DockStyle.Fill;
            this.pgFile.Location = new Point(100, 1);
            this.pgFile.Name = "pgFile";
            this.pgFile.Size = new Size(0x19b, 0x76);
            this.pgFile.TabIndex = 0;
            this.pgFile.Text = "File";
            this.buttonSettings.Enabled = false;
            this.buttonSettings.Location = new Point(0x139, 40);
            this.buttonSettings.Name = "buttonSettings";
            this.buttonSettings.Size = new Size(0x55, 0x17);
            this.buttonSettings.TabIndex = 2;
            this.buttonSettings.Text = "Settings...";
            this.buttonSettings.UseVisualStyleBackColor = true;
            this.buttonSettings.Click += new EventHandler(this.buttonSettings_Click);
            this.cbFileType.FormattingEnabled = true;
            this.cbFileType.Location = new Point(0xb2, 13);
            this.cbFileType.Name = "cbFileType";
            this.cbFileType.Size = new Size(220, 0x15);
            this.cbFileType.TabIndex = 1;
            this.cbFileType.SelectedIndexChanged += new EventHandler(this.cbFileType_SelectedIndexChanged);
            this.labelFileType.AutoSize = true;
            this.labelFileType.Location = new Point(0x16, 0x10);
            this.labelFileType.Name = "labelFileType";
            this.labelFileType.Size = new Size(0x36, 13);
            this.labelFileType.TabIndex = 0;
            this.labelFileType.Text = "File Type:";
            this.pgProxy.BackColor = SystemColors.Window;
            this.pgProxy.Controls.Add(this.tbPassword);
            this.pgProxy.Controls.Add(this.tbUsername);
            this.pgProxy.Controls.Add(this.tbPort);
            this.pgProxy.Controls.Add(this.tbServer);
            this.pgProxy.Controls.Add(this.labelColon);
            this.pgProxy.Controls.Add(this.labelPassword);
            this.pgProxy.Controls.Add(this.labelUsername);
            this.pgProxy.Controls.Add(this.labelServer);
            this.pgProxy.Dock = DockStyle.Fill;
            this.pgProxy.Location = new Point(100, 1);
            this.pgProxy.Name = "pgProxy";
            this.pgProxy.Size = new Size(0x19b, 0x76);
            this.pgProxy.TabIndex = 1;
            this.pgProxy.Text = "Proxy";
            this.tbPassword.Location = new Point(0x7e, 0x53);
            this.tbPassword.Name = "tbPassword";
            this.tbPassword.Size = new Size(200, 20);
            this.tbPassword.TabIndex = 7;
            this.tbPassword.UseSystemPasswordChar = true;
            this.tbUsername.Location = new Point(0x7e, 0x39);
            this.tbUsername.Name = "tbUsername";
            this.tbUsername.Size = new Size(200, 20);
            this.tbUsername.TabIndex = 6;
            this.tbPort.Location = new Point(0x15d, 13);
            this.tbPort.Name = "tbPort";
            this.tbPort.Size = new Size(50, 20);
            this.tbPort.TabIndex = 5;
            this.tbServer.Location = new Point(0x7e, 13);
            this.tbServer.Name = "tbServer";
            this.tbServer.Size = new Size(200, 20);
            this.tbServer.TabIndex = 4;
            this.labelColon.AutoSize = true;
            this.labelColon.Location = new Point(0x14c, 0x10);
            this.labelColon.Name = "labelColon";
            this.labelColon.Size = new Size(11, 13);
            this.labelColon.TabIndex = 3;
            this.labelColon.Text = ":";
            this.labelPassword.AutoSize = true;
            this.labelPassword.Location = new Point(0x16, 0x56);
            this.labelPassword.Name = "labelPassword";
            this.labelPassword.Size = new Size(0x39, 13);
            this.labelPassword.TabIndex = 2;
            this.labelPassword.Text = "Password:";
            this.labelUsername.AutoSize = true;
            this.labelUsername.Location = new Point(0x16, 60);
            this.labelUsername.Name = "labelUsername";
            this.labelUsername.Size = new Size(0x3b, 13);
            this.labelUsername.TabIndex = 1;
            this.labelUsername.Text = "Username:";
            this.labelServer.AutoSize = true;
            this.labelServer.Location = new Point(0x16, 0x10);
            this.labelServer.Name = "labelServer";
            this.labelServer.Size = new Size(0x2b, 13);
            this.labelServer.TabIndex = 0;
            this.labelServer.Text = "Server:";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x218, 0xad);
            base.Controls.Add(this.pageControl1);
            base.Name = "CloudStorageClientForm";
            this.Text = "Save to Dropbox";
            base.FormClosing += new FormClosingEventHandler(this.CloudStorageClientForm_FormClosing);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.pageControl1, 0);
            this.pageControl1.ResumeLayout(false);
            this.pgFile.ResumeLayout(false);
            this.pgFile.PerformLayout();
            this.pgProxy.ResumeLayout(false);
            this.pgProxy.PerformLayout();
            base.ResumeLayout(false);
        }

        public FastReport.Report Report
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Dn72Zstbffp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Dn72Zstbffp = value;
        }

        public List<ExportBase> Exports
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hXV2ZtpOl7m;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hXV2ZtpOl7m = value;
        }
    }
}

