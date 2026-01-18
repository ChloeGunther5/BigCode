namespace KxGwXgaOGOZk33rCU18
{
    using FastReport.Controls;
    using FastReport.Export;
    using FastReport.Export.Email;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Text.RegularExpressions;
    using System.Windows.Forms;

    internal class RfFhYgatmTRjXienEHQ : BaseDialogForm
    {
        private IContainer u2TIpil1LdP;
        private PageControlPage eXQIpS8EHYM;
        private PageControlPage O6mIp7DfHcd;
        private ComboBox BkgIp4HXMfZ;
        private Label qgcIp1tE5pu;
        private ComboBox MyLIpOCsaEK;
        private Label x11Ipv844gn;
        private PageControl QCDIpN6FL34;
        private Button HW9IpLQETP4;
        private ComboBox vgtIpTGdoth;
        private Label Dg8IpsVN2TP;
        private TextBox pCtIptu6cbp;
        private Label ksUIpRhaILb;
        private TextBox tb1IpCd6GN7;
        private Label M0iIpjPMK6q;
        private TextBox vM7IpEY4GLr;
        private Label lffIpUQLecI;
        private TextBox nuxIp9LNRNR;
        private Label z5EIpGRqQJo;
        private TextBox J9rIp3KIsel;
        private Label wdAIpWNMVU3;
        private Label Oh9IpeAoKjP;
        private NumericUpDown nWNIpbiNOae;
        private LabelLine YN5IpwjHQr0;
        private TextBox BhuIphMVQZg;
        private TextBox A6WIpFQJsyI;
        private Label IAKIpDTtmsJ;
        private Label LexIpqPU2lU;
        private Label vqFIpKEXmGC;
        private Label B16IpauEKvE;
        private Label oryIpm9Kxud;
        private CheckBox c75Ip0o5hfV;
        private Label JpKIpP1RVUA;
        private TextBox D2tIpHML5MD;
        private EmailExport d3AIpx0KrNH;
        private List<ExportBase> X2xIpfiMKn5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RfFhYgatmTRjXienEHQ(EmailExport  )
        {
            this.d3AIpx0KrNH =  ;
            this.xHWIpAiJCXu();
            this.Localize();
            this.vyTIpnq1HFa();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool CiVIplIi53a(string  ) => 
            Regex.IsMatch( , "^(?(\")(\".+?\"@)|(([0-9a-zA-Z]((\\.(?!\\.))|[-!#\\$%&'\\*\\+/=\\?\\^`\\{\\}\\|~\\w])*)(?<=[0-9a-zA-Z])@))(?(\\[)(\\[(\\d{1,3}\\.){3}\\d{1,3}\\])|(([0-9a-zA-Z][-\\w]*[0-9a-zA-Z]\\.)+[a-zA-Z]{2,6}))$");

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.u2TIpil1LdP != null))
            {
                this.u2TIpil1LdP.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jcOIpM3tSPN(object  , FormClosingEventArgs  )
        {
            if ((base.DialogResult == DialogResult.OK) && !this.mpYIpX617n9())
            {
                 .Cancel = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Export,Email");
            this.Text = res.Get("");
            this.O6mIp7DfHcd.Text = res.Get("Email");
            this.x11Ipv844gn.Text = res.Get("Address");
            this.JpKIpP1RVUA.Text = res.Get("CC");
            this.qgcIp1tE5pu.Text = res.Get("Subject");
            this.ksUIpRhaILb.Text = res.Get("Message");
            this.Dg8IpsVN2TP.Text = res.Get("Attachment");
            this.HW9IpLQETP4.Text = res.Get("Settings");
            this.eXQIpS8EHYM.Text = res.Get("Account");
            this.lffIpUQLecI.Text = res.Get("Address");
            this.M0iIpjPMK6q.Text = res.Get("Name");
            this.z5EIpGRqQJo.Text = res.Get("Template");
            this.Oh9IpeAoKjP.Text = res.Get("Host");
            this.wdAIpWNMVU3.Text = res.Get("Port");
            this.LexIpqPU2lU.Text = res.Get("UserName");
            this.IAKIpDTtmsJ.Text = res.Get("Password");
            this.c75Ip0o5hfV.Text = res.Get("EnableSSL");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool mpYIpX617n9()
        {
            if (!this.CiVIplIi53a(this.vM7IpEY4GLr.Text))
            {
                this.QCDIpN6FL34.ActivePageIndex = 1;
                Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Export,Email,AddressError"));
                this.vM7IpEY4GLr.Focus();
                return false;
            }
            if (string.IsNullOrEmpty(this.J9rIp3KIsel.Text))
            {
                this.QCDIpN6FL34.ActivePageIndex = 1;
                Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Export,Email,HostError"));
                this.J9rIp3KIsel.Focus();
                return false;
            }
            if (!this.CiVIplIi53a(this.MyLIpOCsaEK.Text))
            {
                this.QCDIpN6FL34.ActivePageIndex = 0;
                Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Export,Email,AddressError"));
                this.MyLIpOCsaEK.Focus();
                return false;
            }
            XmlItem item = Config.Root.FindItem("EmailExport").FindItem("AccountSettings");
            this.d3AIpx0KrNH.Account.Address = this.vM7IpEY4GLr.Text;
            this.d3AIpx0KrNH.Account.Name = this.tb1IpCd6GN7.Text;
            this.d3AIpx0KrNH.Account.MessageTemplate = this.nuxIp9LNRNR.Text;
            this.d3AIpx0KrNH.Account.Host = this.J9rIp3KIsel.Text;
            this.d3AIpx0KrNH.Account.Port = (int) this.nWNIpbiNOae.Value;
            this.d3AIpx0KrNH.Account.UserName = this.A6WIpFQJsyI.Text;
            this.d3AIpx0KrNH.Account.Password = this.BhuIphMVQZg.Text;
            this.d3AIpx0KrNH.Account.EnableSSL = this.c75Ip0o5hfV.Checked;
            item.SetProp("Address", this.d3AIpx0KrNH.Account.Address);
            item.SetProp("Name", this.d3AIpx0KrNH.Account.Name);
            item.SetProp("Template", this.d3AIpx0KrNH.Account.MessageTemplate);
            item.SetProp("Host", this.d3AIpx0KrNH.Account.Host);
            item.SetProp("Port", this.d3AIpx0KrNH.Account.Port.ToString());
            item.SetProp("UserName", this.d3AIpx0KrNH.Account.UserName);
            item.SetProp("Password", this.d3AIpx0KrNH.Account.Password);
            item.SetProp("EnableSSL", this.d3AIpx0KrNH.Account.EnableSSL ? "1" : "0");
            this.d3AIpx0KrNH.Address = this.MyLIpOCsaEK.Text.Trim();
            this.d3AIpx0KrNH.CC = (this.D2tIpHML5MD.Text.Trim() == "") ? null : this.D2tIpHML5MD.Text.Trim().Split(new char[] { ';' });
            this.d3AIpx0KrNH.Subject = this.BkgIp4HXMfZ.Text;
            this.d3AIpx0KrNH.MessageBody = this.pCtIptu6cbp.Text;
            this.d3AIpx0KrNH.Export = this.X2xIpfiMKn5[this.vgtIpTGdoth.SelectedIndex];
            string str = "\r" + this.MyLIpOCsaEK.Text + "\r";
            foreach (object obj2 in this.MyLIpOCsaEK.Items)
            {
                string str2 = obj2.ToString();
                if (!str.Contains("\r" + str2 + "\r"))
                {
                    str = str + str2 + "\r";
                }
            }
            str = str.Substring(1, str.Length - 2);
            item.SetProp("RecentAddresses", str);
            string str3 = "\r" + this.BkgIp4HXMfZ.Text + "\r";
            foreach (object obj3 in this.BkgIp4HXMfZ.Items)
            {
                string str4 = obj3.ToString();
                if (!str3.Contains("\r" + str4 + "\r"))
                {
                    str3 = str3 + str4 + "\r";
                }
            }
            str3 = str3.Substring(1, str3.Length - 2);
            item.SetProp("RecentSubjects", str3);
            item.SetProp("RecentExport", this.vgtIpTGdoth.SelectedIndex.ToString());
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void s4VIp8myJ7y(object  , EventArgs  )
        {
            this.HW9IpLQETP4.Enabled = this.vgtIpTGdoth.SelectedIndex > 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vyTIpnq1HFa()
        {
            XmlItem item = Config.Root.FindItem("EmailExport").FindItem("AccountSettings");
            if (string.IsNullOrEmpty(this.d3AIpx0KrNH.Account.Address))
            {
                this.d3AIpx0KrNH.Account.Address = item.GetProp("Address");
                this.d3AIpx0KrNH.Account.Name = item.GetProp("Name");
                this.d3AIpx0KrNH.Account.MessageTemplate = item.GetProp("Template");
                this.d3AIpx0KrNH.Account.Host = item.GetProp("Host");
                string s = item.GetProp("Port");
                if (s != "")
                {
                    this.d3AIpx0KrNH.Account.Port = int.Parse(s);
                }
                this.d3AIpx0KrNH.Account.UserName = item.GetProp("UserName");
                this.d3AIpx0KrNH.Account.Password = item.GetProp("Password");
                this.d3AIpx0KrNH.Account.EnableSSL = item.GetProp("EnableSSL") == "1";
            }
            this.vM7IpEY4GLr.Text = this.d3AIpx0KrNH.Account.Address;
            this.tb1IpCd6GN7.Text = this.d3AIpx0KrNH.Account.Name;
            this.nuxIp9LNRNR.Text = this.d3AIpx0KrNH.Account.MessageTemplate;
            this.J9rIp3KIsel.Text = this.d3AIpx0KrNH.Account.Host;
            this.nWNIpbiNOae.Value = this.d3AIpx0KrNH.Account.Port;
            this.A6WIpFQJsyI.Text = this.d3AIpx0KrNH.Account.UserName;
            this.BhuIphMVQZg.Text = this.d3AIpx0KrNH.Account.Password;
            this.c75Ip0o5hfV.Checked = this.d3AIpx0KrNH.Account.EnableSSL;
            string[] items = item.GetProp("RecentAddresses").Split(new char[] { '\r' });
            this.MyLIpOCsaEK.Items.AddRange(items);
            if (!string.IsNullOrEmpty(this.d3AIpx0KrNH.Address))
            {
                this.MyLIpOCsaEK.Text = this.d3AIpx0KrNH.Address;
            }
            else if (this.MyLIpOCsaEK.Items.Count > 0)
            {
                this.MyLIpOCsaEK.SelectedIndex = 0;
            }
            string[] cC = this.d3AIpx0KrNH.CC;
            if (cC != null)
            {
                for (int i = 0; i < cC.Length; i++)
                {
                    this.D2tIpHML5MD.Text = this.D2tIpHML5MD.Text + cC[i] + ((i < (cC.Length - 1)) ? ";" : "");
                }
            }
            string[] strArray3 = item.GetProp("RecentSubjects").Split(new char[] { '\r' });
            this.BkgIp4HXMfZ.Items.AddRange(strArray3);
            if (!string.IsNullOrEmpty(this.d3AIpx0KrNH.Subject))
            {
                this.BkgIp4HXMfZ.Text = this.d3AIpx0KrNH.Subject;
            }
            else if (this.BkgIp4HXMfZ.Items.Count > 0)
            {
                this.BkgIp4HXMfZ.SelectedIndex = 0;
            }
            this.pCtIptu6cbp.Text = string.IsNullOrEmpty(this.d3AIpx0KrNH.MessageBody) ? this.nuxIp9LNRNR.Text : this.d3AIpx0KrNH.MessageBody;
            this.X2xIpfiMKn5 = new List<ExportBase>();
            List<ObjectInfo> list = new List<ObjectInfo>();
            RegisteredObjects.Objects.EnumItems(list);
            int num2 = 0;
            this.vgtIpTGdoth.Items.Add(Res.Get("Preview,SaveNative"));
            this.X2xIpfiMKn5.Add(null);
            foreach (ObjectInfo info in list)
            {
                if ((info.Object != null) && info.Object.IsSubclassOf(typeof(ExportBase)))
                {
                    this.vgtIpTGdoth.Items.Add(Res.TryGet(info.Text));
                    this.X2xIpfiMKn5.Add(Activator.CreateInstance(info.Object) as ExportBase);
                    if ((this.d3AIpx0KrNH.Export != null) && (this.d3AIpx0KrNH.Export.GetType() == info.Object))
                    {
                        num2 = this.X2xIpfiMKn5.Count - 1;
                    }
                }
            }
            string prop = item.GetProp("RecentExport");
            if (num2 != 0)
            {
                this.vgtIpTGdoth.SelectedIndex = num2;
            }
            else if (prop != "")
            {
                this.vgtIpTGdoth.SelectedIndex = int.Parse(prop);
            }
            else
            {
                this.vgtIpTGdoth.SelectedIndex = 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Ww5IpklfXqR(object  , EventArgs  )
        {
            if (!string.IsNullOrEmpty(this.vM7IpEY4GLr.Text) && !string.IsNullOrEmpty(this.J9rIp3KIsel.Text))
            {
                this.MyLIpOCsaEK.Focus();
                if (!this.d3AIpx0KrNH.Account.AllowUI)
                {
                    this.QCDIpN6FL34.Width -= this.QCDIpN6FL34.SelectorWidth;
                    base.Width -= this.QCDIpN6FL34.SelectorWidth;
                    this.QCDIpN6FL34.SelectorWidth = 0;
                }
            }
            else
            {
                this.QCDIpN6FL34.ActivePageIndex = 1;
                if (string.IsNullOrEmpty(this.vM7IpEY4GLr.Text))
                {
                    this.vM7IpEY4GLr.Focus();
                }
                else
                {
                    this.J9rIp3KIsel.Focus();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xHWIpAiJCXu()
        {
            this.QCDIpN6FL34 = new PageControl();
            this.O6mIp7DfHcd = new PageControlPage();
            this.HW9IpLQETP4 = new Button();
            this.vgtIpTGdoth = new ComboBox();
            this.Dg8IpsVN2TP = new Label();
            this.pCtIptu6cbp = new TextBox();
            this.ksUIpRhaILb = new Label();
            this.BkgIp4HXMfZ = new ComboBox();
            this.qgcIp1tE5pu = new Label();
            this.MyLIpOCsaEK = new ComboBox();
            this.vqFIpKEXmGC = new Label();
            this.x11Ipv844gn = new Label();
            this.eXQIpS8EHYM = new PageControlPage();
            this.c75Ip0o5hfV = new CheckBox();
            this.BhuIphMVQZg = new TextBox();
            this.A6WIpFQJsyI = new TextBox();
            this.nWNIpbiNOae = new NumericUpDown();
            this.J9rIp3KIsel = new TextBox();
            this.nuxIp9LNRNR = new TextBox();
            this.tb1IpCd6GN7 = new TextBox();
            this.vM7IpEY4GLr = new TextBox();
            this.B16IpauEKvE = new Label();
            this.oryIpm9Kxud = new Label();
            this.IAKIpDTtmsJ = new Label();
            this.LexIpqPU2lU = new Label();
            this.YN5IpwjHQr0 = new LabelLine();
            this.wdAIpWNMVU3 = new Label();
            this.Oh9IpeAoKjP = new Label();
            this.z5EIpGRqQJo = new Label();
            this.M0iIpjPMK6q = new Label();
            this.lffIpUQLecI = new Label();
            this.JpKIpP1RVUA = new Label();
            this.D2tIpHML5MD = new TextBox();
            this.QCDIpN6FL34.SuspendLayout();
            this.O6mIp7DfHcd.SuspendLayout();
            this.eXQIpS8EHYM.SuspendLayout();
            this.nWNIpbiNOae.BeginInit();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            base.btnOk.Location = new Point(0x170, 0x13c);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            base.btnCancel.Location = new Point(0x1c0, 0x13c);
            this.QCDIpN6FL34.Controls.Add(this.O6mIp7DfHcd);
            this.QCDIpN6FL34.Controls.Add(this.eXQIpS8EHYM);
            this.QCDIpN6FL34.HighlightPageIndex = -1;
            this.QCDIpN6FL34.Location = new Point(12, 12);
            this.QCDIpN6FL34.Name = "pageControl1";
            this.QCDIpN6FL34.SelectorWidth = 100;
            this.QCDIpN6FL34.Size = new Size(0x200, 0x120);
            this.QCDIpN6FL34.TabIndex = 1;
            this.QCDIpN6FL34.Text = "pageControl1";
            this.O6mIp7DfHcd.BackColor = SystemColors.Window;
            this.O6mIp7DfHcd.Controls.Add(this.D2tIpHML5MD);
            this.O6mIp7DfHcd.Controls.Add(this.JpKIpP1RVUA);
            this.O6mIp7DfHcd.Controls.Add(this.HW9IpLQETP4);
            this.O6mIp7DfHcd.Controls.Add(this.vgtIpTGdoth);
            this.O6mIp7DfHcd.Controls.Add(this.Dg8IpsVN2TP);
            this.O6mIp7DfHcd.Controls.Add(this.pCtIptu6cbp);
            this.O6mIp7DfHcd.Controls.Add(this.ksUIpRhaILb);
            this.O6mIp7DfHcd.Controls.Add(this.BkgIp4HXMfZ);
            this.O6mIp7DfHcd.Controls.Add(this.qgcIp1tE5pu);
            this.O6mIp7DfHcd.Controls.Add(this.MyLIpOCsaEK);
            this.O6mIp7DfHcd.Controls.Add(this.vqFIpKEXmGC);
            this.O6mIp7DfHcd.Controls.Add(this.x11Ipv844gn);
            this.O6mIp7DfHcd.Dock = DockStyle.Fill;
            this.O6mIp7DfHcd.Location = new Point(100, 1);
            this.O6mIp7DfHcd.Name = "pgEmail";
            this.O6mIp7DfHcd.Size = new Size(0x19b, 0x11e);
            this.O6mIp7DfHcd.TabIndex = 0;
            this.O6mIp7DfHcd.Text = "Email";
            this.HW9IpLQETP4.Location = new Point(0x130, 0xf8);
            this.HW9IpLQETP4.Name = "btnSettings";
            this.HW9IpLQETP4.Size = new Size(0x5c, 0x17);
            this.HW9IpLQETP4.TabIndex = 4;
            this.HW9IpLQETP4.Text = "Settings...";
            this.HW9IpLQETP4.UseVisualStyleBackColor = true;
            this.HW9IpLQETP4.Click += new EventHandler(this.yqfIp5hS6y8);
            this.vgtIpTGdoth.DropDownStyle = ComboBoxStyle.DropDownList;
            this.vgtIpTGdoth.FormattingEnabled = true;
            this.vgtIpTGdoth.Location = new Point(0x6c, 0xf8);
            this.vgtIpTGdoth.Name = "cbxAttachment";
            this.vgtIpTGdoth.Size = new Size(0xbc, 0x15);
            this.vgtIpTGdoth.TabIndex = 3;
            this.vgtIpTGdoth.SelectedIndexChanged += new EventHandler(this.s4VIp8myJ7y);
            this.Dg8IpsVN2TP.AutoSize = true;
            this.Dg8IpsVN2TP.Location = new Point(0x10, 0xfc);
            this.Dg8IpsVN2TP.Name = "lblAttachment";
            this.Dg8IpsVN2TP.Size = new Size(0x43, 13);
            this.Dg8IpsVN2TP.TabIndex = 4;
            this.Dg8IpsVN2TP.Text = "Attachment:";
            this.pCtIptu6cbp.AcceptsReturn = true;
            this.pCtIptu6cbp.Location = new Point(0x6c, 100);
            this.pCtIptu6cbp.Multiline = true;
            this.pCtIptu6cbp.Name = "tbMessage";
            this.pCtIptu6cbp.ScrollBars = ScrollBars.Both;
            this.pCtIptu6cbp.Size = new Size(0x120, 140);
            this.pCtIptu6cbp.TabIndex = 2;
            this.ksUIpRhaILb.AutoSize = true;
            this.ksUIpRhaILb.Location = new Point(0x10, 0x68);
            this.ksUIpRhaILb.Name = "lblMessage";
            this.ksUIpRhaILb.Size = new Size(0x35, 13);
            this.ksUIpRhaILb.TabIndex = 2;
            this.ksUIpRhaILb.Text = "Message:";
            this.BkgIp4HXMfZ.FormattingEnabled = true;
            this.BkgIp4HXMfZ.Location = new Point(0x6c, 0x48);
            this.BkgIp4HXMfZ.Name = "cbxSubject";
            this.BkgIp4HXMfZ.Size = new Size(0x120, 0x15);
            this.BkgIp4HXMfZ.TabIndex = 1;
            this.qgcIp1tE5pu.AutoSize = true;
            this.qgcIp1tE5pu.Location = new Point(0x10, 0x4c);
            this.qgcIp1tE5pu.Name = "lblSubject";
            this.qgcIp1tE5pu.Size = new Size(0x2f, 13);
            this.qgcIp1tE5pu.TabIndex = 0;
            this.qgcIp1tE5pu.Text = "Subject:";
            this.MyLIpOCsaEK.FormattingEnabled = true;
            this.MyLIpOCsaEK.Location = new Point(0x6c, 0x10);
            this.MyLIpOCsaEK.Name = "cbxAddressTo";
            this.MyLIpOCsaEK.Size = new Size(0x120, 0x15);
            this.MyLIpOCsaEK.TabIndex = 0;
            this.vqFIpKEXmGC.AutoSize = true;
            this.vqFIpKEXmGC.ForeColor = Color.Red;
            this.vqFIpKEXmGC.Location = new Point(0x60, 20);
            this.vqFIpKEXmGC.Name = "lblAsterisk1";
            this.vqFIpKEXmGC.Size = new Size(13, 13);
            this.vqFIpKEXmGC.TabIndex = 0;
            this.vqFIpKEXmGC.Text = "*";
            this.x11Ipv844gn.AutoSize = true;
            this.x11Ipv844gn.Location = new Point(0x10, 20);
            this.x11Ipv844gn.Name = "lblAddressTo";
            this.x11Ipv844gn.Size = new Size(50, 13);
            this.x11Ipv844gn.TabIndex = 0;
            this.x11Ipv844gn.Text = "Address:";
            this.eXQIpS8EHYM.BackColor = SystemColors.Window;
            this.eXQIpS8EHYM.Controls.Add(this.c75Ip0o5hfV);
            this.eXQIpS8EHYM.Controls.Add(this.BhuIphMVQZg);
            this.eXQIpS8EHYM.Controls.Add(this.A6WIpFQJsyI);
            this.eXQIpS8EHYM.Controls.Add(this.nWNIpbiNOae);
            this.eXQIpS8EHYM.Controls.Add(this.J9rIp3KIsel);
            this.eXQIpS8EHYM.Controls.Add(this.nuxIp9LNRNR);
            this.eXQIpS8EHYM.Controls.Add(this.tb1IpCd6GN7);
            this.eXQIpS8EHYM.Controls.Add(this.vM7IpEY4GLr);
            this.eXQIpS8EHYM.Controls.Add(this.B16IpauEKvE);
            this.eXQIpS8EHYM.Controls.Add(this.oryIpm9Kxud);
            this.eXQIpS8EHYM.Controls.Add(this.IAKIpDTtmsJ);
            this.eXQIpS8EHYM.Controls.Add(this.LexIpqPU2lU);
            this.eXQIpS8EHYM.Controls.Add(this.YN5IpwjHQr0);
            this.eXQIpS8EHYM.Controls.Add(this.wdAIpWNMVU3);
            this.eXQIpS8EHYM.Controls.Add(this.Oh9IpeAoKjP);
            this.eXQIpS8EHYM.Controls.Add(this.z5EIpGRqQJo);
            this.eXQIpS8EHYM.Controls.Add(this.M0iIpjPMK6q);
            this.eXQIpS8EHYM.Controls.Add(this.lffIpUQLecI);
            this.eXQIpS8EHYM.Dock = DockStyle.Fill;
            this.eXQIpS8EHYM.Location = new Point(100, 1);
            this.eXQIpS8EHYM.Name = "pgAccount";
            this.eXQIpS8EHYM.Size = new Size(0x19b, 0x11e);
            this.eXQIpS8EHYM.TabIndex = 1;
            this.eXQIpS8EHYM.Text = "Account";
            this.c75Ip0o5hfV.AutoSize = true;
            this.c75Ip0o5hfV.Location = new Point(0x6c, 0x100);
            this.c75Ip0o5hfV.Name = "cbEnableSSL";
            this.c75Ip0o5hfV.Size = new Size(0x4e, 0x11);
            this.c75Ip0o5hfV.TabIndex = 12;
            this.c75Ip0o5hfV.Text = "Enable SSL";
            this.c75Ip0o5hfV.UseVisualStyleBackColor = true;
            this.BhuIphMVQZg.Location = new Point(0x138, 0xe4);
            this.BhuIphMVQZg.Name = "tbPassword";
            this.BhuIphMVQZg.Size = new Size(0x54, 20);
            this.BhuIphMVQZg.TabIndex = 6;
            this.BhuIphMVQZg.UseSystemPasswordChar = true;
            this.A6WIpFQJsyI.Location = new Point(0x6c, 0xe4);
            this.A6WIpFQJsyI.Name = "tbUserName";
            this.A6WIpFQJsyI.Size = new Size(120, 20);
            this.A6WIpFQJsyI.TabIndex = 5;
            this.nWNIpbiNOae.Location = new Point(0x150, 200);
            this.nWNIpbiNOae.Maximum = new decimal(new int[] { 0x186a0 });
            this.nWNIpbiNOae.Name = "udPort";
            this.nWNIpbiNOae.Size = new Size(60, 20);
            this.nWNIpbiNOae.TabIndex = 4;
            this.nWNIpbiNOae.Value = new decimal(new int[] { 0x19 });
            this.J9rIp3KIsel.Location = new Point(0x6c, 200);
            this.J9rIp3KIsel.Name = "tbHost";
            this.J9rIp3KIsel.Size = new Size(0xa8, 20);
            this.J9rIp3KIsel.TabIndex = 3;
            this.nuxIp9LNRNR.AcceptsReturn = true;
            this.nuxIp9LNRNR.Location = new Point(0x6c, 0x48);
            this.nuxIp9LNRNR.Multiline = true;
            this.nuxIp9LNRNR.Name = "tbTemplate";
            this.nuxIp9LNRNR.ScrollBars = ScrollBars.Both;
            this.nuxIp9LNRNR.Size = new Size(0x120, 0x60);
            this.nuxIp9LNRNR.TabIndex = 2;
            this.tb1IpCd6GN7.Location = new Point(0x6c, 0x2c);
            this.tb1IpCd6GN7.Name = "tbName";
            this.tb1IpCd6GN7.Size = new Size(0x120, 20);
            this.tb1IpCd6GN7.TabIndex = 1;
            this.vM7IpEY4GLr.Location = new Point(0x6c, 0x10);
            this.vM7IpEY4GLr.Name = "tbAddressFrom";
            this.vM7IpEY4GLr.Size = new Size(0x120, 20);
            this.vM7IpEY4GLr.TabIndex = 0;
            this.B16IpauEKvE.AutoSize = true;
            this.B16IpauEKvE.ForeColor = Color.Red;
            this.B16IpauEKvE.Location = new Point(0x60, 0xcc);
            this.B16IpauEKvE.Name = "lblAsterisk3";
            this.B16IpauEKvE.Size = new Size(13, 13);
            this.B16IpauEKvE.TabIndex = 11;
            this.B16IpauEKvE.Text = "*";
            this.oryIpm9Kxud.AutoSize = true;
            this.oryIpm9Kxud.ForeColor = Color.Red;
            this.oryIpm9Kxud.Location = new Point(0x60, 20);
            this.oryIpm9Kxud.Name = "lblAsterisk2";
            this.oryIpm9Kxud.Size = new Size(13, 13);
            this.oryIpm9Kxud.TabIndex = 11;
            this.oryIpm9Kxud.Text = "*";
            this.IAKIpDTtmsJ.AutoSize = true;
            this.IAKIpDTtmsJ.Location = new Point(0xf4, 0xe8);
            this.IAKIpDTtmsJ.Name = "lblPassword";
            this.IAKIpDTtmsJ.Size = new Size(0x39, 13);
            this.IAKIpDTtmsJ.TabIndex = 9;
            this.IAKIpDTtmsJ.Text = "Password:";
            this.LexIpqPU2lU.AutoSize = true;
            this.LexIpqPU2lU.Location = new Point(0x10, 0xe8);
            this.LexIpqPU2lU.Name = "lblUserName";
            this.LexIpqPU2lU.Size = new Size(0x3e, 13);
            this.LexIpqPU2lU.TabIndex = 9;
            this.LexIpqPU2lU.Text = "User name:";
            this.YN5IpwjHQr0.Location = new Point(0x10, 0xac);
            this.YN5IpwjHQr0.Name = "labelLine1";
            this.YN5IpwjHQr0.Size = new Size(380, 0x17);
            this.YN5IpwjHQr0.TabIndex = 8;
            this.wdAIpWNMVU3.AutoSize = true;
            this.wdAIpWNMVU3.Location = new Point(0x124, 0xcc);
            this.wdAIpWNMVU3.Name = "lblPort";
            this.wdAIpWNMVU3.Size = new Size(0x1f, 13);
            this.wdAIpWNMVU3.TabIndex = 5;
            this.wdAIpWNMVU3.Text = "Port:";
            this.Oh9IpeAoKjP.AutoSize = true;
            this.Oh9IpeAoKjP.Location = new Point(0x10, 0xcc);
            this.Oh9IpeAoKjP.Name = "lblHost";
            this.Oh9IpeAoKjP.Size = new Size(0x21, 13);
            this.Oh9IpeAoKjP.TabIndex = 4;
            this.Oh9IpeAoKjP.Text = "Host:";
            this.z5EIpGRqQJo.AutoSize = true;
            this.z5EIpGRqQJo.Location = new Point(0x10, 0x4c);
            this.z5EIpGRqQJo.Name = "lblTemplate";
            this.z5EIpGRqQJo.Size = new Size(0x37, 13);
            this.z5EIpGRqQJo.TabIndex = 2;
            this.z5EIpGRqQJo.Text = "Template:";
            this.M0iIpjPMK6q.AutoSize = true;
            this.M0iIpjPMK6q.Location = new Point(0x10, 0x30);
            this.M0iIpjPMK6q.Name = "lblName";
            this.M0iIpjPMK6q.Size = new Size(0x26, 13);
            this.M0iIpjPMK6q.TabIndex = 0;
            this.M0iIpjPMK6q.Text = "Name:";
            this.lffIpUQLecI.AutoSize = true;
            this.lffIpUQLecI.Location = new Point(0x10, 20);
            this.lffIpUQLecI.Name = "lblAddressFrom";
            this.lffIpUQLecI.Size = new Size(50, 13);
            this.lffIpUQLecI.TabIndex = 0;
            this.lffIpUQLecI.Text = "Address:";
            this.JpKIpP1RVUA.AutoSize = true;
            this.JpKIpP1RVUA.Location = new Point(0x10, 0x30);
            this.JpKIpP1RVUA.Name = "lblCC";
            this.JpKIpP1RVUA.Size = new Size(0x19, 13);
            this.JpKIpP1RVUA.TabIndex = 5;
            this.JpKIpP1RVUA.Text = "CC:";
            this.D2tIpHML5MD.Location = new Point(0x6c, 0x2c);
            this.D2tIpHML5MD.Name = "tbCC";
            this.D2tIpHML5MD.Size = new Size(0x120, 20);
            this.D2tIpHML5MD.TabIndex = 6;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x216, 350);
            base.Controls.Add(this.QCDIpN6FL34);
            base.Name = "EmailExportForm";
            this.Text = "Send Email";
            base.Shown += new EventHandler(this.Ww5IpklfXqR);
            base.FormClosing += new FormClosingEventHandler(this.jcOIpM3tSPN);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.QCDIpN6FL34, 0);
            this.QCDIpN6FL34.ResumeLayout(false);
            this.O6mIp7DfHcd.ResumeLayout(false);
            this.O6mIp7DfHcd.PerformLayout();
            this.eXQIpS8EHYM.ResumeLayout(false);
            this.eXQIpS8EHYM.PerformLayout();
            this.nWNIpbiNOae.EndInit();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yqfIp5hS6y8(object  , EventArgs  )
        {
            ExportBase base2 = this.X2xIpfiMKn5[this.vgtIpTGdoth.SelectedIndex];
            base2.SetReport(this.d3AIpx0KrNH.Report);
            base2.ShowDialog();
        }
    }
}

