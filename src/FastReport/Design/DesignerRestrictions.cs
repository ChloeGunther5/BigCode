namespace FastReport.Design
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class DesignerRestrictions
    {
        private bool gETIIh7WpHT;
        private bool hOjIIFafDGd;
        private bool DtBIIDL3uVY;
        private bool f1IIIqb478W;
        private bool tdFIIKUtMKt;
        private bool YggIIaNhA8D;
        private bool cL4IIm6iQlg;
        private bool dg8II0csO9p;
        private bool BETIIPeiNcG;
        private bool LeSIIHTatRj;
        private bool pa0IIxL5kSo;
        private bool lkRIIfxPXyZ;
        private bool cVZIIQUkXNP;
        private bool EDGIIdrnPTN;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(DesignerRestrictions source)
        {
            this.DontLoadReport = source.DontLoadReport;
            this.DontSaveReport = source.DontSaveReport;
            this.DontCreateReport = source.DontCreateReport;
            this.DontPreviewReport = source.DontPreviewReport;
            this.DontShowRecentFiles = source.DontShowRecentFiles;
            this.DontEditCode = source.DontEditCode;
            this.DontEditData = source.DontEditData;
            this.DontCreateData = source.DontCreateData;
            this.DontChangeReportOptions = source.DontChangeReportOptions;
            this.DontInsertObject = source.DontInsertObject;
            this.DontInsertBand = source.DontInsertBand;
            this.DontDeletePage = source.DontDeletePage;
            this.DontCreatePage = source.DontCreatePage;
            this.DontChangePageOptions = source.DontChangePageOptions;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DesignerRestrictions Clone()
        {
            DesignerRestrictions restrictions = new DesignerRestrictions();
            restrictions.Assign(this);
            return restrictions;
        }

        [DefaultValue(false)]
        public bool DontLoadReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gETIIh7WpHT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gETIIh7WpHT = value;
        }

        [DefaultValue(false)]
        public bool DontSaveReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hOjIIFafDGd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hOjIIFafDGd = value;
        }

        [DefaultValue(false)]
        public bool DontCreateReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DtBIIDL3uVY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.DtBIIDL3uVY = value;
        }

        [DefaultValue(false)]
        public bool DontPreviewReport
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.f1IIIqb478W;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.f1IIIqb478W = value;
        }

        [DefaultValue(false)]
        public bool DontShowRecentFiles
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tdFIIKUtMKt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tdFIIKUtMKt = value;
        }

        [DefaultValue(false)]
        public bool DontEditCode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.YggIIaNhA8D;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.YggIIaNhA8D = value;
        }

        [DefaultValue(false)]
        public bool DontEditData
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cL4IIm6iQlg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.cL4IIm6iQlg = value;
        }

        [DefaultValue(false)]
        public bool DontCreateData
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dg8II0csO9p;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dg8II0csO9p = value;
        }

        [DefaultValue(false)]
        public bool DontChangeReportOptions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BETIIPeiNcG;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.BETIIPeiNcG = value;
        }

        [DefaultValue(false)]
        public bool DontInsertObject
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.LeSIIHTatRj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.LeSIIHTatRj = value;
        }

        [DefaultValue(false)]
        public bool DontInsertBand
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pa0IIxL5kSo;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pa0IIxL5kSo = value;
        }

        [DefaultValue(false)]
        public bool DontDeletePage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lkRIIfxPXyZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lkRIIfxPXyZ = value;
        }

        [DefaultValue(false)]
        public bool DontCreatePage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cVZIIQUkXNP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.cVZIIQUkXNP = value;
        }

        [DefaultValue(false)]
        public bool DontChangePageOptions
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EDGIIdrnPTN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EDGIIdrnPTN = value;
        }
    }
}

