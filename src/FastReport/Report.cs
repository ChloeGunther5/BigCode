namespace FastReport
{
    using CBjS6bJ9wneGrHpYWPc;
    using FastReport.Data;
    using FastReport.Design;
    using FastReport.Engine;
    using FastReport.Export;
    using FastReport.Preview;
    using FastReport.Utils;
    using gHaJ1q0Jws7qR8EFu0U;
    using hXmUqcxuYThRcYx8nsC;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.ComponentModel.Design.Serialization;
    using System.Data;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Security;
    using System.Windows.Forms;

    [ToolboxBitmap(typeof(Report), "Resources.Report.bmp"), ToolboxItem(true), DesignerSerializer("FastReport.VSDesign.ReportCodeDomSerializer, FastReport.VSDesign, Version=1.0.0.0, Culture=neutral, PublicKeyToken=db7e5ce63278458c, processorArchitecture=MSIL", "System.ComponentModel.Design.Serialization.CodeDomSerializer, System.Design, Version=2.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a"), Designer("FastReport.VSDesign.ReportComponentDesigner, FastReport.VSDesign, Version=1.0.0.0, Culture=neutral, PublicKeyToken=db7e5ce63278458c, processorArchitecture=MSIL")]
    public class Report : Base, IParent, ISupportInitialize
    {
        private PageCollection JbhgMyxFePp;
        private FastReport.Data.Dictionary BexgMuvWSo5;
        private FastReport.ReportInfo jTugMrUFD35;
        private string DeHgMcIEqsS;
        private Report KM4gMJc3vQc;
        private string TpxgMzJkpZM;
        private string aGEgiZqH0Zp;
        private Language O7Pgi249HWJ;
        private bool Rv4giIhmkRj;
        private bool hi6gigHvEKS;
        private FastReport.TextQuality Q0qgiV2jpg7;
        private bool rXegioVQOUw;
        private string FbmgipryeX8;
        private bool rLdgiYkNXZY;
        private bool cE4giACRoWb;
        private bool JlZgilBtvYa;
        private int v2tgikGiXBX;
        private int KLrgi8hxAVL;
        private string B4Ygi5fwZWT;
        private string m3Iginxl08m;
        private FastReport.PrintSettings PSugiXe5Mci;
        private FastReport.EmailSettings s4JgiMY4ArD;
        private StyleCollection aSwgii1Ken5;
        private FastReport.Design.Designer PT1giSjYtCX;
        private KWd2xR0FLiOOWGhwgVY yyBgi7Et0D6;
        private FastReport.GraphicCache K0agi4x07e2;
        private string[] NuCgi1SPfm3;
        private Hashtable aEJgiOYns5N;
        private XnRUDZJLVodItWyhWSo f7Egiv1cKsW;
        private FastReport.Preview.PreparedPages AkQgiNUCr0j;
        private PreviewControl H4HgiLMaWFR;
        private ReportEngine OK0giTLxGyq;
        private Form Fpngiss6XUN;
        private Form N6EgiteCNPf;
        private bool ofvgiRcmfXP;
        private bool GAAgiCcdJYr;
        private Bitmap OGCgijvOW9g;
        private Graphics keggiEFKEJU;
        private bool IpDgiUqhFgY;
        private PermissionSet ahAgi9jy5cb;
        private ReportOperation F0WgiGcy6bb;
        private int k73gi3qXDqs;
        private bool L69giWX9Tjy;
        private bool anOgieXkNhF;
        private bool HmbgibNei7J;
        private object fFGgiwoFmMn;
        private string WIxgih2ggFA;
        private CustomLoadEventHandler jREgiFsKS6L;
        private EventHandler AJRgiDZ9ZNV;
        private EventHandler q9tgiqtl2Qv;

        public event EventHandler FinishReport;

        public event CustomLoadEventHandler LoadBaseReport;

        public event EventHandler StartReport;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static Report();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public Report();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Abort();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base obj);
        [MethodImpl(MethodImplOptions.NoInlining)]
        private Column AErgMCRoenQ(string  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void AhpgMbwY0hQ(ReportPage  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AkogMOrhkke(object  , FormClosedEventArgs  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ApplyStyles();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void B4BgMR4EVJ1();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void BeginInit();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public object Calc(string expression);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public object Calc(string expression, Variant value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual object CalcExpression(string expression, Variant value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CanContain(Base child);
        [MethodImpl(MethodImplOptions.NoInlining)]
        private object CcxgMjES4KT(string  , bool  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void CHNgM9nyvCB(bool  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Clear();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Deserialize(FRReader reader);
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DeserializeSubItems(FRReader reader);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Design();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Design(bool modal);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Design(Form mdiParent);
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EndInit();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Export(ExportBase export, Stream stream);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Export(ExportBase export, string fileName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override Base FindObject(string name);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Graphics frkgMaKMwE1();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Report FromFile(string fileName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Report FromStream(Stream stream);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Report FromString(string utf8String);
        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool Fx0gMS6VnGV();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GenerateReportAssembly(string fileName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GetChildObjects(ObjectCollection list);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual int GetChildOrder(Base child);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public object GetColumnValue(string complexName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public object GetColumnValueNullable(string complexName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataSourceBase GetDataSource(string alias);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public Parameter GetParameter(string complexName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public object GetParameterValue(string complexName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public Variant GetTotalValue(string name);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public Variant GetTotalValueNullable(string name);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public object GetVariableValue(string complexName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void h4bgM1UaLdE(object  , SwSdeMxQd4NpSpKTn8L  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void InternalInit();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void InvokeEvent(string name, object[] parms);
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IvngM4h1UJi(string  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool KkSgM3ldGlO(bool  , Form  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(Stream stream);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(string fileName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LoadFromString(string s);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LoadPrepared(Stream stream);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LoadPrepared(string fileName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        private Variant mjWgMEpZYg2(string  , bool  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MpZgMTMIIXs();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool MSigMfAEE15();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NtIgMtwlQis();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnFinishReport(EventArgs e);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OnStartReport(EventArgs e);
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void p9YgMv02eIv(object  , FormClosedEventArgs  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Prepare();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Prepare(bool append);
        [MethodImpl(MethodImplOptions.NoInlining), EditorBrowsable(EditorBrowsableState.Never)]
        public void PreparePhase1();
        [MethodImpl(MethodImplOptions.NoInlining), EditorBrowsable(EditorBrowsableState.Never)]
        public void PreparePhase2();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Print();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PrintPrepared();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void PrintPrepared(PrinterSettings printerSettings);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal KWd2xR0FLiOOWGhwgVY RdWgMqf6b8O();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Refresh();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterData(DataSet data);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterData(IEnumerable data, string name);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterData(DataRelation data, string name);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterData(DataSet data, string name);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterData(DataTable data, string name);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterData(DataView data, string name);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterData(IEnumerable data, string name, int maxNestingLevel);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RegisterData(IEnumerable data, string name, BOConverterFlags flags, int maxNestingLevel);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base obj);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void rjNgMhn1sU2();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rn6gMseAAIj();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(Stream stream);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Save(string fileName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SavePrepared(Stream stream);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SavePrepared(string fileName);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public string SaveToString();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public string SaveToStringBase64();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SetChildOrder(Base child, int order);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetParameterValue(string complexName, object value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Show();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Show(bool modal);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Show(Form mdiParent);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Show(bool modal, IWin32Window owner);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ShowPrepared();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ShowPrepared(bool modal);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ShowPrepared(Form mdiParent);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ShowPrepared(bool modal, IWin32Window owner);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool ShowPrintDialog(out PrinterSettings printerSettings);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void tUtgMUC21mD(FastReport.Preview.PreparedPages  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateLayout(float dx, float dy);
        [MethodImpl(MethodImplOptions.NoInlining)]
        private string[] VnKgMFtOoaE();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool vyMgMWgCfGN();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wVBgMwTSb9j(bool  , Form  , IWin32Window  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private string WyEgM7732Xx();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wYRgMNeMyxf();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void x1NgMQ9nnJ7(bool value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string XNWgMHcMxIu();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void XUQgMeF9eke();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ObjectCollection Y1wgM6VIkH9();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void YkxgMGyiSon(ReportOperation  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool Yn0gM0oMtqA();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zCVgMLQ6ay1();

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public PageCollection Pages { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.Data.Dictionary Dictionary { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public ParameterCollection Parameters { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [SRCategory("Design"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.ReportInfo ReportInfo { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string BaseReport { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string FileName { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public string ScriptText { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [SRCategory("Script"), DefaultValue(0), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Language ScriptLanguage { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), SRCategory("Engine"), DefaultValue(true)]
        public bool ConvertNulls { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(false), SRCategory("Engine"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool DoublePass { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [SRCategory("Misc"), DefaultValue(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Compressed { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(false), SRCategory("Engine"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseFileCache { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(0), SRCategory("Misc")]
        public FastReport.TextQuality TextQuality { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [SRCategory("Misc"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), DefaultValue(false)]
        public bool SmoothGraphics { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Password { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DefaultValue(true), SRCategory("Misc")]
        public bool AutoFillDataSet { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [SRCategory("Misc"), DefaultValue(0)]
        public int MaxPages { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [SRCategory("Print"), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.PrintSettings PrintSettings { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), SRCategory("Email")]
        public FastReport.EmailSettings EmailSettings { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), SRCategory("Misc")]
        public StyleCollection Styles { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), SRCategory("Script")]
        public string[] ReferencedAssemblies { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), SRCategory("Build")]
        public string StartReportEvent { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), SRCategory("Build")]
        public string FinishReportEvent { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Aborted { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [SRCategory("Design"), DefaultValue(true)]
        public bool StoreInResources { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false), Localizable(true)]
        public string ReportResourceString { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool HasDialogs { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PermissionSet ScriptRestrictions { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.Design.Designer Designer { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FastReport.GraphicCache GraphicCache { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.Preview.PreparedPages PreparedPages { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ReportEngine Engine { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public PreviewControl Preview { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [SRCategory("Engine"), DefaultValue(1)]
        public int InitialPageNumber { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Name { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public FastReport.Restrictions Restrictions { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false)]
        public ReportOperation Operation { [MethodImpl(MethodImplOptions.NoInlining)] get; }

        private class RE4bmOylWXAyy30yrb7
        {
            public DataSourceBase vcDgiKxYdov;
            public Column O90giayTn0w;
        }
    }
}

