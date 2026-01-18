namespace FastReport.Cloud.StorageClient.Dropbox
{
    using FastReport;
    using FastReport.Cloud;
    using FastReport.Cloud.OAuth;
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

    public class DropboxStorageClientForm : BaseDialogForm
    {
        private IContainer YTA2EmN5qRK;
        private PageControl jMy2E0NkMej;
        private PageControlPage pBd2EP4gidi;
        private PageControlPage rwb2EHDpWGA;
        private ComboBox KcL2ExoYaPC;
        private Label M7p2Efry9iT;
        private Button QKD2EQ3Cejm;
        private Label oNJ2EdK88Y2;
        private Label h0f2E6wPJGI;
        private Label F6E2EBCuKli;
        private Label XJT2EyZ8LwK;
        private TextBox xRs2EunwdDr;
        private TextBox maS2ErcXV0E;
        private TextBox EJK2Ecj7veI;
        private TextBox MBO2EJNPgmy;
        private DropboxStorageClient sye2EzWufyJ;
        private List<ExportBase> gDY2UZ0pHa2;
        private Report Vyt2U2V2pOJ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DropboxStorageClientForm(AppInfo appInfo, Report report)
        {
            DropboxStorageConfig storageConfig = new DropboxStorageConfig("");
            this.sye2EzWufyJ = new DropboxStorageClient(appInfo, storageConfig);
            this.Vyt2U2V2pOJ = report;
            this.PaZ2Eb4NvOZ();
            this.Localize();
            this.ccn2EwbjUHK();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aAo2EaFeihx(object  , EventArgs  )
        {
            this.Cursor = Cursors.WaitCursor;
            if (!this.sye2EzWufyJ.IsUserAuthorized)
            {
                if (!string.IsNullOrEmpty(this.EJK2Ecj7veI.Text))
                {
                    int port = 0;
                    if (this.dW12Ehk0XnC(this.maS2ErcXV0E.Text))
                    {
                        port = Convert.ToInt32(this.maS2ErcXV0E.Text);
                    }
                    else
                    {
                        Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Cloud,Dropbox,PortError"));
                        this.maS2ErcXV0E.Focus();
                    }
                    this.sye2EzWufyJ.ProxySettings = new CloudProxySettings(ProxyType.Http, this.EJK2Ecj7veI.Text, port, this.xRs2EunwdDr.Text, this.MBO2EJNPgmy.Text);
                }
                new WebBrowserForm(this.sye2EzWufyJ.GetAuthorizationUrl()).ShowDialog();
                this.sye2EzWufyJ.IsUserAuthorized = true;
            }
            if ((this.sye2EzWufyJ.AccessToken == null) || (string.IsNullOrEmpty(this.sye2EzWufyJ.AccessToken.TokenKey) || string.IsNullOrEmpty(this.sye2EzWufyJ.AccessToken.TokenSecret)))
            {
                this.sye2EzWufyJ.GetAccessToken();
            }
            this.sye2EzWufyJ.SaveReport(this.Vyt2U2V2pOJ, this.gDY2UZ0pHa2[this.KcL2ExoYaPC.SelectedIndex]);
            base.DialogResult = DialogResult.OK;
            base.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ccn2EwbjUHK()
        {
            this.gDY2UZ0pHa2 = new List<ExportBase>();
            List<ObjectInfo> list = new List<ObjectInfo>();
            RegisteredObjects.Objects.EnumItems(list);
            this.KcL2ExoYaPC.Items.Add(Res.Get("Preview,SaveNative"));
            this.gDY2UZ0pHa2.Add(null);
            foreach (ObjectInfo info in list)
            {
                if ((info.Object != null) && info.Object.IsSubclassOf(typeof(ExportBase)))
                {
                    this.KcL2ExoYaPC.Items.Add(Res.TryGet(info.Text));
                    this.gDY2UZ0pHa2.Add(Activator.CreateInstance(info.Object) as ExportBase);
                }
            }
            this.KcL2ExoYaPC.SelectedIndex = 0;
            XmlItem item = Config.Root.FindItem("DropboxCloud").FindItem("StorageSettings");
            string prop = item.GetProp("ApplicationKey");
            string str2 = item.GetProp("ApplicationSecret");
            if (!string.IsNullOrEmpty(prop) && !string.IsNullOrEmpty(str2))
            {
                this.sye2EzWufyJ.AppInfo.Key = prop;
                this.sye2EzWufyJ.AppInfo.Secret = str2;
            }
            string str3 = item.GetProp("IsUserAuthorized");
            this.sye2EzWufyJ.IsUserAuthorized = !string.IsNullOrEmpty(str3) ? Convert.ToBoolean(str3) : false;
            string str4 = item.GetProp("AccessTokenKey");
            string str5 = item.GetProp("AccessTokenSecret");
            if (!string.IsNullOrEmpty(str4) && !string.IsNullOrEmpty(str5))
            {
                this.sye2EzWufyJ.AccessToken = new Token(str4, str5);
            }
            this.EJK2Ecj7veI.Text = item.GetProp("Server");
            this.maS2ErcXV0E.Text = item.GetProp("Port");
            this.xRs2EunwdDr.Text = item.GetProp("Username");
            this.MBO2EJNPgmy.Text = item.GetProp("Password");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.YTA2EmN5qRK != null))
            {
                this.YTA2EmN5qRK.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool dW12Ehk0XnC(string  )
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
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Cloud,Dropbox");
            this.Text = res.Get("");
            this.pBd2EP4gidi.Text = res.Get("File");
            this.rwb2EHDpWGA.Text = res.Get("Proxy");
            this.M7p2Efry9iT.Text = res.Get("FileType");
            this.QKD2EQ3Cejm.Text = res.Get("Settings");
            this.XJT2EyZ8LwK.Text = res.Get("Server");
            this.F6E2EBCuKli.Text = res.Get("Username");
            this.h0f2E6wPJGI.Text = res.Get("Password");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void o7f2EDXOLPy(object  , EventArgs  )
        {
            this.QKD2EQ3Cejm.Enabled = this.KcL2ExoYaPC.SelectedIndex != 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PaZ2Eb4NvOZ()
        {
            this.jMy2E0NkMej = new PageControl();
            this.pBd2EP4gidi = new PageControlPage();
            this.QKD2EQ3Cejm = new Button();
            this.KcL2ExoYaPC = new ComboBox();
            this.M7p2Efry9iT = new Label();
            this.rwb2EHDpWGA = new PageControlPage();
            this.MBO2EJNPgmy = new TextBox();
            this.xRs2EunwdDr = new TextBox();
            this.maS2ErcXV0E = new TextBox();
            this.EJK2Ecj7veI = new TextBox();
            this.oNJ2EdK88Y2 = new Label();
            this.h0f2E6wPJGI = new Label();
            this.F6E2EBCuKli = new Label();
            this.XJT2EyZ8LwK = new Label();
            this.jMy2E0NkMej.SuspendLayout();
            this.pBd2EP4gidi.SuspendLayout();
            this.rwb2EHDpWGA.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x170, 0x8a);
            base.btnOk.Click += new EventHandler(this.aAo2EaFeihx);
            base.btnCancel.Location = new Point(0x1c1, 0x8a);
            this.jMy2E0NkMej.Controls.Add(this.pBd2EP4gidi);
            this.jMy2E0NkMej.Controls.Add(this.rwb2EHDpWGA);
            this.jMy2E0NkMej.HighlightPageIndex = -1;
            this.jMy2E0NkMej.Location = new Point(12, 12);
            this.jMy2E0NkMej.Name = "pageControl1";
            this.jMy2E0NkMej.SelectorWidth = 100;
            this.jMy2E0NkMej.Size = new Size(0x200, 120);
            this.jMy2E0NkMej.TabIndex = 0x13;
            this.jMy2E0NkMej.Text = "pageControl1";
            this.pBd2EP4gidi.BackColor = SystemColors.Window;
            this.pBd2EP4gidi.Controls.Add(this.QKD2EQ3Cejm);
            this.pBd2EP4gidi.Controls.Add(this.KcL2ExoYaPC);
            this.pBd2EP4gidi.Controls.Add(this.M7p2Efry9iT);
            this.pBd2EP4gidi.Dock = DockStyle.Fill;
            this.pBd2EP4gidi.Location = new Point(100, 1);
            this.pBd2EP4gidi.Name = "pgFile";
            this.pBd2EP4gidi.Size = new Size(0x19b, 0x76);
            this.pBd2EP4gidi.TabIndex = 0;
            this.pBd2EP4gidi.Text = "File";
            this.QKD2EQ3Cejm.Enabled = false;
            this.QKD2EQ3Cejm.Location = new Point(0x139, 40);
            this.QKD2EQ3Cejm.Name = "buttonSettings";
            this.QKD2EQ3Cejm.Size = new Size(0x55, 0x17);
            this.QKD2EQ3Cejm.TabIndex = 2;
            this.QKD2EQ3Cejm.Text = "Settings...";
            this.QKD2EQ3Cejm.UseVisualStyleBackColor = true;
            this.QKD2EQ3Cejm.Click += new EventHandler(this.wRs2EqQgoAd);
            this.KcL2ExoYaPC.FormattingEnabled = true;
            this.KcL2ExoYaPC.Location = new Point(0xb2, 13);
            this.KcL2ExoYaPC.Name = "cbFileType";
            this.KcL2ExoYaPC.Size = new Size(220, 0x15);
            this.KcL2ExoYaPC.TabIndex = 1;
            this.KcL2ExoYaPC.SelectedIndexChanged += new EventHandler(this.o7f2EDXOLPy);
            this.M7p2Efry9iT.AutoSize = true;
            this.M7p2Efry9iT.Location = new Point(0x16, 0x10);
            this.M7p2Efry9iT.Name = "labelFileType";
            this.M7p2Efry9iT.Size = new Size(0x36, 13);
            this.M7p2Efry9iT.TabIndex = 0;
            this.M7p2Efry9iT.Text = "File Type:";
            this.rwb2EHDpWGA.BackColor = SystemColors.Window;
            this.rwb2EHDpWGA.Controls.Add(this.MBO2EJNPgmy);
            this.rwb2EHDpWGA.Controls.Add(this.xRs2EunwdDr);
            this.rwb2EHDpWGA.Controls.Add(this.maS2ErcXV0E);
            this.rwb2EHDpWGA.Controls.Add(this.EJK2Ecj7veI);
            this.rwb2EHDpWGA.Controls.Add(this.oNJ2EdK88Y2);
            this.rwb2EHDpWGA.Controls.Add(this.h0f2E6wPJGI);
            this.rwb2EHDpWGA.Controls.Add(this.F6E2EBCuKli);
            this.rwb2EHDpWGA.Controls.Add(this.XJT2EyZ8LwK);
            this.rwb2EHDpWGA.Dock = DockStyle.Fill;
            this.rwb2EHDpWGA.Location = new Point(100, 1);
            this.rwb2EHDpWGA.Name = "pgProxy";
            this.rwb2EHDpWGA.Size = new Size(0x19b, 0x76);
            this.rwb2EHDpWGA.TabIndex = 1;
            this.rwb2EHDpWGA.Text = "Proxy";
            this.MBO2EJNPgmy.Location = new Point(0x7e, 0x53);
            this.MBO2EJNPgmy.Name = "tbPassword";
            this.MBO2EJNPgmy.Size = new Size(200, 20);
            this.MBO2EJNPgmy.TabIndex = 7;
            this.MBO2EJNPgmy.UseSystemPasswordChar = true;
            this.xRs2EunwdDr.Location = new Point(0x7e, 0x39);
            this.xRs2EunwdDr.Name = "tbUsername";
            this.xRs2EunwdDr.Size = new Size(200, 20);
            this.xRs2EunwdDr.TabIndex = 6;
            this.maS2ErcXV0E.Location = new Point(0x15d, 13);
            this.maS2ErcXV0E.Name = "tbPort";
            this.maS2ErcXV0E.Size = new Size(50, 20);
            this.maS2ErcXV0E.TabIndex = 5;
            this.EJK2Ecj7veI.Location = new Point(0x7e, 13);
            this.EJK2Ecj7veI.Name = "tbServer";
            this.EJK2Ecj7veI.Size = new Size(200, 20);
            this.EJK2Ecj7veI.TabIndex = 4;
            this.oNJ2EdK88Y2.AutoSize = true;
            this.oNJ2EdK88Y2.Location = new Point(0x14c, 0x10);
            this.oNJ2EdK88Y2.Name = "labelColon";
            this.oNJ2EdK88Y2.Size = new Size(11, 13);
            this.oNJ2EdK88Y2.TabIndex = 3;
            this.oNJ2EdK88Y2.Text = ":";
            this.h0f2E6wPJGI.AutoSize = true;
            this.h0f2E6wPJGI.Location = new Point(0x16, 0x56);
            this.h0f2E6wPJGI.Name = "labelPassword";
            this.h0f2E6wPJGI.Size = new Size(0x39, 13);
            this.h0f2E6wPJGI.TabIndex = 2;
            this.h0f2E6wPJGI.Text = "Password:";
            this.F6E2EBCuKli.AutoSize = true;
            this.F6E2EBCuKli.Location = new Point(0x16, 60);
            this.F6E2EBCuKli.Name = "labelUsername";
            this.F6E2EBCuKli.Size = new Size(0x3b, 13);
            this.F6E2EBCuKli.TabIndex = 1;
            this.F6E2EBCuKli.Text = "Username:";
            this.XJT2EyZ8LwK.AutoSize = true;
            this.XJT2EyZ8LwK.Location = new Point(0x16, 0x10);
            this.XJT2EyZ8LwK.Name = "labelServer";
            this.XJT2EyZ8LwK.Size = new Size(0x2b, 13);
            this.XJT2EyZ8LwK.TabIndex = 0;
            this.XJT2EyZ8LwK.Text = "Server:";
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x218, 0xad);
            base.Controls.Add(this.jMy2E0NkMej);
            base.Name = "DropboxStorageClientForm";
            this.Text = "Save to Dropbox";
            base.FormClosing += new FormClosingEventHandler(this.Q062EKvYY4I);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.jMy2E0NkMej, 0);
            this.jMy2E0NkMej.ResumeLayout(false);
            this.pBd2EP4gidi.ResumeLayout(false);
            this.pBd2EP4gidi.PerformLayout();
            this.rwb2EHDpWGA.ResumeLayout(false);
            this.rwb2EHDpWGA.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Q062EKvYY4I(object  , FormClosingEventArgs  )
        {
            if ((base.DialogResult == DialogResult.OK) && !this.VbN2EFnJuA9())
            {
                 .Cancel = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool VbN2EFnJuA9()
        {
            if (!string.IsNullOrEmpty(this.maS2ErcXV0E.Text) && !this.dW12Ehk0XnC(this.maS2ErcXV0E.Text))
            {
                Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Cloud,Dropbox,PortError"));
                this.maS2ErcXV0E.Focus();
                return false;
            }
            XmlItem item = Config.Root.FindItem("DropboxCloud").FindItem("StorageSettings");
            item.SetProp("ApplicationKey", this.sye2EzWufyJ.AppInfo.Key);
            item.SetProp("ApplicationSecret", this.sye2EzWufyJ.AppInfo.Secret);
            item.SetProp("IsUserAuthorized", this.sye2EzWufyJ.IsUserAuthorized.ToString());
            item.SetProp("AccessTokenKey", this.sye2EzWufyJ.AccessToken.TokenKey);
            item.SetProp("AccessTokenSecret", this.sye2EzWufyJ.AccessToken.TokenSecret);
            item.SetProp("Server", this.EJK2Ecj7veI.Text);
            item.SetProp("Port", this.maS2ErcXV0E.Text);
            item.SetProp("Username", this.xRs2EunwdDr.Text);
            item.SetProp("Password", this.MBO2EJNPgmy.Text);
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wRs2EqQgoAd(object  , EventArgs  )
        {
            ExportBase base2 = this.gDY2UZ0pHa2[this.KcL2ExoYaPC.SelectedIndex];
            base2.SetReport(this.Vyt2U2V2pOJ);
            base2.ShowDialog();
        }
    }
}

