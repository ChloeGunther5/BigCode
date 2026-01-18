namespace FastReport.Cloud.StorageClient.SkyDrive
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

    public class SkyDriveStorageClientForm : BaseDialogForm
    {
        private SkyDriveStorageClient eBxIuBjmGM2;
        private List<ExportBase> Fo5Iuy7DtAE;
        private Report YERIuuIH1dF;
        private IContainer p7ZIurMFrtr;
        private PageControl BlYIucXrdRn;
        private PageControlPage vytIuJmLs0W;
        private PageControlPage ui7IuzKA02G;
        private ComboBox K7BIrZ98hlD;
        private Label mdYIr2nljaQ;
        private Button IFrIrIGMdLp;
        private Label eTHIrgJqtNE;
        private Label dExIrVsxMIB;
        private Label uhBIroGOsg5;
        private Label HfwIrpJiWfe;
        private TextBox FIdIrYjwfXN;
        private TextBox JrvIrA43iY9;
        private TextBox grlIrl6oIcK;
        private TextBox lFOIrkgO8xh;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SkyDriveStorageClientForm(ClientInfo clientInfo, Report report)
        {
            this.eBxIuBjmGM2 = new SkyDriveStorageClient(clientInfo);
            this.YERIuuIH1dF = report;
            this.YnuIu6lICr6();
            this.Localize();
            this.XeBIumb9TXA();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.p7ZIurMFrtr != null))
            {
                this.p7ZIurMFrtr.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dXjIufwT46m(object  , EventArgs  )
        {
            ExportBase base2 = this.Fo5Iuy7DtAE[this.K7BIrZ98hlD.SelectedIndex];
            base2.SetReport(this.YERIuuIH1dF);
            base2.ShowDialog();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool hYHIuH5mBq2()
        {
            if (!string.IsNullOrEmpty(this.JrvIrA43iY9.Text) && !this.wdjIu0iarhN(this.JrvIrA43iY9.Text))
            {
                Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Cloud,SkyDrive,PortError"));
                this.JrvIrA43iY9.Focus();
                return false;
            }
            XmlItem item = Config.Root.FindItem("SkyDriveCloud").FindItem("StorageSettings");
            item.SetProp("ClientId", this.eBxIuBjmGM2.ClientInfo.Id);
            item.SetProp("ClientSecret", this.eBxIuBjmGM2.ClientInfo.Secret);
            item.SetProp("AuthCode", this.eBxIuBjmGM2.AuthCode);
            item.SetProp("IsUserAuthorized", this.eBxIuBjmGM2.IsUserAuthorized.ToString());
            item.SetProp("AccessToken", this.eBxIuBjmGM2.AccessToken);
            item.SetProp("Server", this.grlIrl6oIcK.Text);
            item.SetProp("Port", this.JrvIrA43iY9.Text);
            item.SetProp("Username", this.FIdIrYjwfXN.Text);
            item.SetProp("Password", this.lFOIrkgO8xh.Text);
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LKrIuQQ0g43(object  , FormClosingEventArgs  )
        {
            if ((base.DialogResult == DialogResult.OK) && !this.hYHIuH5mBq2())
            {
                 .Cancel = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Cloud,SkyDrive");
            this.Text = res.Get("");
            this.vytIuJmLs0W.Text = res.Get("File");
            this.ui7IuzKA02G.Text = res.Get("Proxy");
            this.mdYIr2nljaQ.Text = res.Get("FileType");
            this.IFrIrIGMdLp.Text = res.Get("Settings");
            this.HfwIrpJiWfe.Text = res.Get("Server");
            this.uhBIroGOsg5.Text = res.Get("Username");
            this.dExIrVsxMIB.Text = res.Get("Password");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ngCIuxP0xTt(object  , EventArgs  )
        {
            this.IFrIrIGMdLp.Enabled = this.K7BIrZ98hlD.SelectedIndex != 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void V7vIudwoWcd(object  , EventArgs  )
        {
            this.Cursor = Cursors.WaitCursor;
            if (!this.eBxIuBjmGM2.IsUserAuthorized || string.IsNullOrEmpty(this.eBxIuBjmGM2.AccessToken))
            {
                WebBrowserForm form = new WebBrowserForm(this.eBxIuBjmGM2.GetAuthorizationUrl());
                form.ShowDialog();
                this.eBxIuBjmGM2.AuthCode = form.AuthCode;
                this.eBxIuBjmGM2.IsUserAuthorized = true;
                this.eBxIuBjmGM2.GetAccessToken();
            }
            this.eBxIuBjmGM2.ProxySettings = this.zsLIuPyh7yr();
            if (!this.eBxIuBjmGM2.SaveReport(this.YERIuuIH1dF, this.Fo5Iuy7DtAE[this.K7BIrZ98hlD.SelectedIndex]))
            {
                WebBrowserForm form2 = new WebBrowserForm(this.eBxIuBjmGM2.GetAuthorizationUrl());
                form2.ShowDialog();
                this.eBxIuBjmGM2.AuthCode = form2.AuthCode;
                this.eBxIuBjmGM2.IsUserAuthorized = true;
                this.eBxIuBjmGM2.GetAccessToken();
                this.eBxIuBjmGM2.ProxySettings = this.zsLIuPyh7yr();
                this.eBxIuBjmGM2.SaveReport(this.YERIuuIH1dF, this.Fo5Iuy7DtAE[this.K7BIrZ98hlD.SelectedIndex]);
            }
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool wdjIu0iarhN(string  )
        {
            if (!string.IsNullOrEmpty( ))
            {
                try
                {
                    Convert.ToInt32( );
                }
                catch
                {
                    return false;
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XeBIumb9TXA()
        {
            this.Fo5Iuy7DtAE = new List<ExportBase>();
            List<ObjectInfo> list = new List<ObjectInfo>();
            RegisteredObjects.Objects.EnumItems(list);
            this.K7BIrZ98hlD.Items.Add(Res.Get("Preview,SaveNative"));
            this.Fo5Iuy7DtAE.Add(null);
            foreach (ObjectInfo info in list)
            {
                if ((info.Object != null) && info.Object.IsSubclassOf(typeof(ExportBase)))
                {
                    this.K7BIrZ98hlD.Items.Add(Res.TryGet(info.Text));
                    this.Fo5Iuy7DtAE.Add(Activator.CreateInstance(info.Object) as ExportBase);
                }
            }
            this.K7BIrZ98hlD.SelectedIndex = 0;
            XmlItem item = Config.Root.FindItem("SkyDriveCloud").FindItem("StorageSettings");
            string prop = item.GetProp("ClientId");
            string str2 = item.GetProp("ClientSecret");
            if (!string.IsNullOrEmpty(prop) && !string.IsNullOrEmpty(str2))
            {
                this.eBxIuBjmGM2.ClientInfo.Id = prop;
                this.eBxIuBjmGM2.ClientInfo.Secret = str2;
            }
            this.eBxIuBjmGM2.AuthCode = item.GetProp("AuthCode");
            string str3 = item.GetProp("IsUserAuthorized");
            this.eBxIuBjmGM2.IsUserAuthorized = !string.IsNullOrEmpty(str3) ? Convert.ToBoolean(str3) : false;
            string str4 = item.GetProp("AccessToken");
            if (!string.IsNullOrEmpty(str4))
            {
                this.eBxIuBjmGM2.AccessToken = str4;
            }
            this.grlIrl6oIcK.Text = item.GetProp("Server");
            this.JrvIrA43iY9.Text = item.GetProp("Port");
            this.FIdIrYjwfXN.Text = item.GetProp("Username");
            this.lFOIrkgO8xh.Text = item.GetProp("Password");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YnuIu6lICr6()
        {
            this.BlYIucXrdRn = new PageControl();
            this.vytIuJmLs0W = new PageControlPage();
            this.IFrIrIGMdLp = new Button();
            this.K7BIrZ98hlD = new ComboBox();
            this.mdYIr2nljaQ = new Label();
            this.ui7IuzKA02G = new PageControlPage();
            this.lFOIrkgO8xh = new TextBox();
            this.FIdIrYjwfXN = new TextBox();
            this.JrvIrA43iY9 = new TextBox();
            this.grlIrl6oIcK = new TextBox();
            this.eTHIrgJqtNE = new Label();
            this.dExIrVsxMIB = new Label();
            this.uhBIroGOsg5 = new Label();
            this.HfwIrpJiWfe = new Label();
            this.BlYIucXrdRn.SuspendLayout();
            this.vytIuJmLs0W.SuspendLayout();
            this.ui7IuzKA02G.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x170, 0x8a);
            base.btnOk.Click += new EventHandler(this.V7vIudwoWcd);
            base.btnCancel.Location = new Point(0x1c1, 0x8a);
            this.BlYIucXrdRn.Controls.Add(this.vytIuJmLs0W);
            this.BlYIucXrdRn.Controls.Add(this.ui7IuzKA02G);
            this.BlYIucXrdRn.HighlightPageIndex = -1;
            this.BlYIucXrdRn.Location = new Point(12, 12);
            this.BlYIucXrdRn.Name = "pageControl1";
            this.BlYIucXrdRn.SelectorWidth = 100;
            this.BlYIucXrdRn.Size = new Size(0x200, 120);
            this.BlYIucXrdRn.TabIndex = 0x13;
            this.BlYIucXrdRn.Text = "pageControl1";
            this.vytIuJmLs0W.BackColor = SystemColors.Window;
            this.vytIuJmLs0W.Controls.Add(this.IFrIrIGMdLp);
            this.vytIuJmLs0W.Controls.Add(this.K7BIrZ98hlD);
            this.vytIuJmLs0W.Controls.Add(this.mdYIr2nljaQ);
            this.vytIuJmLs0W.Dock = DockStyle.Fill;
            this.vytIuJmLs0W.Location = new Point(100, 1);
            this.vytIuJmLs0W.Name = "pgFile";
            this.vytIuJmLs0W.Size = new Size(0x19b, 0x76);
            this.vytIuJmLs0W.TabIndex = 0;
            this.vytIuJmLs0W.Text = "File";
            this.IFrIrIGMdLp.Enabled = false;
            this.IFrIrIGMdLp.Location = new Point(0x139, 40);
            this.IFrIrIGMdLp.Name = "buttonSettings";
            this.IFrIrIGMdLp.Size = new Size(0x55, 0x17);
            this.IFrIrIGMdLp.TabIndex = 2;
            this.IFrIrIGMdLp.Text = "Settings...";
            this.IFrIrIGMdLp.UseVisualStyleBackColor = true;
            this.IFrIrIGMdLp.Click += new EventHandler(this.dXjIufwT46m);
            this.K7BIrZ98hlD.FormattingEnabled = true;
            this.K7BIrZ98hlD.Location = new Point(0xb2, 13);
            this.K7BIrZ98hlD.Name = "cbFileType";
            this.K7BIrZ98hlD.Size = new Size(220, 0x15);
            this.K7BIrZ98hlD.TabIndex = 1;
            this.K7BIrZ98hlD.SelectedIndexChanged += new EventHandler(this.ngCIuxP0xTt);
            this.mdYIr2nljaQ.AutoSize = true;
            this.mdYIr2nljaQ.Location = new Point(0x16, 0x10);
            this.mdYIr2nljaQ.Name = "labelFileType";
            this.mdYIr2nljaQ.Size = new Size(0x36, 13);
            this.mdYIr2nljaQ.TabIndex = 0;
            this.mdYIr2nljaQ.Text = "File Type:";
            this.ui7IuzKA02G.BackColor = SystemColors.Window;
            this.ui7IuzKA02G.Controls.Add(this.lFOIrkgO8xh);
            this.ui7IuzKA02G.Controls.Add(this.FIdIrYjwfXN);
            this.ui7IuzKA02G.Controls.Add(this.JrvIrA43iY9);
            this.ui7IuzKA02G.Controls.Add(this.grlIrl6oIcK);
            this.ui7IuzKA02G.Controls.Add(this.eTHIrgJqtNE);
            this.ui7IuzKA02G.Controls.Add(this.dExIrVsxMIB);
            this.ui7IuzKA02G.Controls.Add(this.uhBIroGOsg5);
            this.ui7IuzKA02G.Controls.Add(this.HfwIrpJiWfe);
            this.ui7IuzKA02G.Dock = DockStyle.Fill;
            this.ui7IuzKA02G.Location = new Point(100, 1);
            this.ui7IuzKA02G.Name = "pgProxy";
            this.ui7IuzKA02G.Size = new Size(0x19b, 0x76);
            this.ui7IuzKA02G.TabIndex = 1;
            this.ui7IuzKA02G.Text = "Proxy";
            this.lFOIrkgO8xh.Location = new Point(0x7e, 0x53);
            this.lFOIrkgO8xh.Name = "tbPassword";
            this.lFOIrkgO8xh.Size = new Size(200, 20);
            this.lFOIrkgO8xh.TabIndex = 7;
            this.lFOIrkgO8xh.UseSystemPasswordChar = true;
            this.FIdIrYjwfXN.Location = new Point(0x7e, 0x39);
            this.FIdIrYjwfXN.Name = "tbUsername";
            this.FIdIrYjwfXN.Size = new Size(200, 20);
            this.FIdIrYjwfXN.TabIndex = 6;
            this.JrvIrA43iY9.Location = new Point(0x15d, 13);
            this.JrvIrA43iY9.Name = "tbPort";
            this.JrvIrA43iY9.Size = new Size(50, 20);
            this.JrvIrA43iY9.TabIndex = 5;
            this.grlIrl6oIcK.Location = new Point(0x7e, 13);
            this.grlIrl6oIcK.Name = "tbServer";
            this.grlIrl6oIcK.Size = new Size(200, 20);
            this.grlIrl6oIcK.TabIndex = 4;
            this.eTHIrgJqtNE.AutoSize = true;
            this.eTHIrgJqtNE.Location = new Point(0x14c, 0x10);
            this.eTHIrgJqtNE.Name = "labelColon";
            this.eTHIrgJqtNE.Size = new Size(11, 13);
            this.eTHIrgJqtNE.TabIndex = 3;
            this.eTHIrgJqtNE.Text = ":";
            this.dExIrVsxMIB.AutoSize = true;
            this.dExIrVsxMIB.Location = new Point(0x16, 0x56);
            this.dExIrVsxMIB.Name = "labelPassword";
            this.dExIrVsxMIB.Size = new Size(0x39, 13);
            this.dExIrVsxMIB.TabIndex = 2;
            this.dExIrVsxMIB.Text = "Password:";
            this.uhBIroGOsg5.AutoSize = true;
            this.uhBIroGOsg5.Location = new Point(0x16, 60);
            this.uhBIroGOsg5.Name = "labelUsername";
            this.uhBIroGOsg5.Size = new Size(0x3b, 13);
            this.uhBIroGOsg5.TabIndex = 1;
            this.uhBIroGOsg5.Text = "Username:";
            this.HfwIrpJiWfe.AutoSize = true;
            this.HfwIrpJiWfe.Location = new Point(0x16, 0x10);
            this.HfwIrpJiWfe.Name = "labelServer";
            this.HfwIrpJiWfe.Size = new Size(0x2b, 13);
            this.HfwIrpJiWfe.TabIndex = 0;
            this.HfwIrpJiWfe.Text = "Server:";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x218, 0xad);
            base.Controls.Add(this.BlYIucXrdRn);
            base.Name = "SkyDriveStorageClientForm";
            this.Text = "Save to SkyDrive";
            base.FormClosing += new FormClosingEventHandler(this.LKrIuQQ0g43);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.BlYIucXrdRn, 0);
            this.BlYIucXrdRn.ResumeLayout(false);
            this.vytIuJmLs0W.ResumeLayout(false);
            this.vytIuJmLs0W.PerformLayout();
            this.ui7IuzKA02G.ResumeLayout(false);
            this.ui7IuzKA02G.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private CloudProxySettings zsLIuPyh7yr()
        {
            CloudProxySettings settings = null;
            if (!string.IsNullOrEmpty(this.grlIrl6oIcK.Text))
            {
                int port = 0;
                if (!this.wdjIu0iarhN(this.JrvIrA43iY9.Text))
                {
                    Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Cloud,CloudStorage,PortError"));
                }
                else
                {
                    port = Convert.ToInt32(this.JrvIrA43iY9.Text);
                }
                settings = new CloudProxySettings(ProxyType.Http, this.grlIrl6oIcK.Text, port, this.FIdIrYjwfXN.Text, this.lFOIrkgO8xh.Text);
            }
            return settings;
        }
    }
}

