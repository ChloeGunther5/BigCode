namespace FastReport
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using zBgKAC6TLr8LigVhrn0;

    public class ReportSummaryBand : HeaderFooterBandBase
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu()
        {
            vFnH5a6yt1L1WBmuy6d bmuyd = new vFnH5a6yt1L1WBmuy6d(base.Report.Designer);
            bmuyd.fGi2n4sUGWN.set_Visible(false);
            return bmuyd;
        }

        [Browsable(false)]
        public bool RepeatOnEveryPage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.RepeatOnEveryPage;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.RepeatOnEveryPage = value;
        }
    }
}

