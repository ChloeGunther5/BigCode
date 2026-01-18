namespace FastReport.Export.Odf
{
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class ODSExport : ODFExport
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ODSExport()
        {
            base.t952WwpPd76(0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("OdsFile");
    }
}

