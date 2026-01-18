namespace FastReport.Export.Mht
{
    using FastReport.Export;
    using FastReport.Export.Html;
    using FastReport.Utils;
    using LfrV4oHHHMt8DL0m2Gu;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class MHTExport : ExportBase
    {
        private HTMLExport ygxIEXbCaFa = new HTMLExport();
        private MyRes cSeIEMQLwWR = new MyRes("Export,Mht");

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("MhtFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (aYGEg6HdZmiHdoK5hZt zt = new aYGEg6HdZmiHdoK5hZt())
            {
                zt.Init(this);
                return (zt.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            this.ygxIEXbCaFa.Format = HTMLExportFormat.MessageHTML;
            this.ygxIEXbCaFa.PageNumbers = base.PageNumbers;
            this.ygxIEXbCaFa.SinglePage = true;
            this.ygxIEXbCaFa.Navigator = false;
            this.ygxIEXbCaFa.SubFolder = false;
            base.Report.Export(this.ygxIEXbCaFa, base.Stream);
        }

        public bool Pictures
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ygxIEXbCaFa.Pictures;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ygxIEXbCaFa.Pictures = value;
        }

        public bool Wysiwyg
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ygxIEXbCaFa.Wysiwyg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ygxIEXbCaFa.Wysiwyg = value;
        }

        public FastReport.Export.Html.ImageFormat ImageFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ygxIEXbCaFa.ImageFormat;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ygxIEXbCaFa.ImageFormat = value;
        }
    }
}

