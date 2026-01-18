namespace FastReport
{
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class ReportInfo
    {
        private string OwE2dG0abL;
        private string wZv26cL0yh;
        private string De02BUgZRP;
        private string WrM2yrpXdd;
        private Image h2y2u2CKUT;
        private DateTime ovZ2rklfY2;
        private DateTime u8C2cYns3Y;
        private bool G0d2JVrKcp;
        private float FsN2zq9R77;
        private string fEeIZMRmRd;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportInfo()
        {
            this.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Clear()
        {
            this.OwE2dG0abL = "";
            this.wZv26cL0yh = "";
            this.De02BUgZRP = "";
            this.WrM2yrpXdd = "";
            if (this.h2y2u2CKUT != null)
            {
                this.h2y2u2CKUT.Dispose();
            }
            this.h2y2u2CKUT = null;
            this.ovZ2rklfY2 = DateTime.Now;
            this.u8C2cYns3Y = DateTime.Now;
            this.G0d2JVrKcp = false;
            this.FsN2zq9R77 = 0.1f;
            this.fEeIZMRmRd = this.Dyp2faWgHe();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string Dyp2faWgHe() => 
            new AssemblyName(base.GetType().Assembly.FullName).Version.ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void FiT2xri29m(FRWriter  , ReportInfo  )
        {
            if (this.Name !=  .Name)
            {
                 .WriteStr("ReportInfo.Name", this.Name);
            }
            if (this.Author !=  .Author)
            {
                 .WriteStr("ReportInfo.Author", this.Author);
            }
            if (this.Version !=  .Version)
            {
                 .WriteStr("ReportInfo.Version", this.Version);
            }
            if (this.Description !=  .Description)
            {
                 .WriteStr("ReportInfo.Description", this.Description);
            }
            if (! .AreEqual(this.Picture,  .Picture))
            {
                 .WriteValue("ReportInfo.Picture", this.Picture);
            }
             .WriteValue("ReportInfo.Created", this.Created);
            this.u8C2cYns3Y = DateTime.Now;
             .WriteValue("ReportInfo.Modified", this.Modified);
            if (this.SavePreviewPicture !=  .SavePreviewPicture)
            {
                 .WriteBool("ReportInfo.SavePreviewPicture", this.SavePreviewPicture);
            }
            if (this.PreviewPictureRatio !=  .PreviewPictureRatio)
            {
                 .WriteFloat("ReportInfo.PreviewPictureRatio", this.PreviewPictureRatio);
            }
             .WriteStr("ReportInfo.CreatorVersion", this.Dyp2faWgHe());
        }

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OwE2dG0abL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OwE2dG0abL = value;
        }

        public string Author
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wZv26cL0yh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.wZv26cL0yh = value;
        }

        public string Version
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.De02BUgZRP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.De02BUgZRP = value;
        }

        public string Description
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WrM2yrpXdd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WrM2yrpXdd = value;
        }

        public Image Picture
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.h2y2u2CKUT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.h2y2u2CKUT = value;
        }

        public DateTime Created
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ovZ2rklfY2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ovZ2rklfY2 = value;
        }

        public DateTime Modified
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.u8C2cYns3Y;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.u8C2cYns3Y = value;
        }

        [DefaultValue(false)]
        public bool SavePreviewPicture
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.G0d2JVrKcp;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.G0d2JVrKcp = value;
        }

        [DefaultValue((float) 0.1f)]
        public float PreviewPictureRatio
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FsN2zq9R77;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value <= 0f)
                {
                    value = 0.05f;
                }
                this.FsN2zq9R77 = value;
            }
        }

        public string CreatorVersion
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fEeIZMRmRd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fEeIZMRmRd = value;
        }
    }
}

