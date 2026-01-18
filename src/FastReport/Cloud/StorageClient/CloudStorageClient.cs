namespace FastReport.Cloud.StorageClient
{
    using FastReport;
    using FastReport.Cloud;
    using FastReport.Export;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;

    public class CloudStorageClient
    {
        private string R1J21C4TkQw = "";
        private bool hJY21jiid9N = false;
        private CloudProxySettings JqN21ErjG7w = null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected MemoryStream PrepareToSave(Report report, ExportBase export)
        {
            MemoryStream stream = new MemoryStream();
            if (export == null)
            {
                report.PreparedPages.Save(stream);
            }
            else
            {
                export.OpenAfterExport = false;
                if (!export.HasMultipleFiles)
                {
                    export.Export(report, stream);
                }
                else
                {
                    export.RQ2nkH6MUF(report, stream);
                }
            }
            this.R1J21C4TkQw = "Report";
            if (!string.IsNullOrEmpty(report.FileName))
            {
                this.R1J21C4TkQw = Path.GetFileNameWithoutExtension(report.FileName);
            }
            string str = ".fpx";
            if (export != null)
            {
                str = export.HasMultipleFiles ? ".zip" : export.FileFilter.Substring(export.FileFilter.LastIndexOf('.'));
            }
            this.R1J21C4TkQw = this.R1J21C4TkQw + str;
            stream.Position = 0L;
            return stream;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool SaveReport(Report report, ExportBase export) => 
            true;

        protected string Filename
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.R1J21C4TkQw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.R1J21C4TkQw = value;
        }

        public bool IsUserAuthorized
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hJY21jiid9N;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hJY21jiid9N = value;
        }

        public CloudProxySettings ProxySettings
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JqN21ErjG7w;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JqN21ErjG7w = value;
        }
    }
}

