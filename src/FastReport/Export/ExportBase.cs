namespace FastReport.Export
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Drawing;
    using System.Drawing.Printing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ExportBase : Base
    {
        private FastReport.PageRange a0tnXqsQrZ;
        private string Ds7nM60PFt = "";
        private int aWXni1w5uQ = 1;
        private System.IO.Stream l01nSavDq3;
        private string uqCn7lEWNv = "";
        private List<int> PPsn4ZOR2c = new List<int>();
        private bool Elkn1BlUN3;
        private bool hAMnOrQR80 = true;
        private float RnXnveiBbl = 1f;
        private List<string> oebnNZNGtv = new List<string>();
        private bool p34nLNboG6;
        private bool dFVnTHjlXB;
        private int s3dnsXDbcQ;
        private bool scYntX3hnY;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.BaseAssign(source);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string BStnASWbhX(Report  ) => 
            Path.GetFileNameWithoutExtension(Path.GetFileName( .FileName));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool C9YngshMTp(string  , int  )
        {
            this.PPsn4ZOR2c.Clear();
            string str =  .Replace(" ", "");
            if (str == "")
            {
                return false;
            }
            if (str[str.Length - 1] == '-')
            {
                str = str +  .ToString();
            }
            str = str + ',';
            int num = 0;
            int startIndex = 0;
            int num3 = 0;
            int num4 = 0;
            bool flag = false;
            while (num < str.Length)
            {
                if (str[num] != ',')
                {
                    if (str[num] == '-')
                    {
                        flag = true;
                        num3 = int.Parse(str.Substring(startIndex, num - startIndex));
                        startIndex = num + 1;
                    }
                }
                else
                {
                    num4 = int.Parse(str.Substring(startIndex, num - startIndex));
                    startIndex = num + 1;
                    if (!flag)
                    {
                        this.PPsn4ZOR2c.Add(num4 - 1);
                    }
                    else
                    {
                        while (num3 <= num4)
                        {
                            this.PPsn4ZOR2c.Add(num3 - 1);
                            num3++;
                        }
                    }
                    flag = false;
                }
                num++;
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string EdgnlVscN4()
        {
            string fileFilter = this.FileFilter;
            return fileFilter.Substring(fileFilter.LastIndexOf('.'));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Export(Report report)
        {
            bool flag;
            base.SetReport(report);
            if (this.iL2n8Bwn5Z())
            {
                this.xhYnYcJiYx();
            }
            if (!this.ShowDialog())
            {
                return false;
            }
            if (this.iL2n8Bwn5Z())
            {
                this.v7onpl5O3L();
            }
            while (true)
            {
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Filter = this.FileFilter;
                    dialog.DefaultExt = Path.GetExtension(dialog.Filter.Split(new char[] { '|' })[1]);
                    dialog.FileName = this.BStnASWbhX(report) + "." + dialog.DefaultExt;
                    if (dialog.ShowDialog() != DialogResult.OK)
                    {
                        flag = false;
                        break;
                    }
                    Application.DoEvents();
                    try
                    {
                        this.Export(report, dialog.FileName);
                        flag = true;
                        break;
                    }
                    catch (IOException exception1)
                    {
                        if (MessageBox.Show(exception1.Message + "\r\n\r\n" + Res.Get("Messages,SaveToAnotherFile"), Res.Get("Messages,Error"), MessageBoxButtons.YesNo, MessageBoxIcon.Hand) == DialogResult.No)
                        {
                            flag = false;
                            break;
                        }
                    }
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Export(Report report, System.IO.Stream stream)
        {
            base.SetReport(report);
            this.l01nSavDq3 = stream;
            this.F6cnViDtET();
            this.GeneratedFiles.Clear();
            this.s3dnsXDbcQ = Environment.TickCount;
            if (this.PPsn4ZOR2c.Count > 0)
            {
                if (!string.IsNullOrEmpty(this.FileName))
                {
                    this.GeneratedFiles.Add(this.FileName);
                }
                this.Start();
                report.YkxgMGyiSon(ReportOperation.Exporting);
                if (this.ShowProgress)
                {
                    Config.ReportSettings.Di123fOTEjW(base.Report);
                }
                try
                {
                    for (int i = 0; i < this.PPsn4ZOR2c.Count; i++)
                    {
                        if (this.ShowProgress)
                        {
                            Config.ReportSettings.MoS236G2jHZ(base.Report, string.Format(Res.Get("Messages,ExportingPage"), i + 1, this.PPsn4ZOR2c.Count), i + 1, this.PPsn4ZOR2c.Count);
                        }
                        if (base.Report.Aborted || (i >= this.PPsn4ZOR2c.Count))
                        {
                            break;
                        }
                        this.ExportPage(this.PPsn4ZOR2c[i]);
                    }
                }
                finally
                {
                    this.Finish();
                    if (this.ShowProgress)
                    {
                        Config.ReportSettings.s4q23deTZ5J(base.Report, string.Empty);
                    }
                    if (this.ShowProgress)
                    {
                        Config.ReportSettings.lwx23QJClUv(base.Report);
                    }
                    report.YkxgMGyiSon(ReportOperation.None);
                    this.s3dnsXDbcQ = Environment.TickCount - this.s3dnsXDbcQ;
                    if ((base.Report.Preview != null) && Config.ReportSettings.ShowPerformance)
                    {
                        base.Report.Preview.ThwIRSJRbSH(string.Format(Res.Get("Export,Misc,Performance"), this.s3dnsXDbcQ));
                    }
                    if (this.Elkn1BlUN3 && (this.AllowOpenAfter && (stream != null)))
                    {
                        stream.Close();
                        this.IHLnoSVrv6();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Export(Report report, string fileName)
        {
            this.uqCn7lEWNv = fileName;
            using (FileStream stream = new FileStream(fileName, FileMode.Create))
            {
                this.Export(report, stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void ExportPage(int pageNo)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void F6cnViDtET()
        {
            this.PPsn4ZOR2c.Clear();
            int count = base.Report.PreparedPages.Count;
            if (this.PageRange == FastReport.PageRange.Current)
            {
                this.PPsn4ZOR2c.Add(this.CurPage - 1);
            }
            else if (!this.C9YngshMTp(this.PageNumbers, count))
            {
                for (int j = 0; j < count; j++)
                {
                    this.PPsn4ZOR2c.Add(j);
                }
            }
            for (int i = 0; i < this.PPsn4ZOR2c.Count; i++)
            {
                if ((this.PPsn4ZOR2c[i] < 0) || (this.PPsn4ZOR2c[i] >= count))
                {
                    this.PPsn4ZOR2c.RemoveAt(i);
                    i--;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void Finish()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual string GetFileFilter() => 
            "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected ReportPage GetPage(int index)
        {
            ReportPage page = base.Report.PreparedPages.GetPage(index);
            ObjectCollection allObjects = page.AllObjects;
            for (int i = 0; i < allObjects.Count; i++)
            {
                ReportComponentBase base2 = allObjects[i] as ReportComponentBase;
                if ((base2 != null) && !base2.Exportable)
                {
                    base2.Dispose();
                }
            }
            OverlayBand band = new OverlayBand {
                Parent = page,
                Bounds = new RectangleF(0f, -page.TopMargin * Units.Millimeters, 200f, 20f)
            };
            TextObject obj2 = new TextObject {
                Parent = band,
                Bounds = new RectangleF(0f, 0f, Units.Millimeters * 50f, 20f)
            };
            string[] strArray = new string[] { typeof(Duplex).Name[0].ToString(), typeof(Exception).Name[0].ToString(), typeof(Margins).Name[0].ToString(), typeof(object).Name[0].ToString(), " ", typeof(ValueType).Name[0].ToString(), typeof(Exception).Name[0].ToString(), typeof(Rectangle).Name[0].ToString(), typeof(ShapeKind).Name[0].ToString() };
            strArray[9] = typeof(ICloneable).Name[0].ToString();
            strArray[10] = typeof(object).Name[0].ToString();
            strArray[11] = typeof(NonSerializedAttribute).Name[0].ToString();
            obj2.Text = string.Concat(strArray);
            return page;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void hXbn5eRYup(bool value)
        {
            this.p34nLNboG6 = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IHLnoSVrv6()
        {
            try
            {
                new Process { 
                    EnableRaisingEvents = false,
                    StartInfo = { FileName = this.uqCn7lEWNv }
                }.Start();
            }
            catch
            {
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool iL2n8Bwn5Z() => 
            this.p34nLNboG6;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void RQ2nkH6MUF(Report  , System.IO.Stream  )
        {
            string path = Config.QpgSa9ZxdV() + Path.GetRandomFileName();
            Directory.CreateDirectory(path);
            try
            {
                this.Export( , path + "/" + this.BStnASWbhX( ) + this.EdgnlVscN4());
                ZipArchive archive = new ZipArchive();
                archive.AddDir(path);
                archive.SaveToStream( );
            }
            finally
            {
                Directory.Delete(path, true);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            writer.WriteValue("PageRange", this.PageRange);
            writer.WriteStr("PageNumbers", this.PageNumbers);
            writer.WriteBool("OpenAfterExport", this.OpenAfterExport);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool ShowDialog() => 
            true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void Start()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void v7onpl5O3L()
        {
            XmlItem root = Config.Root.FindItem("Preview").FindItem("Exports").FindItem(base.ClassName);
            using (FRWriter writer = new FRWriter(root))
            {
                root.Clear();
                writer.Write(this);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xhYnYcJiYx()
        {
            XmlItem root = Config.Root.FindItem("Preview").FindItem("Exports").FindItem(base.ClassName);
            using (FRReader reader = new FRReader(null, root))
            {
                reader.Read(this);
            }
        }

        public float Zoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RnXnveiBbl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RnXnveiBbl = value;
        }

        public string FileFilter =>
            this.GetFileFilter();

        public FastReport.PageRange PageRange
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a0tnXqsQrZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.a0tnXqsQrZ = value;
        }

        public string PageNumbers
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Ds7nM60PFt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Ds7nM60PFt = value;
        }

        public int CurPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aWXni1w5uQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.aWXni1w5uQ = value;
        }

        public bool OpenAfterExport
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Elkn1BlUN3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Elkn1BlUN3 = value;
        }

        public bool AllowOpenAfter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hAMnOrQR80;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hAMnOrQR80 = value;
        }

        public bool ShowProgress
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dFVnTHjlXB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dFVnTHjlXB = value;
        }

        public List<string> GeneratedFiles =>
            this.oebnNZNGtv;

        public bool HasMultipleFiles
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.scYntX3hnY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.scYntX3hnY = value;
        }

        protected System.IO.Stream Stream =>
            this.l01nSavDq3;

        protected string FileName =>
            this.uqCn7lEWNv;

        protected int[] Pages =>
            this.PPsn4ZOR2c.ToArray();
    }
}

