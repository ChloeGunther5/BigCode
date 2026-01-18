namespace FastReport.Export.Odf
{
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class ODTExport : ODFExport
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public ODTExport()
        {
            base.t952WwpPd76(1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("OdtFile");
    }
}

