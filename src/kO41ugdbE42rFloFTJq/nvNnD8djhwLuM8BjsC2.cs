namespace kO41ugdbE42rFloFTJq
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using xJtWvGHVacoywdZNpas;

    internal class nvNnD8djhwLuM8BjsC2 : BaseDialogForm
    {
        private IContainer iYZF9UY3LV;
        private Label wDoFGuG3uk;
        private Label KUnF3oHWWL;
        private TextBox kTMFWQNAws;
        private TextBox Yl5FenA8nY;
        private Label BiNFbbunIj;
        private Label MvQFw3s0Y5;
        private TextBox cSDFhu3XwA;
        private Button Fi6FFr7ST4;
        private Button FOYFD8ZVWl;
        private PictureBox qIEFqI2mEd;
        private Label qZfFKwLAyj;
        private TextBox JqOFairgpT;
        private Label t1CFmNHqui;
        private TextBox ybMF03T03V;
        private Label XOpFP3kXJR;
        private Label gShFHXotPd;
        private Button o2JFxaGpFR;
        private RadioButton d2AFfvU9Uj;
        private RadioButton V7kFQxxwBP;
        private RadioButton fYqFdEAge0;
        private Label EJEF6S2aLy;
        private Label rYtFBCBQu7;
        private Label ao0Fy7bYvh;
        private Label k03FuDTsdD;
        private RadioButton QxaFr5lsLC;
        private RadioButton ELLFcGT2tU;
        private Label GUPFJMocbL;
        private Label CeQFziuorI;
        private Label sHHDZLH68T;
        private Label HxFD24iB6A;
        private PageControl pEoDIbyhZt;
        private PageControlPage XCkDgQ42Br;
        private PageControlPage NyaDVla9ku;
        private PageControlPage iamDoGpxLt;
        private PageControlPage UXrDpJ6SOv;
        private PageControlPage O40DYFym2o;
        private Button u29DAffnj4;
        private TextBox fYDDlGk0gb;
        private Label pMDDk7DFmZ;
        private CheckBox YwvD8Py67n;
        private CheckBox NOSD5jcmG5;
        private CheckBox OFcDn7PoQV;
        private CheckBox pfCDXES7NJ;
        private CheckBox E1UDMMVHXd;
        private ComboBox WS3DiI4rI4;
        private Label HBNDSs1nNv;
        private CheckBox uarD7SOgGG;
        private TextBoxButton UmcD4ARY1o;
        private PageControlPage HxiD1BRiNF;
        private TextBox CSdDO50veo;
        private Label HJcDvB6IOf;
        private TextBox GsZDNAfrYM;
        private Label Ly1DL4jnD8;
        private TextBox hruDTFokKx;
        private Label A2yDsttCPp;
        private FastReport.Report cBeDtCjyd2;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public nvNnD8djhwLuM8BjsC2(FastReport.Report  )
        {
            this.cBeDtCjyd2 =  ;
            this.smBF4GOnZw();
            this.Localize();
            this.kAEFCiOR1a();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool CKTFjtJrIl()
        {
            if (base.DialogResult == DialogResult.OK)
            {
                if (this.ybMF03T03V.Text != this.JqOFairgpT.Text)
                {
                    Dyta3Wx934djXSeCRgt.trRSE409WX(Res.Get("Forms,ReportOptions,PasswordError"));
                    this.pEoDIbyhZt.ActivePage = this.iamDoGpxLt;
                    this.JqOFairgpT.Focus();
                    return false;
                }
                this.Report.DoublePass = this.E1UDMMVHXd.Checked;
                this.Report.Compressed = this.NOSD5jcmG5.Checked;
                this.Report.UseFileCache = this.YwvD8Py67n.Checked;
                this.Report.ConvertNulls = this.pfCDXES7NJ.Checked;
                this.Report.TextQuality = (TextQuality) this.WS3DiI4rI4.SelectedIndex;
                this.Report.SmoothGraphics = this.OFcDn7PoQV.Checked;
                this.Report.ReportInfo.Name = this.Yl5FenA8nY.Text;
                this.Report.ReportInfo.Author = this.kTMFWQNAws.Text;
                this.Report.ReportInfo.Version = this.cSDFhu3XwA.Text;
                this.Report.ReportInfo.Description = this.UmcD4ARY1o.Text;
                this.Report.ReportInfo.Picture = this.qIEFqI2mEd.Image;
                this.Report.ReportInfo.SavePreviewPicture = this.uarD7SOgGG.Checked;
                this.Report.ScriptLanguage = this.ELLFcGT2tU.Checked ? Language.CSharp : Language.Vb;
                this.Report.ReferencedAssemblies = this.fYDDlGk0gb.Lines;
                this.Report.Password = this.ybMF03T03V.Text;
                if (this.V7kFQxxwBP.Checked)
                {
                    this.Report.BaseReport = "";
                }
                else if (this.d2AFfvU9Uj.Checked && !string.IsNullOrEmpty(this.HxFD24iB6A.Text.Trim()))
                {
                    this.Report.BaseReport = this.HxFD24iB6A.Text;
                }
                this.Report.EmailSettings.aO82EIqqOwm(this.CSdDO50veo.Text);
                this.Report.EmailSettings.Subject = this.GsZDNAfrYM.Text;
                this.Report.EmailSettings.Message = this.hruDTFokKx.Text;
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.iYZF9UY3LV != null))
            {
                this.iYZF9UY3LV.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ftUFsXIMOR(object  , EventArgs  )
        {
            this.o2JFxaGpFR.Enabled = this.d2AFfvU9Uj.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GyhFTpyyx4(object  , EventArgs  )
        {
            this.JqOFairgpT.Text = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kAEFCiOR1a()
        {
            this.E1UDMMVHXd.Checked = this.Report.DoublePass;
            this.NOSD5jcmG5.Checked = this.Report.Compressed;
            this.YwvD8Py67n.Checked = this.Report.UseFileCache;
            this.pfCDXES7NJ.Checked = this.Report.ConvertNulls;
            this.WS3DiI4rI4.SelectedIndex = (int) this.Report.TextQuality;
            this.OFcDn7PoQV.Checked = this.Report.SmoothGraphics;
            this.Yl5FenA8nY.Text = this.Report.ReportInfo.Name;
            this.kTMFWQNAws.Text = this.Report.ReportInfo.Author;
            this.cSDFhu3XwA.Text = this.Report.ReportInfo.Version;
            this.UmcD4ARY1o.Text = this.Report.ReportInfo.Description;
            this.qIEFqI2mEd.Image = this.Report.ReportInfo.Picture;
            this.uarD7SOgGG.Checked = this.Report.ReportInfo.SavePreviewPicture;
            this.CeQFziuorI.Text = this.Report.ReportInfo.Created.ToString();
            this.sHHDZLH68T.Text = this.Report.ReportInfo.Modified.ToString();
            this.ELLFcGT2tU.Checked = this.Report.ScriptLanguage == Language.CSharp;
            this.QxaFr5lsLC.Checked = this.Report.ScriptLanguage == Language.Vb;
            this.fYDDlGk0gb.Lines = this.Report.ReferencedAssemblies;
            this.ybMF03T03V.Text = this.Report.Password;
            this.JqOFairgpT.Text = this.ybMF03T03V.Text;
            if (this.Report.IsAncestor)
            {
                this.rYtFBCBQu7.Text = Res.Get("Forms,ReportOptions,Inherited") + "\r\n" + this.Report.BaseReport;
            }
            else
            {
                this.rYtFBCBQu7.Text = Res.Get("Forms,ReportOptions,NotInherited");
                this.V7kFQxxwBP.Enabled = false;
            }
            this.CSdDO50veo.Text = this.Report.EmailSettings.ivX2E2i4mBn();
            this.GsZDNAfrYM.Text = this.Report.EmailSettings.Subject;
            this.hruDTFokKx.Text = this.Report.EmailSettings.Message;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KxtF1OgJq2(object  , EventArgs  )
        {
            this.UmcD4ARY1o.Height = (this.FOYFD8ZVWl.Top - this.UmcD4ARY1o.Top) - 14;
            this.fYDDlGk0gb.Height = (this.u29DAffnj4.Top - this.fYDDlGk0gb.Top) - 12;
            this.k03FuDTsdD.Width = this.fYDDlGk0gb.Width;
            this.CSdDO50veo.Height = (this.Ly1DL4jnD8.Top - this.CSdDO50veo.Top) - 8;
            this.hruDTFokKx.Height = (this.HxiD1BRiNF.Height - this.hruDTFokKx.Top) - 0x10;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,ReportOptions");
            this.Text = res.Get("");
            this.O40DYFym2o.Text = res.Get("General");
            this.XCkDgQ42Br.Text = res.Get("Description");
            this.NyaDVla9ku.Text = res.Get("Script");
            this.iamDoGpxLt.Text = res.Get("Security");
            this.UXrDpJ6SOv.Text = res.Get("Inheritance");
            this.HxiD1BRiNF.Text = res.Get("Email");
            this.E1UDMMVHXd.Text = res.Get("DoublePass");
            this.NOSD5jcmG5.Text = res.Get("Compress");
            this.YwvD8Py67n.Text = res.Get("UseFileCache");
            this.pfCDXES7NJ.Text = res.Get("ConvertNulls");
            this.HBNDSs1nNv.Text = res.Get("TextQuality");
            string[] items = new string[] { res.Get("QualityDefault"), res.Get("QualityRegular"), res.Get("QualityClearType"), res.Get("QualityAntiAlias") };
            this.WS3DiI4rI4.Items.AddRange(items);
            this.OFcDn7PoQV.Text = res.Get("SmoothGraphics");
            this.wDoFGuG3uk.Text = res.Get("Name");
            this.KUnF3oHWWL.Text = res.Get("Author");
            this.BiNFbbunIj.Text = res.Get("Description1");
            this.MvQFw3s0Y5.Text = res.Get("Version");
            this.qZfFKwLAyj.Text = res.Get("Picture");
            this.FOYFD8ZVWl.Text = res.Get("Load");
            this.Fi6FFr7ST4.Text = res.Get("Clear");
            this.uarD7SOgGG.Text = res.Get("SavePreviewPicture");
            this.gShFHXotPd.Text = res.Get("Created");
            this.GUPFJMocbL.Text = res.Get("Modified");
            this.UmcD4ARY1o.Image = Res.GetImage(0x44);
            this.ao0Fy7bYvh.Text = res.Get("Language");
            this.k03FuDTsdD.Text = res.Get("Note");
            this.pMDDk7DFmZ.Text = res.Get("RefAssemblies");
            this.u29DAffnj4.Text = res.Get("Add");
            this.XOpFP3kXJR.Text = res.Get("Password");
            this.t1CFmNHqui.Text = res.Get("RetypePassword");
            this.EJEF6S2aLy.Text = res.Get("Choose");
            this.fYqFdEAge0.Text = res.Get("DontChange");
            this.V7kFQxxwBP.Text = res.Get("Detach");
            this.d2AFfvU9Uj.Text = res.Get("Inherit");
            this.o2JFxaGpFR.Text = res.Get("Browse");
            this.HJcDvB6IOf.Text = res.Get("Recipients");
            this.Ly1DL4jnD8.Text = res.Get("Subject");
            this.A2yDsttCPp.Text = res.Get("Message");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void O6qFNdbJyP(object  , EventArgs  )
        {
            this.qIEFqI2mEd.Image = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ofkFRQtNBn(object  , EventArgs  )
        {
            using (De2NDCH5fR7apLCmakl cmakl = new De2NDCH5fR7apLCmakl())
            {
                cmakl.J322pQWJDln(this.UmcD4ARY1o.Text);
                if (cmakl.ShowDialog() == DialogResult.OK)
                {
                    this.UmcD4ARY1o.Text = cmakl.J2i2pfuFHud();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OwvFOfpEox(object  , FormClosingEventArgs  )
        {
            if (!this.CKTFjtJrIl())
            {
                 .Cancel = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void smBF4GOnZw()
        {
            this.UmcD4ARY1o = new TextBoxButton();
            this.uarD7SOgGG = new CheckBox();
            this.Fi6FFr7ST4 = new Button();
            this.FOYFD8ZVWl = new Button();
            this.qIEFqI2mEd = new PictureBox();
            this.sHHDZLH68T = new Label();
            this.GUPFJMocbL = new Label();
            this.CeQFziuorI = new Label();
            this.gShFHXotPd = new Label();
            this.qZfFKwLAyj = new Label();
            this.Yl5FenA8nY = new TextBox();
            this.wDoFGuG3uk = new Label();
            this.kTMFWQNAws = new TextBox();
            this.BiNFbbunIj = new Label();
            this.cSDFhu3XwA = new TextBox();
            this.MvQFw3s0Y5 = new Label();
            this.KUnF3oHWWL = new Label();
            this.u29DAffnj4 = new Button();
            this.fYDDlGk0gb = new TextBox();
            this.pMDDk7DFmZ = new Label();
            this.ao0Fy7bYvh = new Label();
            this.k03FuDTsdD = new Label();
            this.QxaFr5lsLC = new RadioButton();
            this.ELLFcGT2tU = new RadioButton();
            this.XOpFP3kXJR = new Label();
            this.JqOFairgpT = new TextBox();
            this.ybMF03T03V = new TextBox();
            this.t1CFmNHqui = new Label();
            this.o2JFxaGpFR = new Button();
            this.d2AFfvU9Uj = new RadioButton();
            this.V7kFQxxwBP = new RadioButton();
            this.fYqFdEAge0 = new RadioButton();
            this.EJEF6S2aLy = new Label();
            this.HxFD24iB6A = new Label();
            this.rYtFBCBQu7 = new Label();
            this.pEoDIbyhZt = new PageControl();
            this.O40DYFym2o = new PageControlPage();
            this.WS3DiI4rI4 = new ComboBox();
            this.HBNDSs1nNv = new Label();
            this.E1UDMMVHXd = new CheckBox();
            this.pfCDXES7NJ = new CheckBox();
            this.NOSD5jcmG5 = new CheckBox();
            this.OFcDn7PoQV = new CheckBox();
            this.YwvD8Py67n = new CheckBox();
            this.XCkDgQ42Br = new PageControlPage();
            this.NyaDVla9ku = new PageControlPage();
            this.iamDoGpxLt = new PageControlPage();
            this.UXrDpJ6SOv = new PageControlPage();
            this.HxiD1BRiNF = new PageControlPage();
            this.GsZDNAfrYM = new TextBox();
            this.Ly1DL4jnD8 = new Label();
            this.hruDTFokKx = new TextBox();
            this.A2yDsttCPp = new Label();
            this.CSdDO50veo = new TextBox();
            this.HJcDvB6IOf = new Label();
            ((ISupportInitialize) this.qIEFqI2mEd).BeginInit();
            this.pEoDIbyhZt.SuspendLayout();
            this.O40DYFym2o.SuspendLayout();
            this.XCkDgQ42Br.SuspendLayout();
            this.NyaDVla9ku.SuspendLayout();
            this.iamDoGpxLt.SuspendLayout();
            this.UXrDpJ6SOv.SuspendLayout();
            this.HxiD1BRiNF.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x124, 0x150);
            base.btnCancel.Location = new Point(0x174, 0x150);
            this.UmcD4ARY1o.Image = null;
            this.UmcD4ARY1o.Location = new Point(0x60, 0x58);
            this.UmcD4ARY1o.Name = "tbDescription";
            this.UmcD4ARY1o.Size = new Size(0xcc, 0x15);
            this.UmcD4ARY1o.TabIndex = 3;
            this.UmcD4ARY1o.ButtonClick += new EventHandler(this.ofkFRQtNBn);
            this.uarD7SOgGG.AutoSize = true;
            this.uarD7SOgGG.Location = new Point(0x60, 0xe4);
            this.uarD7SOgGG.Name = "cbSavePreviewPicture";
            this.uarD7SOgGG.Size = new Size(0x7f, 0x11);
            this.uarD7SOgGG.TabIndex = 6;
            this.uarD7SOgGG.Text = "Save preview picture";
            this.uarD7SOgGG.UseVisualStyleBackColor = true;
            this.Fi6FFr7ST4.Location = new Point(0xcc, 0x90);
            this.Fi6FFr7ST4.Name = "btnClear";
            this.Fi6FFr7ST4.Size = new Size(0x60, 0x17);
            this.Fi6FFr7ST4.TabIndex = 5;
            this.Fi6FFr7ST4.Text = "Clear";
            this.Fi6FFr7ST4.UseVisualStyleBackColor = true;
            this.Fi6FFr7ST4.Click += new EventHandler(this.O6qFNdbJyP);
            this.FOYFD8ZVWl.Location = new Point(0xcc, 0x74);
            this.FOYFD8ZVWl.Name = "btnLoad";
            this.FOYFD8ZVWl.Size = new Size(0x60, 0x17);
            this.FOYFD8ZVWl.TabIndex = 4;
            this.FOYFD8ZVWl.Text = "Load...";
            this.FOYFD8ZVWl.UseVisualStyleBackColor = true;
            this.FOYFD8ZVWl.Click += new EventHandler(this.wOvFv5HD8e);
            this.qIEFqI2mEd.BackColor = SystemColors.AppWorkspace;
            this.qIEFqI2mEd.Location = new Point(0x60, 0x74);
            this.qIEFqI2mEd.Name = "pbPicture";
            this.qIEFqI2mEd.Size = new Size(0x60, 0x68);
            this.qIEFqI2mEd.SizeMode = PictureBoxSizeMode.Zoom;
            this.qIEFqI2mEd.TabIndex = 10;
            this.qIEFqI2mEd.TabStop = false;
            this.sHHDZLH68T.AutoSize = true;
            this.sHHDZLH68T.Location = new Point(0x60, 0x11c);
            this.sHHDZLH68T.Name = "lblModified1";
            this.sHHDZLH68T.Size = new Size(0x2f, 13);
            this.sHHDZLH68T.TabIndex = 10;
            this.sHHDZLH68T.Text = "Modified";
            this.GUPFJMocbL.AutoSize = true;
            this.GUPFJMocbL.Location = new Point(0x10, 0x11c);
            this.GUPFJMocbL.Name = "lblModified";
            this.GUPFJMocbL.Size = new Size(0x2f, 13);
            this.GUPFJMocbL.TabIndex = 10;
            this.GUPFJMocbL.Text = "Modified";
            this.CeQFziuorI.AutoSize = true;
            this.CeQFziuorI.Location = new Point(0x60, 0x10c);
            this.CeQFziuorI.Name = "lblCreated1";
            this.CeQFziuorI.Size = new Size(0x2e, 13);
            this.CeQFziuorI.TabIndex = 10;
            this.CeQFziuorI.Text = "Created";
            this.gShFHXotPd.AutoSize = true;
            this.gShFHXotPd.Location = new Point(0x10, 0x10c);
            this.gShFHXotPd.Name = "lblCreated";
            this.gShFHXotPd.Size = new Size(0x2e, 13);
            this.gShFHXotPd.TabIndex = 10;
            this.gShFHXotPd.Text = "Created";
            this.qZfFKwLAyj.AutoSize = true;
            this.qZfFKwLAyj.Location = new Point(0x10, 0x74);
            this.qZfFKwLAyj.Name = "lblPicture";
            this.qZfFKwLAyj.Size = new Size(40, 13);
            this.qZfFKwLAyj.TabIndex = 10;
            this.qZfFKwLAyj.Text = "Picture";
            this.Yl5FenA8nY.Location = new Point(0x60, 0x10);
            this.Yl5FenA8nY.Name = "tbName";
            this.Yl5FenA8nY.Size = new Size(0xcc, 20);
            this.Yl5FenA8nY.TabIndex = 0;
            this.wDoFGuG3uk.AutoSize = true;
            this.wDoFGuG3uk.Location = new Point(0x10, 20);
            this.wDoFGuG3uk.Name = "lblName";
            this.wDoFGuG3uk.Size = new Size(0x22, 13);
            this.wDoFGuG3uk.TabIndex = 10;
            this.wDoFGuG3uk.Text = "Name";
            this.kTMFWQNAws.Location = new Point(0x60, 40);
            this.kTMFWQNAws.Name = "tbAuthor";
            this.kTMFWQNAws.Size = new Size(0xcc, 20);
            this.kTMFWQNAws.TabIndex = 1;
            this.BiNFbbunIj.AutoSize = true;
            this.BiNFbbunIj.Location = new Point(0x10, 0x5c);
            this.BiNFbbunIj.Name = "lblDescription";
            this.BiNFbbunIj.Size = new Size(60, 13);
            this.BiNFbbunIj.TabIndex = 10;
            this.BiNFbbunIj.Text = "Description";
            this.cSDFhu3XwA.Location = new Point(0x60, 0x40);
            this.cSDFhu3XwA.Name = "tbVersion";
            this.cSDFhu3XwA.Size = new Size(0xcc, 20);
            this.cSDFhu3XwA.TabIndex = 2;
            this.MvQFw3s0Y5.AutoSize = true;
            this.MvQFw3s0Y5.Location = new Point(0x10, 0x44);
            this.MvQFw3s0Y5.Name = "lblVersion";
            this.MvQFw3s0Y5.Size = new Size(0x2a, 13);
            this.MvQFw3s0Y5.TabIndex = 10;
            this.MvQFw3s0Y5.Text = "Version";
            this.KUnF3oHWWL.AutoSize = true;
            this.KUnF3oHWWL.Location = new Point(0x10, 0x2c);
            this.KUnF3oHWWL.Name = "lblAuthor";
            this.KUnF3oHWWL.Size = new Size(40, 13);
            this.KUnF3oHWWL.TabIndex = 10;
            this.KUnF3oHWWL.Text = "Author";
            this.u29DAffnj4.Location = new Point(0xd4, 0x110);
            this.u29DAffnj4.Name = "btnAdd";
            this.u29DAffnj4.Size = new Size(0x58, 0x17);
            this.u29DAffnj4.TabIndex = 6;
            this.u29DAffnj4.Text = "Add...";
            this.u29DAffnj4.UseVisualStyleBackColor = true;
            this.u29DAffnj4.Click += new EventHandler(this.sWOFLBqsZR);
            this.fYDDlGk0gb.AcceptsReturn = true;
            this.fYDDlGk0gb.Location = new Point(0x10, 0x9c);
            this.fYDDlGk0gb.Multiline = true;
            this.fYDDlGk0gb.Name = "tbRefAssemblies";
            this.fYDDlGk0gb.ScrollBars = ScrollBars.Vertical;
            this.fYDDlGk0gb.Size = new Size(0x11c, 0x68);
            this.fYDDlGk0gb.TabIndex = 5;
            this.pMDDk7DFmZ.AutoSize = true;
            this.pMDDk7DFmZ.Location = new Point(0x10, 0x88);
            this.pMDDk7DFmZ.Name = "lblRefAssemblies";
            this.pMDDk7DFmZ.Size = new Size(0x79, 13);
            this.pMDDk7DFmZ.TabIndex = 4;
            this.pMDDk7DFmZ.Text = "Referenced assemblies:";
            this.ao0Fy7bYvh.AutoSize = true;
            this.ao0Fy7bYvh.Location = new Point(0x10, 0x10);
            this.ao0Fy7bYvh.Name = "lblLanguage";
            this.ao0Fy7bYvh.Size = new Size(0x55, 13);
            this.ao0Fy7bYvh.TabIndex = 3;
            this.ao0Fy7bYvh.Text = "Script language:";
            this.k03FuDTsdD.ForeColor = SystemColors.ControlText;
            this.k03FuDTsdD.Location = new Point(0x10, 0x5c);
            this.k03FuDTsdD.Name = "lblScriptNote";
            this.k03FuDTsdD.Size = new Size(0x11c, 0x1c);
            this.k03FuDTsdD.TabIndex = 1;
            this.k03FuDTsdD.Text = "Note: if you change the language, entire script will be cleared!";
            this.QxaFr5lsLC.AutoSize = true;
            this.QxaFr5lsLC.Location = new Point(0x18, 0x40);
            this.QxaFr5lsLC.Name = "rbVB";
            this.QxaFr5lsLC.Size = new Size(0x63, 0x11);
            this.QxaFr5lsLC.TabIndex = 0;
            this.QxaFr5lsLC.TabStop = true;
            this.QxaFr5lsLC.Text = "VisualBasic.NET";
            this.QxaFr5lsLC.UseVisualStyleBackColor = true;
            this.ELLFcGT2tU.AutoSize = true;
            this.ELLFcGT2tU.Location = new Point(0x18, 40);
            this.ELLFcGT2tU.Name = "rbC";
            this.ELLFcGT2tU.Size = new Size(40, 0x11);
            this.ELLFcGT2tU.TabIndex = 0;
            this.ELLFcGT2tU.TabStop = true;
            this.ELLFcGT2tU.Text = "C#";
            this.ELLFcGT2tU.UseVisualStyleBackColor = true;
            this.XOpFP3kXJR.AutoSize = true;
            this.XOpFP3kXJR.Location = new Point(0x10, 20);
            this.XOpFP3kXJR.Name = "lblPassword";
            this.XOpFP3kXJR.Size = new Size(0x39, 13);
            this.XOpFP3kXJR.TabIndex = 0;
            this.XOpFP3kXJR.Text = "Password:";
            this.JqOFairgpT.Location = new Point(140, 40);
            this.JqOFairgpT.Name = "tbRetypePassword";
            this.JqOFairgpT.Size = new Size(160, 20);
            this.JqOFairgpT.TabIndex = 1;
            this.JqOFairgpT.UseSystemPasswordChar = true;
            this.ybMF03T03V.Location = new Point(140, 0x10);
            this.ybMF03T03V.Name = "tbPassword";
            this.ybMF03T03V.Size = new Size(160, 20);
            this.ybMF03T03V.TabIndex = 0;
            this.ybMF03T03V.UseSystemPasswordChar = true;
            this.ybMF03T03V.TextChanged += new EventHandler(this.GyhFTpyyx4);
            this.t1CFmNHqui.AutoSize = true;
            this.t1CFmNHqui.Location = new Point(0x10, 0x2c);
            this.t1CFmNHqui.Name = "lblRetypePassword";
            this.t1CFmNHqui.Size = new Size(0x5f, 13);
            this.t1CFmNHqui.TabIndex = 0;
            this.t1CFmNHqui.Text = "Retype password:";
            this.o2JFxaGpFR.Enabled = false;
            this.o2JFxaGpFR.Location = new Point(40, 0x9c);
            this.o2JFxaGpFR.Name = "btnBrowse";
            this.o2JFxaGpFR.Size = new Size(0x5c, 0x17);
            this.o2JFxaGpFR.TabIndex = 3;
            this.o2JFxaGpFR.Text = "Browse...";
            this.o2JFxaGpFR.UseVisualStyleBackColor = true;
            this.o2JFxaGpFR.Visible = false;
            this.o2JFxaGpFR.Click += new EventHandler(this.U9uFtrqvAV);
            this.d2AFfvU9Uj.AutoSize = true;
            this.d2AFfvU9Uj.Location = new Point(0x18, 0x84);
            this.d2AFfvU9Uj.Name = "rbInherit";
            this.d2AFfvU9Uj.Size = new Size(0x8a, 0x11);
            this.d2AFfvU9Uj.TabIndex = 2;
            this.d2AFfvU9Uj.Text = "Inherit the report from:";
            this.d2AFfvU9Uj.UseVisualStyleBackColor = true;
            this.d2AFfvU9Uj.Visible = false;
            this.d2AFfvU9Uj.CheckedChanged += new EventHandler(this.ftUFsXIMOR);
            this.V7kFQxxwBP.AutoSize = true;
            this.V7kFQxxwBP.Location = new Point(0x18, 0x6c);
            this.V7kFQxxwBP.Name = "rbDetach";
            this.V7kFQxxwBP.Size = new Size(0x89, 0x11);
            this.V7kFQxxwBP.TabIndex = 2;
            this.V7kFQxxwBP.Text = "Detach the base report";
            this.V7kFQxxwBP.UseVisualStyleBackColor = true;
            this.fYqFdEAge0.AutoSize = true;
            this.fYqFdEAge0.Checked = true;
            this.fYqFdEAge0.Location = new Point(0x18, 0x54);
            this.fYqFdEAge0.Name = "rbDontChange";
            this.fYqFdEAge0.Size = new Size(0x5f, 0x11);
            this.fYqFdEAge0.TabIndex = 2;
            this.fYqFdEAge0.TabStop = true;
            this.fYqFdEAge0.Text = "Do not change";
            this.fYqFdEAge0.UseVisualStyleBackColor = true;
            this.EJEF6S2aLy.AutoSize = true;
            this.EJEF6S2aLy.Location = new Point(0x10, 60);
            this.EJEF6S2aLy.Name = "lblChooseInheritance";
            this.EJEF6S2aLy.Size = new Size(0x63, 13);
            this.EJEF6S2aLy.TabIndex = 1;
            this.EJEF6S2aLy.Text = "Choose the option:";
            this.HxFD24iB6A.Location = new Point(0x20, 0xb8);
            this.HxFD24iB6A.Name = "lblBaseName";
            this.HxFD24iB6A.Size = new Size(0x10c, 0x24);
            this.HxFD24iB6A.TabIndex = 0;
            this.HxFD24iB6A.Text = "   ";
            this.HxFD24iB6A.Visible = false;
            this.rYtFBCBQu7.Location = new Point(0x10, 0x10);
            this.rYtFBCBQu7.Name = "lblInheritance";
            this.rYtFBCBQu7.Size = new Size(0x11c, 0x24);
            this.rYtFBCBQu7.TabIndex = 0;
            this.rYtFBCBQu7.Text = "The report is not inherited.";
            this.pEoDIbyhZt.Controls.Add(this.O40DYFym2o);
            this.pEoDIbyhZt.Controls.Add(this.XCkDgQ42Br);
            this.pEoDIbyhZt.Controls.Add(this.NyaDVla9ku);
            this.pEoDIbyhZt.Controls.Add(this.iamDoGpxLt);
            this.pEoDIbyhZt.Controls.Add(this.UXrDpJ6SOv);
            this.pEoDIbyhZt.Controls.Add(this.HxiD1BRiNF);
            this.pEoDIbyhZt.Location = new Point(12, 12);
            this.pEoDIbyhZt.Name = "pcPages";
            this.pEoDIbyhZt.SelectorWidth = 0x77;
            this.pEoDIbyhZt.Size = new Size(0x1b4, 0x138);
            this.pEoDIbyhZt.TabIndex = 1;
            this.pEoDIbyhZt.Text = "pageControl1";
            this.O40DYFym2o.BackColor = SystemColors.Window;
            this.O40DYFym2o.Controls.Add(this.WS3DiI4rI4);
            this.O40DYFym2o.Controls.Add(this.HBNDSs1nNv);
            this.O40DYFym2o.Controls.Add(this.E1UDMMVHXd);
            this.O40DYFym2o.Controls.Add(this.pfCDXES7NJ);
            this.O40DYFym2o.Controls.Add(this.NOSD5jcmG5);
            this.O40DYFym2o.Controls.Add(this.OFcDn7PoQV);
            this.O40DYFym2o.Controls.Add(this.YwvD8Py67n);
            this.O40DYFym2o.Dock = DockStyle.Fill;
            this.O40DYFym2o.Location = new Point(0x77, 1);
            this.O40DYFym2o.Name = "pnGeneral";
            this.O40DYFym2o.Size = new Size(0x13c, 310);
            this.O40DYFym2o.TabIndex = 4;
            this.O40DYFym2o.Text = "General";
            this.WS3DiI4rI4.DropDownStyle = ComboBoxStyle.DropDownList;
            this.WS3DiI4rI4.FormattingEnabled = true;
            this.WS3DiI4rI4.Location = new Point(0x84, 0x70);
            this.WS3DiI4rI4.Name = "cbxTextQuality";
            this.WS3DiI4rI4.Size = new Size(0xa8, 0x15);
            this.WS3DiI4rI4.TabIndex = 7;
            this.HBNDSs1nNv.AutoSize = true;
            this.HBNDSs1nNv.Location = new Point(0x10, 0x74);
            this.HBNDSs1nNv.Name = "lblTextQuality";
            this.HBNDSs1nNv.Size = new Size(0x44, 13);
            this.HBNDSs1nNv.TabIndex = 6;
            this.HBNDSs1nNv.Text = "Text quality:";
            this.E1UDMMVHXd.AutoSize = true;
            this.E1UDMMVHXd.Location = new Point(0x10, 0x10);
            this.E1UDMMVHXd.Name = "cbDoublePass";
            this.E1UDMMVHXd.Size = new Size(0x54, 0x11);
            this.E1UDMMVHXd.TabIndex = 0;
            this.E1UDMMVHXd.Text = "Double pass";
            this.E1UDMMVHXd.UseVisualStyleBackColor = true;
            this.pfCDXES7NJ.AutoSize = true;
            this.pfCDXES7NJ.Location = new Point(0x10, 0x58);
            this.pfCDXES7NJ.Name = "cbConvertNulls";
            this.pfCDXES7NJ.Size = new Size(0x76, 0x11);
            this.pfCDXES7NJ.TabIndex = 3;
            this.pfCDXES7NJ.Text = "Convert null values";
            this.pfCDXES7NJ.UseVisualStyleBackColor = true;
            this.NOSD5jcmG5.AutoSize = true;
            this.NOSD5jcmG5.Location = new Point(0x10, 40);
            this.NOSD5jcmG5.Name = "cbCompress";
            this.NOSD5jcmG5.Size = new Size(0x7b, 0x11);
            this.NOSD5jcmG5.TabIndex = 1;
            this.NOSD5jcmG5.Text = "Compress report file";
            this.NOSD5jcmG5.UseVisualStyleBackColor = true;
            this.OFcDn7PoQV.AutoSize = true;
            this.OFcDn7PoQV.Location = new Point(0x10, 140);
            this.OFcDn7PoQV.Name = "cbSmoothGraphics";
            this.OFcDn7PoQV.Size = new Size(0x69, 0x11);
            this.OFcDn7PoQV.TabIndex = 5;
            this.OFcDn7PoQV.Text = "Smooth graphics";
            this.OFcDn7PoQV.UseVisualStyleBackColor = true;
            this.YwvD8Py67n.AutoSize = true;
            this.YwvD8Py67n.Location = new Point(0x10, 0x40);
            this.YwvD8Py67n.Name = "cbUseFileCache";
            this.YwvD8Py67n.Size = new Size(0x5c, 0x11);
            this.YwvD8Py67n.TabIndex = 2;
            this.YwvD8Py67n.Text = "Use file cache";
            this.YwvD8Py67n.UseVisualStyleBackColor = true;
            this.XCkDgQ42Br.BackColor = SystemColors.Window;
            this.XCkDgQ42Br.Controls.Add(this.UmcD4ARY1o);
            this.XCkDgQ42Br.Controls.Add(this.uarD7SOgGG);
            this.XCkDgQ42Br.Controls.Add(this.wDoFGuG3uk);
            this.XCkDgQ42Br.Controls.Add(this.Fi6FFr7ST4);
            this.XCkDgQ42Br.Controls.Add(this.KUnF3oHWWL);
            this.XCkDgQ42Br.Controls.Add(this.FOYFD8ZVWl);
            this.XCkDgQ42Br.Controls.Add(this.MvQFw3s0Y5);
            this.XCkDgQ42Br.Controls.Add(this.qIEFqI2mEd);
            this.XCkDgQ42Br.Controls.Add(this.cSDFhu3XwA);
            this.XCkDgQ42Br.Controls.Add(this.sHHDZLH68T);
            this.XCkDgQ42Br.Controls.Add(this.BiNFbbunIj);
            this.XCkDgQ42Br.Controls.Add(this.GUPFJMocbL);
            this.XCkDgQ42Br.Controls.Add(this.kTMFWQNAws);
            this.XCkDgQ42Br.Controls.Add(this.CeQFziuorI);
            this.XCkDgQ42Br.Controls.Add(this.Yl5FenA8nY);
            this.XCkDgQ42Br.Controls.Add(this.gShFHXotPd);
            this.XCkDgQ42Br.Controls.Add(this.qZfFKwLAyj);
            this.XCkDgQ42Br.Dock = DockStyle.Fill;
            this.XCkDgQ42Br.Location = new Point(0x77, 1);
            this.XCkDgQ42Br.Name = "pnDescription";
            this.XCkDgQ42Br.Size = new Size(0x13c, 310);
            this.XCkDgQ42Br.TabIndex = 3;
            this.XCkDgQ42Br.Text = "Description";
            this.NyaDVla9ku.BackColor = SystemColors.Window;
            this.NyaDVla9ku.Controls.Add(this.u29DAffnj4);
            this.NyaDVla9ku.Controls.Add(this.fYDDlGk0gb);
            this.NyaDVla9ku.Controls.Add(this.ao0Fy7bYvh);
            this.NyaDVla9ku.Controls.Add(this.pMDDk7DFmZ);
            this.NyaDVla9ku.Controls.Add(this.ELLFcGT2tU);
            this.NyaDVla9ku.Controls.Add(this.QxaFr5lsLC);
            this.NyaDVla9ku.Controls.Add(this.k03FuDTsdD);
            this.NyaDVla9ku.Dock = DockStyle.Fill;
            this.NyaDVla9ku.Location = new Point(0x77, 1);
            this.NyaDVla9ku.Name = "pnScript";
            this.NyaDVla9ku.Size = new Size(0x13c, 310);
            this.NyaDVla9ku.TabIndex = 0;
            this.NyaDVla9ku.Text = "Script";
            this.iamDoGpxLt.BackColor = SystemColors.Window;
            this.iamDoGpxLt.Controls.Add(this.XOpFP3kXJR);
            this.iamDoGpxLt.Controls.Add(this.JqOFairgpT);
            this.iamDoGpxLt.Controls.Add(this.ybMF03T03V);
            this.iamDoGpxLt.Controls.Add(this.t1CFmNHqui);
            this.iamDoGpxLt.Dock = DockStyle.Fill;
            this.iamDoGpxLt.Location = new Point(0x77, 1);
            this.iamDoGpxLt.Name = "pnSecurity";
            this.iamDoGpxLt.Size = new Size(0x13c, 310);
            this.iamDoGpxLt.TabIndex = 1;
            this.iamDoGpxLt.Text = "Security";
            this.UXrDpJ6SOv.BackColor = SystemColors.Window;
            this.UXrDpJ6SOv.Controls.Add(this.o2JFxaGpFR);
            this.UXrDpJ6SOv.Controls.Add(this.d2AFfvU9Uj);
            this.UXrDpJ6SOv.Controls.Add(this.rYtFBCBQu7);
            this.UXrDpJ6SOv.Controls.Add(this.V7kFQxxwBP);
            this.UXrDpJ6SOv.Controls.Add(this.HxFD24iB6A);
            this.UXrDpJ6SOv.Controls.Add(this.fYqFdEAge0);
            this.UXrDpJ6SOv.Controls.Add(this.EJEF6S2aLy);
            this.UXrDpJ6SOv.Dock = DockStyle.Fill;
            this.UXrDpJ6SOv.Location = new Point(0x77, 1);
            this.UXrDpJ6SOv.Name = "pnInheritance";
            this.UXrDpJ6SOv.Size = new Size(0x13c, 310);
            this.UXrDpJ6SOv.TabIndex = 2;
            this.UXrDpJ6SOv.Text = "Inheritance";
            this.HxiD1BRiNF.BackColor = SystemColors.Window;
            this.HxiD1BRiNF.Controls.Add(this.GsZDNAfrYM);
            this.HxiD1BRiNF.Controls.Add(this.Ly1DL4jnD8);
            this.HxiD1BRiNF.Controls.Add(this.hruDTFokKx);
            this.HxiD1BRiNF.Controls.Add(this.A2yDsttCPp);
            this.HxiD1BRiNF.Controls.Add(this.CSdDO50veo);
            this.HxiD1BRiNF.Controls.Add(this.HJcDvB6IOf);
            this.HxiD1BRiNF.Dock = DockStyle.Fill;
            this.HxiD1BRiNF.Location = new Point(0x77, 1);
            this.HxiD1BRiNF.Name = "pnEmail";
            this.HxiD1BRiNF.Size = new Size(0x13c, 310);
            this.HxiD1BRiNF.TabIndex = 5;
            this.HxiD1BRiNF.Text = "Email";
            this.GsZDNAfrYM.Location = new Point(0x10, 0x70);
            this.GsZDNAfrYM.Name = "tbSubject";
            this.GsZDNAfrYM.Size = new Size(0x11c, 20);
            this.GsZDNAfrYM.TabIndex = 3;
            this.Ly1DL4jnD8.AutoSize = true;
            this.Ly1DL4jnD8.Location = new Point(0x10, 0x5c);
            this.Ly1DL4jnD8.Name = "lblSubject";
            this.Ly1DL4jnD8.Size = new Size(0x2f, 13);
            this.Ly1DL4jnD8.TabIndex = 2;
            this.Ly1DL4jnD8.Text = "Subject:";
            this.hruDTFokKx.AcceptsReturn = true;
            this.hruDTFokKx.AcceptsTab = true;
            this.hruDTFokKx.Location = new Point(0x10, 160);
            this.hruDTFokKx.Multiline = true;
            this.hruDTFokKx.Name = "tbMessage";
            this.hruDTFokKx.Size = new Size(0x11c, 0x84);
            this.hruDTFokKx.TabIndex = 1;
            this.A2yDsttCPp.AutoSize = true;
            this.A2yDsttCPp.Location = new Point(0x10, 140);
            this.A2yDsttCPp.Name = "lblMessage";
            this.A2yDsttCPp.Size = new Size(0x35, 13);
            this.A2yDsttCPp.TabIndex = 0;
            this.A2yDsttCPp.Text = "Message:";
            this.CSdDO50veo.AcceptsReturn = true;
            this.CSdDO50veo.AcceptsTab = true;
            this.CSdDO50veo.Location = new Point(0x10, 0x24);
            this.CSdDO50veo.Multiline = true;
            this.CSdDO50veo.Name = "tbRecipients";
            this.CSdDO50veo.Size = new Size(0x11c, 0x30);
            this.CSdDO50veo.TabIndex = 1;
            this.HJcDvB6IOf.AutoSize = true;
            this.HJcDvB6IOf.Location = new Point(0x10, 0x10);
            this.HJcDvB6IOf.Name = "lblRecipients";
            this.HJcDvB6IOf.Size = new Size(0xd1, 13);
            this.HJcDvB6IOf.TabIndex = 0;
            this.HJcDvB6IOf.Text = "Recipient(s) (for example, john@url.com):";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(0x1ca, 370);
            base.Controls.Add(this.pEoDIbyhZt);
            base.Name = "ReportOptionsForm";
            this.Text = "Report Settings";
            base.Shown += new EventHandler(this.KxtF1OgJq2);
            base.FormClosing += new FormClosingEventHandler(this.OwvFOfpEox);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.pEoDIbyhZt, 0);
            ((ISupportInitialize) this.qIEFqI2mEd).EndInit();
            this.pEoDIbyhZt.ResumeLayout(false);
            this.O40DYFym2o.ResumeLayout(false);
            this.O40DYFym2o.PerformLayout();
            this.XCkDgQ42Br.ResumeLayout(false);
            this.XCkDgQ42Br.PerformLayout();
            this.NyaDVla9ku.ResumeLayout(false);
            this.NyaDVla9ku.PerformLayout();
            this.iamDoGpxLt.ResumeLayout(false);
            this.iamDoGpxLt.PerformLayout();
            this.UXrDpJ6SOv.ResumeLayout(false);
            this.UXrDpJ6SOv.PerformLayout();
            this.HxiD1BRiNF.ResumeLayout(false);
            this.HxiD1BRiNF.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sWOFLBqsZR(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Assembly");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.fYDDlGk0gb.Text = this.fYDDlGk0gb.Text + "\r\n" + Path.GetFileName(dialog.FileName);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void U9uFtrqvAV(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Report");
                this.HxFD24iB6A.Text = (dialog.ShowDialog() != DialogResult.OK) ? "" : dialog.FileName;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wOvFv5HD8e(object  , EventArgs  )
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = Res.Get("FileFilters,Images");
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.qIEFqI2mEd.Image = Image.FromFile(dialog.FileName);
                }
            }
        }

        public FastReport.Report Report
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cBeDtCjyd2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.cBeDtCjyd2 = value;
        }
    }
}

