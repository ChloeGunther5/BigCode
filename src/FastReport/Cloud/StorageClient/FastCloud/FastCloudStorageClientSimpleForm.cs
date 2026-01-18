namespace FastReport.Cloud.StorageClient.FastCloud
{
    using FastReport;
    using FastReport.Cloud;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class FastCloudStorageClientSimpleForm : BaseDialogForm
    {
        private Report dfi215ZYFZU;
        private FastCloudStorageClient f3L21nlqtbJ;
        private IContainer Ddt21XJ7HsC;
        private Label hyb21M49aeC;
        private Label BAq21iMPiN3;
        private Label d2l21SdYgsa;
        private Label J9e217neQkK;
        private GroupBox LeY214SqDSv;
        private TextBox wJX211NeBm6;
        private TextBox CGT21Oss38w;
        private TextBox IA321vx1sl6;
        private TextBox tgE21Nb2XNf;
        private GroupBox j0c21LLLyL0;
        private Label FI421TuFo2Y;
        private Label Ixu21ssYree;
        private TextBox y2021tQMWWZ;
        private TextBox LWp21R38Axq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FastCloudStorageClientSimpleForm()
        {
            this.dfi215ZYFZU = new Report();
            this.JKk2181hFWq();
            this.Localize();
            this.DLm21A3IhIr();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public FastCloudStorageClientSimpleForm(Report report)
        {
            this.dfi215ZYFZU = report;
            this.JKk2181hFWq();
            this.Localize();
            this.DLm21A3IhIr();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool BYX21lLRkGe()
        {
            XmlItem item = Config.Root.FindItem("FastCloud").FindItem("StorageSettings");
            item.SetProp("Email", this.LWp21R38Axq.Text);
            item.SetProp("UserPassword", this.y2021tQMWWZ.Text);
            item.SetProp("Server", this.tgE21Nb2XNf.Text);
            item.SetProp("Port", this.wJX211NeBm6.Text);
            item.SetProp("Username", this.IA321vx1sl6.Text);
            item.SetProp("Password", this.CGT21Oss38w.Text);
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.Ddt21XJ7HsC != null))
            {
                this.Ddt21XJ7HsC.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DLm21A3IhIr()
        {
            this.f3L21nlqtbJ ??= new FastCloudStorageClient();
            XmlItem item = Config.Root.FindItem("FastCloud").FindItem("StorageSettings");
            this.LWp21R38Axq.Text = item.GetProp("Email");
            this.y2021tQMWWZ.Text = item.GetProp("UserPassword");
            this.tgE21Nb2XNf.Text = item.GetProp("Server");
            this.wJX211NeBm6.Text = item.GetProp("Port");
            this.IA321vx1sl6.Text = item.GetProp("Username");
            this.CGT21Oss38w.Text = item.GetProp("Password");
            if (!string.IsNullOrEmpty(this.f3L21nlqtbJ.AccessToken))
            {
                this.f3L21nlqtbJ.IsUserAuthorized = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool dTM21pNMawA(string  )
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
        private void JKk2181hFWq()
        {
            this.hyb21M49aeC = new Label();
            this.BAq21iMPiN3 = new Label();
            this.d2l21SdYgsa = new Label();
            this.J9e217neQkK = new Label();
            this.LeY214SqDSv = new GroupBox();
            this.wJX211NeBm6 = new TextBox();
            this.CGT21Oss38w = new TextBox();
            this.IA321vx1sl6 = new TextBox();
            this.tgE21Nb2XNf = new TextBox();
            this.j0c21LLLyL0 = new GroupBox();
            this.FI421TuFo2Y = new Label();
            this.Ixu21ssYree = new Label();
            this.y2021tQMWWZ = new TextBox();
            this.LWp21R38Axq = new TextBox();
            this.LeY214SqDSv.SuspendLayout();
            this.j0c21LLLyL0.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x146, 0xf1);
            base.btnOk.Click += new EventHandler(this.R8921kUNaEE);
            base.btnCancel.Location = new Point(0x197, 0xf1);
            this.hyb21M49aeC.AutoSize = true;
            this.hyb21M49aeC.Location = new Point(0x16, 0x19);
            this.hyb21M49aeC.Name = "labelServer";
            this.hyb21M49aeC.Size = new Size(0x2b, 13);
            this.hyb21M49aeC.TabIndex = 1;
            this.hyb21M49aeC.Text = "Server:";
            this.BAq21iMPiN3.AutoSize = true;
            this.BAq21iMPiN3.Location = new Point(0x16, 60);
            this.BAq21iMPiN3.Name = "labelUsername";
            this.BAq21iMPiN3.Size = new Size(0x3b, 13);
            this.BAq21iMPiN3.TabIndex = 2;
            this.BAq21iMPiN3.Text = "Username:";
            this.d2l21SdYgsa.AutoSize = true;
            this.d2l21SdYgsa.Location = new Point(0x185, 0x19);
            this.d2l21SdYgsa.Name = "labelColon";
            this.d2l21SdYgsa.Size = new Size(11, 13);
            this.d2l21SdYgsa.TabIndex = 3;
            this.d2l21SdYgsa.Text = ":";
            this.J9e217neQkK.AutoSize = true;
            this.J9e217neQkK.Location = new Point(0x16, 0x56);
            this.J9e217neQkK.Name = "labelPassword";
            this.J9e217neQkK.Size = new Size(0x39, 13);
            this.J9e217neQkK.TabIndex = 4;
            this.J9e217neQkK.Text = "Password:";
            this.LeY214SqDSv.Controls.Add(this.wJX211NeBm6);
            this.LeY214SqDSv.Controls.Add(this.CGT21Oss38w);
            this.LeY214SqDSv.Controls.Add(this.IA321vx1sl6);
            this.LeY214SqDSv.Controls.Add(this.tgE21Nb2XNf);
            this.LeY214SqDSv.Controls.Add(this.hyb21M49aeC);
            this.LeY214SqDSv.Controls.Add(this.BAq21iMPiN3);
            this.LeY214SqDSv.Controls.Add(this.J9e217neQkK);
            this.LeY214SqDSv.Controls.Add(this.d2l21SdYgsa);
            this.LeY214SqDSv.Location = new Point(12, 0x70);
            this.LeY214SqDSv.Name = "groupBox1";
            this.LeY214SqDSv.Size = new Size(470, 120);
            this.LeY214SqDSv.TabIndex = 5;
            this.LeY214SqDSv.TabStop = false;
            this.LeY214SqDSv.Text = "Proxy settings";
            this.wJX211NeBm6.Location = new Point(0x196, 0x16);
            this.wJX211NeBm6.Name = "tbPort";
            this.wJX211NeBm6.Size = new Size(50, 20);
            this.wJX211NeBm6.TabIndex = 8;
            this.CGT21Oss38w.Location = new Point(0x67, 0x53);
            this.CGT21Oss38w.Name = "tbPassword";
            this.CGT21Oss38w.Size = new Size(280, 20);
            this.CGT21Oss38w.TabIndex = 7;
            this.CGT21Oss38w.UseSystemPasswordChar = true;
            this.IA321vx1sl6.Location = new Point(0x67, 0x39);
            this.IA321vx1sl6.Name = "tbUsername";
            this.IA321vx1sl6.Size = new Size(280, 20);
            this.IA321vx1sl6.TabIndex = 6;
            this.tgE21Nb2XNf.Location = new Point(0x67, 0x16);
            this.tgE21Nb2XNf.Name = "tbServer";
            this.tgE21Nb2XNf.Size = new Size(280, 20);
            this.tgE21Nb2XNf.TabIndex = 5;
            this.j0c21LLLyL0.Controls.Add(this.FI421TuFo2Y);
            this.j0c21LLLyL0.Controls.Add(this.Ixu21ssYree);
            this.j0c21LLLyL0.Controls.Add(this.y2021tQMWWZ);
            this.j0c21LLLyL0.Controls.Add(this.LWp21R38Axq);
            this.j0c21LLLyL0.Location = new Point(12, 0x11);
            this.j0c21LLLyL0.Name = "gbUserDetails";
            this.j0c21LLLyL0.Size = new Size(470, 0x54);
            this.j0c21LLLyL0.TabIndex = 6;
            this.j0c21LLLyL0.TabStop = false;
            this.j0c21LLLyL0.Text = "User details";
            this.FI421TuFo2Y.AutoSize = true;
            this.FI421TuFo2Y.Location = new Point(0x16, 0x33);
            this.FI421TuFo2Y.Name = "labelUserPassword";
            this.FI421TuFo2Y.Size = new Size(0x39, 13);
            this.FI421TuFo2Y.TabIndex = 3;
            this.FI421TuFo2Y.Text = "Password:";
            this.Ixu21ssYree.AutoSize = true;
            this.Ixu21ssYree.Location = new Point(0x16, 0x19);
            this.Ixu21ssYree.Name = "labelEmail";
            this.Ixu21ssYree.Size = new Size(0x23, 13);
            this.Ixu21ssYree.TabIndex = 2;
            this.Ixu21ssYree.Text = "Email:";
            this.y2021tQMWWZ.Location = new Point(0x67, 0x30);
            this.y2021tQMWWZ.Name = "tbUserPassword";
            this.y2021tQMWWZ.Size = new Size(280, 20);
            this.y2021tQMWWZ.TabIndex = 1;
            this.y2021tQMWWZ.UseSystemPasswordChar = true;
            this.LWp21R38Axq.Location = new Point(0x67, 0x16);
            this.LWp21R38Axq.Name = "tbEmail";
            this.LWp21R38Axq.Size = new Size(280, 20);
            this.LWp21R38Axq.TabIndex = 0;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1ee, 0x114);
            base.Controls.Add(this.j0c21LLLyL0);
            base.Controls.Add(this.LeY214SqDSv);
            base.Name = "FastCloudStorageClientSimpleForm";
            this.Text = "Save to Cloud";
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.LeY214SqDSv, 0);
            base.Controls.SetChildIndex(this.j0c21LLLyL0, 0);
            this.LeY214SqDSv.ResumeLayout(false);
            this.LeY214SqDSv.PerformLayout();
            this.j0c21LLLyL0.ResumeLayout(false);
            this.j0c21LLLyL0.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Cloud,FastCloud");
            this.Text = res.Get("");
            this.j0c21LLLyL0.Text = res.Get("UserDetails");
            this.Ixu21ssYree.Text = res.Get("Email");
            this.FI421TuFo2Y.Text = res.Get("UserPassword");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void R8921kUNaEE(object  , EventArgs  )
        {
            this.Cursor = Cursors.WaitCursor;
            this.f3L21nlqtbJ.ProxySettings = this.WQ921YL2bu4();
            this.f3L21nlqtbJ.GetAccessToken(this.LWp21R38Axq.Text, this.y2021tQMWWZ.Text);
            this.f3L21nlqtbJ.SaveReport(this.dfi215ZYFZU, null);
            base.DialogResult = DialogResult.OK;
            this.BYX21lLRkGe();
            base.Close();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private CloudProxySettings WQ921YL2bu4()
        {
            CloudProxySettings settings = null;
            if (!string.IsNullOrEmpty(this.tgE21Nb2XNf.Text))
            {
                int port = 0;
                if (!this.dTM21pNMawA(this.wJX211NeBm6.Text))
                {
                    Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Cloud,CloudStorage,PortError"));
                }
                else
                {
                    port = Convert.ToInt32(this.wJX211NeBm6.Text);
                }
                settings = new CloudProxySettings(ProxyType.Http, this.tgE21Nb2XNf.Text, port, this.IA321vx1sl6.Text, this.CGT21Oss38w.Text);
            }
            return settings;
        }
    }
}

